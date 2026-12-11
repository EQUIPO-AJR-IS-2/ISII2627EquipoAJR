using Microsoft.AspNetCore.Identity;

namespace AppForSEII.Web.Data;

public class ApplicationUser : IdentityUser
{
    public string? Name { get; set; }
    public string? Surname { get; set; }
    public string? Dni { get; set; }
}