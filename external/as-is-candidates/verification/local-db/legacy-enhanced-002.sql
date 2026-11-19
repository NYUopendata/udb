-- LOCAL SANDBOX ONLY. Bindings identify stable legacy rows and cannot be retargeted.
CREATE TRIGGER verification_ext.TR_VE_PeriodBinding_Immutable
ON verification_ext.PeriodBinding AFTER UPDATE
AS
BEGIN
    SET NOCOUNT ON;
    THROW 51062,'Period binding is immutable',1;
END;
GO
CREATE TRIGGER verification_ext.TR_VE_ReportBinding_Immutable
ON verification_ext.ReportBinding AFTER UPDATE
AS
BEGIN
    SET NOCOUNT ON;
    THROW 51063,'Report binding is immutable',1;
END;
