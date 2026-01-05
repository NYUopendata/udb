using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ImportExcel.Queries.OpenData
{
    public class UniversityContactViewModel
    {
        public string Id { get; set; }
        public string Name { get; set; }
        public string Email { get; set; }
        public string UniversityId { get; set; }
        public string UniversityName { get; set; }

        public UniversityContactViewModel()
        {
        }

        public UniversityContactViewModel(string id, string name, string email, string universityId, string universityName)
        {
            Id = id;
            Name = name;
            Email = email;
            UniversityId = universityId;
            UniversityName = universityName;
        }
    }

    public class UniversityContactQueryService
    {
        private static UniversityContactQueryService _service;

        public static UniversityContactQueryService ActiveService
        {
            get
            {
                if (_service == null)
                {
                    _service = new UniversityContactQueryService();
                }
                return _service;
            }
        }

        public IEnumerable<UniversityContactViewModel> UniversityList => _universityList.AsReadOnly();
        private List<UniversityContactViewModel> _universityList;

        public UniversityContactQueryService()
        {
            _universityList = new List<UniversityContactViewModel>();
            Initial();
        }

        private void Initial()
        {
            string sql = $@"select u.USER_ID
,u.USER_NAME
,u.E_MAIL
,m.STAT_UNIVERSITY_ID
,m.UNIVERSITY_CHT_NAME
from SBRD_UNIVERSITY_MTL m
left join sys_b_user u on u.ORGAN_ID=m.STAT_UNIVERSITY_ID
where UNIVERSITY_STATE ='Current' and UNIVERSITY_TYPE !='air' and USER_NAME not like '%測試%'
order by m.STAT_UNIVERSITY_ID";
            DataTable dt = Agent_Conn.ActiveucClient.GetDataReader(sql, "");
            foreach (DataRow dr in dt.Rows)
            {
                _universityList.Add(new UniversityContactViewModel(
                    dr["USER_ID"].ToString().Trim(),
                    dr["USER_NAME"].ToString().Trim(),
                    dr["E_MAIL"].ToString().Trim(),
                    dr["STAT_UNIVERSITY_ID"].ToString().Trim(),
                    dr["UNIVERSITY_CHT_NAME"].ToString().Trim()
                    ));
            }
        }
    }
}