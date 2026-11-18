-- Candidate complete period roster, independent of response history and individual report permissions.
-- No backfill: an absent root/current pointer is unknown, never an established empty roster.
CREATE TABLE verification.PeriodSchoolRoster (
    PeriodId varchar(63) COLLATE Latin1_General_100_BIN2 NOT NULL,
    CurrentRosterRevision bigint NULL,
    Version rowversion NOT NULL,
    CONSTRAINT PK_PeriodSchoolRoster PRIMARY KEY(PeriodId),
    CONSTRAINT CK_Roster_PeriodId CHECK(PeriodId NOT LIKE '%[^a-z0-9-]%' AND PeriodId LIKE '[a-z0-9]%' AND PeriodId LIKE '%[a-z0-9]')
);
CREATE TABLE verification.PeriodSchoolRosterRevision (
    PeriodId varchar(63) COLLATE Latin1_General_100_BIN2 NOT NULL,
    RosterRevision bigint NOT NULL,
    ExpectedSchoolCount int NOT NULL,
    EstablishedAtUtc datetime2(7) NOT NULL,
    SourceRevision nvarchar(max) NOT NULL,
    CONSTRAINT PK_PeriodSchoolRosterRevision PRIMARY KEY(PeriodId,RosterRevision),
    CONSTRAINT FK_RosterRevision_Roster FOREIGN KEY(PeriodId) REFERENCES verification.PeriodSchoolRoster(PeriodId),
    CONSTRAINT CK_RosterRevision_Values CHECK(RosterRevision>0 AND ExpectedSchoolCount>=0 AND LEN(SourceRevision)>0)
);
CREATE TABLE verification.PeriodSchoolRosterMember (
    PeriodId varchar(63) COLLATE Latin1_General_100_BIN2 NOT NULL,
    RosterRevision bigint NOT NULL,
    SchoolId varchar(63) COLLATE Latin1_General_100_BIN2 NOT NULL,
    StatisticalCode nvarchar(max) NOT NULL,
    CONSTRAINT PK_PeriodSchoolRosterMember PRIMARY KEY(PeriodId,RosterRevision,SchoolId),
    CONSTRAINT FK_RosterMember_Revision FOREIGN KEY(PeriodId,RosterRevision) REFERENCES verification.PeriodSchoolRosterRevision(PeriodId,RosterRevision),
    CONSTRAINT FK_RosterMember_School FOREIGN KEY(PeriodId,SchoolId) REFERENCES verification.SchoolVerification(PeriodId,SchoolId),
    CONSTRAINT CK_RosterMember_Code CHECK(LEN(StatisticalCode)>0)
);
ALTER TABLE verification.PeriodSchoolRoster ADD CONSTRAINT FK_Roster_CurrentRevision
    FOREIGN KEY(PeriodId,CurrentRosterRevision) REFERENCES verification.PeriodSchoolRosterRevision(PeriodId,RosterRevision);
