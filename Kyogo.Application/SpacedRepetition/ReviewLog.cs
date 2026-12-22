namespace Kyogo.Application.SpacedRepetition;

public sealed class ReviewLog
{
    public required ReviewLogId Id { get; init; }
    
    public required ProgressId ProgressRecordId { get; init; }
    
    public required DateTimeOffset ReviewedAt { get; init; }
    
    public required AnswerGrade Grade { get; init; }
    
    public required ProgressStage StageBefore { get; init; }
    
    public required TimeSpan IntervalBefore { get; init; }
    
    public required TimeSpan IntervalAfter { get; init; }
    
    public required decimal EaseBefore { get; init; }
    
    public required decimal EaseAfter { get; init; }
    
    public int? ResponseTimeMs { get; init; }
}