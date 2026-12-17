using System.Data;
using HospitalManagement.Data;
using HospitalManagement.Models.Entities;
using Microsoft.Data.SqlClient;

namespace HospitalManagement.Repositories
{
    public interface IPatientReportRepository
    {
        /// <summary>
        /// Admissions with patient, doctor and test totals.
        /// Every filter is optional (null = no filter). Dates filter on AdmitDate.
        /// </summary>
        Task<IEnumerable<PatientReportRow>> GetRowsAsync(DateTime? fromDate, DateTime? toDate, int? status);
    }

    /// <summary>
    /// Patient Report data access using raw, parameterized SQL (ADO.NET).
    /// </summary>
    public class PatientReportRepository : IPatientReportRepository
    {
        private readonly IDbConnectionFactory _connectionFactory;

        public PatientReportRepository(IDbConnectionFactory connectionFactory)
        {
            _connectionFactory = connectionFactory;
        }

        public async Task<IEnumerable<PatientReportRow>> GetRowsAsync(DateTime? fromDate, DateTime? toDate, int? status)
        {
            const string sql = @"
                SELECT  r.Id            AS RegistryId,
                        r.PatientId,
                        p.FullName      AS PatientName,
                        p.Age,
                        p.Gender,
                        r.Diagnosis,
                        d.FullName      AS DoctorName,
                        d.Specialization AS DoctorSpecialization,
                        r.CabinNo,
                        r.AdmitDate,
                        r.ReleaseDate,
                        r.Status,
                        r.CabinFeePerDay,
                        r.DoctorFee,
                        r.OtherCharges,
                        r.PaidAmount,
                        ISNULL(t.TestCount, 0) AS TestCount,
                        ISNULL(t.TestTotal, 0) AS TestTotal
                FROM    dbo.PatientRegistry r
                        INNER JOIN dbo.Patient p ON p.Id = r.PatientId
                        INNER JOIN dbo.Doctors d ON d.Id = r.DoctorId
                        LEFT JOIN (
                            SELECT  RegistryId, COUNT(*) AS TestCount, SUM(TestAmount) AS TestTotal
                            FROM    dbo.MedicalTests
                            GROUP BY RegistryId
                        ) t ON t.RegistryId = r.Id
                WHERE   (@FromDate IS NULL OR r.AdmitDate >= @FromDate)
                  AND   (@ToDate   IS NULL OR r.AdmitDate <  DATEADD(DAY, 1, @ToDate))
                  AND   (@Status   IS NULL OR r.Status = @Status)
                ORDER BY r.Id;";

            var rows = new List<PatientReportRow>();

            await using var connection = await _connectionFactory.CreateOpenConnectionAsync();
            await using var command = new SqlCommand(sql, connection);

            command.Parameters.Add("@FromDate", SqlDbType.Date).Value = (object?)fromDate?.Date ?? DBNull.Value;
            command.Parameters.Add("@ToDate", SqlDbType.Date).Value = (object?)toDate?.Date ?? DBNull.Value;
            command.Parameters.Add("@Status", SqlDbType.Int).Value = (object?)status ?? DBNull.Value;

            await using var reader = await command.ExecuteReaderAsync();
            while (await reader.ReadAsync())
            {
                rows.Add(Map(reader));
            }

            return rows;
        }

        private static PatientReportRow Map(SqlDataReader reader)
        {
            var specOrdinal = reader.GetOrdinal("DoctorSpecialization");
            var releaseOrdinal = reader.GetOrdinal("ReleaseDate");

            return new PatientReportRow
            {
                RegistryId = reader.GetInt32(reader.GetOrdinal("RegistryId")),
                PatientId = reader.GetInt32(reader.GetOrdinal("PatientId")),
                PatientName = reader.GetString(reader.GetOrdinal("PatientName")),
                Age = reader.GetInt32(reader.GetOrdinal("Age")),
                Gender = reader.GetInt32(reader.GetOrdinal("Gender")),
                Diagnosis = reader.GetString(reader.GetOrdinal("Diagnosis")),
                DoctorName = reader.GetString(reader.GetOrdinal("DoctorName")),
                DoctorSpecialization = reader.IsDBNull(specOrdinal) ? null : reader.GetString(specOrdinal),
                CabinNo = reader.GetString(reader.GetOrdinal("CabinNo")),
                AdmitDate = reader.GetDateTime(reader.GetOrdinal("AdmitDate")),
                ReleaseDate = reader.IsDBNull(releaseOrdinal) ? null : reader.GetDateTime(releaseOrdinal),
                Status = reader.GetInt32(reader.GetOrdinal("Status")),
                CabinFeePerDay = reader.GetDecimal(reader.GetOrdinal("CabinFeePerDay")),
                DoctorFee = reader.GetDecimal(reader.GetOrdinal("DoctorFee")),
                OtherCharges = reader.GetDecimal(reader.GetOrdinal("OtherCharges")),
                PaidAmount = reader.GetDecimal(reader.GetOrdinal("PaidAmount")),
                TestCount = reader.GetInt32(reader.GetOrdinal("TestCount")),
                TestTotal = reader.GetDecimal(reader.GetOrdinal("TestTotal"))
            };
        }
    }
}
