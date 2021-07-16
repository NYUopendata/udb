using ImportExcel.Queries;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ContinuingEducationAndExchangeStudents.UnitTests.Fake
{
    public class FakeEduSystemQueryService : IEduSystemQueryService
    {
        private List<EduSystemViewModel> _eduSystemQuery;
        public FakeEduSystemQueryService()
        {
            _eduSystemQuery = new List<EduSystemViewModel>()
            {
                new EduSystemViewModel("edu-1","RB1","學士班")
            };
        }
        public EduSystemViewModel FindById(string id)
            => _eduSystemQuery.Where(x => x.Id == id).FirstOrDefault();

        public EduSystemViewModel FindByName(string name)
            => _eduSystemQuery.Where(x => x.Name == name).FirstOrDefault();
    }
}
