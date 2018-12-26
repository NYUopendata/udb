using IP_Web.ReportBase.Interface;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace IP_Web.ReportBase.DataRequest
{
    public class FormDataRequest : IFormDataRequest
    {
        public FormDataRequest()
        {
            _ValueList = new Dictionary<string, object>();
        }

        private string _PrimaryKey;
        private string _MasterPrimaryKey;
        private string _DetialPrimaryKey;
        private int _PageNumber;
        private int _PageSize;
        private string _FilterParameters;

        private Dictionary<string, object> _ValueList;

        public string PrimaryKey
        {
            get
            {
                return _PrimaryKey;
            }
            set
            {
                _PrimaryKey = value;
            }
        }

        public string MasterPrimaryKey
        {
            get
            {
                return _MasterPrimaryKey;
            }
            set
            {
                _MasterPrimaryKey = value;
            }
        }

        public string DetialPrimaryKey
        {
            get
            {
                return _DetialPrimaryKey;
            }
            set
            {
                _DetialPrimaryKey = value;
            }
        }

        public int PageNumber
        {
            get
            {
                return _PageNumber;
            }
            set
            {
                _PageNumber = value;
            }
        }

        public int PageSize
        {
            get
            {
                return _PageSize;
            }
            set
            {
                _PageSize = value;
            }
        }

        public Dictionary<string, object> ValueList
        {
            get
            {
                return _ValueList;
            }
            set
            {
                _ValueList = value;
            }
        }

        public string FilterParameters
        {
            get
            {
                return _FilterParameters;
            }
            set
            {
                _FilterParameters = value;
            }
        }
    }

    public abstract class ParameterRequest
    {
        /// <summary>
        /// 頁數
        /// </summary>
        public int PageSize { get; set; }

        /// <summary>
        /// 頁碼
        /// </summary>
        public int PageNumber { get; set; }

        /// <summary>
        /// 匯出格式
        /// </summary>
        public string ExportType { get; set; }

        /// <summary>
        /// 檢核狀態
        /// </summary>
        public string AuditStatus { get; set; }
    }
}