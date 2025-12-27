using ImportExcel.Kernal;
using ImportExcel.OpenDataInputModel;
using System;
using System.Collections.Generic;

namespace ImportExcel.UlistInputModel
{
    public class HighestEducation : ValueObject
    {
        public string Organization { get; private set; }
        public string Department { get; private set; }
        public string Level { get; private set; }

        protected HighestEducation()
        {

        }

        internal HighestEducation(string university,string department,string level)
        {
            Organization = university;
            Department = department;
            Level = level;
        }

        public static HighestEducation FromString(string university, string department, string level) => new HighestEducation(university, department, level);

        public override IEnumerable<object> GetAtomicValues()
        {
            yield return Organization;
            yield return Department;
            yield return Level;
        }
    }
}