namespace IPWeb.AccountingImport.Cli.Infrastructure.Persistence;

public sealed record BalanceSheetDataModel(
    int RPT_SEQ,
    string BALANCE_SHEET_KEY,
    int BALANCE_SHEET_SERIAL_KEY,
    int YEAR,
    string YEAR_TYPE,
    string DATA_SOURCE,
    string UNIVERSITY_KEY,
    decimal LIABILITIES,
    decimal ASSETS,
    decimal BALANCE_PERCENT,
    string HAVE_DATA,
    string ACTIVE,
    string TRX_DATE,
    string TRX_USER_KEY,
    int TRX_USER_SERIAL_KEY);
