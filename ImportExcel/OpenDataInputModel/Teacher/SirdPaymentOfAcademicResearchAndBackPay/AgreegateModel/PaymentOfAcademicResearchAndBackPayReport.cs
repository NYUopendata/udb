using ImportExcel.OpenDataInputModel.Shared;
using ImportExcel.OpenDataInputModel.Teacher.SirdPaymentOfAcademicResearchAndBackPay.Entity;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ImportExcel.OpenDataInputModel.Teacher.SirdPaymentOfAcademicResearchAndBackPay.AgreegateModel
{
    public class PaymentOfAcademicResearchAndBackPayReport : AbstractReport<PaymentOfAcademicResearchAndBackPay>
    {
        internal PaymentOfAcademicResearchAndBackPayReport(string dataSource, string trxDate) : base(dataSource, trxDate)
        {
        }

        public static PaymentOfAcademicResearchAndBackPayReport CreateNew(string dataSource, string trxDate)
             => new PaymentOfAcademicResearchAndBackPayReport(dataSource, trxDate);
    }
}
