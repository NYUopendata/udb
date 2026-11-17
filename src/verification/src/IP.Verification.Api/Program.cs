using IP.Verification.Api.Transport;
using Microsoft.AspNetCore.Mvc;

var builder = WebApplication.CreateBuilder(args);
builder.Services.AddControllers().ConfigureApiBehaviorOptions(options =>
{
    options.InvalidModelStateResponseFactory = _ => new BadRequestObjectResult(ApiErrors.InvalidRequest());
});
var app = builder.Build();
app.UseMiddleware<ApiExceptionMiddleware>();
app.UseStatusCodePages(async statusContext =>
{
    if (statusContext.HttpContext.Response.StatusCode == StatusCodes.Status404NotFound)
        await statusContext.HttpContext.Response.WriteAsJsonAsync(ApiErrors.NotFound());
});
app.MapGet("/_health/live", () => Results.Ok(new { status = "alive" }));
app.MapControllers();
app.Run();

public partial class Program { }
