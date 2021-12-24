using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ImportExcel.UlistInputModel.Domain.AggregateModels
{
    public class UniversityList
    {
        public string Year { get; private  set; }
        public string State { get; private set; }
        public string Approved { get; private set; }
        public IEnumerable<Organization> Organizations => _organizations.AsReadOnly();
        private List<Organization> _organizations;

        protected UniversityList() { }

        internal UniversityList(string year)
        {
            (Year, State) = (year, "initial");
            _organizations = new List<Organization>();
        }

        public static UniversityList Create(string year) => new UniversityList(year);

        public void AddUniversity(string externalId, string statId, string chtName, string engName, string url, string history)
        {
            if (_organizations.Any(x => x.CUSTOMIEZ_UNIVERSITY_ID == externalId) == true)
                return;
            var university = Organization.CreateNew(externalId, chtName);
            university.Univerty_ID = statId;
            university.Eng_Univerty_Name = engName;
            university.WebAddress = url;
            university.Comment = history;
            _organizations.Add(university);

        }

        public Organization FindUniversity(string externalId)
            => _organizations.Where(x => x.CUSTOMIEZ_UNIVERSITY_ID == externalId).FirstOrDefault();
    }
}
