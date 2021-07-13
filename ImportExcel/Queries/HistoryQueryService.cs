using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ImportExcel.Queries
{
    public class HistoryViewModel
    {
        public string Year { get; private set; }
        public string Id { get; private set; }

        public string ExternalId { get; private set; }

        public string Name { get; private set; }

        public string BriefHistory { get; private set; }

        public HistoryViewModel(string year,string id,string externalId,string name,string briefHistory)
        {
            Year = year;
            Id = id;
            ExternalId = externalId;
            Name = name;
            BriefHistory = briefHistory;
        }
    }
    public interface IHistoryQueryService
    {
        bool IsHistoryChanged(string id, string history);
    }
    public class HistoryQueryService : IHistoryQueryService
    {
        private List<HistoryViewModel> _historyList;
        public HistoryQueryService(int year)
        {
            _historyList = new List<HistoryViewModel>();
            Initial(year);
        }

        public HistoryQueryService(List<HistoryViewModel> list)
        {
            _historyList = list;
        }
        private void Initial(int year)
        {
            string sql = $@"";
            DataTable dt = Agent_Conn.ActiveucClient.GetDataReader(sql, "");
            foreach (DataRow dr in dt.Rows)
            {
                _historyList.Add(new HistoryViewModel(
                    dr["Year"].ToString(),
                    dr["Id"].ToString(),
                    dr["ExternalId"].ToString(),
                    dr["Name"].ToString(),
                    dr["BriefHistory"].ToString()));
            }
        }

        public bool IsHistoryChanged(string id, string history)
        {
            var exHistory = _historyList.Where(x => x.Id == id).FirstOrDefault();
            if (exHistory == null)
                throw new ArgumentNullException(nameof(id), "查無該學校歷史資料");
            return history != exHistory.BriefHistory;
        }
    }
}
