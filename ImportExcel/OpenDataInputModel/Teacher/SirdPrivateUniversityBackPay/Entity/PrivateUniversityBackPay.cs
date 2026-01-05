using ImportExcel.OpenDataInputModel.Shared;
using ImportExcel.Report;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ImportExcel.OpenDataInputModel.Teacher.SirdPrivateUniversityBackPay.Entity
{
    public class PrivateUniversityBackPay:ReportRow
    {
        public int SerialNumber { get; }
        public AcademicYear Year { get; }
        public UniversityInfo University { get; }
        public YesOrNo BackPay { get; }
        public string StartDate { get; }
        public string LastDate { get; }
        public string ImprovementDate { get; }
        public string Reason { get; }

        protected PrivateUniversityBackPay()
        {

        }

        internal PrivateUniversityBackPay(AcademicYear year, UniversityInfo university, YesOrNo backPay, string startDate, string lastDate, string improvementDate, string reason)
        {
            SerialNumber = 1;
            Year = year;
            University = university;
            BackPay = backPay;
            StartDate = startDate;
            LastDate = lastDate;
            ImprovementDate = improvementDate;
            Reason = reason;
        }

        public static PrivateUniversityBackPay CreateNew(AcademicYear year, UniversityInfo university, YesOrNo backPay, string startDate, string lastDate, string improvementDate, string reason)
            => new PrivateUniversityBackPay(year, university, backPay, startDate, lastDate, improvementDate, reason);

        public override IEnumerable<object> GetAtomicValues()
        {
            throw new NotImplementedException();
        }

        public override void Validate()
        {
            throw new NotImplementedException();
        }
    }
}
