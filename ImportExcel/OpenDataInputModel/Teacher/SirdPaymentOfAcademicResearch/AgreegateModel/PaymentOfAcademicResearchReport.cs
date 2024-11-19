using ImportExcel.OpenDataInputModel.Shared;
using ImportExcel.OpenDataInputModel.Teacher.SirdPaymentOfAcademicResearch.Entity;
using ImportExcel.Report;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ImportExcel.OpenDataInputModel.Teacher.SirdPaymentOfAcademicResearch.AgreegateModel
{
    public class PaymentOfAcademicResearchReport : AbstractReport<PaymentOfAcademicResearch>
    {
        internal PaymentOfAcademicResearchReport(string dataSource, string trxDate) : base(dataSource, trxDate)
        {
        }

        public static PaymentOfAcademicResearchReport CreateNew(string dataSource, string trxDate)
             => new PaymentOfAcademicResearchReport(dataSource, trxDate);
    }
}
