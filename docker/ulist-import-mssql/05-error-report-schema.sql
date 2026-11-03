-- Container-only schema; generated from core/design/ulist-cli-migration/evidence/error-export-schema-i39.json (QCT_EXPERTISE_ERROR / SYS_B_USER only).

-- Does not reproduce physical filegroups, statistics, compression or server settings.

CREATE TABLE [dbo].[QCT_EXPERTISE_ERROR] (
    [RPT_SEQ] int IDENTITY(1,1) NOT NULL,
    [EXPERTISE_ERROR_KEY] nvarchar(12) COLLATE Chinese_Taiwan_Stroke_CI_AS NOT NULL,
    [EXPERTISE_ERROR_SERIAL_KEY] int NOT NULL,
    [TEACHER_KEY] nvarchar(50) COLLATE Chinese_Taiwan_Stroke_CI_AS NOT NULL,
    [ERROR_COLUMN] nvarchar(15) COLLATE Chinese_Taiwan_Stroke_CI_AS NULL,
    [ERROR_ID] nvarchar(12) COLLATE Chinese_Taiwan_Stroke_CI_AS NOT NULL,
    [COMMENT] nvarchar(200) COLLATE Chinese_Taiwan_Stroke_CI_AS NULL,
    [ACTIVE] nvarchar(1) COLLATE Chinese_Taiwan_Stroke_CI_AS NOT NULL,
    [TRX_DATE] nvarchar(19) COLLATE Chinese_Taiwan_Stroke_CI_AS NOT NULL,
    [TRX_USER_KEY] nvarchar(12) COLLATE Chinese_Taiwan_Stroke_CI_AS NOT NULL,
    [TRX_USER_SERIAL_KEY] int NOT NULL,
    CONSTRAINT [PK_QCT_EXPERTISE_ERROR] PRIMARY KEY CLUSTERED ([RPT_SEQ] ASC) WITH (IGNORE_DUP_KEY = OFF),
    CONSTRAINT [UK_QCT_EXPERTISE_ERROR] UNIQUE NONCLUSTERED ([EXPERTISE_ERROR_KEY] ASC, [TEACHER_KEY] ASC) WITH (IGNORE_DUP_KEY = OFF)
);

CREATE TABLE [dbo].[SYS_B_USER] (
    [RPT_SEQ] int IDENTITY(1,1) NOT NULL,
    [USER_KEY] varchar(12) COLLATE Chinese_Taiwan_Stroke_CI_AS NOT NULL,
    [USER_SERIAL_KEY] int NOT NULL,
    [USER_ID] varchar(40) COLLATE Chinese_Taiwan_Stroke_CI_AS NOT NULL,
    [USER_NAME] nvarchar(80) COLLATE Chinese_Taiwan_Stroke_CI_AS NOT NULL,
    [JOB_TITLE] varchar(40) COLLATE Chinese_Taiwan_Stroke_CI_AS NOT NULL,
    [ACCOUT_SECRETKEY] varchar(255) COLLATE Chinese_Taiwan_Stroke_CI_AS NULL,
    [PASSWORD] varchar(100) COLLATE Chinese_Taiwan_Stroke_CI_AS NOT NULL,
    [E_MAIL] varchar(100) COLLATE Chinese_Taiwan_Stroke_CI_AS NOT NULL,
    [TELEPHONE] varchar(40) COLLATE Chinese_Taiwan_Stroke_CI_AS NULL,
    [EXTENSION] varchar(40) COLLATE Chinese_Taiwan_Stroke_CI_AS NULL,
    [IP_ADR] varchar(40) COLLATE Chinese_Taiwan_Stroke_CI_AS NOT NULL,
    [MOBILE_PHONE] varchar(40) COLLATE Chinese_Taiwan_Stroke_CI_AS NULL,
    [FIRST_TIME] varchar(1) COLLATE Chinese_Taiwan_Stroke_CI_AS NOT NULL,
    [ACTIVE] varchar(1) COLLATE Chinese_Taiwan_Stroke_CI_AS NOT NULL,
    [TRX_DATE] varchar(19) COLLATE Chinese_Taiwan_Stroke_CI_AS NOT NULL,
    [TRX_USER_KEY] varchar(12) COLLATE Chinese_Taiwan_Stroke_CI_AS NOT NULL,
    [TRX_USER_SERIAL_KEY] int NOT NULL,
    [ORGAN_ID] varchar(8) COLLATE Chinese_Taiwan_Stroke_CI_AS NULL,
    [ORGAN_NAME] varchar(100) COLLATE Chinese_Taiwan_Stroke_CI_AS NULL,
    [PWD] varchar(100) COLLATE Chinese_Taiwan_Stroke_CI_AS NULL,
    [ERROR_TIMES] int NULL CONSTRAINT [DF__SYS_B_USE__ERROR__62108194] DEFAULT ((0)),
    CONSTRAINT [PK_SYS_B_USER] PRIMARY KEY CLUSTERED ([RPT_SEQ] ASC) WITH (IGNORE_DUP_KEY = OFF),
    CONSTRAINT [UK_SYS_B_USER] UNIQUE NONCLUSTERED ([USER_KEY] ASC, [USER_SERIAL_KEY] ASC, [USER_ID] ASC, [E_MAIL] ASC, [IP_ADR] ASC) WITH (IGNORE_DUP_KEY = OFF)
);
