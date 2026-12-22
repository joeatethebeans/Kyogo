using System.Text;

namespace Kyogo.Domain.Characters;

public readonly record struct KanjiId
{
    public string Value { get; init; }
    
    public KanjiId(string value) : this()
    {
        if (string.IsNullOrWhiteSpace(value))
            throw new ArgumentException("KanjiId cannot be whitespace or null.");
        if (value.EnumerateRunes().Count() != 1)
            throw new ArgumentException("KanjiId must be exactly one Unicode scalar value.");
        Value = value;
    }
    
    public static bool IsKanji(Rune rune)
        => rune.Value is
            (>= 0x4E00 and <= 0x9FFF)
            or (>= 0x3400 and <= 0x4DBF)
            or (>= 0x20000 and <= 0x323AF)
            or (>= 0xF900 and <= 0xFAFF);
    
    public override string ToString() 
        => Value;
}