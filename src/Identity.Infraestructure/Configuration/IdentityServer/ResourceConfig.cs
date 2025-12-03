using Duende.IdentityServer.Models;

namespace Identity.Infraestructure.Configuration.IdentityServer
{
    public static class ResourceConfig
    {
        public static IEnumerable<IdentityResource> IdentityResources =>
            new IdentityResource []
            {
                new IdentityResources.OpenId(),
                new IdentityResources.Profile(),
                new IdentityResources.Email(),
                new IdentityResource(
                    name: "roles",
                    userClaims: ["role"]
                )            
            };

        public static IEnumerable<ApiScope> ApiScope => 
            new ApiScope[] { 
                new ApiScope( 
                    name: "api1",
                    displayName: "Identity",
                    userClaims: ["role", "email", "name"]
                    ) 
            };

        public static IEnumerable<Client> Clients => //Se defile la configuracion de los parametros  para obtener el token
            new Client[] 
            { 
                new Client{ 
                    ClientId="cliente01", 
                    AllowedGrantTypes =GrantTypes.ResourceOwnerPassword,
                    ClientSecrets = {   new Secret("secret".Sha256())},
                    AllowedScopes = { "api1","openid", "profile", "email", "roles" }
                }
            };
    }
}
