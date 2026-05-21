namespace IPWeb.AccountingImport.Cli.Infrastructure.Persistence;

public sealed record TeacherTeachingRatioDataModel(
    int rpt_seq,
    int serial_number,
    string id,
    string data_source,
    string period_key,
    string university_key,
    decimal full_time_teacher_teaching_ratio,
    decimal part_time_teacher_teaching_ratio,
    string active,
    string trx_date,
    string trx_user,
    int trx_user_serial_key);

public sealed record CourseTeachingAllocationDataModel(
    int rpt_seq,
    int serial_number,
    string teacher_course_id,
    string teacher_type,
    string course_type,
    int allocation,
    string active,
    string trx_date,
    string trx_user,
    int trx_user_serial_key);
