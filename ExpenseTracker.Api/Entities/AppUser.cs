using Microsoft.AspNetCore.Identity;

namespace ExpenseTracker.Api.Entities;

public class AppUser : IdentityUser
{
    public string? FullName {get; set;}
}
