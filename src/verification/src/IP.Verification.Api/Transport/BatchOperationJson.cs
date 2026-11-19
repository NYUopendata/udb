using Google.LongRunning;
using Google.Protobuf;
using Google.Protobuf.Reflection;
using Google.Protobuf.WellKnownTypes;
using IP.Verification.Api.Controllers;
using IP.Verification.Application;
using IP.Verification.Application.Persistence;
using P = IP.Verification.Api.Transport.Protobuf;

namespace IP.Verification.Api.Transport;

internal static class BatchOperationJson
{
    public static string Format(BatchOperationView view) => new BatchOperationProjection().Format(view);
    public static string Format(BatchOperationListPage page) => new BatchOperationProjection().Format(page);
}

internal sealed class BatchOperationProjection
{
    private static readonly JsonFormatter Formatter = new(JsonFormatter.Settings.Default.WithFormatDefaultValues(true)
        .WithTypeRegistry(TypeRegistry.FromMessages(P.BatchRespondReportChecksMetadata.Descriptor,
            P.BatchRespondReportChecksResponse.Descriptor, Google.Rpc.ErrorInfo.Descriptor, Google.Rpc.LocalizedMessage.Descriptor)));

    public string Format(BatchOperationView view) => Formatter.Format(Project(view));
    public string Format(BatchOperationListPage page)
    {
        var response = new ListOperationsResponse { NextPageToken = page.NextPageToken };
        response.Operations.Add(page.Operations.Select(Project));
        return Formatter.Format(response);
    }
    private Operation Project(BatchOperationView view)
    {
        var metadata = new P.BatchRespondReportChecksMetadata
        {
            Parent = view.Parent, TotalCount = view.TotalCount, SucceededCount = view.SucceededCount,
            FailedCount = view.FailedCount, PendingCount = view.PendingCount,
            CreateTime = Timestamp.FromDateTimeOffset(view.CreateTime)
        };
        if (view.CompleteTime is { } completed) metadata.CompleteTime = Timestamp.FromDateTimeOffset(completed);
        foreach (var item in view.Items)
        {
            metadata.Items.Add(new P.BatchRespondItem { Index = item.Index, Name = item.Name, State = item.State switch
            {
                BatchItemState.Pending => P.BatchRespondItem.Types.State.Pending,
                BatchItemState.Running => P.BatchRespondItem.Types.State.Running,
                BatchItemState.Succeeded => P.BatchRespondItem.Types.State.Succeeded,
                BatchItemState.Failed => P.BatchRespondItem.Types.State.Failed,
                _ => throw new InvalidOperationException("Invalid batch item state.")
            }});
            if (item.Failure is { } failure) metadata.FailedRequests.Add(item.Index, ItemError(failure));
        }
        var operation = new Operation { Name = view.Name, Done = view.Done, Metadata = Any.Pack(metadata) };
        if (view.Done)
        {
            if (view.Error is { } error) operation.Error = OperationError(error.Kind);
            else
            {
                var response = new P.BatchRespondReportChecksResponse();
                foreach (var success in view.SuccessfulResults)
                {
                    var resource = ReportCheckResource.From(success.Resource);
                    var check = new P.ReportCheck { Name = resource.Name, ReportConfig = resource.ReportConfig,
                        Section = resource.Section, DataRevision = resource.DataRevision,
                        ResponseRevision = success.Resource.ResponseRevision, State = resource.State, Etag = resource.Etag };
                    if (resource.CurrentResponse is not null) check.CurrentResponse = resource.CurrentResponse;
                    // Operation read permission says nothing about current check read/write grants.
                    // Historical command output has no current allowedActions.
                    response.SuccessfulResults.Add(new P.BatchRespondSuccess { Index = success.Index, ReportCheck = check });
                }
                operation.Response = Any.Pack(response);
            }
        }
        return operation;
    }
    private Google.Rpc.Status ItemError(BatchItemFailure failure) => failure switch
    {
        BatchItemFailure.InvalidRequest => Status(3, ApiErrors.InvalidRequest()),
        BatchItemFailure.Denied => Status(7, ApiErrors.PermissionDenied()),
        BatchItemFailure.AccessUnavailable => Status(14, ApiErrors.AccessUnavailable()),
        BatchItemFailure.NotFound => Status(5, ApiErrors.ResourceNotFound()),
        BatchItemFailure.DataUnavailable => Status(14, ApiErrors.ReportCheckDataUnavailable()),
        BatchItemFailure.VersionConflict => Status(10, ApiErrors.VersionConflict()),
        BatchItemFailure.DataRevisionConflict => Status(9, ApiErrors.DataRevisionChanged()),
        BatchItemFailure.RequestIdReused => Status(3, ApiErrors.RequestIdReused()),
        BatchItemFailure.PeriodNotOpen => Status(9, ApiErrors.PeriodNotOpen()),
        BatchItemFailure.PeriodClosed => Status(9, ApiErrors.PeriodClosed()),
        BatchItemFailure.ReportClosed => Status(9, ApiErrors.ConfigClosed()),
        BatchItemFailure.PostUploadPolicyRequired => Status(9, ApiErrors.CheckLocked()),
        BatchItemFailure.StorageRolledBack => Status(13, ApiErrors.BatchItemStorageRolledBack()),
        _ => throw new InvalidOperationException("Invalid batch item failure.")
    };
    private Google.Rpc.Status OperationError(BatchOperationFailureKind kind) => kind switch
    {
        BatchOperationFailureKind.Internal => Status(13, ApiErrors.BatchOperationFailed()),
        BatchOperationFailureKind.Unavailable => Status(14, ApiErrors.BatchOperationUnavailable()),
        BatchOperationFailureKind.CorruptJournal => Status(15, ApiErrors.BatchOperationCorrupt()),
        _ => throw new InvalidOperationException("Invalid batch operation failure.")
    };
    private Google.Rpc.Status Status(int canonicalCode, ApiErrorEnvelope envelope)
    {
        var error = envelope.Error;
        var info = error.Details.OfType<ErrorInfo>().Single();
        var localized = error.Details.OfType<LocalizedMessage>().Single();
        // Only stable, public classifications are projected. No command text,
        // raw exception, storage metadata or HTTP status number enters Status.
        var status = new Google.Rpc.Status { Code = canonicalCode, Message = error.Message };
        status.Details.Add(Any.Pack(new Google.Rpc.ErrorInfo { Reason = info.Reason, Domain = info.Domain }));
        status.Details.Add(Any.Pack(new Google.Rpc.LocalizedMessage { Locale = localized.Locale, Message = localized.Message }));
        return status;
    }
}
