using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Microsoft.EntityFrameworkCore;
using TodoApp.Domain.Entities;

namespace TodoApp.Infrastructure.Persistence.Configurations
{
    public class TodoItemConfiguration : IEntityTypeConfiguration<TodoItem>
    {
        public void Configure(EntityTypeBuilder<TodoItem> builder)
        {
            // Table name
            builder.ToTable("TodoItems");

            // Primary key
            builder.HasKey(t => t.Id);

            // Properties
            builder.Property(t => t.Id)
                .ValueGeneratedOnAdd();

            builder.Property(t => t.Title)
                .IsRequired()
                .HasMaxLength(200);

            builder.Property(t => t.Description)
                .HasMaxLength(1000)
                .IsRequired(false); // Nullable

            builder.Property(t => t.IsCompleted)
                .IsRequired()
                .HasDefaultValue(false);

            builder.Property(t => t.CreatedAt)
                .IsRequired();

            builder.Property(t => t.CompletedAt)
                .IsRequired(false); // Nullable

            // Indexes (optional - improves query performance)
            builder.HasIndex(t => t.IsCompleted)
                .HasDatabaseName("IX_TodoItems_IsCompleted");

            builder.HasIndex(t => t.CreatedAt)
                .HasDatabaseName("IX_TodoItems_CreatedAt");
        }
    }
}
