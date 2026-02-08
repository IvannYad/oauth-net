using Duende.IdentityModel.Client;
using Microsoft.AspNetCore.Authentication;
using Microsoft.IdentityModel.Protocols.OpenIdConnect;

namespace Movies.Client.HttpHandlers
{
    public class AuthenticationDelegatingHandler : DelegatingHandler
    {
        private readonly IHttpContextAccessor _contextAccessor;

        //private readonly ClientCredentialsTokenRequest _clientCredentials;
        //private readonly HttpClient _identityServerClient;

        //public AuthenticationDelegatingHandler(ClientCredentialsTokenRequest clientCredentials, IHttpClientFactory clientFactory)
        //{
        //    _clientCredentials = clientCredentials;
        //    _identityServerClient = clientFactory.CreateClient("IDPClient");
        //}

        public AuthenticationDelegatingHandler(IHttpContextAccessor contextAccessor)
        {
            _contextAccessor = contextAccessor;
        }

        protected override async Task<HttpResponseMessage> SendAsync(HttpRequestMessage request, CancellationToken cancellationToken)
        {
            //var tokenResponse = await _identityServerClient.RequestClientCredentialsTokenAsync(_clientCredentials, cancellationToken);
            //if (tokenResponse.IsError)
            //    throw new HttpRequestException("Something went wrong while requesting the access token");

            //request.SetBearerToken(tokenResponse.AccessToken!);

            var accessToken = await _contextAccessor
                .HttpContext!.GetTokenAsync(OpenIdConnectParameterNames.AccessToken);

            if (!string.IsNullOrWhiteSpace(accessToken))
            {
                request.SetBearerToken(accessToken);
            }

            return await base.SendAsync(request, cancellationToken);
        }
    }
}
