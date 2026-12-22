using Kyogo.Application.SpacedRepetition;
using Kyogo.Domain.Users;
using Kyogo.Domain.Vocabulary;

namespace Kyogo.UnitTests.Application.SpacedRepetition;

public sealed class ProgressTests
{
    private static readonly DateTimeOffset Now = new(2026, 1, 1, 0, 0, 0, TimeSpan.Zero);

    private static Progress CreateLearningCard()
        => Progress.CreateNew(new UserId(Guid.NewGuid()), new TermId(Guid.NewGuid()), CardType.VocabRecognition, Now);

    private static Progress CreateReviewingCard()
    {
        Progress progress = CreateLearningCard();
        progress.ApplyGrade(AnswerGrade.Easy, Now);
        progress.ApplyGrade(AnswerGrade.Easy, Now);
        return progress;
    }

    private static Progress CreateRelearningCard()
    {
        Progress progress = CreateReviewingCard();
        progress.ApplyGrade(AnswerGrade.Nothing, Now);
        return progress;
    }

    private static Progress CreateCard(ProgressStage stage)
        => stage switch
        {
            ProgressStage.Learning => CreateLearningCard(),
            ProgressStage.Reviewing => CreateReviewingCard(),
            ProgressStage.Relearning => CreateRelearningCard(),
            _ => throw new ArgumentOutOfRangeException(nameof(stage), stage, null)
        };

    public static TheoryData<ProgressStage, AnswerGrade, ProgressStage, int?, TimeSpan, decimal> EveryGradeInEveryStage => new()
    {
        { ProgressStage.Learning, AnswerGrade.Nothing, ProgressStage.Learning, 0, TimeSpan.FromMinutes(3), 2.50m },
        { ProgressStage.Learning, AnswerGrade.Something, ProgressStage.Learning, 0, TimeSpan.FromMinutes(3), 2.50m },
        { ProgressStage.Learning, AnswerGrade.VeryHard, ProgressStage.Learning, 0, TimeSpan.FromMinutes(3), 2.50m },
        { ProgressStage.Learning, AnswerGrade.Hard, ProgressStage.Learning, 1, TimeSpan.FromMinutes(5), 2.50m },
        { ProgressStage.Learning, AnswerGrade.Good, ProgressStage.Learning, 2, TimeSpan.FromMinutes(10), 2.50m },
        { ProgressStage.Learning, AnswerGrade.Easy, ProgressStage.Learning, 3, TimeSpan.FromHours(1), 2.50m },

        { ProgressStage.Reviewing, AnswerGrade.Nothing, ProgressStage.Relearning, 0, TimeSpan.FromMinutes(10), 2.30m },
        { ProgressStage.Reviewing, AnswerGrade.Something, ProgressStage.Relearning, 0, TimeSpan.FromMinutes(10), 2.30m },
        { ProgressStage.Reviewing, AnswerGrade.VeryHard, ProgressStage.Reviewing, null, new TimeSpan(1, 14, 24, 0), 2.35m },
        { ProgressStage.Reviewing, AnswerGrade.Hard, ProgressStage.Reviewing, null, new TimeSpan(2, 9, 36, 0), 2.35m },
        { ProgressStage.Reviewing, AnswerGrade.Good, ProgressStage.Reviewing, null, TimeSpan.FromDays(5), 2.50m },
        { ProgressStage.Reviewing, AnswerGrade.Easy, ProgressStage.Reviewing, null, new TimeSpan(6, 12, 0, 0), 2.65m },

        { ProgressStage.Relearning, AnswerGrade.Nothing, ProgressStage.Relearning, 0, TimeSpan.FromMinutes(10), 2.30m },
        { ProgressStage.Relearning, AnswerGrade.Something, ProgressStage.Relearning, 0, TimeSpan.FromMinutes(10), 2.30m },
        { ProgressStage.Relearning, AnswerGrade.VeryHard, ProgressStage.Relearning, 0, TimeSpan.FromMinutes(10), 2.30m },
        { ProgressStage.Relearning, AnswerGrade.Hard, ProgressStage.Relearning, 1, TimeSpan.FromHours(1), 2.30m },
        { ProgressStage.Relearning, AnswerGrade.Good, ProgressStage.Relearning, 2, TimeSpan.FromHours(2), 2.30m },
        { ProgressStage.Relearning, AnswerGrade.Easy, ProgressStage.Reviewing, null, new TimeSpan(19, 12, 0), 2.30m },
    };

