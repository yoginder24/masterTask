using Microsoft.AspNetCore.Identity;

namespace MasterTask.Infrastructure.Identity;

/// <summary>
/// Represents a person who can sign in to MasterTask.
/// Additional profile fields will be introduced with the user-management feature.
/// </summary>
public sealed class ApplicationUser : IdentityUser<Guid>
{
}
