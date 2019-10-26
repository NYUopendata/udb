using Infrastructure.Helper.Validation;
using Infrastructure.Helper.Validation.Interface;
using IP_Web.Domain.Entities.Ulist.UniversityAggregate.Validations;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace IP_Web.Domain.UniversityMaterial
{
    /// <summary>
    /// ValueObject
    /// </summary>
    public class UniversityAddress : ISelfValidation
    {
        /// <summary>
        /// 統計處學校代碼
        /// </summary>
        public string UniversityKey { get; set; }

        /// <summary>
        /// 校區名稱
        /// </summary>
        public string AreaName { get; set; }

        /// <summary>
        /// 校區類別
        /// </summary>
        public string AreaType { get; set; }

        /// <summary>
        /// 縣市別
        /// </summary>
        public string CountyId { get; set; }

        /// <summary>
        /// 郵遞區號
        /// </summary>
        public string AddressNumber { get; set; }

        /// <summary>
        /// 地址
        /// </summary>
        public string Address { get; set; }

        /// <summary>
        /// 是否公函發送地
        /// </summary>
        public string PlaceOfDelivery { get; set; }

        /// <summary>
        /// 電話區碼
        /// </summary>
        public string AreaPhoneNumber { get; set; }

        /// <summary>
        /// 電話號碼
        /// </summary>
        public string Phone { get; set; }

        /// <summary>
        /// 分機
        /// </summary>
        public string PhoneExtension { get; set; }

        /// <summary>
        /// 傳真區碼
        /// </summary>
        public string AreaFaxNumber { get; set; }

        /// <summary>
        /// 傳真號碼
        /// </summary>
        public string Fax { get; set; }

        public ValidationResult ValidationResult { get; private set; }

        public bool IsValid
        {
            get
            {
                var fiscal = new UniversityAreaValidValidation();
                ValidationResult = fiscal.Valid(this);
                return ValidationResult.IsValid;
            }
        }
    }
}