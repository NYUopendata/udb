using ImportExcel.OpenDataInputModel.Shared;
using ImportExcel.Report;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ImportExcel.OpenDataInputModel.Student.SirdStudentIntershipInstitution.Entity
{
    public sealed class StudentInternshipInstitution : ReportRow
    {
        public string Id => $"{Year.Value}-S21-{University.Id}-{Department.ISCED}-{Department.Name.GetHashCode()}-{System.Id}-{Industry.GetHashCode()}";
        public int SerialNumber { get; }
        public AcademicYear Year { get; }
        public UniversityInfo University { get; }
        public AcademicDepartment Department { get; }
        public EduSystem System { get; }
        public string Industry { get; }
        public Count NumberOfInstitution { get; }
        private List<StudentInternshipEquity> _internshipEquities;
        public IEnumerable<StudentInternshipEquity> InternshipEquities => _internshipEquities.AsReadOnly();
        private StudentInternshipInstitution(AcademicYear year, UniversityInfo university, AcademicDepartment department, EduSystem system, string industry, Count numberOfInstitution)
        {
            SerialNumber = 1;
            Year = year;
            University = university;
            Department = department;
            System = system;
            Industry = industry;
            NumberOfInstitution = numberOfInstitution;
            _internshipEquities = new List<StudentInternshipEquity>();
        }

        public static StudentInternshipInstitution CreateNew(AcademicYear year, UniversityInfo university, AcademicDepartment department, EduSystem system, string industry, string numberOfInstitution)
            => new StudentInternshipInstitution(year, university, department, system, industry,Count.FromString(numberOfInstitution));

        public void AddEquities(string header ,string value)
        {
            _internshipEquities.Add(StudentInternshipEquity.FromString(header, value));
        }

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
