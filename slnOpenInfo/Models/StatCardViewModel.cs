using Infrastructure.Helper.PageParameter;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace OpenData.Models
{
    public class StatCardViewModel
    {
        public string CurrentCardType;
        public bool IsPublic;
        public List<StatCard> CardList;
        public TourParameterRequest Parameter;
    }

    public enum StatReportType
    {
        Student, Teacher, Research, School, Finance
    }

    public class StatCard
    {
        public string Section { get; private set; }
        public string ReportType { get; private set; }
        public string ReportName { get; private set; }
        public string BuildType { get; private set; }
        public IEnumerable<string> StatCardType { get; private set; }

        public StatCard(string section, string buildType, string reportType,string reportName,string[] statCatdType)
        {
            Section = section;
            BuildType = buildType;
            ReportType = reportType;
            ReportName = reportName;
            StatCardType = statCatdType;
        }
    }
}