-- =============================================
-- 09. Seed data: death information for deceased seed rows (optional)
-- Requires 07 (PatientRegistry seed) and 08 (death columns)
-- =============================================
USE HospitalManagementDb;
GO

UPDATE dbo.PatientRegistry
SET    DateOfDeath   = '20261208',
       ReasonOfDeath = 'Massive intracerebral hemorrhage'
WHERE  Id = 3
  AND  Status = 30
  AND  DateOfDeath IS NULL;
GO
