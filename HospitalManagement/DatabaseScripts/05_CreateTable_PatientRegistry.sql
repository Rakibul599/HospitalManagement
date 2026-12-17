-- =============================================
-- 05. Table: PatientRegistry (Admission)
-- Status : 10 = Admitted, 20 = Released, 30 = Deceased
-- =============================================
USE HospitalManagementDb;
GO

IF OBJECT_ID(N'dbo.PatientRegistry', N'U') IS NULL
BEGIN
    CREATE TABLE dbo.PatientRegistry
    (
        Id               INT            NOT NULL IDENTITY(1,1),
        PatientId        INT            NOT NULL,
        DoctorId         INT            NOT NULL,
        AdmitDate        DATETIME       NOT NULL,
        Diagnosis        VARCHAR(200)   NOT NULL,
        CabinNo          VARCHAR(50)    NOT NULL,
        CabinFeePerDay   DECIMAL(10, 2) NOT NULL,
        DoctorFee        DECIMAL(10, 2) NOT NULL,
        OtherCharges     DECIMAL(10, 2) NOT NULL CONSTRAINT DF_PatientRegistry_OtherCharges     DEFAULT 0,
        PaidAmount       DECIMAL(10, 2) NOT NULL,
        ReleaseDate      DATETIME       NULL,
        Status           INT            NOT NULL CONSTRAINT DF_PatientRegistry_Status           DEFAULT 10,
        CreationTime     DATETIME       NOT NULL CONSTRAINT DF_PatientRegistry_CreationTime     DEFAULT GETDATE(),
        ModificationTime DATETIME       NOT NULL CONSTRAINT DF_PatientRegistry_ModificationTime DEFAULT GETDATE(),

        CONSTRAINT PK_PatientRegistry PRIMARY KEY (Id),
        CONSTRAINT FK_PatientRegistry_Patient FOREIGN KEY (PatientId) REFERENCES dbo.Patient (Id),
        CONSTRAINT FK_PatientRegistry_Doctors FOREIGN KEY (DoctorId)  REFERENCES dbo.Doctors (Id)
    );

    CREATE INDEX IX_PatientRegistry_PatientId ON dbo.PatientRegistry (PatientId);
    CREATE INDEX IX_PatientRegistry_DoctorId  ON dbo.PatientRegistry (DoctorId);
END
GO
