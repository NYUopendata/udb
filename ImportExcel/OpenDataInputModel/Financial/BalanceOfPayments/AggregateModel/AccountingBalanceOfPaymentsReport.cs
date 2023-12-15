using ImportExcel.OpenDataInputModel.Financial.BalanceOfPayments.Entity;
using ImportExcel.OpenDataInputModel.Shared;
using ImportExcel.OpenDataInputModel.Student.SirdStudentIntershipInstitution.Entity;
using Infrastructure.Helper.Domain.Interface;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ImportExcel.OpenDataInputModel.Financial.BalanceOfPayments.AggregateModel
{
    public class AccountingBalanceOfPaymentsReport : AbstractReport<AccountingBalanceOfPayments>
    {
        public AccountingBalanceOfPaymentsReport(string dataSource, string trxDate) : base(dataSource, trxDate)
        {
        }
    }
}