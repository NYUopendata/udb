using Dapper;
using ImportExcel.Infrastructure;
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
        public string UniversityKey { get; private set; }
        public string UniversityId { get; private set; }
        public string UniversityName { get; private set; }
        public bool IsOld { get; private set; }
        public string State { get;private set; }
        public UniversityViewModel()
        {
            
        }
        public UniversityViewModel(string buildType, string educationSystem, string key, string id, string name, string isOld, string state)
        {
            BuildType = buildType;
            EducationSystem = educationSystem;
            UniversityKey = key;
            UniversityId = id;
            UniversityName = name;
            IsOld = isOld == "Y";
            State = state;
        }
    }

    public interface IUniversityQueryService
    {
        UniversityViewModel Find(string id,bool IsCurrent =true);

        IEnumerable<UniversityViewModel> UniversityList { get; }
    }

    public class UniversityQueryService : IUniversityQueryService
    {
        public IEnumerable<UniversityViewModel> UniversityList => _universityList.AsReadOnly();
        private List<UniversityViewModel> _universityList;
        private OpendataContext _opendataContext;
        public UniversityQueryService(OpendataContext opendataContext)
        {
            _universityList = new List<UniversityViewModel>();
            _opendataContext = opendataContext;
            Initial();
        }

        private void Initial()
        {
            string sql = $@"select
                                sl.DATA_NAME as BuildType,
                                sl1.DATA_NAME as EducationSystem,
                                u.UNIVERSITY_KEY as UniversityKey,
                                u.UNIVERSITY_ID as UniversityId,
                                u.UNIVERSITY_NAME as UniversityName,
                                case when u.is_old ='Y' then CAST(1 AS BIT) else CAST(0 AS BIT) end  as IsOld
                                ,m.UNIVERSITY_STATE as State    
                                from SYS_B_UNIVERSITY u
                                left join SSYS_COMBOBOX_LIST sl on u.UNIVERSITY_KIND=sl.DATA_ID and sl.DATA_TYPE='build_type'
                                left join SSYS_COMBOBOX_LIST sl1 on u.UNIVERSITY_TYPE=sl1.DATA_ID and sl1.DATA_TYPE='university_type'
                                left join OPENDATA_B_SBRD_UNIVERSITY_MTL m on u.UNIVERSITY_ID=m.STAT_UNIVERSITY_ID
                                where u.ACTIVE='Y'
                                order by UNIVERSITY_ID";
            using (var conn = _opendataContext.CreateConnection())
            {
                _universityList = conn.Query<UniversityViewModel>(sql).ToList();
            }
        }

        public UniversityViewModel Find(string id, bool IsCurrent = true)
        {
            if (IsCurrent)
            {
                return _universityList.FirstOrDefault(x => x.UniversityId == id
                    && x.State?.ToUpper().Trim() == "CURRENT"
                    && x.IsOld is false);
            }
            else
            {
                return _universityList.FirstOrDefault(x => x.UniversityId == id);
            }
        }
    }
}