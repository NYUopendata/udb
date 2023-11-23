using Xunit;
using System;
using ImportExcel.UlistInputModel.Validations;
using System.Collections.Generic;
using Newtonsoft.Json;
using System.IO;
using Xunit.Abstractions;
using System.Threading.Tasks;
using System.Linq;

namespace Ulist.UnitTests.Validations
{
    public sealed class DepartmentInfo
    {
        public int school_id { get; set; }
        public string school_name { get; set; }
        public int id { get; set; }
        public string college_name { get; set; }
        public int department_id { get; set; }
        public string stat_id { get; set; }
        public string unit_name { get; set; }
        public string e_mail { get; set; }
        public int phone_area_number { get; set; }
        public string phone_number { get; set; }
        public string phone_extension { get; set; }
        public string fax_area_number { get; set; }
        public string fax_number { get; set; }
        public string fax_extension { get; set; }
        public string url { get; set; }
    }

    public class UrlValidation_Spec
    {
        private readonly ITestOutputHelper _output;
        private static readonly UrlValidation urlChecker = new UrlValidation();

        public UrlValidation_Spec(ITestOutputHelper output)
        {
            urlChecker.SetMaxCurrentRequests(10);
            _output = output;
        }

        private string GetTestDataFilePath(string fileName)
        {
            var assemblyPath = new Uri(typeof(UrlValidation_Spec).Assembly.CodeBase).LocalPath;
            var directoryPath = Path.GetDirectoryName(assemblyPath);
            var projectDirectory = Directory.GetParent(directoryPath).Parent.FullName;
            var filePath = Path.Combine(projectDirectory, "TestData", fileName);
            return filePath;
        }

        [Theory]
        [InlineData("1", "https://123345.io", true)]
        [InlineData("2", "https://google.com.tw", false)]
        public async Task test_error_when_url_is_not_accessiableAsync(string id, string url, bool expectedIsError)
        {
            //var filePath = GetTestDataFilePath("converted_data.json");
            //var jsonData = File.ReadAllText(filePath);
            //var departments = JsonConvert.DeserializeObject<List<DepartmentInfo>>(jsonData);
            urlChecker.SetBatchSize(10);
            urlChecker.AddUrl(id, url);
            var validationResults = await urlChecker.ValidateUrlsAsync();
            var hasError = validationResults.Any(result => result.id == id && !result.isAccessible);
            if (hasError)
                _output.WriteLine("Test passed: Unaccessible URL detected.");
            else
                _output.WriteLine("Test failed: Unaccessible URL not detected as expected.");

            Assert.Equal(expectedIsError, hasError);
        }
    }
}