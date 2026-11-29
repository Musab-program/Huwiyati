namespace Huwiyati.Infrastructure.Persistence.Configurations;

using Huwiyati.Domain.Entities.Chatbot;
using Huwiyati.Infrastructure.Identity;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

/// <summary>
/// Entity Framework Core configuration for the <see cref="ChatConversation"/> entity.
/// </summary>
public class ChatConversationConfiguration : IEntityTypeConfiguration<ChatConversation>
{
    /// <summary>
    /// Configures table name, unique citizen user association, cascade delete rules, and query indexes.
    /// </summary>
    /// <param name="builder">The builder to configure the entity.</param>
    public void Configure(EntityTypeBuilder<ChatConversation> builder)
    {
        builder.ToTable("ChatConversations");

        builder.HasKey(c => c.Id);

        builder.Property(c => c.LastMessageAt)
            .IsRequired();

        // Enforce exactly one continuous conversation per citizen user
        builder.HasOne<ApplicationUser>()
            .WithOne()
            .HasForeignKey<ChatConversation>(c => c.UserId)
            .OnDelete(DeleteBehavior.Cascade);

        builder.HasIndex(c => c.UserId)
            .IsUnique();

        builder.HasMany(c => c.Messages)
            .WithOne(m => m.Conversation)
            .HasForeignKey(m => m.ConversationId)
            .OnDelete(DeleteBehavior.Cascade);
    }
}
