namespace IPWeb.AccountingImport.Cli.Infrastructure.Persistence;

public sealed record PrivateAllIncomesDataModel(
    int RPT_SEQ,
    string PRIVATE_ALL_INCOMES_KEY,
    int PRIVATE_ALL_INCOMES_SERIAL_KEY,
    int YEAR,
    string YEAR_TYPE,
    string DATA_SOURCE,
    string UNIVERSITY_KEY,
    string INCOMES_TYPE,
    decimal NT,
    decimal INCOMES_PERCENT,
    string HAVE_DATA,
    string ACTIVE,
    DateTime TRX_DATE,
    string TRX_USER_KEY,
    int TRX_USER_SERIAL_KEY);
