using Infrastructure.Helper.Validation;
using System;
using System.Collections.Generic;
using System.Data.Entity.Core.Common.CommandTrees.ExpressionBuilder;
using System.Linq;
using System.Security.Cryptography.X509Certificates;
using System.Text;
using System.Threading.Tasks;
using System.Web.Mvc;

namespace IP_Web.Domain.Research.Entity.SirdIndustryCooperativeResearchProject
{
    public class IndustryCooperativeResearchProjectReport
    {
        public IReadOnlyCollection<IndustryCooperativeResearchProject> DataList => _dataList.AsReadOnly();
        private List<IndustryCooperativeResearchProject> _dataList { get; set; }

        public IReadOnlyCollection<ValidationResult> ErrorList => _errorList;

        private List<ValidationResult> _errorList { get; set; }

        public IndustryCooperativeResearchProjectReport()
        {
            _dataList = new List<IndustryCooperativeResearchProject>();
        }

        public void AddDataRow(IndustryCooperativeResearchProject data)
        {
            var negativeNumberData = data.ResearchProjects.Where(x => x.Dollar < 0).ToList();
            if(negativeNumberData.Count>0)
            {
                foreach(var errorData in negativeNumberData)
                {
                    //export error message
                }
            }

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
