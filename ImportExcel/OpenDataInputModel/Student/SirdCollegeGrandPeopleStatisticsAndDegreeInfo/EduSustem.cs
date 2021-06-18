using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ImportExcel.OpenDataInputModel.Student.SirdCollegeGrandPeopleStatisticsAndDegreeInfo
{
    public class EduSustem
    {
        public string Id { get; private set; }
        public string  Name { get;private  set; }
        private string _key;

        protected EduSustem() { }
        internal EduSustem(string id,string name,string key)
        {
            Id = id;
            Name = name;
            _key = key;
        }

        public static EduSustem NoEduSystem() => new EduSustem();

        public static EduSustem FromId(string systemId)
        {
            var info= Public.GetEduSystembyId(systemId);
            if (info == null) return NoEduSystem();
            return new EduSustem(info.Id,info.Name,info.Key);
        }

        public static EduSustem FromName(string name)
        {
            var info = Public.GetEduSystembyName(name);
            if (info == null) return NoEduSystem();
            return new EduSustem(info.Id, info.Name, info.Key);
        }

        public static implicit operator string (EduSustem system)=>system._key;
    }
}
