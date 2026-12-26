-- SQL Server 2019+ | SSMS or sqlcmd -b -f 65001
USE master;
GO
IF DB_ID(N'QLYBENHVIENDAKHOA') IS NULL
    EXEC(N'CREATE DATABASE QLYBENHVIENDAKHOA');
GO
USE QLYBENHVIENDAKHOA;
GO
SET QUOTED_IDENTIFIER ON;
SET ANSI_NULLS ON;
SET ANSI_PADDING ON;
SET ANSI_WARNINGS ON;
SET ARITHABORT ON;
SET CONCAT_NULL_YIELDS_NULL ON;
SET NUMERIC_ROUNDABORT OFF;
SET NOCOUNT ON;
SET XACT_ABORT ON;
IF DB_NAME() <> 'QLYBENHVIENDAKHOA' THROW 51000, 'Wrong database', 1;
IF OBJECT_ID('dbo.HospitalSchema') IS NOT NULL
BEGIN
    PRINT 'Existing base schema detected.';
    RETURN;
END;
IF EXISTS (SELECT 1 FROM sys.tables WHERE is_ms_shipped=0)
    THROW 51000, 'Refusing to initialize a nonempty database', 1;
BEGIN TRAN;
CREATE TABLE dbo.HospitalSchema(VersionNumber int PRIMARY KEY);
CREATE TABLE dbo.Departments(
    Id int IDENTITY PRIMARY KEY, Name nvarchar(100) NOT NULL UNIQUE);
CREATE TABLE dbo.Wards(
    Id int IDENTITY PRIMARY KEY, DepartmentId int NOT NULL REFERENCES dbo.Departments,
    Name nvarchar(100) NOT NULL, UNIQUE(DepartmentId,Name));
CREATE TABLE dbo.Beds(
    Id int IDENTITY PRIMARY KEY, WardId int NOT NULL REFERENCES dbo.Wards,
    Code nvarchar(40) NOT NULL, DailyRate decimal(15,0) NOT NULL CHECK(DailyRate>=0),
    IsActive bit NOT NULL DEFAULT 1, UNIQUE(WardId,Code));
CREATE TABLE dbo.Patients(
    Id int IDENTITY PRIMARY KEY, FullName nvarchar(120) NOT NULL, BirthDate date NOT NULL,
    Gender nvarchar(20) NOT NULL, Phone varchar(20) NULL, InsuranceNumber varchar(30) NULL,
    CoveragePercent int NOT NULL CHECK(CoveragePercent BETWEEN 0 AND 100),
    CHECK (CoveragePercent=0 OR InsuranceNumber IS NOT NULL));
CREATE UNIQUE INDEX UX_Insurance ON dbo.Patients(InsuranceNumber) WHERE InsuranceNumber IS NOT NULL;
CREATE TABLE dbo.Users(
    Id int IDENTITY PRIMARY KEY, Username varchar(50) NOT NULL UNIQUE,
    PasswordHash nvarchar(512) NOT NULL, FullName nvarchar(120) NOT NULL,
    Role varchar(20) NOT NULL CHECK(Role IN ('Admin','Doctor','Nurse','Caregiver','Accountant','Patient')),
    PatientId int NULL REFERENCES dbo.Patients, IsActive bit NOT NULL DEFAULT 1,
    CHECK((Role='Patient' AND PatientId IS NOT NULL) OR (Role<>'Patient' AND PatientId IS NULL)));
CREATE UNIQUE INDEX UX_AccountPatient ON dbo.Users(PatientId) WHERE PatientId IS NOT NULL;
CREATE TABLE dbo.Doctors(
    UserId int PRIMARY KEY REFERENCES dbo.Users, DepartmentId int NOT NULL REFERENCES dbo.Departments);
CREATE TABLE dbo.Nurses(
    UserId int PRIMARY KEY REFERENCES dbo.Users, DepartmentId int NOT NULL REFERENCES dbo.Departments);
CREATE TABLE dbo.Admissions(
    Id int IDENTITY PRIMARY KEY, PatientId int NOT NULL REFERENCES dbo.Patients,
    DoctorId int NOT NULL REFERENCES dbo.Doctors(UserId), BedId int NOT NULL REFERENCES dbo.Beds,
    DailyRate decimal(15,0) NOT NULL, InsuranceNumber varchar(30) NULL, CoveragePercent int NOT NULL,
    AdmittedAt datetime2(3) NOT NULL DEFAULT SYSUTCDATETIME(), DischargedAt datetime2(3) NULL,
    AdmittedBy int NOT NULL REFERENCES dbo.Users, DischargedBy int NULL REFERENCES dbo.Users,
    CHECK(DischargedAt IS NULL OR DischargedAt>=AdmittedAt));
