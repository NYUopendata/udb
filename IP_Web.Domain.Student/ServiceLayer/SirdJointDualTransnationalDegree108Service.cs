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
    public class SirdJointDualTransnationalDegree108Service : ReadOnlyReportService<SirdJointDualTransnationalDegree108ViewModel, OPENDATA_S_SIRD_JOINT_DUAL_TRANSNATIONAL_DEGREE_REPORT_VIEW>, ISirdJointDualTransnationalDegree108Service
    {
        public SirdJointDualTransnationalDegree108Service(
            ISirdJointDualTransnationalDegree108 sirdJointDualTransnationalDegree
        , SirdJointDualTransnationalDegree108DefinitionCollection sirdJointDualTransnationalDegreeDefinitionCollection
            ) : base(sirdJointDualTransnationalDegree, sirdJointDualTransnationalDegreeDefinitionCollection)
        {
        }

        public override string[] ExportSheetHeader(string FormName, bool IsAuthenticated)
        {
            return new string[]  {FormName
                    ,"學年度", "設立別", "學校類別","學校統計處代碼", "學校名稱"
                    ,"合作學校國家(地區)別"
                    , "合作學校國家(地區)區域別"
               ,"與國外及兩岸學校建立姊妹校數(109.02新增)"
                ,"建立跨國(境)學位合作(雙聯學制)學校數"
            ,"與國外及兩岸學校進行學術合作交流計畫之件數(109.02新增)"
            };
        }

        public override string[] ExportSheetColumn(bool IsAuthenticated)
        {
            string[] columnList = { "YEAR", "BUILD_TYPE_NAME", "UNIVERSITY_TYPE_NAME", "UNIVERSITY_ID", "UNIVERSITY_NAME"
                        ,"NATION_CHT_NAME"
                    , "AREA"                    
                    , "PartnerUiveristyCount"  
                    , "JointDualDegreeCount"  
                   , "AcademicExchangeCount"
                };
            return columnList;
        }

        public override string ExportSheetFormName => string.Empty;

        public override bool IsReportAuditOperator => true;

        public override IEnumerable<SirdJointDualTransnationalDegree108ViewModel> FilterExecuting(string Parameter, bool IsAudit)
        {
            if (IsAudit)
                AddCondition(x => x.ACTIVE.Equals("N"));
            else
                AddCondition(x => x.ACTIVE.Equals("Y"));
            if (!string.IsNullOrEmpty(Parameter))
            {
                SirdJointDualTransnationalDegreeParameterRequest parameters = ParameterTranslate.Deserialize<SirdJointDualTransnationalDegreeParameterRequest>(Parameter);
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
                if (parameters.AreaNation != null && parameters.AreaNation.Length > 0)
                    AddCondition(x => parameters.AreaNation.Contains(x.AREA_ID));
                //if (parameters.IscedId != null && parameters.IscedId.Length > 0 && parameters.IscedId != "N")
                //    AddCondition(x => x.ISCED_NAME.StartsWith(parameters.IscedId));
                //if (parameters.EduSystem != null && parameters.EduSystem.Length > 0)
                //    AddCondition(x => parameters.EduSystem.Contains(x.HEIP_SYSTEM_ID));
                ////if (!string.IsNullOrEmpty(parameters.DepartmentName))
                //{
                //    AddCondition(x => x.ISCED_NAME.Contains(parameters.DepartmentName));
                //    /// 模糊比對，待修正，需計算字符編輯距離，才能得出最正確結果
                //    //List<string> strArray = new List<string>();
                //    //IEnumerator stringArray = parameters.DepartmentName.GetEnumerator();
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
                //if (parameters.EduSystem != null && parameters.EduSystem.Length > 0)
                //    AddCondition(x => parameters.EduSystem.Contains(x.HEIP_SYSTEM_ID));
                //if (parameters.Gender != null && parameters.Gender.Length > 0)
                //    AddCondition(x => parameters.Gender.Contains(x.Gender_ID));
            }
            _FilterResult = _FilterResult.OrderBy(x => x.YEAR).ThenBy(x => x.UNIVERSITY_ID)
                    .ThenBy(x => x.AREA_ID).ThenBy(x => x.SORTING_CODE);
            return _FilterResult;
        }

        public StatCardModel BuildSampleData(IEnumerable<SirdJointDualTransnationalDegree108ViewModel> source, string objectId)
        {
            var sumList = source
                .GroupBy(x => new { x.YEAR, x.UNIVERSITY_KEY })
                .Select(m => new OpenDataSampleData { Year = m.Key.YEAR, ObjectId = m.Key.UNIVERSITY_KEY, Total = m.Sum(x => x.JointDualDegreeCount) })
                .ToList().OrderBy(p => p.Total);
            SirdJointDualTransnationalDegreeCardModel card = new SirdJointDualTransnationalDegreeCardModel(sumList, objectId);
            card.ReportName = "學校辦理國際合作與交流資料表";
            card.UnitOfMeasurement = "校";
            card.AddSampleData(sumList, objectId, "合作校數", "校");
            return card;
        }
    }
}