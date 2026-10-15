using Glossary.Application.Abstractions;
using Glossary.Domain.Entities;
using Microsoft.EntityFrameworkCore;

namespace Glossary.Infrastructure.Persistence;

public class GlossaryDbContext : DbContext, IApplicationDbContext
{
    public GlossaryDbContext(DbContextOptions<GlossaryDbContext> options): base(options)
    {
    }

    public DbSet<GlossaryTerm> GlossaryTerms => Set<GlossaryTerm>();
    public DbSet<Author> Authors => Set<Author>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        modelBuilder.Entity<GlossaryTerm>(entity =>
        {
            entity.HasKey(x => x.Id);

            entity.Property(x => x.Term)
                .IsRequired()
                .HasMaxLength(200);

            entity.Property(x => x.Definition)
                .IsRequired()
                .HasMaxLength(4000);

            entity.Property(x => x.Status)
                .IsRequired()
                .HasConversion<string>()
                .HasMaxLength(20);

            entity.Property(x => x.CreatedByUserId)
                .IsRequired();

            entity.Property(x => x.CreatedAt)
                .IsRequired();

            entity.HasQueryFilter(x => !x.IsDeleted);

            entity.HasIndex(x => x.Term);
        });

        modelBuilder.Entity<Author>(entity =>
        {
            entity.HasKey(x => x.Id);

            entity.Property(x => x.Email)
                .IsRequired()
                .HasMaxLength(256);

            entity.HasIndex(x => x.Email)
                .IsUnique();

            entity.Property(x => x.PasswordHash)
                .IsRequired()
                .HasMaxLength(500);

            entity.Property(x => x.CreatedAt)
                .IsRequired();
        });
    }
}
