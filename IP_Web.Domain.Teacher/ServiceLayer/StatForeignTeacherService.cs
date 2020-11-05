using IP_Web.DataAccess.Heip;
using IP_Web.Domain.Teacher.ServiceLayer.Interface;
using IP_Web.Domain.Teacher.ServiceLayer.ViewModel;
using System.Collections.Generic;
using System.Linq;
using IP_Web.Domain.Teacher.ServiceLayer.PageParameter;
using System.Web;
using IP_Web.Domain.Service.Report;
using IP_Web.Domain.Teacher.ServiceLayer.ToruCard;
using IP_Web.Domain.Entities.StatCard;
using IP_Web.Domain.Entities.StatCard.Sample;
using IP_Web.Domain.Teacher.OpenData.Interface;
using IP_Web.Domain.Teacher.ServiceLayer.StatDefinition;
using Infrastructure.Helper.PageParameter;

namespace IP_Web.Domain.Teacher.ServiceLayer
{
    public class StatForeignTeacherService : ReadOnlyReportService<StatForeignTeacherViewModel, OPENDATA_STAT_T_FOREIGN_TEACHER_STATISTICS_REPORT_VIEW>
        , IStatForeignTeacherService
    {
        public StatForeignTeacherService(
            IStatForeignTeacher statForeignTeacher
            , StatForeignTeacherDefinitionCollection statForeignTeacherDefinitionCollection
            ) : base(statForeignTeacher, statForeignTeacherDefinitionCollection)
        {
        }

        public override string[] ExportSheetHeader(string FormName, bool IsAuthenticated)
        {
            return new string[] {FormName
            ,"學年度", "設立別", "學校類別","學校統計處代碼", "學校名稱","單位代碼", "單位名稱", "外籍專任教師-教師總數", "外籍專任教師-教師總數男"
                    , "外籍專任教師-教師總數女", "外籍專任教師-教授男","外籍專任教師-教授女","外籍專任教師-副教授男","外籍專任教師-副教授女"
            ,"外籍專任教師-助理教授男","外籍專任教師-助理教授女","外籍專任教師-講師男","外籍專任教師-講師女"
                    ,"外籍專任教師-其他教師男","外籍專任教師-其他教師女"
                    //,"專任助理教授以上總人數","專任助理教授以上總人數男","專任助理教授以上總人數女"
                    //,"專任講師以上總人數","專任講師以上總人數男","專任講師以上總人數女"
                };
        }

        public override string[] ExportSheetColumn(bool IsAuthenticated)
        {
            string[] columnList = { "YEAR","BUILD_TYPE_NAME","UNIVERSITY_TYPE_NAME", "UNIVERSITY_ID", "UNIVERSITY_NAME","ISCED_ID", "ISCED_NAME"
                        ,"D_5_COUNT","D_6_COUNT","D_7_COUNT","D_8_COUNT","D_9_COUNT","D_10_COUNT","D_11_COUNT","D_12_COUNT","D_13_COUNT"
                                          ,"D_14_COUNT","D_15_COUNT","D_16_COUNT","D_17_COUNT"
                                          //,"D_18_COUNT","D_19_COUNT","D_20_COUNT","D_21_COUNT","D_22_COUNT"
                                          //,"D_23_COUNT"
                                       };
            return columnList;
        }

        public override string ExportSheetFormName => string.Empty;

        public override bool IsReportAuditOperator => true;

        public override IEnumerable<StatForeignTeacherViewModel> FilterExecuting(string Parameter, bool IsAudit)
        {
            if (IsAudit)
                AddCondition(x => x.ACTIVE.Equals("N"));
            else
                AddCondition(x => x.ACTIVE.Equals("Y"));
            if (!string.IsNullOrEmpty(Parameter))
            {
                StatForeignTeacherParameterRequest parameters = ParameterTranslate.Deserialize<StatForeignTeacherParameterRequest>(Parameter);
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
                if (parameters.IscedId != null && parameters.IscedId.Length > 0 && parameters.IscedId != "N")
                    AddCondition(x => x.ISCED_ID.StartsWith(parameters.IscedId));
                if (!string.IsNullOrEmpty(parameters.DepartmentName))
                {
                    AddCondition(x => x.ISCED_NAME.Contains(parameters.DepartmentName));
                    /// 模糊比對，待修正，需計算字符編輯距離，才能得出最正確結果
                    //List<string> strArray = new List<string>();
                    //IEnumerator stringArray = departmentName.GetEnumerator();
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
            }
            _FilterResult = _FilterResult.OrderBy(x => x.YEAR).ThenBy(x => x.SEMESTER).ThenBy(x => x.UNIVERSITY_ID)
                            .ThenBy(x => x.ISCED_ID).ThenBy(x => x.ISCED_NAME);
            return _FilterResult;
        }

        public StatCardModel BuildSampleData(IEnumerable<StatForeignTeacherViewModel> source, string objectId)
        {
            var sumList = source
                .GroupBy(x => new { x.YEAR, x.UNIVERSITY_KEY })
                .Select(m => new OpenDataSampleData { Year = m.Key.YEAR, ObjectId = m.Key.UNIVERSITY_KEY, Total = m.Sum(x => x.D_5_COUNT) })
                .ToList().OrderBy(p => p.Total);
            StatForeignTeacherCardModel card = new StatForeignTeacherCardModel(sumList, objectId);
            card.ReportName = "外籍專任教師數";
            card.UnitOfMeasurement = "人";
            card.AddSampleData(sumList, objectId, "教師數", "人");
            return card;
        }
    }
}