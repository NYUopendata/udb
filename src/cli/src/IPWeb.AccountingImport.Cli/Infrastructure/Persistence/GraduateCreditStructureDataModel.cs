using IPWeb.AccountingImport.Contracts.School;
namespace IPWeb.AccountingImport.Cli.Infrastructure.Persistence;

public sealed record GraduateCreditStructureDataModel(int RPT_SEQ, string CREDIT_STRUCTURE_KEY, int CREDIT_STRUCTURE_SERIAL_KEY, string? YEAR, string DATA_SOURCE, string UNIVERSITY_KEY, string? COLLAGE_NAME, string? ISCED_ID, string DEPARTMENT_ID, string DEPARTMENT_NAME, string? SYSTEM_ID, string CLASS, string SUBJECT_TYPE, decimal CREDITS, string HAVE_DATA, string ACTIVE, string TRX_DATE, string TRX_USER_KEY, int TRX_USER_SERIAL_KEY, string AREA_ID)
{
    public static GraduateCreditStructureDataModel FromPlan(GraduateCreditStructurePlanRow r, string key, string area) => new(r.RptSeq, key, r.CreditStructureSerialKey, r.Year, r.DataSource, r.UniversityKey, r.CollageName, r.IscedId, r.DepartmentId, r.DepartmentName, r.SystemId, r.Class, r.SubjectType, r.Credits, r.HaveData, r.Active, r.TrxDate, r.TrxUserKey, r.TrxUserSerialKey, area);
}
