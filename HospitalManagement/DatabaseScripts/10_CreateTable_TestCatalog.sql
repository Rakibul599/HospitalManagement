-- =============================================
-- 10. Table: TestCatalog
-- Status : 10 = Active, 20 = Inactive
-- =============================================
USE HospitalManagementDb;
GO

IF OBJECT_ID(N'dbo.TestCatalog', N'U') IS NULL
BEGIN
    CREATE TABLE dbo.TestCatalog
    (
        Id               INT            NOT NULL IDENTITY(1,1),
        TestName         NVARCHAR(100)  NOT NULL,
        TestAmount       DECIMAL(10, 2) NOT NULL,
        Status           INT            NOT NULL CONSTRAINT DF_TestCatalog_Status           DEFAULT 10,
        CreationTime     DATETIME2      NOT NULL CONSTRAINT DF_TestCatalog_CreationTime     DEFAULT GETDATE(),
        ModificationTime DATETIME2      NOT NULL CONSTRAINT DF_TestCatalog_ModificationTime DEFAULT GETDATE(),

        CONSTRAINT PK_TestCatalog PRIMARY KEY (Id),
        CONSTRAINT UQ_TestCatalog_TestName UNIQUE (TestName)
    );
END
GO
