using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Net.Http;
using System.Net.Http.Headers;
using System.Net.ServerSentEvents;
using System.Runtime.CompilerServices;
using System.Text.Json;
using System.Threading;
using System.Threading.Tasks;
using Gizmo.Web.Api.Models;
using Microsoft.Extensions.Options;

namespace Gizmo.Web.Api.Clients
{
    /// <summary>
    /// Conversations web api client.
    /// </summary>
    /// <remarks>
    /// Experimental, operators only. Every call is answered for the calling operator: only conversations they take
    /// part in exist for them.
    /// </remarks>
    [WebApiRoute("api/v3/conversations")]
    public sealed class ConversationsWebApiClient : WebApiClientBase
    {
        public ConversationsWebApiClient(HttpClient httpClient, IOptions<WebApiClientOptions> options, IPayloadSerializerProvider payloadSerializerProvider) : base(httpClient, options, payloadSerializerProvider)
        {
        }

        private const string LAST_EVENT_ID_HEADER = "Last-Event-ID";

        private static readonly JsonSerializerOptions STREAM_JSON_OPTIONS = new(JsonSerializerDefaults.Web);

        /// <summary>
        /// Gets the caller's conversations, latest activity first.
        /// </summary>
        /// <param name="cancellationToken">Cancellation token.</param>
        public Task<IEnumerable<ConversationModel>> GetAsync(CancellationToken cancellationToken = default)
        {
            return GetAsync<IEnumerable<ConversationModel>>(UriParameters.Empty, cancellationToken);
        }

        /// <summary>
        /// Gets one of the caller's conversations.
        /// </summary>
        /// <param name="id">Conversation id.</param>
        /// <param name="cancellationToken">Cancellation token.</param>
        public Task<ConversationModel> GetAsync(Guid id, CancellationToken cancellationToken = default)
        {
            return GetAsync<ConversationModel>(new UriParameters([id]), cancellationToken);
        }

        /// <summary>
        /// Gets the enabled AI chat connections and the models each offers, for starting an AI conversation.
        /// </summary>
        /// <param name="cancellationToken">Cancellation token.</param>
        /// <remarks>
        /// A connection that could not list its models comes back with its error and no models.
        /// </remarks>
        public Task<IEnumerable<ConversationAIConnectionModel>> GetAIConnectionsAsync(CancellationToken cancellationToken = default)
        {
            return GetAsync<IEnumerable<ConversationAIConnectionModel>>(new UriParameters(["ai-models"]), cancellationToken);
        }

        /// <summary>
        /// Creates a conversation owned by the caller.
        /// </summary>
        /// <param name="model">The conversation; mentioned AIs and people are added, the first AI is the primary one.</param>
        /// <param name="cancellationToken">Cancellation token.</param>
        public Task<ConversationModel> CreateAsync(ConversationCreateModel model, CancellationToken cancellationToken = default)
        {
            return PostAsync<ConversationModel>(UriParameters.Empty, model, cancellationToken);
        }

        /// <summary>
        /// Gets a page of a conversation's history, oldest first.
        /// </summary>
        /// <param name="id">Conversation id.</param>
        /// <param name="after">Only entries after this id; null to start at the beginning.</param>
        /// <param name="limit">Page size; the server uses 100 by default and at most 500.</param>
        /// <param name="cancellationToken">Cancellation token.</param>
        /// <remarks>
        /// The history pages forward: pass the last entry's id as <paramref name="after"/> to get the next page.
        /// </remarks>
        public Task<IEnumerable<ConversationEntryModel>> GetEntriesAsync(Guid id, Guid? after = null, int? limit = null, CancellationToken cancellationToken = default)
        {
            var query = new Dictionary<string, string>();

            if (after.HasValue)
                query["after"] = after.Value.ToString();

            if (limit.HasValue)
                query["limit"] = limit.Value.ToString(CultureInfo.InvariantCulture);

            return GetAsync<IEnumerable<ConversationEntryModel>>(new UriParameters([id, "messages"], query), cancellationToken);
        }

