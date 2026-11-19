using IP.Verification.Api.External;
using Microsoft.AspNetCore.Hosting;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;

namespace IP.Verification.Api.Tests;

public sealed class NotificationApiRoutingTests
{
    [Fact]
    public void Container_configuration_supplies_notification_domain_and_versioned_route()
    {
        using var identity = new IdentityTestFactory();
        using var host = identity.WithWebHostBuilder(builder => builder.ConfigureAppConfiguration((_, config) =>
            config.AddInMemoryCollection(new Dictionary<string, string?>
            {
                ["NotificationApi:Mode"] = "Configured",
                ["NotificationApi:BaseUri"] = "https://mail-test.example.invalid/"
            })));

        using var client = host.CreateClient();
        using var notification = host.Services.GetRequiredService<IHttpClientFactory>().CreateClient("NotificationV2");
        Assert.Equal("https://mail-test.example.invalid/api/v2/Mail/preview",
            NotificationApiRoutes.Preview(notification.BaseAddress!).AbsoluteUri);
    }

    [Fact]
    public void Missing_notification_configuration_leaves_client_without_base_address()
    {
        using var host = new IdentityTestFactory();
        using var client = host.CreateClient();
        using var notification = host.Services.GetRequiredService<IHttpClientFactory>().CreateClient("NotificationV2");
        Assert.Null(notification.BaseAddress);
    }
}
