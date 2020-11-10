using Infrastructure.Helper.Validation;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace IP_Web.Domain.Research.Entity.SirdIndustryCooperativeResearchProject.DomainEventHandlers.CreateDataVerfied
{
    public class NegativeNumberVerfiedDomainEventHandler
    {
        public ValidationResult ErrorList => _errorList;

        private ValidationResult _errorList { get; set; }

        public NegativeNumberVerfiedDomainEventHandler(IEnumerable<IndustryCooperativeResearchProject> datas)
        {
            var negativeNumberData = datas.Where(x => x.ResearchProjects.Any(project=> project.Dollar < 0)).ToList();
            if (negativeNumberData.Count > 0)
            {
                foreach (var errorData in negativeNumberData)
                {
                    var errorProjects = errorData.ResearchProjects.Where(x => x.Dollar < 0);
                    foreach(var errorProject in errorProjects)
                    {
                        _errorList.Add($"學校代碼：{errorData.UniversityId},學校名稱：{errorData.UniversityName},資助單位與計畫類型：{errorProject.FundCategroy},金額：{errorProject.Dollar},錯誤原因：金額負數");
                    }
                }
            }
        }
    }
}
