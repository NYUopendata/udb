using ImportExcel.OpenDataInputModel.Shared;
using ImportExcel.OpenDataInputModel.Student.Shared;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ImportExcel.OpenDataInputModel.Student.SirdStudySituation.Entity
{
    public enum SituationType
    {
        None,Interscholastic,Minor,DoubleMajor,Coures
    }
    public class StudySituation
    {
        public Period Period { get; private set; }
        public UniversityInfo University { get; private set; }
        public AcademicDepartment Department { get; private set; }
        public EduSystem EduSystem { get; private set; }
        public Gender Gender { get; private set; }
        public IEnumerable<Situation> Situations => _situations.AsReadOnly();
        private List<Situation> _situations;

        protected StudySituation()
        {
            _situations = new List<Situation>();
        }
        
        internal StudySituation(Period period
            ,UniversityInfo university
            ,AcademicDepartment department
            ,EduSystem eduSystem
            ,Gender gender
            ):this()
        {
            Period = period;
            University = university;
            Department = department;
            EduSystem = eduSystem;
            Gender = gender;
        }

        public static StudySituation CreateNew(Period period
            , UniversityInfo university
            , AcademicDepartment department
            , EduSystem eduSystem
            , Gender gender) => new StudySituation(period, university, department, eduSystem, gender);

        public void AddSituation(SituationType type,string count )
        {
            _situations.Add(Situation.CreateNew(type, int.Parse(count)));
        }
    }

    
}
