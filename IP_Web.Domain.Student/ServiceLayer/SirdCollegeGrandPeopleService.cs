using IP_Web.DataAccess.Heip;
using IP_Web.Domain.Student.OpenData;
using IP_Web.Domain.Service.Report;
using IP_Web.Domain.Student.ServiceLayer.Interface;
using IP_Web.Domain.Student.ServiceLayer.ViewModel;
using System.Collections.Generic;
using System.Linq;
using IP_Web.Domain.Student.ServiceLayer.PageParameter;
using IP_Web.Domain.Helper.PageParameter;
using System.Web;
using IP_Web.Domain.Student.OpenData.Interface;
using IP_Web.Domain.Student.ServiceLayer.StatDefinition;

namespace IP_Web.Domain.Student.ServiceLayer
{
    public class SirdCollegeGrandPeopleService : ReadOnlyReportService<SirdCollegeGrandPeopleViewModel, OPENDATA_S_SIRD_COLLEGE_GRAND_PEOPLE_STATISTICS_AND_DEGREE_INFO_VIEW>
        , ISirdCollegeGrandPeopleService
    {
        public SirdCollegeGrandPeopleService(
            ISirdCollegeGrandPeople sirdCollegeGrandPeople
        , SirdCollegeGrandPeopleDefinitionCollection sirdCollegeGrandPeopleDefinitionCollection
            ) : base(sirdCollegeGrandPeople, sirdCollegeGrandPeopleDefinitionCollection)
        {
        }

        //public override string[] ExportStatisticalDefinition(bool IsAuthenticated)
        //{
        //    string[] arStats_Items =  {" "
        //                                              , "統計說明"
        //                                              , "一、學年度[歷史資料]：係指【學年度】為篩選條件。"
        //                                              , "二、設立別：係指【公立、私立】大學校院等分類。"
        //                                              , "三、學校類別：係指【一般大學、技專校院、宗教研修學院】等。"
        //                                              , "四、學校名稱：係指【學校校名】。"
        //                                              ,"五、學院：係指學校經教育部核定之【學院名稱】。"
        //                                              ,"六、系所名稱：係指【學校系、所、學位學程】之名稱。"
        //                                              ,"七、學制班別：係指【二專(日間)、二專(進修)、五專、學士班(日間)、學士班(進修)、碩士班(日間)、碩士在職專班、博士班、附設進院、附設進專】；其中學士班(日間)及學士班(進修)包含大學四年制(或四技)、大學二年制(或二技)及學士後第二專長學位學程。"
        //                                              ,"八、學籍分組：係指教育部核定各校依增設、調整系所班組審核作業規定並報部核定之學籍分組名稱。"
        //                                              ,"九、畢業授予學位中文名稱/英文名稱：係指各系、所、學位學程授予畢業學生之【授予學位】之【中文、英文名稱(含英文簡稱)】。"
        //                                              ,"十、畢業總人數：係指前一學年度之畢業學生【男、女】總人數，亦即畢業於學校之正式學籍本國學生(含原住民)、外國學生、大陸地區來臺就讀學生、僑生、港澳生等畢業生人數。"
        //                                              ,"十一、備註：不含國立臺北商業大學附設空中進修學院及國立臺中科技大學附設空中進修學院之數據。"

        //    };
        //    return arStats_Items;
        //}

        public override string[] ExportSheetHeader(string FormName)
        {
            return new string[]  {FormName,"學年度", "設立別", "學校類別","學校統計處代碼", "學校名稱","學院","系所名稱","學制班別",
                "學籍分組",
                "畢業授予學位-中文名稱","畢業授予學位-英文名稱-全稱","畢業授予學位-英文名稱-簡稱",
                "畢業總人數-小計",  "畢業總人數-男",  "畢業總人數-女",
            };
        }

        public override string[] ExportSheetColumn(bool IsAuthenticated)
        {
            string[] columnList = { "YEAR", "BUILD_TYPE_NAME", "UNIVERSITY_TYPE_NAME", "UNIVERSITY_ID", "UNIVERSITY_NAME","COLLEGE_NAME","ISCED_NAME","SYSTEM_NAME",
                "DEPARTMENT_GROUP","DEGREE_CHINESE_NAME","DEGREE_ENGLISH_NAME","DEGREE_ENGLISH_SHORT_NAME","GRADUATION_TOTAL_COUNT","GRADUATION_MALE_COUNT","GRADUATION_FEMALE_COUNT"
            };
            return columnList;
        }

        public override string ExportSheetFormName => string.Empty;

        public override bool IsReportAuditOperator => true;

        public override IEnumerable<SirdCollegeGrandPeopleViewModel> FilterExecuting(string Parameter, bool IsAudit)
        {
            if (IsAudit)
                AddCondition(x => x.ACTIVE.Equals("N"));
            else
                AddCondition(x => x.ACTIVE.Equals("Y"));
            if (!string.IsNullOrEmpty(Parameter))
            {
                SirdCollegeGrandPeopleParameterRequest parameters = ParameterTranslate.Deserialize<SirdCollegeGrandPeopleParameterRequest>(Parameter);
                if (parameters.Year != null && parameters.Year.Length > 0)
                    AddCondition(x => parameters.Year.Contains(x.YEAR.ToString()));
                if (parameters.BuildType != null && parameters.BuildType.Length > 0)
                    AddCondition(x => parameters.BuildType.Contains(x.BUILD_TYPE_ID.ToUpper()));
                if (parameters.UniversityType != null && parameters.UniversityType.Length > 0)
                    AddCondition(x => parameters.UniversityType.Contains(x.UNIVERSITY_TYPE_ID));
                if (parameters.UniversityList != null && parameters.UniversityList.Length > 0)
                    AddCondition(x => parameters.UniversityList.Contains(x.UNIVERSITY_KEY));
                if (parameters.UniversityKey != null && parameters.UniversityKey.Length > 0)
                    AddCondition(x => x.UNIVERSITY_KEY.Equals(parameters.UniversityKey));
                //if (parameters.IscedId != null && parameters.IscedId.Length > 0 && parameters.IscedId != "N")
                //AddCondition(x => x.ISCED_ID.StartsWith(parameters.IscedId));
                if (parameters.EduSystemId != null && parameters.EduSystemId.Length > 0 && parameters.EduSystemId != "N")
                    AddCondition(x => x.SYSTEM_ID.Equals(parameters.EduSystemId));

                //if (!string.IsNullOrEmpty(parameters.DepartmentName))
                //{
                //AddCondition(x => x.ISCED_NAME.Contains(parameters.DepartmentName));
                /// 模糊比對，待修正，需計算字符編輯距離，才能得出最正確結果
                //List<string> strArray = new List<string>();
                //IEnumerator stringArray = parameters.DepartmentName.GetEnumerator();
                //while (stringArray.MoveNext())
                //{
                //    //政{ 1,1}|\n | 資{ 1,1}|\n | 管{ 1,1}|\n
                //    string strregexmatch = "{1,1}|\n";
                //    strArray.Add(string.Format("{0}{1}", stringArray.Current.ToString(), strregexmatch));
                //}
                //string regexparameter = string.Join("|", strArray.ToArray());
                //var rx = new Regex(regexparameter, RegexOptions.IgnoreCase);

                //var deviceIds = FilterDate.Select(x => x.D_4_COUNT).AsEnumerable();
                //var matchingIds = deviceIds.Where(name => rx.IsMatch(name)).ToList();
                //FilterDate = FilterDate.Where(x => matchingIds.Contains(x.D_4_COUNT));
                //}
                if (parameters.EduSystem != null && parameters.EduSystem.Length > 0)
                    AddCondition(x => parameters.EduSystem.Contains(x.SYSTEM_ID));
            }
            _FilterResult = _FilterResult.OrderBy(x => x.YEAR).ThenBy(x => x.UNIVERSITY_ID)
                    .ThenBy(x => x.SORTING_CODE);
            return _FilterResult;
        }
    }
}