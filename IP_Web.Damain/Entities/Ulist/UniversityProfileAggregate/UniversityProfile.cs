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

        /// <summary>
        /// 期數
        /// </summary>
        public string Period { get; set; }

        /// <summary>
        /// 學校識別碼
        /// </summary>
        public string UniversityKey { get; set; }

        //public string UniversityType { get; set; }

        //public string BuildType { get; set; }

        //public string StatUniverstityID { get; set; }
        /// <summary>
        /// 外部資料庫學校代碼
        /// </summary>
        public string ExternalUniversityId { get; set; }

        /// <summary>
        /// 中文學校名稱
        /// </summary>
        public string ChtUniversityName { get; set; }

        /// <summary>
        /// 英文學校名稱
        /// </summary>
        public string EngUniversityName { get; set; }

        /// <summary>
        /// 學校網址
        /// </summary>
        public string WebAddress { get; set; }

        /// <summary>
        /// 學校簡史
        /// </summary>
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

        public void AddOrganize(Organize organ)
        {
            if (!_Unit.Any(i => i.EntityId.Equals(organ.EntityId)))
            {
                _Unit.Add(organ);
                return;
            }
        }
    }
}