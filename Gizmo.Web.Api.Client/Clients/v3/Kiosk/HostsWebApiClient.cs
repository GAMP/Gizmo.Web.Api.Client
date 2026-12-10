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
    /// Kiosk host map web api client.
    /// </summary>
    [WebApiRoute("api/kiosk/v3/hosts")]
    public sealed class HostsWebApiClient : WebApiClientBase
    {
        public HostsWebApiClient(HttpClient httpClient, IOptions<WebApiClientOptions> options, IPayloadSerializerProvider payloadSerializerProvider) :
            base(httpClient, options, payloadSerializerProvider)
        {
        }

        /// <summary>
        /// Gets host statuses of a layout.
        /// </summary>
        public Task<IEnumerable<KioskHostStatusModel>> GetStatusAsync(KioskHostStatusFilter filter, CancellationToken cancellationToken = default)
        {
            var parameters = new UriParameters(["status"], filter);
            return GetAsync<IEnumerable<KioskHostStatusModel>>(parameters, cancellationToken);
        }

        /// <summary>
        /// Streams the full status of each host of a layout that changed.
        /// </summary>
        public IAsyncEnumerable<KioskHostStatusModel> StreamStatusAsync(KioskHostStatusFilter filter, CancellationToken cancellationToken = default)
        {
            var parameters = new UriParameters(["status", "stream"], filter);
            return GetSseStreamAsync<KioskHostStatusModel>(parameters, cancellationToken);
        }
    }
}
