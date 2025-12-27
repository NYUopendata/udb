using ImportExcel.Queries;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace StatTeacherReport.UnitTests.Fake
{
    public class FakeUniversityQueryService:IUniversityQueryService
    {
        private List<UniversityViewModel> _universityList;
        public FakeUniversityQueryService()
        {
            _universityList = new List<UniversityViewModel>()
            {
                new UniversityViewModel("公立","一般大學","1","0001","國立政治大學","N"),
                new UniversityViewModel("公立","新竹教育大學","2","0038","國立新竹教育大學","Y")
            };
        }

        public IEnumerable<UniversityViewModel> UniversityList => throw new NotImplementedException();

        public UniversityViewModel Find(string id)
            => _universityList.Where(x => x.UniversityId == id).FirstOrDefault();
    }
}
