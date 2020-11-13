using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace IP_Web.Domain.Research.Entities.SirdTeacherResearchSponsor.Domain
{
    /// <summary>
    /// 專任教師承接學術研究計畫成效統計表
    /// </summary>
    public class TeacherResearchSponsor
    {
        public string Year { get; private set; }
        public string ResearchSponsorKey { get; set; }
        public string ResearchSponsorSerialKey { get; set; }
        public string DataSource { get; set; }
        public string UniversityKey { get; set; }
        public string UniversityId { get; private set; }
        public string UniversityName { get; private set; }
        public string ISECEDId { get; private set; }
        public string DepartmentName { get; private set; }

        public string DirectorType { get; private set; }
        public string DirectorTypeId { get; private set; }

        public string ProjectName { get; private set; }

        public IReadOnlyCollection<Sponsor> Sponsors => _sponsors.AsReadOnly();

        private List<Sponsor> _sponsors { get; set; }

        public TeacherResearchSponsor()
        {
            _sponsors = new List<Sponsor>();
        }

        public TeacherResearchSponsor(string year,string universityId,string universityName
            ,string iscedId,string departmentName,string directorType,string projectName,Sponsor sponsor=null):this()
        {
            Year = year;
            UniversityId = universityId;
            UniversityName = universityName;
            ISECEDId = iscedId;
            DepartmentName = departmentName;
            DirectorType = directorType;
            DirectorTypeId = directorType switch
            {
                "專任教師" => "A",
                "其他專任教師" => "B",
                "行政人員" => "C",
                "學校" => "D",
                "研究人員" => "E",
                _ => directorType
            };
            ProjectName = projectName;
            if (sponsor != null)
                AddSponsor(sponsor);
        }

        public void AddSponsor(string name ,string value)
        {
            AddSponsor(CreateSponsor(name,value));
        }

        public void AddSponsor (Sponsor sponsor)
        {
            if (!_sponsors.Any(x => x.Name == sponsor.Name))
            {
                _sponsors.Add(sponsor);
            }
        }

        public static Sponsor CreateSponsor(string name,string value)
        {
            int.TryParse(value, out int parseValue);
            return new Sponsor(name, parseValue);
        }
    }
}
