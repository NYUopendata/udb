using IP_Web.DataAccess.Heip;
using IP_Web.DataAccess.Repository.DbContextFactory;
using IP_Web.ReportBase.PageParameter;
using IP_Web.Service.Finance.OpenData.PageParameter;
using IP_Web.Service.Student.OpenData.PageParameter;
using Newtonsoft.Json;
using OpenData.Models.ComBoBoxList;
using System;
using System.Collections.Generic;
using System.Data.Entity;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using static OpenInfoUnitTestProject.ClassForTesting;

namespace OpenInfoUnitTestProject
{
    public class InitialComboboxFilter
    {
        //比對兩個資料庫之sql_view是否一致
        public bool compareDB { get { return false; } }
        //直接查詢全部結果 Vs. 直接勾選所有查詢條件，再查詢
        public bool compareAllFilter { get { return true; } }
        //全選網頁上所有checkbox
        public string DefaultPamarter()
        {
            return GetFilter();
        }

        public string GetMergeredSchoolList()
        {
            string[] MergeredSchool = { "00001476A5D4" };

            string Parameter = string.Empty;
            StudentParameterRequest Param = new StudentParameterRequest();            
            //Param.UniversityList = GetMergeredUniversityList();
            Param.UniversityList = MergeredSchool;
            
            Parameter = JsonConvert.SerializeObject(Param);
            return Parameter;
        }

        public string GetNoMergeredSchoolList()
        {
            string[] MergeredSchool = { "000012CE619D" };

            string Parameter = string.Empty;
            StudentParameterRequest Param = new StudentParameterRequest();
            //Param.UniversityList = GetMergeredUniversityList();
            Param.UniversityList = MergeredSchool;

            Parameter = JsonConvert.SerializeObject(Param);
            return Parameter;
        }

        private string GetFilter()
        {
            string Parameter = string.Empty;
            StudentParameterRequest Param = new StudentParameterRequest();
            Param.BuildType = GetBuildType();
            Param.UniversityType = GetUniversityType();
            Param.UniversityList = GetUniversityList();
            Param.EduSystem = GetEduSystem();
            Parameter = JsonConvert.SerializeObject(Param);
            return Parameter;
        }

        private string[] GetBuildType()
        {
            string[] BuildType = { "PUBLIC", "PRIVATE" };
            return BuildType;
        }

        public string[] GetUniversityType()
        {
            string[] UniversityType = { "Reg", "Tech" };
            return UniversityType;
        }

        private string[] GetUniversityList()
        {
            return DropDownList.GetUniversityList().Select(x => x.UNIVERSITY_KEY).ToArray();
        }

        //private string[] GetMergeredUniversityList()
        //{
        //    var allowedUniversityType = new[] { "Reg", "Rel", "Tech" };

        //    using (IP_Web.DataAccess.IP.IPEntities db = (IP_Web.DataAccess.IP.IPEntities)ContextManager.GetObjectContext(ContextManager.DataAccessIP))
        //    {
        //        var query = (from opendataStudent in db.SBRD_UNIVERSITY_MTL
        //                     where opendataStudent.ACTIVE.Equals("Y") && allowedUniversityType.Contains(opendataStudent.UNIVERSITY_TYPE) && opendataStudent.UNIVERSITY_STATE.Equals("Mergered")
        //                     select opendataStudent.UNIVERSITY_KEY).Distinct().AsNoTracking().ToList();

        //        db.Dispose();

        //        return query.ToArray();
        //    }
        //}

        private string[] GetEduSystem()
        {
            return DropDownList.GetHeipEduSystemAllList().Select(x=>x.HEIP_EDU_SYSTEM).ToArray();
        }

        internal IEnumerable<OpenDataViewModelForTesting> FilterExecuting(IEnumerable<OpenDataViewModelForTesting> FilterData, string Parameter)
        {
            if (!string.IsNullOrEmpty(Parameter))
            {
                ParameterRequestForFiltering parameters = ParameterTranslate.Deserialize<ParameterRequestForFiltering>(Parameter);

                if (parameters.Year != null && parameters.Year.Length > 0)
                    FilterData = FilterData.Where(x => parameters.Year.Contains(x.YEAR.ToString()));
                if (parameters.Semester != null && parameters.Semester.Length > 0)
                    FilterData = FilterData.Where(x => parameters.Semester.Contains(x.SEMESTER.ToString()));
                if (parameters.BuildType != null && parameters.BuildType.Length > 0)
                    FilterData = FilterData.Where(x => parameters.BuildType.Contains(x.BUILD_TYPE_ID.ToUpper()));
                if (parameters.UniversityType != null && parameters.UniversityType.Length > 0)
                    FilterData = FilterData.Where(x => parameters.UniversityType.Contains(x.UNIVERSITY_TYPE_ID));
                if (parameters.UniversityList != null && parameters.UniversityList.Length > 0)
                    FilterData = FilterData.Where(x => parameters.UniversityList.Contains(x.UNIVERSITY_KEY));
                if (parameters.UniversityKey != null && parameters.UniversityKey.Length > 0)
                    FilterData = FilterData.Where(x => x.UNIVERSITY_KEY.Equals(parameters.UniversityKey));
                if (parameters.IscedId != null && parameters.IscedId.Length > 0 && parameters.IscedId != "N")
                    FilterData = FilterData.Where(x => x.ISCED_ID.StartsWith(parameters.IscedId));
                if (parameters.EduSystemId != null && parameters.EduSystemId.Length > 0 && parameters.EduSystemId != "N")
                    FilterData = FilterData.Where(x => x.HEIP_SYSTEM_ID.Equals(parameters.EduSystemId));
                //if (!string.IsNullOrEmpty(parameters.DepartmentName))
                //    FilterData = FilterData.Where(x => x.ISCED_NAME.Contains(parameters.DepartmentName));
                if (parameters.EduSystem != null && parameters.EduSystem.Length > 0)
                    FilterData = FilterData.Where(x => parameters.EduSystem.Contains(x.HEIP_SYSTEM_ID));
            }
            return FilterData;
        }
    }
}
