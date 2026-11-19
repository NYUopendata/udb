-- LOCAL SANDBOX ONLY. A response event must link an exact old RESULT from the bound school/form.
CREATE TRIGGER verification_ext.TR_VE_ResponseHistory_Scope
ON verification_ext.ResponseHistory AFTER INSERT
AS
BEGIN
    SET NOCOUNT ON;
    IF EXISTS (
        SELECT 1 FROM inserted h
        JOIN verification_ext.CheckCurrent c
          ON c.PeriodId=h.PeriodId AND c.SchoolId=h.SchoolId AND c.CheckId=h.CheckId
        JOIN verification_ext.SchoolBinding s
          ON s.PeriodId=c.PeriodId AND s.SchoolId=c.SchoolId
        JOIN verification_ext.ReportBinding b
          ON b.PeriodId=c.PeriodId AND b.ConfigId=c.ConfigId
        JOIN dbo.QA_OPENDATA_STAT_AUDIT_RESULT r ON r.RPT_SEQ=h.LegacyResultSeq
        WHERE h.EventKind='RESPONDED'
          AND (r.UNIVERSITY_KEY IS NULL
            OR r.UNIVERSITY_KEY COLLATE Latin1_General_100_BIN2
                <> s.LegacySchoolKey COLLATE Latin1_General_100_BIN2
            OR r.QA_OPENDATA_STAT_KEY COLLATE Latin1_General_100_BIN2
                <> b.LegacyFormKey COLLATE Latin1_General_100_BIN2
            OR r.ERROR_ID COLLATE Latin1_General_100_BIN2 <> N'已檢核'
            OR r.ACTIVE COLLATE Latin1_General_100_BIN2 <> N'Y')
    ) THROW 51066,'Legacy result does not match bound school and form',1;
END;
