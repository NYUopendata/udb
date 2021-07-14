using ImportExcel.Kernal;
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
        public StatId Id { get; private set; }

        public string ExternalId { get; private set; }

        public string Name { get; private set; }

        protected University() { }

        internal  University(BuildType buildType,UniversityType universityType,string id ,string externalId,string name)
        {
            BuildType = buildType;
            UniversityType = universityType;
            Id = StatId.University(id);
            ExternalId = externalId;
            Name = name;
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

            return new University(Enumeration.FromDisplayName<BuildType>(buildType), Enumeration.FromDisplayName<UniversityType>(universityType), id, externalId, name);
        }
        
        public IEnumerable<ValidationResult> Validate()
        {
            var errors = new List<ValidationResult>();
            if(Id==null)
                errors.Add(ValidationResult.CreateNew(nameof(Id), "統計處學校代碼不可空白"));
            errors.AddRange( Id?.Validate());
            if (string.IsNullOrEmpty(ExternalId))
                errors.Add(ValidationResult.CreateNew(nameof(ExternalId), "校庫學校代碼不可空白"));
            if (string.IsNullOrEmpty(Name))
                errors.Add(ValidationResult.CreateNew(nameof(Name), "學校中文名稱不可空白"));
            return errors;
        }

        public override IEnumerable<object> GetAtomicValues()
        {
            yield return BuildType.Name;
            yield return UniversityType.Name;
            yield return Id.Value;
            yield return ExternalId;
            yield return Name;
        }
    }
}