CREATE UNIQUE INDEX UX_BedOccupied ON dbo.Admissions(BedId) WHERE DischargedAt IS NULL;
CREATE UNIQUE INDEX UX_OneStay ON dbo.Admissions(PatientId) WHERE DischargedAt IS NULL;
CREATE TABLE dbo.MedicalRecords(
    AdmissionId int PRIMARY KEY REFERENCES dbo.Admissions,
    Symptoms nvarchar(2000) NOT NULL, Diagnosis nvarchar(2000) NOT NULL,
    TreatmentPlan nvarchar(2000) NOT NULL, Summary nvarchar(2000) NULL,
    Revision int NOT NULL DEFAULT 1, ModifiedBy int NOT NULL REFERENCES dbo.Users,
    ModifiedAt datetime2(3) NOT NULL DEFAULT SYSUTCDATETIME(), ChangeReason nvarchar(300) NOT NULL);
CREATE TABLE dbo.RecordAudit(
    Id bigint IDENTITY PRIMARY KEY, AdmissionId int NOT NULL REFERENCES dbo.MedicalRecords,
    Revision int NOT NULL, ActorId int NOT NULL REFERENCES dbo.Users, ChangedAt datetime2(3) NOT NULL,
    Reason nvarchar(300) NOT NULL, BeforeJson nvarchar(max) NULL, AfterJson nvarchar(max) NOT NULL,
    UNIQUE(AdmissionId, Revision));
