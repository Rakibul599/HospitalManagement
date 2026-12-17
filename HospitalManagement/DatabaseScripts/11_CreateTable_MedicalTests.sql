-- =============================================
-- 11. Table: MedicalTests
-- TestAmount is copied from TestCatalog when the test is recorded,
-- so later price changes do not change old bills.
-- =============================================
USE HospitalManagementDb;
GO

IF OBJECT_ID(N'dbo.MedicalTests', N'U') IS NULL
BEGIN
    CREATE TABLE dbo.MedicalTests
    (
        Id               INT            NOT NULL IDENTITY(1,1),
        RegistryId       INT            NOT NULL,
        TestId           INT            NOT NULL,
        TestDate         DATE           NOT NULL,
        TestAmount       DECIMAL(10, 2) NOT NULL,
        ResultRemarks    NVARCHAR(250)  NULL,
        CreationTime     DATETIME2      NOT NULL CONSTRAINT DF_MedicalTests_CreationTime DEFAULT GETDATE(),
        ModificationTime DATETIME2      NULL,

        CONSTRAINT PK_MedicalTests PRIMARY KEY (Id),
        CONSTRAINT FK_MedicalTests_PatientRegistry FOREIGN KEY (RegistryId) REFERENCES dbo.PatientRegistry (Id),
        CONSTRAINT FK_MedicalTests_TestCatalog     FOREIGN KEY (TestId)     REFERENCES dbo.TestCatalog (Id)
    );

    CREATE INDEX IX_MedicalTests_RegistryId ON dbo.MedicalTests (RegistryId);
    CREATE INDEX IX_MedicalTests_TestId     ON dbo.MedicalTests (TestId);
END
GO
