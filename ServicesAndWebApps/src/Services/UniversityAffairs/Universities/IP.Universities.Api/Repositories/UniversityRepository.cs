using System.Text;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using IP.Universities.Api.Applications;
using Newtonsoft.Json;

namespace IP.Universities.Api.Repositories
{
    public class UniversityRepository : IUniversityRepository
    {
        private IList<UniversityViewModel> _universities;
        public UniversityRepository()
        {
            if (_universities == null)
                _universities = LoadUniversitiesFormStream();
        }
        public IQueryable<UniversityViewModel> All()
        {
            return _universities.AsQueryable();
        }

        public IQueryable<UniversityViewModel> AllByName(string name)
        {
            return string.IsNullOrEmpty(name)?All():All().Where(x => x.ChtName.Contains(name));
        }

        public UniversityViewModel Find(string id)
        {
            return All().Where(x=>x.Id==id).FirstOrDefault();
        }

        private static IList<UniversityViewModel> LoadUniversitiesFormStream()
        {
            var json = File.ReadAllText("Builder/Organization.json", Encoding.UTF8);
            var universities = JsonConvert.DeserializeObject<UniversityViewModel[]>(json);
            return universities.OrderBy(x => x.Id).ToList();
        }
    }
}