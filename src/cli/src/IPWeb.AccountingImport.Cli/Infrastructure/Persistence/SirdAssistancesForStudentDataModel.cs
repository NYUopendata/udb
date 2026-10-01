namespace IPWeb.AccountingImport.Cli.Infrastructure.Persistence;

public sealed record SirdAssistancesForStudentDataModel(
    int RPT_SEQ,
    string ASSISTANCES_KEY,
    int ASSISTANCES_SERIAL_KEY,
    string DATA_SOURCE,
    string RPT_MST_KEY,
    string UNIVERSITY_KEY,
    string? MEASURES_KIND,
    string? GENDER,
    int? COUNT,
    decimal? MOE_DOLLAR,
    decimal? SCHOOL_DOLLAR,
    string HAVE_DATA,
    string ACTIVE,
    string TRX_DATE,
    string TRX_USER_KEY,
    int TRX_USER_SERIAL_KEY);
