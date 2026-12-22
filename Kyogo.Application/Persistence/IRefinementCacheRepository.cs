using Kyogo.Application.Dictionary;

namespace Kyogo.Application.Persistence;

public interface IRefinementCacheRepository
{
    public Task<RefinementCacheEntry?> GetAsync(int entrySequenceNumber, byte[] contentHash, string modelId, string promptVersion, CancellationToken cancellationToken = default);
    public Task AddAsync(RefinementCacheEntry entry, CancellationToken cancellationToken = default);
}