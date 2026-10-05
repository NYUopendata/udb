namespace IPWeb.AccountingImport.Cli.Infrastructure.Persistence;
public sealed record StatUniversityAreaOfLandDataModel(int RPT_SEQ, string LAND_KEY, int LAND_SERIAL_KEY, int YEAR, string DATA_SOURCE, string UNIVERSITY_KEY, string COUNTY_ID, string ARCHITECTRUE_TYPE, decimal AREA, string HAVE_DATA, string ACTIVE, string TRX_DATE, string TRX_USER_KEY, int TRX_USER_SERIAL_KEY)
{
    public static StatUniversityAreaOfLandDataModel FromPlan(IPWeb.AccountingImport.Contracts.School.StatUniversityAreaOfLandPlanRow r, string key) => new(r.RptSeq, key, r.LandSerialKey, r.Year, r.DataSource, r.UniversityKey, r.CountyId, r.ArchitectureType, r.Area, r.HaveData, r.Active, r.TrxDate, r.TrxUserKey, r.TrxUserSerialKey);
}
