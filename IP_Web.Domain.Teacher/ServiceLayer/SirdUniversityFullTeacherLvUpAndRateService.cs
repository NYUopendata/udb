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
    public class SirdUniversityFullTeacherLvUpAndRateService : ReadOnlyReportService<SirdUniversityFullTeacherLvUpAndRateViewModel, OPENDATA_T_SIRD_UNIVERSITY_FULL_TEACHER_LVUP_AND_RATE_REPORT_VIEW>, ISirdUniversityFullTeacherLvUpAndRateService
    {
        public SirdUniversityFullTeacherLvUpAndRateService(
            ISirdUniversityFullTeacherLvUpAndRate sirdUniversityFullTeacherLvUpAndRate
            , SirdUniversityFullTeacherLvUpAndRateDefinitionCollection sirdUniversityFullTeacherLvUpAndRateDefinitionCollection
            ) : base(sirdUniversityFullTeacherLvUpAndRate, sirdUniversityFullTeacherLvUpAndRateDefinitionCollection)
        {
        }

        public override string[] ExportSheetHeader(string FormName, bool IsAuthenticated)
        {
            return new
            string[] {FormName,"學年度", "設立別", "學校類別","學校統計處代碼", "學校名稱"
                        ,"是否為教育部全部授權自審學校", "專任教師升等方式", "專任教師申請升等之人數(A)"
                        , "專任教師通過升等之各職級人數-升等教授人數(B)"
                        , "專任教師通過升等之各職級人數-升等副教授人數(C)"
                        , "專任教師通過升等之各職級人數-升等助理教授人數(D)"
                        , "專任教師通過升等之各職級人數-小計((E)=B+C+D)"
                        , "專任教師通過升等比率(%)(F)=(E/A)*100%"
                };
        }

        public override string[] ExportSheetColumn(bool IsAuthenticated)
        {
            string[] columnList = { "YEAR","BUILD_TYPE_NAME","UNIVERSITY_TYPE_NAME", "UNIVERSITY_ID", "UNIVERSITY_NAME"
						//,"ISCED_ID", "ISCED_NAME"
                        ,"D_5_COUNT","D_6_COUNT","D_7_COUNT"
                        ,"D_8_COUNT","D_9_COUNT","D_10_COUNT"
                        ,"D_11_COUNT","D_12_COUNT"
                                       };
            return columnList;
        }

        public override string ExportSheetFormName => string.Empty;

        public override bool IsReportAuditOperator => true;

        public override IEnumerable<SirdUniversityFullTeacherLvUpAndRateViewModel> FilterExecuting(string Parameter, bool IsAudit)
        {
            if (IsAudit)
                AddCondition(x => x.ACTIVE.Equals("N"));
            else
                AddCondition(x => x.ACTIVE.Equals("Y"));
            if (!string.IsNullOrEmpty(Parameter))
            {
                SirdUniversityFullTeacherLvUpAndRateParameterRequest parameters = ParameterTranslate.Deserialize<SirdUniversityFullTeacherLvUpAndRateParameterRequest>(Parameter);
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
                if (parameters.PromotionType != null && parameters.PromotionType.Length > 0)
                    AddCondition(x => parameters.PromotionType.Contains(x.PROMOTION_TYPE_ID));
                //if (parameters.IscedId != null && parameters.IscedId.Length > 0 && parameters.IscedId != "N")
                //    AddCondition(x => x.ISCED_ID.StartsWith(parameters.IscedId));
                //if (!string.IsNullOrEmpty(parameters.DepartmentName))
                //{
                //    AddCondition(x => x.ISCED_NAME.Contains(parameters.DepartmentName));
                //    /// 模糊比對，待修正，需計算字符編輯距離，才能得出最正確結果
                //    //List<string> strArray = new List<string>();
                //    //IEnumerator stringArray = departmentName.GetEnumerator();
                //    //while (stringArray.MoveNext())
                //    //{
                //    //    //政{ 1,1}|\n | 資{ 1,1}|\n | 管{ 1,1}|\n
                //    //    string strregexmatch = "{1,1}|\n";
                //    //    strArray.Add(string.Format("{0}{1}", stringArray.Current.ToString(), strregexmatch));
                //    //}
                //    //string regexparameter = string.Join("|", strArray.ToArray());
                //    //var rx = new Regex(regexparameter, RegexOptions.IgnoreCase);

                //    //var deviceIds = FilterDate.Select(x => x.D_4_COUNT).AsEnumerable();
                //    //var matchingIds = deviceIds.Where(name => rx.IsMatch(name)).ToList();
                //    //FilterDate = FilterDate.Where(x => matchingIds.Contains(x.D_4_COUNT));
                //}
            }
            _FilterResult = _FilterResult.OrderBy(x => x.YEAR).ThenBy(x => x.UNIVERSITY_ID);
            return _FilterResult;
        }

        public StatCardModel BuildSampleData(IEnumerable<SirdUniversityFullTeacherLvUpAndRateViewModel> source, string objectId)
        {
            var sumList = source
            .GroupBy(x => new { x.YEAR, x.UNIVERSITY_KEY })
            .SelectMany(m => new List<OpenDataSampleData>()
            {
                new OpenDataSampleData{ Year = m.Key.YEAR, ObjectId = m.Key.UNIVERSITY_KEY, ItemType = "Application",Total=m.Sum(x => x.D_7_COUNT) },
                new OpenDataSampleData{ Year = m.Key.YEAR, ObjectId = m.Key.UNIVERSITY_KEY, ItemType = "Permit",Total=m.Sum(x => x.D_11_COUNT) },
            }).ToList();

            SirdUniversityFullTeacherLvUpAndRateCardModel card = new SirdUniversityFullTeacherLvUpAndRateCardModel(sumList, objectId);
            card.ReportName = "專任教師升等通過人數";
            //card.UnitOfMeasurement = "人";
            //card.AddSampleData(sumList.Where(x => x.ItemType.Equals("Application")), objectId, "申請人數", "人");
            //card.AddSampleData(sumList.Where(x => x.ItemType.Equals("Permit")), objectId, "通過人數", "人");
            return card;
        }
    }
}