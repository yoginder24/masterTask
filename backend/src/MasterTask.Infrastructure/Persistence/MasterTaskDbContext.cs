using MasterTask.Domain.Entities;
using MasterTask.Infrastructure.Identity;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;
using MasterTask.Application.Interfaces;




namespace MasterTask.Infrastructure.Persistence;

public sealed class MasterTaskDbContext
   : IdentityDbContext<ApplicationUser, IdentityRole<Guid>, Guid>,
    IApplicationDbContext
{
    public MasterTaskDbContext(
        DbContextOptions<MasterTaskDbContext> options)
        : base(options)
    {
    }

    // MasterTask tables
    public DbSet<Project> Projects => Set<Project>();

    public DbSet<ProjectMember> ProjectMembers => Set<ProjectMember>();

    public DbSet<TaskItem> TaskItems => Set<TaskItem>();

    public DbSet<RefreshToken> RefreshTokens => Set<RefreshToken>();

    public DbSet<Comment> Comments => Set<Comment>();

    public DbSet<TaskItem> Tasks => Set<TaskItem>();

    protected override void OnModelCreating(ModelBuilder builder)
    {
        base.OnModelCreating(builder);

        // Automatically load all entity configurations.
        builder.ApplyConfigurationsFromAssembly(
            typeof(MasterTaskDbContext).Assembly);
    }
}