EXEC(N'CREATE TRIGGER dbo.LogRecord ON dbo.MedicalRecords AFTER INSERT, UPDATE AS
BEGIN
    SET NOCOUNT ON;
    INSERT dbo.RecordAudit(AdmissionId,Revision,ActorId,ChangedAt,Reason,BeforeJson,AfterJson)
    SELECT i.AdmissionId,i.Revision,i.ModifiedBy,i.ModifiedAt,i.ChangeReason,
        CASE WHEN d.AdmissionId IS NOT NULL THEN
          (SELECT d.Symptoms,d.Diagnosis,d.TreatmentPlan,d.Summary FOR JSON PATH, INCLUDE_NULL_VALUES, WITHOUT_ARRAY_WRAPPER) END,
        (SELECT i.Symptoms,i.Diagnosis,i.TreatmentPlan,i.Summary FOR JSON PATH, INCLUDE_NULL_VALUES, WITHOUT_ARRAY_WRAPPER)
    FROM inserted i LEFT JOIN deleted d ON d.AdmissionId=i.AdmissionId;
END');
EXEC(N'CREATE TRIGGER dbo.ProtectAudit ON dbo.RecordAudit INSTEAD OF UPDATE,DELETE AS
BEGIN
    THROW 51001, ''Audit history is append only'', 1;
END');
CREATE TABLE dbo.Treatments(
    Id int IDENTITY PRIMARY KEY, AdmissionId int NOT NULL REFERENCES dbo.Admissions,
    Description nvarchar(1500) NOT NULL, Cost decimal(15,0) NOT NULL CHECK(Cost>=0),
    Covered bit NOT NULL, CreatedBy int NOT NULL REFERENCES dbo.Users, CreatedAt datetime2(3) NOT NULL DEFAULT SYSUTCDATETIME());
CREATE TABLE dbo.LabResults(
    Id int IDENTITY PRIMARY KEY, AdmissionId int NOT NULL REFERENCES dbo.Admissions,
    TestName nvarchar(120) NOT NULL, Result nvarchar(1500) NOT NULL,
    Cost decimal(15,0) NOT NULL CHECK(Cost>=0), Covered bit NOT NULL,
    CreatedBy int NOT NULL REFERENCES dbo.Users, CreatedAt datetime2(3) NOT NULL DEFAULT SYSUTCDATETIME());
CREATE TABLE dbo.Surgeries(
    Id int IDENTITY PRIMARY KEY, AdmissionId int NOT NULL REFERENCES dbo.Admissions,
    DoctorId int NOT NULL REFERENCES dbo.Doctors(UserId), Kind varchar(20) NOT NULL CHECK(Kind IN ('Surgery','Procedure')),
    Name nvarchar(150) NOT NULL, Room nvarchar(60) NOT NULL, StartsAt datetime2(3) NOT NULL,
    EndsAt datetime2(3) NOT NULL, CHECK(StartsAt<EndsAt),
    Status varchar(20) NOT NULL DEFAULT 'Scheduled' CHECK(Status IN ('Scheduled','Completed','Cancelled')),
    Cost decimal(15,0) NOT NULL CHECK(Cost>=0), Covered bit NOT NULL,
    UpdatedBy int NOT NULL REFERENCES dbo.Users, UpdatedAt datetime2(3) NOT NULL DEFAULT SYSUTCDATETIME());
CREATE INDEX IX_Schedule ON dbo.Surgeries(Status,StartsAt,EndsAt);
CREATE INDEX IX_TreatmentStay ON dbo.Treatments(AdmissionId);
CREATE INDEX IX_LabStay ON dbo.LabResults(AdmissionId);
CREATE INDEX IX_SurgeryStay ON dbo.Surgeries(AdmissionId);
CREATE TABLE dbo.Invoices(
    Id int IDENTITY PRIMARY KEY, AdmissionId int NOT NULL UNIQUE REFERENCES dbo.Admissions,
    IssuedAt datetime2(3) NOT NULL, BedDays int NOT NULL CHECK(BedDays>0),
    BedCost decimal(18,0) NOT NULL, TreatmentCost decimal(18,0) NOT NULL,
    LabCost decimal(18,0) NOT NULL, SurgeryCost decimal(18,0) NOT NULL,
    EligibleCost decimal(18,0) NOT NULL, InsuranceAmount decimal(18,0) NOT NULL,
    Total AS (BedCost+TreatmentCost+LabCost+SurgeryCost),
    PatientDue AS (BedCost+TreatmentCost+LabCost+SurgeryCost-InsuranceAmount),
    PaidAt datetime2(3) NULL, PaidBy int NULL REFERENCES dbo.Users,
    CHECK(InsuranceAmount BETWEEN 0 AND EligibleCost),
    CHECK(EligibleCost BETWEEN 0 AND (BedCost+TreatmentCost+LabCost+SurgeryCost)));
INSERT dbo.Departments(Name) VALUES (N'Nội tổng hợp'),(N'Ngoại tổng hợp');
INSERT dbo.Wards(DepartmentId,Name) VALUES (1,N'Phòng 101'),(2,N'Phòng 201');
INSERT dbo.Beds(WardId,Code,DailyRate) VALUES (1,N'101-A',250000),(1,N'101-B',250000),(2,N'201-A',350000);
INSERT dbo.HospitalSchema VALUES(1);
COMMIT;
PRINT 'Hospital schema created.';
GO
-- Upgrade both a fresh installation and an existing version 1 database.
IF DB_NAME() <> 'QLYBENHVIENDAKHOA' THROW 51000, 'Wrong database', 1;
SET XACT_ABORT ON;
BEGIN TRAN;
IF EXISTS (SELECT 1 FROM dbo.HospitalSchema WITH (UPDLOCK,HOLDLOCK) WHERE VersionNumber=1)
BEGIN
    ALTER TABLE dbo.MedicalRecords ADD IsDeleted bit NOT NULL CONSTRAINT DF_RecordDeleted DEFAULT 0;
    ALTER TABLE dbo.Invoices ADD CoveragePercent int NULL CHECK(CoveragePercent BETWEEN 0 AND 100),
        Note nvarchar(300) NULL;
    CREATE TABLE dbo.ChangeHistory(
        Id bigint IDENTITY PRIMARY KEY,
        AdmissionId int NOT NULL REFERENCES dbo.Admissions,
        Entity varchar(20) NOT NULL, EntityId int NOT NULL,
        ActionName varchar(10) NOT NULL,
        ActorId int NOT NULL REFERENCES dbo.Users,
        ChangedAt datetime2(3) NOT NULL DEFAULT SYSUTCDATETIME(),
        BeforeJson nvarchar(max) NOT NULL CHECK(ISJSON(BeforeJson)=1));
    CREATE INDEX IX_Changes ON dbo.ChangeHistory(AdmissionId,Entity,EntityId);
    EXEC(N'CREATE TRIGGER dbo.ProtectChanges ON dbo.ChangeHistory INSTEAD OF UPDATE,DELETE AS
    BEGIN
        THROW 51001, ''Change history is append only'', 1;
    END');
    EXEC(N'ALTER TRIGGER dbo.LogRecord ON dbo.MedicalRecords AFTER INSERT, UPDATE AS
BEGIN
    SET NOCOUNT ON;
    INSERT dbo.RecordAudit(AdmissionId,Revision,ActorId,ChangedAt,Reason,BeforeJson,AfterJson)
    SELECT i.AdmissionId,i.Revision,i.ModifiedBy,i.ModifiedAt,i.ChangeReason,
        CASE WHEN d.AdmissionId IS NOT NULL THEN
          (SELECT d.Symptoms,d.Diagnosis,d.TreatmentPlan,d.Summary,d.IsDeleted FOR JSON PATH, INCLUDE_NULL_VALUES, WITHOUT_ARRAY_WRAPPER) END,
        (SELECT i.Symptoms,i.Diagnosis,i.TreatmentPlan,i.Summary,i.IsDeleted FOR JSON PATH, INCLUDE_NULL_VALUES, WITHOUT_ARRAY_WRAPPER)
    FROM inserted i LEFT JOIN deleted d ON d.AdmissionId=i.AdmissionId;
END');
    UPDATE dbo.HospitalSchema SET VersionNumber=2 WHERE VersionNumber=1;
    PRINT 'Upgraded hospital schema to v2.';
END;
COMMIT;
GO

