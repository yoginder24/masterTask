using MasterTask.Infrastructure.Identity;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;

namespace MasterTask.Infrastructure.Persistence;

/// <summary>
/// The EF Core database session for MasterTask.
/// Entities and DbSet properties will be added in later steps.
/// </summary>
public sealed class MasterTaskDbContext
    : IdentityDbContext<ApplicationUser, IdentityRole<Guid>, Guid>
{
    public MasterTaskDbContext(
        DbContextOptions<MasterTaskDbContext> options)
        : base(options)
    {
    }
}