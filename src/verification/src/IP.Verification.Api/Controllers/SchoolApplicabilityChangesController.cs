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
public sealed class SchoolApplicabilityChangesController(SchoolApplicabilityChangeRuntime runtime) : ControllerBase
{
    [HttpPost("/v1/verificationPeriods/{period}/schoolVerifications/{school}:changeApplicability")]
    [VerificationAccess(VerificationOperation.ChangeSchoolApplicability)]
    public async Task<IActionResult> Change(string period, string school, [FromBody] JsonElement body,
        CancellationToken cancellationToken)
    {
        if (Request.Query.Count != 0 || !TryParse(body, out var desired, out var etag, out var reason, out var requestId))
            return BadRequest(ApiErrors.InvalidRequest());
        if (runtime.Service is null) return StatusCode(503, ApiErrors.ApplicabilityChangeUnavailable());
        var actor = HttpContext.Features.Get<VerificationActor>() ?? throw new InvalidOperationException("Missing verified actor.");
        var result = await runtime.Service.ChangeAsync(actor,
            new($"verificationPeriods/{period}/schoolVerifications/{school}", desired!, etag!, reason!, requestId), cancellationToken);
        return result.Outcome switch
        {
            SchoolApplicabilityChangeOutcome.Success => Ok(SchoolApplicabilityChangeResource.From(result.Resource!)),
            SchoolApplicabilityChangeOutcome.InvalidRequest => BadRequest(ApiErrors.InvalidRequest()),
            SchoolApplicabilityChangeOutcome.Denied => StatusCode(403, ApiErrors.PermissionDenied()),
            SchoolApplicabilityChangeOutcome.AccessUnavailable => StatusCode(503, ApiErrors.AccessUnavailable()),
            SchoolApplicabilityChangeOutcome.RequestIdReused => BadRequest(ApiErrors.RequestIdReused()),
            SchoolApplicabilityChangeOutcome.NotFound => NotFound(ApiErrors.ResourceNotFound()),
            SchoolApplicabilityChangeOutcome.VersionConflict => StatusCode(409, ApiErrors.VersionConflict()),
            SchoolApplicabilityChangeOutcome.PeriodNotOpen => BadRequest(ApiErrors.PeriodNotOpen()),
            SchoolApplicabilityChangeOutcome.PeriodClosed => BadRequest(ApiErrors.PeriodClosed()),
            SchoolApplicabilityChangeOutcome.ConfigurationChanged => StatusCode(409, ApiErrors.ApplicabilityConfigurationChanged()),
            SchoolApplicabilityChangeOutcome.SourceExpired => StatusCode(409, ApiErrors.ApplicabilitySourceExpired()),
            SchoolApplicabilityChangeOutcome.DataUnavailable => StatusCode(503, ApiErrors.SchoolProgressDataUnavailable()),
            SchoolApplicabilityChangeOutcome.SourceUnavailable => StatusCode(503, ApiErrors.ApplicabilitySourceUnavailable()),
            SchoolApplicabilityChangeOutcome.PersistenceUnavailable => StatusCode(503, ApiErrors.PersistenceUnavailable()),
            _ => throw new InvalidOperationException("Unknown applicability change result.")
        };
    }

    private static bool TryParse(JsonElement body, out IReadOnlyList<string>? desired,
        out string? etag, out string? reason, out Guid? requestId)
    {
        desired = null; etag = null; reason = null; requestId = null;
        if (body.ValueKind != JsonValueKind.Object) return false;
        var seen = new HashSet<string>(StringComparer.Ordinal);
        foreach (var field in body.EnumerateObject())
        {
            if (!seen.Add(field.Name)) return false;
            switch (field.Name)
            {
                case "desiredReportConfigs":
                    if (field.Value.ValueKind != JsonValueKind.Array) return false;
                    var names = new List<string>();
                    foreach (var item in field.Value.EnumerateArray())
                    {
                        if (item.ValueKind != JsonValueKind.String) return false;
                        names.Add(item.GetString()!);
                    }
                    desired = names; break;
                case "schoolVerificationEtag":
                    if (field.Value.ValueKind != JsonValueKind.String) return false;
                    etag = field.Value.GetString(); break;
                case "reason":
                    if (field.Value.ValueKind != JsonValueKind.String) return false;
                    reason = field.Value.GetString(); break;
                case "requestId":
                    if (field.Value.ValueKind == JsonValueKind.Null) break;
                    if (field.Value.ValueKind != JsonValueKind.String) return false;
                    var value = field.Value.GetString();
                    if (value?.Length != 36 || !Guid.TryParseExact(value, "D", out var parsed)) return false;
                    requestId = parsed; break;
                default: return false;
            }
        }
        return desired is not null && etag is not null && reason is not null;
    }
}

public sealed record SchoolApplicabilityChangeResource(string Name, string ApplicabilityRevision,
    string SignatureRequirementRevision, int ExpectedReportCount, string Etag, DateTimeOffset UpdateTime)
{
    public static SchoolApplicabilityChangeResource From(SchoolApplicabilityChangeSnapshot value) => new(value.SchoolName,
        value.ApplicabilityRevision.ToString(CultureInfo.InvariantCulture),
        value.SignatureRequirementRevision.ToString(CultureInfo.InvariantCulture),
        value.ExpectedReportCount, value.ETag, value.UpdateTime.ToUniversalTime());
}
