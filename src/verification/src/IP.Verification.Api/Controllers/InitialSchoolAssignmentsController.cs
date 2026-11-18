using System.Globalization;
using System.Text.Json;
using IP.Verification.Api.Security;
using IP.Verification.Api.Transport;
using IP.Verification.Application;
using IP.Verification.Application.Authorization;
using IP.Verification.Application.Persistence;
using Microsoft.AspNetCore.Mvc;

namespace IP.Verification.Api.Controllers;

[ApiController]
public sealed class InitialSchoolAssignmentsController(InitialSchoolAssignmentRuntime runtime) : ControllerBase
{
    [HttpPost("/v1/verificationPeriods/{period}/schoolVerifications:initialize")]
    [VerificationAccess(VerificationOperation.InitializeSchoolAssignments)]
    public async Task<IActionResult> Initialize(string period, [FromBody] JsonElement body, CancellationToken cancellationToken)
    {
        // This command has no client-supplied roster or configuration. Reject ambiguous request IDs
        // rather than letting JSON binding choose the last occurrence for idempotency.
        if (Request.Query.Count != 0 || !Parse(body, out var requestId)) return BadRequest(ApiErrors.InvalidRequest());
        if (runtime.Service is null) return StatusCode(503, ApiErrors.InitialAssignmentUnavailable());
        var actor = HttpContext.Features.Get<VerificationActor>() ?? throw new InvalidOperationException("Missing verified actor.");
        var result = await runtime.Service.InitializeAsync(actor, new($"verificationPeriods/{period}", requestId), cancellationToken);
        return result.Outcome switch
        {
            InitialSchoolAssignmentOutcome.Success => Ok(new InitializeSchoolVerificationsResponse(InitializationSummary.From(result.Resource!))),
            InitialSchoolAssignmentOutcome.InvalidRequest => BadRequest(ApiErrors.InvalidRequest()),
            InitialSchoolAssignmentOutcome.Denied => StatusCode(403, ApiErrors.PermissionDenied()),
            InitialSchoolAssignmentOutcome.AccessUnavailable => StatusCode(503, ApiErrors.AccessUnavailable()),
            InitialSchoolAssignmentOutcome.SourceUnavailable => StatusCode(503, ApiErrors.InitialAssignmentSourceUnavailable()),
            InitialSchoolAssignmentOutcome.PersistenceUnavailable => StatusCode(503, ApiErrors.PersistenceUnavailable()),
            InitialSchoolAssignmentOutcome.AlreadyInitialized => StatusCode(409, ApiErrors.InitialAssignmentsExist()),
            InitialSchoolAssignmentOutcome.StageMissing => BadRequest(ApiErrors.StageMissing()),
            InitialSchoolAssignmentOutcome.PeriodEnded => BadRequest(ApiErrors.PeriodClosed()),
            InitialSchoolAssignmentOutcome.ConfigurationChanged => StatusCode(409, ApiErrors.InitialAssignmentConfigurationChanged()),
            InitialSchoolAssignmentOutcome.SourceExpired => StatusCode(409, ApiErrors.InitialAssignmentSourceExpired()),
            _ => throw new InvalidOperationException("Unknown initialization outcome.")
        };
    }
    private static bool Parse(JsonElement body, out Guid? requestId)
    {
        requestId = null;
        if (body.ValueKind != JsonValueKind.Object) return false;
        var seen = false;
        foreach (var property in body.EnumerateObject())
        {
            if (property.Name != "requestId" || seen) return false;
            seen = true;
            if (property.Value.ValueKind == JsonValueKind.Null) continue;
            if (property.Value.ValueKind != JsonValueKind.String) return false;
            var value = property.Value.GetString();
            if (value?.Length != 36 || !Guid.TryParseExact(value, "D", out var parsed)) return false;
            requestId = parsed;
        }
        return ReportConfigCreationWrite.ValidRequestId(requestId);
    }
}

public sealed record InitializeSchoolVerificationsResponse(InitializationSummary Initialization);
public sealed record InitializationSummary(string Parent, string RosterRevision, int SchoolCount, string ReportCheckCount,
    string SourceRevision, DateTimeOffset CreateTime, string Etag)
{
    public static InitializationSummary From(InitializedSchoolAssignments value) => new(value.Parent,
        value.RosterRevision.ToString(CultureInfo.InvariantCulture), value.SchoolCount, value.ReportCheckCount.ToString(CultureInfo.InvariantCulture),
        value.SourceRevision, value.EstablishedAt.ToUniversalTime(), value.ETag);
}
