using IP.Verification.Application;

namespace IP.Verification.Api.Tests;

// Code points are written as escapes so no emoji character appears in source.
public sealed class EmojiTextPolicyTests
{
    [Theory]
    [InlineData("⌚")]                    // first generated Emoji_Presentation range start (watch)
    [InlineData("\U0001FAF8")]                // last generated range end
    [InlineData("✅")]                    // white heavy check mark: Emoji_Presentation
    [InlineData("\U0001F9EA")]                // test tube
    [InlineData("問題\U0001F600")]    // emoji after Chinese text
    [InlineData("★️")]              // ordinary star turned into emoji by VS16
    [InlineData("1️⃣")]             // keycap sequence
    [InlineData("\U0001F1F9\U0001F1FC")]      // regional indicator flag
    [InlineData("\U0001F3F4\U000E0067\U000E0062\U000E007F")] // tag sequence
    public void Emoji_is_detected(string value) => Assert.True(EmojiTextPolicy.ContainsEmoji(value));

    [Theory]
    [InlineData(null)]
    [InlineData("")]
    [InlineData("核章.pdf")]          // Chinese file name
    [InlineData("★☆✓✔")]  // stars and check marks without VS16
    [InlineData("©®™")]        // copyright, registered, trademark
    [InlineData("\U00020BB7")]                // CJK Extension B, supplementary but not emoji
    [InlineData("\U0001FAF9")]                // just after the last generated range
    [InlineData("⌙")]                    // just before the first generated range
    [InlineData("\ud800")]                    // malformed UTF-16 is left to each boundary's own validation
    public void Ordinary_text_is_not_emoji(string? value) => Assert.False(EmojiTextPolicy.ContainsEmoji(value));
}
