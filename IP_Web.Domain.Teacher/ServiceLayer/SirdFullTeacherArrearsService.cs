using Infrastructure.Helper.PageParameter;
using IP_Web.DataAccess.Heip;
using IP_Web.Domain.Entities.StatCard;
using IP_Web.Domain.Entities.StatCard.Sample;
using IP_Web.Domain.Service.Report;
using IP_Web.Domain.Teacher.OpenData.Interface;
using IP_Web.Domain.Teacher.ServiceLayer.Interface;
using IP_Web.Domain.Teacher.ServiceLayer.PageParameter;
using IP_Web.Domain.Teacher.ServiceLayer.StatDefinition;
using IP_Web.Domain.Teacher.ServiceLayer.ToruCard;
using IP_Web.Domain.Teacher.ServiceLayer.ViewModel;
using IP_Web.Service.ReportBase.Interface;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace IP_Web.Domain.Teacher.ServiceLayer
{
    public class SirdFullTeacherArrearsService : ReadOnlyReportService<SirdFullTeacherArrearsViewModel, OPENDATA_T_SIRD_FULL_TEACHER_ARREARS_REPORT_VIEW>, ISirdFullTeacherArrearsService
    {
        private readonly IReportDisplayFormService _reportDisplayFormService;
        protected List<string> reportDisplayFormList = new List<string>();
        private bool isNextVersionField;

        public SirdFullTeacherArrearsService(
            ISirdFullTeacherArrears sirdFullTeacherArrears
             , IReportDisplayFormService reportDisplayFormService
            , SirdFullTeacherArrearsDefinitionCollection sirdFullTeacherArrearsDefinitionCollection
            ) : base(sirdFullTeacherArrears, sirdFullTeacherArrearsDefinitionCollection)
        {
        }

        public override bool IsReportAuditOperator => throw new NotImplementedException();

        public override string ExportSheetFormName => throw new NotImplementedException();

        public override string MoneyUnit => throw new NotImplementedException();

        public override string[] ExportSheetColumn(bool IsAuthenticated) => new string[] { "Year", "BuildTypeName", "UniversityTypeName", "UniversityName", "Reason", "Count" };

        public override string[] ExportSheetHeader(string FormName, bool IsAuthenticated) => new string[]{ FormName, "學年度", "設立別", "學校類別", "學校統計處代碼", "學校名稱" , "積欠原因","人數" };

        public override IEnumerable<SirdFullTeacherArrearsViewModel> FilterExecuting(string Parameter, bool IsAudit)
        {
            if (IsAudit)
                AddCondition(x => x.Active.Equals("N"));
            else
                AddCondition(x => x.Active.Equals("Y"));

            if (!string.IsNullOrEmpty(Parameter))
            {
                SirdFullTeacherArrearsParameterRequest parameters
                    = ParameterTranslate.Deserialize<SirdFullTeacherArrearsParameterRequest>(Parameter);
                if (parameters.Year != null && parameters.Year.Length > 0)
                    AddCondition(x => parameters.Year.Contains(x.Year.ToString()));
                if (parameters.BuildType != null && parameters.BuildType.Length > 0)
                    AddCondition(x => parameters.BuildType.Contains(x.BuildTypeId.ToUpper()));
                if (parameters.UniversityType != null && parameters.UniversityType.Length > 0)
                    AddCondition(x => parameters.UniversityType.Contains(x.UniversityTypeId));
                if (parameters.UniversityList != null && parameters.UniversityList.Length > 0)
                    AddCondition(x => parameters.UniversityList.Contains(x.UniversityKey));
                if (parameters.UniversityKey != null && parameters.UniversityKey.Length > 0)
                    AddCondition(x => x.UniversityKey.Equals(parameters.UniversityKey));
            }
            _FilterResult = _FilterResult.OrderBy(x => x.Year).ThenBy(x => x.UniversityId);
            return _FilterResult;
        }

        public StatCardModel BuildSampleData(IEnumerable<SirdFullTeacherArrearsViewModel> source, string objectId)
        {
            var sumList = source.GroupBy(x => new { x.Year, x.UniversityKey })
                .Select(m => new OpenDataSampleData
                {
                    Year = m.Key.Year,
                    ObjectId = m.Key.UniversityKey,
                    Total = 0
                }).ToList().OrderBy(p => p.Total);
            SirdFullTeacherArrearsCardModel card = new SirdFullTeacherArrearsCardModel(sumList, objectId);
            card.ReportName = " 私立學校積欠專任教師薪資";
            return card;
        }
    }
}
