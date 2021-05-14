using System;
using System.IO;
using System.Linq;
using System.Reflection;
using IP.Universities.Domain.Entities;
using IP.Universities.Infrastructure;
using IP.Universities.Infrastructure.CustomConverter;
using Xunit;

namespace Tests.IP.Universities.Unittests.Data
{
    public class ConverterTests
    {
        [Theory]
        [Trait("ContextSeed","LoadUniversities")]
        [InlineData("public","regular","0001","current")]
        [InlineData("private","tech","1134","reorganized")]
        public void test_university_converter_load_form_json(
            string category,
            string educationSystem,
            string statId,
            string state)
        {
            //Given
            string basePath = Directory.GetParent(Directory.GetCurrentDirectory()).Parent.Parent.FullName;
            string testFilePath = Path.Combine(basePath, "Setup/Universities.json");
            var data=UniversityContextSeed.LoadUniversitiesFormStream(testFilePath);
            //When
            var university = data.Where(x=>x.StatId.Equals(statId)).FirstOrDefault();
            //Then
            Assert.NotNull(university);
            Assert.Equal(category, university.Category.Name);
            Assert.Equal(educationSystem, university.EducationSystem.Name);
            Assert.Equal(statId, university.StatId);
            Assert.Equal(state, university.State.Name);
        }

        [Theory]
        [Trait("ContextSeed","LoadLocations")]
        [InlineData("0001","Main","臺北市文山區指南路2段64號")]
        public void test_location_converter_load_from_json(
            string statId,
            string locationType,
            string address)
        {
            //Given
            string basePath = Directory.GetParent(Directory.GetCurrentDirectory()).Parent.Parent.FullName;
            string testFilePath = Path.Combine(basePath, "Setup/Locations.json");
            var data=UniversityContextSeed.LoadLocationsFormStream(testFilePath);
            //When
            var location = data
                .Where(x => x.UniversityStatId.Equals(statId))
                .FirstOrDefault();
            //Then
            Assert.NotNull(location);
        }
    }
}