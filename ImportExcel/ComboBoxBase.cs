using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Windows.Forms;
using System.Data;

namespace ImportExcel
{
    public class ComboBoxBase
    {
        private string strRowFilter = "";
        private ListControl lcListControl;
        private StringBuilder strbSql = new StringBuilder();
        private string strDisplayMember = "";
        private string strValueMember = "";
        private string Startmsg = string.Empty;
        private int intIndex;
        protected string strPlus = DBParameterChar.PlusChar;
        private bool allowRebinding = false;
        private bool addStart;
        int bindType = -1;

        /// <summary>
        /// 取得或設定SQL查詢語句
        /// </summary>
        public string RowFilter
        {
            get
            {
                return strRowFilter;
            }
            set
            {
                strRowFilter = value;
            }
        }

        /// <summary>
        /// 取得或設定控件名稱
        /// </summary>
        public ListControl ListControl
        {
            get
            {
                return lcListControl;
            }
            set
            {
                lcListControl = value;
            }
        }


        /// <summary>
        /// 取得或設定SQL字串
        /// </summary>
        public StringBuilder StringBuilder
        {
            get
            {
                return strbSql;
            }
            set
            {
                strbSql = value;
            }
        }

        /// <summary>
        /// 取得或設定控件綁定的實際值
        /// </summary>
        public string ValueMember
        {
            get
            {
                return strValueMember;
            }
            set
            {
                strValueMember = value;
            }
        }

        /// <summary>
        /// 取得或設定控件綁定的顯示值
        /// </summary>
        public string DisplayMember
        {
            get
            {
                return this.strDisplayMember;
            }
            set
            {
                this.strDisplayMember = value;
            }
        }

        /// <summary>
        /// 取得或設定索引在控件中的初始值
        /// </summary>
        public int SelectIndex
        {
            get
            {
                return this.intIndex;
            }
            set
            {
                this.intIndex = value;
            }
        }

        /// <summary>
        /// 取得或設定當控制項被啟用時，是否重新產生 DataSource
        /// </summary>
        public bool AllowRebinding
        {
            get { return allowRebinding; }
            set { allowRebinding = value; }
        }

        /// <summary>
        /// 對控件綁定資料
        /// </summary>
        /// <param name="strRowFilter">SQL查詢語句</param>
        /// <param name="lcListControl">控件名稱</param>
        /// <param name="strDisplayMember">控件綁定的顯示值</param>
        /// <param name="strValueMember">控件綁定的實際值</param>
        /// <param name="index">索引在控件中的初始值</param>
        /// <param name="addStart">是否在第一行加上「*」</param>
        public virtual void Binding(string strRowFilter, ListControl lcListControl, string strDisplayMember, string strValueMember, int index, bool addStart)
        {
            bindType = 0;

            try
            {
                this.SetValue(strRowFilter, lcListControl, strDisplayMember, strValueMember, index);
                this.Binding(addStart);
            }
            catch (Exception ex)
            {
                throw new ArgumentException(ex.Message);
            }
        }

        /// <summary>
        /// 對控件綁定資料
        /// </summary>
        /// <param name="strRowFilter">SQL查詢語句</param>
        /// <param name="lcListControl">控件名稱</param>
        /// <param name="strDisplayMember">控件綁定的顯示值</param>
        /// <param name="strValueMember">控件綁定的實際值</param>
        /// <param name="index">索引在控件中的初始值</param>
        public virtual void Binding(string strRowFilter, ListControl lcListControl, string strDisplayMember, string strValueMember, int index)
        {
            bindType = 1;

            try
            {
                this.SetValue(strRowFilter, lcListControl, strDisplayMember, strValueMember, index);
                this.Binding(false);
            }
            catch (Exception ex)
            {
                throw new ArgumentException(ex.Message);
            }
        }

