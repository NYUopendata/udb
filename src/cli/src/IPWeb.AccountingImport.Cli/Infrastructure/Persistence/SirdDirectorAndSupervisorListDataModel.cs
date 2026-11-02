namespace IPWeb.AccountingImport.Cli.Infrastructure.Persistence;

public sealed record SirdDirectorAndSupervisorListDataModel(int RPT_SEQ, string DIRECTOR_AND_SUPERVISOR_KEY, int DIRECTOR_AND_SUPERVISOR_SERIAL_KEY, string YEAR, string DATA_SOURCE, string UNIVERSITY_KEY, string CORPORATE_NAME, string STATUS, string GENDER, string? NAME, string PERIOD, string BEGIN_DATE, string END_DATE, string HAVE_DATA, string ACTIVE, string TRX_DATE, string TRX_USER_KEY, int TRX_USER_SERIAL_KEY);
