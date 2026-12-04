using IPWeb.Ulist.Application.ExpertiseReview;
namespace IPWeb.Ulist.Infrastructure.ExpertiseReview;

public static class ReviewSettingsFile
{
    public static ReviewSettings Load(string applicationDirectory, string? explicitSettingsPath = null)
    {
        var path = explicitSettingsPath ?? Environment.GetEnvironmentVariable("ULIST_REVIEW_SETTINGS_FILE")
            ?? Path.Combine(applicationDirectory, "config", "expertise-review.json");
        if (string.IsNullOrWhiteSpace(path)) throw new ArgumentException("ExpertiseReview.SettingsFileRequired");
        try { return ReviewPreparation.ParseSettings(File.ReadAllText(path)); }
        catch (Exception ex) when (ex is IOException or UnauthorizedAccessException or NotSupportedException)
        { throw new ArgumentException("ExpertiseReview.SettingsFileUnavailable"); }
    }
}
