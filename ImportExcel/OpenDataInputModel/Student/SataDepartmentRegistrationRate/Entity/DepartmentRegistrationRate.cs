using ImportExcel.Kernal.Error;
using ImportExcel.OpenDataInputModel.Shared;
using ImportExcel.Report;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ImportExcel.OpenDataInputModel.Student.SataDepartmentRegistrationRate.Entity
{
    public class DepartmentRegistrationRate:ReportRow
    {
        public Period Period { get; private set; }
        public UniversityInfo University { get; private set; }
        public AcademicDepartment Department { get; private set; }

        public StatEduSystem EduSystem { get; private set; }
        public Features Features { get; private set; }
        public Count AllowedStudent { get; private set; }
        public Count KeepQualification { get; private set; }

        public Count ForeignRegister { get; set; }
        public Count Register { get; private set; }
        public Percent RegisterPercent { get; private set; }

        public int RowIndex => throw new NotImplementedException();

        public IEnumerable<IErrorResult> Errors => throw new NotImplementedException();

        protected DepartmentRegistrationRate()
        {

        }

        internal DepartmentRegistrationRate(Period period
            , UniversityInfo university
            , AcademicDepartment department
            , StatEduSystem eduSystem
            , Features introduction
            , Count allowedStudent
            , Count keepQualification
            , Count foreignRegister
            , Count register
            , Percent registerPercent)
        {
            Period = period;
            University = university;
            Department = department;
            EduSystem = eduSystem;
            Features = introduction;
            AllowedStudent = allowedStudent;
            KeepQualification = keepQualification;
            ForeignRegister = foreignRegister;
            Register = register;
            RegisterPercent = registerPercent;
        }

        public static DepartmentRegistrationRate CreateNew(Period period
            , UniversityInfo university
            , AcademicDepartment department
            , StatEduSystem eduSystem
            , Features introduction
            , Count allowedStudent
            , Count keepQualification
            , Count foreignRegister
            , Count register
            , Percent registerPercent)
            => new DepartmentRegistrationRate(period
                , university
                , department
                , eduSystem
                , introduction
                , allowedStudent
                , keepQualification
                ,foreignRegister
                , register
                , registerPercent);

        public override IEnumerable<object> GetAtomicValues()
        {
            yield return Period.Year;
            yield return Period.Semester;
            yield return University.Id;
            yield return University.Name;
            yield return Department.ISCED;
            yield return Department.Name;
            yield return EduSystem.Dns;
            yield return EduSystem.Level;
            yield return Features.Comment;
            yield return Features.Url;
            yield return AllowedStudent;
            yield return KeepQualification;
            yield return Register;
            yield return RegisterPercent;
        }

        public override void Validate()
        {
            throw new NotImplementedException();
        }
    }
}
