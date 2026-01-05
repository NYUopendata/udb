using ImportExcel.OpenDataInputModel.Financial.BalanceOfPayments.Entity;
using ImportExcel.OpenDataInputModel.School.StatTeacherCourseRatios.Commands;
using ImportExcel.OpenDataInputModel.School.StatTeacherCourseRatios.Entity;
using ImportExcel.OpenDataInputModel.Shared.Command;
using ImportExcel.OpenDataInputModel.Shared.Flag;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ImportExcel.OpenDataInputModel.Financial.BalanceOfPayments.Commands
{
    public class CreateAccountingBalanceOfPaymentsCommand
    {
        [Header("年度")]
        public int YEAR;

        [Header("識別碼")]
        public string BALANCE_PAYMENTS_KEY;

        [Header("修改次數")]
        public int BALANCE_PAYMENTS_SERIAL_KEY;

        [Header("總表識別碼")]
        public string YEAR_TYPE;

        [Header("資料來源")]
        public string DATA_SOURCE;

        [Header("學校代碼")]
        public string UNIVERSITY_ID;

        [Header("學校識別碼")]
        public string UNIVERSITY_KEY;

        [Header("各項收入")]
        public decimal INCOME;

        [Header("各項支出")]
        public decimal EXPENDITURE;

        [Header("本期餘絀")]
        public decimal SURPLUS_OR_DEFICIT;

        [Header("累積餘絀")]
        public decimal ACCUMULATED_PROFIT_AND_LOSS;
    }

    public class CreateTeacherTeachingRatioCommandHandler
     : IEventHandler<CreateAccountingBalanceOfPaymentsCommand, AccountingBalanceOfPayments>
    {
        public CreateTeacherTeachingRatioCommandHandler()
        {
            
        }

        public AccountingBalanceOfPayments Handle(CreateAccountingBalanceOfPaymentsCommand request)
        {
            throw new NotImplementedException();
        }
    }
}
