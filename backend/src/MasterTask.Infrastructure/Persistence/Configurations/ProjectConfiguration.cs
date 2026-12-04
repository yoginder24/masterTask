using MasterTask.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using MasterTask.Infrastructure.Identity;

namespace MasterTask.Infrastructure.Persistence.Configurations;

public sealed class ProjectConfiguration : IEntityTypeConfiguration<Project>
{
    public void Configure(EntityTypeBuilder<Project> builder)
    {
        // Every project must have an owner.
        builder.HasOne<ApplicationUser>()
             .WithMany()
             .HasForeignKey(p => p.OwnerId)
             .OnDelete(DeleteBehavior.Restrict);

        builder.ToTable("Projects");

        builder.HasKey(p => p.Id);

        builder.Property(p => p.Name)
            .IsRequired()
            .HasMaxLength(150);

        builder.Property(p => p.Description)
            .HasMaxLength(1000);

        builder.Property(p => p.OwnerId)
            .IsRequired();

        builder.Property(p => p.IsArchived)
            .HasDefaultValue(false);

        builder.HasIndex(p => p.OwnerId);

        builder.HasIndex(p => p.Name);
    }
}