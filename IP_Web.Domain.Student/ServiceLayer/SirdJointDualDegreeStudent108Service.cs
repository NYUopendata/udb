using IP_Web.DataAccess.Heip;
using IP_Web.Domain.Student.OpenData.Interface;
using IP_Web.Domain.Service.Report;
using IP_Web.Domain.Student.ServiceLayer.Interface;
using IP_Web.Domain.Student.ServiceLayer.ViewModel;
using System.Collections.Generic;
using System.Linq;
using IP_Web.Domain.Student.ServiceLayer.PageParameter;
using System.Web;
using IP_Web.Domain.Student.ServiceLayer.ToruCard;
using IP_Web.Domain.Entities.StatCard;
using IP_Web.Domain.Entities.StatCard.Sample;
using IP_Web.Domain.Student.ServiceLayer.StatDefinition;
using Infrastructure.Helper.PageParameter;

namespace IP_Web.Domain.Student.ServiceLayer
{
    public class SirdJointDualDegreeStudent108Service : ReadOnlyReportService<SirdJointDualDegreeStudentViewModel, OPENDATA_S_SIRD_JOINT_DUAL_DEGREE_STUDENT_STATISTICS_REPORT_VIEW>, ISirdJointDualDegreeStudent108Service
    {
        public SirdJointDualDegreeStudent108Service(
            ISirdJointDualDegreeStudent108 sirdJointDualDegreeStudent
        , SirdJointDualDegreeStudent108DefinitionCollection sirdJointDualDegreeStudentDefinitionCollection
            ) : base(sirdJointDualDegreeStudent, sirdJointDualDegreeStudentDefinitionCollection)
        {
        }

        public override string[] ExportSheetHeader(string FormName, bool IsAuthenticated)
        {
            return new string[] {FormName,"學年度","學期", "設立別", "學校類別","學校統計處代碼", "學校名稱","系所代碼", "系所名稱", "學制班別(日間)"
                    //,"在學學生數"
                    , "合作學校國家(地區)別"
                    , "合作學校國家(地區)區域別"
                    , "修讀雙聯學制學生人數本國學生小計","修讀雙聯學制學生人數本國學生男","修讀雙聯學制學生人數本國學生女"
                    , "修讀雙聯學制學生人數外國學生小計","修讀雙聯學制學生人數外國學生男","修讀雙聯學制學生人數外國學生女"};
        }

        public override string[] ExportSheetColumn(bool IsAuthenticated)
        {
            string[] columnList = { "YEAR","SEMESTER", "BUILD_TYPE_NAME", "UNIVERSITY_TYPE_NAME", "UNIVERSITY_ID", "UNIVERSITY_NAME","ISCED_ID", "ISCED_NAME", "HEIP_SYSTEM_NAME"
                        //,"SubTotal"
                        ,"NATION_CHT_NAME"
                        , "AREA"
                        , "L_SubTotal","L_Male","L_Female"
                        ,"F_SubTotal","F_Male","F_Female"
                };
            return columnList;
        }

        public override string ExportSheetFormName => string.Empty;

        public override bool IsReportAuditOperator => true;

