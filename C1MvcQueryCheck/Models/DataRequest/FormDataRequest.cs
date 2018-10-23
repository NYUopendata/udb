using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace C1MvcQueryCheck.Models.DataRequest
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
    }
}