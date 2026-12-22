using Kyogo.Application.Dictionary;
using Kyogo.Application.Persistence;
using Microsoft.EntityFrameworkCore;

namespace Kyogo.Infrastructure.Persistence.Repositories;

public sealed class RefinementCacheRepository(KyogoDbContext context) : IRefinementCacheRepository
{
    public async Task<RefinementCacheEntry?> GetAsync(int entrySequenceNumber, byte[] contentHash, string modelId, string promptVersion, CancellationToken cancellationToken = default)
        => await context.RefinementCache.FirstOrDefaultAsync(x =>
            x.EntrySequenceNumber == entrySequenceNumber
            && x.ContentHash == contentHash
            && x.ModelId == modelId
            && x.PromptVersion == promptVersion, cancellationToken);

    public async Task AddAsync(RefinementCacheEntry entry, CancellationToken cancellationToken = default)
        => await context.RefinementCache.AddAsync(entry, cancellationToken);
}