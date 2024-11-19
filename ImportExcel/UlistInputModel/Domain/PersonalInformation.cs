using ImportExcel.Kernal;
using ImportExcel.OpenDataInputModel;
using ImportExcel.OpenDataInputModel.Shared;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ImportExcel.UlistInputModel
{
    public class PersonalInformation : ValueObject
    {
        public string TeacherId { get; private set; }
        public string JobTitle { get; private set; }
        public string Name { get; private set; }
        public Gender Gender { get; private set; }

        public Expertise Expertise { get; private set; }

        protected PersonalInformation()
        {

        }

        internal PersonalInformation(string jobtitle, string name, string gender, string teacherId)
        {
            JobTitle = jobtitle;
            Name = name;
            Gender = Gender.FromValue(gender);
            TeacherId = string.IsNullOrEmpty(teacherId) ? Guid.NewGuid().ToString() : teacherId;
        }

        internal PersonalInformation(string jobtitle, string name, string gender, string teacherId,string expertise)
            :this(jobtitle, name, gender, teacherId)
        {
            Expertise = Expertise.FromString(expertise);
        }

        public static PersonalInformation FromString(string jobtitle, string name, string gender, string teacherId)
            => new PersonalInformation(jobtitle, name, gender, teacherId);

        public static PersonalInformation FromString(string jobtitle, string name, string gender, string teacherId, string expertise)
            => new PersonalInformation(jobtitle, name, gender, teacherId, expertise);

        public void UpdateExpertise(string expertise)
        {
            Expertise = Expertise.FromString(expertise);
        }

        public bool ErrorName()
            => Name.Contains("?") || Name.Contains("&#");

        public override IEnumerable<object> GetAtomicValues()
        {
            yield return TeacherId;
            yield return JobTitle;
            yield return Name;
            yield return Gender.Value;
        }
    }
}
