using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using OnlineFoodOrderSystem.Domain.Entities;

namespace OnlineFoodOrderSystem.Infrastructure.Configuration;

public class DeliveryPartnerConfiguration : IEntityTypeConfiguration<DeliveryPartner>
{
    public void Configure(EntityTypeBuilder<DeliveryPartner> builder)
    {
        throw new NotImplementedException();
    }
}
