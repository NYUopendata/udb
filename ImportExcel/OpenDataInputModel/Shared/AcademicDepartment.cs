using ImportExcel.Kernal;
using ImportExcel.Kernal.Error;
using ImportExcel.Report;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ImportExcel.OpenDataInputModel.Shared
{
    public class AcademicDepartment : ValueObject, IValidate
    {
        public string ISCED { get; private set; }
        public string Name { get; private set; }
        protected AcademicDepartment() { }
        internal AcademicDepartment(string isced,string name)
        {
            ISCED = string.IsNullOrEmpty(isced) ? "N/A" : isced; ;
            Name = name;
        }

        public static AcademicDepartment NoDepartment() => new AcademicDepartment();
        public static AcademicDepartment FromString(string isced, string name) => new AcademicDepartment(isced, name);

        public void UpdateId(string id)
        {
            ISCED = id;
        }

        public IEnumerable<IErrorResult> Validate()
        {
            var errors = new List<IErrorResult>();
            if (string.IsNullOrEmpty(ISCED))
                errors.Add(ErrorResult.Validation(nameof(ISCED), "學系代碼不可空白"));
            if (string.IsNullOrEmpty(Name))
                errors.Add(ErrorResult.Validation(nameof(Name), "學系名稱不可空白"));
            return errors;
        }

        public void UpdateName(string name)
        {
            Name = name;
        }
        public override IEnumerable<object> GetAtomicValues()
        {
            yield return ISCED;
            yield return Name;
        }
    }
}
