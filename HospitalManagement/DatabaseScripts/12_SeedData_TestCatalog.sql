-- =============================================
-- 12. Seed data: TestCatalog
-- Safe to run more than once: only inserts tests that do not exist yet.
-- =============================================
USE HospitalManagementDb;
GO

INSERT INTO dbo.TestCatalog (TestName, TestAmount, Status)
SELECT s.TestName, s.TestAmount, 10
FROM (VALUES
        (N'CBC',                600.00),
        (N'Chest X-Ray',        800.00),
        (N'ECG (Cardiogram)',   500.00),
        (N'Troponin I',        1500.00),
        (N'Echocardiogram',    3000.00),
        (N'Lipid Profile',     1200.00),
        (N'Angiogram',        18000.00),
        (N'Blood Sugar',        200.00),
        (N'Serum Creatinine',   500.00),
        (N'Urine R/E',          300.00),
        (N'HbA1c',             1200.00),
        (N'Serum Electrolytes',1500.00),
        (N'CT Scan',           6000.00),
        (N'MRI',              12000.00)
     ) AS s (TestName, TestAmount)
WHERE NOT EXISTS (SELECT 1 FROM dbo.TestCatalog t WHERE t.TestName = s.TestName);
GO
