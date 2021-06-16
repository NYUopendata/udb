using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using IP.Universities.Domain.AggregateModels;
using IP.Universities.Domain.AggregateModels.UlistAggregate;
using IP.Universities.Domain.AggregateModels.UniversityAggregate.DomainPrimitives;
using IP.Universities.Infrastructure.CustomConverter;
using Newtonsoft.Json;

namespace IP.Universities.Infrastructure
{
    public class UniversityContextSeed
    {
        public async Task SeedAsync(UniversityContext context)
        {
            var useCustomizationData = true;
            string contentPath = Environment.CurrentDirectory;
            try
            {
                // if (!context.Categories.Any())
                // {
                //     await context.Categories.AddRangeAsync(Category.List());
                //     await context.SaveChangesAsync();
                // }
                // if (!context.EducationSystems.Any())
                // {
                //     await context.EducationSystems.AddRangeAsync(EducationSystem.List());
                //     await context.SaveChangesAsync();
                // }
                // if (!context.UniversityStaties.Any())
                // {
                //     await context.UniversityStaties.AddRangeAsync(UniversityState.List());
                //     await context.SaveChangesAsync();
                // }
                if (!context.Universities.Any() && useCustomizationData)
                {
                    await context.Universities.AddRangeAsync(LoadUniversitiesFormStream("StaticFiles/Universities.json"));
                    await context.SaveChangesAsync();
                }
                else
                {
                    await context.Universities.AddRangeAsync(GetUniversityFromFile(contentPath));
                    await context.SaveChangesAsync();
                }

              
            }
            catch (Exception ex)
            {

            }
        }
        
        public IEnumerable<University> GetUniversityFromFile(string contentPath)
        {
            return null;
        }

        public IEnumerable<University> GetPreConfigurationUniversity()
        {
            return new List<University>()
            {
                new University(
                    Category.Public,
                    EducationSystem.Regular,
                    "0001",
                    ChtName.FromString("國立政治大學"),
                    EngName.FromString("National Chengchi University")),
            };
        }

        public static IList<University> LoadUniversitiesFormStream(string filepath)
        {
            var json = File.ReadAllText(filepath, Encoding.UTF8);
            var universities = JsonConvert.DeserializeObject<University[]>
            (json,new UniversityConverter());
            return universities.OrderBy(x => x.Id).ToList();
        }



        public IEnumerable<Information> GetPreConfigurationInformation()
        {
            return new List<Information>()
            {
                new Information("0001","測試簡史","測試網址"),
            };
        }

        public IEnumerable<Location> GetPreConfigurationLocation()
        {
            var locations = new List<Location>();
            Location location1 = new Location(LocationType.Main, "校本部", "臺北市", "11605", "文山區", "臺北市文山區指南路2萬64號");
            location1.StatId = StatId.University("0001");
            return locations ;
        }

        public static IList<Location> LoadLocationsFormStream(string filepath)
        {
            var json = File.ReadAllText(filepath, Encoding.UTF8);
            var locations = JsonConvert.DeserializeObject<Location[]>(json,new LocationConverter());
            return locations;
        }
    }
}