using HackathonProperties.Domain.Models;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace HackathonProperties.Data.Configurations;

public class PlotConfig : EntityConfig<Plot>
{
    protected override void Map(EntityTypeBuilder<Plot> builder)
    {
        builder.Property(p => p.Crop)
            .HasConversion<int>();
    }
}