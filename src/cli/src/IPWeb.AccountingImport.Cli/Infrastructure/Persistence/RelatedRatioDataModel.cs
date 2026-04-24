namespace IPWeb.AccountingImport.Cli.Infrastructure.Persistence;

public sealed record RelatedRatioDataModel(
    int RPT_SEQ,
    string RELATED_RATIO_KEY,
    int RELATED_RATIO_SERIAL_KEY,
    int YEAR,
    string DATA_SOURCE,
    string UNIVERSITY_KEY,
    string RATIO_TYPE,
    decimal ACCOUNTING_PERCENT,
    string HAVE_DATA,
    string ACTIVE,
    DateTime TRX_DATE,
    string TRX_USER_KEY,
    int TRX_USER_SERIAL_KEY);
