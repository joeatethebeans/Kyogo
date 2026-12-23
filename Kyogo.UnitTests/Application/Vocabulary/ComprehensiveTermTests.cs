using Kyogo.Application.Vocabulary;
using Kyogo.Application.Vocabulary.Modifications;
using Kyogo.Application.Vocabulary.Modifications.Glosses;
using Kyogo.Application.Vocabulary.Modifications.Senses;
using Kyogo.Domain.Dictionary;
using Kyogo.Domain.Users;
using Kyogo.Domain.Vocabulary;
using Kyogo.Domain.Vocabulary.Glosses;
using Kyogo.Domain.Vocabulary.Senses;

namespace Kyogo.UnitTests.Application.Vocabulary;

public sealed class ComprehensiveTermTests
{
    private static Sense CreateSense(short position, params string[] glossTexts)
        => new()
        {
            Id = new SenseId(Guid.NewGuid()),
            Position = position,
            PartOfSpeech = PartOfSpeech.Noun,
            Glosses = glossTexts.Select((text, index) => new Gloss { Id = new GlossId(Guid.NewGuid()), Position = (short)index, Text = text }).ToList()
        };

    private static Term CreateTerm(params Sense[] senses)
        => new()
        {
            Id = new TermId(Guid.NewGuid()),
            EntrySequenceNumber = 1000000,
            ContentHash = [],
            DictionaryReleaseId = new DictionaryReleaseId(Guid.NewGuid()),
            Components = [],
            Forms = [],
            Senses = senses
        };

    private static TermModification CreateModification(Term term)
        => new() { TermId = term.Id, OwnerId = new UserId(Guid.NewGuid()) };

    private static ComprehensiveTerm Build(Term term, TermModification? modification = null)
        => new(term, modification, []);

    private static string[] GlossTexts(ComprehensiveTermSense sense)
        => sense.Glosses.Select(x => x.Text).ToArray();

    [Fact]
    public void Constructor_NoModification_OrdersSensesAndGlossesByPosition()
    {
        Sense first = CreateSense(0, "a");
        Sense second = CreateSense(1, "b");
        Sense outOfOrderGlosses = new()
        {
            Id = new SenseId(Guid.NewGuid()),
            Position = 2,
            PartOfSpeech = PartOfSpeech.Noun,
            Glosses =
            [
                new Gloss { Id = new GlossId(Guid.NewGuid()), Position = 1, Text = "second" },
                new Gloss { Id = new GlossId(Guid.NewGuid()), Position = 0, Text = "first" }
            ]
        };
        Term term = CreateTerm(outOfOrderGlosses, second, first);

        ComprehensiveTerm comprehensiveTerm = Build(term);

        Assert.Equal([first.Id, second.Id, outOfOrderGlosses.Id], comprehensiveTerm.Senses.Select(x => x.Id));
        Assert.Equal(["first", "second"], GlossTexts(comprehensiveTerm.Senses[2]));
        Assert.Empty(comprehensiveTerm.UnmatchedSenseModifications);
        Assert.Empty(comprehensiveTerm.UnmatchedSenseRemovals);
    }

    [Fact]
    public void Constructor_SenseModification_OverridesSense()
    {
        Sense sense = CreateSense(0, "a");
        Term term = CreateTerm(sense);
        TermModification modification = CreateModification(term);
        modification.SenseModifications.Add(new SenseModification
        {
            SenseId = sense.Id,
            PartOfSpeechOverride = PartOfSpeech.NaAdjective,
            CommonOverride = true,
            TagsOverride = [SenseTag.Transitive]
        });

        ComprehensiveTermSense result = Build(term, modification).Senses.Single();

        Assert.Equal(PartOfSpeech.NaAdjective, result.PartOfSpeech);
        Assert.True(result.Common);
        Assert.Equal([SenseTag.Transitive], result.Tags);
    }

    [Fact]
    public void Constructor_UnmatchedSenseModification_IsNotAppliedAndIsExposed()
    {
        Sense sense = CreateSense(0, "a");
        Term term = CreateTerm(sense);
        TermModification modification = CreateModification(term);
        SenseModification senseModification = new()
        {
            SenseId = sense.Id,
            PartOfSpeechOverride = PartOfSpeech.NaAdjective,
            IsUnmatched = true
        };
        modification.SenseModifications.Add(senseModification);

        ComprehensiveTerm comprehensiveTerm = Build(term, modification);

        Assert.Equal(PartOfSpeech.Noun, comprehensiveTerm.Senses.Single().PartOfSpeech);
        Assert.Same(senseModification, Assert.Single(comprehensiveTerm.UnmatchedSenseModifications));
    }

    [Fact]
    public void Constructor_SenseRemoval_RemovesSense()
    {
        Sense kept = CreateSense(0, "kept");
        Sense removed = CreateSense(1, "removed");
        Term term = CreateTerm(kept, removed);
        TermModification modification = CreateModification(term);
        modification.SenseRemovals.Add(new SenseRemoval { RemoveSenseId = removed.Id });

        ComprehensiveTerm comprehensiveTerm = Build(term, modification);

        Assert.Equal([kept.Id], comprehensiveTerm.Senses.Select(x => x.Id));
        Assert.Empty(comprehensiveTerm.UnmatchedSenseRemovals);
    }

