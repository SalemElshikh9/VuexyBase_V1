using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using VuexyBase.Domain.Entities.Chats;
using VuexyBase.Domain.Entities.Favorites;
using VuexyBase.Domain.Entities.General;
using VuexyBase.Domain.Entities.Notifications;
using VuexyBase.Domain.Entities.Rates;
using VuexyBase.Domain.Entities.Identities;

namespace VuexyBase.Application.Persistence.Configurations
{
    public class ApplicationDbUserConfiguration : IEntityTypeConfiguration<ApplicationDbUser>
    {
        public void Configure(EntityTypeBuilder<ApplicationDbUser> builder)
        {
            // Configure Room relationships to prevent cascade cycles
            builder.HasMany(u => u.SenderRooms)
                .WithOne(r => r.Sender)
                .HasForeignKey(r => r.SenderId)
                .OnDelete(DeleteBehavior.NoAction);

            builder.HasMany(u => u.ReceiverRooms)
                .WithOne(r => r.Receiver)
                .HasForeignKey(r => r.ReceiverId)
                .OnDelete(DeleteBehavior.NoAction);

            // Configure UserNotification relationship
            builder.HasMany(u => u.UserNotifications)
                .WithOne(un => un.User)
                .HasForeignKey(un => un.UserId)
                .OnDelete(DeleteBehavior.NoAction);

            // Configure DeviceToken relationship
            builder.HasMany(u => u.DeviceTokens)
                .WithOne(dt => dt.User)
                .HasForeignKey(dt => dt.UserId)
                .OnDelete(DeleteBehavior.NoAction);

            // Configure UserFavorite relationships
            builder.HasMany(u => u.User1Favorites)
                .WithOne(uf => uf.User1)
                .HasForeignKey(uf => uf.UserId1)
                .OnDelete(DeleteBehavior.NoAction);

            builder.HasMany(u => u.User2Favorites)
                .WithOne(uf => uf.User2)
                .HasForeignKey(uf => uf.UserId2)
                .OnDelete(DeleteBehavior.NoAction);

            // Configure UserRate relationships
            builder.HasMany(u => u.User1Rates)
                .WithOne(ur => ur.User1)
                .HasForeignKey(ur => ur.UserId1)
                .OnDelete(DeleteBehavior.NoAction);

            builder.HasMany(u => u.User2Rates)
                .WithOne(ur => ur.User2)
                .HasForeignKey(ur => ur.UserId2)
                .OnDelete(DeleteBehavior.NoAction);
        }
    }
}
