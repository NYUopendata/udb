namespace IP.Universities.Api.ViewModels
{
    public class UniversityViewModel
    {
        public int RowId { get; }

        public string Category { get; }

        public string EducationSystem { get; }

        public string Id { get; }

        public string ChtName { get; }

        public string EngName { get; }

        public string State { get; }

        public UniversityViewModel(int rowId, string category
        , string educationSystem, string id, string chtName
        , string engName, string state)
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