namespace IPWeb.AccountingImport.Cli.Infrastructure.Persistence;

public sealed record WebAddressDataModel(
    int RPT_SEQ,
    string WEB_ADDRESS_KEY,
    int WEB_ADDRESS_SERIAL_KEY,
    int? YEAR,
    string DATA_SOURCE,
    string UNIVERSITY_KEY,
    string WEB_ADDRESS,
    string HAVE_DATA,
    string ACTIVE,
    DateTime TRX_DATE,
    string TRX_USER_KEY,
    int TRX_USER_SERIAL_KEY);
