using Microsoft.AspNetCore.Identity;

namespace Roastery.Api.Models;

public class RoasteryUser : IdentityUser
{
    /// <summary>Links a login to a Customer row; null for staff.</summary>
    public int? CustomerId { get; set; }
}
