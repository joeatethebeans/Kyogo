using Kyogo.Application.Persistence;
using Kyogo.Domain.Characters;
using Kyogo.Domain.Decks;
using Kyogo.Domain.Users;
using Kyogo.Domain.Vocabulary;
using Microsoft.EntityFrameworkCore;

namespace Kyogo.Infrastructure.Persistence.Repositories;

public sealed class DeckRepository(KyogoDbContext context) : IDeckRepository
{
    public async Task<Deck> GetAsync(DeckId deckId, CancellationToken cancellationToken = default)
        => await context.Decks.FirstOrDefaultAsync(x => x.Id == deckId, cancellationToken)
           ??  throw new DeckNotFoundException(deckId);

    public async Task<IReadOnlyCollection<Deck>> GetManyAsync(IEnumerable<DeckId> deckIds, CancellationToken cancellationToken = default)
        => await context.Decks.Where(x => deckIds.Contains(x.Id)).ToListAsync(cancellationToken);

    public async Task<IReadOnlyCollection<Deck>> GetSubDecksAsync(DeckId deckId, CancellationToken cancellationToken = default)
        => await context.Decks.OfType<SubDeck>().Where(x => x.ParentId == deckId).ToListAsync(cancellationToken);

    public async Task<IReadOnlyCollection<Deck>> GetSubDecksOfManyAsync(IEnumerable<DeckId> deckIds, CancellationToken cancellationToken = default)
        => await context.Decks.OfType<SubDeck>().Where(x => deckIds.Contains(x.ParentId)).ToListAsync(cancellationToken);

    public async Task<IReadOnlyCollection<Deck>> GetAllByUserAsync(UserId userId, CancellationToken cancellationToken = default)
        => await context.Decks.Where(x => x.OwnerId == userId).ToListAsync(cancellationToken);

    public async Task<IReadOnlyCollection<Deck>> GetAllUnownedAsync(CancellationToken cancellationToken = default)
        => await context.Decks.Where(x => x.OwnerId == null).ToListAsync(cancellationToken);

    public async Task<IReadOnlyList<TermId>> GetTermIdsAsync(DeckId deckId, CancellationToken cancellationToken = default)
        => await context.DeckTerms
            .Where(x => x.DeckId == deckId)
            .OrderBy(x => x.Position)
            .Select(x => x.TermId)
            .ToListAsync(cancellationToken);

    public async Task<IReadOnlySet<TermId>> GetTermIdsForDecksAsync(IEnumerable<DeckId> deckIds, bool includeSubDecks, CancellationToken cancellationToken = default)
    {
        IQueryable<DeckId> matchingDeckIds = GetMatchingDeckIds(deckIds, includeSubDecks);
        List<TermId> termIds = await context.DeckTerms
            .Where(x => matchingDeckIds.Contains(x.DeckId))
            .Select(x => x.TermId)
            .Distinct()
            .ToListAsync(cancellationToken);
        return termIds.ToHashSet();
    }

    public async Task<IReadOnlyList<KanjiId>> GetKanjiIdsAsync(DeckId deckId, CancellationToken cancellationToken = default)
        => await context.DeckKanji
            .Where(x => x.DeckId == deckId)
            .OrderBy(x => x.Position)
            .Select(x => x.KanjiId)
            .ToListAsync(cancellationToken);

    public async Task<IReadOnlySet<KanjiId>> GetKanjiIdsForDecksAsync(IEnumerable<DeckId> deckIds, bool includeSubDecks, CancellationToken cancellationToken = default)
    {
        IQueryable<DeckId> matchingDeckIds = GetMatchingDeckIds(deckIds, includeSubDecks);
        List<KanjiId> kanjiIds = await context.DeckKanji
            .Where(x => matchingDeckIds.Contains(x.DeckId))
            .Select(x => x.KanjiId)
            .Distinct()
            .ToListAsync(cancellationToken);
        return kanjiIds.ToHashSet();
    }

    public async Task AddAsync(Deck deck, CancellationToken cancellationToken = default)
        => await context.Decks.AddAsync(deck, cancellationToken);

    public Task RemoveAsync(Deck deck, CancellationToken cancellationToken = default)
    {
        context.Remove(deck);
        return Task.CompletedTask;
    }

    public Task UpdateAsync(Deck deck, CancellationToken cancellationToken = default)
    {
        context.Decks.Update(deck);
        return  Task.CompletedTask;
    }

    public async Task SetTermsAsync(DeckId deckId, IReadOnlyList<TermId> orderedTerms, CancellationToken cancellationToken = default)
    {
        Dictionary<TermId, DeckTerm> existingEntries = await context.DeckTerms
            .Where(x => x.DeckId == deckId)
            .ToDictionaryAsync(x => x.TermId, cancellationToken);

        for (int position = 0; position < orderedTerms.Count; position++)
        {
            TermId termId = orderedTerms[position];
            if (existingEntries.Remove(termId, out DeckTerm? existingEntry))
                existingEntry.Position = position;
            else
                await context.DeckTerms.AddAsync(new DeckTerm { DeckId = deckId, TermId = termId, Position = position }, cancellationToken);
        }

        context.DeckTerms.RemoveRange(existingEntries.Values);
    }

    public async Task SetKanjiAsync(DeckId deckId, IReadOnlyList<KanjiId> orderedKanji, CancellationToken cancellationToken = default)
    {
        Dictionary<KanjiId, DeckKanji> existingEntries = await context.DeckKanji
            .Where(x => x.DeckId == deckId)
            .ToDictionaryAsync(x => x.KanjiId, cancellationToken);

        for (int position = 0; position < orderedKanji.Count; position++)
        {
            KanjiId kanjiId = orderedKanji[position];
            if (existingEntries.Remove(kanjiId, out DeckKanji? existingEntry))
                existingEntry.Position = position;
            else
                await context.DeckKanji.AddAsync(new DeckKanji { DeckId = deckId, KanjiId = kanjiId, Position = position }, cancellationToken);
        }

        context.DeckKanji.RemoveRange(existingEntries.Values);
    }

    private IQueryable<DeckId> GetMatchingDeckIds(IEnumerable<DeckId> deckIds, bool includeSubDecks)
    {
        List<DeckId> deckIdList = deckIds.ToList();
        return includeSubDecks
            ? context.Decks.Where(x => deckIdList.Contains(x.Id) || (x is SubDeck && deckIdList.Contains(((SubDeck)x).ParentId))).Select(x => x.Id)
            : context.Decks.Where(x => deckIdList.Contains(x.Id)).Select(x => x.Id);
    }
}