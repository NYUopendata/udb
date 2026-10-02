namespace IPWeb.AccountingImport.Cli.Infrastructure.Persistence;

public sealed record MoePartTimeStudentAssistantDataModel(
    int RPT_SEQ,
    string STUDENT_ASSISTANT_KEY,
    int STUDENT_ASSISTANT_SERIAL_KEY,
    int YEAR,
    string DATA_SOURCE,
    string UNIVERSITY_KEY,
    string ASSISTANT_TYPE,
    int? COUNT,
    string HAVE_DATA,
    string ACTIVE,
    string TRX_DATE,
    string TRX_USER_KEY,
    int TRX_USER_SERIAL_KEY);
