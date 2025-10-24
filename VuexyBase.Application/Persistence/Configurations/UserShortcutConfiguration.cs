using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using VuexyBase.Domain.Entities;

namespace VuexyBase.Application.Persistence.Configurations
{
    public class UserShortcutConfiguration : IEntityTypeConfiguration<UserShortcut>
    {
        public void Configure(EntityTypeBuilder<UserShortcut> builder)
        {
            builder.HasOne(us => us.User)
                .WithMany()
                .HasForeignKey(us => us.UserId)
                .OnDelete(DeleteBehavior.NoAction);
        }
    }
}
