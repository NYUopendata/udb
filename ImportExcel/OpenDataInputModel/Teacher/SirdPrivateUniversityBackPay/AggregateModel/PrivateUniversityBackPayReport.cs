using ImportExcel.OpenDataInputModel.Shared;
using ImportExcel.OpenDataInputModel.Teacher.SirdPrivateUniversityBackPay.Entity;
using ImportExcel.Report;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ImportExcel.OpenDataInputModel.Teacher.SirdPrivateUniversityBackPay.AggregateModel
{
    public class PrivateUniversityBackPayReport : AbstractReport<PrivateUniversityBackPay>
    {
        internal PrivateUniversityBackPayReport(string dataSource, string trxDate) : base(dataSource, trxDate)
        {
        }

        public static PrivateUniversityBackPayReport CreateNew(string dataSource, string trxDate)
          => new PrivateUniversityBackPayReport(dataSource, trxDate);
    }
}
