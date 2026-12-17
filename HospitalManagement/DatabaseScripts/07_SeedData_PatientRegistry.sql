-- =============================================
-- 07. Seed data: PatientRegistry (optional)
-- Requires seed data from 03 (Patient) and 06 (Doctors)
-- =============================================
USE HospitalManagementDb;
GO

IF NOT EXISTS (SELECT 1 FROM dbo.PatientRegistry)
BEGIN
    INSERT INTO dbo.PatientRegistry
        (PatientId, DoctorId, AdmitDate, Diagnosis, CabinNo, CabinFeePerDay, DoctorFee, OtherCharges, PaidAmount, ReleaseDate, Status)
    VALUES
        (1, 1, '20261211', 'Cardiac attack (MI)',     'C-204', 3500.00,  8000.00, 0, 10000.00, NULL,                  10),
        (2, 2, '20261127', 'Diabetic ketoacidosis',   'W-12',  1500.00,  4000.00, 0, 11500.00, '20261202',            20),
        (3, 3, '20261205', 'Stroke',                  'ICU-3', 9000.00, 12000.00, 0, 39000.00, '2026-12-08T18:30:00', 30),
        (1, 1, '20260531', 'Chest pain (observation)','C-110', 3000.00,  3000.00, 0, 12000.00, '20260603',            20);
END
GO
