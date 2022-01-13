using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ImportExcel.OpenDataInputModel.Student.SirdCollegeGrandPeopleStatisticsAndDegreeInfo
{
    public class EducationDegreeReadModel
    {
        public int Id { get;  private set; }

        public string ChineseName { get; private set; }

        public string EnglishName { get; private set; }

        public string EnglishShortName { get; private set; }

        public string CombineValue => $"{ChineseName}-{EnglishName.ToLowerInvariant()}-{EnglishShortName.ToLowerInvariant()}";

        public EducationDegreeReadModel(int id,string chtName,string engName,string engShortName)
        {
            Id = id;
            ChineseName = chtName;
            EnglishName = engName;
            EnglishShortName = engShortName;
        }
    }
}
