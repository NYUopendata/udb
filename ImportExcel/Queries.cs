using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ImportExcel
{
    public class UniversityInfoReadModel
    {
        public string BuildType { get; private set; }
        public string UniversityType { get; private set; }

        public string UniversityKey { get; private set; }
        public string UniversityId { get; private set; }
        public string UniversityName { get; private set; }

        public bool Old { get; private set; }

        public UniversityInfoReadModel(string buildType,string universityType,string key,string id,string name,string isOld)
        {
            BuildType = buildType;
            UniversityType = universityType;
            UniversityKey = key;
            UniversityId = id;
            UniversityName = name;
            Old = isOld == "Y";
        }
    }

    public class EduSystemInfo
    {
        public string Key { get; private set; }
        public string Id { get; private set; }
        public string Name { get; private set; }

        public EduSystemInfo(string key,string id,string name)
        {
            Key = key;
            Id = id;
            Name = name;
        }
    }
}
