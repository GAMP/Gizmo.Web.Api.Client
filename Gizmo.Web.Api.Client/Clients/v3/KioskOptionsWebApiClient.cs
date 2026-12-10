using System.Net.Http;
using System.Threading;
using System.Threading.Tasks;
using Gizmo.Server.Options;
using Gizmo.Web.Api.Models;
using Microsoft.Extensions.Options;

namespace Gizmo.Web.Api.Clients
{
    /// <summary>
    /// Kiosk options web api client.
    /// </summary>
    /// <remarks>
    /// Operator side: reads and writes <see cref="KioskOptions"/> through the kiosk endpoints of the options api.
    /// </remarks>
    [WebApiRoute("api/v3/options")]
    public sealed class KioskOptionsWebApiClient : WebApiClientBase
    {
        /// <inheritdoc cref="WebApiClientBase(HttpClient, IOptions{WebApiClientOptions}, IPayloadSerializerProvider)"/>
        public KioskOptionsWebApiClient(HttpClient httpClient, IOptions<WebApiClientOptions> options, IPayloadSerializerProvider payloadSerializerProvider) :
            base(httpClient, options, payloadSerializerProvider)
        {
        }

        /// <summary>
        /// Reads the kiosk options.
        /// </summary>
        public Task<KioskOptions> ReadAsync(CancellationToken cancellationToken = default)
        {
            var parameters = new UriParameters(["kiosk"]);
            return GetAsync<KioskOptions>(parameters, cancellationToken);
        }

        /// <summary>
        /// Reads the kiosk options with their metadata.
        /// </summary>
        public Task<StoreOptionsReadPack> ReadPackAsync(CancellationToken cancellationToken = default)
        {
            var parameters = new UriParameters(["kiosk", "pack"]);
            return GetAsync<StoreOptionsReadPack>(parameters, cancellationToken);
        }

        /// <summary>
        /// Writes the kiosk options.
        /// </summary>
        public Task<UpdateResult> WriteAsync(KioskOptions options, CancellationToken cancellationToken = default)
        {
            var parameters = new UriParameters(["kiosk"]);
            return PostAsync<UpdateResult>(parameters, options, cancellationToken);
        }
    }
}
