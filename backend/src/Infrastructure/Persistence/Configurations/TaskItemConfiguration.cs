using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using EncodeChallenge.Domain.Entities;

namespace EncodeChallenge.Persistence.Configurations;

public sealed class TaskItemConfiguration : IEntityTypeConfiguration<TaskItem>
{
    public void Configure(EntityTypeBuilder<TaskItem> builder)
    {
        builder.ToTable("tasks");

        builder.HasKey(task => task.Id);

        builder.Property(task => task.Title)
            .HasMaxLength(160)
            .IsRequired();

        builder.Property(task => task.Description)
            .HasMaxLength(1000);

        builder.Property(task => task.Status)
            .HasConversion<string>()
            .HasMaxLength(32)
            .IsRequired();

        builder.HasOne(task => task.Team)
            .WithMany(team => team.Tasks)
            .HasForeignKey(task => task.TeamId)
            .OnDelete(DeleteBehavior.Restrict);

        builder.HasOne(task => task.CreatedByUser)
            .WithMany(user => user.CreatedTasks)
            .HasForeignKey(task => task.CreatedByUserId)
            .OnDelete(DeleteBehavior.Restrict);

        builder.HasIndex(task => task.TeamId);
        builder.HasIndex(task => task.CreatedByUserId);
    }
}
