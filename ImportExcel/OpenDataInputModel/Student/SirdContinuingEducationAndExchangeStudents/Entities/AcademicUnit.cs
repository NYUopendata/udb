using ImportExcel.Kernal;
using ImportExcel.Kernal.Error;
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

        public IEnumerable<IErrorResult> Validate()
        {
            var errors = new List<IErrorResult>();
            if (string.IsNullOrEmpty(College))
                errors.Add(ErrorResult.Validation(nameof(College), "學院名稱為必填欄位"));
            if (Department == null)
                errors.Add(ErrorResult.Validation(nameof(College), "學系為必填欄位"));
            else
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
