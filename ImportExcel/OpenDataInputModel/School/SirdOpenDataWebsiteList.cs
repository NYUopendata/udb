using System.Collections.Generic;

namespace ImportExcel.OpenDataInputModel.School
{
    public class SirdOpenDataWebSiteList
    {
        public SirdOpenDataWebSiteList()
        {
            WebSiteList = new List<WebSite>();
        }

        public string DataSource { get; set; }

        public string Year { get; set; }

        public string Semester { get; set; }

        public string UniversityId { get; set; }

        public string UniversityName { get; set; }

        public string UniversityKey { get; set; }

        public List<WebSite> WebSiteList { get; set; }
    }

    public class WebSite
    {
        public string Category { get; set; }

        public string WebAddress { get; set; }
    }
}