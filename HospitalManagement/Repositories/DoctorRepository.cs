using System.Data;
using HospitalManagement.Data;
using HospitalManagement.Models.Entities;
using Microsoft.Data.SqlClient;

namespace HospitalManagement.Repositories
{
    public interface IDoctorRepository
    {
        Task<IEnumerable<Doctor>> GetByStatusAsync(int status);
        Task<Doctor?> GetByIdAsync(int id);
    }

    public class DoctorRepository : IDoctorRepository
    {
        private const string SelectColumns =
            "Id, FullName, Specialization, Status, CreationTime, ModificationTime";

        private readonly IDbConnectionFactory _connectionFactory;

        public DoctorRepository(IDbConnectionFactory connectionFactory)
        {
            _connectionFactory = connectionFactory;
        }

        public async Task<IEnumerable<Doctor>> GetByStatusAsync(int status)
        {
            var sql = $"SELECT {SelectColumns} FROM dbo.Doctors WHERE Status = @Status ORDER BY Id;";

            var doctors = new List<Doctor>();

            await using var connection = await _connectionFactory.CreateOpenConnectionAsync();
            await using var command = new SqlCommand(sql, connection);
            command.Parameters.Add("@Status", SqlDbType.Int).Value = status;

            await using var reader = await command.ExecuteReaderAsync();
            while (await reader.ReadAsync())
            {
                doctors.Add(Map(reader));
            }

            return doctors;
        }

        public async Task<Doctor?> GetByIdAsync(int id)
        {
            var sql = $"SELECT {SelectColumns} FROM dbo.Doctors WHERE Id = @Id;";

            await using var connection = await _connectionFactory.CreateOpenConnectionAsync();
            await using var command = new SqlCommand(sql, connection);
            command.Parameters.Add("@Id", SqlDbType.Int).Value = id;

            await using var reader = await command.ExecuteReaderAsync();
            return await reader.ReadAsync() ? Map(reader) : null;
        }

        private static Doctor Map(SqlDataReader reader)
        {
            var specOrdinal = reader.GetOrdinal("Specialization");
            var modOrdinal = reader.GetOrdinal("ModificationTime");

            return new Doctor
            {
                Id = reader.GetInt32(reader.GetOrdinal("Id")),
                FullName = reader.GetString(reader.GetOrdinal("FullName")),
                Specialization = reader.IsDBNull(specOrdinal) ? null : reader.GetString(specOrdinal),
                Status = reader.GetInt32(reader.GetOrdinal("Status")),
                CreationTime = reader.GetDateTime(reader.GetOrdinal("CreationTime")),
                ModificationTime = reader.IsDBNull(modOrdinal) ? null : reader.GetDateTime(modOrdinal)
            };
        }
    }
}
