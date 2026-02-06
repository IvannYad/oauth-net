using Duende.IdentityModel;
using Duende.IdentityServer;
using Duende.IdentityServer.Models;
using Duende.IdentityServer.Test;
using System.Security.Claims;

namespace IdentityServer
{
    public class Config
    {
        public static IEnumerable<Client> Clients =>
            [
                new Client()
                {
                    ClientId = "movieClient",
                    AllowedGrantTypes = GrantTypes.ClientCredentials,
                    ClientSecrets = {
                        new Secret("secret".Sha256())
                    },
                    AllowedScopes = { "movieApi" }
                },
                new Client()
                {
                    ClientId = "movies_mvc_client",
                    ClientName = "Movies MVC Web App",
                    AllowedGrantTypes = GrantTypes.Code,
                    AllowRememberConsent = false,
                    RedirectUris = [
                        "https://localhost:5003/signin-oidc"
                    ],
                    PostLogoutRedirectUris = [
                        "https://localhost:5003/signout-callback-oidc"
                    ],
                    ClientSecrets = {
                        new Secret("secret".Sha256())
                    },
                    AllowedScopes =
                    { 
                        IdentityServerConstants.StandardScopes.OpenId,
                        IdentityServerConstants.StandardScopes.Profile,
                    }
                }
            ];

        public static IEnumerable<ApiScope> ApiScopes =>
            [
                new ApiScope("movieApi", "Movie API")
            ];

        public static IEnumerable<ApiResource> ApiResources =>
            [
                
            ];

        public static IEnumerable<IdentityResource> IdentityResources =>
            [
                new IdentityResources.OpenId(),
                new IdentityResources.Profile()
            ];

        public static List<TestUser> TestUsers =>
            [
                new TestUser()
                {
                    SubjectId = Guid.NewGuid().ToString(),
                    Username = "ivan",
                    Password = "ivan",
                    Claims = [
                        new Claim(JwtClaimTypes.GivenName, "ivan"),
                        new Claim(JwtClaimTypes.FamilyName, "yadchyshyn")
                    ]
                }
            ];
    }
}
