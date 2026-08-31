namespace IPWeb.AccountingImport.Cli.Infrastructure.Persistence;

public sealed record InstitutionalEvaluationDataModel(
    int RPT_SEQ,
    string INSTITUTIONAL_EVALUATION_KEY,
    int VERSION,
    int CYCLE_START,
    int CYCLE_END,
    int CYCLE_SEQ,
    string DATA_SOURCE,
    string UNIVERSITY_KEY,
    string CATEGORY,
    string VALUE,
    string HAVE_DATA,
    string ACTIVE,
    string TRX_DATE,
    string TRX_USER_KEY,
    int TRX_USER_SERIAL_KEY,
    string NAME);
