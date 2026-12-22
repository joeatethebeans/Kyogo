using Kyogo.Domain.Characters;

namespace Kyogo.Application.Persistence;

public interface IKanjiRepository
{
    public Task<Kanji> GetAsync(KanjiId kanjiId, CancellationToken cancellationToken = default);
    
    public Task<IReadOnlySet<KanjiId>> GetAllIdsAsync(CancellationToken cancellationToken = default);
    
    public Task AddRangeAsync(IEnumerable<Kanji> kanji, CancellationToken cancellationToken = default);
}