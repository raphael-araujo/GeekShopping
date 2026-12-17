using Duende.IdentityServer;
using Duende.IdentityServer.Models;
using GeekShopping.IdentityServer.Configuration;
using GeekShopping.IdentityServer.Pages;
using System.ComponentModel.DataAnnotations;

namespace GeekShopping.IdentityServer.Tests;

public class IdentityConfigurationTests
{
    [Fact]
    public void IdentityResources_ContainOpenIdEmailProfileAndRoles()
    {
        var resources = IdentityConfiguration.IdentityResources.ToList();

        Assert.Contains(resources, resource => resource.Name == IdentityServerConstants.StandardScopes.OpenId);
        Assert.Contains(resources, resource => resource.Name == IdentityServerConstants.StandardScopes.Email);
        Assert.Contains(resources, resource => resource.Name == IdentityServerConstants.StandardScopes.Profile);
        Assert.Contains(resources, resource => resource.Name == "roles");
    }

    [Fact]
    public void ApiScopes_ContainGeekShoppingAndCrudScopes()
    {
        var scopes = IdentityConfiguration.ApiScopes.Select(scope => scope.Name).ToArray();

        Assert.Contains("geek_shopping", scopes);
        Assert.Contains("read", scopes);
        Assert.Contains("write", scopes);
        Assert.Contains("delete", scopes);
    }

    [Fact]
    public void Clients_ContainWebAndClientCredentialsClients()
    {
        var clients = IdentityConfiguration.Clients.ToList();

        var webClient = Assert.Single(clients, client => client.ClientId == "geek_shopping");
        Assert.True(webClient.AllowedGrantTypes.SequenceEqual(GrantTypes.Code));
        Assert.Contains(IdentityServerConstants.StandardScopes.OpenId, webClient.AllowedScopes);
        Assert.Contains("geek_shopping", webClient.AllowedScopes);
        Assert.Equal("https://localhost:4430/signin-oidc", webClient.RedirectUris.Single());

        var machineClient = Assert.Single(clients, client => client.ClientId == "client");
        Assert.True(machineClient.AllowedGrantTypes.SequenceEqual(GrantTypes.ClientCredentials));
        Assert.Contains("read", machineClient.AllowedScopes);
        Assert.Contains("write", machineClient.AllowedScopes);
    }

    [Fact]
    public void TestUsers_ContainAliceAndBob()
    {
        var users = TestUsers.Users;

        Assert.Contains(users, user => user.Username == "alice" && user.Password == "alice");
        Assert.Contains(users, user => user.Username == "bob" && user.Password == "bob");
        Assert.All(users, user => Assert.False(string.IsNullOrWhiteSpace(user.SubjectId)));
    }

    [Fact]
    public void LoginInput_WithUsernameAndPassword_IsValid()
    {
        var input = new Pages.Account.Login.InputModel
        {
            Username = "alice",
            Password = "alice"
        };

        AssertValidationSucceeds(input);
    }

    [Fact]
    public void LoginInput_WithoutCredentials_IsInvalid()
    {
        var input = new Pages.Account.Login.InputModel();
        var results = Validate(input);

        Assert.Contains(results, result => result.MemberNames.Contains(nameof(input.Username)));
        Assert.Contains(results, result => result.MemberNames.Contains(nameof(input.Password)));
    }

    [Fact]
    public void CreateInput_WithUsernameAndPassword_IsValid()
    {
        var input = new Pages.Account.Create.InputModel
        {
            Username = "new-user",
            Password = "Password@123"
        };

        AssertValidationSucceeds(input);
    }

    [Fact]
    public void CreateInput_WithoutUsernameAndPassword_IsInvalid()
    {
        var input = new Pages.Account.Create.InputModel();
        var results = Validate(input);

        Assert.Contains(results, result => result.MemberNames.Contains(nameof(input.Username)));
        Assert.Contains(results, result => result.MemberNames.Contains(nameof(input.Password)));
    }

    private static void AssertValidationSucceeds(object model)
    {
        Assert.Empty(Validate(model));
    }

    private static List<ValidationResult> Validate(object model)
    {
        var results = new List<ValidationResult>();
        Validator.TryValidateObject(model, new ValidationContext(model), results, validateAllProperties: true);
        return results;
    }
}
