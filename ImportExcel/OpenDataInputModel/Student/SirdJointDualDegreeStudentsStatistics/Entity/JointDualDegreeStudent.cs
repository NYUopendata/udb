using ImportExcel.OpenDataInputModel.Shared;
using ImportExcel.OpenDataInputModel.Student.Shared;
using ImportExcel.OpenDataInputModel.Student.SirdJointDualDegreeStudentsStatistics.Entity;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ImportExcel.OpenDataInputModel.Student.SirdJointDualDegreeStudentsStatistics
{
    public class JointDualDegreeStudent:ValueObject
    {
        public Period Period { get; private set; }
        public UniversityInfo University { get; private set; }
        public string College { get; private set; }
        public AcademicDepartment Department { get; private set; }
        public EduSystem EduSystem { get; private set; }
        public Nation Nation { get; private set; }
        public CooperationUnit CooperationUnit {get;private set;}
        public AcademicDegree Degree { get; private set; }
        public IEnumerable<StudeyDetail> Details => _details.AsReadOnly();
        private List<StudeyDetail> _details;
        public JointDualDegreeStudent()
        {
            _details = new List<StudeyDetail>();
        }

        public static JointDualDegreeStudent CreateNew() => new JointDualDegreeStudent();

        public JointDualDegreeStudent SetPeriod(Period period)
        {
            Period = period;
            return this;
        }

        public JointDualDegreeStudent SetUniversity(UniversityInfo university)
        {
            University = university;
            return this;
        }

        public JointDualDegreeStudent SetCollege(string name)
        {
            College = name;
            return this;
        }

        public JointDualDegreeStudent SetDepartment(AcademicDepartment department)
        {
            Department = department;
            return this;
        }

        public JointDualDegreeStudent SetEduSystem(EduSystem eduSystem)
        {
            EduSystem = eduSystem;
            return this;
        }

        public JointDualDegreeStudent SetNation(Nation nation)
        {
            Nation = nation;
            return this;
        }

        public JointDualDegreeStudent SetCooperationUnit(CooperationUnit unit)
        {
            CooperationUnit = unit;
            return this;
        }

        public JointDualDegreeStudent SetDegree(AcademicDegree degree)
        {
            Degree = degree;
            return this;
        }

        public JointDualDegreeStudent AddStudyDetail(string name, int native, int opposite, int nativeEarned, int oppositeEarned)
        {
            _details.Add(StudeyDetail.FromValue(name, native, opposite, nativeEarned, oppositeEarned));
            return this;
        }

        public override IEnumerable<object> GetAtomicValues()
        {
            throw new NotImplementedException();
        }
    }


}
