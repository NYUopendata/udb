using System.Net;
using System.Net.Http;
using System.Threading.Tasks;
using IP.Universities.Api;
using IP.Universities.Domain.Entities;
using IP.Universities.Infrastructure;
using Microsoft.Extensions.DependencyInjection;
using Tests.IP.Universities.Unittests;
using Xunit;

namespace Tests.IP.Universities.FunctionalTests
{
    public class UniversityControllerTest:IClassFixture<UniversityTestsStartup<Startup>>
    {
        protected readonly HttpClient _client;
        private readonly UniversityTestsStartup<Startup> _factory;
        public UniversityControllerTest(UniversityTestsStartup<Startup> factory)
        {
            _factory = factory;
            _client = _factory.CreateClient();
        }

        [Fact]
        [Trait("UniversityController","GetCurrentUniversity")]
        public async Task GetUniversities_IfStateEqualCurrent_ShouldBeReturnCurrentUniversities()
        {
            //Given

            var state = UniversityState.Current;
            var stateName = UniversityState.Current.Name;
            //When
            var response = await _client.GetAsync($"/api/v1/University?UniversityState={stateName}");
            //Then
            response.EnsureSuccessStatusCode(); // Status Code 200-299
            // Assert.Equal(HttpStatusCode.OK, response.StatusCode);
            // Assert.Equal("text/html; charset=utf-8", 
            //     response.Content.Headers.ContentType.ToString());
        }
    }
}