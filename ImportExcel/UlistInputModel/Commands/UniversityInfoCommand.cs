using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ImportExcel.UlistInputModel.Commands
{
    public class UniversityInfoCommand
    {
        public string Year { get;private  set; }
        public string BuildType { get; private set; }
        public string UniversityType { get; private set; }
        public string Id { get; private set; }
        public string ExternalId { get; private set; }
        public string Name { get; private set; }

        public string EnglishName { get; private set; }
        public string WebAddress { get; private set; }
        public string Hisotry { get; private set; }

        public UniversityInfoCommand()
        {

        }

        public UniversityInfoCommand(string year,string buildType,string universtiyType,string id,string externalId,
            string name,string englishName,string url,string history)
        {
            Year = year;
            BuildType = buildType;
            UniversityType = universtiyType;
            Id = id;
            ExternalId = externalId;
            Name = name;
            EnglishName = englishName;
            WebAddress = url;
            Hisotry = history;
        }
    }
}
