namespace HospitalManagement.Models.Entities
{
    public class MedicalTest
    {
        public int Id { get; set; }
        public int RegistryId { get; set; }
        public int TestId { get; set; }
        public DateTime TestDate { get; set; }
        public decimal TestAmount { get; set; }
        public string? ResultRemarks { get; set; }
        public DateTime CreationTime { get; set; }
        public DateTime? ModificationTime { get; set; }

        // Read-only values filled by JOIN queries (not columns of MedicalTests)
        public string? PatientName { get; set; }
        public string? TestName { get; set; }
    }
}
