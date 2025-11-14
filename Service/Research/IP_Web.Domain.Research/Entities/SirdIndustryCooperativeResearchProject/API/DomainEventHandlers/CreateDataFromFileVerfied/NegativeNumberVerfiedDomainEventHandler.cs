using Infrastructure.Helper.Validation;
using IP_Web.Domain.Research.Entities.SirdIndustryCooperativeResearchProject.Domain.Events;
using IP_Web.Domain.Research.Kernal;
using IP_Web.Domain.Research.Kernal.Kernal.Event;
using System;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;

namespace IP_Web.Domain.Research.Entities.SirdIndustryCooperativeResearchProject.API.DomainEventHandlers.CreateDataVerfied
{

    public class NegativeNumberVerfiedDomainEventHandler: INotificationHandler<NegativeNumberVerfiedDomainEvent>
    {
        public ValidationResult ErrorList => _errorList;

        private ValidationResult _errorList { get; set; }

        public NegativeNumberVerfiedDomainEventHandler()
        {

        }

        public async Task Handle(NegativeNumberVerfiedDomainEvent notification, CancellationToken cancellationToken)
        {
             await Task.Run(()=> {
                 var negativeNumberData = notification.ResearchProjects.Where(x => x.ResearchProjects.Any(project => project.Dollar < 0)).ToList();
                 _errorList = new ValidationResult();
                 if (negativeNumberData.Count > 0)
                 {
                     foreach (var errorData in negativeNumberData)
                     {
                         var errorProjects = errorData.ResearchProjects.Where(x => x.Dollar < 0);
                         foreach (var errorProject in errorProjects)
                         {
                             _errorList.Add($"學校代碼：{errorData.UniversityId},學校名稱：{errorData.UniversityName},資助單位與計畫類型：{errorProject.FundCategroy},金額：{errorProject.Dollar},錯誤原因：金額負數");
                         }
                     }
                 }
             });
        }
    }
}
