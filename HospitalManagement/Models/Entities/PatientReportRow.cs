namespace HospitalManagement.Models.Entities
{
    /// <summary>
    /// Read model for the Patient Report: one admission (PatientRegistry row)
    /// joined with its patient, doctor and medical test totals.
    /// </summary>
    public class PatientReportRow
    {
        public int RegistryId { get; set; }
        public int PatientId { get; set; }
        public string PatientName { get; set; } = string.Empty;
        public int Age { get; set; }
        public int Gender { get; set; }
        public string Diagnosis { get; set; } = string.Empty;
        public string DoctorName { get; set; } = string.Empty;
        public string? DoctorSpecialization { get; set; }
        public string CabinNo { get; set; } = string.Empty;
        public DateTime AdmitDate { get; set; }
        public DateTime? ReleaseDate { get; set; }
        public int Status { get; set; }
        public decimal CabinFeePerDay { get; set; }
        public decimal DoctorFee { get; set; }
        public decimal OtherCharges { get; set; }
        public decimal PaidAmount { get; set; }
        public int TestCount { get; set; }
        public decimal TestTotal { get; set; }
    }
}
