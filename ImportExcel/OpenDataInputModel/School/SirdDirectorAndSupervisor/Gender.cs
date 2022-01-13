using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ImportExcel.OpenDataInputModel.School.SirdDirectorAndSupervisor
{
    public class Gender
    {
        public string Id { get; private set; }
        public string Value { get; private set; }

        internal Gender(string value)
        {
            switch (value)
            {
                case "男":
                    Id = "Male";
                    break;

                case "女":
                    Id = "Female";
                    break;
                default:
                    Id = value;
                    break;
            }
            Value = value;
        }

        public static Gender FromValue(string value) => new Gender(value);
        public static implicit operator string(Gender gender) => gender.Id;
    }
}
