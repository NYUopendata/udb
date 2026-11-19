using IP.Verification.Api.Transport;
using IP.Verification.Api;
using IP.Verification.Api.Security;
using IP.Verification.Api.External;
using Microsoft.AspNetCore.Mvc;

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
builder.Services.AddControllers().ConfigureApiBehaviorOptions(options =>
{
    options.InvalidModelStateResponseFactory = _ => new BadRequestObjectResult(ApiErrors.InvalidRequest());
});
var app = builder.Build();
app.UseMiddleware<ApiExceptionMiddleware>();
app.UseStatusCodePages(async statusContext =>
{
    if (statusContext.HttpContext.Response.StatusCode == StatusCodes.Status404NotFound)
    {
        statusContext.HttpContext.Response.Headers.CacheControl = "no-store";
        await statusContext.HttpContext.Response.WriteAsJsonAsync(ApiErrors.NotFound());
    }
});
app.UseAuthentication();
app.UseAuthorization();
app.MapGet("/_health/live", () => Results.Ok(new { status = "alive" })).AllowAnonymous();
app.MapControllers();
app.Run();

public partial class Program { }
