using ImportExcel.OpenDataInputModel.Shared;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ImportExcel.OpenDataInputModel.Student.SirdContinuingEducationAndExchangeStudents.Entities
{
    public class AcademicUnit : ValueObject
    {
        public string College { get; private set; }

        public AcademicDepartment Department { get; private set; }

        protected AcademicUnit() { }

        internal AcademicUnit(string college,AcademicDepartment department)
        {
            College = college;
            Department = department;
        }

        public static AcademicUnit NoUnit() => new AcademicUnit();

        public static AcademicUnit FromString(string college, string isced, string name)
            => new AcademicUnit(college, AcademicDepartment.FromString(isced, name));

        public AcademicUnit UpdateCollege(string name)
        {
            College = name;
            return this;
        }

        public AcademicUnit UpdateDepartment(string id,string name="")
        {
            Department = AcademicDepartment.FromString(id, name);
            return this;
        }

        public IEnumerable<ValidationResult> Validate()
        {
            var errors = new List<ValidationResult>();
            if (string.IsNullOrEmpty(College))
                errors.Add(ValidationResult.CreateNew(nameof(College), "學院名稱為必填欄位"));
            if (Department == null)
                errors.Add(ValidationResult.CreateNew(nameof(College), "學系為必填欄位"));
            errors.AddRange(Department.Validate());
            return errors;
        }

        public override IEnumerable<object> GetAtomicValues()
        {
            yield return College;
            yield return Department.ISCED;
            yield return Department.Name;
        }
    }
}
