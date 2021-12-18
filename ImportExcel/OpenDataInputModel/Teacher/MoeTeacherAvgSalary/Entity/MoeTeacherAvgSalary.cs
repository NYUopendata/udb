using ImportExcel.OpenDataInputModel.Shared;
using ImportExcel.OpenDataInputModel.Student.Shared;
using ImportExcel.OpenDataInputModel.Teacher.MoeTeacherAvgSalary.Entity;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ImportExcel.OpenDataInputModel.Teacher.MoeTeacherAvgSalary
{
    public class MoeTeacherAvgSalary:ValueObject
    {
        public string Year { get;}
        public UniversityInfo University { get; }
        public Appointment Appointment { get; }
        public TeacherType TeacherType { get; }
        public IEnumerable<AvgSalary> AvgSalaries => _avgSalaries;
        private List<AvgSalary> _avgSalaries;

        public MoeTeacherAvgSalary(string year,UniversityInfo university, Appointment appointment, TeacherType teacherType)
        {
            _avgSalaries = new List<AvgSalary>();
            Year = year;
            University = university;
            Appointment = appointment;
            TeacherType = teacherType;
        }

        public static MoeTeacherAvgSalary CreateNew(
            string year
            , UniversityInfo university
            , Appointment appointment
            , TeacherType teacherType) 
            => new MoeTeacherAvgSalary(year,university, appointment, teacherType);

        public MoeTeacherAvgSalary AddAvgSalary(AvgSalary salary)
        {
            _avgSalaries.Add(salary);
            return this;
        }

        public override IEnumerable<object> GetAtomicValues()
        {
            yield return Year;
            yield return University.Id;
            yield return University.Name;
            yield return Appointment.Value;
            yield return TeacherType.Value;
            yield return AvgSalaries;
        }
    }


}
