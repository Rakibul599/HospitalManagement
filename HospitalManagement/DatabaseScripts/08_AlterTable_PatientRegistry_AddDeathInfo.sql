-- =============================================
-- 08. PatientRegistry: death information
-- Filled only when a patient is released as Deceased (Status = 30).
-- Safe to run more than once.
-- =============================================
USE HospitalManagementDb;
GO

IF COL_LENGTH(N'dbo.PatientRegistry', N'DateOfDeath') IS NULL
BEGIN
    ALTER TABLE dbo.PatientRegistry ADD DateOfDeath DATE NULL;
END
GO

IF COL_LENGTH(N'dbo.PatientRegistry', N'ReasonOfDeath') IS NULL
BEGIN
    ALTER TABLE dbo.PatientRegistry ADD ReasonOfDeath VARCHAR(200) NULL;
END
GO
