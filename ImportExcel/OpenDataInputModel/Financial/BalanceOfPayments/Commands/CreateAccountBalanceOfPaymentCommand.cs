using ImportExcel.OpenDataInputModel.Financial.BalanceOfPayments.Entity;
using ImportExcel.OpenDataInputModel.Shared;
using ImportExcel.OpenDataInputModel.Shared.Command;
using ImportExcel.OpenDataInputModel.Shared.Flag;
using ImportExcel.Queries;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ImportExcel.OpenDataInputModel.Financial.BalanceOfPayments.Commands
{
    public class CreateAccountBalanceOfPaymentCommand:IEventRequest
    {
        [Header("學年度")]
        public string Year { get; set; }
        [Header("年度類別")]
        public string YearType { get; set; }
        [Header("學校代碼")]
        public string UniversityId { get; set; }
        [Header("學校名稱")]
        public string UniversityName { get; set; }
        [Header("各項收入")]
        public string Income { get; set; }
        [Header("各項支出")]
        public string Expenses { get; set; }
        [Header("本期餘絀")]
        public string CurrentPeriodSurplus { get; set; }
        [Header("累積餘絀")]
        public string AccumulatedSurplus { get; set; }
    }

    public class CreateAccountBalanceOfPaymentCommandHandler
        : IEventHandler<CreateAccountBalanceOfPaymentCommand, AccountingBalanceOfPaymentRows>
    {
        private IUniversityQueryService _university;
        public CreateAccountBalanceOfPaymentCommandHandler(IUniversityQueryService university)
        {
            _university = university;
        }
        public AccountingBalanceOfPaymentRows Handle(CreateAccountBalanceOfPaymentCommand request)
        {
            var university = UniversityInfo.FromString(request.UniversityId, _university);
            var data = AccountingBalanceOfPayments.CreateNew(
                               int.Parse(request.Year),
                               university,
                               request.Income, request.Expenses,
                             request.CurrentPeriodSurplus, request.AccumulatedSurplus);
            var row = new AccountingBalanceOfPaymentRows(0, data);
            return row;
        }
    }
}
