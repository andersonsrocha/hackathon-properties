using HackathonProperties.Domain.Models;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace HackathonProperties.Data.Configurations;

public class PropertyConfig : EntityConfig<Property>
{
    protected override void Map(EntityTypeBuilder<Property> builder)
    {
        builder.Property(p => p.Size)
            .HasPrecision(18, 2);
        
        builder.HasMany(p => p.Plots)
            .WithOne(p => p.Property)
            .HasForeignKey(p => p.PropertyId)
            .OnDelete(DeleteBehavior.Cascade);
    }
}