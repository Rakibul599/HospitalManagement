namespace HospitalManagement.Models.DTOs
{
    /// <summary>
    /// One row of the Medical Test Records table.
    /// </summary>
    public class MedicalTestDto
    {
        public int Id { get; set; }
        public string TestCode { get; set; } = string.Empty;       // e.g. T0001
        public int RegistryId { get; set; }
        public string RegistryCode { get; set; } = string.Empty;   // e.g. H0001
        public string PatientName { get; set; } = string.Empty;
        public int TestId { get; set; }
        public string TestName { get; set; } = string.Empty;
        public string TestDate { get; set; } = string.Empty;       // e.g. 11 Dec 2026
        public decimal TestAmount { get; set; }
        public string? ResultRemarks { get; set; }
    }
}
