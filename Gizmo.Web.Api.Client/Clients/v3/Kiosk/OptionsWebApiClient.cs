using System.Net.Http;
using System.Threading;
using System.Threading.Tasks;
using Gizmo.Web.Api.Clients;
using Gizmo.Web.Api.Models;
using Microsoft.Extensions.Options;

namespace Gizmo.Web.Api.Kiosk.Clients
{
    /// <summary>
    /// Kiosk options web api client.
    /// </summary>
    [WebApiRoute("api/kiosk/v3/options")]
    public sealed class OptionsWebApiClient : WebApiClientBase
    {
        public OptionsWebApiClient(HttpClient httpClient, IOptions<WebApiClientOptions> options, IPayloadSerializerProvider payloadSerializerProvider) :
            base(httpClient, options, payloadSerializerProvider)
        {
        }

        /// <summary>
        /// Gets culture and currency settings, also checks the kiosk key.
        /// </summary>
        public Task<KioskCultureModel> GetCultureAsync(CancellationToken cancellationToken = default)
        {
            var parameters = new UriParameters(["culture"]);
            return GetAsync<KioskCultureModel>(parameters, cancellationToken);
        }
    }
}
