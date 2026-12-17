-- =============================================
-- 03. Seed data: Patient (optional)
-- =============================================
USE HospitalManagementDb;
GO

IF NOT EXISTS (SELECT 1 FROM dbo.Patient)
BEGIN
    INSERT INTO dbo.Patient (FullName, Age, Gender, BloodGroup, Phone, Address, EmergencyContract)
    VALUES
        (N'Abdul Karim',  60, 1, 3, '01711-000001', 'Mirpur, Dhaka', '01811-000001'),
        (N'Rokeya Begum', 52, 2, 7, '01711-000002', 'Uttara, Dhaka', '01811-000002'),
        (N'Jamal Uddin',  74, 1, 1, '01711-000003', 'Gazipur',       '01811-000003');
END
GO
