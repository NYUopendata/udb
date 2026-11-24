using System.Data;
using IP.Verification.Application;
using IP.Verification.Application.Authorization;
using IP.Verification.Application.Persistence;
using IP.Verification.Infrastructure;
using Microsoft.Data.SqlClient;

namespace IP.Verification.Sql.Tests;

public sealed partial class PreUploadCheckCommandTests
{











    private static string SummaryParent(Fixture f) => $"verificationPeriods/{f.Period}/schoolVerifications/s1";
    private static VerificationSummaryReadService SummaryService(Fixture f, SummaryAccess? access = null)
        => new(new(access ?? new SummaryAccess(f)), new SqlVerificationSummaryReadRepository(f.Db), new(TimeSpan.FromMinutes(1)), TimeProvider.System);
    private static async Task SummaryRespond(Fixture f, string check, string comment = "")
    {
        var request = await f.Write(check: check);
        var result = await f.Repo.ExecuteAsync(f.Actor, request with { Command = request.Command with { Comment = comment } });
        Assert.Equal(PreUploadCheckWriteStatus.Committed, result.Status);
    }
    private static async Task SummaryComplete(Fixture f) { await SummaryRespond(f, "c1"); await SummaryRespond(f, "c2"); }
    private static async Task SummaryTen(Fixture f)
    {
        await f.Execute("""
            DECLARE @i int=3;
            WHILE @i<=10 BEGIN
              DECLARE @c varchar(63)='c'+CONVERT(varchar(2),@i), @r varchar(63)='r'+CONVERT(varchar(2),@i);
              INSERT verification.ReportConfig(PeriodId,ConfigId,ReportId,Stage) VALUES(@p,@r,@r,'first');
              INSERT verification.ReportCheck(PeriodId,SchoolId,CheckId,ReportId,DataRevision) VALUES(@p,'s1',@c,@r,N'資料:1');
              INSERT verification.SchoolApplicabilityMember VALUES(@p,'s1',1,@c);
              SET @i=@i+1;
            END;
            UPDATE verification.SchoolApplicabilityRevision SET ExpectedReportCount=10 WHERE PeriodId=@p AND SchoolId='s1';
            """);
    }
    private sealed class SummaryAccess(Fixture f) : IAccessGrantSource
    {
        public bool Active = true; public int Calls;
        public Task<AccessSnapshot?> ReadAsync(VerificationActor actor, CancellationToken cancellationToken)
        {
            Calls++;
            return Task.FromResult<AccessSnapshot?>(new(actor, actor == f.Actor, ["s1"], [
                new(BusinessRole.School, VerificationOperation.DownloadSignatureSummary, SummaryParent(f), Active),
                new(BusinessRole.School, VerificationOperation.ReadReportCheck, f.Name, true),
                new(BusinessRole.School, VerificationOperation.ReadReportCheck, f.Name.Replace("/c1", "/c2", StringComparison.Ordinal), true),
                new(BusinessRole.School, VerificationOperation.ReadReportCheck, f.Name.Replace("/c1", "/c3", StringComparison.Ordinal), true)]));
        }
    }
}
