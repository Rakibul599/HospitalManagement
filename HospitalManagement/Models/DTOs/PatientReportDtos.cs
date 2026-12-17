namespace HospitalManagement.Models.DTOs
{
    /// <summary>
    /// Report filter from the query string. All values come as text so
    /// PatientReportService can validate them and return a message per field.
    /// </summary>
    public class PatientReportFilterDto
    {
        public string? FromDate { get; set; }    // yyyy-MM-dd, on admit date
        public string? ToDate { get; set; }      // yyyy-MM-dd, on admit date
        public string? Status { get; set; }      // RegistryStatus value, empty = all
        public string? Payment { get; set; }     // PaymentFilter value, empty = all
    }

    public class PatientReportDto
    {
        public PatientReportSummaryDto Summary { get; set; } = new();
        public IEnumerable<PatientReportRowDto> Rows { get; set; } = [];
        public PatientReportTotalDto GrandTotal { get; set; } = new();
    }

    /// <summary>The cards at the top of the report.</summary>
    public class PatientReportSummaryDto
    {
        public int TotalPatients { get; set; }
        public int CurrentlyAdmitted { get; set; }
        public int Deceased { get; set; }
        public decimal TotalBilled { get; set; }
        public decimal TotalPaid { get; set; }
        public decimal TotalDue { get; set; }
    }

    /// <summary>The "Grand Total" row at the bottom of the table.</summary>
    public class PatientReportTotalDto
    {
        public int Records { get; set; }
        public int Tests { get; set; }
        public decimal TestTotal { get; set; }
        public decimal TotalBill { get; set; }
        public decimal Paid { get; set; }
        public decimal Due { get; set; }
    }

    public class PatientReportRowDto
    {
        public int RegistryId { get; set; }
        public string RegistryCode { get; set; } = string.Empty;   // H0001
        public string PatientCode { get; set; } = string.Empty;    // P0001
        public string PatientName { get; set; } = string.Empty;
        public int Age { get; set; }
        public string Gender { get; set; } = string.Empty;
        public string Diagnosis { get; set; } = string.Empty;
        public string DoctorDisplay { get; set; } = string.Empty;  // Dr. M. Rahman (Cardiology)
        public string CabinNo { get; set; } = string.Empty;
        public string AdmitDate { get; set; } = string.Empty;
        public string? ReleaseDate { get; set; }
        public int Status { get; set; }
        public string StatusText { get; set; } = string.Empty;
        public int TestCount { get; set; }
        public decimal TestTotal { get; set; }
        public decimal TotalBill { get; set; }
        public decimal PaidAmount { get; set; }
        public decimal DueAmount { get; set; }
    }
}
