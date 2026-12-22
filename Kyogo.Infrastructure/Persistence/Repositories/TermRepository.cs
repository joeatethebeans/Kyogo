using Kyogo.Application.Persistence;
using Kyogo.Domain.Vocabulary;
using Microsoft.EntityFrameworkCore;

namespace Kyogo.Infrastructure.Persistence.Repositories;

public sealed class TermRepository(KyogoDbContext context) : ITermRepository
{
    public async Task<Term> GetAsync(TermId termId, CancellationToken cancellationToken = default)
        => await context.Terms.FirstOrDefaultAsync(x => x.Id == termId, cancellationToken) 
           ?? throw new TermNotFoundException(termId);

    public async Task<Term?> GetByEntrySequenceNumberAsync(int entrySequenceNumber, CancellationToken cancellationToken = default)
        => await context.Terms.FirstOrDefaultAsync(x => x.EntrySequenceNumber == entrySequenceNumber, cancellationToken);

    public async Task<IReadOnlyDictionary<int, byte[]>> GetContentHashesAsync(CancellationToken cancellationToken = default)
        => await context.Terms
            .Select(x => new { x.EntrySequenceNumber, x.ContentHash })
            .ToDictionaryAsync(x => x.EntrySequenceNumber, x => x.ContentHash, cancellationToken);

    public async Task<IReadOnlyCollection<Term>> FindByFormAsync(string written, string reading, CancellationToken cancellationToken = default)
        => await context.Terms
            .Where(x => x.RetiredInReleaseId == null 
                        && x.Forms.Any(form => form.Written == written && form.Reading == reading))
            .ToListAsync(cancellationToken);

    public async Task AddRangeAsync(IEnumerable<Term> terms, CancellationToken cancellationToken = default)
        => await context.Terms.AddRangeAsync(terms, cancellationToken);

    public async Task AddKanjiLinksAsync(IEnumerable<TermKanji> links, CancellationToken cancellationToken = default)
        => await context.TermKanji.AddRangeAsync(links, cancellationToken);
}