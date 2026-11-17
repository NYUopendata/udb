-- Disposable SQL-only behavior prototype, NOT production API/schema.
-- IsAdmin is an explicit test input, NOT a real authentication mechanism.
CREATE SCHEMA sim;
GO
CREATE TABLE sim.Work (
 Period varchar(12) NOT NULL, Report varchar(12) NOT NULL, School varchar(12) NOT NULL,
 Completed bit NOT NULL, Locked bit NOT NULL, Actor varchar(40) NULL, Comment nvarchar(200) NULL,
 PRIMARY KEY(Period,Report,School));
CREATE TABLE sim.Signature (
 Period varchar(12) NOT NULL, School varchar(12) NOT NULL, Valid bit NOT NULL,
 PRIMARY KEY(Period,School));
INSERT sim.Work
 SELECT p.Period,r.Report,u.UNIVERSITY_KEY,1,1,NULL,NULL
 FROM dbo.SBRD_UNIVERSITY_MTL u CROSS JOIN (VALUES ('P1'),('P2')) p(Period)
 CROSS JOIN (VALUES ('R1'),('R2')) r(Report);
INSERT sim.Signature SELECT DISTINCT Period,School,1 FROM sim.Work;
GO
CREATE PROCEDURE sim.DataChanged @Period varchar(12), @Report varchar(12), @School varchar(12)
AS
BEGIN
 SET XACT_ABORT ON;
 BEGIN TRANSACTION;
 UPDATE sim.Work SET Completed=0,Locked=0 WHERE Period=@Period AND Report=@Report AND School=@School;
 IF @@ROWCOUNT <> 1 BEGIN ROLLBACK; THROW 51001,'Unknown assignment',1; END;
 UPDATE sim.Signature SET Valid=0 WHERE Period=@Period AND School=@School;
 COMMIT;
END;
GO
CREATE PROCEDURE sim.Respond @Period varchar(12), @Report varchar(12), @School varchar(12),
 @Actor varchar(40), @Comment nvarchar(200)
AS
BEGIN
 SET XACT_ABORT ON;
 BEGIN TRANSACTION;
 UPDATE sim.Work SET Completed=1,Actor=@Actor,Comment=@Comment
 WHERE Period=@Period AND Report=@Report AND School=@School AND Locked=0;
 IF @@ROWCOUNT <> 1 BEGIN ROLLBACK; THROW 51002,'Locked or absent',1; END;
 UPDATE sim.Signature SET Valid=0 WHERE Period=@Period AND School=@School;
 COMMIT;
END;
GO
CREATE PROCEDURE sim.UploadSignature @Period varchar(12), @School varchar(12)
AS
BEGIN
 SET XACT_ABORT ON;
 BEGIN TRANSACTION;
 IF NOT EXISTS(SELECT 1 FROM sim.Work WHERE Period=@Period AND School=@School)
 OR EXISTS(SELECT 1 FROM sim.Work WITH(UPDLOCK,HOLDLOCK) WHERE Period=@Period AND School=@School AND Completed=0)
 BEGIN ROLLBACK; THROW 51003,'Incomplete',1; END;
 UPDATE sim.Signature SET Valid=1 WHERE Period=@Period AND School=@School;
 UPDATE sim.Work SET Locked=1 WHERE Period=@Period AND School=@School;
 COMMIT;
END;
GO
CREATE PROCEDURE sim.Unlock @IsAdmin bit, @Period varchar(12), @School varchar(12), @Report varchar(12)=NULL
AS
BEGIN
 IF @IsAdmin <> 1 OR @IsAdmin IS NULL THROW 51004,'Admin required',1;
 UPDATE sim.Work SET Locked=0 WHERE Period=@Period AND School=@School AND (@Report IS NULL OR Report=@Report);
END;
