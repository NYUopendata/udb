using ImportExcel.OpenDataInputModel.Shared;
using ImportExcel.OpenDataInputModel.Shared.Command;
using ImportExcel.OpenDataInputModel.Shared.Flag;
using ImportExcel.OpenDataInputModel.Teacher.SirdPaymentOfAcademicResearch.Entity;
using ImportExcel.Queries;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ImportExcel.OpenDataInputModel.Teacher.SirdPaymentOfAcademicResearch.Commands
{
    public class CreatePaymentOfAcademicResearchCommand
    {
        [Header("學年度")]
        public string Year { get; set; }
        [Header("學期")]
        public string Semester { get; set; }
        [Header("學校代碼")]
        public string UniversityId { get; set; }
        [Header("是否調整")]
        public string Adjustment { get; set; }
        [Header("支給數額調整情形")]
        public string Payment { get; set; }
        [Header("經教師協議同意調整")]
        public string Agreement { get; set; }
    }

    public class CreatePaymentOfAcademicResearchCommandHandler
   : IEventHandler<CreatePaymentOfAcademicResearchCommand, PaymentOfAcademicResearch>
    {
        private IUniversityQueryService _university;
        private IPeriodQueryService _period;
        public CreatePaymentOfAcademicResearchCommandHandler(
            IUniversityQueryService university, IPeriodQueryService period)
        {
            _university = university;
            _period = period;
        }
        public PaymentOfAcademicResearch Handle(CreatePaymentOfAcademicResearchCommand request)
        {
            var entity = PaymentOfAcademicResearch.CreateNew(
                  Period.FromString(request.Year,request.Semester, _period)
                , UniversityInfo.FromString(request.UniversityId, _university)
                ,request.Adjustment
                ,request.Payment
                ,request.Agreement);
            return entity;

        }
    }
}
