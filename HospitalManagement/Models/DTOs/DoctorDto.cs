namespace HospitalManagement.Models.DTOs
{
    public class DoctorDto
    {
        public int Id { get; set; }
        public string FullName { get; set; } = string.Empty;
        public string? Specialization { get; set; }
        public string Display => string.IsNullOrWhiteSpace(Specialization) ? FullName : $"{FullName} ({Specialization})";
    }
}
