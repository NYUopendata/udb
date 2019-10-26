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
        public string ReportType;
        public string ReportName;
        public string BuildType;
        public string[] StatCardType;
    }
}