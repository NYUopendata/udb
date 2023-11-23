using System.Collections.Generic;
using System.Security.Policy;

namespace ImportExcel.OpenDataInputModel.School
{
    public struct AddOpenDataWebSiteListCommand
    {
        public string DataSource { get; }
        public string Year { get; }
        public string UniversityId { get; }
        public string UniversityName { get; }
        public string UniversityKey { get; }
        public string OpenDataUrl { get; }
        public string ProcurementUrl { get; }
        public string Curriculum { get; }

        public AddOpenDataWebSiteListCommand(
            string dataSource,
            string year,
            string universityId,
            string universityName,
            string universityKey,
            string openDataUrl,
            string procurementUrl,
            string curriculum)
        {
            DataSource = dataSource;
            Year = year;
            UniversityId = universityId;
            UniversityName = universityName;
            UniversityKey = universityKey;
            OpenDataUrl = openDataUrl;
            ProcurementUrl = procurementUrl;
            Curriculum = curriculum;
        }
    }

    public struct AddOpenDataWebSiteListErrorCommand
    {
        public string DataSource { get; }
        public string Year { get; }
        public string UniversityId { get; }
        public string UniversityName { get; }
        public string UniversityKey { get; }
        public string OpenDataUrl { get; }
        public string ProcurementUrl { get; }
        public string Curriculum { get; }
        public string ErrorMessages { get; }

        public AddOpenDataWebSiteListErrorCommand(
            string dataSource,
            string year,
            string universityId,
            string universityName,
            string universityKey,
            string openDataUrl,
            string procurementUrl,
            string curriculumUrl,
            string errorMessages
            )
        {
            DataSource = dataSource;
            Year = year;
            UniversityId = universityId;
            UniversityName = universityName;
            UniversityKey = universityKey;
            OpenDataUrl = openDataUrl;
            ProcurementUrl = procurementUrl;
            Curriculum = curriculumUrl;
            ErrorMessages = errorMessages;
        }
    }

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

        public static SirdOpenDataWebSiteList CreateNew(
            string dataSource,
            string year,
            string universityId,
            string universityName,
            string universityKey,
            string openDataUrl,
            string procurementUrl,
            string curriculum)
        {
            return new SirdOpenDataWebSiteList()
            {
                DataSource = dataSource,
                Year = year,
                UniversityId = universityId,
                UniversityName = universityName,
                UniversityKey = universityKey,
                WebSiteList = new List<WebSite>()
                {
                    new WebSite()
                    {
                        Category = "IR",
                        WebAddress = openDataUrl
                    }, new WebSite()
                    {
                        Category = "PURCHASE",
                        WebAddress = procurementUrl
                    }, new WebSite()
                    {
                        Category = "COURSE",
                        WebAddress = curriculum
                    }
                }
            };
        }
    }

    public class WebSite
    {
        public string Category { get; set; }

        public string WebAddress { get; set; }
    }
}