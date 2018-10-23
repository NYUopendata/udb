using System.Collections.Generic;
using System.Data;
using System.Web.Mvc;

namespace IP_Web.Models
{
    public class BaseBag
    {
        private string _strRowFilter = string.Empty;
        private string _StrSql = string.Empty;
        private string _strDisplayMember = string.Empty;
        private string _strValueMember = string.Empty;
        private string _Startmsg = string.Empty;
        public Dictionary<string, string> dictionaryList;

        private ConnDB connObj;

        public BaseBag()
        {
            Initial();
        }

        public BaseBag(string Sql, string RowFilter, string ValueMember, string DisplayMember)
        {
            Initial();
            this._StrSql = Sql;
            this._strRowFilter = RowFilter;
            this._strValueMember = ValueMember;
            this._strDisplayMember = DisplayMember;
        }

        public BaseBag(string Sql, string RowFilter, string ValueMember, string DisplayMember, string Startmsg)
        {
            Initial();
            this._StrSql = Sql;
            this._strRowFilter = RowFilter;
            this._strValueMember = ValueMember;
            this._strDisplayMember = DisplayMember;
            this._Startmsg = Startmsg;
        }

        public void Initial()
        {
            connObj = new ConnDB();
            dictionaryList = new Dictionary<string, string>();
        }

        public string strRowFilter
        {
            get { return _strRowFilter; }
            set { this._strRowFilter = value; }
        }

        public string DisPlayMember
        {
            get { return _strDisplayMember; }
            set { this._strDisplayMember = value; }
        }

        public string ValueMember
        {
            get { return _strValueMember; }
            set { this._strValueMember = value; }
        }

        public string strSql
        {
            get { return _StrSql; }
            set { this._StrSql = value; }
        }

        public SelectList FecthListItem()
        {
            return new SelectList(dictionaryList, "Key", "Value");
        }

        public virtual void Bind()
        {
            DataTable dt = connObj.GetDataReader(strSql, "");
            if (dt.Rows.Count > 0)
            {
                if (!string.IsNullOrEmpty(_Startmsg))
                    dictionaryList.Add("", _Startmsg);
                foreach (DataRow Dr in dt.Rows)
                {
                    if (dictionaryList.ContainsKey(Dr[_strValueMember].ToString()))
                        continue;
                    dictionaryList.Add(Dr[_strValueMember].ToString(), Dr[_strDisplayMember].ToString());
                }
            }
            else
            {
                dictionaryList.Clear();
            }
        }
    }
}