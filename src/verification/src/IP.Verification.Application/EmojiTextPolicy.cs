using System.Buffers;
using System.Text;

namespace IP.Verification.Application;

// Business rule (user ruling 2026-11-24): school check comments and uploaded signature file names must not contain
// emoji. "Emoji" follows Unicode UTS #51 rather than a hand-picked range list:
// - any code point with Emoji_Presentation=Yes (shown as emoji by default), see EmojiTextPolicy.Generated.cs;
// - U+FE0F, which turns an ordinary symbol such as a star or a check mark into its emoji form;
// - U+20E3 (keycap) and the tag characters U+E0020..U+E007F used by emoji keycap and flag sequences.
// Ordinary text symbols with Emoji_Presentation=No (for example the black star, check marks, copyright and
// trademark signs) stay allowed unless an emoji selector follows them.
// Applied only where new text enters the system; stored rows are never re-judged by this rule.
public static partial class EmojiTextPolicy
{
    public static bool ContainsEmoji(string? value)
    {
        if (string.IsNullOrEmpty(value)) return false;
        var remaining = value.AsSpan();
        while (!remaining.IsEmpty)
        {
            // Malformed UTF-16 is rejected by each boundary's own text validation, not here.
            if (Rune.DecodeFromUtf16(remaining, out var rune, out var consumed) != OperationStatus.Done) return false;
            if (IsEmoji(rune.Value)) return true;
            remaining = remaining[consumed..];
        }
        return false;
    }

    private static bool IsEmoji(int codePoint)
    {
        if (codePoint is 0xFE0F or 0x20E3 or (>= 0xE0020 and <= 0xE007F)) return true;
        int low = 0, high = EmojiPresentation.Length - 1;
        while (low <= high)
        {
            var middle = (low + high) / 2;
            var (start, end) = EmojiPresentation[middle];
            if (codePoint < start) high = middle - 1;
            else if (codePoint > end) low = middle + 1;
            else return true;
        }
        return false;
    }
}
