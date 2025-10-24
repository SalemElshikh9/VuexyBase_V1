using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using VuexyBase.Domain.Entities.Finanical;

namespace VuexyBase.Application.Persistence.Configurations
{
    public class TransferRequestConfiguration : IEntityTypeConfiguration<TransferRequest>
    {
        public void Configure(EntityTypeBuilder<TransferRequest> builder)
        {
            builder.HasOne(tr => tr.Provider)
                .WithMany()
                .HasForeignKey(tr => tr.ProviderId)
                .OnDelete(DeleteBehavior.NoAction);
        }
    }
}
