-- =============================================
-- 04. Table: Doctors
-- Status : 10 = Active, 20 = Inactive
-- =============================================
USE HospitalManagementDb;
GO

IF OBJECT_ID(N'dbo.Doctors', N'U') IS NULL
BEGIN
    CREATE TABLE dbo.Doctors
    (
        Id               INT            NOT NULL IDENTITY(1,1),
        FullName         NVARCHAR(100)  NOT NULL,
        Specialization   NVARCHAR(100)  NULL,
        Status           INT            NOT NULL CONSTRAINT DF_Doctors_Status       DEFAULT 10,
        CreationTime     DATETIME2      NOT NULL CONSTRAINT DF_Doctors_CreationTime DEFAULT GETDATE(),
        ModificationTime DATETIME2      NULL,

        CONSTRAINT PK_Doctors PRIMARY KEY (Id)
    );
END
GO
