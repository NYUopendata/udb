using IPWeb.AccountingImport.Contracts.School;

namespace IPWeb.AccountingImport.Cli.Infrastructure.Persistence;
public sealed record MoeTuitionFeeStandardDataModel(int RPT_SEQ, string TUITION_FEE_STANDARD_KEY, int TUITION_FEE_STANDARD_SERIAL_KEY, int YEAR, string DATA_SOURCE, string UNIVERSITY_KEY, string CLASSIFICATION, string? FEE, string HAVE_DATA, string ACTIVE, string TRX_DATE, string TRX_USER_KEY, int TRX_USER_SERIAL_KEY)
{
    public static MoeTuitionFeeStandardDataModel FromPlan(MoeTuitionFeeStandardPlanRow r, string key) => new(r.RptSeq, key, r.TuitionFeeStandardSerialKey, r.Year, r.DataSource, r.UniversityKey, r.Classification, r.Fee, r.HaveData, r.Active, r.TrxDate, r.TrxUserKey, r.TrxUserSerialKey);
}
