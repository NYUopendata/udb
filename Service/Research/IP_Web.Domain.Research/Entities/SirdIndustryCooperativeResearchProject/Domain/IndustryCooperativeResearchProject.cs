using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace IP_Web.Domain.Research.Entities.SirdIndustryCooperativeResearchProject.Domain
{
    /// <summary>
    /// 學校承接各單位資助「產學合作」計畫經費
    /// </summary>
    public class IndustryCooperativeResearchProject
    {
        public string Year { get; }
        public string ResearchProjectKey { get; set; }
        public int ResearchProjectSerialKey { get; set; }

        public string DataSource { get; set; }

        public string UniversityId { get; }

        public string UniversityName { get; }

        public string UniversityKey { get; set; }

        public string RepresentativeUnit { get; private set; }

        public IReadOnlyCollection<ResearchProject> ResearchProjects => _researchProjects.AsReadOnly();
        private List<ResearchProject> _researchProjects { get; set; }
        public IndustryCooperativeResearchProject()
        {
            _researchProjects = new List<ResearchProject>();
        }

        public IndustryCooperativeResearchProject(string year, string universityId, string universityName,string unit, @ResearchProject researchProject=null) : this()
        {
            Year = year;
            UniversityId = universityId;
            UniversityName = universityName;
            RepresentativeUnit = unit;
            if (researchProject!=null)
                AddResearchProject(researchProject);
        }


        public IndustryCooperativeResearchProject(string year, string universityId,string universityName ,string fundCategroy,string dollar):this()
        {
            Year = year;
            UniversityId = universityId;
            UniversityName = universityName;
            AddResearchProject(CreateResearchProject(fundCategroy,dollar));
        }

        public void AddResearchProject(ResearchProject researchProject)
        {
            if (!_researchProjects.Any(x => x.FundCategroy == researchProject.FundCategroy))
            {
                _researchProjects.Add(researchProject);
            }
        }

        public static ResearchProject CreateResearchProject(string fundCategroy, string dollar)
        {
            decimal dollarAsDecimal = decimal.Parse(dollar, NumberStyles.AllowParentheses | NumberStyles.AllowThousands | NumberStyles.AllowDecimalPoint | NumberStyles.AllowLeadingSign);
            return new ResearchProject(fundCategroy, Math.Round(dollarAsDecimal, 0, MidpointRounding.AwayFromZero));
        }

    }
}
