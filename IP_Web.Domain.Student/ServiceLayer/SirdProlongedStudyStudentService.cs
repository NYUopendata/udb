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
    public class SirdProlongedStudyStudentService : ReadOnlyReportService<SirdProlongedStudyStudentViewModel, OPENDATA_S_SIRD_PROLONGED_STUDY_STUDENTS_STATISTICS_REPORT_VIEW>, ISirdProlongedStudyStudentService
    {
        public SirdProlongedStudyStudentService(
            ISirdProlongedStudyStudent sirdProlongedStudyStudent
        , SirdProlongedStudyStudentDefinitionCollection sirdProlongedStudyStudentDefinitionCollection
            ) : base(sirdProlongedStudyStudent, sirdProlongedStudyStudentDefinitionCollection)
        {
        }

        public override string[] ExportSheetHeader(string FormName, bool IsAuthenticated)
        {
            return new string[] {FormName
                    ,"學年度"/*,"學期"*/, "設立別", "學校類別","學校統計處代碼", "學校名稱","系所代碼", "系所名稱", "學制班別", "性別"
                    , "申請延長修業年限因素之學生人數-小計"
                    ,"申請延長修業年限因素之學生人數-因畢業學分未修滿因素"
                    ,"申請延長修業年限因素之學生人數-因未通過畢業門檻(條件)因素"
                    ,"申請延長修業年限因素之學生人數-因修讀雙主修因素"
                    ,"申請延長修業年限因素之學生人數-因修讀輔系因素"
                    ,"申請延長修業年限因素之學生人數-因修讀跨校學位因素"
                    ,"申請延長修業年限因素之學生人數-因出國學習因素"
                    ,"申請延長修業年限因素之學生人數-因修讀教育學程(學分學程)因素"
                    ,"申請延長修業年限因素之學生人數-其他因素"};
        }

        public override string[] ExportSheetColumn(bool IsAuthenticated)
        {
            string[] columnList = { "Year"/*,"Semester"*/, "University_Kind", "University_Type","University_ID", "University_Name"
                        ,"Department_ID", "Department_Name", "System_Name", "Gender"
                        , "Factor_count", "Factor1", "Factor2", "Factor3", "Factor4", "Factor5"
                         , "Factor6", "Factor8", "Factor7"
                };
            return columnList;
        }

        public override string ExportSheetFormName => string.Empty;

        public override bool IsReportAuditOperator => true;

        public override IEnumerable<SirdProlongedStudyStudentViewModel> FilterExecuting(string Parameter, bool IsAudit)
        {
            if (IsAudit)
                AddCondition(x => x.ACTIVE.Equals("N"));
            else
                AddCondition(x => x.ACTIVE.Equals("Y"));
            if (!string.IsNullOrEmpty(Parameter))
            {
                SirdProlongedStudyStudentParameterRequest parameters = ParameterTranslate.Deserialize<SirdProlongedStudyStudentParameterRequest>(Parameter);
                if (parameters.Year != null && parameters.Year.Length > 0)
                    AddCondition(x => parameters.Year.Contains(x.Year.ToString()));
                if (parameters.BuildType != null && parameters.BuildType.Length > 0)
                    AddCondition(x => parameters.BuildType.Contains(x.BUILD_TYPE_ID.ToUpper()));
                if (parameters.UniversityType != null && parameters.UniversityType.Length > 0)
                    AddCondition(x => parameters.UniversityType.Contains(x.UNIVERSITY_TYPE_ID));
                if (parameters.UniversityList != null && parameters.UniversityList.Length > 0)
                    AddCondition(x => parameters.UniversityList.Contains(x.UNIVERSITY_KEY));
                if (parameters.UniversityKey != null && parameters.UniversityKey.Length > 0)
                    AddCondition(x => x.UNIVERSITY_KEY.Equals(parameters.UniversityKey));
                if (parameters.IscedId != null && parameters.IscedId.Length > 0 && parameters.IscedId != "N")
                    AddCondition(x => x.Department_ID.StartsWith(parameters.IscedId));
                if (parameters.EduSystem != null && parameters.EduSystem.Length > 0)
                    AddCondition(x => parameters.EduSystem.Contains(x.HEIP_SYSTEM_ID));
                if (!string.IsNullOrEmpty(parameters.DepartmentName))
                {
                    AddCondition(x => x.Department_Name.Contains(parameters.DepartmentName));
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
                if (parameters.Gender != null && parameters.Gender.Length > 0)
                    AddCondition(x => parameters.Gender.Contains(x.Gender_ID));
            }
            _FilterResult = _FilterResult.OrderBy(x => x.Year).ThenBy(x => x.University_ID)
                    .ThenBy(x => x.Department_ID).ThenBy(x => x.Department_Name).ThenByDescending(x => x.Gender_ID);
            return _FilterResult;
        }

        public StatCardModel BuildSampleData(IEnumerable<SirdProlongedStudyStudentViewModel> source, string objectId)
        {
            var sumList = source
                .GroupBy(x => new { x.Year, x.UNIVERSITY_KEY })
                .Select(m => new OpenDataSampleData { Year = m.Key.Year, ObjectId = m.Key.UNIVERSITY_KEY, Total = m.Sum(x => x.Factor_count.GetValueOrDefault()) })
                .ToList().OrderBy(p => p.Total);
            SirdProlongedStudyStudentCardModel card = new SirdProlongedStudyStudentCardModel(sumList, objectId);
            card.ReportName = "日間學士班以下申請延長修業年限因素之學生人數";
            card.UnitOfMeasurement = "人";
            card.AddSampleData(sumList, objectId, "學生數", "人");
            return card;
        }
    }
}