        public override IEnumerable<SirdJointDualDegreeStudentViewModel> FilterExecuting(string Parameter, bool IsAudit)
        {
            if (IsAudit)
                AddCondition(x => x.ACTIVE.Equals("N"));
            else
                AddCondition(x => x.ACTIVE.Equals("Y"));
            if (!string.IsNullOrEmpty(Parameter))
            {
                SirdJointDualDegreeStudentParameterRequest parameters = ParameterTranslate.Deserialize<SirdJointDualDegreeStudentParameterRequest>(Parameter);
                if (parameters.Year != null && parameters.Year.Length > 0)
                    AddCondition(x => parameters.Year.Contains(x.YEAR.ToString()));
                if (parameters.Semester != null && parameters.Semester.Length > 0)
                    AddCondition(x => parameters.Semester.Contains(x.SEMESTER.ToString()));

                if (parameters.BuildType != null && parameters.BuildType.Length > 0)
                    AddCondition(x => parameters.BuildType.Contains(x.BUILD_TYPE_ID.ToUpper()));
                if (parameters.UniversityType != null && parameters.UniversityType.Length > 0)
                    AddCondition(x => parameters.UniversityType.Contains(x.UNIVERSITY_TYPE_ID));
                if (parameters.UniversityList != null && parameters.UniversityList.Length > 0)
                    AddCondition(x => parameters.UniversityList.Contains(x.UNIVERSITY_KEY));
                if (parameters.UniversityKey != null && parameters.UniversityKey.Length > 0)
                    AddCondition(x => x.UNIVERSITY_KEY.Equals(parameters.UniversityKey));
                if (parameters.IscedId != null && parameters.IscedId.Length > 0 && parameters.IscedId != "N")
                    AddCondition(x => x.ISCED_NAME.StartsWith(parameters.IscedId));
                if (parameters.EduSystem != null && parameters.EduSystem.Length > 0)
                    AddCondition(x => parameters.EduSystem.Contains(x.HEIP_SYSTEM_ID));
                if (parameters.AreaNation != null && parameters.AreaNation.Length > 0)
                    AddCondition(x => parameters.AreaNation.Contains(x.AREA_ID));
                if (!string.IsNullOrEmpty(parameters.DepartmentName))
                {
                    AddCondition(x => x.ISCED_NAME.Contains(parameters.DepartmentName));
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
                }
                //if (parameters.EduSystem != null && parameters.EduSystem.Length > 0)
                //    AddCondition(x => parameters.EduSystem.Contains(x.HEIP_SYSTEM_ID));
                //if (parameters.Gender != null && parameters.Gender.Length > 0)
                //    AddCondition(x => parameters.Gender.Contains(x.Gender_ID));
            }
            _FilterResult = _FilterResult.OrderBy(x => x.YEAR).ThenBy(x => x.SEMESTER).ThenBy(x => x.UNIVERSITY_ID)
                    .ThenBy(x => x.ISCED_ID).ThenBy(x => x.ISCED_NAME).ThenBy(x => x.AREA_ID);
            return _FilterResult;
        }

        public StatCardModel BuildSampleData(IEnumerable<SirdJointDualDegreeStudentViewModel> source, string objectId)
        {
            var sumList = source
                .GroupBy(x => new { x.YEAR, x.UNIVERSITY_KEY, x.SEMESTER })
                .SelectMany(m => new List<OpenDataSampleData>()
                {
                    new OpenDataSampleData{ Year = m.Key.YEAR,Semester= m.Key.SEMESTER== 1 ? "上" : "下", ObjectId = m.Key.UNIVERSITY_KEY, ItemType = "Total",Total=m.Sum(x => x.L_SubTotal) },
                    new OpenDataSampleData{ Year = m.Key.YEAR,Semester= m.Key.SEMESTER== 1 ? "上" : "下", ObjectId = m.Key.UNIVERSITY_KEY, ItemType = "Native",Total=m.Sum(x => x.F_SubTotal) },
                }).ToList();

            SirdJointDualDegreeStudentCardModel card = new SirdJointDualDegreeStudentCardModel(sumList, objectId);
            card.ReportName = "日間學制修讀雙聯學制學生數";
            card.UnitOfMeasurement = "人";
            card.AddSampleData(sumList.Where(x => x.Semester.Equals("上") && x.ItemType.Equals("Total")), objectId, "上學期本國學生總數", "人");
            card.AddSampleData(sumList.Where(x => x.Semester.Equals("上") && x.ItemType.Equals("Native")), objectId, "上學期外國學生總數", "人");
            card.AddSampleData(sumList.Where(x => x.Semester.Equals("下") && x.ItemType.Equals("Total")), objectId, "下學期本國學生總數", "人");
            card.AddSampleData(sumList.Where(x => x.Semester.Equals("下") && x.ItemType.Equals("Native")), objectId, "下學期外國學生總數", "人");
            return card;
        }
    }
}