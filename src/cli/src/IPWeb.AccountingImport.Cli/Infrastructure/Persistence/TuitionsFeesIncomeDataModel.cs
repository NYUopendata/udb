namespace IPWeb.AccountingImport.Cli.Infrastructure.Persistence;

public sealed record TuitionsFeesIncomeDataModel(
    int RPT_SEQ,
    string INCOME_KEY,
    int INCOME_SERIAL_KEY,
    int YEAR,
    string YEAR_TYPE,
    string DATA_SOURCE,
    string UNIVERSITY_KEY,
    decimal TUITION_INCOME,
    decimal TOTAL_INCOME,
    decimal INCOME_PERCENT,
    string HAVE_DATA,
    string ACTIVE,
    string TRX_DATE,
    string TRX_USER_KEY,
    int TRX_USER_SERIAL_KEY);
