using IP.Verification.Api.Transport;
using IP.Verification.Api;
using IP.Verification.Api.Security;
using IP.Verification.Api.External;
using Microsoft.AspNetCore.Mvc;

public partial class Program
{
    public static void Main(string[] args) => new VerificationHost().Run(args);
}

internal sealed class VerificationHost
{
    public void Run(string[] args)
    {
        var builder = WebApplication.CreateBuilder(args);
        // Default request-start logs include the raw query string, which may contain rejected credentials.
        builder.Logging.AddFilter("Microsoft.AspNetCore.Hosting.Diagnostics", LogLevel.Warning);
        builder.Services.AddVerificationIdentity();
        builder.Services.AddNotificationApiRoutes();
        builder.Services.AddVerificationPersistence();
        builder.Services.AddConfigurationLists();
        builder.Services.AddSchoolProgress();
        builder.Services.AddSummaryDownloads();
        builder.Services.AddSignatureUploads();
        builder.Services.AddUnlockGrants();
        builder.Services.AddReminders();
        builder.Services.AddBatchOperations();
        builder.Services.AddBatchExecution();
        builder.Services.AddInitialSchoolAssignments();
        builder.Services.AddSchoolApplicabilityChanges();
        builder.Services.AddControllers().ConfigureApiBehaviorOptions(ConfigureApiBehavior);
        var app = builder.Build();
        app.UseMiddleware<ApiExceptionMiddleware>();
        app.UseStatusCodePages(HandleStatusCode);
        app.UseAuthentication();
        app.UseAuthorization();
        app.MapGet("/_health/live", Health).AllowAnonymous();
        app.MapControllers();
        app.Run();
    }

    private void ConfigureApiBehavior(ApiBehaviorOptions options) =>
        options.InvalidModelStateResponseFactory = InvalidModel;
    private IActionResult InvalidModel(ActionContext context) => new BadRequestObjectResult(ApiErrors.InvalidRequest());
    private IResult Health() => Results.Ok(new { status = "alive" });
    private async Task HandleStatusCode(Microsoft.AspNetCore.Diagnostics.StatusCodeContext context)
    {
        if (context.HttpContext.Response.StatusCode != StatusCodes.Status404NotFound) return;
        context.HttpContext.Response.Headers.CacheControl = "no-store";
        await context.HttpContext.Response.WriteAsJsonAsync(ApiErrors.NotFound());
    }
}
