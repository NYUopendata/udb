using IP_Web.Domain.Service.Report;
using IP_Web.DataAccess.IP;
using IP_Web.Domain.System;
using IP_Web.Service.System.Interface;
using IP_Web.Service.System.ViewModel;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Infrastructure.Helper.Result.Interface;
using Infrastructure.Helper.Result;
using Infrastructure.Helper.Eunm;

namespace IP_Web.Service.System
{
    public class UniversityMtlService : ServiceBase<UniversityMtlViewModel, SBRD_UNIVERSITY_MTL, UniversityMtl, SBRD_UNIVERSITY_MTL_LOG>, IUniversityMtlService
    {
        public UniversityMtlService()
            : this(new UniversityMtl(), new UniversityMtlLog())
        {
        }

        public UniversityMtlService(UniversityMtl universityMtl, UniversityMtlLog universityMtllog)
            : base(universityMtl, universityMtllog)
        { }

        public List<UniversityMtlViewModel> GetPrivateUniversityList()
        {
            return GetUniversityList().Where(x => x.BUILD_TYPE.Equals(BuildType.Private.DisplayName, StringComparison.OrdinalIgnoreCase)).ToList();
        }

        public List<UniversityMtlViewModel> GetPrivateCurrentUniversityList()
        {
            return GetCurrentUniversityList().Where(x => x.BUILD_TYPE.Equals(BuildType.Private.DisplayName, StringComparison.OrdinalIgnoreCase)).ToList();
        }

        public List<UniversityMtlViewModel> GetPublicUniversityList()
        {
            var query = GetUniversityList().Where(x => x.BUILD_TYPE.Equals(BuildType.Public.DisplayName, StringComparison.OrdinalIgnoreCase) && !x.UNIVERSITY_TYPE.Equals("Air", StringComparison.OrdinalIgnoreCase) && !x.UNIVERSITY_CHT_NAME.Contains("市立"));
            return query.ToList();
        }

        public List<UniversityMtlViewModel> GetCurrentUniversityList()
        {
            var allowedUniversityType = new[] { UniversityType.Regular.DisplayName, UniversityType.Religious.DisplayName, UniversityType.Tech.DisplayName };
            var query = GetAll(x => x.ACTIVE.Equals("Y", StringComparison.OrdinalIgnoreCase) && x.UNIVERSITY_STATE.Equals("Current", StringComparison.OrdinalIgnoreCase) && allowedUniversityType.Contains(x.UNIVERSITY_TYPE))
                .OrderBy(x => x.STAT_UNIVERSITY_ID);
            return query.ToList();
        }

        public List<UniversityMtlViewModel> GetUniversityList()
        {
            var allowedUniversityType = new[] { UniversityType.Regular.DisplayName, UniversityType.Religious.DisplayName, UniversityType.Tech.DisplayName };
            var query = GetAll(x => x.ACTIVE.Equals("Y", StringComparison.OrdinalIgnoreCase) && x.UNIVERSITY_STATE.Equals("Current", StringComparison.OrdinalIgnoreCase) || x.UNIVERSITY_STATE.Equals("Close", StringComparison.OrdinalIgnoreCase) && allowedUniversityType.Contains(x.UNIVERSITY_TYPE))
                .OrderBy(x => x.STAT_UNIVERSITY_ID);
            return query.ToList();
        }

        public List<UniversityMtlViewModel> GetUniversityList(string KeyWord)
        {
            UniversityMtlViewModel UniversityMtlViewModel = new UniversityMtlViewModel();
            var query = GetCurrentUniversityList();
            //依[學校名稱]取得[學校清單]
            List<string> keywordlist = new List<string>();
            if (!string.IsNullOrEmpty(KeyWord))
            {
                KeyWord = KeyWord.Trim();
                for (int i = 0; i < KeyWord.Length; i++)
                {
                    char[] chs = KeyWord.ToCharArray();
                    keywordlist.Add(chs[i].ToString());
                }
            }
            if (keywordlist.Count() != 0)
            {
                foreach (var obj in keywordlist)
                {
                    query = query.Where(u => u.UNIVERSITY_CHT_NAME.Contains(obj)).ToList();
                }
            }
            return query;
        }

        public override IResult Validation(UniversityMtlViewModel entity)
        {
            Result result = new Result();
            result.Success = true;
            return result;
        }
    }
}