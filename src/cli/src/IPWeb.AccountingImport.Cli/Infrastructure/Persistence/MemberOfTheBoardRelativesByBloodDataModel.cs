namespace IPWeb.AccountingImport.Cli.Infrastructure.Persistence;

public sealed record MemberOfTheBoardRelativesByBloodDataModel(int rpt_seq, int serial_number, string data_source, int year, string university_key, int count, string active, string trx_date, string trx_user, int trx_user_serial_key);
