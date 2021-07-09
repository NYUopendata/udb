using ImportExcel.OpenDataInputModel.Shared;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ContinuingEducationAndExchangeStudents.UnitTests.Fake
{
    public class FakeNationQueryService : INationQueryService
    {
        private IEnumerable<NationViewModel> _nationList;
        public FakeNationQueryService()
        {
            _nationList = new List<NationViewModel>()
            { 
                new NationViewModel("1","測試國1")
            };
        }
        public NationViewModel FindNationById(string id)
            => _nationList.Where(x => x.Id == id).FirstOrDefault();
    }
}
