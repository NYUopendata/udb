using ImportExcel.OpenDataInputModel.Research.SirdSpinOutAndCooperative.Entity;
using ImportExcel.OpenDataInputModel.Shared;
using ImportExcel.Report;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ImportExcel.OpenDataInputModel.Teacher.SirdPaymentOfAcademicResearch.Entity
{
    public class PaymentOfAcademicResearch : ReportRow
    {
        public int SerialNumber { get; }
        public Period Period { get; }
        public UniversityInfo University { get; }
        public YesOrNo Adjustment { get; }
        public string Payment { get; }
        public string Agreement { get; }

        internal PaymentOfAcademicResearch()
        {

        }

        internal PaymentOfAcademicResearch(Period period, UniversityInfo university, string adjustment,string payment,string agreement) 
        {
            SerialNumber = 1;
            Period = period;
            University = university;
            Adjustment = YesOrNo.FromString(adjustment);
            switch(payment)
            {
                case "調高":
                    Payment = "h";
                    break;
                case "調低":
                    Payment = "l";
                    break;
                default:
                    Payment = "-";
                    break;
            }
            switch (agreement)
            {
                case "全部同意":
                    Agreement = "all";
                    break;
                case "部分同意":
                    Agreement = "part";
                    break;
                case "部分完成":
                    Agreement = "part";
                    break;
                case "全部不同意":
                    Agreement = "denied";
                    break;
                case "全部完成":
                    Agreement = "finished";
                    break;
                default:
                    Agreement = "-";
                    break;
            }
        }

        public static PaymentOfAcademicResearch CreateNew( Period period, UniversityInfo university, string adjustment, string payment, string agreement)
               => new PaymentOfAcademicResearch(period, university, adjustment, payment, agreement);

        public override void Validate()
        {
            throw new NotImplementedException();
        }

        public override IEnumerable<object> GetAtomicValues()
        {
            throw new NotImplementedException();
        }
    }
}
