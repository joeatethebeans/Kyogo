using Kyogo.Application.Persistence;
using Kyogo.Application.SpacedRepetition;

namespace Kyogo.Infrastructure.Persistence.Repositories;

public sealed class ReviewLogRepository(KyogoDbContext context) : IReviewLogRepository
{
    public async Task AddAsync(ReviewLog reviewLog, CancellationToken cancellationToken = default)
        => await context.ReviewLogs.AddAsync(reviewLog, cancellationToken);
}