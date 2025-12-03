using ImportExcel.Kernal;
using ImportExcel.Kernal.Error;
using ImportExcel.OpenDataInputModel.Shared;
using ImportExcel.Queries;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ImportExcel.OpenDataInputModel.Shared
{
    public class UniversityInfo : ValueObject
    {
        public string BuildType { get; private set; }
        public string EducationSystem { get; private set; }
        public string Id { get; private set; }
        public string Name { get; private set; }
        public string Key => _key;
        private string _key;
        public bool Old { get; private set; }
        public string State { get; private set; }

        protected UniversityInfo()
        { }

        internal UniversityInfo(string build, string type, string key, string id, string name, bool old, string state)
        {
            BuildType = build;
            EducationSystem = type;
            _key = key;
            Id = id;
            Name = name;
            Old = old;
            State = state;
        }

        public void UpdateName(string name) => Name = name;

        public static UniversityInfo FromString(string id, IUniversityQueryService universityQuery)
        {
            var info = universityQuery.Find(id.PadLeft(4, '0'), false);
            if (info == null)
            {
                return NoUniversity();
            }
            return new UniversityInfo(info.BuildType, info.EducationSystem, info.UniversityKey, info.UniversityId, info.UniversityName, info.IsOld, info.State);
        }

        // Allow passing the result of IUniversityQueryService.Find directly
        public static UniversityInfo FromString(UniversityViewModel info)
        {
            if (info == null)
            {
                return NoUniversity();
            }
            return new UniversityInfo(info.BuildType, info.EducationSystem, info.UniversityKey, info.UniversityId, info.UniversityName, info.IsOld, info.State);
        }

        public IEnumerable<IErrorResult> Validate()
        {
            var result = new List<IErrorResult>();
            if (string.IsNullOrEmpty(_key))
                result.Add(ErrorResult.Validation(nameof(UniversityInfo), "查無此學校基本資料"));
            if (Old)
                result.Add(ErrorResult.Validation(nameof(UniversityInfo), "學校代碼已不在最新名單中"));
            return result;
        }

        public static UniversityInfo NoUniversity() => new UniversityInfo();

        public override IEnumerable<object> GetAtomicValues()
        {
            yield return BuildType;
            yield return EducationSystem;
            yield return Id;
            yield return Name;
            yield return Key;
        }

        public static implicit operator string(UniversityInfo university) => university._key;
    }
}