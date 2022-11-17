using ImportExcel.OpenDataInputModel.Shared;
using ImportExcel.OpenDataInputModel.Shared.Command;
using ImportExcel.OpenDataInputModel.Shared.Flag;
using ImportExcel.OpenDataInputModel.Teacher.SirdPaymentOfAcademicResearchAndBackPay.Entity;
using ImportExcel.Queries;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ImportExcel.OpenDataInputModel.Teacher.SirdPaymentOfAcademicResearchAndBackPay.Commands
{
    public class CreatePaymentOfAcademicResearchAndBackPayCommand
    {
        [Header("學年度")]
        public string Year { get; set; }
        [Header("學校代碼")]
        public string UniversityId { get; set; }
        [Header("是否調整")]
        public string Adjustment { get; set; }
        [Header("支給數額調整情形")]
        public string Payment { get; set; }
        [Header("經教師協議同意調整")]
        public string Agreement { get; set; }
        [Header("是否積欠專任教師薪資情形")]
        public string BackPay { get; set; }
    }

    public class CreatePaymentOfAcademicResearchAndBackPayCommandHandler
   : IEventHandler<CreatePaymentOfAcademicResearchAndBackPayCommand, PaymentOfAcademicResearchAndBackPay>
    {
        private IUniversityQueryService _university;
        public CreatePaymentOfAcademicResearchAndBackPayCommandHandler(
            IUniversityQueryService university)
        {
            _university = university;
        }
        public PaymentOfAcademicResearchAndBackPay Handle(CreatePaymentOfAcademicResearchAndBackPayCommand request)
        {
            var entity = PaymentOfAcademicResearchAndBackPay.CreateNew(
                  AcademicYear.FromValue(request.Year)
                , UniversityInfo.FromString(request.UniversityId, _university)
                ,request.Adjustment
                ,request.Payment
                ,request.Agreement
                ,request.BackPay
                );
            return entity;

        }
    }
}
