using ImportExcel.OpenDataInputModel.Research.SirdSpinOutAndCooperative.Entity;
using ImportExcel.OpenDataInputModel.Shared;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ImportExcel.OpenDataInputModel.Teacher.SirdPaymentOfAcademicResearchAndBackPay.Entity
{
    public class PaymentOfAcademicResearchAndBackPay : ReportRow
    {
        public Count SerialNumber { get; }
        public AcademicYear Year { get; }
        public UniversityInfo University { get; }
        public YesOrNo Adjustment { get; }
        public string Payment { get; }
        public string Agreement { get; }
        public YesOrNo BackPay { get; }

        internal PaymentOfAcademicResearchAndBackPay()
        {

        }

        internal PaymentOfAcademicResearchAndBackPay( AcademicYear year, UniversityInfo university, string adjustment,string payment,string agreement,string backpay) 
        {
            SerialNumber = 1;
            Year = year;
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
                case "全部不同意":
                    Agreement = "denied";
                    break;
                default:
                    Agreement = "-";
                    break;
            }
            BackPay = YesOrNo.FromString(backpay);
        }

        public static PaymentOfAcademicResearchAndBackPay CreateNew( AcademicYear year, UniversityInfo university, string adjustment, string payment, string agreement, string backpay)
               => new PaymentOfAcademicResearchAndBackPay(year, university, adjustment, payment, agreement, backpay);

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
