using System.Collections.Generic;
using System.Net.Http;
using System.Threading;
using System.Threading.Tasks;
using Gizmo.Web.Api.Clients;
using Gizmo.Web.Api.Models;
using Microsoft.Extensions.Options;

namespace Gizmo.Web.Api.User.Clients
{
    [WebApiRoute("api/user/v3/profile")]
    public sealed class ProfileWebApiClient : WebApiClientBase
    {
        public ProfileWebApiClient(HttpClient httpClient, IOptions<WebApiClientOptions> options, IPayloadSerializerProvider payloadSerializerProvider) :
            base(httpClient, options, payloadSerializerProvider)
        {
        }

        public Task<UserProfileModel> GetAsync(CancellationToken cancellationToken = default)
        {
            var parameters = new UriParameters();
            return GetAsync<UserProfileModel>(parameters, cancellationToken);
        }

        /// <summary>
        /// Gets the current user's profile and includes the profile picture when available.
        /// </summary>
        public Task<UserProfileModel> GetWithPictureAsync(CancellationToken cancellationToken = default)
        {
            var query = new Dictionary<string, string> { ["includePicture"] = "true" };
            var parameters = new UriParameters([], query);
            return GetAsync<UserProfileModel>(parameters, cancellationToken);
        }

        public Task<UserModelRequiredInfo> GetRequiredInfoAsync(CancellationToken cancellationToken = default)
        {
            var parameters = new UriParameters(["requiredinfo"]);
            return GetAsync<UserModelRequiredInfo>(parameters, cancellationToken);
        }

        public Task<UpdateResult> UpdateAsync(UserProfileModelUserUpdate model, CancellationToken cancellationToken = default)
        {
            var parameters = new UriParameters();
            return PutAsync<UpdateResult>(parameters, model, cancellationToken);
        }

        /// <summary>
        /// Changes the password of the current user.
        /// </summary>
        public Task<UpdateResult> ChangePasswordAsync(UserPasswordChangeModel model, CancellationToken cancellationToken = default)
        {
            var parameters = new UriParameters(["password"]);
            return PutAsync<UpdateResult>(parameters, model, cancellationToken);
        }

        /// <summary>
        /// Changes the username of the current user.
        /// </summary>
        public Task<UpdateResult> ChangeUsernameAsync(UserRenameModel model, CancellationToken cancellationToken = default)
        {
            var parameters = new UriParameters(["username"]);
            return PutAsync<UpdateResult>(parameters, model, cancellationToken);
        }

        /// <summary>
        /// Deletes the current user account (soft delete).
        /// </summary>
        public Task<DeleteResult> DeleteAsync(CancellationToken cancellationToken = default)
        {
            var parameters = new UriParameters();
            return DeleteAsync<DeleteResult>(parameters, cancellationToken);
        }
    }
}
