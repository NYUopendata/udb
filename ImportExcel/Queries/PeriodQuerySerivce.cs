using Dapper;
using ImportExcel.Infrastructure;
using ImportExcel.OpenDataInputModel.Shared;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ImportExcel.Queries
{
    public class PeriodViewModel
    {
        public string PeriodKey { get; private set; }
        public string Year { get; private set; }
        public string Semester { get; private set; }

        public PeriodViewModel() { }

        public PeriodViewModel(string key,string year,string semester)
        {
            PeriodKey = key;
            Year = year;
            Semester = semester;
        }
    }

    public interface IPeriodQueryService
    {
        PeriodViewModel Find(string year, string semester);
    }
    public class PeriodQueryService: IPeriodQueryService
    {
        public IEnumerable<PeriodViewModel> PeriodList => _periodList.AsReadOnly();
        private List<PeriodViewModel> _periodList;
        private UlistContext _ulistContext;
        public PeriodQueryService(UlistContext ulistContext)
        {
            _periodList = new List<PeriodViewModel>();
            _ulistContext = ulistContext;
            Initial();
        }

        private void Initial()
        {
            string SQL = $@"
            select PERIOD_KEY as periodKey,
            year,
            SEMESTER 
            from sys_b_period
            order by periodKey";
            using(var conn = _ulistContext.CreateConnection())
            {
                _periodList = conn.Query<PeriodViewModel>(SQL).ToList();
            };
        }

        public PeriodViewModel Find(string year,string semester)
           => PeriodList.Where(x => x.Year== year && x.Semester==semester ).FirstOrDefault();
    }
}