    [Fact]
    public void Constructor_UnmatchedSenseRemoval_IsNotAppliedAndIsExposed()
    {
        Sense sense = CreateSense(0, "a");
        Term term = CreateTerm(sense);
        TermModification modification = CreateModification(term);
        SenseRemoval removal = new() { RemoveSenseId = sense.Id, IsUnmatched = true };
        modification.SenseRemovals.Add(removal);

        ComprehensiveTerm comprehensiveTerm = Build(term, modification);

        Assert.Equal([sense.Id], comprehensiveTerm.Senses.Select(x => x.Id));
        Assert.Same(removal, Assert.Single(comprehensiveTerm.UnmatchedSenseRemovals));
    }

    [Fact]
    public void Constructor_SenseAddition_InsertsAtIndexWithGlossesInPositionOrder()
    {
        Sense first = CreateSense(0, "a");
        Sense second = CreateSense(1, "b");
        Term term = CreateTerm(first, second);
        TermModification modification = CreateModification(term);
        SenseAddition addition = new()
        {
            Id = new SenseId(Guid.NewGuid()),
            PartOfSpeech = PartOfSpeech.Noun,
            InsertionIndex = 1,
            Glosses =
            [
                new CustomGloss { Id = new GlossId(Guid.NewGuid()), Text = "second", Position = 1 },
                new CustomGloss { Id = new GlossId(Guid.NewGuid()), Text = "first", Position = 0 }
            ]
        };
        modification.SenseAdditions.Add(addition);

        ComprehensiveTerm comprehensiveTerm = Build(term, modification);

        Assert.Equal([first.Id, addition.Id, second.Id], comprehensiveTerm.Senses.Select(x => x.Id));
        Assert.Equal(["first", "second"], GlossTexts(comprehensiveTerm.Senses[1]));
    }

    [Fact]
    public void Constructor_GlossModification_OverridesGloss()
    {
        Sense sense = CreateSense(0, "original");
        Term term = CreateTerm(sense);
        TermModification modification = CreateModification(term);
        SenseModification senseModification = new() { SenseId = sense.Id };
        senseModification.GlossModifications.Add(new GlossModification
        {
            ModifyGlossId = sense.Glosses[0].Id,
            TextOverride = "changed",
            PrimaryOverride = true
        });
        modification.SenseModifications.Add(senseModification);

        ComprehensiveGloss gloss = Build(term, modification).Senses.Single().Glosses.Single();

        Assert.Equal("changed", gloss.Text);
        Assert.True(gloss.Primary);
    }

    [Fact]
    public void Constructor_UnmatchedGlossModification_IsNotAppliedAndIsExposed()
    {
        Sense sense = CreateSense(0, "original");
        Term term = CreateTerm(sense);
        TermModification modification = CreateModification(term);
        SenseModification senseModification = new() { SenseId = sense.Id };
        GlossModification glossModification = new()
        {
            ModifyGlossId = sense.Glosses[0].Id,
            TextOverride = "changed",
            IsUnmatched = true
        };
        senseModification.GlossModifications.Add(glossModification);
        modification.SenseModifications.Add(senseModification);

        ComprehensiveTermSense result = Build(term, modification).Senses.Single();

        Assert.Equal(["original"], GlossTexts(result));
        Assert.Same(glossModification, Assert.Single(result.UnmatchedGlossModifications));
    }

    [Fact]
    public void Constructor_GlossRemoval_RemovesGloss()
    {
        Sense sense = CreateSense(0, "kept", "removed");
        Term term = CreateTerm(sense);
        TermModification modification = CreateModification(term);
        SenseModification senseModification = new() { SenseId = sense.Id };
        senseModification.GlossRemovals.Add(new GlossRemoval { RemoveGlossId = sense.Glosses[1].Id });
        modification.SenseModifications.Add(senseModification);

        ComprehensiveTermSense result = Build(term, modification).Senses.Single();

        Assert.Equal(["kept"], GlossTexts(result));
        Assert.Empty(result.UnmatchedGlossRemovals);
    }

    [Fact]
    public void Constructor_UnmatchedGlossRemoval_IsNotAppliedAndIsExposed()
    {
        Sense sense = CreateSense(0, "kept", "removed");
        Term term = CreateTerm(sense);
        TermModification modification = CreateModification(term);
        SenseModification senseModification = new() { SenseId = sense.Id };
        GlossRemoval removal = new() { RemoveGlossId = sense.Glosses[1].Id, IsUnmatched = true };
        senseModification.GlossRemovals.Add(removal);
        modification.SenseModifications.Add(senseModification);

        ComprehensiveTermSense result = Build(term, modification).Senses.Single();

        Assert.Equal(["kept", "removed"], GlossTexts(result));
        Assert.Same(removal, Assert.Single(result.UnmatchedGlossRemovals));
    }

    [Fact]
    public void Constructor_GlossAddition_InsertsAtIndex()
    {
        Sense sense = CreateSense(0, "a", "c");
        Term term = CreateTerm(sense);
        TermModification modification = CreateModification(term);
        SenseModification senseModification = new() { SenseId = sense.Id };
        senseModification.GlossAdditions.Add(new GlossAddition { Id = new GlossId(Guid.NewGuid()), Text = "b", InsertionIndex = 1 });
        modification.SenseModifications.Add(senseModification);

        ComprehensiveTermSense result = Build(term, modification).Senses.Single();

        Assert.Equal(["a", "b", "c"], GlossTexts(result));
    }
}