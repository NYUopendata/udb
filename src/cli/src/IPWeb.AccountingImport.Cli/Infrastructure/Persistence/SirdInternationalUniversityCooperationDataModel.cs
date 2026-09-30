namespace IPWeb.AccountingImport.Cli.Infrastructure.Persistence;

public sealed record SirdInternationalUniversityCooperationDataModel(
    int RPT_SEQ,
    string COOPERATION_KEY,
    int COOPERATION_SERIAL_KEY,
    int YEAR,
    string DATA_SOURCE,
    string UNIVERSITY_KEY,
    string NATION_ID,
    int COUNT,
    string HAVE_DATA,
    string ACTIVE,
    string TRX_DATE,
    string TRX_USER_KEY,
    int TRX_USER_SERIAL_KEY,
    string ITEM_TYPE);