    [Theory]
    [MemberData(nameof(EveryGradeInEveryStage))]
    public void ApplyGrade_EveryGradeInEveryStage_SchedulesCorrectly(ProgressStage startingStage, AnswerGrade grade, ProgressStage expectedStage, int? expectedStep, TimeSpan expectedInterval, decimal expectedEase)
    {
        Progress progress = CreateCard(startingStage);

        progress.ApplyGrade(grade, Now);

        Assert.Equal(expectedStage, progress.Stage);
        Assert.Equal(expectedStep, progress.Step);
        Assert.Equal(expectedInterval, progress.Interval);
        Assert.Equal(expectedEase, progress.Ease);
        Assert.Equal(Now + expectedInterval, progress.DueDate);
    }

    [Fact]
    public void CreateNew_StartsAtFirstLearningStep()
    {
        Progress progress = CreateLearningCard();

        Assert.Equal(ProgressStage.Learning, progress.Stage);
        Assert.Equal(0, progress.Step);
        Assert.Equal(TimeSpan.FromMinutes(3), progress.Interval);
        Assert.Equal(Progress.DefaultEase, progress.Ease);
        Assert.Equal(Now, progress.DueDate);
    }

    [Fact]
    public void ApplyGrade_RepeatedHardReviews_EaseStopsAtMinimum()
    {
        Progress progress = CreateReviewingCard();

        for (int review = 0; review < 10; review++)
            progress.ApplyGrade(AnswerGrade.Hard, Now);

        Assert.Equal(Progress.MinimumEase, progress.Ease);
    }

    [Fact]
    public void ApplyGrade_VeryHardAboveThreeDays_SchedulesRecheckAndRetainsInterval()
    {
        Progress progress = CreateReviewingCard();
        progress.ApplyGrade(AnswerGrade.Good, Now);

        progress.ApplyGrade(AnswerGrade.VeryHard, Now);

        Assert.Equal(ProgressStage.Reviewing, progress.Stage);
        Assert.Equal(TimeSpan.FromDays(1), progress.Interval);
        Assert.Equal(TimeSpan.FromDays(5), progress.RetainedInterval);
        Assert.Equal(2.35m, progress.Ease);
    }

    [Fact]
    public void ApplyGrade_GoodAfterVeryHardRecheck_GrowsFromRetainedInterval()
    {
        Progress progress = CreateReviewingCard();
        progress.ApplyGrade(AnswerGrade.Good, Now);
        progress.ApplyGrade(AnswerGrade.VeryHard, Now);

        progress.ApplyGrade(AnswerGrade.Good, Now);

        Assert.Equal(new TimeSpan(11, 18, 0, 0), progress.Interval);
        Assert.Null(progress.RetainedInterval);
    }

    [Fact]
    public void ApplyGrade_VeryHardAgainAfterRecheck_SchedulesAnotherRecheck()
    {
        Progress progress = CreateReviewingCard();
        progress.ApplyGrade(AnswerGrade.Good, Now);
        progress.ApplyGrade(AnswerGrade.VeryHard, Now);

        progress.ApplyGrade(AnswerGrade.VeryHard, Now);

        Assert.Equal(TimeSpan.FromDays(1), progress.Interval);
        Assert.Equal(TimeSpan.FromDays(5), progress.RetainedInterval);
    }

    [Fact]
    public void ApplyGrade_LapseAfterVeryHardRecheck_RetainsOriginalInterval()
    {
        Progress progress = CreateReviewingCard();
        progress.ApplyGrade(AnswerGrade.Good, Now);
        progress.ApplyGrade(AnswerGrade.VeryHard, Now);

        progress.ApplyGrade(AnswerGrade.Nothing, Now);

        Assert.Equal(ProgressStage.Relearning, progress.Stage);
        Assert.Equal(TimeSpan.FromDays(5), progress.RetainedInterval);
    }

