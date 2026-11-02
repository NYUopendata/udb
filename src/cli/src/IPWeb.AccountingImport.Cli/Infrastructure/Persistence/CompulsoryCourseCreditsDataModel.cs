using IPWeb.AccountingImport.Contracts.School;
namespace IPWeb.AccountingImport.Cli.Infrastructure.Persistence;

public sealed record CompulsoryCourseCreditsDataModel(int RPT_SEQ, string COURSE_CREDITS_KEY, int COURSE_CREDITS_SERIAL_KEY, string RPT_MST_KEY, string DATA_SOURCE, string UNIVERSITY_KEY, string? COLLAGE_NAME, string? ISCED_ID, string? DEPARTMENT_ID, string DEPARTMENT_NAME, string? SYSTEM_ID, decimal COMPULSORY_CREDITS, decimal ELECTIVE_CREDITS, string HAVE_DATA, string ACTIVE, string TRX_DATE, string TRX_USER_KEY, int TRX_USER_SERIAL_KEY)
{
    public static CompulsoryCourseCreditsDataModel FromPlan(CompulsoryCourseCreditsPlanRow r, string key) => new(r.RptSeq, key, r.CourseCreditsSerialKey, r.ReportMasterKey, r.DataSource, r.UniversityKey, r.CollageName, r.IscedId, r.DepartmentId, r.DepartmentName, r.SystemId, r.CompulsoryCredits, r.ElectiveCredits, r.HaveData, r.Active, r.TrxDate, r.TrxUserKey, r.TrxUserSerialKey);
}
