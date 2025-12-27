using ImportExcel.Kernal.Error;
using ImportExcel.OpenDataInputModel.Shared;
using ImportExcel.Report;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ImportExcel.OpenDataInputModel.Teacher.SirdEmpoymentCounselor.Entity
{
    public class EmploymentCounselor:ReportRow
    {
        public Period Period { get; private set; }
        public UniversityInfo University { get; private set; }
        public EmploymentType Regular { get;private set; }
        public YesOrNo HaveLicense { get; private set; }
        public Count Counselist { get; private set; }
        public Count EmploymentCounselist { get; private set; }
        public int RowIndex => throw new NotImplementedException();
        public IEnumerable<IErrorResult> Errors => throw new NotImplementedException();

        protected EmploymentCounselor()
        {

        }

        internal EmploymentCounselor(Period period,UniversityInfo university,EmploymentType regular,YesOrNo haveLicense,Count counselist,Count employmentCounselist)
        {
            Period = period;
            University = university;
            Regular = regular;
            HaveLicense = haveLicense;
            Counselist = counselist;
            EmploymentCounselist = employmentCounselist;
        }

        public static EmploymentCounselor CreateNew(Period period, UniversityInfo university, EmploymentType regular, YesOrNo haveLicense, Count counselist, Count employmentCounselist)
            => new EmploymentCounselor(period, university, regular, haveLicense, counselist, employmentCounselist);

        public override IEnumerable<object> GetAtomicValues()
        {
            yield return Period.Year;
            yield return Period.Semester;
            yield return University.Id;
            yield return University.Name;
            yield return Regular.Value;
            yield return HaveLicense.Value;
            yield return Counselist.Value;
            yield return EmploymentCounselist.Value;
        }

        public override void Validate()
        {
            throw new NotImplementedException();
        }
    }
}
