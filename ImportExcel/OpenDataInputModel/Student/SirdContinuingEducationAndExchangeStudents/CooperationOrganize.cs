using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ImportExcel.OpenDataInputModel.Student.SirdContinuingEducationAndExchangeStudents
{
    public class CooperationOrganize : ValueObject
    {
        public string ChineseName { get; private set; }
        public string EnglishName { get; private set; }

        private string Name => $"{ChineseName}-{EnglishName}";

        protected CooperationOrganize()
        {

        }

        internal CooperationOrganize(string chtName,string engName)
        {
            ChineseName = chtName;
            EnglishName = engName;
        }

        public static CooperationOrganize NoOrganize() => new CooperationOrganize();

        public static CooperationOrganize FromString(string chtName,string engName="") => new CooperationOrganize(chtName,engName);

        public static implicit operator string (CooperationOrganize university)=>university.Name;

        public void UpdateChineseName(string name)
        {
            ChineseName = name;
        }

        public void UpdateEnglishName(string name)
        {
            EnglishName = name;
        }

        public override string ToString()=> Name;

        public override IEnumerable<object> GetAtomicValues()
        {
            yield return ChineseName;
            yield return EnglishName;
        }
    }
}
