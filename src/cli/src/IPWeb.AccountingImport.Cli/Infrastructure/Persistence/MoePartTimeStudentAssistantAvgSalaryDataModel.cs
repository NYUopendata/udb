namespace IPWeb.AccountingImport.Cli.Infrastructure.Persistence;

public sealed record MoePartTimeStudentAssistantAvgSalaryDataModel(
    int RPT_SEQ,
    string ASSISTANT_IMPLEMENTATION_KEY,
    int ASSISTANT_IMPLEMENTATION_SERIAL_KEY,
    int YEAR,
    string DATA_SOURCE,
    string UNIVERSITY_KEY,
    string WORKING_MONTH,
    string ASSISTANT_TYPE,
    string SALARY_TYPE,
    int COUNT,
    string HAVE_DATA,
    string ACTIVE,
    string TRX_DATE,
    string TRX_USER_KEY,
    int TRX_USER_SERIAL_KEY);
