using Kyogo.Application.Persistence;
using Kyogo.Application.SpacedRepetition;
using Kyogo.Application.Vocabulary.Modifications;
using Kyogo.Domain.Users;
using Kyogo.Domain.Vocabulary;

namespace Kyogo.Application.Vocabulary;

public sealed class ComprehensiveTermFactory(ITermRepository termRepository, ITermModificationRepository termModificationRepository, IProgressRepository progressRepository)
{
    public async Task<ComprehensiveTerm> GetAsync(UserId userId, TermId termId,
        CancellationToken cancellationToken = default)
    {
        Term term = await termRepository.GetAsync(termId, cancellationToken);
        TermModification? termModification = await termModificationRepository.GetAsync(userId, termId, cancellationToken);
        IReadOnlyCollection<Progress> progress = await progressRepository.GetAllByUserByTermAsync(userId, termId, cancellationToken);
        return new ComprehensiveTerm(term, termModification, progress);
    }
}