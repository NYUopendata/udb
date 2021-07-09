using ImportExcel.Queries;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ContinuingEducationAndExchangeStudents.UnitTests.Fake
{
    public class FakePeriodQueryService : IPeriodQueryService
    {
        private List<PeriodViewModel> list;
        public FakePeriodQueryService()
        {
            list = new List<PeriodViewModel>()
            {
                new PeriodViewModel("1","109","1"),
                new PeriodViewModel("2","109","2")
            };
        }
        public PeriodViewModel Find(string year, string semester)
        {
            return list.Where(x => x.Year == year && x.Semester == semester).FirstOrDefault();
        }
    }
}
