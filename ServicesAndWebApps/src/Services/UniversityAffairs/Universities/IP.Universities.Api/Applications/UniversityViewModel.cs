using IP.Universities.Domain.Entities;

namespace IP.Universities.Api.Applications
{
    public class UniversityViewModel
    {
        public int RowId { get; }

        public Category Category { get; }

        public EducationSystem EducationSystem { get; }

        public string Id { get; }

        public string ChtName { get; }

        public string EngName { get; }

        public UniversityState State { get; }

        public UniversityViewModel(int rowId, Category category
        , EducationSystem educationSystem, string id, string chtName
        , string engName, UniversityState state)
        {
            this.RowId = rowId;
            this.Category = category;
            this.EducationSystem = educationSystem;
            this.Id = id;
            this.ChtName = chtName;
            this.EngName = engName;
            this.State = state;

        }
    }
}