        /// <summary>
        /// 對控件綁定資料
        /// </summary>
        /// <param name="strRowFilter">SQL查詢語句</param>
        /// <param name="lcListControl">控件名稱</param>
        /// <param name="strDisplayMember">控件綁定的顯示值</param>
        /// <param name="strValueMember">控件綁定的實際值</param>
        /// <param name="index">索引在控件中的初始值</param>
        public virtual void Binding(string strRowFilter, ListControl lcListControl, string strDisplayMember, string strValueMember, int index, string Startmsg)
        {
            bindType = 1;

            try
            {
                this.SetValue(strRowFilter, lcListControl, strDisplayMember, strValueMember, index, Startmsg);
                this.Binding(false);
            }
            catch (Exception ex)
            {
                throw new ArgumentException(ex.Message);
            }
        }

        /// <summary>
        /// 對控件綁定資料
        /// </summary>
        public virtual void Binding(bool addStart)
        {
            bindType = 2;
            this.addStart = addStart;

            try
            {
                DataSet ds = Agent_Conn.ActiveucClient.GetDataSet(this.BuildSql().ToString(), "");

                if (addStart)
                {
                    DataRow dr = ds.Tables[0].NewRow();
                    foreach (DataColumn dc in ds.Tables[0].Columns)
                    {
                        if (dc.DataType == typeof(string))
                            dr[dc] = "*";
                    }

                    ds.Tables[0].Rows.InsertAt(dr, 0);
                }

                if (!string.IsNullOrEmpty(Startmsg))
                {
                    DataRow dr = ds.Tables[0].NewRow();
                    foreach (DataColumn dc in ds.Tables[0].Columns)
                    {
                        if (dc.DataType == typeof(string))
                            dr[dc] = Startmsg;
                    }

                    ds.Tables[0].Rows.InsertAt(dr, 0);
                }

                if (ds.Tables[0].Rows.Count > 0)
                {
                    this.ListControl.DisplayMember = this.DisplayMember;
                    this.ListControl.ValueMember = this.ValueMember;
                    this.ListControl.DataSource = ds.Tables[0];
                    this.ListControl.SelectedIndex = this.SelectIndex;
                }
                else
                {
                    this.ListControl.DataSource = null;
                    this.ListControl.SelectedIndex = -1;
                }
            }
            catch (Exception ex)
            {
                throw new ArgumentException(ex.Message);
            }
        }

        /// <summary>
        /// 對控件綁定資料
        /// </summary>
        public virtual void Binding()
        {
            bindType = 3;

            try
            {
                DataSet ds = Agent_Conn.ActiveucClient.GetDataSet(this.BuildSql().ToString(), "");

                if (ds.Tables[0].Rows.Count > 0)
                {
                    this.ListControl.DisplayMember = this.DisplayMember;
                    this.ListControl.ValueMember = this.ValueMember;
                    this.ListControl.DataSource = ds.Tables[0];
                    this.ListControl.SelectedIndex = this.SelectIndex;
                }
                else
                {
                    this.ListControl.DataSource = null;
                    this.ListControl.SelectedIndex = -1;
                }
            }
            catch (Exception ex)
            {
                throw new ArgumentException(ex.Message);
            }
        }

        /// <summary>
        /// 對控件綁定資料
        /// </summary>
        /// <param name="strRowFilter">SQL查詢語句</param>
        /// <param name="lcListControl">控件名稱</param>
        /// <param name="strDisplayMember">控件綁定的顯示值</param>
        /// <param name="strValueMember">控件綁定的實際值</param>
        /// <param name="addStart">是否在第一行加上「*」的資料列</param>
        public virtual void Binding(string strRowFilter, ListControl lcListControl, string strDisplayMember, string strValueMember, bool addStart)
        {
            bindType = 4;

            try
            {
                this.SetValue(strRowFilter, lcListControl, strDisplayMember, strValueMember);
                DataSet ds = Agent_Conn.ActiveucClient.GetDataSet(this.BuildSql().ToString(), "");

                if (addStart)
                {
                    DataRow dr = ds.Tables[0].NewRow();
                    foreach (DataColumn dc in ds.Tables[0].Columns)
                    {
                        if (dc.DataType == typeof(string))
                            dr[dc] = "*";
                    }

                    ds.Tables[0].Rows.InsertAt(dr, 0);
                }

                if (ds.Tables[0].Rows.Count > 0)
                {
                    this.ListControl.DataSource = ds.Tables[0];
                    this.ListControl.DisplayMember = this.DisplayMember;
                    this.ListControl.ValueMember = this.ValueMember;
                }
            }
            catch (Exception ex)
            {
                throw new ArgumentException(ex.Message);
            }
        }

