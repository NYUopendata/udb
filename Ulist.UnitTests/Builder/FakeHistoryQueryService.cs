using ImportExcel.Queries;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Ulist.UnitTests.Builder
{
    public class FakeHistoryQueryService : IHistoryQueryService
    {
        private List<HistoryViewModel> _historyList;
        public FakeHistoryQueryService()
        {
            _historyList = new List<HistoryViewModel>()
            {
                new HistoryViewModel("108","0001","0001","國立政治大學","測試"),
            };
        }
        public bool IsHistoryChanged(string id, string history)
            => _historyList.Any(x => x.Id == id & x.BriefHistory == history);
    }
}
