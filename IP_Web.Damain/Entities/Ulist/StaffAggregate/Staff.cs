using IP_Web.Damain.Helper.Domain.Interface;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace IP_Web.Damain.Entities.Ulist
{
    public class Staff : IAggregateRoot
    {
        public string RootId => throw new NotImplementedException();

        /// <summary>
        /// 員工代碼
        /// </summary>
        public string StaffId { get; set; }

        /// <summary>
        /// Teacher,Administrative
        /// </summary>
        public string StaffType { get; set; }

        /// <summary>
        /// 外部資料庫員工代碼
        /// </summary>
        public string ExternalStaffId { get; set; }

        /// <summary>
        /// 姓名
        /// </summary>
        public string Name { get; set; }

        /// <summary>
        /// 姓別
        /// </summary>
        public string Gender { get; set; }

        /// <summary>
        /// 聘書職級
        /// </summary>
        public string ContractRank { get; set; }

        /// <summary>
        /// 學術專長
        /// </summary>
        public string Expertisies { get; set; }

        /// <summary>
        /// 畢業學校
        /// </summary>
        public string EducationSchool { get; set; }

        /// <summary>
        /// 畢業學系
        /// </summary>
        public string EducationDepartment { get; set; }

        /// <summary>
        /// 畢業學位
        /// </summary>
        public string EducationDegree { get; set; }

        /// <summary>
        /// 任職狀態
        /// </summary>
        public string EmployedState { get; set; }

        /// <summary>
        /// 借調狀態
        /// </summary>
        public string TransferState { get; set; }

        private readonly List<ServicePosition> _ServicePosition = new List<ServicePosition>();

        /// <summary>
        /// 服務單位
        /// </summary>
        public List<ServicePosition> ServicePosition => _ServicePosition;

        public void AddServicePosition(ServicePosition position)
        {
            if (!_ServicePosition.Any(i => i.OrganId.Equals(position.OrganId)))
            {
                _ServicePosition.Add(position);
                return;
            }
        }
    }
}