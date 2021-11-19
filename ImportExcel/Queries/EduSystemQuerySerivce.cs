using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ImportExcel.Queries
{
    public class EduSystemViewModel
    {
        public string Key { get; private set; }
        public string Id { get; private set; }
        public string Name { get; private set; }

        public EduSystemViewModel(string key,string id,string name)
        {
            Key = key;
            Id = id;
            Name = name;
        }
    }
    public interface IEduSystemQueryService
    {
        EduSystemViewModel FindById(string id);

        EduSystemViewModel FindByName(string name);
    }
    public class EduSystemQuerySerivce : IEduSystemQueryService
    {
        private static EduSystemQuerySerivce _service;
        public static EduSystemQuerySerivce ActiveService
        {
            get
            {
                if (_service == null)
                {
                    _service = new EduSystemQuerySerivce();
                }
                return _service;
            }
        }
        public IEnumerable<EduSystemViewModel> EduSystemList => _eduSystemList.AsReadOnly();
        private List<EduSystemViewModel> _eduSystemList;

        public EduSystemQuerySerivce()
        {
            Initial();
        }

        private void Initial()
        {
            _eduSystemList = new List<EduSystemViewModel>();
            string SQL = $@"SELECT SYSTEM_DET_KEY as sys_key,SCHOOL_SYSTEM as id,SYSTEM_NAME as name FROM SYS_SYSTEM_DET SD";
            DataTable dt = Agent_Conn.ActiveucClient.GetDataReader(SQL, "");
            foreach (DataRow dr in dt.Rows)
            {
                _eduSystemList.Add(new EduSystemViewModel(dr["sys_key"].ToString(), dr["id"].ToString(), dr["name"].ToString()));
            }
        }


        public EduSystemViewModel FindById(string id)
            => EduSystemList.Where(x => x.Id == id).FirstOrDefault();

        public EduSystemViewModel FindByName(string name)
            => EduSystemList.Where(x => x.Name == name).FirstOrDefault();
    }
}
