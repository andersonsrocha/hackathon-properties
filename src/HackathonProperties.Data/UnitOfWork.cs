using HackathonProperties.Domain.Interfaces;

namespace HackathonProperties.Data;

public sealed class UnitOfWork(HackathonPropertiesContext propertiesContext) : IUnitOfWork
{
    public async Task<bool> CommitAsync(CancellationToken cancellationToken)
        => await propertiesContext.SaveChangesAsync(cancellationToken) > 0;
}