    [Fact]
    public void ApplyGrade_VeryHardAtOrBelowThreeDays_ShortensInterval()
    {
        Progress progress = CreateReviewingCard();

        progress.ApplyGrade(AnswerGrade.VeryHard, Now);

        Assert.Equal(new TimeSpan(1, 14, 24, 0), progress.Interval);
        Assert.Null(progress.RetainedInterval);
    }

    [Theory]
    [InlineData(AnswerGrade.Good, 1)]
    [InlineData(AnswerGrade.Easy, 2)]
    public void ApplyGrade_LastLearningStep_GraduatesWithBreakoutInterval(AnswerGrade grade, int expectedDays)
    {
        Progress progress = CreateLearningCard();
        progress.ApplyGrade(AnswerGrade.Easy, Now);
        progress.ApplyGrade(AnswerGrade.Hard, Now);
        progress.ApplyGrade(AnswerGrade.Hard, Now);
        progress.ApplyGrade(AnswerGrade.Hard, Now);
        Assert.Equal(6, progress.Step);

        progress.ApplyGrade(grade, Now);

        Assert.Equal(ProgressStage.Reviewing, progress.Stage);
        Assert.Null(progress.Step);
        Assert.Equal(TimeSpan.FromDays(expectedDays), progress.Interval);
    }

    [Fact]
    public void ApplyGrade_RelearningBreakout_ReturnsToFortyPercentOfRetainedInterval()
    {
        Progress progress = CreateReviewingCard();
        progress.ApplyGrade(AnswerGrade.Good, Now);
        progress.ApplyGrade(AnswerGrade.Nothing, Now);
        Assert.Equal(TimeSpan.FromDays(5), progress.RetainedInterval);

        progress.ApplyGrade(AnswerGrade.Good, Now);
        progress.ApplyGrade(AnswerGrade.Good, Now);

        Assert.Equal(ProgressStage.Reviewing, progress.Stage);
        Assert.Equal(TimeSpan.FromDays(2), progress.Interval);
        Assert.Null(progress.RetainedInterval);
    }

    [Fact]
    public void ApplyGrade_ReturnsReviewLogMatchingBeforeAndAfter()
    {
        Progress progress = CreateReviewingCard();

        ReviewLog reviewLog = progress.ApplyGrade(AnswerGrade.Easy, Now, 1500);

        Assert.Equal(progress.Id, reviewLog.ProgressRecordId);
        Assert.Equal(Now, reviewLog.ReviewedAt);
        Assert.Equal(AnswerGrade.Easy, reviewLog.Grade);
        Assert.Equal(ProgressStage.Reviewing, reviewLog.StageBefore);
        Assert.Equal(TimeSpan.FromDays(2), reviewLog.IntervalBefore);
        Assert.Equal(progress.Interval, reviewLog.IntervalAfter);
        Assert.Equal(2.50m, reviewLog.EaseBefore);
        Assert.Equal(progress.Ease, reviewLog.EaseAfter);
        Assert.Equal(1500, reviewLog.ResponseTimeMs);
    }

    [Fact]
    public void ApplyGrade_Lapse_ReviewLogRecordsStageAndEaseBefore()
    {
        Progress progress = CreateReviewingCard();

        ReviewLog reviewLog = progress.ApplyGrade(AnswerGrade.Nothing, Now);

        Assert.Equal(ProgressStage.Reviewing, reviewLog.StageBefore);
        Assert.Equal(TimeSpan.FromDays(2), reviewLog.IntervalBefore);
        Assert.Equal(TimeSpan.FromMinutes(10), reviewLog.IntervalAfter);
        Assert.Equal(2.50m, reviewLog.EaseBefore);
        Assert.Equal(2.30m, reviewLog.EaseAfter);
        Assert.Null(reviewLog.ResponseTimeMs);
    }
}