namespace IPWeb.AccountingImport.Cli.Infrastructure.Persistence;

public sealed record PrivateCurrentExpenditureDataModel(
    int RPT_SEQ,
    string CURRENT_EXPENDITURE_KEY,
    int CURRENT_EXPENDITURE_SERIAL_KEY,
    int YEAR,
    string YEAR_TYPE,
    string DATA_SOURCE,
    string UNIVERSITY_KEY,
    string CURRENT_EXPENDITURE_TYPE,
    decimal NT,
    decimal EXPENDITURE_PERCENT,
    string HAVE_DATA,
    string ACTIVE,
    DateTime TRX_DATE,
    string TRX_USER_KEY,
    int TRX_USER_SERIAL_KEY);
