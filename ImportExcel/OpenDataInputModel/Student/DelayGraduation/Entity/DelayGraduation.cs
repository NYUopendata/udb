using ImportExcel.OpenDataInputModel.Shared;
using ImportExcel.OpenDataInputModel.Student.DelayGraduation.Entity;
using ImportExcel.OpenDataInputModel.Student.Shared;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ImportExcel.OpenDataInputModel.Student.DelayGraduation
{
    public class DelayGraduation:ValueObject
    {
        public Period Period { get; set; }

        public UniversityInfo University { get; set; }

        public string College { get; set; }

        public AcademicDepartment Department { get; set; }

        public EduSystem EduSystem { get; set; }

        public Gender Gender { get; set; }

        public Identity Identity { get; set; }
        public string DelayTime { get; set; }

        public IEnumerable<DelayFactor> DelayFactors => _delayFactors.AsReadOnly();

        private List<DelayFactor> _delayFactors;

        internal DelayGraduation()
        {
            _delayFactors = new List<DelayFactor>();
        }

        public static DelayGraduation CreateNew() => new DelayGraduation();

        public DelayGraduation SetPeriod(Period period)
        { 
            Period = period;
            return this;
        }

        public DelayGraduation SetUniversity(UniversityInfo university)
        { 
            University = university;
            return this;
        }

        public DelayGraduation SetCollegeName(string name)
        {
            College = name;
            return this;
        }

        public DelayGraduation SetDepartment(AcademicDepartment department)
        {
            Department = department;
            return this;
        }

        public DelayGraduation SetEduSystem(EduSystem eduSystem)
        {
            EduSystem = eduSystem;
            return this;
        }

        public DelayGraduation SetGender(Gender gender)
        {
            Gender = gender;
            return this;
        }

        public DelayGraduation SetIdentity(string value)
        {
            Identity = Identity.FromValue(value);
            return this;
        }

        public DelayGraduation SetDelayTime(string delayTime)
        {
            DelayTime = delayTime;
            return this;
        }
        public DelayGraduation AddFactor(string factor, string count)
        {
            _delayFactors.Add(DelayFactor.FromValue(factor, int.Parse(count)));
            return this;
        }

        public override IEnumerable<object> GetAtomicValues()
        {
            yield return Period.Year;
            yield return Period.Semester;
            yield return University.Id;
            yield return University.Name;
            yield return College;
            yield return Department.ISCED;
            yield return Department.Name;
            yield return EduSystem.Id;
            yield return EduSystem.Name;
            yield return Gender.Value;
            yield return Identity.Value;
            yield return DelayTime;
            yield return DelayFactors.Where(x => x.Factor == "1").FirstOrDefault().Count;
            yield return DelayFactors.Where(x => x.Factor == "2").FirstOrDefault().Count;
            yield return DelayFactors.Where(x => x.Factor == "3").FirstOrDefault().Count;
            yield return DelayFactors.Where(x => x.Factor == "4").FirstOrDefault().Count;
            yield return DelayFactors.Where(x => x.Factor == "5").FirstOrDefault().Count;
            yield return DelayFactors.Where(x => x.Factor == "6").FirstOrDefault().Count;
            yield return DelayFactors.Where(x => x.Factor == "7").FirstOrDefault().Count;
            yield return DelayFactors.Where(x => x.Factor == "8").FirstOrDefault().Count;
            yield return DelayFactors.Where(x => x.Factor == "9").FirstOrDefault().Count;
            yield return DelayFactors.Where(x => x.Factor == "10").FirstOrDefault().Count;
        }
    }
}
