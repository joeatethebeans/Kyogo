using Kyogo.Domain.Dictionary;

namespace Kyogo.Application.Persistence;

public interface IDictionaryReleaseRepository
{
    public Task<DictionaryRelease?> GetLatestAsync(CancellationToken cancellationToken = default);
    public Task AddAsync(DictionaryRelease release, CancellationToken cancellationToken = default);
}