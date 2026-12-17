namespace HospitalManagement.Models.DTOs
{
    /// <summary>
    /// Tests of one category (one &lt;optgroup&gt; in the Test Name dropdown).
    /// </summary>
    public class TestCategoryGroupDto
    {
        public string Category { get; set; } = string.Empty;
        public IEnumerable<TestCatalogDto> Tests { get; set; } = [];
    }
}
