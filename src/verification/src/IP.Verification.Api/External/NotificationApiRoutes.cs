using Microsoft.Extensions.Options;
using Microsoft.Extensions.DependencyInjection.Extensions;

namespace IP.Verification.Api.External;

public sealed class NotificationApiOptions
{
    public string Mode { get; set; } = "Disabled";
    public string BaseUri { get; set; } = "";
    public int TimeoutSeconds { get; set; } = 10;
}

public static class NotificationApiRoutes
{
    public static Uri Preview(Uri baseUri) => new(baseUri, "api/v2/Mail/preview");
    public static Uri Send(Uri baseUri) => new(baseUri, "api/v2/Mail/send");
}

internal sealed class NotificationApiOptionsValidator : IValidateOptions<NotificationApiOptions>
{
    public ValidateOptionsResult Validate(string? name, NotificationApiOptions options)
    {
        if (options.Mode == "Disabled")
            return string.IsNullOrEmpty(options.BaseUri) ? ValidateOptionsResult.Success
                : ValidateOptionsResult.Fail("NotificationApi:BaseUri must be empty while disabled.");
        if (options.Mode != "Configured" || options.TimeoutSeconds is < 1 or > 60
            || !Uri.TryCreate(options.BaseUri, UriKind.Absolute, out var uri)
            || uri.Scheme != Uri.UriSchemeHttps || uri.Host.Length == 0
            || uri.UserInfo.Length != 0 || uri.Query.Length != 0 || uri.Fragment.Length != 0
            || uri.AbsolutePath != "/")
            return ValidateOptionsResult.Fail("NotificationApi must have a trusted HTTPS root BaseUri and bounded timeout.");
        return ValidateOptionsResult.Success;
    }
}

internal static class NotificationApiRegistration
{
    public static IServiceCollection AddNotificationApiRoutes(this IServiceCollection services)
    {
        services.AddSingleton<IValidateOptions<NotificationApiOptions>, NotificationApiOptionsValidator>();
        services.AddOptions<NotificationApiOptions>().BindConfiguration("NotificationApi").ValidateOnStart();
        var callbacks = new NotificationHttpConfiguration();
        services.AddHttpClient("NotificationV2", callbacks.Configure)
            .ConfigurePrimaryHttpMessageHandler(callbacks.CreateHandler).RemoveAllLoggers();
        services.TryAddSingleton<INotificationBearerSource, UnconfiguredNotificationBearerSource>();
        services.AddTransient<NotificationV2PreviewClient>();
        return services;
    }
}

internal sealed class NotificationHttpConfiguration
{
    public void Configure(IServiceProvider provider, HttpClient client)
    {
        var options = provider.GetRequiredService<IOptions<NotificationApiOptions>>().Value;
        client.Timeout = TimeSpan.FromSeconds(options.TimeoutSeconds);
        if (options.Mode == "Configured") client.BaseAddress = new Uri(options.BaseUri);
    }
    public HttpMessageHandler CreateHandler() => new HttpClientHandler
    {
        AllowAutoRedirect = false,
        UseCookies = false
    };
}
