namespace IPWeb.AccountingImport.Cli.Infrastructure.Persistence;

public sealed record StudentInternshipSituationDataModel(
    int rpt_seq,
    int serial_number,
    string id,
    int year,
    string data_source,
    string university_key,
    string isced_id,
    string department_name,
    string school_system_id,
    string active,
    string trx_date,
    string trx_user,
    int trx_user_serial_key);

public sealed record StudentInternshipSituationStatDataModel(
    int rpt_seq,
    int serial_number,
    string situation_id,
    string internship,
    string gender,
    int count,
    string active,
    string trx_date,
    string trx_user,
    int trx_user_serial_key);

public sealed record StudentInternshipSituationHourDataModel(
    int rpt_seq,
    int serial_number,
    string situation_id,
    string internship,
    decimal total_hour,
    string active,
    string trx_date,
    string trx_user,
    int trx_user_serial_key);