        /// <summary>
        /// Sends a message.
        /// </summary>
        /// <param name="id">Conversation id.</param>
        /// <param name="model">The message; sending the same client message id again returns the original id and time.</param>
        /// <param name="cancellationToken">Cancellation token.</param>
        public Task<ConversationMessageCreateResultModel> SendMessageAsync(Guid id, ConversationMessageCreateModel model, CancellationToken cancellationToken = default)
        {
            return PostAsync<ConversationMessageCreateResultModel>(new UriParameters([id, "messages"]), model, cancellationToken);
        }

        /// <summary>
        /// Sends a message with images; support conversations only.
        /// </summary>
        /// <param name="id">Conversation id.</param>
        /// <param name="model">The message; it may have no parts, a message can be images alone. Sending the same
        /// client message id again returns the original id and time.</param>
        /// <param name="files">The images: PNG, JPEG, GIF or WebP.</param>
        /// <param name="cancellationToken">Cancellation token.</param>
        /// <remarks>
        /// The images are kept by Gizmo support's helpdesk, not by the server; the stored message carries a part for
        /// each, read back with <see cref="GetFileAsync"/>.
        /// </remarks>
        public async Task<ConversationMessageCreateResultModel> SendMessageAsync(Guid id, ConversationMessageCreateModel model, IReadOnlyList<ConversationFileUpload> files, CancellationToken cancellationToken = default)
        {
            using var content = new MultipartFormDataContent();

            //the message goes as JSON in a field of its own, whatever serializer the client otherwise uses
            content.Add(new StringContent(JsonSerializer.Serialize(model, STREAM_JSON_OPTIONS)), "message");

            foreach (var file in files)
            {
                var part = new ByteArrayContent(file.Content);
                part.Headers.ContentType = new MediaTypeHeaderValue(file.ContentType);
                content.Add(part, "files", file.Name);
            }

            return await PostAsync<ConversationMessageCreateResultModel>(new UriParameters([id, "messages", "files"]), content, cancellationToken);
        }

        /// <summary>
        /// Reads an image attached to a message.
        /// </summary>
        /// <param name="id">Conversation id.</param>
        /// <param name="fileId">The file id, from the message's attachment part.</param>
        /// <param name="thumbnail">Whether a small version is enough.</param>
        /// <param name="cancellationToken">Cancellation token.</param>
        /// <returns>The image and its content type.</returns>
        /// <remarks>
        /// The server reads it from the helpdesk each time: it answers not found once the helpdesk no longer has the
        /// image, and unavailable while the helpdesk cannot be reached.
        /// </remarks>
        public async Task<(byte[] Content, string ContentType)> GetFileAsync(Guid id, Guid fileId, bool thumbnail = false, CancellationToken cancellationToken = default)
        {
            var query = new Dictionary<string, string>();

            if (thumbnail)
                query["thumbnail"] = "true";

            var (response, stream, _) = await GetContentStreamAsync(new UriParameters([id, "files", fileId], query), cancellationToken);

            using (response)
            using (stream)
            {
                using var buffer = new MemoryStream();
                await stream.CopyToAsync(buffer, cancellationToken);

                return (buffer.ToArray(), response.Content.Headers.ContentType?.MediaType ?? "application/octet-stream");
            }
        }

        /// <summary>
        /// Adds a participant; staff only.
        /// </summary>
        /// <param name="id">Conversation id.</param>
        /// <param name="reference">The participant.</param>
        /// <param name="cancellationToken">Cancellation token.</param>
        public async Task AddParticipantAsync(Guid id, ConversationReferenceModel reference, CancellationToken cancellationToken = default)
        {
            var model = new ConversationParticipantModel() { Reference = reference };
            await PostAsync<object?>(new UriParameters([id, "participants"]), model, cancellationToken);
        }

        /// <summary>
        /// Removes a participant; staff only.
        /// </summary>
        /// <param name="id">Conversation id.</param>
        /// <param name="reference">The participant.</param>
        /// <param name="cancellationToken">Cancellation token.</param>
        public async Task RemoveParticipantAsync(Guid id, ConversationReferenceModel reference, CancellationToken cancellationToken = default)
        {
            var model = new ConversationParticipantModel() { Reference = reference };
            await DeleteAsync<object?>(new UriParameters([id, "participants"]), model, cancellationToken);
        }

