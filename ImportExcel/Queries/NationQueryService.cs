using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ImportExcel.OpenDataInputModel.Shared
{
    public class NationViewModel
    {
        public string Id { get; private set; }
        public string Name { get; private set; }

        public NationViewModel(string id,string name)
        {
            Id = id;
            Name = name;
        }
    }

    public interface INationQueryService
    {
        NationViewModel FindNationById(string id);
    }

    public class NationQueryService:INationQueryService
    {
        private static NationQueryService _nationService;
        public static NationQueryService ActiveService
        {
            get
            {
                if (_nationService == null)
                {
                    _nationService = new NationQueryService();
                }
                return _nationService;
            }
        }

        public IEnumerable<NationViewModel> NationList => _nationList.AsReadOnly();
        private List<NationViewModel> _nationList;

        public NationQueryService()
        {
            Initial();
        }

        private void Initial()
        {
             _nationList = new List<NationViewModel>();
            string SQL = $@"select NATION_ID,NAME from SYS_NATION";
            DataTable dt = Agent_Conn.ActiveucClient.GetDataReader(SQL, "");
            foreach (DataRow dr in dt.Rows)
            {
                _nationList.Add(new NationViewModel(dr["NATION_ID"].ToString().PadLeft(3,'0'), dr["NAME"].ToString()));
            }
        }

        public NationViewModel FindNationById(string id)
            =>NationList.Where(x => x.Id == id.PadLeft(3,'0')).FirstOrDefault();
    }
}
