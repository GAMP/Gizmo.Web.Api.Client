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
    /// Kiosk host layouts web api client.
    /// </summary>
    [WebApiRoute("api/kiosk/v3/hostlayoutgroups")]
    public sealed class HostLayoutGroupsWebApiClient : WebApiClientBase
    {
        public HostLayoutGroupsWebApiClient(HttpClient httpClient, IOptions<WebApiClientOptions> options, IPayloadSerializerProvider payloadSerializerProvider) :
            base(httpClient, options, payloadSerializerProvider)
        {
        }

        /// <summary>
        /// Gets host layouts of a branch in display order.
        /// </summary>
        public Task<IEnumerable<KioskHostLayoutGroupModel>> GetAsync(KioskHostLayoutGroupsFilter filter, CancellationToken cancellationToken = default)
        {
            var parameters = new UriParameters(filter);
            return GetAsync<IEnumerable<KioskHostLayoutGroupModel>>(parameters, cancellationToken);
        }
    }
}
