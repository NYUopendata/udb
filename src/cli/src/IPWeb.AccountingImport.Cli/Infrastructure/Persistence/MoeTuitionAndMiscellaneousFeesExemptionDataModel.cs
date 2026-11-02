namespace IPWeb.AccountingImport.Cli.Infrastructure.Persistence;

public sealed record MoeTuitionAndMiscellaneousFeesExemptionDataModel(int RPT_SEQ, string FEES_EXEMPTION_KEY, int FEES_EXEMPTION_SERIAL_KEY, string RPT_MST_KEY, string DATA_SOURCE, string UNIVERSITY_KEY, string KIND, int? COUNT, string HAVE_DATA, string ACTIVE, string TRX_DATE, string TRX_USER_KEY, int TRX_USER_SERIAL_KEY);
