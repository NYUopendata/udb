using IP_Web.DataAccess.Heip;
using IP_Web.Domain.Student.OpenData;
using IP_Web.Domain.Service.Report;
using IP_Web.Domain.Student.ServiceLayer.Interface;
using IP_Web.Domain.Student.ServiceLayer.ViewModel;
using System.Collections.Generic;
using System.Linq;
using IP_Web.Domain.Student.ServiceLayer.PageParameter;
using IP_Web.Domain.Helper.PageParameter;
using IP_Web.Domain.Student.ServiceLayer.ToruCard;
using System.Web;
using IP_Web.Domain.Entities.StatCard;
using IP_Web.Domain.Entities.StatCard.Sample;
using IP_Web.Domain.Student.OpenData.Interface;
using IP_Web.Domain.Student.ServiceLayer.StatDefinition;

namespace IP_Web.Domain.Student.ServiceLayer
{
    public class StatSuspendStudentService : ReadOnlyReportService<StatSuspendStudentViewModel, OPENDATA_STAT_SUSPEND_STUDENT_STATISTICS_REPORT_VIEW>, IStatSuspendStudentService
    {
        public StatSuspendStudentService(
            IStatSuspendStudent statSuspendStudent
        , StatSuspendStudentDefinitionCollection statSuspendStudentDefinitionCollection
            ) : base(statSuspendStudent, statSuspendStudentDefinitionCollection)
        {
        }

        public override string[] ExportSheetHeader(string FormName)
        {
            return new string[] {FormName
            ,"學年度","學期", "設立別", "學校類別","學校統計處代碼", "學校名稱","系所代碼", "系所名稱", "學制班別", "性別"
                    , "在學學生數","學期內新辦理休學人數小計","因病學期內新辦理休學人數","因經濟困難學期內新辦理休學人數"
                    ,"因學業成績學期內新辦理休學人數" ,"因志趣不合學期內新辦理休學人數","因工作需求學期內新辦理休學人數"
                    ,"因懷孕學期內新辦理休學人數","因育嬰學期內新辦理休學人數"
                    ,"因兵役學期內新辦理休學人數","因出國學期內新辦理休學人數","因論文學期內新辦理休學人數","因適應不良學期內新辦理休學人數","因家人傷病學期內新辦理休學人數","因考試訓練學期內新辦理休學人數"
                    ,"其他學期內新辦理休學人數"
                ,"至學期底總休學人數小計","因病至學期底總休學人數","因經濟困難至學期底總休學人數","因學業成績至學期底總休學人數","因志趣不合至學期底總休學人數","因工作需求至學期底總休學人數"
                ,"因懷孕至學期底總休學人數","因育嬰至學期底總休學人數"
                ,"因兵役至學期底總休學人數","因出國至學期底總休學人數","因論文至學期底總休學人數","因適應不良至學期底總休學人數","因家人傷病至學期底總休學人數","因考試訓練至學期底總休學人數"
                ,"其他至學期底總休學人數"};
        }

        public override string[] ExportSheetColumn(bool IsAuthenticated)
        {
            string[] columnList = { "YEAR","SEMESTER", "BUILD_TYPE_NAME", "UNIVERSITY_TYPE_NAME", "UNIVERSITY_ID", "UNIVERSITY_NAME","ISCED_ID", "ISCED_NAME", "HEIP_SYSTEM_NAME", "GENDER_NAME"
                        , "D_7_COUNT", "D_8_COUNT", "D_9_COUNT", "D_10_COUNT", "D_11_COUNT", "D_12_COUNT", "D_13_COUNT", "D_14_COUNT", "D_15_COUNT"
                        ,"D_26_COUNT","D_27_COUNT","D_28_COUNT","D_29_COUNT","D_30_COUNT","D_31_COUNT"
                        , "D_16_COUNT"
                        , "D_17_COUNT", "D_18_COUNT", "D_19_COUNT", "D_20_COUNT", "D_21_COUNT", "D_22_COUNT", "D_23_COUNT", "D_24_COUNT"
                        ,"D_32_COUNT","D_33_COUNT","D_34_COUNT","D_35_COUNT","D_36_COUNT","D_37_COUNT"
                        , "D_25_COUNT"
                };
            return columnList;
        }

        public override string ExportSheetFormName => string.Empty;

        public override bool IsReportAuditOperator => true;

        public override IEnumerable<StatSuspendStudentViewModel> FilterExecuting(string Parameter, bool IsAudit)
        {
            if (IsAudit)
                AddCondition(x => x.ACTIVE.Equals("N"));
            else
                AddCondition(x => x.ACTIVE.Equals("Y"));
            if (!string.IsNullOrEmpty(Parameter))
            {
                StatSuspendStudentParameterRequest parameters = ParameterTranslate.Deserialize<StatSuspendStudentParameterRequest>(Parameter);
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
                    AddCondition(x => x.ISCED_ID.StartsWith(parameters.IscedId));
                if (parameters.EduSystemId != null && parameters.EduSystemId.Length > 0 && parameters.EduSystemId != "N")
                    AddCondition(x => x.HEIP_SYSTEM_ID.Equals(parameters.EduSystemId));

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
                if (parameters.EduSystem != null && parameters.EduSystem.Length > 0)
                    AddCondition(x => parameters.EduSystem.Contains(x.HEIP_SYSTEM_ID));
                if (parameters.Gender != null && parameters.Gender.Length > 0)
                    AddCondition(x => parameters.Gender.Contains(x.GENDER_ID));
            }
            _FilterResult = _FilterResult.OrderBy(x => x.YEAR).ThenBy(x => x.SEMESTER).ThenBy(x => x.UNIVERSITY_ID)
                    .ThenBy(x => x.ISCED_ID).ThenBy(x => x.ISCED_NAME).ThenByDescending(x => x.GENDER_ID).ThenBy(x => x.SORTING_CODE);
            return _FilterResult;
        }

        public StatCardModel BuildSampleData(IEnumerable<StatSuspendStudentViewModel> source, string objectId)
        {
            var sumList = source
                .GroupBy(x => new { x.YEAR, x.UNIVERSITY_KEY, x.SEMESTER })
                .Select(m => new OpenDataSampleData
                {
                    Year = m.Key.YEAR,
                    Semester = m.Key.SEMESTER == 1 ? "上" : "下",
                    ObjectId = m.Key.UNIVERSITY_KEY,
                    Total = m.Sum(x => x.D_17_COUNT)
                }).ToList();

            StatSuspendStudentCardModel card = new StatSuspendStudentCardModel(sumList, objectId);
            card.ReportName = "至學期底總休學人數";
            card.UnitOfMeasurement = "人";
            card.AddSampleData(sumList.Where(x => x.Semester.Equals("上")), objectId, "上學期", "人");
            card.AddSampleData(sumList.Where(x => x.Semester.Equals("下")), objectId, "下學期", "人");
            return card;
        }
    }
}