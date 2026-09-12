using Microsoft.AspNetCore.Mvc.Rendering;
using System.ComponentModel.DataAnnotations;

namespace GeekShopping.IdentityServer.Pages.Account.Create;

public class InputModel
{
    internal IEnumerable<SelectListItem> Roles = [
        new SelectListItem("Client", "Client"),
        new SelectListItem("Admin", "Admin")
    ];

    [Required]
    public string? Username { get; set; }
    public string? Email { get; set; }
    [Required]
    public string? Password { get; set; }
    public string? FirstName { get; set; }
    public string? LastName { get; set; }
    public string? RoleName { get; set; }
    public string? ReturnUrl { get; set; }
    public string? Button { get; set; }
}
