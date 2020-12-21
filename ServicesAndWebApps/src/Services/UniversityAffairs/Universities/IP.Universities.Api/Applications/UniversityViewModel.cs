namespace IP.Universities.Api.Applications
{
    public class UniversityViewModel
    {
        public int RowId { get;}

        public string Category { get; }

        public string EducationSystem { get; }

        public string Id { get; }

        public string ChtName { get; }

        public string EngName { get; }

        public string State { get; }

        public UniversityViewModel(int rowId,string category,string educationSystem,string id,string chtName,string engName,string state)
        {
            RowId = rowId;
            Category = category;
            EducationSystem = educationSystem;
            Id = id;
            ChtName = chtName;
            EngName = engName;
            State = state;
        }
    }
}