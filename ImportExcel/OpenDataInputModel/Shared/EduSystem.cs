using ImportExcel.OpenDataInputModel.Shared;
using ImportExcel.Queries;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ImportExcel.OpenDataInputModel.Student.Shared
{
    public class EduSystem
    {
        public string Id { get; private set; }
        public string  Name { get;private  set; }
        public string Key { get; private set; }

        protected EduSystem() { }
        internal EduSystem(string id,string name,string key)
        {
            Id = id;
            Name = name;
            Key = key;
        }

        public static EduSystem NoEduSystem() => new EduSystem();

        public static EduSystem FromId(string systemId, IEduSystemQueryService eduSystemQuery)
        {
            var info= eduSystemQuery.FindById(systemId);
            if (info == null) return NoEduSystem();
            return new EduSystem(info.Id,info.Name,info.Key);
        }

        public static EduSystem FromName(string name, IEduSystemQueryService eduSystemQuery)
        {
            var info = eduSystemQuery.FindByName(name);
            if (info == null) return NoEduSystem();
            return new EduSystem(info.Id, info.Name, info.Key);
        }

        public IEnumerable<ValidationResult> Validate()
        {
            var result = new List<ValidationResult>();
            if (string.IsNullOrEmpty(Key))
                result.Add(ValidationResult.CreateNew(nameof(UniversityInfo), "查無此學制資料"));
            return result;
        }

        public static implicit operator string (EduSystem system)=>system.Key;
    }
}
