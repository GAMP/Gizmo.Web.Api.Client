namespace Gizmo.Web.Api.Clients
{
    /// <summary>
    /// A file to send with a conversation message.
    /// </summary>
    /// <param name="Name">The file name.</param>
    /// <param name="ContentType">The content type.</param>
    /// <param name="Content">The file's bytes.</param>
    public sealed record ConversationFileUpload(string Name, string ContentType, byte[] Content);
}
