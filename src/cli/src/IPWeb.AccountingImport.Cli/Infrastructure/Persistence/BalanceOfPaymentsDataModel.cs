namespace IPWeb.AccountingImport.Cli.Infrastructure.Persistence;

public sealed record BalanceOfPaymentsDataModel(
    int RPT_SEQ,
    string BALANCE_PAYMENTS_KEY,
    int BALANCE_PAYMENTS_SERIAL_KEY,
    int YEAR,
    string DATA_SOURCE,
    string UNIVERSITY_KEY,
    decimal INCOME,
    decimal EXPENDITURE,
    decimal SURPLUS_OR_DEFICIT,
    string HAVE_DATA,
    string ACTIVE,
    DateTime TRX_DATE,
    string TRX_USER_KEY,
    int TRX_USER_SERIAL_KEY,
    decimal ACCUMULATED_PROFIT_AND_LOSS);
