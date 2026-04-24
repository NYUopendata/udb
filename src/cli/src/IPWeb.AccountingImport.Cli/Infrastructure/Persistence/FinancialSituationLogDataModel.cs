namespace IPWeb.AccountingImport.Cli.Infrastructure.Persistence;

public sealed record FinancialSituationLogDataModel(
    int RPT_SEQ,
    string FINANCIAL_SITUATION_KEY,
    int FINANCIAL_SITUATION_SERIAL_KEY,
    int YEAR,
    string DATA_SOURCE,
    string UNIVERSITY_KEY,
    string? AUDIT_RANGE,
    string SITUATION,
    string? FACTOR,
    int COUNT,
    string? RESULT,
    string? COMMENT,
    string HAVE_DATA,
    string ACTIVE,
    string TRX_DATE,
    string TRX_USER_KEY,
    int TRX_USER_SERIAL_KEY,
    string LOG_DATE);
