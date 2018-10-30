using IP_Web.Damain.Helper.Domain.Interface;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace IP_Web.Damain.Entities.Ulist
{
    public class UniversityProfile : IAggregateRoot
    {
        public string RootId => throw new NotImplementedException();

        public string Period { get; set; }

        public string UniversityKey { get; set; }

        //public string UniversityType { get; set; }

        //public string BuildType { get; set; }

        //public string StatUniverstityID { get; set; }

        public string ExternalUniversityID { get; set; }

        public string ChtUniversityName { get; set; }

        public string EngUniversityName { get; set; }

        public string WebAddress { get; set; }

        public string Introduction { get; set; }

        private readonly List<UniversityArea> _Areas = new List<UniversityArea>();

        public IReadOnlyCollection<UniversityArea> Area => _Areas.AsReadOnly();

        private readonly List<UniversityHistory> _Histories = new List<UniversityHistory>();

        public IReadOnlyCollection<UniversityHistory> Histories => _Histories.AsReadOnly();

        private List<Organize> _Unit = new List<Organize>();

        public List<Organize> Unit => _Unit;

        public void AddArea(UniversityArea area)
        {
            if (!_Areas.Any(i => i.AreaName.Equals(area.AreaName)))
            {
                _Areas.Add(area);
                return;
            }
            //var existingItem = Items.FirstOrDefault(i => i.CatalogItemId == catalogItemId);
            //existingItem.Quantity += quantity;
        }

        public void AddHistory(UniversityHistory history)
        {
            if (!_Histories.Any(i => i.MileStone.Equals(history.MileStone)))
            {
                _Histories.Add(history);
                return;
            }
        }
    }
}