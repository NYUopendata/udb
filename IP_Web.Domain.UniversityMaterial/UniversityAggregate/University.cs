using IP_Web.Domain.Entities.Ulist;
using IP_Web.Domain.Helper.Domain.Interface;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace IP_Web.Domain.UniversityMaterial
{
    public class University : IAggregateRoot
    {
        public string RootId => throw new NotImplementedException();

        /// <summary>
        /// 學校識別碼
        /// </summary>
        public string UniversityKey { get; set; }

        public int UniversitySerialKey { get; set; }

        public string BuildType { get; set; }

        public string UniversityType { get; set; }

        public string UniversityGroupKey { get; set; }

        public string StatUniverstityId { get; set; }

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

        public string UniversityState { get; set; }

        public string UniversityVersion { get; set; }

        private readonly List<UniversityAddress> _Areas = new List<UniversityAddress>();

        public IReadOnlyCollection<UniversityAddress> Area => _Areas.AsReadOnly();

        private readonly List<UniversityHistory> _Histories = new List<UniversityHistory>();

        public IReadOnlyCollection<UniversityHistory> Histories => _Histories.AsReadOnly();

        private readonly List<Organize> _Unit = new List<Organize>();

        public List<Organize> Unit => _Unit;

        public void AddArea(UniversityAddress area)
        {
            if (!_Areas.Any(i => i.AreaName.Equals(area.AreaName)))
            {
                _Areas.Add(area);
                return;
            }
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