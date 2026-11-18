using System.Security.Claims;
using IP.Verification.Application.Authorization;
using IP.Verification.Api.Transport;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Filters;

namespace IP.Verification.Api.Security;

[AttributeUsage(AttributeTargets.Method)]
public sealed class VerificationAccessAttribute(VerificationOperation operation) : Attribute, IAsyncAuthorizationFilter
{
    public async Task OnAuthorizationAsync(AuthorizationFilterContext context)
    {
        var http = context.HttpContext;
        http.Response.Headers.CacheControl = "no-store";
        var actor = ActorFrom(http.User);
        if (actor is null)
        {
            http.Response.Headers.WWWAuthenticate = "Bearer";
            context.Result = new ObjectResult(ApiErrors.Unauthenticated()) { StatusCode = 401 };
            return;
        }
        string Route(string key) => context.RouteData.Values.TryGetValue(key, out var value) ? value?.ToString() ?? "" : "";
        var name = operation is VerificationOperation.CreateReportConfig or VerificationOperation.CreateVerificationStage
            or VerificationOperation.ListReportConfigs or VerificationOperation.ListVerificationStages or VerificationOperation.ListSchoolVerifications
            or VerificationOperation.InitializeSchoolAssignments
            ? $"verificationPeriods/{Route("period")}"
            : operation is VerificationOperation.CloseReportConfig or VerificationOperation.ReadReportConfig or VerificationOperation.UpdateReportConfig
            ? $"verificationPeriods/{Route("period")}/reportConfigs/{Route("config")}"
            : operation == VerificationOperation.ReadVerificationStage
            ? $"verificationPeriods/{Route("period")}/stages/{Route("stage")}"
            : operation == VerificationOperation.RespondInternalCheck
            ? $"verificationPeriods/{Route("period")}/stages/second/internalChecks/{Route("check")}"
            : $"verificationPeriods/{Route("period")}/schoolVerifications/{Route("school")}";
        if (operation is VerificationOperation.ReadReportCheck or VerificationOperation.ReadCheckResponseHistory or VerificationOperation.RespondReportCheck or VerificationOperation.WithdrawReportCheck)
            name += $"/reportChecks/{Route("check")}";
        if (!VerificationTarget.TryParse(name, out var target) || !target!.Supports(operation))
        {
            context.Result = new ObjectResult(ApiErrors.InvalidRequest()) { StatusCode = 400 };
            return;
        }
        var decision = await http.RequestServices.GetRequiredService<ResourceAuthorizer>()
            .AuthorizeAsync(actor, operation, target, http.RequestAborted);
        if (decision.Status == AccessStatus.Allowed)
        {
            // A server-side feature, never model-bound from an actor field in the request.
            http.Features.Set(decision.Actor!);
            return;
        }
        context.Result = decision.Status == AccessStatus.Unavailable
            ? new ObjectResult(ApiErrors.AccessUnavailable()) { StatusCode = 503 }
            : new ObjectResult(ApiErrors.PermissionDenied()) { StatusCode = 403 };
    }

    private static VerificationActor? ActorFrom(ClaimsPrincipal principal)
    {
        if (principal.Identity?.IsAuthenticated != true) return null;
        string? Single(string type)
        {
            var values = principal.FindAll(type).ToArray();
            return values.Length == 1 ? values[0].Value : null;
        }
        var issuer = Single("iss");
        var subject = Single("sub");
        var userKey = Single("user_key");
        return !string.IsNullOrWhiteSpace(issuer) && !string.IsNullOrWhiteSpace(userKey) &&
            Guid.TryParseExact(subject, "D", out var id) && id != Guid.Empty
            ? new(issuer, id, userKey) : null;
    }
}
