using ImportExcel.Kernal;
using ImportExcel.Kernal.Error;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ImportExcel.OpenDataInputModel.Shared
{
    public class Nation : ValueObject
    {
        public string  Id { get;  private set;  }
        public string Name { get; private set; }

        protected Nation() { }
        internal Nation(string id,string name)
        {
            Id = id;
            Name = name;
        }

        public static Nation NoNation() => new Nation();

        public static Nation FromString(string id, string name) => new Nation(id, name);

        public override IEnumerable<object> GetAtomicValues()
        {
            yield return Id;
            yield return Name;
        }

        public IEnumerable<IErrorResult> Validate()
        {
            var result = new List<IErrorResult>();
            if (string.IsNullOrEmpty(Id))
                result.Add(ErrorResult.Validation(nameof(Nation.Id), "國別代碼不可空白"));
            if (string.IsNullOrEmpty(Name))
                result.Add(ErrorResult.Validation(nameof(Nation.Name), "國別名稱不可空白"));
            return result;
        }
    }
}
