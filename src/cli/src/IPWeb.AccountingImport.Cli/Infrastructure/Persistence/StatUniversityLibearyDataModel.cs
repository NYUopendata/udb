namespace IPWeb.AccountingImport.Cli.Infrastructure.Persistence;
public sealed record StatUniversityLibearyDataModel(int RPT_SEQ, string UNIVERSITY_LIBEARY_KEY, int UNIVERSITY_LIBEARY_SERIAL_KEY, int YEAR, string DATA_SOURCE, string UNIVERSITY_KEY, string MIDEA, int COUNT, string HAVE_DATA, string ACTIVE, string TRX_DATE, string TRX_USER_KEY, int TRX_USER_SERIAL_KEY)
{
    public static StatUniversityLibearyDataModel FromPlan(IPWeb.AccountingImport.Contracts.School.StatUniversityLibearyPlanRow r, string key) => new(r.RptSeq, key, r.UniversityLibearySerialKey, r.Year, r.DataSource, r.UniversityKey, r.Midea, r.Count, r.HaveData, r.Active, r.TrxDate, r.TrxUserKey, r.TrxUserSerialKey);
}
