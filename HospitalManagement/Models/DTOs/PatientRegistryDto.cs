namespace HospitalManagement.Models.DTOs
{
    /// <summary>
    /// One row of the Patient Registry table.
    /// </summary>
    public class PatientRegistryDto
    {
        public int Id { get; set; }
        public string RegistryCode { get; set; } = string.Empty;    // e.g. H0001
        public int PatientId { get; set; }
        public string PatientDisplay { get; set; } = string.Empty;  // e.g. P0001 — Abdul Karim
        public string PatientName { get; set; } = string.Empty;
        public int PatientAge { get; set; }
        public string AdmitDate { get; set; } = string.Empty;       // e.g. 11 Dec 2026
        public string Diagnosis { get; set; } = string.Empty;
        public int DoctorId { get; set; }
        public string DoctorDisplay { get; set; } = string.Empty;   // e.g. Dr. M. Rahman (Cardiology)
        public string CabinNo { get; set; } = string.Empty;
        public decimal CabinFeePerDay { get; set; }
        public decimal DoctorFee { get; set; }
        public decimal OtherCharges { get; set; }
        public decimal TestsTotal { get; set; }                     // medical tests total
        public decimal PaidAmount { get; set; }
        public decimal TotalAmount { get; set; }                    // cabin fee x days + doctor fee + other charges + tests
        public decimal DueAmount { get; set; }                      // total - paid (never below 0)
        public int Days { get; set; }
        public string? ReleaseDate { get; set; }                    // e.g. 08 Dec 2026, 18:30
        public string? DateOfDeath { get; set; }                    // e.g. 08 Dec 2026
        public string? ReasonOfDeath { get; set; }
        public int Status { get; set; }
        public string StatusText { get; set; } = string.Empty;
    }
}
