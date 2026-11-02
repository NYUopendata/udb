namespace IPWeb.AccountingImport.Cli.Infrastructure.Persistence;
public sealed record MoeLectureInfoDataModel(int RPT_SEQ, string LECTURE_INFO_KEY, int LECTURE_INFO_SERIAL_KEY, string RPT_MST_KEY, string DATA_SOURCE, string UNIVERSITY_KEY, string SYSTEM_ID, string SUBJECT_TYPE, string COURSE_TYPE, int EACH_SEMESTER_COUNT, int BETWEEN_100_AND_199_COUNT, int OVER_200_COUNT, string HAVE_DATA, string ACTIVE, string TRX_DATE, string TRX_USER_KEY, int TRX_USER_SERIAL_KEY)
{
    public static MoeLectureInfoDataModel FromPlan(IPWeb.AccountingImport.Contracts.School.MoeLectureInfoPlanRow r, string key) => new(r.RptSeq, key, r.LectureInfoSerialKey, r.PeriodKey, r.DataSource, r.UniversityKey, r.SystemId, r.SubjectType, r.CourseType, r.EachSemesterCount, r.Between100And199Count, r.Over200Count, r.HaveData, r.Active, r.TrxDate, r.TrxUserKey, r.TrxUserSerialKey);
}
