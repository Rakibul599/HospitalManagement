-- =============================================
-- 02. Table: Patient
-- Gender     : 1 = Male, 2 = Female, 3 = Other
-- BloodGroup : 1 = A+, 2 = A-, 3 = B+, 4 = B-, 5 = AB+, 6 = AB-, 7 = O+, 8 = O-
-- =============================================
USE HospitalManagementDb;
GO

IF OBJECT_ID(N'dbo.Patient', N'U') IS NULL
BEGIN
    CREATE TABLE dbo.Patient
    (
        Id                INT            NOT NULL IDENTITY(1,1),
        FullName          NVARCHAR(60)   NOT NULL,
        Age               INT            NOT NULL,
        Gender            INT            NOT NULL,
        BloodGroup        INT            NULL,
        Phone             VARCHAR(20)    NULL,
        Address           VARCHAR(150)   NULL,
        EmergencyContract VARCHAR(20)    NULL,
        CreationTime      DATETIME       NOT NULL CONSTRAINT DF_Patient_CreationTime     DEFAULT GETDATE(),
        ModificationTime  DATETIME       NOT NULL CONSTRAINT DF_Patient_ModificationTime DEFAULT GETDATE(),

        CONSTRAINT PK_Patient PRIMARY KEY (Id)
    );
END
GO
