using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ImportExcel.OpenDataInputModel.Shared
{
    public class AcademicDepartment : ValueObject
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

        public IEnumerable<ValidationResult> Validate()
        {
            var errors = new List<ValidationResult>();
            if (string.IsNullOrEmpty(ISCED))
                errors.Add(ValidationResult.CreateNew(nameof(ISCED), "學系代碼不可空白"));
            if (string.IsNullOrEmpty(Name))
                errors.Add(ValidationResult.CreateNew(nameof(Name), "學系名稱不可空白"));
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
