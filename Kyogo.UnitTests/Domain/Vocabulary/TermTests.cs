using Kyogo.Domain.Characters;
using Kyogo.Domain.Vocabulary;
using Kyogo.Domain.Vocabulary.Components;

namespace Kyogo.UnitTests.Domain.Vocabulary;

public sealed class TermTests
{
    private static KanjiComponent Kanji(string kanji, string reading) 
        => new() { Kanji = kanji, KanaReading = reading };
    
    private static KanaComponent Kana(string kana) 
        => new() { Kana = kana };
    
    private static JukujikunComponent Jukujikun(string kanji, string reading) 
        => new() { KanjiCharacters = kanji, KanaReading = reading };

    private static string[] Extract(params IComponent[] components)
        => Term.ExtractKanji(components).Select(x => x.Value).Order().ToArray();

    [Fact]
    public void ExtractKanji_Jukujikun_IncludesEveryCharacter()
        => Assert.Equal(["今", "日"], Extract(Jukujikun("今日", "きょう")));

    [Fact]
    public void ExtractKanji_KanjiAndKana_IncludesOnlyKanji()
        => Assert.Equal(["食"], Extract(Kanji("食", "た"), Kana("べる")));

    [Fact]
    public void ExtractKanji_RepetitionMark_IsExcluded()
        => Assert.Equal(["時"], Extract(Kanji("時", "とき"), Kanji("々", "どき")));

    [Fact]
    public void ExtractKanji_SmallKe_IsExcluded()
        => Assert.Equal(["一", "月"], Extract(Kanji("一", "いっ"), Kanji("ヶ", "か"), Kanji("月", "げつ")));

    [Fact]
    public void ExtractKanji_FullWidthLatin_GivesNothing()
        => Assert.Empty(Extract(Jukujikun("ＣＤ", "シーディー")));

    [Fact]
    public void ExtractKanji_KanaOnly_GivesNothing()
        => Assert.Empty(Extract(Kana("これ")));

    [Fact]
    public void ExtractKanji_RepeatedKanji_IsReturnedOnce()
        => Assert.Equal(["人"], Extract(Kanji("人", "ひと"), Kanji("人", "びと")));

    [Fact]
    public void ExtractKanji_KanjiOutsideBmp_IsIncluded()
        => Assert.Equal(["𠮟"], Extract(Kanji("𠮟", "しか"), Kana("る")));

    [Theory]
    [InlineData("々")]
    [InlineData("ヶ")]
    [InlineData("〆")]
    [InlineData("〇")]
    [InlineData("Ａ")]
    [InlineData("あ")]
    public void IsKanji_NonKanji_ReturnsFalse(string character)
        => Assert.False(KanjiId.IsKanji(character.EnumerateRunes().Single()));
}