using Kyogo.Domain.Vocabulary;

namespace Kyogo.Application.Persistence;

public interface ITermRepository
{
    public Task<Term> GetAsync(TermId termId, CancellationToken cancellationToken = default);
    
    public Task<Term?> GetByEntrySequenceNumberAsync(int entrySequenceNumber, CancellationToken cancellationToken = default);
    
    public Task<IReadOnlyDictionary<int, byte[]>> GetContentHashesAsync(CancellationToken cancellationToken = default);
    
    public Task<IReadOnlyCollection<Term>> FindByFormAsync(string written, string reading, CancellationToken cancellationToken = default);
    
    public Task AddRangeAsync(IEnumerable<Term> terms, CancellationToken cancellationToken = default);
    
    public Task AddKanjiLinksAsync(IEnumerable<TermKanji> links, CancellationToken cancellationToken = default);
}