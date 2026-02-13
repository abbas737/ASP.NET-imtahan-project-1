using ASP.NET_16_TaskFlow_with_ownership.Models;
using Microsoft.AspNetCore.Identity;

namespace ASP.NET_16_TaskFlow_with_ownership.Models;

public class ApplicationUser : IdentityUser
{
   public string FirstName { get; set; } = string.Empty;

    public string LastName { get; set; } = string.Empty;

    public DateTimeOffset CreatedAt { get; set; }
    public DateTimeOffset? UpdatedAt { get; set; } = null;

    public ICollection<ProjectMember> projectMemberships { get; set; } = new List<ProjectMember>();
}
