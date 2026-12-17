-- =============================================
-- 13. Seed data: MedicalTests (optional)
-- Requires 07 (PatientRegistry seed) and 12 (TestCatalog seed).
-- Adds tests to the seeded registries H0002, H0003 and H0004. These are
-- already released, so their PaidAmount is raised by the same total to
-- keep their Due at 0.
-- Runs only once (skipped when MedicalTests already has rows).
-- =============================================
USE HospitalManagementDb;
GO

IF NOT EXISTS (SELECT 1 FROM dbo.MedicalTests)
BEGIN
    SET XACT_ABORT ON;
    BEGIN TRANSACTION;

    DECLARE @Seed TABLE (SortNo INT, RegistryId INT, TestName NVARCHAR(100), TestDate DATE, ResultRemarks NVARCHAR(250));

    INSERT INTO @Seed (SortNo, RegistryId, TestName, TestDate, ResultRemarks)
    VALUES
        -- H0002: Rokeya Begum, diabetic ketoacidosis
        ( 1, 2, N'Blood Sugar',        '20261127', N'22 mmol/L'),
        ( 2, 2, N'CBC',                '20261127', N'Normal'),
        ( 3, 2, N'Serum Creatinine',   '20261128', N'Normal'),
        ( 4, 2, N'Urine R/E',          '20261128', N'Ketone +'),
        -- H0003: Jamal Uddin, stroke
        ( 5, 3, N'CT Scan',            '20261205', N'Intracerebral bleed'),
        ( 6, 3, N'CBC',                '20261205', N'Normal'),
        ( 7, 3, N'ECG (Cardiogram)',   '20261205', N'Sinus rhythm'),
        ( 8, 3, N'Blood Sugar',        '20261205', N'7.8 mmol/L'),
        ( 9, 3, N'Serum Electrolytes', '20261206', N'Na low'),
        (10, 3, N'Serum Creatinine',   '20261206', N'Normal'),
        (11, 3, N'Urine R/E',          '20261206', N'Normal'),
        (12, 3, N'MRI',                '20261207', N'Bleed extending'),
        -- H0004: Abdul Karim, chest pain (observation)
        (13, 4, N'ECG (Cardiogram)',   '20260531', N'Normal'),
        (14, 4, N'CBC',                '20260531', N'Normal'),
        (15, 4, N'Blood Sugar',        '20260601', N'5.6 mmol/L');

    -- Only for registries that exist and are released (not admitted)
    INSERT INTO dbo.MedicalTests (RegistryId, TestId, TestDate, TestAmount, ResultRemarks)
    SELECT s.RegistryId, c.Id, s.TestDate, c.TestAmount, s.ResultRemarks
    FROM   @Seed s
           INNER JOIN dbo.TestCatalog     c ON c.TestName = s.TestName
           INNER JOIN dbo.PatientRegistry r ON r.Id = s.RegistryId AND r.Status <> 10
    ORDER BY s.SortNo;

    UPDATE r
    SET    r.PaidAmount = r.PaidAmount + t.Total
    FROM   dbo.PatientRegistry r
           INNER JOIN (SELECT RegistryId, SUM(TestAmount) AS Total
                       FROM dbo.MedicalTests GROUP BY RegistryId) t ON t.RegistryId = r.Id;

    COMMIT TRANSACTION;
END
GO
