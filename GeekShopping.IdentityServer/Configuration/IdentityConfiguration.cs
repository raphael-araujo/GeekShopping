using Duende.IdentityServer;
using Duende.IdentityServer.Models;

namespace GeekShopping.IdentityServer.Configuration
{
    public class IdentityConfiguration
    {
        public const string Admin = "Admin";
        public const string Client = "Client";

        public static IEnumerable<IdentityResource> IdentityResources =>
        [
            new IdentityResources.OpenId(),
            new IdentityResources.Email(),
            new IdentityResources.Profile(),
            new IdentityResource(
                name: "roles",
                displayName: "User Roles",
                userClaims: ["role"]
            )
        ];

        public static IEnumerable<ApiScope> ApiScopes =>
        [
            new ApiScope("geek_shopping", "GeekShopping Server"),
            new ApiScope(name: "read",   displayName: "Read data."),
            new ApiScope(name: "write",  displayName: "Write data."),
            new ApiScope(name: "delete", displayName: "Delete data.")
        ];

        public static IEnumerable<Client> Clients =>
        [
            new Client
            {
                ClientId = "client",
                ClientSecrets = [new Secret("my_super_secret".Sha256())],
                AllowedGrantTypes = GrantTypes.ClientCredentials,
                AllowedScopes = ["read", "write", "profile"]
            },
            new Client
            {
                ClientId = "geek_shopping",
                ClientSecrets = [new Secret("my_super_secret".Sha256())],
                AllowedGrantTypes = GrantTypes.Code,
                RedirectUris = ["https://localhost:4430/signin-oidc"],
                PostLogoutRedirectUris = ["https://localhost:4430/signout-callback-oidc"],
                AllowedScopes =
                [
                    IdentityServerConstants.StandardScopes.OpenId,
                    IdentityServerConstants.StandardScopes.Profile,
                    IdentityServerConstants.StandardScopes.Email,
                    "roles",
                    "geek_shopping"
                ],
                AlwaysIncludeUserClaimsInIdToken = true
            }
        ];
    }
}
