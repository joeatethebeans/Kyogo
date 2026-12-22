using Kyogo.Application.Persistence;
using Kyogo.Domain.Dictionary;
using Microsoft.EntityFrameworkCore;

namespace Kyogo.Infrastructure.Persistence.Repositories;

public sealed class DictionaryReleaseRepository(KyogoDbContext context) : IDictionaryReleaseRepository
{
    public async Task<DictionaryRelease?> GetLatestAsync(CancellationToken cancellationToken = default)
        => await context.DictionaryReleases
            .OrderByDescending(x => x.JmdictDate)
            .ThenByDescending(x => x.ImportedAt)
            .FirstOrDefaultAsync(cancellationToken);

    public async Task AddAsync(DictionaryRelease release, CancellationToken cancellationToken = default)
        => await context.DictionaryReleases.AddAsync(release, cancellationToken);
}