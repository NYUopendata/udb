using IP_Web.DataAccess.Heip;
using IP_Web.DataAccess.Repository.DbContextFactory;
using IP_Web.ReportBase.PageParameter;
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
        //全選網頁上所有checkbox
        public string DefaultPamarter()
        {            
            return "{'BuildType':['PUBLIC','PRIVATE'],'UniversityType':['Reg','Tech'],'UniversityList':['000012CE619D','000012CE619E','000012CE619F','000012CE61A0','000012CE61A1','000012CE61A2','000012CE61A3','000012CE61A4','000012CE61A5','000012CE61A6','000012CE61A7','000012CE61A8','000012CE61A9','000012CE61AA','000012CE61AB','000012CE61AC','000012CE61AD','000012CE61AE','000012CE61AF','000012CE61ED','000012CE61F9','000012CE61EB','000012CE61F3','000012CE61F0','000012CE61F5','000012CE61B0','000012CE61B1','000012CE61B2','000012CE61B3','000012CE61B4','000012CE61F6','000012CE61EC','000012CE61B5','000012CE61B6','000012CE61B7','000012CE61B8','000012CE61F7','000012CE61FA','000012CE61BA','000012CE61EE','000012CE61F8','000012CE61BB','000012CE61BC','000012CE61EA','000012CE61F4','000012CE61B9','000012CE61EF','000012CE61F2','000012CE61FB','000012CE61BD','000012CE61BE','000012CE61BF','000012CE61C0','000012CE61C1','000012CE61C2','000012CE61C3','000012CE61C4','000012CE61C5','000012CE61C6','000012CE61C7','000012CE61C8','000012CE61C9','000012CE61CA','000012CE61CB','000012CE61CC','000012CE61CD','000012CE6206','000012CE61CE','000012CE61CF','000012CE61D0','000012CE61D1','000012CE621C','000012CE6239','000012CE6218','000012CE6219','000012CE61D2','000012CE61D3','000012CE61D4','000012CE620A','000012CE621A','000012CE6231','000012CE61D5','000012CE6212','000012CE61D6','000012CE6238','000012CE622F','000012CE61FF','000012CE61D7','000012CE6221','000012CE6230','000012CE623C','000012CE620B','000012CE620E','000012CE6210','000012CE6227','000012CE622D','000012CE61D8','000012CE61D9','000012CE61DA','000012CE622B','000012CE621E','000012CE6207','000012CE6200','000012CE622C','000012CE6211','000012CE6217','000012CE61DB','000012CE6223','000012CE621B','000012CE6208','000012CE6209','000012CE6229','000012CE6228','000012CE6216','000012CE61DD','000012CE6233','000012CE61FE','000012CE620F','000012CE6215','000012CE6224','000012CE6214','000012CE6213','000012CE621F','000012CE6204','000012CE621D','000012CE6222','000012CE61DC','000012CE6232','000012CE623A','000012CE620D','000012CE6226','000012CE61DE','000012CE61FD','000012CE623D','000012CE6203','000012CE6235','000012CE61DF','000012CE6225','000012CE6236','000012CE622E','000012CE623F','000012CE6237','000012CE6205','000012CE61E1','000012CE61E0','000012CE623B','000012CE623E','000012CE61FC','000012CE6220','000012CE622A','000012CE6241','000012CE6242','000012CE6240','000012CE6246','000012CE6245','000012CE6243','000012CE61E2','000012CE61E3','000012CE61E4','000012CE61E5','000012CE61E6','000012CE61E7','00001406C302','0000135D6CB2','0000135D6CB3','0000135D6CB4','0000135D6CB5','0000135D6CB6','00001476A5D4'],'DepartmentName':'','EduSystem':['2R','2T','5','4R','4T','MR','MT','D','2TA','4TA'],'PageSize':'10','PageNumber':1}";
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
