using HackathonProperties.Domain.Interfaces;
using HackathonProperties.Domain.Models;
using Microsoft.EntityFrameworkCore;

namespace HackathonProperties.Data.Repositories;

public class PropertyRepository(HackathonPropertiesContext context) : Repository<Property>(context), IPropertyRepository
{
    public new Property? Find(Guid id)
        => _dbSet.AsNoTracking()
            .Include(x => x.Plots)
            .SingleOrDefault(x => x.Id == id);

    public new async Task<Property?> FindAsync(Guid id, CancellationToken cancellationToken)
        => await _dbSet.AsNoTracking()
            .Include(x => x.Plots)
            .SingleOrDefaultAsync(x => x.Id == id, cancellationToken);

    public new IEnumerable<Property> Find()
        => _dbSet.AsNoTracking()
            .Include(x => x.Plots)
            .ToList();

    public new async Task<IEnumerable<Property>> FindAsync(CancellationToken cancellationToken)
        => await _dbSet.AsNoTracking()
            .Include(x => x.Plots)
            .ToListAsync(cancellationToken);
}