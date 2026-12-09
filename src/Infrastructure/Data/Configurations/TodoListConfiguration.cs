using CleanArchitecture.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace CleanArchitecture.Infrastructure.Data.Configurations;

public class TodoListConfiguration : IEntityTypeConfiguration<TodoList>
{
    public void Configure(EntityTypeBuilder<TodoList> builder)
    {
        builder.HasKey(e => e.Id);

        builder.Property(e => e.Id)
            .UseGuidV7();

        builder.Property(e => e.Title)
            .HasMaxLength(200)
            .IsRequired();

        builder.OwnsOne(e => e.Colour);

        builder.OwnsOne(e => e.Audit, new AuditabilityConfiguration<TodoList>());

        builder.HasConcurrencyToken(e => e.ConcurrencyToken);
    }
}
