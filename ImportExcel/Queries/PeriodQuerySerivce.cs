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
        public string Key { get; private set; }
        public string Year { get; private set; }
        public string Semester { get; private set; }

        public PeriodViewModel(string key,string year,string semester)
        {
            Key = key;
            Year = year;
            Semester = semester;
        }
    }

    public interface IPeriodQueryService
    {
        PeriodViewModel Find(string year, string semester);
    }
    public class PeriodQuerySerivce: IPeriodQueryService
    {
        private static PeriodQuerySerivce _service;
        public static PeriodQuerySerivce ActiveService
        {
            get
            {
                if (_service == null)
                {
                    _service = new PeriodQuerySerivce();
                }
                return _service;
            }
        }

        public IEnumerable<PeriodViewModel> PeriodList => _periodList.AsReadOnly();
        private List<PeriodViewModel> _periodList;

        public PeriodQuerySerivce()
        {
            _periodList = new List<PeriodViewModel>();
            Initial();
        }

        private void Initial()
        {
            string SQL = $@"select RPT_MST_KEY,YEAR,SEMESTER from SYS_RPT_MST";
            DataTable dt = Agent_Conn.ActiveucClient.GetDataReader(SQL, "");
            foreach (DataRow dr in dt.Rows)
            {
                _periodList.Add(new PeriodViewModel(dr["RPT_MST_KEY"].ToString(),dr["YEAR"].ToString(), dr["SEMESTER"].ToString()));
            }
        }

        public PeriodViewModel Find(string year,string semester)
           => PeriodList.Where(x => x.Year== year && x.Semester==semester ).FirstOrDefault();
    }
}
