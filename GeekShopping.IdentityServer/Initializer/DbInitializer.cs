using Duende.IdentityModel;
using GeekShopping.IdentityServer.Configuration;
using GeekShopping.IdentityServer.Model;
using GeekShopping.IdentityServer.Model.Context;
using Microsoft.AspNetCore.Identity;
using System.Security.Claims;

namespace GeekShopping.IdentityServer.Initializer
{
    public class DbInitializer(MySQLContext context, UserManager<ApplicationUser> user, RoleManager<IdentityRole> role) : IDbInitializer
    {
        private readonly MySQLContext _context = context;
        private readonly UserManager<ApplicationUser> _user = user;
        private readonly RoleManager<IdentityRole> _role = role;

        public void Initialize()
        {
            if (_role.FindByNameAsync(IdentityConfiguration.Admin).Result != null) return;
            _role.CreateAsync(new IdentityRole(IdentityConfiguration.Admin)).GetAwaiter().GetResult();
            _role.CreateAsync(new IdentityRole(IdentityConfiguration.Client)).GetAwaiter().GetResult();

            var admin = new ApplicationUser()
            {
                UserName = "raphael-admin",
                Email = "raphael-admin@geekshopping.com",
                EmailConfirmed = true,
                PhoneNumber = "+55 (63) 12345-6789",
                FirstName = "Raphael",
                LastName = "Admin"
            };
            _user.CreateAsync(admin, "Admin@123$").GetAwaiter().GetResult();
            _user.AddToRoleAsync(admin, IdentityConfiguration.Admin).GetAwaiter().GetResult();
            var adminClaims = _user.AddClaimsAsync(admin,
            [
                new Claim(JwtClaimTypes.Name, $"{admin.FirstName} {admin.LastName}"),
                new Claim(JwtClaimTypes.GivenName, admin.FirstName),
                new Claim(JwtClaimTypes.FamilyName, admin.LastName),
                new Claim(JwtClaimTypes.Role, IdentityConfiguration.Admin)
            ]).Result;

            var client = new ApplicationUser()
            {
                UserName = "raphael-client",
                Email = "raphael-client@geekshopping.com",
                EmailConfirmed = true,
                PhoneNumber = "+55 (63) 98765-4321",
                FirstName = "Raphael",
                LastName = "Client"
            };
            _user.CreateAsync(client, "Client@123$").GetAwaiter().GetResult();
            _user.AddToRoleAsync(client, IdentityConfiguration.Client).GetAwaiter().GetResult();
            var clientClaims = _user.AddClaimsAsync(client,
            [
                new Claim(JwtClaimTypes.Name, $"{client.FirstName} {client.LastName}"),
                new Claim(JwtClaimTypes.GivenName, client.FirstName),
                new Claim(JwtClaimTypes.FamilyName, client.LastName),
                new Claim(JwtClaimTypes.Role, IdentityConfiguration.Client)
            ]).Result;
        }
    }
}
