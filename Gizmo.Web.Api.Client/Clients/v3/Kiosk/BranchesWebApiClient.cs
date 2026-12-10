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
    /// Kiosk branches web api client.
    /// </summary>
    [WebApiRoute("api/kiosk/v3/branches")]
    public sealed class BranchesWebApiClient : WebApiClientBase
    {
        public BranchesWebApiClient(HttpClient httpClient, IOptions<WebApiClientOptions> options, IPayloadSerializerProvider payloadSerializerProvider) :
            base(httpClient, options, payloadSerializerProvider)
        {
        }

        /// <summary>
        /// Gets active branches.
        /// </summary>
        public Task<IEnumerable<KioskBranchModel>> GetAsync(CancellationToken cancellationToken = default)
        {
            return GetAsync<IEnumerable<KioskBranchModel>>(UriParameters.Empty, cancellationToken);
        }
    }
}
