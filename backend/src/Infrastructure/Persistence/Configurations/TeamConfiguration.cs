using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using EncodeChallenge.Domain.Entities;

namespace EncodeChallenge.Persistence.Configurations;

public sealed class TeamConfiguration : IEntityTypeConfiguration<Team>
{
    public void Configure(EntityTypeBuilder<Team> builder)
    {
        builder.ToTable("teams");

        builder.HasKey(team => team.Id);

        builder.Property(team => team.Name)
            .HasMaxLength(120)
            .IsRequired();

        builder.HasIndex(team => team.Name)
            .IsUnique();

        builder.Property(team => team.CreatedAtUtc).IsRequired();
    }
}
