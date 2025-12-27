using ImportExcel.Kernal.Error;
using ImportExcel.OpenDataInputModel.Shared;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Text.RegularExpressions;
using System.Threading.Tasks;

namespace ImportExcel.OpenDataInputModel.Student.SirdCollegeGrandPeopleStatisticsAndDegreeInfo
{
    public class AcademicUnit
    {
        public string College { get; private set; }
        public string ISCED { get; private set; }
        public string Name { get; private set; }

        public string Group { get; private set; }

        protected AcademicUnit() { }
        protected AcademicUnit(string college, string isced, string name, string group)
        {
            College = college;
            ISCED = isced;
            Name = name;
            Group = group;
        }

        public static AcademicUnit NoUnit() => new AcademicUnit();

        public static AcademicUnit FromString(string college, string isced, string name, string group)
            => new AcademicUnit(college, isced, name, group);

        public AcademicUnit UpdateCollege(string college)
        {
            College = college;
            return this;
        }
        public AcademicUnit UpdateISCED(string isced)
        {
            ISCED = isced;
            return this;
        }

        public AcademicUnit UpdateName(string name)
        {
            Name = name;
            return this;
        }

        public AcademicUnit UpdateGroup(string group)
        {
            Group = group;
            return this;
        }

        public IEnumerable<IErrorResult> Validate()
        {
            var result = new List<IErrorResult>();
            string pattern = @"^[\dA-Za-z]+$";
            if (string.IsNullOrEmpty(Group) ==false&& Regex.IsMatch(Group, pattern))
                result.Add(ErrorResult.Validation(nameof(Group), "學籍分組含有其他字元"));
            return result;
        }

        public static implicit operator string(AcademicUnit unit)
            => $"{unit.College}-{unit.ISCED}-{unit.Name}-{unit.Group}";
    }

}