        /// <summary>
        /// Closes a conversation.
        /// </summary>
        /// <param name="id">Conversation id.</param>
        /// <param name="reason">Why, if given.</param>
        /// <param name="cancellationToken">Cancellation token.</param>
        public async Task CloseAsync(Guid id, string? reason = null, CancellationToken cancellationToken = default)
        {
            var model = new ConversationStatusChangeModel() { Reason = reason };
            await PostAsync<object?>(new UriParameters([id, "close"]), model, cancellationToken);
        }

        /// <summary>
        /// Reopens a conversation.
        /// </summary>
        /// <param name="id">Conversation id.</param>
        /// <param name="reason">Why, if given.</param>
        /// <param name="cancellationToken">Cancellation token.</param>
        public async Task ReopenAsync(Guid id, string? reason = null, CancellationToken cancellationToken = default)
        {
            var model = new ConversationStatusChangeModel() { Reason = reason };
            await PostAsync<object?>(new UriParameters([id, "reopen"]), model, cancellationToken);
        }

        /// <summary>
        /// Streams the entries of all the caller's conversations as they are stored.
        /// </summary>
        /// <param name="lastEventId">The id of the last entry received before a reconnect; the server first re-sends
        /// what was stored from shortly before it, so entries already held must be dropped by id.</param>
        /// <param name="cancellationToken">Cancellation token; cancel to close the stream.</param>
        /// <remarks>
        /// One stream carries every conversation. The enumeration ends when the server closes the stream, for example
        /// when the client fell too far behind; reconnecting is the caller's choice, passing the last entry's id.
        /// Read here rather than with the shared SSE helper, which ignores event types and sends no last event id.
        /// </remarks>
        public IAsyncEnumerable<ConversationEntryModel> StreamAsync(Guid? lastEventId = null, CancellationToken cancellationToken = default) =>
            StreamAsync(lastEventId, null, cancellationToken);

        /// <summary>
        /// Streams the entries of all the caller's conversations as they are stored, and says when the stream is open.
        /// </summary>
        /// <param name="lastEventId">The id of the last entry received before a reconnect; the server first re-sends
        /// what was stored from shortly before it, so entries already held must be dropped by id.</param>
        /// <param name="connected">Called once the server has answered: it subscribes the stream before answering, so
        /// every entry stored from then on comes through it. A caller can load what came before only after this and
        /// lose nothing in between.</param>
        /// <param name="cancellationToken">Cancellation token; cancel to close the stream.</param>
        public async IAsyncEnumerable<ConversationEntryModel> StreamAsync(Guid? lastEventId, Action? connected, [EnumeratorCancellation] CancellationToken cancellationToken = default)
        {
            var uri = CreateRequestUri(new UriParameters(["stream"]));

            using var request = new HttpRequestMessage(HttpMethod.Get, uri);
            request.Headers.Accept.Add(new MediaTypeWithQualityHeaderValue("text/event-stream"));

            if (lastEventId.HasValue)
                request.Headers.Add(LAST_EVENT_ID_HEADER, lastEventId.Value.ToString());

            using var response = await HttpClient.SendAsync(request, HttpCompletionOption.ResponseHeadersRead, cancellationToken);
            await ThrowApiExceptionIfRequiredAsync(response, cancellationToken);

            connected?.Invoke();

            using var stream = await response.Content.ReadAsStreamAsync(cancellationToken);

            //keep-alive comments are skipped by the parser; event types this client does not know are skipped here
            await foreach (var item in SseParser.Create(stream, ParseItem).EnumerateAsync(cancellationToken))
            {
                if (item.Data != null)
                    yield return item.Data;
            }
        }

        private static ConversationEntryModel? ParseItem(string eventType, ReadOnlySpan<byte> data)
        {
            return eventType is "message" or "conversationEvent"
                ? JsonSerializer.Deserialize<ConversationEntryModel>(data, STREAM_JSON_OPTIONS)
                : null;
        }
    }
}
