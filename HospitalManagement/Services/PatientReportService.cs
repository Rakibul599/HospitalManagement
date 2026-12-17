using System.Globalization;
using HospitalManagement.Exceptions;
using HospitalManagement.Models.DTOs;
using HospitalManagement.Models.Entities;
using HospitalManagement.Models.Enums;
using HospitalManagement.Repositories;

namespace HospitalManagement.Services
{
    public interface IPatientReportService
    {
        Task<PatientReportDto> GetReportAsync(PatientReportFilterDto filter);
    }

    public class PatientReportService : IPatientReportService
    {
        private const string DateInputFormat = "yyyy-MM-dd";

        private readonly IPatientReportRepository _reportRepository;

        public PatientReportService(IPatientReportRepository reportRepository)
        {
            _reportRepository = reportRepository;
        }

        public async Task<PatientReportDto> GetReportAsync(PatientReportFilterDto filter)
        {
            var (fromDate, toDate, status, payment) = ValidateFilter(filter);

            var rows = (await _reportRepository.GetRowsAsync(fromDate, toDate, status))
                .Select(ToRowDto);

            // Paid / Due depends on the bill, which is calculated here (days run up to now
            // for admitted patients), so this filter is applied after the query.
            rows = payment switch
            {
                PaymentFilter.Paid => rows.Where(r => r.DueAmount == 0),
                PaymentFilter.Due => rows.Where(r => r.DueAmount > 0),
                _ => rows
            };

            var list = rows.ToList();

            return new PatientReportDto
            {
                Rows = list,
                Summary = new PatientReportSummaryDto
                {
                    TotalPatients = list.Select(r => r.PatientCode).Distinct().Count(),
                    CurrentlyAdmitted = list.Count(r => r.Status == (int)RegistryStatus.Admitted),
                    Deceased = list.Count(r => r.Status == (int)RegistryStatus.Deceased),
                    TotalBilled = list.Sum(r => r.TotalBill),
                    TotalPaid = list.Sum(r => r.PaidAmount),
                    TotalDue = list.Sum(r => r.DueAmount)
                },
                GrandTotal = new PatientReportTotalDto
                {
                    Records = list.Count,
                    Tests = list.Sum(r => r.TestCount),
                    TestTotal = list.Sum(r => r.TestTotal),
                    TotalBill = list.Sum(r => r.TotalBill),
                    Paid = list.Sum(r => r.PaidAmount),
                    Due = list.Sum(r => r.DueAmount)
                }
            };
        }

        // ---------------------------------------------------------------
        // Filter validation
        // ---------------------------------------------------------------
        private static (DateTime? From, DateTime? To, int? Status, PaymentFilter? Payment) ValidateFilter(PatientReportFilterDto filter)
        {
            var errors = new Dictionary<string, List<string>>();
            void Add(string field, string message)
            {
                if (!errors.TryGetValue(field, out var list))
                    errors[field] = list = new List<string>();
                list.Add(message);
            }

            var fromDate = ParseOptionalDate(filter.FromDate, nameof(filter.FromDate), "From date", Add);
            var toDate = ParseOptionalDate(filter.ToDate, nameof(filter.ToDate), "To date", Add);

            if (fromDate is not null && toDate is not null && fromDate > toDate)
                Add(nameof(filter.ToDate), "To date cannot be before from date.");

            int? status = null;
            var statusText = filter.Status?.Trim();
            if (!string.IsNullOrEmpty(statusText))
            {
                if (int.TryParse(statusText, out var s) && Enum.IsDefined(typeof(RegistryStatus), s))
                    status = s;
                else
                    Add(nameof(filter.Status), "Invalid status selected.");
            }

            PaymentFilter? payment = null;
            var paymentText = filter.Payment?.Trim();
            if (!string.IsNullOrEmpty(paymentText))
            {
                if (int.TryParse(paymentText, out var p) && Enum.IsDefined(typeof(PaymentFilter), p))
                    payment = (PaymentFilter)p;
                else
                    Add(nameof(filter.Payment), "Invalid payment option selected.");
            }

            if (errors.Count > 0)
            {
                throw new AppValidationException(
                    errors.ToDictionary(e => e.Key, e => e.Value.ToArray()));
            }

            return (fromDate, toDate, status, payment);
        }

        private static DateTime? ParseOptionalDate(string? value, string field, string label, Action<string, string> add)
        {
            var text = value?.Trim();
            if (string.IsNullOrEmpty(text)) return null;

            if (DateTime.TryParseExact(text, DateInputFormat, CultureInfo.InvariantCulture, DateTimeStyles.None, out var date))
                return date.Date;

            add(field, $"{label} is not a valid date.");
            return null;
        }

        // ---------------------------------------------------------------
        // Mapping
        // ---------------------------------------------------------------
        private static PatientReportRowDto ToRowDto(PatientReportRow r)
        {
            var days = BillingCalculator.CalculateDays(r.AdmitDate, r.ReleaseDate ?? DateTime.Now);
            var total = BillingCalculator.CalculateTotal(r.CabinFeePerDay, days, r.DoctorFee, r.OtherCharges, r.TestTotal);

            return new PatientReportRowDto
            {
                RegistryId = r.RegistryId,
                RegistryCode = $"H{r.RegistryId:D4}",
                PatientCode = $"P{r.PatientId:D4}",
                PatientName = r.PatientName,
                Age = r.Age,
                Gender = Enum.IsDefined(typeof(Gender), r.Gender) ? ((Gender)r.Gender).ToString() : string.Empty,
                Diagnosis = r.Diagnosis,
                DoctorDisplay = string.IsNullOrWhiteSpace(r.DoctorSpecialization)
                    ? r.DoctorName
                    : $"{r.DoctorName} ({r.DoctorSpecialization})",
                CabinNo = r.CabinNo,
                AdmitDate = DateDisplay.Format(r.AdmitDate),
                ReleaseDate = r.ReleaseDate is DateTime rd ? DateDisplay.Format(rd) : null,
                Status = r.Status,
                StatusText = Enum.IsDefined(typeof(RegistryStatus), r.Status)
                    ? ((RegistryStatus)r.Status).ToString()
                    : "Unknown",
                TestCount = r.TestCount,
                TestTotal = r.TestTotal,
                TotalBill = total,
                PaidAmount = r.PaidAmount,
                DueAmount = BillingCalculator.CalculateDue(total, r.PaidAmount)
            };
        }
    }
}
