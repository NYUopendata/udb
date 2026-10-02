namespace IPWeb.AccountingImport.Cli.Infrastructure.Persistence;

public sealed record StudentInternshipInstitutionDataModel(
    int rpt_seq,
    int serial_number,
    string id,
    int year,
    string data_source,
    string university_key,
    string isced_id,
    string department_name,
    string school_system_id,
    string industry,
    int count,
    string active,
    string trx_date,
    string trx_user,
    int trx_user_serial_key);

public sealed record StudentInternshipInstitutionEquityDataModel(
    int rpt_seq,
    int serial_number,
    string internship_id,
    string equity,
    string item,
    int count,
    string active,
    string trx_date,
    string trx_user,
    int trx_user_serial_key);
