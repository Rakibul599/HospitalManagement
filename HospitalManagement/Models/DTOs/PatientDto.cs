namespace HospitalManagement.Models.DTOs
{
    /// <summary>
    /// Patient row as shown in the Patient List table.
    /// </summary>
    public class PatientDto
    {
        public int Id { get; set; }
        public string PatientCode { get; set; } = string.Empty;   // e.g. P0001
        public string FullName { get; set; } = string.Empty;
        public int Age { get; set; }
        public string Gender { get; set; } = string.Empty;
        public string? BloodGroup { get; set; }
        public string? Phone { get; set; }
        public string? Address { get; set; }
        public string? EmergencyContract { get; set; }
    }
}
