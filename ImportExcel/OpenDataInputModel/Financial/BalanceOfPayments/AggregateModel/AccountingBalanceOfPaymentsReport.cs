using ImportExcel.Kernal.Error;
using ImportExcel.OpenDataInputModel.Financial.BalanceOfPayments.Entity;
using ImportExcel.OpenDataInputModel.Shared;
using ImportExcel.OpenDataInputModel.Student.SirdStudentIntershipInstitution.Entity;
using ImportExcel.Report;
using Infrastructure.Helper.Domain.Interface;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ImportExcel.OpenDataInputModel.Financial.BalanceOfPayments.AggregateModel
{
    public sealed class AccountingBalanceOfPaymentsReport : AbstractReport<AccountingBalanceOfPaymentRows>
    {
        public AccountingBalanceOfPaymentsReport(string dataSource, string trxDate) : base(dataSource, trxDate)
        {
        }

        public void CreateNewRow(int index, AccountingBalanceOfPayments entity)
        {
            AddDataRow(new AccountingBalanceOfPaymentRows(index, entity));
        }
    }
}