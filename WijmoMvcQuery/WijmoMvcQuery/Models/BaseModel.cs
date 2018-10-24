using System;
using System.Collections.Generic;
using System.Data;
using System.Data.Entity;
using System.Linq;
using System.Web.Mvc;

namespace WijmoMvcQuery.Models
{
    public class QueryItem
    {
        public string Type { get; set; }
        public string id { get; set; }
        public string name { get; set; }
        public string Key { get; set; }
        public string Value { get; set; }

        public QueryItem()
        { }

        public QueryItem(string Type, string Id, string Name, string Key, string Value)
        {
            this.Type = Type;
            this.id = Id;
            this.name = Name;
            this.Key = Key;
            this.Value = Value;
        }
    }

    public class FormFilter
    {
        public string Id { get; set; }
        public string Name { get; set; }
        public string Type { get; set; }
        public DbSet OtherData { get; set; }
        public List<SelectListItem> Data { get; set; }

        public FormFilter(string id, string name, string Type, List<SelectListItem> Data)
        {
            this.Id = id;
            this.Name = name;
            this.Type = Type;
            this.Data = Data;
        }
    }

    public class Department_Det
    {
        public string QUERY_EDU_SYSTEM { get; set; }
    }

    public abstract class BaseForm : FormAction
    {
        public QueryEntities db = new QueryEntities();

        private Dictionary<string, FormFilter> _Formfilter { get; set; }
        public Dictionary<string, FormFilter> Formfilter { get { return _Formfilter; } }

        private Dictionary<string, DbSet> _OtherData { get; set; }
        public Dictionary<string, DbSet> OtherData { get { return _OtherData; } }

        public IEnumerable<BaseTable> TotalResult { get; set; }
        public IEnumerable<BaseTable> DisplayResult { get; set; }

        private Dictionary<string, QueryItem> _QueryConditionList { get; set; }
        public Dictionary<string, QueryItem> QueryConditionList { get { return _QueryConditionList; } }

        public FilterCollection Filters { get; set; }

        public string DisplayModel { get; set; }
        public string DisplayView { get; set; }
        public string ResultView { get; set; }
        public string QueryFunction { get; set; }

        public bool isAjaxResultForm { get; set; }

        public BaseForm()
        {
            _OtherData = new Dictionary<string, DbSet>();
            _Formfilter = new Dictionary<string, FormFilter>();
            _QueryConditionList = new Dictionary<string, QueryItem>();
        }

        public virtual void DataFilter(int PageSize, int Page)
        {
            List<NormalView> Result = new List<NormalView>();
        }

        public virtual void DataPager(int PageSize, int Page)
        {
            DisplayResult = TotalResult.Skip((Page - 1) * PageSize).Take(PageSize);
        }

        public virtual void SortFilter()
        {
        }

        /// <summary>
        /// 建立下拉式清單
        /// </summary>
        /// <param name="Type">控制項 html unit type </param>
        /// <param name="Id">控制項 html unit id </param>
        /// <param name="Name">控制項 html unit name </param>
        /// <param name="FilterName">查詢條件名稱</param>
        /// <param name="DataType">下拉式選單項目</param>
        public void CreateFilter(string Type, string Id, string Name, string FilterName, string DataType)
        {
            Dictionary<string, string> CheckList = new Dictionary<string, string>();
            List<SelectListItem> ItemList = new List<SelectListItem>();

            switch (Type)
            {
                case "text":

                    break;

                case "select":
                    ItemList.Add(new SelectListItem { Text = "請選擇", Value = string.Empty });
                    foreach (DataRow dr in db.ComboBoxList.Where(c => c.ACTIVE == "Y").Where(c => c.DATA_TYPE == DataType).OrderBy(c => c.SORTING_CODE).AsDataTable().Rows)
                    {
                        if (!CheckList.ContainsKey(dr["DATA_ID"].ToString()))
                        {
                            CheckList.Add(dr["DATA_ID"].ToString(), dr["DATA_NAME"].ToString());
                            ItemList.Add(new SelectListItem { Text = dr["DATA_NAME"].ToString(), Value = dr["DATA_ID"].ToString() });
                        }
                    }
                    break;

                default:
                    foreach (DataRow dr in db.ComboBoxList.Where(c => c.ACTIVE == "Y").Where(c => c.DATA_TYPE == DataType).OrderBy(c => c.SORTING_CODE).AsDataTable().Rows)
                    {
                        if (!CheckList.ContainsKey(dr["DATA_ID"].ToString()))
                        {
                            CheckList.Add(dr["DATA_ID"].ToString(), dr["DATA_NAME"].ToString());
                            ItemList.Add(new SelectListItem { Text = dr["DATA_NAME"].ToString(), Value = dr["DATA_ID"].ToString() });
                        }
                    }
                    break;
            }

            _Formfilter.Add(FilterName, new FormFilter(Id, Name, Type, ItemList));
            CreateQueryFilter(Type, Id, Name, FilterName, DataType);
        }

        /// <summary>
        /// 建立其來資料來源的下拉式清單
        /// </summary>
        /// <param name="Type">控制項 html unit type</param>
        /// <param name="Id">控制項 html unit id</param>
        /// <param name="Name">控制項 html unit name</param>
        /// <param name="FilterName">查詢條件名稱</param>
        /// <param name="Table">資料表名稱</param>
        /// <param name="Fliter">查詢條件</param>
        /// <param name="DisplayName">下拉式清單Display name </param>
        /// <param name="DisplayValue">下拉式清單Display value</param>
        public void CreateOtherFilter(string Type, string Id, string Name, string FilterName, string Table, string Fliter, string DisplayName, string DisplayValue)
        {
            var combos = db.Database.SqlQuery(typeof(DISPLAY_COMBOBOX), string.Format("SELECT {0} AS DisplayName,{1} AS DisplayValue FROM {2} {3}", DisplayName, DisplayValue, Table, Fliter));
            Dictionary<string, string> CheckList = new Dictionary<string, string>();
            List<SelectListItem> ItemList = new List<SelectListItem>();
            foreach (DISPLAY_COMBOBOX combo in combos)
            {
                if (!CheckList.ContainsKey(combo.DisplayValue))
                {
                    CheckList.Add(combo.DisplayValue, combo.DisplayName);
                    ItemList.Add(new SelectListItem { Text = combo.DisplayName, Value = combo.DisplayValue });
                }
            }
            _Formfilter.Add(FilterName, new FormFilter(Id, Name, Type, ItemList));
            CreateQueryFilter(Type, Id, Name, FilterName, DisplayValue);
        }

        public void CreateQueryFilter(string Type, string Id, string Name, string Key, string Value)
        {
            if (!_QueryConditionList.ContainsKey(Key))
            {
                QueryItem q = new QueryItem(Type, Id, Name, Key, Value);
                _QueryConditionList.Add(Key, q);
            }
        }

        public string EmptyData(string BuildType, string UnivertyType, int YEAR, string UniversityID)
        {
            throw new NotImplementedException();
        }

        public void InitalExport()
        {
            throw new NotImplementedException();
        }
    }
}