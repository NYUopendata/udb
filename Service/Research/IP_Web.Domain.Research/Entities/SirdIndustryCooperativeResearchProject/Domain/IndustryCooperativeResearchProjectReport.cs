using Infrastructure.Helper.Validation;
using System;
using System.Collections.Generic;
using System.Data.Entity.Core.Common.CommandTrees.ExpressionBuilder;
using System.Linq;
using System.Security.Cryptography.X509Certificates;
using System.Text;
using System.Threading.Tasks;
using System.Web.Mvc;

namespace IP_Web.Domain.Research.Entities.SirdIndustryCooperativeResearchProject.Domain
{
    public class IndustryCooperativeResearchProjectReport
    {
        public IReadOnlyCollection<IndustryCooperativeResearchProject> DataList => _dataList.AsReadOnly();
        private List<IndustryCooperativeResearchProject> _dataList { get; set; }

        public IndustryCooperativeResearchProjectReport()
        {
            _dataList = new List<IndustryCooperativeResearchProject>();
        }

        public void AddDataRow(IndustryCooperativeResearchProject data)
        {
            if (!_dataList.Any(x=>x.Year==data.Year && x.UniversityId==data.UniversityId))
            {
                _dataList.Add(data);
            }
        }

        public void AddDataRowRange(IEnumerable<IndustryCooperativeResearchProject> datas)
        {
            _dataList.AddRange(datas);
        }
    }
}
