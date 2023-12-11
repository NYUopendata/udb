using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ImportExcel.Queries
{
    public class UniversityViewModel
    {
        public string BuildType { get; private set; }
        public string EducationSystem { get; private set; }
        public string Key { get; private set; }
        public string Id { get; private set; }
        public string Name { get; private set; }
        public bool Old { get; private set; }

        public UniversityViewModel(string buildType, string educationSystem, string key, string id, string name, string isOld)
        {
            BuildType = buildType;
            EducationSystem = educationSystem;
            Key = key;
            Id = id;
            Name = name;
            Old = isOld == "Y";
        }
    }

    public interface IUniversityQueryService
    {
        UniversityViewModel Find(string id);

        IEnumerable<UniversityViewModel> UniversityList { get; }
    }

    public class UniversityQueryService : IUniversityQueryService
    {
        private static UniversityQueryService _service;

        public static UniversityQueryService ActiveService
        {
            get
            {
                if (_service == null)
                {
                    _service = new UniversityQueryService();
                }
                return _service;
            }
        }

        public IEnumerable<UniversityViewModel> UniversityList => _universityList.AsReadOnly();
        private List<UniversityViewModel> _universityList;

        public UniversityQueryService()
        {
            _universityList = new List<UniversityViewModel>();
            Initial();
        }

        private void Initial()
        {
            string sql = $@"select
                                sl.DATA_NAME as build_type,
                                sl1.DATA_NAME as university_type,
                                u.UNIVERSITY_KEY as university_key,
                                u.UNIVERSITY_ID as university_id,
                                u.UNIVERSITY_NAME as university_name,
                                u.is_old as is_old
                                from SYS_B_UNIVERSITY u
                                left join SSYS_COMBOBOX_LIST sl on u.UNIVERSITY_KIND=sl.DATA_ID and sl.DATA_TYPE='build_type'
                                left join SSYS_COMBOBOX_LIST sl1 on u.UNIVERSITY_TYPE=sl1.DATA_ID and sl1.DATA_TYPE='university_type'
                                where u.IS_OLD='N'";
            DataTable dt = Agent_Conn.ActiveucClient.GetDataReader(sql, "");
            foreach (DataRow dr in dt.Rows)
            {
                _universityList.Add(new UniversityViewModel(
                    dr["build_type"].ToString().Trim(),
                    dr["university_type"].ToString().Trim(),
                    dr["university_key"].ToString().Trim(),
                    dr["university_id"].ToString().Trim(),
                    dr["university_name"].ToString().Trim(),
                    dr["is_old"].ToString().Trim()
                    ));
            }
        }

        public UniversityViewModel Find(string id)
           => _universityList.Where(x => x.Id == id).FirstOrDefault();
    }
}