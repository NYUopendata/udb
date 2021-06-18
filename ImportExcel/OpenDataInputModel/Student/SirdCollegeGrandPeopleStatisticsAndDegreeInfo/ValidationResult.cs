using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ImportExcel.OpenDataInputModel.Student.SirdCollegeGrandPeopleStatisticsAndDegreeInfo
{
    public class ValidationResult
    {
        public string Name { get; private set; }

        public string Message { get; private set; }

        internal ValidationResult(string name, string message)
        {
            Name = name;
            Message = message;
        }

        public static ValidationResult CreateNew(string name, string message)
            => new ValidationResult(name, message);
    }
}
