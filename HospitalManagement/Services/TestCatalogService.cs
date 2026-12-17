using HospitalManagement.Models.DTOs;
using HospitalManagement.Models.Enums;
using HospitalManagement.Repositories;

namespace HospitalManagement.Services
{
    public interface ITestCatalogService
    {
        Task<IEnumerable<TestCatalogDto>> GetActiveAsync();
        Task<IEnumerable<TestCategoryGroupDto>> GetActiveGroupedAsync();
    }

    public class TestCatalogService : ITestCatalogService
    {
        private const string OtherCategory = "Others";

        private readonly ITestCatalogRepository _testCatalogRepository;

        public TestCatalogService(ITestCatalogRepository testCatalogRepository)
        {
            _testCatalogRepository = testCatalogRepository;
        }

        public async Task<IEnumerable<TestCatalogDto>> GetActiveAsync()
        {
            var tests = await _testCatalogRepository.GetByStatusAsync((int)TestCatalogStatus.Active);
            return tests.Select(t => new TestCatalogDto
            {
                Id = t.Id,
                TestName = t.TestName,
                TestAmount = t.TestAmount,
                Category = t.Category
            });
        }

        /// <summary>
        /// Active tests grouped by category. Tests come ordered by SortOrder, so
        /// each group is placed by its first test; tests without a category go
        /// last under "Others".
        /// </summary>
        public async Task<IEnumerable<TestCategoryGroupDto>> GetActiveGroupedAsync()
        {
            var tests = await GetActiveAsync();

            return tests
                .GroupBy(t => string.IsNullOrWhiteSpace(t.Category) ? OtherCategory : t.Category.Trim(),
                         StringComparer.OrdinalIgnoreCase)
                .OrderBy(g => g.Key.Equals(OtherCategory, StringComparison.OrdinalIgnoreCase) ? 1 : 0)
                .Select(g => new TestCategoryGroupDto
                {
                    Category = g.Key,
                    Tests = g.ToList()
                })
                .ToList();
        }
    }
}
