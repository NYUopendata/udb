namespace IPWeb.AccountingImport.IntegrationTests;

// Independent DDL snapshots from Docs/ERD/HEIP_114_PRODUCTION/tables, not runtime models.
internal static class AccountingRollbackSchema
{
    public static void Create(LocalSqlDatabase database, string table)
    {
        var sql = table switch
        {
            "ACCOUNTING_RELATED_RATIO" => """
                CREATE TABLE [dbo].[ACCOUNTING_RELATED_RATIO] (
                    [RPT_SEQ] INT NOT NULL,
                    [RELATED_RATIO_KEY] VARCHAR(12) NOT NULL,
                    [RELATED_RATIO_SERIAL_KEY] INT NOT NULL,
                    [YEAR] INT NOT NULL,
                    [DATA_SOURCE] VARCHAR(12) NOT NULL,
                    [UNIVERSITY_KEY] VARCHAR(12) NOT NULL,
                    [RATIO_TYPE] VARCHAR(40) NOT NULL,
                    [ACCOUNTING_PERCENT] DECIMAL(15, 5) NOT NULL,
                    [HAVE_DATA] VARCHAR(1) NOT NULL,
                    [ACTIVE] VARCHAR(1) NOT NULL,
                    [TRX_DATE] VARCHAR(19) NOT NULL,
                    [TRX_USER_KEY] VARCHAR(12) NOT NULL,
                    [TRX_USER_SERIAL_KEY] INT NOT NULL,
                    CONSTRAINT [PK_ACCOUNTING_RELATED_RATIO] PRIMARY KEY ([RPT_SEQ])
                );
                INSERT dbo.ACCOUNTING_RELATED_RATIO VALUES (0,'000000000001',1,113,'N/A','EXISTING','TotalIncome',1.25,'Y','N','2025/01/02 03:04:05','Robot',1);
                """,
            "ACCOUNTING_PRIVATE_ALL_INCOMES" => """
                CREATE TABLE [dbo].[ACCOUNTING_PRIVATE_ALL_INCOMES] (
                    [RPT_SEQ] INT NOT NULL,
                    [PRIVATE_ALL_INCOMES_KEY] VARCHAR(12) NOT NULL,
                    [PRIVATE_ALL_INCOMES_SERIAL_KEY] INT NOT NULL,
                    [YEAR] INT NOT NULL,
                    [YEAR_TYPE] VARCHAR(12) NOT NULL,
                    [DATA_SOURCE] VARCHAR(12) NOT NULL,
                    [UNIVERSITY_KEY] VARCHAR(12) NOT NULL,
                    [INCOMES_TYPE] VARCHAR(12) NOT NULL,
                    [NT] DECIMAL(15, 5) NOT NULL,
                    [INCOMES_PERCENT] DECIMAL(12, 4) NOT NULL,
                    [HAVE_DATA] VARCHAR(1) NOT NULL,
                    [ACTIVE] VARCHAR(1) NOT NULL,
                    [TRX_DATE] VARCHAR(19) NOT NULL,
                    [TRX_USER_KEY] VARCHAR(12) NOT NULL,
                    [TRX_USER_SERIAL_KEY] INT NOT NULL,
                    CONSTRAINT [PK_ACCOUNTING_PRIVATE_ALL_INCOMES] PRIMARY KEY ([RPT_SEQ])
                );
                INSERT dbo.ACCOUNTING_PRIVATE_ALL_INCOMES VALUES (0,'000000000001',1,113,'SY','ACCOUNTING','EXISTING','TUITION',1.25,2.5,'Y','N','2025/01/02 03:04:05','Robot',1);
                """,
            "ACCOUNTING_PRIVATE_CURRENT_EXPENDITURE" => """
                CREATE TABLE [dbo].[ACCOUNTING_PRIVATE_CURRENT_EXPENDITURE] (
                    [RPT_SEQ] INT NOT NULL,
                    [CURRENT_EXPENDITURE_KEY] VARCHAR(12) NOT NULL,
                    [CURRENT_EXPENDITURE_SERIAL_KEY] INT NOT NULL,
                    [YEAR] INT NOT NULL,
                    [YEAR_TYPE] VARCHAR(12) NOT NULL,
                    [DATA_SOURCE] VARCHAR(12) NOT NULL,
                    [UNIVERSITY_KEY] VARCHAR(12) NOT NULL,
                    [CURRENT_EXPENDITURE_TYPE] VARCHAR(40) NOT NULL,
                    [NT] DECIMAL(15, 5) NOT NULL,
                    [EXPENDITURE_PERCENT] DECIMAL(12, 4) NOT NULL,
                    [HAVE_DATA] VARCHAR(1) NOT NULL,
                    [ACTIVE] VARCHAR(1) NOT NULL,
                    [TRX_DATE] VARCHAR(19) NOT NULL,
                    [TRX_USER_KEY] VARCHAR(12) NOT NULL,
                    [TRX_USER_SERIAL_KEY] INT NOT NULL,
                    CONSTRAINT [PK_ACCOUNTING_PRIVATE_CURRENT_EXPENDITURE] PRIMARY KEY ([RPT_SEQ])
                );
                INSERT dbo.ACCOUNTING_PRIVATE_CURRENT_EXPENDITURE VALUES (0,'000000000001',1,113,'SY','ACCOUNTING','EXISTING','PERSONNEL',1.25,2.5,'Y','N','2025/01/02 03:04:05','Robot',1);
                """,
            "ACCOUNTING_PRIVATE_CAPITAL_EXPENDITURE" => """
                CREATE TABLE [dbo].[ACCOUNTING_PRIVATE_CAPITAL_EXPENDITURE] (
                    [RPT_SEQ] INT NOT NULL,
                    [CAPITAL_EXPENDITURE_KEY] VARCHAR(12) NOT NULL,
                    [CAPITAL_EXPENDITURE_SERIAL_KEY] INT NOT NULL,
                    [YEAR] INT NOT NULL,
                    [YEAR_TYPE] VARCHAR(12) NOT NULL,
                    [DATA_SOURCE] VARCHAR(12) NOT NULL,
                    [UNIVERSITY_KEY] VARCHAR(12) NOT NULL,
                    [CAPITAL_EXPENDITURE_TYPE] VARCHAR(40) NOT NULL,
                    [NT] DECIMAL(15, 5) NOT NULL,
                    [HAVE_DATA] VARCHAR(1) NOT NULL,
                    [ACTIVE] VARCHAR(1) NOT NULL,
                    [TRX_DATE] VARCHAR(19) NOT NULL,
                    [TRX_USER_KEY] VARCHAR(12) NOT NULL,
                    [TRX_USER_SERIAL_KEY] INT NOT NULL,
                    CONSTRAINT [PK_ACCOUNTING_PRIVATE_CAPITAL_EXPENDITURE] PRIMARY KEY ([RPT_SEQ])
                );
                INSERT dbo.ACCOUNTING_PRIVATE_CAPITAL_EXPENDITURE VALUES (0,'000000000001',1,113,'SY','ACCOUNTING','EXISTING','EQUIPMENT',1.25,'Y','N','2025/01/02 03:04:05','Robot',1);
                """,
            _ => throw new ArgumentOutOfRangeException(nameof(table))
        };
        database.CreateSequence(1);
        database.Execute(sql);
    }
}
