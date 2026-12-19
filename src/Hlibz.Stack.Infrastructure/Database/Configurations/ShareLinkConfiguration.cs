using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Hlibz.Stack.Infrastructure.Database.Configurations;

internal sealed class ShareLinkConfiguration : IEntityTypeConfiguration<ShareLink>
{
    public void Configure(EntityTypeBuilder<ShareLink> builder)
    {
        builder.HasKey(link => link.Id);
        builder.Property(link => link.Token).HasMaxLength(ShareLink.TokenLength);
        builder.HasIndex(link => link.Token).IsUnique();

        // A list's links go with it, and don't stamp it: sharing a list doesn't change it.
        builder.HasOne<TodoList>()
            .WithMany()
            .HasForeignKey(link => link.TodoListId)
            .OnDelete(DeleteBehavior.Cascade);
    }
}
