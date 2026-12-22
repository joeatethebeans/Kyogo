using Kyogo.Application.SpacedRepetition;

namespace Kyogo.Application.Persistence;

public interface IReviewLogRepository
{
    public Task AddAsync(ReviewLog reviewLog, CancellationToken cancellationToken = default);
}