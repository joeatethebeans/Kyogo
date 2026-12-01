using Kyogo.Application.Persistence;
using Kyogo.Application.SpacedRepetition;
using Kyogo.Domain.Decks;
using Kyogo.Domain.Users;
using Kyogo.Domain.Vocabulary;

namespace Kyogo.Application.Study;

public sealed class StudyRegimentService(IDeckRepository deckRepository, IDeckSubscriptionRepository deckSubscriptionRepository, IProgressRepository progressRepository)
{
    public async Task<IReadOnlyCollection<TermId>> GetTermsAsync(UserId userId, CancellationToken cancellationToken = default)
    {
        IReadOnlyCollection<DeckSubscription> subscriptions = await deckSubscriptionRepository.GetAllByUserAsync(userId, cancellationToken);
        IReadOnlyCollection<Progress> progress = await progressRepository.GetAllByUserAsync(userId, cancellationToken);
        IReadOnlyCollection<Deck> decks = await deckRepository.GetManyAsync(subscriptions.Select(x => x.DeckId), cancellationToken);
        IReadOnlyCollection<Deck> subDecks = await deckRepository.GetSubDecksOfManyAsync(subscriptions.Select(x => x.DeckId), cancellationToken);
        List<Deck> decksList = decks.ToList();
        decksList.AddRange(subDecks);
        HashSet<TermId> terms = [];
        foreach (Deck deck in decksList)
            terms.UnionWith(deck.Terms);
        terms.UnionWith(progress.Select(x => x.TermId));
        return terms;
    }

    public async Task<IReadOnlyCollection<TermId>> GetNewTermsAsync(UserId userId, CancellationToken cancellationToken = default)
    {
        IReadOnlyCollection<TermId> terms = await GetTermsAsync(userId, cancellationToken);
        IReadOnlyCollection<Progress> progress = await progressRepository.GetAllByUserAsync(userId, cancellationToken);
        return terms.Except(progress.Select(x => x.TermId)).ToList();
    }
}