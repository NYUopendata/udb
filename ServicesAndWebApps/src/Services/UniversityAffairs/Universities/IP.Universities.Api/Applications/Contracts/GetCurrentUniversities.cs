namespace IP.Universities.Api.Applications.Contracts
{
    public class GetCurrentUniversities
    {
        public string Category { get; set; }

        public string EducationSystem { get; set; }

        public GetCurrentUniversities(string category,string educationSystem)
        {
            Category = category;
            EducationSystem=educationSystem;
        }

    }
}