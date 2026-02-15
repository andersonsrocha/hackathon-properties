using HackathonProperties.Domain.Models;
using Microsoft.EntityFrameworkCore;

namespace HackathonProperties.Data;

public class HackathonPropertiesContext(DbContextOptions<HackathonPropertiesContext> options) : DbContext(options)
{
    public DbSet<Property> Properties { get; set; } = null!;
    public DbSet<Plot> Plots { get; set; } = null!;
    
    protected override void OnModelCreating(ModelBuilder builder)
    {
        base.OnModelCreating(builder);
        builder.ApplyConfigurationsFromAssembly(typeof(HackathonPropertiesContext).Assembly);
    }
}