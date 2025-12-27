using ImportExcel.Kernal;
using ImportExcel.Kernal.Error;
using ImportExcel.OpenDataInputModel;
using ImportExcel.OpenDataInputModel.Shared;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ImportExcel.UlistInputModel.Domain
{
    public class University:ValueObject
    {
        public BuildType BuildType { get; private set; }

        public UniversityType UniversityType { get; private set; }
        public StatId StatId { get; private set; }

        public string ExternalId { get; private set; }

        public string ChtName { get; private set; }

        public string EngName { get; private set; }

        protected University() { }

        internal  University(BuildType buildType,UniversityType universityType,string id ,string externalId,string name)
        {
            BuildType = buildType;
            UniversityType = universityType;
            StatId = StatId.University(id);
            ExternalId = externalId;
            ChtName = name;
        }

        public static University NoUniversity() => new University();

        public static University FromString(string buildType,string universityType,string id,string externalId,string name)
        {
            switch(buildType)
            {
                case "Public":
                    buildType = "public";
                    break;

                case "Private":
                    buildType = "private";
                    break;

                case "國立":
                    buildType = "Public";
                    break;

                case "私立":
                    buildType ="Private";
                    break;
            }

            return new University(BuildType.FromString(buildType), UniversityType.FromString(universityType), id, externalId, name);
        }
        
        public IEnumerable<IErrorResult> Validate()
        {
            var errors = new List<IErrorResult>();
            if(StatId==null)
                errors.Add(ErrorResult.Validation(nameof(StatId), "統計處學校代碼不可空白"));
            errors.AddRange( StatId?.Validate());
            if (string.IsNullOrEmpty(ExternalId))
                errors.Add(ErrorResult.Validation(nameof(ExternalId), "校庫學校代碼不可空白"));
            if (string.IsNullOrEmpty(ChtName))
                errors.Add(ErrorResult.Validation(nameof(ChtName), "學校中文名稱不可空白"));
            return errors;
        }

        public override IEnumerable<object> GetAtomicValues()
        {
            yield return BuildType.Value;
            yield return UniversityType.Value;
            yield return StatId.Value;
            yield return ExternalId;
            yield return ChtName;
        }
    }
}
