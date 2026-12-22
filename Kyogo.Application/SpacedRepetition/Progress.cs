using Kyogo.Domain.Users;
using Kyogo.Domain.Vocabulary;

namespace Kyogo.Application.SpacedRepetition;

public sealed class Progress
{
    public required ProgressId Id { get; init; }
    
    public required UserId OwnerId { get; init; }
    
    public required TermId TermId { get; init; }
    
    public CardType  CardType { get; init; }
    
    public bool Fluent { get; private set; }

    public ProgressStage Stage { get; private set; }
    
    public DateTimeOffset DueDate { get; private set; }

    public TimeSpan Interval { get; private set; }
    
    public int? Step { get; private set; }
    
    public TimeSpan? RetainedInterval { get; private set; }
    
    public decimal Ease { get; private set; } = DefaultEase;
    
    public const decimal DefaultEase = 2.50m;
    
    public const decimal MinimumEase = 1.30m;
    
    private static readonly TimeSpan[] LearningSteps = [
        TimeSpan.FromMinutes(3),
        TimeSpan.FromMinutes(5),
        TimeSpan.FromMinutes(10),
        TimeSpan.FromHours(1),
        TimeSpan.FromHours(2),
        TimeSpan.FromHours(6),
        TimeSpan.FromHours(12),
    ];
    
    private static readonly TimeSpan[] RelearningSteps = [
        TimeSpan.FromMinutes(10),
        TimeSpan.FromHours(1),
        TimeSpan.FromHours(2),
        TimeSpan.FromHours(3),
    ];
    
    private static readonly TimeSpan VeryHardRedoLowerLimit = TimeSpan.FromDays(3); 
    
    private static readonly TimeSpan VeryHardRedoInterval = TimeSpan.FromDays(1);
    
    private static readonly TimeSpan LearningGoodBreakoutInterval = TimeSpan.FromDays(1);
    
    private static readonly TimeSpan LearningEasyBreakoutInterval = TimeSpan.FromDays(2);

    private const double RelearningBreakoutModifier = 0.4;
    
    private const double EasyBonus = 1.3;

    public static Progress CreateNew(UserId ownerId, TermId termId, CardType cardType, DateTimeOffset now)
    {
        Progress progress = new()
        {
            Id = new ProgressId(Guid.NewGuid()),
            OwnerId = ownerId,
            TermId = termId,
            CardType = cardType
        };
        progress.TransitionStage(ProgressStage.Learning);
        progress.DueDate = now;
        return progress;
    }

    public void TransitionStage(ProgressStage stage)
    {
        switch (stage)
        {
            case ProgressStage.Learning:
                Step = 0;
                Interval = LearningSteps[Step.Value];
                break;
            case ProgressStage.Reviewing:
                if (RetainedInterval is not null)
                {
                    Interval = RetainedInterval.Value;
                    RetainedInterval = null;
                }
                Step = null;
                break;
            case ProgressStage.Relearning:
                RetainedInterval = Interval;
                Step = 0;
                Interval = RelearningSteps[Step.Value];
                break;
            default: throw new ArgumentOutOfRangeException(nameof(stage), stage, null);
        }
        Stage = stage;
    }
    
    public ReviewLog ApplyGrade(AnswerGrade grade, DateTimeOffset now, int? responseTimeMs = null)
    {
        ProgressStage stageBefore = Stage;
        TimeSpan intervalBefore = Interval;
        decimal easeBefore = Ease;
        
        ApplyGradeToSchedule(grade, now);
        
        return new ReviewLog
        {
            Id = new ReviewLogId(Guid.NewGuid()),
            ProgressRecordId = Id,
            ReviewedAt = now,
            Grade = grade,
            StageBefore = stageBefore,
            IntervalBefore = intervalBefore,
            IntervalAfter = Interval,
            EaseBefore = easeBefore,
            EaseAfter = Ease,
            ResponseTimeMs = responseTimeMs
        };
    }
    
    private void ApplyGradeToSchedule(AnswerGrade grade, DateTimeOffset now)
    {
        if (Stage == ProgressStage.Reviewing)
        {
            if (RetainedInterval is not null)
            {
                Interval = RetainedInterval.Value;
                RetainedInterval = null;
            }
            switch (grade)
            {
                case AnswerGrade.Nothing or AnswerGrade.Something:
                    TransitionStage(ProgressStage.Relearning);
                    break;
                case AnswerGrade.VeryHard when Interval > VeryHardRedoLowerLimit:
                    RetainedInterval = Interval;
                    Interval = VeryHardRedoInterval;
                    break;
                default:
                    Interval *= GetReviewIntervalModifier(grade);
                    break;
            }
            Ease = Math.Max(MinimumEase, Ease + GetEaseChange(grade));
            DueDate = now + Interval;
            return;
        }
        TimeSpan[] steps = Stage == ProgressStage.Learning ? LearningSteps : RelearningSteps;
        Step ??= 0;
        Step = Math.Clamp(Step.Value + GetStepChange(grade), 0, steps.Length - 1);
        Interval = steps[Step.Value];
        if (grade is not (AnswerGrade.Good or AnswerGrade.Easy) || Step < steps.Length - 1)
        {
            DueDate = now + Interval;
            return;
        }
        if (Stage == ProgressStage.Learning || RetainedInterval is null)
            Interval = grade == AnswerGrade.Good ? LearningGoodBreakoutInterval : LearningEasyBreakoutInterval;
        else
        {
            Interval = RetainedInterval.Value * RelearningBreakoutModifier;
            RetainedInterval = null;
        }
        TransitionStage(ProgressStage.Reviewing);
        Step = null;
        DueDate = now + Interval;
    }

    private static int GetStepChange(AnswerGrade grade)
        => grade switch
        {
            AnswerGrade.Nothing => -2,
            AnswerGrade.Something => -1,
            AnswerGrade.VeryHard => 0,
            AnswerGrade.Hard => 1,
            AnswerGrade.Good => 2,
            AnswerGrade.Easy => 3,
            _ => throw new ArgumentOutOfRangeException(nameof(grade), grade, null)
        };
    
    private double GetReviewIntervalModifier(AnswerGrade grade)
        => grade switch
        {
            AnswerGrade.VeryHard => 0.8,
            AnswerGrade.Hard => 1.2,
            AnswerGrade.Good => (double)Ease,
            AnswerGrade.Easy => (double)Ease * EasyBonus,
            _ => throw new ArgumentOutOfRangeException(nameof(grade), grade, null)
        };
    
    private static decimal GetEaseChange(AnswerGrade grade)
        => grade switch
        {
            AnswerGrade.Nothing => -0.20m,
            AnswerGrade.Something => -0.20m,
            AnswerGrade.VeryHard => -0.15m,
            AnswerGrade.Hard => -0.15m,
            AnswerGrade.Good => 0m,
            AnswerGrade.Easy => 0.15m,
            _ => throw new ArgumentOutOfRangeException(nameof(grade), grade, null)
        };
}