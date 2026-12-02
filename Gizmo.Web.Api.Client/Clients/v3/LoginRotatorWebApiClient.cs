using Microsoft.Extensions.Options;
using System.Net.Http;
using System.Threading;
using System.Threading.Tasks;

using Gizmo.Web.Api.Models;

namespace Gizmo.Web.Api.Clients
{
    [WebApiRoute("api/v3/loginrotator")]
    public sealed class LoginRotatorWebApiClient : WebApiClientBase
    {
        public LoginRotatorWebApiClient(HttpClient httpClient, IOptions<WebApiClientOptions> options, IPayloadSerializerProvider payloadSerializerProvider) :
            base(httpClient, options, payloadSerializerProvider)
        {
        }

        public Task<LoginRotatorFolderPickModel> PickFolderAsync(string? path, CancellationToken cancellationToken = default)
        {
            var parameters = new UriParameters(["pick"]);
            return PostAsync<LoginRotatorFolderPickModel>(parameters, new LoginRotatorPathQueryModel { Path = path }, cancellationToken);
        }
    }
}
