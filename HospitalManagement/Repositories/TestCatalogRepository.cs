using System.Data;
using HospitalManagement.Data;
using HospitalManagement.Models.Entities;
using Microsoft.Data.SqlClient;

namespace HospitalManagement.Repositories
{
    public interface ITestCatalogRepository
    {
        Task<IEnumerable<TestCatalog>> GetByStatusAsync(int status);
        Task<TestCatalog?> GetByIdAsync(int id);
    }

    public class TestCatalogRepository : ITestCatalogRepository
    {
        private const string SelectColumns =
            "Id, TestName, TestAmount, Category, SortOrder, Status, CreationTime, ModificationTime";

        private readonly IDbConnectionFactory _connectionFactory;

        public TestCatalogRepository(IDbConnectionFactory connectionFactory)
        {
            _connectionFactory = connectionFactory;
        }

        public async Task<IEnumerable<TestCatalog>> GetByStatusAsync(int status)
        {
            var sql = $"SELECT {SelectColumns} FROM dbo.TestCatalog WHERE Status = @Status ORDER BY SortOrder, TestName;";

            var tests = new List<TestCatalog>();

            await using var connection = await _connectionFactory.CreateOpenConnectionAsync();
            await using var command = new SqlCommand(sql, connection);
            command.Parameters.Add("@Status", SqlDbType.Int).Value = status;

            await using var reader = await command.ExecuteReaderAsync();
            while (await reader.ReadAsync())
            {
                tests.Add(Map(reader));
            }

            return tests;
        }

        public async Task<TestCatalog?> GetByIdAsync(int id)
        {
            var sql = $"SELECT {SelectColumns} FROM dbo.TestCatalog WHERE Id = @Id;";

            await using var connection = await _connectionFactory.CreateOpenConnectionAsync();
            await using var command = new SqlCommand(sql, connection);
            command.Parameters.Add("@Id", SqlDbType.Int).Value = id;

            await using var reader = await command.ExecuteReaderAsync();
            return await reader.ReadAsync() ? Map(reader) : null;
        }

        private static TestCatalog Map(SqlDataReader reader) => new()
        {
            Id = reader.GetInt32(reader.GetOrdinal("Id")),
            TestName = reader.GetString(reader.GetOrdinal("TestName")),
            TestAmount = reader.GetDecimal(reader.GetOrdinal("TestAmount")),
            Category = reader.IsDBNull(reader.GetOrdinal("Category")) ? null : reader.GetString(reader.GetOrdinal("Category")),
            SortOrder = reader.GetInt32(reader.GetOrdinal("SortOrder")),
            Status = reader.GetInt32(reader.GetOrdinal("Status")),
            CreationTime = reader.GetDateTime(reader.GetOrdinal("CreationTime")),
            ModificationTime = reader.GetDateTime(reader.GetOrdinal("ModificationTime"))
        };
    }
}
