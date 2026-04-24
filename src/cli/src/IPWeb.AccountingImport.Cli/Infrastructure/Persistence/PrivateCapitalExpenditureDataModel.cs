namespace IPWeb.AccountingImport.Cli.Infrastructure.Persistence;

public sealed record PrivateCapitalExpenditureDataModel(
    int RPT_SEQ,
    string CAPITAL_EXPENDITURE_KEY,
    int CAPITAL_EXPENDITURE_SERIAL_KEY,
    int YEAR,
    string YEAR_TYPE,
    string DATA_SOURCE,
    string UNIVERSITY_KEY,
    string CAPITAL_EXPENDITURE_TYPE,
    decimal NT,
    string HAVE_DATA,
    string ACTIVE,
    DateTime TRX_DATE,
    string TRX_USER_KEY,
    int TRX_USER_SERIAL_KEY);
