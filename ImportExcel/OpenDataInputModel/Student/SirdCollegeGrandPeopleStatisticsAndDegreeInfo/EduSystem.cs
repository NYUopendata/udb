using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ImportExcel.OpenDataInputModel.Student.SirdCollegeGrandPeopleStatisticsAndDegreeInfo
{
    public class EduSystem
    {
        public string Id { get; private set; }
        public string  Name { get;private  set; }
        private string _key;

        protected EduSystem() { }
        internal EduSystem(string id,string name,string key)
        {
            Id = id;
            Name = name;
            _key = key;
        }

        public static EduSystem NoEduSystem() => new EduSystem();

        public static EduSystem FromId(string systemId)
        {
            var info= Public.GetEduSystemById(systemId);
            if (info == null) return NoEduSystem();
            return new EduSystem(info.Id,info.Name,info.Key);
        }

        public static EduSystem FromName(string name)
        {
            var info = Public.GetEduSystemByName(name);
            if (info == null) return NoEduSystem();
            return new EduSystem(info.Id, info.Name, info.Key);
        }

        public static implicit operator string (EduSystem system)=>system._key;
    }
}
