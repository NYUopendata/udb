namespace IPWeb.AccountingImport.Cli.Infrastructure.Persistence;

public sealed record CashFlowsStatementDataModel(
    int RPT_SEQ,
    string CASH_FLOWS_KEY,
    int CASH_FLOWS_SERIAL_KEY,
    int YEAR,
    string YEAR_TYPE,
    string DATA_SOURCE,
    string UNIVERSITY_KEY,
    decimal AVAILABLE_FUNDS,
    decimal BUSINESS,
    decimal INVESTMENT,
    decimal FINANCING,
    decimal REMITTANCE_SPREAD,
    decimal TOTAL,
    string HAVE_DATA,
    string ACTIVE,
    string TRX_DATE,
    string TRX_USER_KEY,
    int TRX_USER_SERIAL_KEY);