        /// <summary>
        /// 對控件綁定資料
        /// </summary>
        /// <param name="strRowFilter">SQL查詢語句</param>
        /// <param name="lcListControl">控件名稱</param>
        /// <param name="strDisplayMember">控件綁定的顯示值</param>
        /// <param name="strValueMember">控件綁定的實際值</param>
        public virtual void Binding(string strRowFilter, ListControl lcListControl, string strDisplayMember, string strValueMember)
        {
            bindType = 5;

            try
            {
                this.SetValue(strRowFilter, lcListControl, strDisplayMember, strValueMember);
                DataSet ds = Agent_Conn.ActiveucClient.GetDataSet(this.BuildSql().ToString(), "");
                if (ds.Tables[0].Rows.Count > 0)
                {
                    this.ListControl.DataSource = ds.Tables[0];
                    this.ListControl.DisplayMember = this.DisplayMember;
                    this.ListControl.ValueMember = this.ValueMember;
                }
                else
                {
                    this.ListControl.DataSource = null;
                    this.ListControl.SelectedIndex = -1;
                }
            }
            catch (Exception ex)
            {
                throw new ArgumentException(ex.Message);
            }
        }

        /// <summary>
        /// 給各個參數賦值
        /// </summary>
        /// <param name="strRowFilter">SQL查詢語句</param>
        /// <param name="lcListControl">控件名稱</param>
        /// <param name="strDisplayMember">控件綁定的顯示值</param>
        /// <param name="strValueMember">控件綁定的實際值</param>
        /// <param name="index">索引在控件中的初始值</param>
        internal virtual void SetValue(string strRowFilter, ListControl lcListControl, string strDisplayMember, string strValueMember, int index)
        {
            lcListControl.Enter -= new EventHandler(lcListControl_Enter);
            this.RowFilter = strRowFilter;
            this.ListControl = lcListControl;
            this.DisplayMember = strDisplayMember;
            this.ValueMember = strValueMember;
            this.SelectIndex = index;
            lcListControl.Enter += new EventHandler(lcListControl_Enter);
        }

        internal virtual void SetValue(string strRowFilter, ListControl lcListControl, string strDisplayMember, string strValueMember, int index, string Startmsg)
        {
            lcListControl.Enter -= new EventHandler(lcListControl_Enter);
            this.RowFilter = strRowFilter;
            this.ListControl = lcListControl;
            this.DisplayMember = strDisplayMember;
            this.ValueMember = strValueMember;
            this.SelectIndex = index;
            this.Startmsg = Startmsg;
            lcListControl.Enter += new EventHandler(lcListControl_Enter);
        }

        void lcListControl_Enter(object sender, EventArgs e)
        {
            if (!allowRebinding)
                return;

            object selValue = lcListControl.SelectedValue;

            switch (bindType)
            {
                case 0:
                case 1:
                case 2:
                    Binding(addStart);
                    break;
                case 3:
                    Binding();
                    break;
                case 4:
                    Binding(strRowFilter, lcListControl, strDisplayMember, strValueMember, addStart);
                    break;
                case 5:
                    Binding(strRowFilter, lcListControl, strDisplayMember, strValueMember, intIndex);
                    break;
            }

            if (selValue != null)
                lcListControl.SelectedValue = selValue;
        }


        /// <summary>
        /// 給各個參數賦值
        /// </summary>
        /// <param name="strRowFilter">SQL查詢語句</param>
        /// <param name="lcListControl">控件名稱</param>
        /// <param name="strDisplayMember">控件綁定的顯示值</param>
        /// <param name="strValueMember">控件綁定的實際值</param>
        internal virtual void SetValue(string strRowFilter, ListControl lcListControl, string strDisplayMember, string strValueMember)
        {
            this.RowFilter = strRowFilter;
            this.ListControl = lcListControl;
            this.DisplayMember = strDisplayMember;
            this.ValueMember = strValueMember;
        }

        /// <summary>
        /// 構建查詢語句
        /// </summary>
        internal virtual StringBuilder BuildSql()
        {
            return this.StringBuilder;
        }

    }
}
