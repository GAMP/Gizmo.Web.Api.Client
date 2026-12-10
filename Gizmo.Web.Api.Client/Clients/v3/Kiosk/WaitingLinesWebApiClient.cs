using System.Collections.Generic;
using System.Net.Http;
using System.Threading;
using System.Threading.Tasks;
using Gizmo.Web.Api.Clients;
using Gizmo.Web.Api.Models;
using Microsoft.Extensions.Options;

namespace Gizmo.Web.Api.Kiosk.Clients
{
    /// <summary>
    /// Kiosk queue web api client.
    /// </summary>
    [WebApiRoute("api/kiosk/v3/waitinglines")]
    public sealed class WaitingLinesWebApiClient : WebApiClientBase
    {
        public WaitingLinesWebApiClient(HttpClient httpClient, IOptions<WebApiClientOptions> options, IPayloadSerializerProvider payloadSerializerProvider) :
            base(httpClient, options, payloadSerializerProvider)
        {
        }

        /// <summary>
        /// Gets the queue of a location.
        /// </summary>
        public Task<KioskWaitingLineStateModel> GetStateAsync(KioskWaitingLineStateFilter filter, CancellationToken cancellationToken = default)
        {
            var parameters = new UriParameters(["state"], filter);
            return GetAsync<KioskWaitingLineStateModel>(parameters, cancellationToken);
        }

        /// <summary>
        /// Streams the full queue of a location after each change and at least once a minute.
        /// </summary>
        public IAsyncEnumerable<KioskWaitingLineStateModel> StreamStateAsync(KioskWaitingLineStateFilter filter, CancellationToken cancellationToken = default)
        {
            var parameters = new UriParameters(["state", "stream"], filter);
            return GetSseStreamAsync<KioskWaitingLineStateModel>(parameters, cancellationToken);
        }

        /// <summary>
        /// Joins or leaves the queue of a location by card number.
        /// </summary>
        public Task<KioskWaitingLineScanResultModel> ScanAsync(KioskWaitingLineScanModel model, CancellationToken cancellationToken = default)
        {
            var parameters = new UriParameters(["scan"]);
            return PostAsync<KioskWaitingLineScanResultModel>(parameters, model, cancellationToken);
        }
    }
}
