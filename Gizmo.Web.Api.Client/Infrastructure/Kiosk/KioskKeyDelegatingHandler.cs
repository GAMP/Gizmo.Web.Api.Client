using System.Net.Http;
using System.Threading;
using System.Threading.Tasks;

namespace Gizmo.Web.Api.Kiosk.Clients
{
    /// <summary>
    /// Delegating handler that adds the kiosk key header to the http requests.
    /// </summary>
    /// <remarks>
    /// The key is sent only in the header, never in the query string.
    /// </remarks>
    public sealed class KioskKeyDelegatingHandler : DelegatingHandler
    {
        /// <summary>
        /// Kiosk key header name.
        /// </summary>
        public const string HeaderName = "X-Kiosk-Key";

        public KioskKeyDelegatingHandler(IKioskKeyProvider kioskKeyProvider)
        {
            _kioskKeyProvider = kioskKeyProvider;
        }

        private readonly IKioskKeyProvider _kioskKeyProvider;

        protected override HttpResponseMessage Send(HttpRequestMessage request, CancellationToken cancellationToken)
        {
            AddHeaders(request);
            return base.Send(request, cancellationToken);
        }

        protected override Task<HttpResponseMessage> SendAsync(HttpRequestMessage request, CancellationToken cancellationToken)
        {
            AddHeaders(request);
            return base.SendAsync(request, cancellationToken);
        }

        private void AddHeaders(HttpRequestMessage request)
        {
            request.Headers.Remove(HeaderName);

            var key = _kioskKeyProvider.Key;
            if (!string.IsNullOrWhiteSpace(key))
                request.Headers.TryAddWithoutValidation(HeaderName, key);
        }
    }
}
