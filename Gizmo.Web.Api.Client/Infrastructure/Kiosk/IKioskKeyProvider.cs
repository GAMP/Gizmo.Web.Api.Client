namespace Gizmo.Web.Api.Kiosk.Clients
{
    /// <summary>
    /// Provides the kiosk key sent by <see cref="KioskKeyDelegatingHandler"/>.
    /// </summary>
    public interface IKioskKeyProvider
    {
        /// <summary>
        /// Gets current kiosk key, null when no key is known.
        /// </summary>
        string? Key { get; }
    }
}
