using IP.Verification.Application;

namespace IP.Verification.Api.Tests;

// Code points are written as escapes so no emoji character appears in source.
public sealed class EmojiTextPolicyTests
{
    [Theory]
    [InlineData("\u231A")]                    // first generated Emoji_Presentation range start (watch)
    [InlineData("\U0001FAF8")]                // last generated range end
    [InlineData("\u2705")]                    // white heavy check mark: Emoji_Presentation
    [InlineData("\U0001F9EA")]                // test tube
    [InlineData("\u554F\u984C\U0001F600")]    // emoji after Chinese text
    [InlineData("\u2605\uFE0F")]              // ordinary star turned into emoji by VS16
    [InlineData("1\uFE0F\u20E3")]             // keycap sequence
    [InlineData("\U0001F1F9\U0001F1FC")]      // regional indicator flag
    [InlineData("\U0001F3F4\U000E0067\U000E0062\U000E007F")] // tag sequence
    public void Emoji_is_detected(string value) => Assert.True(EmojiTextPolicy.ContainsEmoji(value));

    [Theory]
    [InlineData(null)]
    [InlineData("")]
    [InlineData("\u6838\u7AE0.pdf")]          // Chinese file name
    [InlineData("\u2605\u2606\u2713\u2714")]  // stars and check marks without VS16
    [InlineData("\u00A9\u00AE\u2122")]        // copyright, registered, trademark
    [InlineData("\U00020BB7")]                // CJK Extension B, supplementary but not emoji
    [InlineData("\U0001FAF9")]                // just after the last generated range
    [InlineData("\u2319")]                    // just before the first generated range
    [InlineData("\ud800")]                    // malformed UTF-16 is left to each boundary's own validation
    public void Ordinary_text_is_not_emoji(string? value) => Assert.False(EmojiTextPolicy.ContainsEmoji(value));
}
