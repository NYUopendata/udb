-- Container-only acceptance schema, derived from read-only production metadata.

-- No production DDL is executed by this file.

CREATE TABLE [dbo].[SYS_B_PERIOD] (
    [PERIOD_KEY] varchar(12) COLLATE Chinese_Taiwan_Stroke_CI_AS NOT NULL,
    [PERIOD_SERIAL_KEY] int NOT NULL,
    [YEAR] int NOT NULL,
    [SEMESTER] int NOT NULL,
    [ACTIVE] varchar(1) COLLATE Chinese_Taiwan_Stroke_CI_AS NOT NULL,
    [TRX_DATE] varchar(19) COLLATE Chinese_Taiwan_Stroke_CI_AS NOT NULL,
    [TRX_USER_KEY] varchar(12) COLLATE Chinese_Taiwan_Stroke_CI_AS NOT NULL,
    [TRX_USER_SERIAL_KEY] int NOT NULL,
    [RPT_SEQ] int IDENTITY(1,1) NOT NULL,
    CONSTRAINT [PK_SYS_B_PERIOD] PRIMARY KEY ([RPT_SEQ])
);

CREATE TABLE [dbo].[SYS_B_UNIVERSITY] (
    [UNIVERSITY_KEY] nvarchar(12) COLLATE Chinese_Taiwan_Stroke_CI_AS NOT NULL,
    [UNIVERSITY_SERIAL_KEY] int NOT NULL,
    [RPT_MST_KEY] nvarchar(12) COLLATE Chinese_Taiwan_Stroke_CI_AS NULL,
    [CUSTOMIEZ_UNIVERSITY_ID] nvarchar(12) COLLATE Chinese_Taiwan_Stroke_CI_AS NOT NULL,
    [UNIVERSITY_ID] nvarchar(12) COLLATE Chinese_Taiwan_Stroke_CI_AS NOT NULL,
    [UNIVERSITY_TYPE] nvarchar(12) COLLATE Chinese_Taiwan_Stroke_CI_AS NOT NULL,
    [UNIVERSITY_KIND] nvarchar(12) COLLATE Chinese_Taiwan_Stroke_CI_AS NOT NULL,
    [UNIVERSITY_SORT] nvarchar(12) COLLATE Chinese_Taiwan_Stroke_CI_AS NOT NULL,
    [IMPORT_TYPE] nvarchar(12) COLLATE Chinese_Taiwan_Stroke_CI_AS NOT NULL,
    [UNIVERSITY_NAME] nvarchar(80) COLLATE Chinese_Taiwan_Stroke_CI_AS NOT NULL,
    [SHORT_NAME] nvarchar(40) COLLATE Chinese_Taiwan_Stroke_CI_AS NULL,
    [ENGLISH_NAME] nvarchar(100) COLLATE Chinese_Taiwan_Stroke_CI_AS NULL,
    [WEB_ADDRESS] nvarchar(100) COLLATE Chinese_Taiwan_Stroke_CI_AS NULL,
    [COMMENT] nvarchar(1800) COLLATE Chinese_Taiwan_Stroke_CI_AS NULL,
    [ACTIVE] nvarchar(1) COLLATE Chinese_Taiwan_Stroke_CI_AS NOT NULL,
    [TRX_DATE] nvarchar(19) COLLATE Chinese_Taiwan_Stroke_CI_AS NOT NULL,
    [TRX_USER_KEY] nvarchar(12) COLLATE Chinese_Taiwan_Stroke_CI_AS NOT NULL,
    [TRX_USER_SERIAL_KEY] int NOT NULL,
    [RPT_SEQ] int IDENTITY(1,1) NOT NULL,
    CONSTRAINT [PK_SYS_B_UNIVERSITY] PRIMARY KEY ([RPT_SEQ])
);

CREATE TABLE [dbo].[SYS_B_UNIVERSITY_AREA] (
    [UNIVERSITY_AREA_KEY] nvarchar(12) COLLATE Chinese_Taiwan_Stroke_CI_AS NOT NULL,
    [UNIVERSITY_AREA_SERIAL_KEY] int NOT NULL,
    [UNIVERSITY_KEY] nvarchar(12) COLLATE Chinese_Taiwan_Stroke_CI_AS NOT NULL,
    [AREA_NAME] nvarchar(80) COLLATE Chinese_Taiwan_Stroke_CI_AS NULL,
    [UNIVERSITY_TYPE] nvarchar(1) COLLATE Chinese_Taiwan_Stroke_CI_AS NOT NULL,
    [ADDRESS_NUMBER] nvarchar(12) COLLATE Chinese_Taiwan_Stroke_CI_AS NOT NULL,
    [ADDRESS] nvarchar(200) COLLATE Chinese_Taiwan_Stroke_CI_AS NULL,
    [AREA_PHONE_NUMBER] nvarchar(6) COLLATE Chinese_Taiwan_Stroke_CI_AS NULL,
    [PHONE] nvarchar(100) COLLATE Chinese_Taiwan_Stroke_CI_AS NULL,
    [WEB_ADDRESS] nvarchar(100) COLLATE Chinese_Taiwan_Stroke_CI_AS NULL,
    [AREA_FAX_NUMBER] nvarchar(6) COLLATE Chinese_Taiwan_Stroke_CI_AS NULL,
    [FAX] nvarchar(100) COLLATE Chinese_Taiwan_Stroke_CI_AS NULL,
    [EXTENSION] nvarchar(100) COLLATE Chinese_Taiwan_Stroke_CI_AS NULL,
    [COUNTY_ID] nvarchar(12) COLLATE Chinese_Taiwan_Stroke_CI_AS NOT NULL,
    [COL_OF_LEETER] nvarchar(1) COLLATE Chinese_Taiwan_Stroke_CI_AS NULL,
    [ACTIVE] nvarchar(1) COLLATE Chinese_Taiwan_Stroke_CI_AS NOT NULL,
    [TRX_DATE] nvarchar(19) COLLATE Chinese_Taiwan_Stroke_CI_AS NOT NULL,
    [TRX_USER_KEY] nvarchar(12) COLLATE Chinese_Taiwan_Stroke_CI_AS NOT NULL,
    [TRX_USER_SERIAL_KEY] int NOT NULL,
    [RPT_SEQ] int IDENTITY(1,1) NOT NULL,
    [THIRD_DISTRICT] nvarchar(12) COLLATE Chinese_Taiwan_Stroke_CI_AS NULL,
    CONSTRAINT [PK_SYS_B_UNIVERSITY_AREA] PRIMARY KEY ([RPT_SEQ])
);
