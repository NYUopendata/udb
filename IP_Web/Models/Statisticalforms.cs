using System;
using System.Collections;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Reflection;
using System.Web.Mvc;

namespace IP_Web.Models
{
    public interface GroupbyAction
    {
        DataTable SummarizeRows(IEnumerable<DataRow> FilterRows);

        void CreateGroupby();

        void AddGroupColumns();
    }

    public interface TableExplain
    {
        void CreateExplainList();
    }

    public interface FormField
    {
        //string _Table { get; set; }
        //string _SumHeader { get; set; }
        //string _DetailHeader { get; set; }
        //string _SumSql { get; set; }
        //string _DetailSql { get; set; }
        IQueryable<Table> PagerResult();

        //IQueryable<Table> GetSumResult();
    }

    public enum FormType
    {
        Sum,
        Detail,
    }

    public class GroupResult
    {
        public object Key { get; set; }
        public int Count { get; set; }
        public IEnumerable Items { get; set; }
        public IEnumerable<GroupResult> SubGroups { get; set; }

        public override string ToString()
        { return string.Format("{0} ({1})", Key, Count); }
    }

    public static class GroupEnumerableExtensions
    {
        public static IEnumerable<GroupResult> GroupByMany<TElement>(
            this IEnumerable<TElement> elements,
            params Func<TElement, object>[] groupSelectors)
        {
            if (groupSelectors.Length > 0)
            {
                var selector = groupSelectors.First();

                //reduce the list recursively until zero
                var nextSelectors = groupSelectors.Skip(1).ToArray();
                return
                    elements.GroupBy(selector).Select(
                        g => new GroupResult
                        {
                            Key = g.Key,
                            Count = g.Count(),
                            Items = g,
                            SubGroups = g.GroupByMany(nextSelectors)
                        });
            }
            else
                return null;
        }
    }

    public abstract class Statisticalform : GroupbyAction, TableExplain
    {
        #region DataTable生成

        public string EmptyResult { get; set; }
        public string SumResultHeader { get; set; }
        public string DetailResultHeader { get; set; }
        public int SumHeaderColumns { get; set; }
        public int DetailHeaderColumns { get; set; }
        public bool HaveDynamicGroup = false;
        public List<string> DynamicGroupby { get; set; }
        public List<string> GroupColumns { get; set; }

        #endregion DataTable生成

        public string Table { get; set; }
        private string _Table { get; set; }

        public string TableEngName
        {
            get
            {
                string _Name = string.Empty;
                switch (this.Formtype)
                {
                    case FormType.Sum:
                        _Name = Table + "-1";
                        break;

                    case FormType.Detail:
                        _Name = Table + "-2";
                        break;
                }
                return _Name;
            }
        }
        public string SumSql { get; set; }
        public string DetailSql { get; set; }
        public FormType Formtype { get; set; }
        public DataTable MasterDataTable { get; set; }
        public DataTable FilterDataTable { get; set; }
        public DataTable GroupDataTable { get; set; }
        public IEnumerable<DataRow> filter { get; set; }
        public Dictionary<string, string[]> ConditionList { get; set; }
        private List<string> GroupList { get; set; }
        public Dictionary<string, string> ExplainList { get; set; }

        public Statisticalform()
        {
            ConditionList = new Dictionary<string, string[]>();
        }

        public string SelectSql()
        {
            string Sql = string.Empty;
            switch (this.Formtype)
            {
                case FormType.Sum:
                    Sql = SumSql;
                    break;

                case FormType.Detail:
                    Sql = DetailSql;
                    break;
            }
            return Sql;
        }

        public DataTable DataBind()
        {
            switch (this.Formtype)
            {
                case FormType.Sum:
                    MasterDataTable = Client.ActiveucClient.GetDataSet(SelectSql(), TableEngName).Tables[0];
                    break;

                case FormType.Detail:
                    MasterDataTable = Client.ActiveucClient.GetDataSet(SelectSql(), TableEngName).Tables[0];
                    break;
            }
            filter = MasterDataTable.AsEnumerable();
            FilterDataTable = MasterDataTable.Copy();
            CreateGroupby();
            CreateExplainList();
            //FilterDataTable.Rows.Clear();
            return MasterDataTable;
        }

        public IQueryable<Table> CreateSumResult()
        {
            DataTable SumDataTable = new DataTable();
            BeginCreateSumResult(ref SumDataTable);
            return QueryModelHelper<Table>.GetQueryable(new Table(), SumDataTable);
        }

        public virtual void BeginCreateSumResult(ref DataTable dt)
        {
            ArrayList objlist = new ArrayList();
            var BuildTypes = (from Distinct in FilterDataTable.AsEnumerable()
                              group Distinct by
                              new
                              {
                                  D_1_COUNT = Distinct.Field<string>("D_1_COUNT"),
                                  D_2_COUNT = Distinct.Field<string>("D_2_COUNT")
                              } into g
                              select new
                              {
                                  D_1_COUNT = g.Key.D_1_COUNT.ToString() + g.Key.D_2_COUNT.ToString(),
                              }).Distinct();

            foreach (var obj in BuildTypes)
            {
                objlist.Add(obj.D_1_COUNT);
            }
            string D_1_COUNT = string.Join("、", objlist.ToArray());
            foreach (DataRow dr in dt.Rows)
            {
                dr["D_1_COUNT"] = D_1_COUNT;
            }
        }

        public virtual int HeaderColumnspan()
        {
            int _Count = 0;
            switch (this.Formtype)
            {
                case FormType.Sum:
                    _Count = SumHeaderColumns;
                    break;

                case FormType.Detail:
                    _Count = DetailHeaderColumns;
                    break;
            }
            return _Count;
        }

        public void Filter()
        {
            //filter = MasterDataTable.AsEnumerable();

            if (filter.ToList().Count > 0)
            {
                if (HaveDynamicGroup == true)
                {
                    AddGroupColumns();
                    if (GroupColumns.Count > 0)
                        FilterDataTable = Group(filter);
                    else
                        FilterDataTable = filter.CopyToDataTable();
                }
                else
                    FilterDataTable = filter.CopyToDataTable();
            }
            else if (filter.ToList().Count == 0)
                FilterDataTable.Clear();
        }

        private Func<DataRow, string[], string, bool> GetResult = delegate(DataRow dr, string[] str, string FildName)
        {
            foreach (string s in str)
            {
                if (dr[FildName].ToString().Equals(s.ToString())) return true;
            }
            return false;
        };

        public virtual void BeginFilter(string Column, string[] Value)
        {
            filter = (from x in filter where GetResult(x, Value, Column) select x);
        }

        public void AddCondition(string Column, string[] Value)
        {
            if (Value != null && Value[0] != "")
            {
                BeginFilter(Column, Value);
                if (!ConditionList.Keys.Contains(Column))
                    ConditionList.Add(Column, Value);
            }
        }

        #region Group

        public enum Groupby { };

        public DataTable Group(IEnumerable<DataRow> FilterRows)
        {
            return SummarizeRows(FilterRows);
        }

        #endregion Group

        private void OrderbyColiumns()
        {
        }

        public virtual MvcHtmlString CreateHeader()
        {
            return MvcHtmlString.Create("");
        }

        public virtual DataTable SummarizeRows(IEnumerable<DataRow> FilterRows)
        {
            throw new NotImplementedException();
        }

        public virtual void AddGroupColumns()
        {
            GroupColumns = new List<string>();
        }

        public virtual void CreateGroupby()
        {
            DynamicGroupby = new List<string>();
        }

        public virtual void CreateExplainList()
        {
            ExplainList = new Dictionary<string, string>();
        }
    }

    internal static class Extensions
    {
        public static DataTable AsDataTable<T>(this IEnumerable<T> enumberable)
        {
            DataTable table = new DataTable("Generated");
            T first = enumberable.FirstOrDefault();
            if (first == null)
                return table;
            PropertyInfo[] properties = first.GetType().GetProperties();
            foreach (PropertyInfo pi in properties)
                table.Columns.Add(pi.Name, pi.PropertyType);

            foreach (T t in enumberable)
            {
                DataRow row = table.NewRow();
                foreach (PropertyInfo pi in properties)
                    row[pi.Name] = t.GetType().InvokeMember(pi.Name, BindingFlags.GetProperty, null, t, null);
                table.Rows.Add(row);
            }
            return table;
        }
    }

    public class 大專校院科系所數統計表 : Statisticalform, FormField
    {
        public 大專校院科系所數統計表(FormType Type)
            : base()
        {
            base.Table = "大專校院科系所數統計表";
            base.SumHeaderColumns = 7;
            base.DetailHeaderColumns = 11;
            base.SumSql = string.Format(@"select
YEAR,UKIND,UTYPE,UNIVERSITY_ID,UNIVERSITY_KIND AS D_1_COUNT, UNIVERSITY_TYPE AS D_2_COUNT, UNIVERSITY_NAME AS D_3_COUNT
,D_5_COUNT
,D_6_COUNT
,D_7_COUNT
,ACTIVE
from SYS_RPT_UNIVERSITY_DEPARTMENT_STAT
ORDER BY
YEAR, UNIVERSITY_ID", "");
            base.DetailSql = string.Format(@"", "");
            base.Formtype = Type;
            base.SumResultHeader = string.Empty;
            base.DataBind();
        }
        public override void BeginCreateSumResult(ref DataTable dt)
        {
            dt = (from row in base.FilterDataTable.AsEnumerable()
                  group row by
                  new
                  {
                      YEAR = row.Field<int>("YEAR")
                  } into g
                  orderby g.Key.YEAR
                  select new
                  {
                      YEAR = g.Key.YEAR.ToString(),                      
                      D_1_COUNT = string.Empty,
                      D_5_COUNT = g.Sum(x => double.Parse(x["D_5_COUNT"].ToString())),
                      D_6_COUNT = g.Sum(x => double.Parse(x["D_6_COUNT"].ToString())),
                      D_7_COUNT = g.Sum(x => double.Parse(x["D_7_COUNT"].ToString()))
                  }).AsDataTable();
            base.BeginCreateSumResult(ref dt);
        }

        public IQueryable<Table> PagerResult()
        {
            throw new NotImplementedException();
        }
        public override void CreateExplainList()
        {
            base.CreateExplainList();
            base.ExplainList.Add("1.", "本表學校類型係指【公立、市立、私立】大學校院等分類；學校體系係指【大學校院、技專校院、宗教研修學院】等；學校名稱係指【學校校名】。");
            base.ExplainList.Add("2.", "本表「學制」係指【二專(日間)、二專(進修)、五專、學士班(日間)、學士班(進修)、碩士班(日間)、碩士在職專班、博士班】。");
            base.ExplainList.Add("3.", "本表「正式學籍在學學生人數」係指具正式學籍之在學學生總人數(包括僑生、港澳生、外國學生、大陸地區來臺學生等)，但不包括就讀學分班、選讀生、無學籍學生、休學學生、退學學生及保留入學資格之學生。");
            base.ExplainList.Add("4.", "資料統計時間：配合【大學校院校務資料庫】之「學1.一般生實際在學學生人數表」及【全國技專校院校務基本資料庫】之「表4-2.各年級實際在學學生人數」蒐集時間（每年3月15日、10月15日）統計；另本表100.10期不蒐集特殊專班資料。");

        }
    }

    #region 學生類
    public class Student1 : Statisticalform, FormField
    {
        public Student1(FormType Type)
            : base()
        {
            base.Table = "Student01";
            base.SumHeaderColumns = 8;
            base.DetailHeaderColumns = 12;
            base.SumSql = string.Format(@"SELECT 
YEAR,SEMESTER,UNIVERSITY_ID,UKIND,UTYPE,
D_1_COUNT,D_2_COUNT,D_3_COUNT,
SUM(D_8_COUNT) AS D_8_COUNT,SUM(D_9_COUNT) AS D_9_COUNT,SUM(D_10_COUNT) AS D_10_COUNT, ACTIVE
FROM SYS_RPT_S1_SUM_VIEW
where UTYPE not in ('air') and DEP_DET_TYPE not in ('TNB1', 'TNB4')
GROUP BY
YEAR,SEMESTER,UNIVERSITY_ID,UKIND,UTYPE,
D_1_COUNT,D_2_COUNT,D_3_COUNT, ACTIVE
ORDER BY UNIVERSITY_ID,YEAR,SEMESTER", "");
            base.DetailSql = string.Format(@"SELECT
	YEAR,SEMESTER,UNIVERSITY_ID,UKIND,UTYPE,DEPARTMENT_ID,CLASS_ID,GRADE,HEIP_EDU_SYSTEM AS DEP_DET_TYPE,
	D_1_COUNT,D_2_COUNT,D_3_COUNT,D_4_COUNT,HEIP_EDU_SYSTEM_NAME AS D_5_COUNT,D_6_COUNT
	,SUM(D_8_COUNT) AS D_8_COUNT,SUM(D_9_COUNT) AS D_9_COUNT,SUM(D_10_COUNT) AS D_10_COUNT, S1.ACTIVE
	FROM SYS_RPT_S1_SUM_VIEW S1
	JOIN SSYS_COMBOBOX_LIST SN ON S1.HEIP_EDU_SYSTEM = SN.DATA_ID AND SN.DATA_TYPE = 'EDU_SYSTEM'
	where UTYPE not in ('air') and DEP_DET_TYPE not in ('TNB1', 'TNB4')
	GROUP BY 
	YEAR,SEMESTER,UNIVERSITY_ID,UKIND,UTYPE,DEPARTMENT_ID,CLASS_ID,GRADE,HEIP_EDU_SYSTEM,SORTING_CODE
	,D_1_COUNT,D_2_COUNT,D_3_COUNT,D_4_COUNT,HEIP_EDU_SYSTEM_NAME,D_6_COUNT, S1.ACTIVE
ORDER BY UNIVERSITY_ID,YEAR,SEMESTER,DEPARTMENT_ID,SORTING_CODE,GRADE", "");
            base.Formtype = Type;
            base.SumResultHeader = string.Empty;
            base.DataBind();
        }
        public override void BeginCreateSumResult(ref DataTable dt)
        {
            dt = (from row in base.FilterDataTable.AsEnumerable()
                  group row by
                  new
                  {
                      YEAR = row.Field<int>("YEAR"),
                      SEMESTER = row.Field<int>("SEMESTER")

                  } into g
                  orderby g.Key.YEAR
                  select new
                  {
                      YEAR = g.Key.YEAR.ToString(),
                      SEMESTER = g.Key.SEMESTER.ToString(),
                      D_1_COUNT = string.Empty,
                      D_8_COUNT = g.Sum(x => double.Parse(x["D_8_COUNT"].ToString())),
                      D_9_COUNT = g.Sum(x => double.Parse(x["D_9_COUNT"].ToString())),
                      D_10_COUNT = g.Sum(x => double.Parse(x["D_10_COUNT"].ToString()))
                  }).AsDataTable();
            base.BeginCreateSumResult(ref dt);
        }

        public IQueryable<Table> PagerResult()
        {
            throw new NotImplementedException();
        }
        public override void CreateExplainList()
        {
            base.CreateExplainList();
            base.ExplainList.Add("1.", "本表學校類型係指【公立、市立、私立】大學校院等分類；學校體系係指【大學校院、技專校院、宗教研修學院】等；學校名稱係指【學校校名】。");
            base.ExplainList.Add("2.", "本表「學制」係指【二專(日間)、二專(進修)、五專、學士班(日間)、學士班(進修)、碩士班(日間)、碩士在職專班、博士班】。");
            base.ExplainList.Add("3.", "本表「正式學籍在學學生人數」係指具正式學籍之在學學生總人數(包括僑生、港澳生、外國學生、大陸地區來臺學生等)，但不包括就讀學分班、選讀生、無學籍學生、休學學生、退學學生及保留入學資格之學生。");
            base.ExplainList.Add("4.", "資料統計時間：配合【大學校院校務資料庫】之「學1.一般生實際在學學生人數表」及【全國技專校院校務基本資料庫】之「表4-2.各年級實際在學學生人數」蒐集時間（每年3月15日、10月15日）統計；另本表100.10期不蒐集特殊專班資料。");

        }
    }

    public class Student1_1_2 : Statisticalform, FormField
    {
        public Student1_1_2(FormType Type)
            : base()
        {
            base.Table = "Student01_1_2";
            base.SumHeaderColumns = 9;
            base.DetailHeaderColumns = 11;
            base.SumSql = string.Format(@"SELECT
YEAR,SEMESTER,UNIVERSITY_ID,UKIND,UTYPE
--,CLASS_ID
--,GRADE
,HEIP_EDU_SYSTEM AS DEP_DET_TYPE
,D_1_COUNT,D_2_COUNT,D_3_COUNT,HEIP_EDU_SYSTEM_NAME AS D_5_COUNT
--,D_6_COUNT
,SUM(D_8_COUNT) AS D_8_COUNT,SUM(D_9_COUNT) AS D_9_COUNT,SUM(D_10_COUNT) AS D_10_COUNT, S1.ACTIVE
FROM SYS_RPT_S1_SUM_VIEW S1
JOIN SSYS_COMBOBOX_LIST SN ON S1.HEIP_EDU_SYSTEM = SN.DATA_ID AND SN.DATA_TYPE = 'EDU_SYSTEM'
where UTYPE not in ('air') and DEP_DET_TYPE not in ('TNB1', 'TNB4')
GROUP BY
YEAR,SEMESTER,UNIVERSITY_ID,UKIND,HEIP_EDU_SYSTEM,UTYPE,D_1_COUNT,D_2_COUNT,D_3_COUNT,HEIP_EDU_SYSTEM_NAME,S1.ACTIVE,SORTING_CODE
ORDER BY UNIVERSITY_ID,YEAR,SEMESTER,SORTING_CODE", "");
            base.DetailSql = string.Format(@"", "");
            base.Formtype = Type;
            base.SumResultHeader = string.Empty;
            base.DataBind();
        }
        public override void BeginCreateSumResult(ref DataTable dt)
        {
            dt = (from row in base.FilterDataTable.AsEnumerable()
                  group row by
                  new
                  {
                      YEAR = row.Field<int>("YEAR"),
                      SEMESTER = row.Field<int>("SEMESTER")

                  } into g
                  orderby g.Key.YEAR
                  select new
                  {
                      YEAR = g.Key.YEAR.ToString(),
                      SEMESTER = g.Key.SEMESTER.ToString(),
                      D_1_COUNT = string.Empty,
                      D_8_COUNT = g.Sum(x => double.Parse(x["D_8_COUNT"].ToString())),
                      D_9_COUNT = g.Sum(x => double.Parse(x["D_9_COUNT"].ToString())),
                      D_10_COUNT = g.Sum(x => double.Parse(x["D_10_COUNT"].ToString()))
                  }).AsDataTable();
            base.BeginCreateSumResult(ref dt);
        }

        public IQueryable<Table> PagerResult()
        {
            throw new NotImplementedException();
        }
        public override void CreateExplainList()
        {
            base.CreateExplainList();
            base.ExplainList.Add("1.", "本表學校類型係指【公立、市立、私立】大學校院等分類；學校體系係指【大學校院、技專校院、宗教研修學院】等；學校名稱係指【學校校名】。");
            base.ExplainList.Add("2.", "本表「學制」係指【二專(日間)、二專(進修)、五專、學士班(日間)、學士班(進修)、碩士班(日間)、碩士在職專班、博士班】。");
            base.ExplainList.Add("3.", "本表「正式學籍在學學生人數」係指具正式學籍之在學學生總人數(包括僑生、港澳生、外國學生、大陸地區來臺學生等)，但不包括就讀學分班、選讀生、無學籍學生、休學學生、退學學生及保留入學資格之學生。");
            base.ExplainList.Add("4.", "資料統計時間：配合【大學校院校務資料庫】之「學1.一般生實際在學學生人數表」及【全國技專校院校務基本資料庫】之「表4-2.各年級實際在學學生人數」蒐集時間（每年3月15日、10月15日）統計；另本表100.10期不蒐集特殊專班資料。");

        }
    }

    public class Student1_1_3 : Statisticalform, FormField
    {
        public Student1_1_3(FormType Type)
            : base()
        {
            base.Table = "Student01_1_3";
            base.SumHeaderColumns = 11;
            base.DetailHeaderColumns = 11;
            base.SumSql = string.Format(@"SELECT
YEAR,SEMESTER,UNIVERSITY_ID,UKIND,UTYPE
,CLASS_ID
--,GRADE
,HEIP_EDU_SYSTEM AS DEP_DET_TYPE
,D_1_COUNT,D_2_COUNT,D_3_COUNT,D_3_COUNT,DEPARTMENT_ID,D_4_COUNT,HEIP_EDU_SYSTEM_NAME AS D_5_COUNT
--,D_6_COUNT
,SUM(D_8_COUNT) AS D_8_COUNT,SUM(D_9_COUNT) AS D_9_COUNT,SUM(D_10_COUNT) AS D_10_COUNT, S1.ACTIVE
FROM SYS_RPT_S1_SUM_VIEW S1
JOIN SSYS_COMBOBOX_LIST SN ON S1.HEIP_EDU_SYSTEM = SN.DATA_ID AND SN.DATA_TYPE = 'EDU_SYSTEM'
where UTYPE not in ('air') and DEP_DET_TYPE not in ('TNB1', 'TNB4')
GROUP BY
YEAR,SEMESTER,UNIVERSITY_ID,UKIND,UTYPE,DEPARTMENT_ID,CLASS_ID,HEIP_EDU_SYSTEM,D_1_COUNT,D_2_COUNT,D_3_COUNT,D_4_COUNT,HEIP_EDU_SYSTEM_NAME,S1.ACTIVE,SORTING_CODE
ORDER BY UNIVERSITY_ID,YEAR,SEMESTER,DEPARTMENT_ID,SORTING_CODE", "");
            base.DetailSql = string.Format(@"", "");
            base.Formtype = Type;
            base.SumResultHeader = string.Empty;
            base.DataBind();
        }
        public override void BeginCreateSumResult(ref DataTable dt)
        {
            dt = (from row in base.FilterDataTable.AsEnumerable()
                  group row by
                  new
                  {
                      YEAR = row.Field<int>("YEAR"),
                      SEMESTER = row.Field<int>("SEMESTER")

                  } into g
                  orderby g.Key.YEAR
                  select new
                  {
                      YEAR = g.Key.YEAR.ToString(),
                      SEMESTER = g.Key.SEMESTER.ToString(),
                      D_1_COUNT = string.Empty,
                      D_8_COUNT = g.Sum(x => double.Parse(x["D_8_COUNT"].ToString())),
                      D_9_COUNT = g.Sum(x => double.Parse(x["D_9_COUNT"].ToString())),
                      D_10_COUNT = g.Sum(x => double.Parse(x["D_10_COUNT"].ToString()))
                  }).AsDataTable();
            base.BeginCreateSumResult(ref dt);
        }

        public IQueryable<Table> PagerResult()
        {
            throw new NotImplementedException();
        }
        public override void CreateExplainList()
        {
            base.CreateExplainList();
            base.ExplainList.Add("1.", "本表學校類別係指【公立、市立、私立】大學校院等分類；學校體系係指【大學校院、技專校院、宗教研修學院】等；學校名稱係指【學校校名】；單位名稱係指【學校系、所、學位學程之名稱】。");
            base.ExplainList.Add("2.", "本表「學制」係指【二專(日間)、二專(進修)、五專、學士班(日間)、學士班(進修)、碩士班(日間)、碩士在職專班、博士班】。");
            base.ExplainList.Add("3.", "本表「正式學籍在學學生人數」係指具備正式學籍之在學學生總人數，例如本國學生、僑生、港澳生、外國學生(含雙聯學制學生)、大陸地區來臺就讀之學生…等，但不包括就讀學分班、選讀生、無學籍學生、休退學學生及保留入學資格之學生。");
            base.ExplainList.Add("4.", "資料統計時間：配合【大學校院校務資料庫】之「學1.一般生實際在學學生人數表」及【全國技專校院校務基本資料庫】之「表4-2.各年級實際在學學生人數」蒐集時間（每年3月15日、10月15日）統計；另本表100.10期不蒐集特殊專班資料。");

        }
    }

    public class Student1_1_4 : Statisticalform, FormField
    {
        public Student1_1_4(FormType Type)
            : base()
        {
            base.Table = "Student1_1_4";
            base.SumHeaderColumns = 29;
            base.DetailHeaderColumns = 16;
            base.SumSql = string.Format(@"--學生類4.正式學籍在學學生人數統計表-以「23學門」區分(3、10月)
SELECT
YEAR, SEMESTER, UKIND, UTYPE
, HEIP_EDU_SYSTEM, D_1_COUNT, D_2_COUNT
, D_5_COUNT
, SUM(ISNULL(D_6_COUNT,0)) AS D_6_COUNT
, SUM(ISNULL(D_7_COUNT,0)) AS D_7_COUNT
, SUM(ISNULL(D_8_COUNT,0)) AS D_8_COUNT
, SUM(ISNULL(D_9_COUNT,0)) AS D_9_COUNT
, SUM(ISNULL(D_10_COUNT,0)) AS D_10_COUNT
, SUM(ISNULL(D_11_COUNT,0)) AS D_11_COUNT
, SUM(ISNULL(D_12_COUNT,0)) AS D_12_COUNT
, SUM(ISNULL(D_13_COUNT,0)) AS D_13_COUNT
, SUM(ISNULL(D_14_COUNT,0)) AS D_14_COUNT
, SUM(ISNULL(D_15_COUNT,0)) AS D_15_COUNT
, SUM(ISNULL(D_16_COUNT,0)) AS D_16_COUNT
, SUM(ISNULL(D_17_COUNT,0)) AS D_17_COUNT
, SUM(ISNULL(D_18_COUNT,0)) AS D_18_COUNT
, SUM(ISNULL(D_19_COUNT,0)) AS D_19_COUNT
, SUM(ISNULL(D_20_COUNT,0)) AS D_20_COUNT
, SUM(ISNULL(D_21_COUNT,0)) AS D_21_COUNT
, SUM(ISNULL(D_22_COUNT,0)) AS D_22_COUNT
, SUM(ISNULL(D_23_COUNT,0)) AS D_23_COUNT
, SUM(ISNULL(D_24_COUNT,0)) AS D_24_COUNT
, SUM(ISNULL(D_25_COUNT,0)) AS D_25_COUNT
, SUM(ISNULL(D_26_COUNT,0)) AS D_26_COUNT
, SUM(ISNULL(D_27_COUNT,0)) AS D_27_COUNT
, SUM(ISNULL(D_28_COUNT,0)) AS D_28_COUNT
, (SUM(ISNULL(D_6_COUNT,0))+SUM(ISNULL(D_7_COUNT,0))+SUM(ISNULL(D_8_COUNT,0))+SUM(ISNULL(D_9_COUNT,0))+SUM(ISNULL(D_10_COUNT,0))+
SUM(ISNULL(D_11_COUNT,0))+SUM(ISNULL(D_12_COUNT,0))+SUM(ISNULL(D_13_COUNT,0))+SUM(ISNULL(D_14_COUNT,0))+SUM(ISNULL(D_15_COUNT,0))+
SUM(ISNULL(D_16_COUNT,0))+SUM(ISNULL(D_17_COUNT,0))+SUM(ISNULL(D_18_COUNT,0))+SUM(ISNULL(D_19_COUNT,0))+SUM(ISNULL(D_20_COUNT,0))+
SUM(ISNULL(D_21_COUNT,0))+SUM(ISNULL(D_22_COUNT,0))+SUM(ISNULL(D_23_COUNT,0))+SUM(ISNULL(D_24_COUNT,0))+SUM(ISNULL(D_25_COUNT,0))+
SUM(ISNULL(D_26_COUNT,0))+SUM(ISNULL(D_27_COUNT,0))+SUM(ISNULL(D_28_COUNT,0))
) AS D_29_COUNT
,ACTIVE
FROM
(
	SELECT
	YEAR, SEMESTER, UKIND, UTYPE
	, HEIP_EDU_SYSTEM, D_1_COUNT, D_2_COUNT
	, HEIP_EDU_SYSTEM_NAME AS D_5_COUNT
	, CASE WHEN DI.KIND = '人文類' AND DI.DISCIPLINE_NAME = '教育學門' THEN SUM(ISNULL(D_8_COUNT, 0) + ISNULL(D_9_COUNT, 0)) END AS D_6_COUNT
	, CASE WHEN DI.KIND = '人文類' AND DI.DISCIPLINE_NAME = '藝術學門' THEN SUM(ISNULL(D_8_COUNT, 0) + ISNULL(D_9_COUNT, 0)) END AS D_7_COUNT
	, CASE WHEN DI.KIND = '人文類' AND DI.DISCIPLINE_NAME = '人文學門' THEN SUM(ISNULL(D_8_COUNT, 0) + ISNULL(D_9_COUNT, 0)) END AS D_8_COUNT
	, CASE WHEN DI.KIND = '人文類' AND DI.DISCIPLINE_NAME = '設計學門' THEN SUM(ISNULL(D_8_COUNT, 0) + ISNULL(D_9_COUNT, 0)) END AS D_9_COUNT
	, CASE WHEN DI.KIND = '人文類' AND DI.DISCIPLINE_NAME = '軍警國防安全學門' THEN SUM(ISNULL(D_8_COUNT, 0) + ISNULL(D_9_COUNT, 0)) END AS D_10_COUNT
	, CASE WHEN DI.KIND = '人文類' AND DI.DISCIPLINE_NAME = '其他學門' THEN SUM(ISNULL(D_8_COUNT, 0) + ISNULL(D_9_COUNT, 0)) END AS D_11_COUNT

	, CASE WHEN DI.KIND = '社會類' AND DI.DISCIPLINE_NAME = '社會及行為科學學門' THEN SUM(ISNULL(D_8_COUNT, 0) + ISNULL(D_9_COUNT, 0)) END AS D_12_COUNT
	, CASE WHEN DI.KIND = '社會類' AND DI.DISCIPLINE_NAME = '傳播學門' THEN SUM(ISNULL(D_8_COUNT, 0) + ISNULL(D_9_COUNT, 0)) END AS D_13_COUNT
	, CASE WHEN DI.KIND = '社會類' AND DI.DISCIPLINE_NAME = '商業及管理學門' THEN SUM(ISNULL(D_8_COUNT, 0) + ISNULL(D_9_COUNT, 0)) END AS D_14_COUNT
	, CASE WHEN DI.KIND = '社會類' AND DI.DISCIPLINE_NAME = '法律學門' THEN SUM(ISNULL(D_8_COUNT, 0) + ISNULL(D_9_COUNT, 0)) END AS D_15_COUNT
	, CASE WHEN DI.KIND = '社會類' AND DI.DISCIPLINE_NAME = '社會服務學門' THEN SUM(ISNULL(D_8_COUNT, 0) + ISNULL(D_9_COUNT, 0)) END AS D_16_COUNT
	, CASE WHEN DI.KIND = '社會類' AND DI.DISCIPLINE_NAME = '民生學門' THEN SUM(ISNULL(D_8_COUNT, 0) + ISNULL(D_9_COUNT, 0)) END AS D_17_COUNT

	, CASE WHEN DI.KIND = '科技類' AND DI.DISCIPLINE_NAME = '生命科學學門' THEN SUM(ISNULL(D_8_COUNT, 0) + ISNULL(D_9_COUNT, 0)) END AS D_18_COUNT
	, CASE WHEN DI.KIND = '科技類' AND DI.DISCIPLINE_NAME = '自然科學學門' THEN SUM(ISNULL(D_8_COUNT, 0) + ISNULL(D_9_COUNT, 0)) END AS D_19_COUNT
	, CASE WHEN DI.KIND = '科技類' AND DI.DISCIPLINE_NAME = '數學及統計學門' THEN SUM(ISNULL(D_8_COUNT, 0) + ISNULL(D_9_COUNT, 0)) END AS D_20_COUNT
	, CASE WHEN DI.KIND = '科技類' AND DI.DISCIPLINE_NAME = '電算機學門' THEN SUM(ISNULL(D_8_COUNT, 0) + ISNULL(D_9_COUNT, 0)) END AS D_21_COUNT
	, CASE WHEN DI.KIND = '科技類' AND DI.DISCIPLINE_NAME = '工程學門' THEN SUM(ISNULL(D_8_COUNT, 0) + ISNULL(D_9_COUNT, 0)) END AS D_22_COUNT
	, CASE WHEN DI.KIND = '科技類' AND DI.DISCIPLINE_NAME = '建築及都市規劃學門' THEN SUM(ISNULL(D_8_COUNT, 0) + ISNULL(D_9_COUNT, 0)) END AS D_23_COUNT
	, CASE WHEN DI.KIND = '科技類' AND DI.DISCIPLINE_NAME = '農業科學學門' THEN SUM(ISNULL(D_8_COUNT, 0) + ISNULL(D_9_COUNT, 0)) END AS D_24_COUNT
	, CASE WHEN DI.KIND = '科技類' AND DI.DISCIPLINE_NAME = '獸醫學門' THEN SUM(ISNULL(D_8_COUNT, 0) + ISNULL(D_9_COUNT, 0)) END AS D_25_COUNT
	, CASE WHEN DI.KIND = '科技類' AND DI.DISCIPLINE_NAME = '醫藥衛生學門' THEN SUM(ISNULL(D_8_COUNT, 0) + ISNULL(D_9_COUNT, 0)) END AS D_26_COUNT
	, CASE WHEN DI.KIND = '科技類' AND DI.DISCIPLINE_NAME = '運輸服務學門' THEN SUM(ISNULL(D_8_COUNT, 0) + ISNULL(D_9_COUNT, 0)) END AS D_27_COUNT
	, CASE WHEN DI.KIND = '科技類' AND DI.DISCIPLINE_NAME = '環境保護學門' THEN SUM(ISNULL(D_8_COUNT, 0) + ISNULL(D_9_COUNT, 0)) END AS D_28_COUNT
	, ACTIVE
	,SORTING_CODE
	FROM		
	(
		SELECT     YEAR, SEMESTER, UNIVERSITY_ID, UKIND, UTYPE, SUBSTRING(DID, 1, 2) AS DID, SUBSTRING(DID, 1, 4) AS DID1
		, GRADE, DEP_DET_TYPE, HEIP_EDU_SYSTEM, HEIP_EDU_SYSTEM_NAME, UNIVERSITY_KIND AS D_1_COUNT, UNIVERSITY_TYPE AS D_2_COUNT
		, UNIVERSITY_NAME AS D_3_COUNT, DEPARTMENT_KEY AS D_4_COUNT, SYSTEM_NAME AS D_5_COUNT
		, GRADE AS D_6_COUNT
		, SUM(ISNULL(Male_Count, 0)) AS D_8_COUNT
		, SUM(ISNULL(Female_Count, 0)) AS D_9_COUNT
		, SUM(ISNULL(Male_Count, 0) + ISNULL(Female_Count, 0)) AS D_10_COUNT, ACTIVE, SORTING_CODE
		FROM         (SELECT     RM.YEAR, RM.SEMESTER, U.UNIVERSITY_ID, U.UNIVERSITY_KIND AS UKIND
									, CASE U.UNIVERSITY_TYPE WHEN 'Rel' THEN 'Reg' ELSE U.UNIVERSITY_TYPE END AS UTYPE
									, S1.DEPARTMENT_ID AS DID, 
									  SD.SCHOOL_SYSTEM AS DEP_DET_TYPE
									  , SL.DATA_NAME AS UNIVERSITY_KIND									  
									  , CASE SL1.DATA_NAME WHEN '宗教研修學院' THEN '一般大學' ELSE SL1.DATA_NAME END AS UNIVERSITY_TYPE
									  , U.UNIVERSITY_NAME
									  , S1.DEPARTMENT_KEY, SD.SYSTEM_NAME, HES.HEIP_EDU_SYSTEM, HES.HEIP_EDU_SYSTEM_NAME, S1.GRADE, 
									  CASE WHEN S1.GENDER = 'Male' THEN SUM(S1.COUNT) END AS Male_Count, CASE WHEN S1.GENDER = 'Female' THEN SUM(S1.COUNT) 
									  END AS Female_Count, S1.ACTIVE,HES.SORTING_CODE
							   FROM          dbo.SYS_RPT_STUDENT1 AS S1 INNER JOIN
													  dbo.SYS_RPT_MST AS RM ON RM.RPT_MST_KEY = S1.RPT_MST_KEY INNER JOIN
													  dbo.SYS_B_UNIVERSITY AS U ON S1.UNIVERSITY_KEY = U.UNIVERSITY_KEY INNER JOIN
													  dbo.SSYS_COMBOBOX_LIST AS SL ON UPPER(U.UNIVERSITY_KIND) = SL.DATA_ID AND SL.DATA_TYPE = 'BUILD_TYPE' INNER JOIN
													  dbo.SSYS_COMBOBOX_LIST AS SL1 ON U.UNIVERSITY_TYPE = SL1.DATA_ID AND SL1.DATA_TYPE = 'UNIVERSITY_TYPE' INNER JOIN
													  dbo.SYS_SYSTEM_DET AS SD ON S1.DEP_DET_KEY = SD.SYSTEM_DET_KEY AND SL.ACTIVE = 'Y' AND SL1.ACTIVE = 'Y' AND 
													  SD.ACTIVE = 'Y' INNER JOIN
													  dbo.SYS_HEIP_EDU_SYSTEM AS HES ON SD.SCHOOL_SYSTEM = HES.BASIC_EDU_SYSTEM
							   WHERE      (S1.STATUS = 'Normal') AND (U.UNIVERSITY_TYPE IN ('Reg', 'Rel', 'Tech')) AND (U.ACTIVE = 'Y') AND SD.SCHOOL_SYSTEM NOT IN ('TNB1','TNB4')
							   GROUP BY S1.DEPARTMENT_ID, SL.DATA_NAME, SL1.DATA_NAME, U.UNIVERSITY_NAME, S1.STATUS, S1.GENDER, S1.DEPARTMENT_KEY, SD.SYSTEM_NAME, 
													  HES.HEIP_EDU_SYSTEM, HES.HEIP_EDU_SYSTEM_NAME, S1.GRADE, U.UNIVERSITY_ID, U.UNIVERSITY_KIND, U.UNIVERSITY_TYPE, 
													  SD.SCHOOL_SYSTEM, RM.YEAR, RM.SEMESTER, S1.ACTIVE,HES.SORTING_CODE) AS A
		GROUP BY UNIVERSITY_ID, UKIND, UTYPE, DID, UNIVERSITY_KIND, UNIVERSITY_TYPE, UNIVERSITY_NAME, DEPARTMENT_KEY, SYSTEM_NAME, HEIP_EDU_SYSTEM, 
							  HEIP_EDU_SYSTEM_NAME, GRADE, DEP_DET_TYPE, YEAR, SEMESTER, ACTIVE, SORTING_CODE
	)S1
	LEFT JOIN (	
		SELECT DISTINCT DC.KIND,DC.AREA_ID,DC.AREA_NAME,DC.DISCIPLINE_ID,DC.DISCIPLINE_NAME--,DC.CLASS_ID,DC.CLASS_NAME
		FROM SYS_DEP_CODE_DET DCD
		INNER JOIN SYS_DEP_CODE DC ON DCD.DEP_CODE_KEY=DC.DEP_CODE_KEY
		WHERE CLASS_ID NOT IN ('9999')
	) DI ON DI.DISCIPLINE_ID = S1.DID	
	GROUP BY
	YEAR, SEMESTER, UKIND, UTYPE
	, HEIP_EDU_SYSTEM, HEIP_EDU_SYSTEM_NAME, D_1_COUNT, D_2_COUNT
	,DI.KIND,DI.DISCIPLINE_ID,DI.DISCIPLINE_NAME, ACTIVE,SORTING_CODE
)TOP1
GROUP BY
YEAR, SEMESTER, UKIND, UTYPE, HEIP_EDU_SYSTEM, D_1_COUNT, D_2_COUNT, D_5_COUNT,SORTING_CODE,ACTIVE
ORDER BY YEAR, SEMESTER,UKIND DESC, UTYPE,SORTING_CODE", "");
            base.DetailSql = string.Format(@"", "");
            base.Formtype = Type;
            base.DataBind();
        }

        public override void BeginCreateSumResult(ref DataTable dt)
        {
            dt = (from row in base.FilterDataTable.AsEnumerable()
                  group row by
                  new
                  {
                      YEAR = row.Field<int>("YEAR"),
                      SEMESTER = row.Field<int>("SEMESTER")

                  } into g
                  orderby g.Key.YEAR
                  select new
                  {
                      YEAR = g.Key.YEAR.ToString(),
                      SEMESTER = g.Key.SEMESTER.ToString(),
                      D_1_COUNT = string.Empty,
                      D_7_COUNT = g.Sum(x => double.Parse(x["D_7_COUNT"].ToString())),
                      D_8_COUNT = g.Sum(x => double.Parse(x["D_8_COUNT"].ToString())),
                      D_9_COUNT = g.Sum(x => double.Parse(x["D_9_COUNT"].ToString())),
                      D_10_COUNT = g.Sum(x => double.Parse(x["D_10_COUNT"].ToString()))

                  }).AsDataTable();
            base.BeginCreateSumResult(ref dt);
        }
        public IQueryable<Table> PagerResult()
        {
            throw new NotImplementedException();
        }

        public IQueryable<Table> GetSumResult()
        {
            throw new NotImplementedException();
        }
        public override void CreateExplainList()
        {
            base.CreateExplainList();
            switch (base.Formtype)
            {
                case FormType.Sum:
                    base.ExplainList.Add("1.", "本表學校類別係指【公立、市立、私立】大學校院等分類；學校體系係指【大學校院、技專校院、宗教研修學院】。");
                    base.ExplainList.Add("2.", "本表「學制」係指【二專(日間)、二專(進修)、五專、學士班(日間)、學士班(進修)、碩士班(日間)、碩士在職專班、博士班】。");
                    base.ExplainList.Add("3.", "本表「正式學籍在學學生人數」係指具備正式學籍之在學學生總人數，例如本國學生、僑生、港澳生、外國學生(含雙聯學制學生)、大陸地區來臺就讀之學生…等，但不包括就讀學分班、選讀生、無學籍學生、休退學學生及保留入學資格之學生。");
                    base.ExplainList.Add("4.", "資料統計時間：配合【大學校院校務資料庫】之「學1.一般生實際在學學生人數表」及【技專校院校務資料庫】之「表4-2.各年級實際在學學生人數」蒐集時間（每年3月15日、10月15日）統計；另本表100.10期不蒐集特殊專班資料。");
                    break;
                case FormType.Detail:
                    break;
            }
        }
    }

    public class Student2 : Statisticalform, FormField
    {
        public Student2(FormType Type)
            : base()
        {
            base.Table = "Student02";
            base.SumHeaderColumns = 14;
            base.DetailHeaderColumns = 17;
            base.SumSql = string.Format(@"SELECT
YEAR,SEMESTER,UNIVERSITY_ID,UKIND,UTYPE,
D_1_COUNT,D_2_COUNT,D_3_COUNT,
SUM(D_7_COUNT) AS D_7_COUNT,SUM(D_8_COUNT) AS D_8_COUNT,SUM(D_9_COUNT) AS D_9_COUNT,SUM(D_10_COUNT) AS D_10_COUNT,SUM(D_11_COUNT) AS D_11_COUNT,
SUM(D_12_COUNT) AS D_12_COUNT,SUM(D_13_COUNT) AS D_13_COUNT,SUM(D_14_COUNT) AS D_14_COUNT,SUM(D_15_COUNT) AS D_15_COUNT, ACTIVE
FROM SYS_RPT_S2_SUM_VIEW
WHERE UTYPE NOT IN ('AIR') and DEP_DET_TYPE not in ('TNB1', 'TNB4')
GROUP BY
YEAR,SEMESTER,UNIVERSITY_ID,UKIND,UTYPE,
D_1_COUNT,D_2_COUNT,D_3_COUNT, ACTIVE
ORDER BY 
UNIVERSITY_ID,YEAR,SEMESTER", "");
            base.DetailSql = string.Format(@"SELECT
YEAR,SEMESTER,UNIVERSITY_ID,UKIND,UTYPE,CLASS_ID,HEIP_EDU_SYSTEM AS DEP_DET_TYPE,
D_1_COUNT,D_2_COUNT,D_3_COUNT,DEPARTMENT_ID,D_5_COUNT,HEIP_EDU_SYSTEM_NAME AS D_6_COUNT,
SUM(D_7_COUNT) AS D_7_COUNT,SUM(D_8_COUNT) AS D_8_COUNT,SUM(D_9_COUNT) AS D_9_COUNT,SUM(D_10_COUNT) AS D_10_COUNT,SUM(D_11_COUNT) AS D_11_COUNT,
SUM(D_12_COUNT) AS D_12_COUNT,SUM(D_13_COUNT) AS D_13_COUNT,SUM(D_14_COUNT) AS D_14_COUNT,SUM(D_15_COUNT) AS D_15_COUNT
, S2.ACTIVE
FROM SYS_RPT_S2_SUM_VIEW S2
JOIN SSYS_COMBOBOX_LIST SN ON S2.HEIP_EDU_SYSTEM = SN.DATA_ID AND SN.DATA_TYPE = 'EDU_SYSTEM'
WHERE UTYPE NOT IN ('MIL','AIR') and DEP_DET_TYPE not in ('TNB1', 'TNB4')
GROUP BY
YEAR,SEMESTER,UNIVERSITY_ID,UKIND,UTYPE,DEPARTMENT_ID,CLASS_ID,HEIP_EDU_SYSTEM,
D_1_COUNT,D_2_COUNT,D_3_COUNT,D_5_COUNT,HEIP_EDU_SYSTEM_NAME,S2.ACTIVE,SORTING_CODE
ORDER BY UNIVERSITY_ID,YEAR,SEMESTER,CLASS_ID,SORTING_CODE", "");
            base.Formtype = Type;
            base.DataBind();
        }

        public override void BeginCreateSumResult(ref DataTable dt)
        {
            dt = (from row in base.FilterDataTable.AsEnumerable()
                  group row by
                  new
                  {
                      YEAR = row.Field<int>("YEAR"),
                      SEMESTER = row.Field<int>("SEMESTER")

                  } into g
                  orderby g.Key.YEAR
                  select new
                  {
                      YEAR = g.Key.YEAR.ToString(),
                      SEMESTER = g.Key.SEMESTER.ToString(),
                      D_1_COUNT = string.Empty,
                      D_7_COUNT = g.Sum(x => double.Parse(x["D_7_COUNT"].ToString())),
                      D_8_COUNT = g.Sum(x => double.Parse(x["D_8_COUNT"].ToString())),
                      D_9_COUNT = g.Sum(x => double.Parse(x["D_9_COUNT"].ToString())),
                      D_10_COUNT = g.Sum(x => double.Parse(x["D_10_COUNT"].ToString())),
                      D_11_COUNT = g.Sum(x => double.Parse(x["D_11_COUNT"].ToString())),
                      D_12_COUNT = g.Sum(x => double.Parse(x["D_12_COUNT"].ToString())),
                      D_13_COUNT = g.Sum(x => double.Parse(x["D_13_COUNT"].ToString())),
                      D_14_COUNT = g.Sum(x => double.Parse(x["D_14_COUNT"].ToString())),
                      D_15_COUNT = g.Sum(x => double.Parse(x["D_15_COUNT"].ToString()))

                  }).AsDataTable();
            base.BeginCreateSumResult(ref dt);
        }
        public IQueryable<Table> PagerResult()
        {
            throw new NotImplementedException();
        }

        public IQueryable<Table> GetSumResult()
        {
            throw new NotImplementedException();
        }
        public override void CreateExplainList()
        {
            base.CreateExplainList();
            switch (base.Formtype)
            {
                case FormType.Sum:
                    base.ExplainList.Add("1.", "本表學校類型係指【公立、市立、私立】大學校院等分類；學校體系係指【大學校院、技專校院、宗教研修學院】等；學校名稱係指【學校校名】。");
                    base.ExplainList.Add("2.", "本表「轉學生」係指經轉學考試入學且已完成註冊之新轉入學生總數。");
                    base.ExplainList.Add("3.", "本表「延畢生」係指學士班超過各校學則所定之修業期限、碩士班(含碩士在職專班)自第3年起、博士班自第4年起應被列計為「延畢生」。");
                    base.ExplainList.Add("4.", "本表「全學年度均於國外之學生」係指本學期具正式學籍之在學生於調查(3月15日、10月15日)進行全學年度均於國外就讀之學生數。");
                    base.ExplainList.Add("5.", "資料統計時間：配合【大學校院校務資料庫】之「學2.學生就學情況統計表」及【全國技專校院校務基本資料庫】之「表4-2.各年級實際在學學生人數」、「表4-2-4.轉學生資料統計表」、「表4-2-7.全學年均於國外之在學學生人數資料表」、「表4-2-8.延畢生人數資料表」蒐集時間（每年3月15日、10月15日）統計；另本表100.10期不蒐集特殊專班資料。");
                    base.ExplainList.Add("6.", "101.10期新增蒐集「全學年度均於國外之學生」資料。");
                    break;
                case FormType.Detail:
                    base.ExplainList.Add("1.", "本表學校類型係指【公立、市立、私立】大學校院等分類；學校體系係指【大學校院、技專校院、宗教研修學院】等；學校名稱係指【學校校名】；單位名稱係指【學校系、所、學位學程之名稱】。");
                    base.ExplainList.Add("2.", "本表「轉學生」係指經轉學考試入學且已完成註冊之新轉入學生總數。");
                    base.ExplainList.Add("3.", "本表「延畢生」係指學士班超過各校學則所定之修業期限、碩士班(含碩士在職專班)自第3年起、博士班自第4年起應被列計為「延畢生」。");
                    base.ExplainList.Add("4.", "本表「全學年度均於國外之學生」係指本學期具正式學籍之在學生於調查(3月15日、10月15日)進行全學年度均於國外就讀之學生數。");
                    base.ExplainList.Add("5.", "本表「學制」係指【二專(日間)、二專(進修)、五專、學士班(日間)、學士班(進修)、碩士班(日間)、碩士在職專班、博士班】。");
                    base.ExplainList.Add("6.", "資料統計時間：配合【大學校院校務資料庫】之「學2.學生就學情況統計表」及【全國技專校院校務基本資料庫】之「表4-2.各年級實際在學學生人數」、「表4-2-4.轉學生資料統計表」、「表4-2-7.全學年均於國外之在學學生人數資料表」、「表4-2-8.延畢生人數資料表」蒐集時間（每年3月15日、10月15日）統計；另本表100.10期不蒐集特殊專班資料。");
                    base.ExplainList.Add("7.", "101.10期新增蒐集「全學年度均於國外之學生」資料。");
                    break;
            }
        }
    }

    public class Student3 : Statisticalform, FormField
    {
        public Student3(FormType Type)
            : base()
        {
            base.Table = "Student03";
            base.SumHeaderColumns = 12;
            base.DetailHeaderColumns = 15;
            base.SumSql = string.Format(@"SELECT YEAR,SEMESTER,UNIVERSITY_ID,UKIND,UTYPE
,D_1_COUNT,D_2_COUNT,D_3_COUNT
,SUM(ISNULL(D_7_COUNT,0))+SUM(ISNULL(D_8_COUNT,0)) AS D_6_COUNT
,SUM(ISNULL(D_7_COUNT,0))-SUM(ISNULL(D_9_COUNT,0)) AS D_7_COUNT
,SUM(ISNULL(D_8_COUNT,0))-SUM(ISNULL(D_10_COUNT,0)) AS D_8_COUNT
,(SUM(ISNULL(D_7_COUNT,0))-SUM(ISNULL(D_9_COUNT,0))) + (SUM(ISNULL(D_8_COUNT,0))-SUM(ISNULL(D_10_COUNT,0))) AS D_9_COUNT
,SUM(ISNULL(D_9_COUNT,0)) AS D_10_COUNT
,SUM(ISNULL(D_10_COUNT,0)) AS D_11_COUNT
,SUM(ISNULL(D_9_COUNT,0))+SUM(ISNULL(D_10_COUNT,0)) AS D_12_COUNT,
 ACTIVE
 FROM (
SELECT 
YEAR,SEMESTER,UNIVERSITY_ID,UKIND,UTYPE
,D_1_COUNT,D_2_COUNT,D_3_COUNT
,SUM(ISNULL(D_7_COUNT,0)) AS D_7_COUNT, SUM(ISNULL(D_8_COUNT,0)) AS D_8_COUNT
,SUM(ISNULL(D_9_COUNT,0)) AS D_9_COUNT,SUM(ISNULL(D_10_COUNT,0)) AS D_10_COUNT,ACTIVE
FROM (
SELECT 
RM.YEAR,RM.SEMESTER, UNIVERSITY_ID, U.UNIVERSITY_KIND AS UKIND, U.UNIVERSITY_TYPE AS UTYPE,
SL.DATA_NAME AS D_1_COUNT, SL1.DATA_NAME AS D_2_COUNT, UNIVERSITY_NAME AS D_3_COUNT
,CASE WHEN S1.GENDER = 'Male' THEN SUM(S1.COUNT) END AS D_7_COUNT
,CASE WHEN S1.GENDER = 'Female' THEN SUM(S1.COUNT) END AS D_8_COUNT
,0 AS D_9_COUNT,0 AS D_10_COUNT,S1.ACTIVE
FROM SYS_RPT_STUDENT1 S1
INNER JOIN SYS_RPT_MST AS RM ON RM.RPT_MST_KEY = S1.RPT_MST_KEY
INNER JOIN SYS_B_UNIVERSITY AS U ON S1.UNIVERSITY_KEY = U.UNIVERSITY_KEY
INNER JOIN SSYS_COMBOBOX_LIST AS SL ON UPPER(U.UNIVERSITY_KIND) = SL.DATA_ID AND SL.DATA_TYPE = 'BUILD_TYPE' 
INNER JOIN SSYS_COMBOBOX_LIST AS SL1 ON U.UNIVERSITY_TYPE = SL1.DATA_ID AND SL1.DATA_TYPE = 'UNIVERSITY_TYPE'
INNER JOIN SYS_SYSTEM_DET AS SD ON S1.DEP_DET_KEY = SD.SYSTEM_DET_KEY
INNER JOIN SYS_HEIP_EDU_SYSTEM AS HES ON SD.SCHOOL_SYSTEM = HES.BASIC_EDU_SYSTEM
WHERE S1.STATUS = 'Normal' AND S1.ACTIVE IN( 'Y','N') AND U.ACTIVE = 'Y' and sd.SCHOOL_SYSTEM not in ('TNB1', 'TNB4')
GROUP BY YEAR, U.UNIVERSITY_ID,U.UNIVERSITY_NAME,U.UNIVERSITY_KIND
,U.UNIVERSITY_TYPE,SL.DATA_NAME,SL1.DATA_NAME,S1.GENDER,RM.SEMESTER,S1.ACTIVE) A
GROUP BY YEAR,UNIVERSITY_ID,UKIND,UTYPE,D_1_COUNT,D_2_COUNT,D_3_COUNT,SEMESTER,ACTIVE

UNION 

SELECT 
YEAR,SEMESTER,UNIVERSITY_ID,UKIND,UTYPE
,D_1_COUNT,D_2_COUNT,D_3_COUNT
,SUM(ISNULL(D_7_COUNT,0)) AS D_7_COUNT,SUM(ISNULL(D_8_COUNT,0)) AS D_8_COUNT
,SUM(ISNULL(D_9_COUNT,0)) AS D_9_COUNT, SUM(ISNULL(D_10_COUNT,0)) AS D_10_COUNT
,ACTIVE
FROM (
	SELECT 
	RM.YEAR,RM.SEMESTER, UNIVERSITY_ID, U.UNIVERSITY_KIND AS UKIND
	, CASE U.UNIVERSITY_TYPE WHEN 'Rel' THEN 'Reg' ELSE U.UNIVERSITY_TYPE END AS UTYPE
	,SL.DATA_NAME AS D_1_COUNT
	, CASE SL1.DATA_NAME WHEN '宗教研修學院' THEN '一般大學' ELSE SL1.DATA_NAME END AS D_2_COUNT
	, UNIVERSITY_NAME AS D_3_COUNT
	,0 AS D_7_COUNT,0 AS D_8_COUNT
	,CASE WHEN S15.GENDER = 'Male' THEN SUM(S15.COUNT) END AS D_9_COUNT
	,CASE WHEN S15.GENDER = 'Female' THEN SUM(S15.COUNT) END AS D_10_COUNT
	,S15.ACTIVE
	FROM SYS_RPT_STUDENT15 S15
	INNER JOIN SYS_RPT_MST AS RM ON RM.RPT_MST_KEY = S15.RPT_MST_KEY
	INNER JOIN SYS_B_UNIVERSITY AS U ON S15.UNIVERSITY_KEY = U.UNIVERSITY_KEY
	INNER JOIN SSYS_COMBOBOX_LIST AS SL ON UPPER(U.UNIVERSITY_KIND) = SL.DATA_ID AND SL.DATA_TYPE = 'BUILD_TYPE' 
	INNER JOIN SSYS_COMBOBOX_LIST AS SL1 ON U.UNIVERSITY_TYPE = SL1.DATA_ID AND SL1.DATA_TYPE = 'UNIVERSITY_TYPE'
	INNER JOIN SYS_SYSTEM_DET AS SD ON S15.DEP_DET_ID = SD.SYSTEM_DET_KEY
	INNER JOIN SYS_HEIP_EDU_SYSTEM AS HES ON SD.SCHOOL_SYSTEM = HES.BASIC_EDU_SYSTEM
	WHERE S15.ACTIVE IN( 'Y','N') AND U.ACTIVE = 'Y' and sd.SCHOOL_SYSTEM not in ('TNB1', 'TNB4')
	GROUP BY YEAR, U.UNIVERSITY_ID,U.UNIVERSITY_NAME,U.UNIVERSITY_KIND
	,U.UNIVERSITY_TYPE,SL.DATA_NAME,SL1.DATA_NAME,S15.GENDER,RM.SEMESTER,S15.ACTIVE) A
	GROUP BY YEAR,UNIVERSITY_ID,UKIND,UTYPE,D_1_COUNT,D_2_COUNT,D_3_COUNT,SEMESTER,ACTIVE
) B
WHERE UTYPE NOT IN ('Air','Mil')
GROUP BY YEAR,SEMESTER,UNIVERSITY_ID,UKIND,UTYPE,D_1_COUNT,D_2_COUNT,D_3_COUNT,ACTIVE
ORDER BY YEAR,SEMESTER,UNIVERSITY_ID");
            base.DetailSql = string.Format(@"SELECT YEAR,SEMESTER,UNIVERSITY_ID,UKIND,UTYPE,DEP_DET_TYPE,SUBSTRING(DEPARTMENT_ID,1,4) AS CLASS_ID
,D_1_COUNT,D_2_COUNT,D_3_COUNT,DEPARTMENT_ID,D_4_COUNT,D_5_COUNT
,SUM(ISNULL(D_7_COUNT,0))+SUM(ISNULL(D_8_COUNT,0)) AS D_6_COUNT
,SUM(ISNULL(D_7_COUNT,0))-SUM(ISNULL(D_9_COUNT,0)) AS D_7_COUNT
,SUM(ISNULL(D_8_COUNT,0))-SUM(ISNULL(D_10_COUNT,0)) AS D_8_COUNT
,(SUM(ISNULL(D_7_COUNT,0))-SUM(ISNULL(D_9_COUNT,0))) + (SUM(ISNULL(D_8_COUNT,0))-SUM(ISNULL(D_10_COUNT,0))) AS D_9_COUNT
,SUM(ISNULL(D_9_COUNT,0)) AS D_10_COUNT
,SUM(ISNULL(D_10_COUNT,0)) AS D_11_COUNT
,SUM(ISNULL(D_9_COUNT,0))+SUM(ISNULL(D_10_COUNT,0)) AS D_12_COUNT,
ACTIVE
 FROM (
SELECT 
YEAR,SEMESTER,UNIVERSITY_ID,UKIND,UTYPE,DEP_DET_TYPE, CASE WHEN DEPARTMENT_ID IS NULL THEN '統計處編碼中' ELSE SUBSTRING(DEPARTMENT_ID, 1, 5) END as DEPARTMENT_ID
,D_1_COUNT,D_2_COUNT,D_3_COUNT,D_4_COUNT,D_5_COUNT
,SUM(ISNULL(D_7_COUNT,0)) AS D_7_COUNT, SUM(ISNULL(D_8_COUNT,0)) AS D_8_COUNT
,SUM(ISNULL(D_9_COUNT,0)) AS D_9_COUNT,SUM(ISNULL(D_10_COUNT,0)) AS D_10_COUNT
,ACTIVE
FROM (
	SELECT 
	RM.YEAR,RM.SEMESTER, UNIVERSITY_ID, U.UNIVERSITY_KIND AS UKIND, CASE U.UNIVERSITY_TYPE WHEN 'Rel' THEN 'Reg' ELSE U.UNIVERSITY_TYPE END AS UTYPE, HES.HEIP_EDU_SYSTEM AS DEP_DET_TYPE, S1.ISCED_ID AS DEPARTMENT_ID,
	SL.DATA_NAME AS D_1_COUNT, CASE SL1.DATA_NAME WHEN '宗教研修學院' THEN '一般大學' ELSE SL1.DATA_NAME END AS D_2_COUNT, UNIVERSITY_NAME AS D_3_COUNT
	, DEPARTMENT_KEY AS D_4_COUNT
	, HES.HEIP_EDU_SYSTEM_NAME AS D_5_COUNT 
	,CASE WHEN S1.GENDER = 'Male' THEN SUM(S1.COUNT) END AS D_7_COUNT
	,CASE WHEN S1.GENDER = 'Female' THEN SUM(S1.COUNT) END AS D_8_COUNT
	,0 AS D_9_COUNT,0 AS D_10_COUNT,S1.ACTIVE
	FROM SYS_RPT_STUDENT1 S1
	INNER JOIN SYS_RPT_MST AS RM ON RM.RPT_MST_KEY = S1.RPT_MST_KEY
	INNER JOIN SYS_B_UNIVERSITY AS U ON S1.UNIVERSITY_KEY = U.UNIVERSITY_KEY
	INNER JOIN SSYS_COMBOBOX_LIST AS SL ON UPPER(U.UNIVERSITY_KIND) = SL.DATA_ID AND SL.DATA_TYPE = 'BUILD_TYPE' 
	INNER JOIN SSYS_COMBOBOX_LIST AS SL1 ON U.UNIVERSITY_TYPE = SL1.DATA_ID AND SL1.DATA_TYPE = 'UNIVERSITY_TYPE'
	INNER JOIN SYS_SYSTEM_DET AS SD ON S1.DEP_DET_KEY = SD.SYSTEM_DET_KEY
	INNER JOIN SYS_HEIP_EDU_SYSTEM AS HES ON SD.SCHOOL_SYSTEM = HES.BASIC_EDU_SYSTEM
	WHERE S1.STATUS = 'Normal' AND S1.ACTIVE IN( 'Y','N') AND U.ACTIVE = 'Y' and sd.SCHOOL_SYSTEM not in ('TNB1', 'TNB4')
	GROUP BY RM.YEAR,RM.SEMESTER, U.UNIVERSITY_ID,U.UNIVERSITY_NAME,U.UNIVERSITY_KIND
	,U.UNIVERSITY_TYPE,HES.HEIP_EDU_SYSTEM,HES.HEIP_EDU_SYSTEM_NAME,S1.ISCED_ID,S1.DEPARTMENT_KEY
	,SL.DATA_NAME,SL1.DATA_NAME,S1.GENDER,S1.ACTIVE
) A
GROUP BY YEAR,SEMESTER,UNIVERSITY_ID,UKIND,UTYPE,DEP_DET_TYPE,DEPARTMENT_ID,D_1_COUNT,D_2_COUNT,D_3_COUNT,D_4_COUNT,D_5_COUNT,ACTIVE

UNION 

SELECT 
YEAR,SEMESTER,UNIVERSITY_ID,UKIND,UTYPE,DEP_DET_TYPE, CASE WHEN DEPARTMENT_ID IS NULL THEN '統計處編碼中' ELSE SUBSTRING(DEPARTMENT_ID, 1, 5) END as DEPARTMENT_ID
,D_1_COUNT,D_2_COUNT,D_3_COUNT,D_4_COUNT,D_5_COUNT
,SUM(ISNULL(D_7_COUNT,0)) AS D_7_COUNT,SUM(ISNULL(D_8_COUNT,0)) AS D_8_COUNT
,SUM(ISNULL(D_9_COUNT,0)) AS D_9_COUNT, SUM(ISNULL(D_10_COUNT,0)) AS D_10_COUNT
,ACTIVE
FROM (
	SELECT 
	RM.YEAR,RM.SEMESTER, UNIVERSITY_ID, U.UNIVERSITY_KIND AS UKIND, CASE U.UNIVERSITY_TYPE WHEN 'Rel' THEN 'Reg' ELSE U.UNIVERSITY_TYPE END AS UTYPE, HES.HEIP_EDU_SYSTEM AS DEP_DET_TYPE, S15.ISCED_ID AS DEPARTMENT_ID,
	SL.DATA_NAME AS D_1_COUNT, CASE SL1.DATA_NAME WHEN '宗教研修學院' THEN '一般大學' ELSE SL1.DATA_NAME END AS D_2_COUNT, UNIVERSITY_NAME AS D_3_COUNT
	, DEPARTMENT_NAME AS D_4_COUNT
	, HES.HEIP_EDU_SYSTEM_NAME AS D_5_COUNT 
	,0 AS D_7_COUNT,0 AS D_8_COUNT
	,CASE WHEN S15.GENDER = 'Male' THEN SUM(S15.COUNT) END AS D_9_COUNT
	,CASE WHEN S15.GENDER = 'Female' THEN SUM(S15.COUNT) END AS D_10_COUNT
	,S15.ACTIVE
	FROM SYS_RPT_STUDENT15 S15
	INNER JOIN SYS_RPT_MST AS RM ON RM.RPT_MST_KEY = S15.RPT_MST_KEY
	INNER JOIN SYS_B_UNIVERSITY AS U ON S15.UNIVERSITY_KEY = U.UNIVERSITY_KEY
	INNER JOIN SSYS_COMBOBOX_LIST AS SL ON UPPER(U.UNIVERSITY_KIND) = SL.DATA_ID AND SL.DATA_TYPE = 'BUILD_TYPE' 
	INNER JOIN SSYS_COMBOBOX_LIST AS SL1 ON U.UNIVERSITY_TYPE = SL1.DATA_ID AND SL1.DATA_TYPE = 'UNIVERSITY_TYPE'
	INNER JOIN SYS_SYSTEM_DET AS SD ON S15.DEP_DET_ID = SD.SYSTEM_DET_KEY
	INNER JOIN SYS_HEIP_EDU_SYSTEM AS HES ON SD.SCHOOL_SYSTEM = HES.BASIC_EDU_SYSTEM
	WHERE S15.ACTIVE IN( 'Y','N') AND U.ACTIVE = 'Y' and sd.SCHOOL_SYSTEM not in ('TNB1', 'TNB4')
	GROUP BY YEAR, U.UNIVERSITY_ID,U.UNIVERSITY_NAME,U.UNIVERSITY_KIND
	,U.UNIVERSITY_TYPE,HES.HEIP_EDU_SYSTEM,HES.HEIP_EDU_SYSTEM_NAME,S15.DEPARTMENT_NAME,S15.ISCED_ID
	,SL.DATA_NAME,SL1.DATA_NAME,S15.GENDER,RM.SEMESTER,S15.ACTIVE) A
	GROUP BY YEAR,SEMESTER,UNIVERSITY_ID,UKIND,UTYPE,DEP_DET_TYPE,DEPARTMENT_ID,D_1_COUNT,D_2_COUNT,D_3_COUNT,D_4_COUNT,D_5_COUNT,ACTIVE
) B
where UTYPE not in ('mil','air')
GROUP BY YEAR,SEMESTER,UNIVERSITY_ID,UKIND,UTYPE,DEP_DET_TYPE,DEPARTMENT_ID
,D_1_COUNT,D_2_COUNT,D_3_COUNT,D_4_COUNT,D_5_COUNT,ACTIVE
ORDER BY YEAR,SEMESTER, UNIVERSITY_ID,DEPARTMENT_ID");
            base.Formtype = Type;
            base.DataBind();
        }
        public override void BeginCreateSumResult(ref DataTable dt)
        {
            ArrayList objlist = new ArrayList();
            var BuildTypes = (from Distinct in base.FilterDataTable.AsEnumerable()
                              group Distinct by
                              new
                              {
                                  D_1_COUNT = Distinct.Field<string>("D_1_COUNT"),
                                  D_2_COUNT = Distinct.Field<string>("D_2_COUNT")
                              } into g
                              select new
                              {
                                  D_1_COUNT = g.Key.D_1_COUNT.ToString() + g.Key.D_2_COUNT.ToString(),
                              }).Distinct();

            foreach (var obj in BuildTypes)
            {
                objlist.Add(obj.D_1_COUNT);
            }
            string D_1_COUNT = string.Join("、", objlist.ToArray());
            switch (Formtype)
            {
                case FormType.Sum:
                    dt = (from row in base.FilterDataTable.AsEnumerable()
                          group row by
                          new
                          {
                              YEAR = row.Field<int>("YEAR"),
                              SEMESTER = row.Field<int>("SEMESTER")
                          } into g
                          orderby g.Key.YEAR
                          select new
                          {
                              YEAR = g.Key.YEAR.ToString(),
                              SEMESTER = g.Key.SEMESTER.ToString(),
                              D_1_COUNT = D_1_COUNT,
                              D_7_COUNT = g.Sum(x => double.Parse(x["D_7_COUNT"].ToString())),
                              D_8_COUNT = g.Sum(x => double.Parse(x["D_8_COUNT"].ToString())),
                              D_9_COUNT = g.Sum(x => double.Parse(x["D_9_COUNT"].ToString())),
                              D_10_COUNT = g.Sum(x => double.Parse(x["D_10_COUNT"].ToString())),
                              D_11_COUNT = g.Sum(x => double.Parse(x["D_11_COUNT"].ToString())),
                              D_12_COUNT = g.Sum(x => double.Parse(x["D_12_COUNT"].ToString()))

                          }).AsDataTable();
                    break;
                case FormType.Detail:
                    dt = (from row in base.FilterDataTable.AsEnumerable()
                          group row by
                          new
                          {
                              YEAR = row.Field<int>("YEAR"),
                              SEMESTER = row.Field<int>("SEMESTER")
                          } into g
                          orderby g.Key.YEAR
                          select new
                          {
                              YEAR = g.Key.YEAR.ToString(),
                              D_1_COUNT = D_1_COUNT,
                              SEMESTER = g.Key.SEMESTER.ToString(),
                              D_7_COUNT = g.Sum(x => double.Parse(x["D_7_COUNT"].ToString())),
                              D_8_COUNT = g.Sum(x => double.Parse(x["D_8_COUNT"].ToString())),
                              D_9_COUNT = g.Sum(x => double.Parse(x["D_9_COUNT"].ToString())),
                              D_10_COUNT = g.Sum(x => double.Parse(x["D_10_COUNT"].ToString())),
                              D_11_COUNT = g.Sum(x => double.Parse(x["D_11_COUNT"].ToString())),
                              D_12_COUNT = g.Sum(x => double.Parse(x["D_12_COUNT"].ToString()))

                          }).AsDataTable();
                    break;
            }
            base.BeginCreateSumResult(ref dt);
        }
        public IQueryable<Table> PagerResult()
        {
            throw new NotImplementedException();
        }
        public override void CreateExplainList()
        {
            base.CreateExplainList();
            switch (base.Formtype)
            {
                case FormType.Sum:
                    base.ExplainList.Add("1.", "本表學校類型係指【公立、市立、私立】大學校院等分類；學校體系係指【大學校院、技專校院、宗教研修學院】等；學校名稱係指【學校校名】。");
                    base.ExplainList.Add("2.", "本表「正式學籍在學學生人數」係指具備正式學籍之在學學生總人數，亦由「學生類1-1.正式學籍在學學生人數統計表」之「總計」匯入。");
                    base.ExplainList.Add("3.", "本表「一般修業年限內之學生數」係指依據學校學制所訂定之一般修業年限內之學生人數。");
                    base.ExplainList.Add("4.", "本表「延修生學生」係指超過各學制別之規訂「一般修業年限以上」之學生數。");
                    base.ExplainList.Add("5.", "資料統計時間：配合【大學校院校務資料庫】之「基本資料6.學校「學制」基本資料表」、「學1.一般生實際在學學生人數表」及【全國技專校院校務基本資料庫】之「表4-2.各年級實際在學學生人數」蒐集時間（每年3月15日、10月15日）統計；另本表100.10期不蒐集特殊專班資料。");
                    break;
                case FormType.Detail:
                    base.ExplainList.Add("1.", "本表學校類型係指【公立、市立、私立】大學校院等分類；學校體系係指【大學校院、技專校院、宗教研修學院】等；學校名稱係指【學校校名】。");
                    base.ExplainList.Add("2.", "本表「學制」係指【二專(日間)、二專(進修)、五專、學士班(日間)、學士班(進修)、碩士班(日間)、碩士在職專班、博士班】。");
                    base.ExplainList.Add("3.", "本表「正式學籍在學學生人數」係指具備正式學籍之在學學生總人數，亦由「學生類1-1.正式學籍在學學生人數統計表」之「總計」匯入。");
                    base.ExplainList.Add("4.", "本表「一般修業年限內之學生數」係指依據學校學制所訂定之一般修業年限內之學生人數。");
                    base.ExplainList.Add("5.", "本表「延修生學生」係指超過各學制別之規訂「一般修業年限以上」之學生數。");
                    base.ExplainList.Add("6.", "資料統計時間：配合【大學校院校務資料庫】之「基本資料6.學校「學制」基本資料表」、「學1.一般生實際在學學生人數表」及【全國技專校院校務基本資料庫】之「表4-2.各年級實際在學學生人數」蒐集時間（每年3月15日、10月15日）統計；另本表100.10期不蒐集特殊專班資料。");
                    break;
            }
        }
    }

    public class Student4 : Statisticalform, FormField
    {
        public Student4(FormType Type)
            : base()
        {
            base.Table = "Student04";
            base.SumHeaderColumns = 9;
            base.DetailHeaderColumns = 15;
            base.SumSql = string.Format(@"SELECT
YEAR,UNIVERSITY_ID,UKIND,UTYPE
,UNIVERSITY_KIND AS D_1_COUNT,UNIVERSITY_TYPE AS D_2_COUNT,UNIVERSITY_NAME AS D_3_COUNT
,SUM(MALE_COUNT) AS D_9_COUNT
,SUM(FEMALE_COUNT) AS D_10_COUNT
,SUM(TOTAL_COUNT) AS D_11_COUNT
,ACTIVE
FROM sys_rpt_aboriginal_student_stat 
where utype not in ('Air','Mil')
GROUP BY
YEAR,UNIVERSITY_ID,UKIND,UTYPE
,UNIVERSITY_KIND,UNIVERSITY_TYPE,UNIVERSITY_NAME, ACTIVE
ORDER BY UNIVERSITY_ID,YEAR");
            base.DetailSql = string.Format(@"select
YEAR,UKIND,UTYPE,UNIVERSITY_ID,CLASS_ID,GRADE_ID AS GRADE,SYSTEM_ID AS DEP_DET_TYPE,RACE_ID AS RACE
,UNIVERSITY_KIND AS D_1_COUNT,UNIVERSITY_TYPE AS D_2_COUNT,UNIVERSITY_NAME AS D_3_COUNT
,DEPARTMENT_ID, DEPARTMENT_NAME AS D_5_COUNT,SYSTEM_NAME AS D_6_COUNT
,SYSTEM_NAME AS D_6_COUNT,GRADE_NAME AS D_7_COUNT,RACE_NAME AS D_8_COUNT
,SUM(MALE_COUNT) AS D_9_COUNT
,SUM(FEMALE_COUNT) AS D_10_COUNT
,SUM(TOTAL_COUNT) AS D_11_COUNT
,ACTIVE
from sys_rpt_aboriginal_student_stat 
where utype not in ('Air','Mil')
GROUP BY 
ACTIVE,YEAR,UKIND,UTYPE,UNIVERSITY_ID,CLASS_ID,GRADE_ID,SYSTEM_ID,RACE_ID
,UNIVERSITY_KIND,UNIVERSITY_TYPE,UNIVERSITY_NAME
,DEPARTMENT_ID, DEPARTMENT_NAME,SYSTEM_NAME
,SYSTEM_NAME,GRADE_NAME,RACE_NAME,SYSTEM_SORTING_CODE
ORDER BY YEAR, UNIVERSITY_ID, DEPARTMENT_ID,GRADE_ID,RACE_ID,SYSTEM_SORTING_CODE");
//            base.DetailSql = string.Format(@"SELECT
//YEAR,UNIVERSITY_ID,UKIND,UTYPE,CLASS_ID,GRADE,STATIC_DNS,STATIC_LV,RACE,
//D_1_COUNT,D_2_COUNT,D_3_COUNT,DEPARTMENT_ID,D_5_COUNT,D_6_COUNT,D_7_COUNT,D_8_COUNT,
//D_9_COUNT
//,SUM(D_10_COUNT) AS D_10_COUNT,SUM(D_11_COUNT) AS D_11_COUNT,SUM(D_12_COUNT) AS D_12_COUNT
//, ACTIVE
//FROM SYS_RPT_S3_SUM_VIEW 
//where UTYPE not in ('Air')
//GROUP BY
//YEAR,UNIVERSITY_ID,UKIND,UTYPE,CLASS_ID,GRADE,STATIC_DNS,STATIC_LV,RACE,
//D_1_COUNT,D_2_COUNT,D_3_COUNT,DEPARTMENT_ID,D_5_COUNT,D_6_COUNT,D_7_COUNT,D_8_COUNT,
//D_9_COUNT,ACTIVE
//ORDER BY UNIVERSITY_ID,YEAR,CLASS_ID,GRADE");
            base.Formtype = Type;
            base.DataBind();
        }
        public override void BeginCreateSumResult(ref DataTable dt)
        {
            dt = (from row in base.FilterDataTable.AsEnumerable()
                  group row by
                  new
                  {
                      YEAR = row.Field<int>("YEAR"),

                  } into g
                  orderby g.Key.YEAR
                  select new
                  {
                      YEAR = g.Key.YEAR.ToString(),
                      D_1_COUNT = string.Empty,
                      D_9_COUNT = g.Sum(x => double.Parse(x["D_9_COUNT"].ToString())),
                      D_10_COUNT = g.Sum(x => double.Parse(x["D_10_COUNT"].ToString())),
                      D_11_COUNT = g.Sum(x => double.Parse(x["D_11_COUNT"].ToString()))

                  }).AsDataTable();
            base.BeginCreateSumResult(ref dt);
        }
        public IQueryable<Table> PagerResult()
        {
            throw new NotImplementedException();
        }
        public override void CreateExplainList()
        {
            base.CreateExplainList();
            switch (base.Formtype)
            {
                case FormType.Sum:
                    base.ExplainList.Add("1.", "本表學校類型係指【公立、市立、私立】大學校院等分類；學校體系係指【大學校院、技專校院、宗教研修學院】等；學校名稱係指【學校校名】。");
                    base.ExplainList.Add("2.", "本表「原住民學生」係指依據「原住民身分法」具有原住民身分之學生，包括山地原住民及平地原住民。");
                    base.ExplainList.Add("3.", "資料統計時間：配合【大學校院校務資料庫】之「學3.原住民學生資料統計表」及【全國技專校院校務基本資料庫】之「表4-2-1.原住民學生各年級實際在學學生人數」蒐集時間（每年10月15日）統計，且資料由【教育部統計處】提供；本表100.10期不蒐集特殊專班資料。");
                    break;
                case FormType.Detail:
                    base.ExplainList.Add("1.", "本表學校類型係指【公立、市立、私立】大學校院等分類；學校體系係指【大學校院、技專校院、宗教研修學院】等；學校名稱係指【學校校名】；單位名稱係指【學校系、所、學位學程之名稱】。");
                    base.ExplainList.Add("2.", "本表「日夜別」係指【日間部、夜間部、進修部暑期班/暑期在職專班、第二部、進修學士班、在職專班】等。");
                    base.ExplainList.Add("3.", "本表「等級別」係指【博士、碩士、大學四年制(或四技)、大學二年制(或二技)、學士後第二專長學士班(4+X)、二專、五專】等。");
                    base.ExplainList.Add("4.", "本表原住民學生「族籍別」係指【阿美族；泰雅族；排灣族；布農族；卑南族；鄒(曹)族；魯凱族；賽夏族；雅美族；邵族；噶瑪蘭族；太魯閣族；撒奇萊雅族；賽德克族；其他】等。");
                    base.ExplainList.Add("5.", "本表「原住民學生」係指依據「原住民身分法」具有原住民身分之學生，包括山地原住民及平地原住民。");
                    base.ExplainList.Add("6.", "資料統計時間：配合【大學校院校務資料庫】之「學3.原住民學生資料統計表」及【全國技專校院校務基本資料庫】之「表4-2-1.原住民學生各年級實際在學學生人數」蒐集時間（每年10月15日）統計，且資料由【教育部統計處】提供；本表100.10期不蒐集特殊專班資料。");
                    break;
            }
        }
    }

    public class Student5 : Statisticalform, FormField
    {
        public Student5(FormType Type)
            : base()
        {
            base.Table = "Student05";
            base.SumHeaderColumns = 9;
            base.DetailHeaderColumns = 14;
            base.SumSql = string.Format(@"SELECT
YEAR,SEMESTER,UNIVERSITY_ID,UKIND,UTYPE,STATUS AS FILTER1,
D_1_COUNT,D_2_COUNT,D_3_COUNT,D_8_COUNT
,SUM(D_10_COUNT + D_13_COUNT) AS D_10_COUNT,SUM(D_11_COUNT + D_14_COUNT) AS D_11_COUNT,
SUM(D_16_COUNT) AS D_12_COUNT
, ACTIVE
FROM SYS_RPT_S4_SUM_VIEW
WHERE UTYPE NOT IN ('AIR') and DEP_DET_TYPE not in ('TNB1', 'TNB4')
--WHERE GRADE >0
GROUP BY
YEAR,SEMESTER,UNIVERSITY_ID,UKIND,UTYPE
,STATUS,D_1_COUNT,D_2_COUNT,D_3_COUNT,D_8_COUNT, ACTIVE
ORDER BY
UNIVERSITY_ID,YEAR,SEMESTER");
            base.DetailSql = string.Format(@"SELECT
YEAR,SEMESTER,UNIVERSITY_ID,UKIND,UTYPE,CLASS_ID,GRADE,HEIP_EDU_SYSTEM AS DEP_DET_TYPE,NATION,STATUS AS FILTER1,
D_1_COUNT,D_2_COUNT,D_3_COUNT,DEPARTMENT_ID,D_5_COUNT,HEIP_EDU_SYSTEM_NAME AS D_6_COUNT,D_7_COUNT,D_8_COUNT,D_9_COUNT,SUM(D_10_COUNT + D_13_COUNT) AS D_10_COUNT,SUM(D_11_COUNT + D_14_COUNT) AS D_11_COUNT,
SUM(D_16_COUNT) AS D_12_COUNT, S4.ACTIVE
FROM SYS_RPT_S4_SUM_VIEW S4
JOIN SSYS_COMBOBOX_LIST SN ON S4.HEIP_EDU_SYSTEM = SN.DATA_ID AND SN.DATA_TYPE = 'EDU_SYSTEM'
WHERE UTYPE NOT IN ('AIR') and DEP_DET_TYPE not in ('TNB1', 'TNB4')
--WHERE GRADE >0
GROUP BY
YEAR,SEMESTER,UNIVERSITY_ID,UKIND,UTYPE,CLASS_ID,GRADE,HEIP_EDU_SYSTEM,NATION,STATUS,DEPARTMENT_ID
,D_1_COUNT,D_2_COUNT,D_3_COUNT,D_5_COUNT,HEIP_EDU_SYSTEM_NAME,D_7_COUNT,D_8_COUNT,D_9_COUNT, S4.ACTIVE,SORTING_CODE
ORDER BY UNIVERSITY_ID,YEAR,SEMESTER,CLASS_ID,SORTING_CODE,GRADE");
            base.Formtype = Type;
            base.DataBind();
        }
        public override void BeginCreateSumResult(ref DataTable dt)
        {
            dt = (from row in base.FilterDataTable.AsEnumerable()
                  group row by
                  new
                  {
                      YEAR = row.Field<int>("YEAR"),
                      SEMESTER = row.Field<int>("SEMESTER")
                  } into g
                  orderby g.Key.YEAR
                  select new
                  {
                      YEAR = g.Key.YEAR.ToString(),
                      SEMESTER = g.Key.SEMESTER.ToString(),
                      D_1_COUNT = string.Empty,
                      D_10_COUNT = g.Sum(x => double.Parse(x["D_10_COUNT"].ToString())),
                      D_11_COUNT = g.Sum(x => double.Parse(x["D_11_COUNT"].ToString())),
                      D_12_COUNT = g.Sum(x => double.Parse(x["D_12_COUNT"].ToString()))

                  }).AsDataTable();
            base.BeginCreateSumResult(ref dt);
        }
        public IQueryable<Table> PagerResult()
        {
            throw new NotImplementedException();
        }
        public override void CreateExplainList()
        {
            base.CreateExplainList();
            switch (base.Formtype)
            {
                case FormType.Sum:
                    base.ExplainList.Add("1.", "本表學校類型係指【公立、市立、私立】大學校院等分類；學校體系係指【大學校院、技專校院、宗教研修學院】等；學校名稱係指【學校校名】。");
                    base.ExplainList.Add("2.", "本表蒐集對象為教育部核定各校可招收【僑生；港澳生；大陸地區來臺學生】來台就學之名額，不包括以「雙聯學制入學之學生數」。");
                    base.ExplainList.Add("3.", "本表僑生、港澳生、大陸地區來臺學生入學應依以下規範及方式入學：");
                    base.ExplainList.Add("3-1", "僑生：係指符合「僑生回國就學及輔導辦法」第2條規定申請入學之僑生資格，並具正式學籍者。");
                    base.ExplainList.Add("3-2", "港澳生：係指依「香港澳門居民來臺就學辦法」申請入學之港澳學生，並具正式學籍者。");
                    base.ExplainList.Add("3-3", "大陸地區來臺學生：係指依「大陸地區人民來臺就讀專科以上學校辦法」申請入學之大陸地區學生，並具正式學籍者。");
                    base.ExplainList.Add("4.", "資料統計時間：配合【大學校院校務資料庫】之「學4.僑生、港澳生及大陸地區來臺學生資料統計表」及【全國技專校院校務基本資料庫】之「表4-2-3.外國學生、僑生、港澳生、陸生資料統計表」蒐集時間（每年3月15日、10月15日）統計，另「大陸地區來臺學生」資料由【大學校院招收大陸地區學生聯合招生委員會】提供；另本表100.10期不蒐集特殊專班資料。");
                    break;
                case FormType.Detail:
                    base.ExplainList.Add("1.", "本表學校類型係指【公立、市立、私立】大學校院等分類；學校體系係指【大學校院、技專校院、宗教研修學院】等；學校名稱係指【學校校名】。");
                    base.ExplainList.Add("2.", "本表「學制」係指【二專(日間)、二專(進修)、五專、學士班(日間)、學士班(進修)、碩士班(日間)、碩士在職專班、博士班】。");
                    base.ExplainList.Add("3.", "本表蒐集對象為教育部核定各校可招收【僑生；港澳生；大陸地區來臺學生】來台就學之名額，不包括以「雙聯學制入學之學生數」。");
                    base.ExplainList.Add("4.", "本表「僑居地國別(中文)/地區」係指僑生、港澳生、大陸地區來臺學生之【僑居地國別(中文)/地區】之中文名稱。");
                    base.ExplainList.Add("5.", "本表僑生、港澳生、大陸地區來臺學生入學應依以下規範及方式入學：");
                    base.ExplainList.Add("5-1", "僑生：係指符合「僑生回國就學及輔導辦法」第2條規定申請入學之僑生資格，並具正式學籍者。");
                    base.ExplainList.Add("5-2", "港澳生：係指依「香港澳門居民來臺就學辦法」申請入學之港澳學生，並具正式學籍者。");
                    base.ExplainList.Add("5-3", "大陸地區來臺學生：係指依「大陸地區人民來臺就讀專科以上學校辦法」申請入學之大陸地區學生，並具正式學籍者。");
                    base.ExplainList.Add("6.", "資料統計時間：配合【大學校院校務資料庫】之「學4.僑生、港澳生及大陸地區來臺學生資料統計表」及【全國技專校院校務基本資料庫】之「表4-2-3.外國學生、僑生、港澳生、陸生資料統計表」蒐集時間（每年3月15日、10月15日）統計，另「大陸地區來臺學生」資料由【大學校院招收大陸地區學生聯合招生委員會】提供；另本表100.10期不蒐集特殊專班資料。");
                    break;
            }
        }
    }

    public class Student6 : Statisticalform, FormField
    {
        public Student6(FormType Type)
            : base()
        {
            base.Table = "Student06";
            base.SumHeaderColumns = 14;
            base.DetailHeaderColumns = 20;
            base.SumSql = string.Format(@"SELECT
YEAR,SEMESTER,UNIVERSITY_ID,UKIND,UTYPE
,UNIVERSITY_KIND AS D_1_COUNT
,UNIVERSITY_TYPE AS D_2_COUNT
,UNIVERSITY_NAME AS D_3_COUNT
,SUM(FOREIGN_MALE) AS D_10_COUNT
,SUM(FOREIGN_FEMALE) AS D_11_COUNT
,SUM(FOREIGN_TOTAL) AS D_12_COUNT
,SUM(ABORAD_MALE) AS D_13_COUNT
,SUM(ABORAD_FEMALE) AS D_14_COUNT
,SUM(ABORAD_TOTAL) AS D_15_COUNT
,SUM(DOMESTIC_MALE) AS D_16_COUNT
,SUM(DOMESTIC_FEMALE) AS D_17_COUNT
,SUM(DOMESTIC_TOTAL) AS D_18_COUNT
,ACTIVE
FROM sys_rpt_foreign_student_stat
WHERE UTYPE NOT IN ('AIR')
GROUP BY
YEAR,SEMESTER,UNIVERSITY_ID,UKIND,UTYPE,UNIVERSITY_KIND,UNIVERSITY_TYPE,UNIVERSITY_NAME, ACTIVE
ORDER BY UNIVERSITY_ID,YEAR,SEMESTER");
//            base.SumSql = string.Format(@"SELECT
//YEAR,SEMESTER,UNIVERSITY_ID,UKIND,UTYPE,
//D_1_COUNT,D_2_COUNT,D_3_COUNT,
//SUM(D_10_COUNT) AS D_10_COUNT,SUM(D_11_COUNT) AS D_11_COUNT,SUM(D_12_COUNT) AS D_12_COUNT,SUM(D_13_COUNT) AS D_13_COUNT,SUM(D_14_COUNT) AS D_14_COUNT,
//SUM(D_15_COUNT) AS D_15_COUNT,SUM(D_16_COUNT) AS D_16_COUNT,SUM(D_17_COUNT) AS D_17_COUNT,SUM(D_18_COUNT) AS D_18_COUNT, ACTIVE
//FROM SYS_RPT_S7_SUM_VIEW
//WHERE UTYPE NOT IN ('AIR')
//GROUP BY
//YEAR,SEMESTER,UNIVERSITY_ID,UKIND,UTYPE,D_1_COUNT,D_2_COUNT,D_3_COUNT, ACTIVE
//ORDER BY UNIVERSITY_ID,YEAR,SEMESTER");
            base.DetailSql = string.Format(@"select
YEAR,SEMESTER,UNIVERSITY_ID,UKIND,UTYPE,CLASS_ID,GRADE_ID AS GRADE,SYSTEM_ID AS DEP_DET_TYPE
,ISLAND AS STATE,NATION_ID AS NATION
,UNIVERSITY_KIND AS D_1_COUNT
,UNIVERSITY_TYPE AS D_2_COUNT
,UNIVERSITY_NAME AS D_3_COUNT
,DEPARTMENT_ID
,DEPARTMENT_NAME AS D_5_COUNT
,SYSTEM_NAME AS D_6_COUNT
,GRADE_NAME AS D_7_COUNT
,ISLAND_NAME AS D_8_COUNT
,NATION_NAME AS D_9_COUNT
,SUM(FOREIGN_MALE) AS D_10_COUNT
,SUM(FOREIGN_FEMALE) AS D_11_COUNT
,SUM(FOREIGN_TOTAL) AS D_12_COUNT
,SUM(ABORAD_MALE) AS D_13_COUNT
,SUM(ABORAD_FEMALE) AS D_14_COUNT
,SUM(ABORAD_TOTAL) AS D_15_COUNT
,SUM(DOMESTIC_MALE) AS D_16_COUNT
,SUM(DOMESTIC_FEMALE) AS D_17_COUNT
,SUM(DOMESTIC_TOTAL) AS D_18_COUNT
,ACTIVE
from sys_rpt_foreign_student_stat
GROUP BY
YEAR,SEMESTER,UNIVERSITY_ID,UKIND,UTYPE,CLASS_ID,GRADE_ID,SYSTEM_ID,ISLAND,NATION_ID
,UNIVERSITY_KIND,UNIVERSITY_TYPE,UNIVERSITY_NAME,DEPARTMENT_ID
,DEPARTMENT_NAME,SYSTEM_NAME,GRADE_NAME,ISLAND_NAME,NATION_NAME,ACTIVE,SYSTEM_SORTING_CODE
ORDER BY YEAR,SEMESTER,UNIVERSITY_ID,DEPARTMENT_ID,SYSTEM_SORTING_CODE,GRADE_NAME,NATION_ID");
//            base.DetailSql = string.Format(@"SELECT
//YEAR,SEMESTER,UNIVERSITY_ID,UKIND,UTYPE,CLASS_ID,GRADE,STATIC_LV,FILTER AS STATE, NATION,
//D_1_COUNT,D_2_COUNT,D_3_COUNT,DEPARTMENT_ID,D_5_COUNT,D_6_COUNT,D_7_COUNT,D_8_COUNT,D_9_COUNT,
//SUM(D_10_COUNT) AS D_10_COUNT,SUM(D_11_COUNT) AS D_11_COUNT,SUM(D_12_COUNT) AS D_12_COUNT,SUM(D_13_COUNT) AS D_13_COUNT,SUM(D_14_COUNT) AS D_14_COUNT,SUM(D_15_COUNT) AS D_15_COUNT,SUM(D_16_COUNT) AS D_16_COUNT,SUM(D_17_COUNT) AS D_17_COUNT,SUM(D_18_COUNT) AS D_18_COUNT
//, ACTIVE
//FROM SYS_RPT_S7_SUM_VIEW
//WHERE UTYPE NOT IN ('AIR')
//GROUP BY
//YEAR,SEMESTER,UNIVERSITY_ID,UKIND,UTYPE,DEPARTMENT_ID,CLASS_ID,GRADE,STATIC_LV,FILTER, NATION,
//D_1_COUNT,D_2_COUNT,D_3_COUNT,D_5_COUNT,D_6_COUNT,D_7_COUNT,D_8_COUNT,D_9_COUNT,ACTIVE
//ORDER BY UNIVERSITY_ID,YEAR,SEMESTER,DEPARTMENT_ID
//,CASE STATIC_LV
// WHEN 'B' THEN 1
// WHEN 'M' THEN 2
// WHEN 'D' THEN 3
// END
//,GRADE,NATION");
            base.Formtype = Type;
            base.DataBind();
        }
        public override void BeginCreateSumResult(ref DataTable dt)
        {
            dt = (from row in base.FilterDataTable.AsEnumerable()
                  group row by
                  new
                  {
                      YEAR = row.Field<int>("YEAR"),
                      SEMESTER = row.Field<int>("SEMESTER")
                  } into g
                  orderby g.Key.YEAR
                  select new
                  {
                      YEAR = g.Key.YEAR.ToString(),
                      SEMESTER = g.Key.SEMESTER.ToString(),
                      D_1_COUNT = string.Empty,
                      D_10_COUNT = g.Sum(x => double.Parse(x["D_10_COUNT"].ToString())),
                      D_11_COUNT = g.Sum(x => double.Parse(x["D_11_COUNT"].ToString())),
                      D_12_COUNT = g.Sum(x => double.Parse(x["D_12_COUNT"].ToString())),
                      D_13_COUNT = g.Sum(x => double.Parse(x["D_13_COUNT"].ToString())),
                      D_14_COUNT = g.Sum(x => double.Parse(x["D_14_COUNT"].ToString())),
                      D_15_COUNT = g.Sum(x => double.Parse(x["D_15_COUNT"].ToString())),
                      D_16_COUNT = g.Sum(x => double.Parse(x["D_16_COUNT"].ToString())),
                      D_17_COUNT = g.Sum(x => double.Parse(x["D_17_COUNT"].ToString())),
                      D_18_COUNT = g.Sum(x => double.Parse(x["D_18_COUNT"].ToString()))

                  }).AsDataTable();
            base.BeginCreateSumResult(ref dt);
        }
        public IQueryable<Table> PagerResult()
        {
            throw new NotImplementedException();
        }
        public override void CreateExplainList()
        {
            base.CreateExplainList();
            switch (base.Formtype)
            {
                case FormType.Sum:
                    base.ExplainList.Add("1.", "本表學校類型係指【公立、市立、私立】大學校院等分類；學校體系係指【大學校院、技專校院、宗教研修學院】等；學校名稱係指【學校校名】。");
                    base.ExplainList.Add("2.", "本表「依就學辦法來臺之外國學生人數」係指未具僑生身份，且不具中華民國國籍，依「外國學生來臺就學辦法」申請入學，並具正式學籍者。");
                    base.ExplainList.Add("3.", "本表「境外專班外國學生人數」係指教育部核定設立之境外專班外國學生人數。");
                    base.ExplainList.Add("4.", "本表「在臺雙聯學制外國學生人數」係指國內各大學校院透過與國外大學建立學術合作關係簽訂合作合約，並符合「大學辦理國外學歷採認辦法」之相關規定者，且於二校當地修習學分數，累計須各達獲頒學位所需總學分數之1/3以上，同時符合「大學辦理國外學歷採認辦法」第9條第3項修讀期間之規定，並由二校各頒或共頒合乎各校所遵行之教育法令之學位（本欄位僅統計來臺進行雙聯學制之外國學生數）。");
                    base.ExplainList.Add("5.", "資料統計時間：配合【大學校院校務資料庫】之「學5.外國學生資料統計表」及【全國技專校院校務基本資料庫】之「表4-2-3 外國學生、僑生、港澳生、陸生資料統計表」、「表4-12.雙聯學制學生人數統計表」蒐集時間（每年3月15日、10月15日）統計，且資料由【教育部統計處及國際及兩岸教育司】提供；另本表100.10期不蒐集特殊專班資料。");
                    break;
                case FormType.Detail:
                    base.ExplainList.Add("1.", "本表學校類型係指【公立、市立、私立】大學校院等分類；學校體系係指【大學校院、技專校院、宗教研修學院】等；學校名稱係指【學校校名】。");
                    base.ExplainList.Add("2.", "本表「等級別」係指【二專、五專、學士後第二專長學士班(4+X)、大學二年制(或二技) 、大學四年制(或四技) 、碩士、博士】等。");
                    base.ExplainList.Add("3.", "本表「洲別、國別(地區)」係指學生所屬之洲別、國別(地區)之中文名稱。");
                    base.ExplainList.Add("4.", "本表「依就學辦法來臺之外國學生人數」係指未具僑生身份，且不具中華民國國籍，依「外國學生來臺就學辦法」申請入學，並具正式學籍者。");
                    base.ExplainList.Add("5.", "本表「境外專班外國學生人數」係指教育部核定設立之境外專班外國學生人數。");
                    base.ExplainList.Add("6.", "本表「在臺雙聯學制外國學生人數」係指國內各大學校院透過與國外大學建立學術合作關係簽訂合作合約，並符合「大學辦理國外學歷採認辦法」之相關規定者，且於二校當地修習學分數，累計須各達獲頒學位所需總學分數之1/3以上，同時符合「大學辦理國外學歷採認辦法」第9條第3項修讀期間之規定，並由二校各頒或共頒合乎各校所遵行之教育法令之學位（本欄位僅統計來臺進行雙聯學制之外國學生數）。");
                    base.ExplainList.Add("7.", "資料統計時間：配合【大學校院校務資料庫】之「學5.外國學生資料統計表」及【全國技專校院校務基本資料庫】之「表4-2-3 外國學生、僑生、港澳生、陸生資料統計表」、「表4-12.雙聯學制學生人數統計表」蒐集時間（每年3月15日、10月15日）統計，且資料由【教育部統計處及國際及兩岸教育司】提供；另本表100.10期不蒐集特殊專班資料。");
                    break;
            }
        }
    }

    public class 外國學生人數統計表_以洲別國別統計 : Statisticalform, FormField
    {
        public 外國學生人數統計表_以洲別國別統計(FormType Type)
            : base()
        {
            base.Table = "外國學生人數統計表_以洲別國別統計";
            base.SumHeaderColumns = 17;
            base.DetailHeaderColumns = 19;
            base.SumSql = string.Format(@"select
YEAR,SEMESTER,UNIVERSITY_ID,UKIND,UTYPE,SYSTEM_ID AS DEP_DET_TYPE,ISLAND AS STATE,NATION_ID AS NATION
,UNIVERSITY_KIND AS D_1_COUNT
,UNIVERSITY_TYPE AS D_2_COUNT
,UNIVERSITY_NAME AS D_3_COUNT
,SYSTEM_NAME AS D_6_COUNT
,ISLAND_NAME AS D_8_COUNT
,NATION_NAME AS D_9_COUNT
,SUM(FOREIGN_MALE) AS D_10_COUNT
,SUM(FOREIGN_FEMALE) AS D_11_COUNT
,SUM(FOREIGN_TOTAL) AS D_12_COUNT
,SUM(ABORAD_MALE) AS D_13_COUNT
,SUM(ABORAD_FEMALE) AS D_14_COUNT
,SUM(ABORAD_TOTAL) AS D_15_COUNT
,SUM(DOMESTIC_MALE) AS D_16_COUNT
,SUM(DOMESTIC_FEMALE) AS D_17_COUNT
,SUM(DOMESTIC_TOTAL) AS D_18_COUNT
,ACTIVE
from sys_rpt_foreign_student_stat
GROUP BY
YEAR,SEMESTER,UNIVERSITY_ID,UKIND,UTYPE,ISLAND,NATION_ID,SYSTEM_ID
,UNIVERSITY_KIND,UNIVERSITY_TYPE,UNIVERSITY_NAME
,SYSTEM_NAME,ISLAND_NAME,NATION_NAME,SYSTEM_SORTING_CODE,ACTIVE
ORDER BY YEAR,SEMESTER,UNIVERSITY_ID,NATION_ID");
//            base.SumSql = string.Format(@"SELECT
//YEAR,SEMESTER,UNIVERSITY_ID,UKIND,UTYPE,DEP_DET_TYPE,FILTER1 AS STATE, NATION,
//D_1_COUNT,D_2_COUNT,D_3_COUNT,D_6_COUNT,D_8_COUNT,D_9_COUNT,
//SUM(D_10_COUNT) AS D_10_COUNT,SUM(D_11_COUNT) AS D_11_COUNT,SUM(D_12_COUNT) AS D_12_COUNT,SUM(D_13_COUNT) AS D_13_COUNT,SUM(D_14_COUNT) AS D_14_COUNT,SUM(D_15_COUNT) AS D_15_COUNT,SUM(D_16_COUNT) AS D_16_COUNT,SUM(D_17_COUNT) AS D_17_COUNT,SUM(D_18_COUNT) AS D_18_COUNT
//, ACTIVE
//FROM 
//(

//	--學15.外國生
//	  SELECT TOP (100) PERCENT 
//		YEAR
//		, SEMESTER
//		, UNIVERSITY_ID
//		, UKIND
//		, UTYPE
//		, Substring(DEPARTMENT_ID, 1, 2)               AS DID
//		, Substring(DEPARTMENT_ID, 1, 4)               AS DID1
//		, DEPARTMENT_ID
//		, GRADE
//		, DEP_DET_TYPE
//		, FILTER1
//		, dbo.Padleft(NATION, '0', 3)                  AS NATION
//		, UNIVERSITY_KIND                              AS D_1_COUNT
//		, UNIVERSITY_TYPE                              AS D_2_COUNT
//		, UNIVERSITY_NAME                              AS D_3_COUNT
//		, DEPARTMENT_NAME                              AS D_5_COUNT
//		, DEP_DET_NAME                                 AS D_6_COUNT
//		, GRADE                                        AS D_7_COUNT
//		, STATE                                        AS D_8_COUNT
//		, NAME                                         AS D_9_COUNT
//		, Sum(Isnull(F_Male, 0))                       AS D_10_COUNT
//		, Sum(Isnull(F_Female, 0))                     AS D_11_COUNT
//		, Sum(Isnull(F_Male, 0) + Isnull(F_Female, 0)) AS D_12_COUNT
//		, Sum(Isnull(A_Male, 0))                       AS D_13_COUNT
//		, Sum(Isnull(A_Female, 0))                     AS D_14_COUNT
//		, Sum(Isnull(A_Male, 0) + Isnull(A_Female, 0)) AS D_15_COUNT
//		, Sum(Isnull(D_Male, 0))                       AS D_16_COUNT
//		, Sum(Isnull(D_Female, 0))                     AS D_17_COUNT
//		, Sum(Isnull(D_Male, 0) + Isnull(D_Female, 0)) AS D_18_COUNT
//		, ACTIVE
//		, SORTING_CODE
//	  FROM
//		(SELECT
//		   RM.YEAR
//		   , RM.SEMESTER
//		   , U.UNIVERSITY_ID
//		   , U.UNIVERSITY_KIND            AS UKIND
//		   , CASE U.UNIVERSITY_TYPE WHEN 'Rel' THEN 'Reg' ELSE U.UNIVERSITY_TYPE END AS UTYPE
//		   , S4.DEPARTMENT_ID       
//		   , dbo.Padleft(S4.AREA, '0', 3) AS NATION
//		   , SYS_NATION.STATE             AS FILTER1
//		   , SL.DATA_NAME                 AS UNIVERSITY_KIND
//		   , CASE SL1.DATA_NAME WHEN '宗教研修學院' THEN '一般大學' ELSE SL1.DATA_NAME END AS UNIVERSITY_TYPE
//		   , U.UNIVERSITY_NAME
//		   , S4.DEPARTMENT_NAME
//		   --, SL2.DATA_NAME                AS DEP_DET_NAME
//		   , HES.HEIP_EDU_SYSTEM AS DEP_DET_TYPE, HES.HEIP_EDU_SYSTEM_NAME AS DEP_DET_NAME
//		   , S4.GRADE
//		   , SL3.DATA_NAME                AS STATE
//		   , SYS_NATION.NAME
//		   , CASE WHEN S4.ABROAD_KIND = 'Foreign' AND S4.GENDER = 'Male' THEN Sum(S4.COUNT) END AS F_Male
//		   , CASE WHEN S4.ABROAD_KIND = 'Foreign' AND S4.GENDER = 'Female' THEN Sum(S4.COUNT) END AS F_Female
//		   , CASE WHEN S4.ABROAD_KIND = 'Aborad' AND S4.GENDER = 'Male' THEN Sum(S4.COUNT) END AS A_Male
//		   , CASE WHEN S4.ABROAD_KIND = 'Aborad' AND S4.GENDER = 'Female' THEN Sum(S4.COUNT) END AS A_Female
//		   , CASE WHEN S4.ABROAD_KIND = 'Domestic' AND S4.GENDER = 'Male' THEN Sum(S4.COUNT) END AS D_Male
//		   , CASE WHEN S4.ABROAD_KIND = 'Domestic' AND S4.GENDER = 'Female' THEN Sum(S4.COUNT) END AS D_Female
//		   , S4.ACTIVE
//		   , HES.SORTING_CODE       
//		 FROM
//		   SYS_RPT_STUDENT4 S4
//		   INNER JOIN SYS_RPT_MST AS RM ON RM.RPT_MST_KEY = S4.RPT_MST_KEY
//		   JOIN SYS_B_UNIVERSITY U ON S4.UNIVERSITY_KEY = U.UNIVERSITY_KEY
//		   JOIN SSYS_COMBOBOX_LIST SL ON Upper(U.UNIVERSITY_KIND) = SL.DATA_ID AND SL.DATA_TYPE = 'BUILD_TYPE'
//		   JOIN SSYS_COMBOBOX_LIST SL1 ON U.UNIVERSITY_TYPE = SL1.DATA_ID AND SL1.DATA_TYPE = 'UNIVERSITY_TYPE'
//		   --JOIN SSYS_COMBOBOX_LIST SL2 ON S4. LEVEL = SL2.DATA_ID AND SL2.DATA_TYPE = 'STATIC_LEVEL'
//		   JOIN
//		   (
//			SELECT *
//			FROM
//			(
//				SELECT
//				SYSTEM_DET_KEY,SCHOOL_SYSTEM,LV,SYSTEM_NAME
//				, ROW_NUMBER() OVER(PARTITION BY LV ORDER BY SCHOOL_SYSTEM) AS SEQ
//				FROM SYS_SYSTEM_DET --where system_type = 'day' 
//			)A
//			WHERE A.SEQ=1 
//		   )SD ON S4.LEVEL = SD.LV
//		   JOIN  SYS_HEIP_EDU_SYSTEM AS HES ON SD.SCHOOL_SYSTEM = HES.BASIC_EDU_SYSTEM
//		   JOIN SYS_NATION ON dbo.Padleft(S4.AREA, '0', 3) = dbo.Padleft(SYS_NATION.NATION_ID, '0', 3)
//		   JOIN SSYS_COMBOBOX_LIST SL3 ON SYS_NATION.STATE = SL3.DATA_ID AND SL3.DATA_TYPE = 'STATE'
//		 WHERE  S4.GRADE NOT IN ( 'G' ) AND U.ACTIVE = 'Y'
//		 GROUP  BY
//		  RM.YEAR, RM.SEMESTER       , U.UNIVERSITY_ID       , U.UNIVERSITY_KIND       , U.UNIVERSITY_TYPE
//		   , S4.DEPARTMENT_ID        , dbo.Padleft(S4.AREA, '0', 3)       , SYS_NATION.STATE       , SL.DATA_NAME
//		   , SL1.DATA_NAME       , U.UNIVERSITY_NAME       , S4.DEPARTMENT_NAME  , HES.HEIP_EDU_SYSTEM, HES.HEIP_EDU_SYSTEM_NAME
//		   , S4.GRADE , SL3.DATA_NAME , SYS_NATION.NAME,ABROAD_KIND,GENDER, S4.ACTIVE, HES.SORTING_CODE) A
//	  GROUP  BY
//		YEAR, SEMESTER , UNIVERSITY_ID , UKIND, UTYPE, DEPARTMENT_ID
//		, GRADE, DEP_DET_TYPE , FILTER1 , NATION, UNIVERSITY_KIND
//		, UNIVERSITY_TYPE, UNIVERSITY_NAME, DEPARTMENT_NAME, DEP_DET_NAME
//		, GRADE, STATE, NAME, ACTIVE, SORTING_CODE
//	  ORDER  BY UNIVERSITY_ID, YEAR,DEPARTMENT_ID, SORTING_CODE,GRADE,NATION



//)SYS_RPT_S7_SUM_VIEW
//WHERE UTYPE NOT IN ('AIR')
//GROUP BY
//YEAR,SEMESTER,UNIVERSITY_ID,UKIND,UTYPE,DEP_DET_TYPE,FILTER1, NATION,
//D_1_COUNT,D_2_COUNT,D_3_COUNT,D_6_COUNT,D_8_COUNT,D_9_COUNT,ACTIVE,SORTING_CODE
//ORDER BY UNIVERSITY_ID,YEAR,SEMESTER,SORTING_CODE,NATION");
            base.DetailSql = string.Format(@"");
            base.Formtype = Type;
            base.DataBind();
        }
        public override void BeginCreateSumResult(ref DataTable dt)
        {
            dt = (from row in base.FilterDataTable.AsEnumerable()
                  group row by
                  new
                  {
                      YEAR = row.Field<int>("YEAR"),
                      SEMESTER = row.Field<int>("SEMESTER")
                  } into g
                  orderby g.Key.YEAR
                  select new
                  {
                      YEAR = g.Key.YEAR.ToString(),
                      SEMESTER = g.Key.SEMESTER.ToString(),
                      D_1_COUNT = string.Empty,
                      D_10_COUNT = g.Sum(x => double.Parse(x["D_10_COUNT"].ToString())),
                      D_11_COUNT = g.Sum(x => double.Parse(x["D_11_COUNT"].ToString())),
                      D_12_COUNT = g.Sum(x => double.Parse(x["D_12_COUNT"].ToString())),
                      D_13_COUNT = g.Sum(x => double.Parse(x["D_13_COUNT"].ToString())),
                      D_14_COUNT = g.Sum(x => double.Parse(x["D_14_COUNT"].ToString())),
                      D_15_COUNT = g.Sum(x => double.Parse(x["D_15_COUNT"].ToString())),
                      D_16_COUNT = g.Sum(x => double.Parse(x["D_16_COUNT"].ToString())),
                      D_17_COUNT = g.Sum(x => double.Parse(x["D_17_COUNT"].ToString())),
                      D_18_COUNT = g.Sum(x => double.Parse(x["D_18_COUNT"].ToString()))

                  }).AsDataTable();
            base.BeginCreateSumResult(ref dt);
        }
        public IQueryable<Table> PagerResult()
        {
            throw new NotImplementedException();
        }
        public override void CreateExplainList()
        {
            base.CreateExplainList();
            switch (base.Formtype)
            {
                case FormType.Sum:
                    base.ExplainList.Add("1.", "本表學校類型係指【公立、市立、私立】大學校院等分類；學校體系係指【大學校院、技專校院、宗教研修學院】等；學校名稱係指【學校校名】。");
                    base.ExplainList.Add("2.", "本表「依就學辦法來臺之外國學生人數」係指未具僑生身份，且不具中華民國國籍，依「外國學生來臺就學辦法」申請入學，並具正式學籍者。");
                    base.ExplainList.Add("3.", "本表「境外專班外國學生人數」係指教育部核定設立之境外專班外國學生人數。");
                    base.ExplainList.Add("4.", "本表「在臺雙聯學制外國學生人數」係指國內各大學校院透過與國外大學建立學術合作關係簽訂合作合約，並符合「大學辦理國外學歷採認辦法」之相關規定者，且於二校當地修習學分數，累計須各達獲頒學位所需總學分數之1/3以上，同時符合「大學辦理國外學歷採認辦法」第9條第3項修讀期間之規定，並由二校各頒或共頒合乎各校所遵行之教育法令之學位（本欄位僅統計來臺進行雙聯學制之外國學生數）。");
                    base.ExplainList.Add("5.", "資料統計時間：配合【大學校院校務資料庫】之「學5.外國學生資料統計表」及【全國技專校院校務基本資料庫】之「表4-2-3 外國學生、僑生、港澳生、陸生資料統計表」、「表4-12.雙聯學制學生人數統計表」蒐集時間（每年3月15日、10月15日）統計，且資料由【教育部統計處及國際及兩岸教育司】提供；另本表100.10期不蒐集特殊專班資料。");
                    break;
                case FormType.Detail:
                    base.ExplainList.Add("1.", "本表學校類型係指【公立、市立、私立】大學校院等分類；學校體系係指【大學校院、技專校院、宗教研修學院】等；學校名稱係指【學校校名】。");
                    base.ExplainList.Add("2.", "本表「等級別」係指【二專、五專、學士後第二專長學士班(4+X)、大學二年制(或二技) 、大學四年制(或四技) 、碩士、博士】等。");
                    base.ExplainList.Add("3.", "本表「洲別、國別(地區)」係指學生所屬之洲別、國別(地區)之中文名稱。");
                    base.ExplainList.Add("4.", "本表「依就學辦法來臺之外國學生人數」係指未具僑生身份，且不具中華民國國籍，依「外國學生來臺就學辦法」申請入學，並具正式學籍者。");
                    base.ExplainList.Add("5.", "本表「境外專班外國學生人數」係指教育部核定設立之境外專班外國學生人數。");
                    base.ExplainList.Add("6.", "本表「在臺雙聯學制外國學生人數」係指國內各大學校院透過與國外大學建立學術合作關係簽訂合作合約，並符合「大學辦理國外學歷採認辦法」之相關規定者，且於二校當地修習學分數，累計須各達獲頒學位所需總學分數之1/3以上，同時符合「大學辦理國外學歷採認辦法」第9條第3項修讀期間之規定，並由二校各頒或共頒合乎各校所遵行之教育法令之學位（本欄位僅統計來臺進行雙聯學制之外國學生數）。");
                    base.ExplainList.Add("7.", "資料統計時間：配合【大學校院校務資料庫】之「學5.外國學生資料統計表」及【全國技專校院校務基本資料庫】之「表4-2-3 外國學生、僑生、港澳生、陸生資料統計表」、「表4-12.雙聯學制學生人數統計表」蒐集時間（每年3月15日、10月15日）統計，且資料由【教育部統計處及國際及兩岸教育司】提供；另本表100.10期不蒐集特殊專班資料。");
                    break;
            }
        }
    }

    public class Student7 : Statisticalform, FormField
    {
        public Student7(FormType Type)
            : base()
        {
            base.Table = "Student07";
            base.SumHeaderColumns = 19;
            base.DetailHeaderColumns = 25;
            base.SumSql = string.Format(@"SELECT
YEAR,SEMESTER,UNIVERSITY_ID,UKIND,UTYPE,
D_1_COUNT,D_2_COUNT,D_3_COUNT,
SUM(D_11_COUNT) AS D_11_COUNT,
SUM(D_12_COUNT) AS D_12_COUNT,SUM(D_13_COUNT) AS D_13_COUNT,SUM(D_14_COUNT) AS D_14_COUNT,SUM(D_15_COUNT) AS D_15_COUNT,
SUM(D_16_COUNT) AS D_16_COUNT,SUM(D_17_COUNT) AS D_17_COUNT,
SUM(D_18_COUNT) AS D_18_COUNT,SUM(D_19_COUNT) AS D_19_COUNT,SUM(D_20_COUNT) AS D_20_COUNT,
SUM(D_21_COUNT) AS D_21_COUNT,SUM(D_22_COUNT) AS D_22_COUNT, ACTIVE
FROM SYS_RPT_S8_SUM_VIEW
WHERE UTYPE NOT IN ('AIR') and DEP_DET_TYPE not in ('TNB1', 'TNB4')
GROUP BY
YEAR,SEMESTER,UNIVERSITY_ID,UKIND,UTYPE,D_1_COUNT,D_2_COUNT,D_3_COUNT, ACTIVE
ORDER BY UNIVERSITY_ID, YEAR,SEMESTER");
            base.DetailSql = string.Format(@"SELECT
YEAR,SEMESTER,UNIVERSITY_ID,UKIND,UTYPE,CLASS_ID,HEIP_EDU_SYSTEM AS DEP_DET_TYPE,NATION,DEGREE AS FILTER1,
D_1_COUNT,D_2_COUNT,D_3_COUNT,D_4_COUNT,DEPARTMENT_ID,D_5_COUNT,HEIP_EDU_SYSTEM_NAME AS D_6_COUNT,D_7_COUNT,D_8_COUNT,D_9_COUNT,D_10_COUNT,
SUM(D_11_COUNT) AS D_11_COUNT,SUM(D_12_COUNT) AS D_12_COUNT,SUM(D_13_COUNT) AS D_13_COUNT,SUM(D_14_COUNT) AS D_14_COUNT,SUM(D_15_COUNT) AS D_15_COUNT,SUM(D_16_COUNT) AS D_16_COUNT,SUM(D_17_COUNT) AS D_17_COUNT
,SUM(D_18_COUNT) AS D_18_COUNT,SUM(D_19_COUNT) AS D_19_COUNT,SUM(D_20_COUNT) AS D_20_COUNT,
SUM(D_21_COUNT) AS D_21_COUNT,SUM(D_22_COUNT) AS D_22_COUNT
, S8.ACTIVE
FROM SYS_RPT_S8_SUM_VIEW S8
JOIN SSYS_COMBOBOX_LIST SN ON S8.HEIP_EDU_SYSTEM = SN.DATA_ID AND SN.DATA_TYPE = 'EDU_SYSTEM'
WHERE UTYPE NOT IN ('AIR') and DEP_DET_TYPE not in ('TNB1', 'TNB4')
GROUP BY
YEAR,SEMESTER,UNIVERSITY_ID,UKIND,UTYPE,DEPARTMENT_ID,CLASS_ID,HEIP_EDU_SYSTEM,NATION,DEGREE,
D_1_COUNT,D_2_COUNT,D_3_COUNT,D_4_COUNT,D_5_COUNT,HEIP_EDU_SYSTEM_NAME,D_7_COUNT,D_8_COUNT,D_9_COUNT,D_10_COUNT, S8.ACTIVE,SORTING_CODE
ORDER BY UNIVERSITY_ID, YEAR,SEMESTER,DEPARTMENT_ID,SORTING_CODE");
            base.Formtype = Type;
            base.DataBind();
        }
        public override void BeginCreateSumResult(ref DataTable dt)
        {
            dt = (from row in base.FilterDataTable.AsEnumerable()
                  group row by
                  new
                  {
                      YEAR = row.Field<int>("YEAR"),
                      SEMESTER = row.Field<int>("SEMESTER")

                  } into g
                  orderby g.Key.YEAR
                  select new
                  {
                      YEAR = g.Key.YEAR.ToString(),
                      SEMESTER = g.Key.SEMESTER.ToString(),
                      D_1_COUNT = string.Empty,
                      D_11_COUNT = g.Sum(x => double.Parse(x["D_11_COUNT"].ToString())),
                      D_12_COUNT = g.Sum(x => double.Parse(x["D_12_COUNT"].ToString())),
                      D_13_COUNT = g.Sum(x => double.Parse(x["D_13_COUNT"].ToString())),
                      D_14_COUNT = g.Sum(x => double.Parse(x["D_14_COUNT"].ToString())),
                      D_15_COUNT = g.Sum(x => double.Parse(x["D_15_COUNT"].ToString())),
                      D_16_COUNT = g.Sum(x => double.Parse(x["D_16_COUNT"].ToString())),
                      D_17_COUNT = g.Sum(x => double.Parse(x["D_17_COUNT"].ToString())),
                      D_18_COUNT = g.Sum(x => double.Parse(x["D_18_COUNT"].ToString())),
                      D_19_COUNT = g.Sum(x => double.Parse(x["D_19_COUNT"].ToString())),
                      D_20_COUNT = g.Sum(x => double.Parse(x["D_20_COUNT"].ToString())),
                      D_21_COUNT = g.Sum(x => double.Parse(x["D_21_COUNT"].ToString())),
                      D_22_COUNT = g.Sum(x => double.Parse(x["D_22_COUNT"].ToString()))

                  }).AsDataTable();
            base.BeginCreateSumResult(ref dt);
        }
        public IQueryable<Table> PagerResult()
        {
            throw new NotImplementedException();
        }
        public override void CreateExplainList()
        {
            base.CreateExplainList();
            switch (base.Formtype)
            {
                case FormType.Sum:
                    base.ExplainList.Add("1.", "本表學校類型係指【公立、市立、私立】大學校院等分類；學校體系係指【大學校院、技專校院、宗教研修學院】等；學校名稱係指【學校校名】。");
                    base.ExplainList.Add("2.", "本表「雙聯學制」係指國內各大學校院透過與國外大學建立學術合作關係簽訂合作合約，並符合「大學辦理國外學歷採認辦法」之相關規定者，且於二校當地修習學分數，累計須各達獲頒學位所需總學分數之1/3以上，同時符合「大學辦理國外學歷採認辦法」第9條第3項修讀期間之規定，並由二校各頒或共頒合乎各校所遵行之教育法令之學位。凡有雙聯學制合作關係，亦即與國外學校簽訂有學術合作計畫或協議(包括締結姊妹校)者，亦請學校填列相關合作明細資料，若無學生數，學生數則為0。");
                    base.ExplainList.Add("3.", "本表「修讀學生數」係指本國學生與對方學校學生之修讀學生人數。");
                    base.ExplainList.Add("4.", "本表「已取得學位之累計學生數」係指學校開始設立雙聯學制班別以來，已依相關合約協議完成學業並獲得學位之「本國學生」與「對方學校學生」累計學生數。");
                    base.ExplainList.Add("5.", "學生修讀人數為【0】之統計情況，則代表學校所簽訂的雙聯學制協議書係以「校」為單位，且暫無修讀學生數者。");
                    base.ExplainList.Add("6.", "資料統計時間：配合【大學校院校務資料庫】之「學6.雙聯學制學生人數統計表」及【全國技專校院校務基本資料庫】之「表4-12.雙聯學制學生人數統計表」蒐集時間（每年3月及10月統計前一學期資料）統計；另本表100.10期不蒐集特殊專班資料。");
                    break;
                case FormType.Detail:
                    base.ExplainList.Add("1.", "本表學校類型係指【公立、市立、私立】大學校院等分類；學校體系係指【大學校院、技專校院、宗教研修學院】等；學校名稱係指【學校校名】；單位名稱係指【學校系、所、學位學程之名稱】。");
                    base.ExplainList.Add("2.", "本表「學制」係指【二專(日間)、二專(進修)、五專、學士班(日間)、學士班(進修)、碩士班(日間)、碩士在職專班、博士班】。");
                    base.ExplainList.Add("3.", "本表「合作學校國別（地區）」係指學校雙聯學制之合作學校之國家（地區）別。");
                    base.ExplainList.Add("4.", "本表「雙聯學制」係指國內各大學校院透過與國外大學建立學術合作關係簽訂合作合約，並符合「大學辦理國外學歷採認辦法」之相關規定者，且於二校當地修習學分數，累計須各達獲頒學位所需總學分數之1/3以上，同時符合「大學辦理國外學歷採認辦法」第9條第3項修讀期間之規定，並由二校各頒或共頒合乎各校所遵行之教育法令之學位。凡有雙聯學制合作關係，亦即與國外學校簽訂有學術合作計畫或協議(包括締結姊妹校)者，亦請學校填列相關合作明細資料，若無學生數，學生數則為0。");
                    base.ExplainList.Add("5.", "本表「授予學位」係指學生經由原學校與國外他校之雙聯學制之合作，完成學業取得學位之類別，可區分為【副學士、學士、碩士、博士、副學士及學士、學士及碩士、碩士及博士、學士及碩士及博士】等。");
                    base.ExplainList.Add("6.", "本表「修讀學生數」係指本國學生與對方學校學生之修讀學生人數。");
                    base.ExplainList.Add("7.", "本表「已取得學位之累計學生數」係指學校開始設立雙聯學制班別以來，已依相關合約協議完成學業並獲得學位之「本國學生」與「對方學校學生」累計學生數。");
                    base.ExplainList.Add("8.", "學生修讀人數為【0】之統計情況，則代表學校所簽訂的雙聯學制協議書係以「校」為單位，且暫無修讀學生數者。");
                    base.ExplainList.Add("9.", "資料統計時間：配合【大學校院校務資料庫】之「學6.雙聯學制學生人數統計表」及【全國技專校院校務基本資料庫】之「表4-12.雙聯學制學生人數統計表」蒐集時間（每年3月及10月統計前一學期資料）統計；另本表100.10期不蒐集特殊專班資料。");

                    break;
            }
        }
    }

    public class 雙聯學制學生人數統計表_以洲別國別統計 : Statisticalform, FormField
    {
        public 雙聯學制學生人數統計表_以洲別國別統計(FormType Type)
            : base()
        {
            base.Table = "雙聯學制學生人數統計表_以洲別國別統計";
            base.SumHeaderColumns = 20;
            base.DetailHeaderColumns = 24;
            base.SumSql = string.Format(@"SELECT
YEAR,SEMESTER,UNIVERSITY_ID,UKIND,UTYPE,HEIP_EDU_SYSTEM AS DEP_DET_TYPE, SYS_NATION.STATE AS STATE,NATION,
D_1_COUNT,D_2_COUNT,D_3_COUNT,HEIP_EDU_SYSTEM_NAME AS D_6_COUNT, SL3.DATA_NAME AS D_5_COUNT,D_7_COUNT,
SUM(D_11_COUNT) AS D_11_COUNT,SUM(D_12_COUNT) AS D_12_COUNT,SUM(D_13_COUNT) AS D_13_COUNT,SUM(D_14_COUNT) AS D_14_COUNT,SUM(D_15_COUNT) AS D_15_COUNT,SUM(D_16_COUNT) AS D_16_COUNT,SUM(D_17_COUNT) AS D_17_COUNT
,SUM(D_18_COUNT) AS D_18_COUNT,SUM(D_19_COUNT) AS D_19_COUNT,SUM(D_20_COUNT) AS D_20_COUNT,
SUM(D_21_COUNT) AS D_21_COUNT,SUM(D_22_COUNT) AS D_22_COUNT
, S8.ACTIVE
FROM SYS_RPT_S8_SUM_VIEW S8
JOIN SSYS_COMBOBOX_LIST SN ON S8.HEIP_EDU_SYSTEM = SN.DATA_ID AND SN.DATA_TYPE = 'EDU_SYSTEM'
JOIN SYS_NATION ON dbo.Padleft(S8.NATION, '0', 3) = dbo.Padleft(SYS_NATION.NATION_ID, '0', 3)
JOIN SSYS_COMBOBOX_LIST SL3 ON SYS_NATION.STATE = SL3.DATA_ID AND SL3.DATA_TYPE = 'STATE'
WHERE UTYPE NOT IN ('AIR') and DEP_DET_TYPE not in ('TNB1', 'TNB4')
GROUP BY
YEAR,SEMESTER,UNIVERSITY_ID,UKIND,UTYPE,HEIP_EDU_SYSTEM,NATION,
D_1_COUNT,D_2_COUNT,D_3_COUNT,HEIP_EDU_SYSTEM_NAME,D_7_COUNT, S8.ACTIVE
,SL3.DATA_NAME,SYS_NATION.STATE
ORDER BY UNIVERSITY_ID, YEAR,SEMESTER,STATE,NATION");
            base.DetailSql = string.Format(@"");
            base.Formtype = Type;
            base.DataBind();
        }
        public override void BeginCreateSumResult(ref DataTable dt)
        {
            dt = (from row in base.FilterDataTable.AsEnumerable()
                  group row by
                  new
                  {
                      YEAR = row.Field<int>("YEAR"),
                      SEMESTER = row.Field<int>("SEMESTER")

                  } into g
                  orderby g.Key.YEAR
                  select new
                  {
                      YEAR = g.Key.YEAR.ToString(),
                      SEMESTER = g.Key.SEMESTER.ToString(),
                      D_1_COUNT = string.Empty,
                      D_11_COUNT = g.Sum(x => double.Parse(x["D_11_COUNT"].ToString())),
                      D_12_COUNT = g.Sum(x => double.Parse(x["D_12_COUNT"].ToString())),
                      D_13_COUNT = g.Sum(x => double.Parse(x["D_13_COUNT"].ToString())),
                      D_14_COUNT = g.Sum(x => double.Parse(x["D_14_COUNT"].ToString())),
                      D_15_COUNT = g.Sum(x => double.Parse(x["D_15_COUNT"].ToString())),
                      D_16_COUNT = g.Sum(x => double.Parse(x["D_16_COUNT"].ToString())),
                      D_17_COUNT = g.Sum(x => double.Parse(x["D_17_COUNT"].ToString())),
                      D_18_COUNT = g.Sum(x => double.Parse(x["D_18_COUNT"].ToString())),
                      D_19_COUNT = g.Sum(x => double.Parse(x["D_19_COUNT"].ToString())),
                      D_20_COUNT = g.Sum(x => double.Parse(x["D_20_COUNT"].ToString())),
                      D_21_COUNT = g.Sum(x => double.Parse(x["D_21_COUNT"].ToString())),
                      D_22_COUNT = g.Sum(x => double.Parse(x["D_22_COUNT"].ToString()))

                  }).AsDataTable();
            base.BeginCreateSumResult(ref dt);
        }
        public IQueryable<Table> PagerResult()
        {
            throw new NotImplementedException();
        }
        public override void CreateExplainList()
        {
            base.CreateExplainList();
            switch (base.Formtype)
            {
                case FormType.Sum:
                    base.ExplainList.Add("1.", "本表學校類型係指【公立、市立、私立】大學校院等分類；學校體系係指【大學校院、技專校院、宗教研修學院】等；學校名稱係指【學校校名】。");
                    base.ExplainList.Add("2.", "本表「雙聯學制」係指國內各大學校院透過與國外大學建立學術合作關係簽訂合作合約，並符合「大學辦理國外學歷採認辦法」之相關規定者，且於二校當地修習學分數，累計須各達獲頒學位所需總學分數之1/3以上，同時符合「大學辦理國外學歷採認辦法」第9條第3項修讀期間之規定，並由二校各頒或共頒合乎各校所遵行之教育法令之學位。凡有雙聯學制合作關係，亦即與國外學校簽訂有學術合作計畫或協議(包括締結姊妹校)者，亦請學校填列相關合作明細資料，若無學生數，學生數則為0。");
                    base.ExplainList.Add("3.", "本表「修讀學生數」係指本國學生與對方學校學生之修讀學生人數。");
                    base.ExplainList.Add("4.", "本表「已取得學位之累計學生數」係指學校開始設立雙聯學制班別以來，已依相關合約協議完成學業並獲得學位之「本國學生」與「對方學校學生」累計學生數。");
                    base.ExplainList.Add("5.", "學生修讀人數為【0】之統計情況，則代表學校所簽訂的雙聯學制協議書係以「校」為單位，且暫無修讀學生數者。");
                    base.ExplainList.Add("6.", "資料統計時間：配合【大學校院校務資料庫】之「學6.雙聯學制學生人數統計表」及【全國技專校院校務基本資料庫】之「表4-12.雙聯學制學生人數統計表」蒐集時間（每年3月及10月統計前一學期資料）統計；另本表100.10期不蒐集特殊專班資料。");
                    break;
                case FormType.Detail:
                    break;
            }
        }
    }

    public class Student8 : Statisticalform, FormField
    {
        public Student8(FormType Type)
            : base()
        {
            base.Table = "Student08";
            base.SumHeaderColumns = 11;
            base.DetailHeaderColumns = 19;
            base.SumSql = string.Format(@"SELECT
YEAR,SEMESTER,UNIVERSITY_ID,UKIND,UTYPE,
D_1_COUNT,D_2_COUNT,D_3_COUNT,
SUM(D_11_COUNT) AS D_11_COUNT,SUM(D_12_COUNT) AS D_12_COUNT,SUM(D_13_COUNT) AS D_13_COUNT,SUM(D_14_COUNT) AS D_14_COUNT,SUM(D_15_COUNT) AS D_15_COUNT,SUM(D_16_COUNT) AS D_16_COUNT
, ACTIVE
FROM SYS_RPT_S9_SUM_VIEW
where (year <> 99 or utype not in ('tech')) AND UTYPE NOT IN ('AIR') and DEP_DET_TYPE not in ('TNB1', 'TNB4')
GROUP BY
YEAR,SEMESTER,UNIVERSITY_ID,UKIND,UTYPE,D_1_COUNT,D_2_COUNT,D_3_COUNT, ACTIVE
ORDER BY UNIVERSITY_ID, YEAR,SEMESTER");
            base.DetailSql = string.Format(@"SELECT
YEAR,SEMESTER,UNIVERSITY_ID,UKIND,UTYPE,CLASS_ID,HEIP_EDU_SYSTEM AS DEP_DET_TYPE,NATION,DateType AS FILTER1,
D_1_COUNT,D_2_COUNT,D_3_COUNT,ISNULL(D_4_COUNT,'該期未蒐集') AS D_4_COUNT,DEPARTMENT_ID,D_5_COUNT,HEIP_EDU_SYSTEM_NAME AS D_6_COUNT,D_7_COUNT,D_8_COUNT,D_9_COUNT,D_10_COUNT,
SUM(D_11_COUNT) AS D_11_COUNT,SUM(D_12_COUNT) AS D_12_COUNT,SUM(D_13_COUNT) AS D_13_COUNT,SUM(D_14_COUNT) AS D_14_COUNT,SUM(D_15_COUNT) AS D_15_COUNT,SUM(D_16_COUNT) AS D_16_COUNT
, S9.ACTIVE
FROM SYS_RPT_S9_SUM_VIEW S9
JOIN SSYS_COMBOBOX_LIST SN ON S9.HEIP_EDU_SYSTEM = SN.DATA_ID AND SN.DATA_TYPE = 'EDU_SYSTEM'
where (year <> 99 or utype not in ('tech')) AND UTYPE NOT IN ('AIR') and DEP_DET_TYPE not in ('TNB1', 'TNB4')
GROUP BY
YEAR,SEMESTER,UNIVERSITY_ID,UKIND,UTYPE,CLASS_ID,DEPARTMENT_ID,HEIP_EDU_SYSTEM,NATION,DateType,
D_1_COUNT,D_2_COUNT,D_3_COUNT,D_4_COUNT,D_5_COUNT,HEIP_EDU_SYSTEM_NAME,D_7_COUNT,D_8_COUNT,D_9_COUNT,D_10_COUNT, S9.ACTIVE,SORTING_CODE
ORDER BY UNIVERSITY_ID, YEAR,SEMESTER,DEPARTMENT_ID,SORTING_CODE");
            base.Formtype = Type;
            base.DataBind();
        }
        public override void BeginCreateSumResult(ref DataTable dt)
        {
            dt = (from row in base.FilterDataTable.AsEnumerable()
                  group row by
                  new
                  {
                      YEAR = row.Field<int>("YEAR"),
                      SEMESTER = row.Field<int>("SEMESTER")

                  } into g
                  orderby g.Key.YEAR
                  select new
                  {
                      YEAR = g.Key.YEAR.ToString(),
                      SEMESTER = g.Key.SEMESTER.ToString(),
                      D_1_COUNT = string.Empty,
                      D_11_COUNT = g.Sum(x => double.Parse(x["D_11_COUNT"].ToString())),
                      D_12_COUNT = g.Sum(x => double.Parse(x["D_12_COUNT"].ToString())),
                      D_13_COUNT = g.Sum(x => double.Parse(x["D_13_COUNT"].ToString())),
                      D_14_COUNT = g.Sum(x => double.Parse(x["D_14_COUNT"].ToString())),
                      D_15_COUNT = g.Sum(x => double.Parse(x["D_15_COUNT"].ToString())),
                      D_16_COUNT = g.Sum(x => double.Parse(x["D_16_COUNT"].ToString())),

                  }).AsDataTable();
            base.BeginCreateSumResult(ref dt);
        }
        public IQueryable<Table> PagerResult()
        {
            throw new NotImplementedException();
        }
        public override void CreateExplainList()
        {
            base.CreateExplainList();
            switch (base.Formtype)
            {
                case FormType.Sum:
                    base.ExplainList.Add("1.", "本表學校類型係指【公立、市立、私立】大學校院等分類；學校體系係指【大學校院、技專校院、宗教研修學院】等；學校名稱係指【學校校名】。");
                    base.ExplainList.Add("2.", "本表「外國非學位生同時在校內附設華語文中心就讀情形」係指來校之外國非學位生是否同時就讀校內附設華語文中心之人數。另本表不包括僅就讀於華語文中心者。");
                    base.ExplainList.Add("3.", "資料統計時間：配合【大學校院校務資料庫】之「學7.外國學生「非學位生」進修、交流統計表」及【全國技專校院校務基本資料庫】之「表4-13.外國學生「非學位生」進修、交流統計表」蒐集時間（每年3月及10月統計前一學期資料）統計；另本表100.10期不蒐集特殊專班資料。");
                    break;
                case FormType.Detail:
                    base.ExplainList.Add("1.", "本表學校類型係指【公立、市立、私立】大學校院等分類；學校體系係指【大學校院、技專校院、宗教研修學院】等；學校名稱係指【學校校名】；單位名稱係指【學校系、所、學位學程之名稱】。");
                    base.ExplainList.Add("2.", "本表「學制」係指【二專(日間)、二專(進修)、五專、學士班(日間)、學士班(進修)、碩士班(日間)、碩士在職專班、博士班】。");
                    base.ExplainList.Add("3.", "本表「對方學校國別(地區)」係指外國非學位生在原就讀學校之國家（地區）別。");
                    base.ExplainList.Add("4.", "本表「來臺進修、交流期間」係指外國非學位生來臺進修、交流之期間(不包含雙聯學制)。");
                    base.ExplainList.Add("4-1", "就讀一學年(含)以上(修讀學分者)。");
                    base.ExplainList.Add("4-2", "就讀一學年(含)以上(未修讀學分者)。");
                    base.ExplainList.Add("4-3", "就讀一學期(含)以上未滿一學年(修讀學分者)。");
                    base.ExplainList.Add("4-4", "就讀一學期(含)以上未滿一學年(未修讀學分者)。");
                    base.ExplainList.Add("4-5", "超過2個月(含)以上，但未滿一學期者(修讀學分者)。(100.10期為:就讀一學期以內(修讀學分者)。");
                    base.ExplainList.Add("4-6", "超過2個月(含)以上，但未滿一學期者(未修讀學分者)。(100.10期為:就讀一學期以內(修讀學分者)");
                    base.ExplainList.Add("4-7", "校方正式簽訂協議之短期研習或遊學團(修讀學分者)(包含寒暑假)。");
                    base.ExplainList.Add("4-8", "校方正式簽訂協議之短期研習或遊學團(未修讀學分者)(包含寒暑假)。");
                    base.ExplainList.Add("4-9", "個人身份選讀生。");
                    base.ExplainList.Add("4-10", "其他。");
                    base.ExplainList.Add("5.", "本表「外國非學位生同時在校內附設華語文中心就讀情形」係指來校之外國非學位生是否同時就讀校內附設華語文中心之人數。有關來臺進修、交流期間於暑期有跨學年度者，則以「來臺進修、交流開始日」為調查基準。另本表不包括僅就讀於華語文中心就讀者。");
                    base.ExplainList.Add("6.", "資料統計時間：配合【大學校院校務資料庫】之「學7.外國學生「非學位生」進修、交流統計表」及【全國技專校院校務基本資料庫】之「表4-13.外國學生「非學位生」進修、交流統計表」蒐集時間（每年3月及10月統計前一學期資料）統計；另本表100.10期不蒐集特殊專班資料。");
                    break;
            }
        }
    }

    public class 外國境外學生非學位生進修交流統計表_以洲別國別統計 : Statisticalform, FormField
    {
        public 外國境外學生非學位生進修交流統計表_以洲別國別統計(FormType Type)
            : base()
        {
            base.Table = "外國境外學生非學位生進修交流統計表_以洲別國別統計";
            base.SumHeaderColumns = 13;
            base.DetailHeaderColumns = 18;
            base.SumSql = string.Format(@"SELECT
YEAR,SEMESTER,UNIVERSITY_ID,UKIND,UTYPE, SYS_NATION.STATE AS STATE,NATION,
D_1_COUNT,D_2_COUNT,D_3_COUNT, SL3.DATA_NAME AS D_6_COUNT,D_7_COUNT,
SUM(D_11_COUNT) AS D_11_COUNT,SUM(D_12_COUNT) AS D_12_COUNT,SUM(D_13_COUNT) AS D_13_COUNT,SUM(D_14_COUNT) AS D_14_COUNT,SUM(D_15_COUNT) AS D_15_COUNT,SUM(D_16_COUNT) AS D_16_COUNT
, S9.ACTIVE
FROM SYS_RPT_S9_SUM_VIEW S9
JOIN SSYS_COMBOBOX_LIST SN ON S9.HEIP_EDU_SYSTEM = SN.DATA_ID AND SN.DATA_TYPE = 'EDU_SYSTEM'
JOIN SYS_NATION ON dbo.Padleft(S9.NATION, '0', 3) = dbo.Padleft(SYS_NATION.NATION_ID, '0', 3)
JOIN SSYS_COMBOBOX_LIST SL3 ON SYS_NATION.STATE = SL3.DATA_ID AND SL3.DATA_TYPE = 'STATE'
where (year <> 99 or utype not in ('tech')) AND UTYPE NOT IN ('AIR') and DEP_DET_TYPE not in ('TNB1', 'TNB4')
GROUP BY
YEAR,SEMESTER,UNIVERSITY_ID,UKIND,UTYPE,SYS_NATION.STATE,NATION,DateType,
D_1_COUNT,D_2_COUNT,D_3_COUNT,SL3.DATA_NAME,D_7_COUNT, S9.ACTIVE
ORDER BY UNIVERSITY_ID, YEAR,SEMESTER,NATION,STATE");
            base.DetailSql = string.Format(@"");
            base.Formtype = Type;
            base.DataBind();
        }
        public override void BeginCreateSumResult(ref DataTable dt)
        {
            dt = (from row in base.FilterDataTable.AsEnumerable()
                  group row by
                  new
                  {
                      YEAR = row.Field<int>("YEAR"),
                      SEMESTER = row.Field<int>("SEMESTER")

                  } into g
                  orderby g.Key.YEAR
                  select new
                  {
                      YEAR = g.Key.YEAR.ToString(),
                      SEMESTER = g.Key.SEMESTER.ToString(),
                      D_1_COUNT = string.Empty,
                      D_11_COUNT = g.Sum(x => double.Parse(x["D_11_COUNT"].ToString())),
                      D_12_COUNT = g.Sum(x => double.Parse(x["D_12_COUNT"].ToString())),
                      D_13_COUNT = g.Sum(x => double.Parse(x["D_13_COUNT"].ToString())),
                      D_14_COUNT = g.Sum(x => double.Parse(x["D_14_COUNT"].ToString())),
                      D_15_COUNT = g.Sum(x => double.Parse(x["D_15_COUNT"].ToString())),
                      D_16_COUNT = g.Sum(x => double.Parse(x["D_16_COUNT"].ToString())),

                  }).AsDataTable();
            base.BeginCreateSumResult(ref dt);
        }
        public IQueryable<Table> PagerResult()
        {
            throw new NotImplementedException();
        }
        public override void CreateExplainList()
        {
            base.CreateExplainList();
            switch (base.Formtype)
            {
                case FormType.Sum:
                    base.ExplainList.Add("1.", "本表學校類型係指【公立、市立、私立】大學校院等分類；學校體系係指【大學校院、技專校院、宗教研修學院】等；學校名稱係指【學校校名】。");
                    base.ExplainList.Add("2.", "本表「外國非學位生同時在校內附設華語文中心就讀情形」係指來校之外國非學位生是否同時就讀校內附設華語文中心之人數。另本表不包括僅就讀於華語文中心者。");
                    base.ExplainList.Add("3.", "資料統計時間：配合【大學校院校務資料庫】之「學7.外國學生「非學位生」進修、交流統計表」及【全國技專校院校務基本資料庫】之「表4-13.外國學生「非學位生」進修、交流統計表」蒐集時間（每年3月及10月統計前一學期資料）統計；另本表100.10期不蒐集特殊專班資料。");
                    break;
                case FormType.Detail:
                    base.ExplainList.Add("1.", "本表學校類型係指【公立、市立、私立】大學校院等分類；學校體系係指【大學校院、技專校院、宗教研修學院】等；學校名稱係指【學校校名】；單位名稱係指【學校系、所、學位學程之名稱】。");
                    base.ExplainList.Add("2.", "本表「學制」係指【二專(日間)、二專(進修)、五專、學士班(日間)、學士班(進修)、碩士班(日間)、碩士在職專班、博士班】。");
                    base.ExplainList.Add("3.", "本表「對方學校國別(地區)」係指外國非學位生在原就讀學校之國家（地區）別。");
                    base.ExplainList.Add("4.", "本表「來臺進修、交流期間」係指外國非學位生來臺進修、交流之期間(不包含雙聯學制)。");
                    base.ExplainList.Add("4-1", "就讀一學年(含)以上(修讀學分者)。");
                    base.ExplainList.Add("4-2", "就讀一學年(含)以上(未修讀學分者)。");
                    base.ExplainList.Add("4-3", "就讀一學期(含)以上未滿一學年(修讀學分者)。");
                    base.ExplainList.Add("4-4", "就讀一學期(含)以上未滿一學年(未修讀學分者)。");
                    base.ExplainList.Add("4-5", "超過2個月(含)以上，但未滿一學期者(修讀學分者)。(100.10期為:就讀一學期以內(修讀學分者)。");
                    base.ExplainList.Add("4-6", "超過2個月(含)以上，但未滿一學期者(未修讀學分者)。(100.10期為:就讀一學期以內(修讀學分者)");
                    base.ExplainList.Add("4-7", "校方正式簽訂協議之短期研習或遊學團(修讀學分者)(包含寒暑假)。");
                    base.ExplainList.Add("4-8", "校方正式簽訂協議之短期研習或遊學團(未修讀學分者)(包含寒暑假)。");
                    base.ExplainList.Add("4-9", "個人身份選讀生。");
                    base.ExplainList.Add("4-10", "其他。");
                    base.ExplainList.Add("5.", "本表「外國非學位生同時在校內附設華語文中心就讀情形」係指來校之外國非學位生是否同時就讀校內附設華語文中心之人數。有關來臺進修、交流期間於暑期有跨學年度者，則以「來臺進修、交流開始日」為調查基準。另本表不包括僅就讀於華語文中心就讀者。");
                    base.ExplainList.Add("6.", "資料統計時間：配合【大學校院校務資料庫】之「學7.外國學生「非學位生」進修、交流統計表」及【全國技專校院校務基本資料庫】之「表4-13.外國學生「非學位生」進修、交流統計表」蒐集時間（每年3月及10月統計前一學期資料）統計；另本表100.10期不蒐集特殊專班資料。");
                    break;
            }
        }
    }

    public class Student9 : Statisticalform, FormField
    {
        public Student9(FormType Type)
            : base()
        {
            base.Table = "Student09";
            base.SumHeaderColumns = 10;
            base.DetailHeaderColumns = 15;
            base.SumSql = string.Format(@"SELECT
YEAR,SEMESTER,UNIVERSITY_ID,UKIND,UTYPE,
D_1_COUNT,D_2_COUNT,D_3_COUNT,
SUM(D_11_COUNT) AS D_11_COUNT,SUM(D_12_COUNT) AS D_12_COUNT,SUM(D_13_COUNT) AS D_13_COUNT, ACTIVE
FROM SYS_RPT_S10_SUM_VIEW
where (year <> 99 or utype not in ('tech')) and UTYPE not in ('air') and DEP_DET_TYPE not in ('TNB1', 'TNB4')
GROUP BY
YEAR,SEMESTER,UNIVERSITY_ID,UKIND,UTYPE,D_1_COUNT,D_2_COUNT,D_3_COUNT, ACTIVE
ORDER BY UNIVERSITY_ID, YEAR, SEMESTER");
            base.DetailSql = string.Format(@"SELECT
YEAR,SEMESTER,UNIVERSITY_ID,UKIND,UTYPE,HEIP_EDU_SYSTEM AS DEP_DET_TYPE, CLASS_ID, NATION, DateType AS FILTER1,
D_1_COUNT,D_2_COUNT,D_3_COUNT,DEPARTMENT_ID,D_5_COUNT,HEIP_EDU_SYSTEM_NAME AS D_6_COUNT,D_7_COUNT,D_8_COUNT,
D_9_COUNT,D_10_COUNT
,SUM(D_11_COUNT) AS D_11_COUNT,SUM(D_12_COUNT) AS D_12_COUNT,SUM(D_13_COUNT) AS D_13_COUNT
, S10.ACTIVE
FROM SYS_RPT_S10_SUM_VIEW S10
JOIN SSYS_COMBOBOX_LIST SN ON S10.HEIP_EDU_SYSTEM = SN.DATA_ID AND SN.DATA_TYPE = 'EDU_SYSTEM'
where (year <> 99 or utype not in ('tech')) and UTYPE not in ('air') and DEP_DET_TYPE not in ('TNB1', 'TNB4')
GROUP BY
YEAR,SEMESTER,UNIVERSITY_ID,UKIND,UTYPE,HEIP_EDU_SYSTEM, CLASS_ID, DateType,
D_1_COUNT,D_2_COUNT,D_3_COUNT,D_5_COUNT,HEIP_EDU_SYSTEM_NAME,D_7_COUNT,D_8_COUNT,
D_9_COUNT,D_10_COUNT, S10.ACTIVE, SORTING_CODE,NATION,DEPARTMENT_ID
ORDER BY UNIVERSITY_ID, YEAR,SEMESTER,DEPARTMENT_ID,SORTING_CODE");
            base.Formtype = Type;
            base.DataBind();
        }
        public override void BeginCreateSumResult(ref DataTable dt)
        {
            dt = (from row in base.FilterDataTable.AsEnumerable()
                  group row by
                  new
                  {
                      YEAR = row.Field<int>("YEAR"),
                      SEMESTER = row.Field<int>("SEMESTER")

                  } into g
                  orderby g.Key.YEAR, g.Key.SEMESTER
                  select new
                  {
                      YEAR = g.Key.YEAR.ToString(),
                      SEMESTER = g.Key.SEMESTER.ToString(),
                      D_1_COUNT = string.Empty,
                      D_11_COUNT = g.Sum(x => double.Parse(x["D_11_COUNT"].ToString())),
                      D_12_COUNT = g.Sum(x => double.Parse(x["D_12_COUNT"].ToString())),
                      D_13_COUNT = g.Sum(x => double.Parse(x["D_13_COUNT"].ToString()))

                  }).AsDataTable();
            base.BeginCreateSumResult(ref dt);
        }
        public IQueryable<Table> PagerResult()
        {
            throw new NotImplementedException();
        }
        public override void CreateExplainList()
        {
            base.CreateExplainList();
            switch (base.Formtype)
            {
                case FormType.Sum:
                    base.ExplainList.Add("1.", "本表學校類型係指【公立、市立、私立】大學校院等分類；學校體系係指【大學校院、技專校院、宗教研修學院】等；學校名稱係指【學校校名】。");
                    base.ExplainList.Add("2.", "本表「本國學生出國進修、交流人數」係指本國學生出國進修、交流之【男；女】人數，亦即學生若獲得「行政院國家科學委員會補助博士生赴國外研究補助」、「跨國產學合作交流及專業人才培訓計畫補助」、「學海飛颺」、「學海惜珠」或其他計畫經費補助出國進修、交流者。");
                    base.ExplainList.Add("3.", "本表進修、交流期間於暑期有跨學期、學年度者，則以「進修、交流開始日」為統計基準。");
                    base.ExplainList.Add("4.", "資料統計時間：配合【大學校院校務資料庫】之「學8.本國學生出國進修、交流統計表」及【全國技專校院校務基本資料庫】之「表4-14.本國出國進修、交流人數統計表」蒐集時間（每年3月及10月統計前一學期資料）統計；另本表100.10期不蒐集特殊專班資料。");
                    break;
                case FormType.Detail:
                    base.ExplainList.Add("1.", "本表學校類型係指【公立、市立、私立】大學校院等分類；學校體系係指【大學校院、技專校院、宗教研修學院】等；學校名稱係指【學校校名】；單位名稱係指【學校系、所、學位學程之名稱】。");
                    base.ExplainList.Add("2.", "本表「學制」係指【二專(日間)、二專(進修)、五專、學士班(日間)、學士班(進修)、碩士班(日間)、碩士在職專班、博士班】。");
                    base.ExplainList.Add("3.", "本表「對方學校（機構）國別(地區)」係指本國學生出國進修、交流之對方學校（機構）之國家（地區）別。");
                    base.ExplainList.Add("4.", "本表「出國進修、交流期間」係指本國學生出國進行交換之期間(不含雙聯學制)。");
                    base.ExplainList.Add("4-1", "就讀一學年(含)以上(修讀學分者)。");
                    base.ExplainList.Add("4-2", "就讀一學年(含)以上(未修讀學分者)。");
                    base.ExplainList.Add("4-3", "就讀一學期(含)以上未滿一學年(修讀學分者)。");
                    base.ExplainList.Add("4-4", "就讀一學期(含)以上未滿一學年(未修讀學分者)。");
                    base.ExplainList.Add("4-5", "超過2個月(含)以上，但未滿一學期者(修讀學分者)。(100.10期為:就讀一學期以內(修讀學分者)。");
                    base.ExplainList.Add("4-6", "超過2個月(含)以上，但未滿一學期者(未修讀學分者)。(100.10期為:就讀一學期以內(修讀學分者)");
                    base.ExplainList.Add("4-7", "校方正式簽訂協議之短期研習或遊學團(修讀學分者)(包含寒暑假)。");
                    base.ExplainList.Add("4-8", "校方正式簽訂協議之短期研習或遊學團(未修讀學分者)(包含寒暑假)。");
                    base.ExplainList.Add("4-9", "個人身份選讀生。");
                    base.ExplainList.Add("4-10", "其他。");
                    base.ExplainList.Add("5.", "本表「本國學生出國進修、交流人數」係指本國學生出國進修、交流之【男；女】人數，亦即學生若獲得「行政院國家科學委員會補助博士生赴國外研究補助」、「跨國產學合作交流及專業人才培訓計畫補助」、「學海飛颺」、「學海惜珠」或其他計畫經費補助出國進修、交流者。");
                    base.ExplainList.Add("6.", "本表進修、交流期間於暑期有跨學期、學年度者，則以「進修、交流開始日」為填報基準。");
                    base.ExplainList.Add("7.", "資料統計時間：配合【大學校院校務資料庫】之「學8.本國學生出國進修、交流統計表」及【全國技專校院校務基本資料庫】之「表4-14本國出國進修、交流人數統計表」蒐集時間（每年3月及10月統計前一學期資料）統計；另本表100.10期不蒐集特殊專班資料。");
                    break;
            }
        }
    }

    public class 本國學生出國進修交流統計表_以洲別國別統計 : Statisticalform, FormField
    {
        public 本國學生出國進修交流統計表_以洲別國別統計(FormType Type)
            : base()
        {
            base.Table = "本國學生出國進修交流統計表_以洲別國別統計";
            base.SumHeaderColumns = 11;
            base.DetailHeaderColumns = 14;
            base.SumSql = string.Format(@"SELECT
YEAR,SEMESTER,UNIVERSITY_ID,UKIND,UTYPE,HEIP_EDU_SYSTEM AS DEP_DET_TYPE, SYS_NATION.STATE AS filter1, NATION,
D_1_COUNT,D_2_COUNT,D_3_COUNT,HEIP_EDU_SYSTEM_NAME AS D_6_COUNT, SL3.DATA_NAME AS D_5_COUNT,D_7_COUNT
,SUM(D_11_COUNT) AS D_11_COUNT,SUM(D_12_COUNT) AS D_12_COUNT,SUM(D_13_COUNT) AS D_13_COUNT
, S10.ACTIVE
FROM SYS_RPT_S10_SUM_VIEW S10
JOIN SSYS_COMBOBOX_LIST SN ON S10.HEIP_EDU_SYSTEM = SN.DATA_ID AND SN.DATA_TYPE = 'EDU_SYSTEM'
JOIN SYS_NATION ON dbo.Padleft(S10.NATION, '0', 3) = dbo.Padleft(SYS_NATION.NATION_ID, '0', 3)
JOIN SSYS_COMBOBOX_LIST SL3 ON SYS_NATION.STATE = SL3.DATA_ID AND SL3.DATA_TYPE = 'STATE'
where (year <> 99 or utype not in ('tech')) and UTYPE not in ('air') and DEP_DET_TYPE not in ('TNB1', 'TNB4')
GROUP BY
YEAR,SEMESTER,UNIVERSITY_ID,UKIND,UTYPE,HEIP_EDU_SYSTEM,  
D_1_COUNT,D_2_COUNT,D_3_COUNT,D_5_COUNT,HEIP_EDU_SYSTEM_NAME,D_7_COUNT, S10.ACTIVE, SL3.DATA_NAME,NATION, SYS_NATION.STATE
ORDER BY UNIVERSITY_ID, YEAR,SEMESTER");
            base.DetailSql = string.Format(@"");
            base.Formtype = Type;
            base.DataBind();
        }
        public override void BeginCreateSumResult(ref DataTable dt)
        {
            dt = (from row in base.FilterDataTable.AsEnumerable()
                  group row by
                  new
                  {
                      YEAR = row.Field<int>("YEAR"),
                      SEMESTER = row.Field<int>("SEMESTER")

                  } into g
                  orderby g.Key.YEAR, g.Key.SEMESTER
                  select new
                  {
                      YEAR = g.Key.YEAR.ToString(),
                      SEMESTER = g.Key.SEMESTER.ToString(),
                      D_1_COUNT = string.Empty,
                      D_11_COUNT = g.Sum(x => double.Parse(x["D_11_COUNT"].ToString())),
                      D_12_COUNT = g.Sum(x => double.Parse(x["D_12_COUNT"].ToString())),
                      D_13_COUNT = g.Sum(x => double.Parse(x["D_13_COUNT"].ToString()))

                  }).AsDataTable();
            base.BeginCreateSumResult(ref dt);
        }
        public IQueryable<Table> PagerResult()
        {
            throw new NotImplementedException();
        }
        public override void CreateExplainList()
        {
            base.CreateExplainList();
            switch (base.Formtype)
            {
                case FormType.Sum:
                    base.ExplainList.Add("1.", "本表學校類型係指【公立、市立、私立】大學校院等分類；學校體系係指【大學校院、技專校院、宗教研修學院】等；學校名稱係指【學校校名】。");
                    base.ExplainList.Add("2.", "本表「本國學生出國進修、交流人數」係指本國學生出國進修、交流之【男；女】人數，亦即學生若獲得「行政院國家科學委員會補助博士生赴國外研究補助」、「跨國產學合作交流及專業人才培訓計畫補助」、「學海飛颺」、「學海惜珠」或其他計畫經費補助出國進修、交流者。");
                    base.ExplainList.Add("3.", "本表進修、交流期間於暑期有跨學期、學年度者，則以「進修、交流開始日」為統計基準。");
                    base.ExplainList.Add("4.", "資料統計時間：配合【大學校院校務資料庫】之「學8.本國學生出國進修、交流統計表」及【全國技專校院校務基本資料庫】之「表4-14.本國出國進修、交流人數統計表」蒐集時間（每年3月及10月統計前一學期資料）統計；另本表100.10期不蒐集特殊專班資料。");
                    break;
                case FormType.Detail:
                    break;
            }
        }
    }

    public class Student10 : Statisticalform, FormField
    {
        public Student10(FormType Type)
            : base()
        {
            base.Table = "Student10";
            base.SumHeaderColumns = 10;
            base.DetailHeaderColumns = 13;
            base.SumSql = string.Format(@"SELECT
YEAR,SEMESTER,UNIVERSITY_ID,UKIND,UTYPE,GENDER AS FILTER1,
D_1_COUNT,D_2_COUNT,D_3_COUNT,D_4_COUNT,
SUM(D_7_COUNT) AS D_7_COUNT,SUM(D_8_COUNT) AS D_8_COUNT,SUM(D_9_COUNT) AS D_9_COUNT,SUM(D_10_COUNT) AS D_10_COUNT
, ACTIVE
FROM SYS_RPT_S11_SUM_VIEW
WHERE UTYPE NOT IN ('Mil','Air') and DEP_DET_TYPE not in ('TNB1', 'TNB4')
GROUP BY
YEAR,SEMESTER,UNIVERSITY_ID,UKIND,UTYPE,GENDER,D_1_COUNT,D_2_COUNT,D_3_COUNT,D_4_COUNT, ACTIVE
ORDER BY 
YEAR,SEMESTER,UNIVERSITY_ID");
            base.DetailSql = string.Format(@"SELECT
YEAR,SEMESTER,UNIVERSITY_ID,UKIND,UTYPE,CLASS_ID,HEIP_EDU_SYSTEM AS DEP_DET_TYPE, GENDER AS FILTER1,
D_1_COUNT,D_2_COUNT,D_3_COUNT,DEPARTMENT_ID,D_5_COUNT,HEIP_EDU_SYSTEM_NAME AS D_6_COUNT,D_4_COUNT
,SUM(D_7_COUNT) AS D_7_COUNT,SUM(D_8_COUNT) AS D_8_COUNT,SUM(D_9_COUNT) AS D_9_COUNT,SUM(D_10_COUNT) AS D_10_COUNT
, S11.ACTIVE
FROM SYS_RPT_S11_SUM_VIEW S11
JOIN SSYS_COMBOBOX_LIST SN ON S11.HEIP_EDU_SYSTEM = SN.DATA_ID AND SN.DATA_TYPE = 'EDU_SYSTEM'
WHERE UTYPE NOT IN ('Mil','Air') and DEP_DET_TYPE not in ('TNB1', 'TNB4')
GROUP BY
YEAR,SEMESTER,UNIVERSITY_ID,UKIND,UTYPE,CLASS_ID,HEIP_EDU_SYSTEM, GENDER,
D_1_COUNT,D_2_COUNT,D_3_COUNT,D_5_COUNT,HEIP_EDU_SYSTEM_NAME,D_4_COUNT, S11.ACTIVE,SORTING_CODE
,DEPARTMENT_ID
ORDER BY YEAR,SEMESTER,UNIVERSITY_ID, DEPARTMENT_ID,SORTING_CODE");
            base.Formtype = Type;
            base.DataBind();
        }
        public override void BeginCreateSumResult(ref DataTable dt)
        {
            dt = (from row in base.FilterDataTable.AsEnumerable()
                  group row by
                  new
                  {
                      YEAR = row.Field<int>("YEAR"),
                      SEMESTER = row.Field<int>("SEMESTER")

                  } into g
                  orderby g.Key.YEAR
                  select new
                  {
                      YEAR = g.Key.YEAR.ToString(),
                      SEMESTER = g.Key.SEMESTER.ToString(),
                      D_1_COUNT = string.Empty,
                      D_7_COUNT = g.Sum(x => double.Parse(x["D_7_COUNT"].ToString())),
                      D_8_COUNT = g.Sum(x => double.Parse(x["D_8_COUNT"].ToString())),
                      D_9_COUNT = g.Sum(x => double.Parse(x["D_9_COUNT"].ToString())),
                      D_10_COUNT = g.Sum(x => double.Parse(x["D_10_COUNT"].ToString()))

                  }).AsDataTable();
            base.BeginCreateSumResult(ref dt);
        }
        public IQueryable<Table> PagerResult()
        {
            throw new NotImplementedException();
        }
        public override void CreateExplainList()
        {
            base.CreateExplainList();
            switch (base.Formtype)
            {
                case FormType.Sum:
                    base.ExplainList.Add("1.", "本表學校類型係指【公立、市立、私立】大學校院等分類；學校體系係指【大學校院、技專校院、宗教研修學院】等；學校名稱係指【學校校名】。");
                    base.ExplainList.Add("2.", "本表「校際選課學生人次」係指參與校際選課(跨校選修)之學生人次，並以課程為計算人次，惟選修之課程需為具學分之正式課程。");
                    base.ExplainList.Add("3.", "本表「輔系、雙主修、學分學程學生人次」係指學生經行政單位或系所登記確認為具修讀輔系、雙主修、學位學程之身份者，包括在學學生以前申請通過者(未達修業期滿)及新申請通過者之人次，但不包括中途放棄及已取得資格者。其中，學分學程係指依「大學法第11條及大學法施行細則第8條」規定辦理者。");
                    base.ExplainList.Add("4.", "本表若學校規定校內學生可以同時修讀「校際選課」、「輔系」、「雙主修」、「學分學程」課程時，則可個別採計1人次。");
                    base.ExplainList.Add("5.", "資料統計時間：配合【大學校院校務資料庫】之「學9.校際選課、輔系、雙主修及學分學程學生統計表」及【全國技專校院校務基本資料庫】之「表4-6.在學學生修輔系、雙主修、修學程及修校際選課人次資料表」蒐集時間（每年3月及10月統計前一學期資料）統計；另本表100.10期不蒐集特殊專班資料。");
                    break;
                case FormType.Detail:
                    base.ExplainList.Add("1.", "本表學校類型係指【公立、市立、私立】大學校院等分類；學校體系係指【大學校院、技專校院、宗教研修學院】等；學校名稱係指【學校校名】；單位名稱係指【學校系、所、學位學程之名稱】。");
                    base.ExplainList.Add("2.", "本表「學制」係指【二專(日間)、二專(進修)、五專、學士班(日間)、學士班(進修)、碩士班(日間)、碩士在職專班、博士班】。");
                    base.ExplainList.Add("3.", "本表「校際選課學生人次」係指參與校際選課(跨校選修)之學生人次，並以課程為計算人次，惟選修之課程需為具學分之正式課程。");
                    base.ExplainList.Add("4.", "本表「輔系、雙主修、學分學程學生人次」係指學生經行政單位或系所登記確認為具修讀輔系、雙主修、學位學程之身份者，包括在學學生以前申請通過者(未達修業期滿)及新申請通過者之人次，但不包括中途放棄及已取得資格者。其中，學分學程係指依「大學法第11條及大學法施行細則第8條」規定辦理者。");
                    base.ExplainList.Add("5.", "本表若學校規定校內學生可以同時修讀「校際選課」、「輔系」、「雙主修」、「學分學程」課程時，則可個別採計1人次。");
                    base.ExplainList.Add("6.", "資料統計時間：配合【大學校院校務資料庫】之「學9.校際選課、輔系、雙主修及學分學程學生統計表」及【全國技專校院校務基本資料庫】之「表4-6.在學學生修輔系、雙主修、修學程及修校際選課人次資料表」蒐集時間（每年3月及10月統計前一學期資料）統計；另本表100.10期不蒐集特殊專班資料。");
                    break;
            }
        }
    }

    public class Student11 : Statisticalform, FormField
    {
        public Student11(FormType Type)
            : base()
        {
            base.Table = "Student11";
            base.SumHeaderColumns = 9;
            base.DetailHeaderColumns = 12;
            base.SumSql = string.Format(@"select
YEAR,UNIVERSITY_ID,UKIND,UTYPE, FILTER1, FILTER2
, D_1_COUNT, D_2_COUNT, D_3_COUNT
, D_6_COUNT, D_7_COUNT
,sum(D_8_COUNT) AS D_8_COUNT, sum(D_9_COUNT) AS D_9_COUNT,sum(D_10_COUNT) AS D_10_COUNT
,TOP1.ACTIVE
from
(
	select
	YEAR,UNIVERSITY_ID,UKIND,UTYPE,CLASS_ID, SYSTEM_ID AS DEP_DET_TYPE,FIELDWORK_TYPE_ID AS FILTER1, PROOF_DATA_ID AS FILTER2
	,UNIVERSITY_KIND AS D_1_COUNT,UNIVERSITY_TYPE AS D_2_COUNT,UNIVERSITY_NAME AS D_3_COUNT,DEPARTMENT_ID,DEPARTMENT_NAME AS D_4_COUNT
	,SYSTEM_NAME AS D_5_COUNT, FIELDWORK_TYPE_NAME AS D_6_COUNT, PROOF_DATA_NAME AS D_7_COUNT
	,sum(FULL_COUNT) AS D_8_COUNT, sum(PRAT_COUNT) AS D_9_COUNT,sum(TOTAL_HOUR) AS D_10_COUNT
	,ACTIVE
	from SYS_RPT_STUDENT_FIELDWORK_STAT_VIEW
	where SYSTEM_ID not in('tnb1','tnb4')
	group by
	YEAR,UNIVERSITY_ID,UKIND,UTYPE,CLASS_ID, SYSTEM_ID,FIELDWORK_TYPE_ID, PROOF_DATA_ID
	,UNIVERSITY_KIND,UNIVERSITY_TYPE,UNIVERSITY_NAME,DEPARTMENT_ID,DEPARTMENT_NAME
	,SYSTEM_NAME, FIELDWORK_TYPE_NAME, PROOF_DATA_NAME,system_sorting_code,ACTIVE
)top1
 JOIN SYS_HEIP_EDU_SYSTEM AS HES ON top1.DEP_DET_TYPE = HES.BASIC_EDU_SYSTEM
GROUP BY
YEAR,UNIVERSITY_ID,UKIND,UTYPE, FILTER1, FILTER2
, D_1_COUNT, D_2_COUNT, D_3_COUNT
,D_6_COUNT, D_7_COUNT
,TOP1.ACTIVE
order by
year,UNIVERSITY_ID");
            base.DetailSql = string.Format(@"select
YEAR,UNIVERSITY_ID,UKIND,UTYPE,CLASS_ID, HES.HEIP_EDU_SYSTEM AS DEP_DET_TYPE, FILTER1, FILTER2
, D_1_COUNT, D_2_COUNT, D_3_COUNT, CASE WHEN DEPARTMENT_ID IS NULL THEN '統計處編碼中' ELSE SUBSTRING(DEPARTMENT_ID, 1, 5) END as DEPARTMENT_ID, D_4_COUNT
, HES.HEIP_EDU_SYSTEM_NAME AS D_5_COUNT, D_6_COUNT, D_7_COUNT
,sum(D_8_COUNT) AS D_8_COUNT, sum(D_9_COUNT) AS D_9_COUNT,sum(D_10_COUNT) AS D_10_COUNT
,TOP1.ACTIVE
from
(
	select
	YEAR,UNIVERSITY_ID,UKIND,UTYPE,CLASS_ID, SYSTEM_ID AS DEP_DET_TYPE,FIELDWORK_TYPE_ID AS FILTER1, PROOF_DATA_ID AS FILTER2
	,UNIVERSITY_KIND AS D_1_COUNT,UNIVERSITY_TYPE AS D_2_COUNT,UNIVERSITY_NAME AS D_3_COUNT,DEPARTMENT_ID,DEPARTMENT_NAME AS D_4_COUNT
	,SYSTEM_NAME AS D_5_COUNT, FIELDWORK_TYPE_NAME AS D_6_COUNT, PROOF_DATA_NAME AS D_7_COUNT
	,sum(FULL_COUNT) AS D_8_COUNT, sum(PRAT_COUNT) AS D_9_COUNT,sum(TOTAL_HOUR) AS D_10_COUNT
	,ACTIVE
	from SYS_RPT_STUDENT_FIELDWORK_STAT_VIEW
	where SYSTEM_ID not in('tnb1','tnb4')
	group by
	YEAR,UNIVERSITY_ID,UKIND,UTYPE,CLASS_ID, SYSTEM_ID,FIELDWORK_TYPE_ID, PROOF_DATA_ID
	,UNIVERSITY_KIND,UNIVERSITY_TYPE,UNIVERSITY_NAME,DEPARTMENT_ID,DEPARTMENT_NAME
	,SYSTEM_NAME, FIELDWORK_TYPE_NAME, PROOF_DATA_NAME,system_sorting_code,ACTIVE
)top1
 JOIN SYS_HEIP_EDU_SYSTEM AS HES ON top1.DEP_DET_TYPE = HES.BASIC_EDU_SYSTEM
GROUP BY
YEAR,UNIVERSITY_ID,UKIND,UTYPE,CLASS_ID, HES.HEIP_EDU_SYSTEM, FILTER1, FILTER2
, D_1_COUNT, D_2_COUNT, D_3_COUNT,DEPARTMENT_ID, D_4_COUNT
, HES.HEIP_EDU_SYSTEM_NAME, D_6_COUNT, D_7_COUNT,HES.SORTING_CODE
,TOP1.ACTIVE
order by
year,UNIVERSITY_ID,DEPARTMENT_ID,HES.SORTING_CODE");
//            base.SumSql = string.Format(@"SELECT
//YEAR,UNIVERSITY_ID,UKIND,UTYPE,TAREA AS FILTER1, PROOFDATA AS FILTER2,
//D_1_COUNT,D_2_COUNT,D_3_COUNT,D_6_COUNT,D_7_COUNT,
//SUM(D_8_COUNT) AS D_8_COUNT,SUM(D_9_COUNT) AS D_9_COUNT,SUM(D_10_COUNT) AS D_10_COUNT
//, ACTIVE
//FROM SYS_RPT_S12_SUM_VIEW
//WHERE UTYPE NOT IN ('AIR') and DEP_DET_TYPE not in ('TNB1', 'TNB4')
//GROUP BY
//YEAR,SEMESTER,UNIVERSITY_ID,UKIND,UTYPE,TAREA, PROOFDATA,
//D_1_COUNT,D_2_COUNT,D_3_COUNT,D_6_COUNT,D_7_COUNT, ACTIVE
//ORDER BY UNIVERSITY_ID,YEAR");
//            base.DetailSql = string.Format(@"SELECT
//YEAR,UNIVERSITY_ID,UKIND,UTYPE,CLASS_ID,HEIP_EDU_SYSTEM AS DEP_DET_TYPE, TAREA AS FILTER1, PROOFDATA AS FILTER2,
//D_1_COUNT,D_2_COUNT,D_3_COUNT,D_4_COUNT,HEIP_EDU_SYSTEM_NAME AS D_5_COUNT,D_6_COUNT,D_7_COUNT
//,SUM(D_8_COUNT) AS D_8_COUNT,SUM(D_9_COUNT) AS D_9_COUNT,SUM(D_10_COUNT) AS D_10_COUNT
//,S12.ACTIVE
//FROM SYS_RPT_S12_SUM_VIEW S12
//JOIN SSYS_COMBOBOX_LIST SN ON S12.HEIP_EDU_SYSTEM = SN.DATA_ID AND SN.DATA_TYPE = 'EDU_SYSTEM'
//WHERE UTYPE NOT IN ('AIR') and DEP_DET_TYPE not in ('TNB1', 'TNB4')
//GROUP BY
//YEAR,UNIVERSITY_ID,UKIND,UTYPE,CLASS_ID,HEIP_EDU_SYSTEM, TAREA, PROOFDATA,
//D_1_COUNT,D_2_COUNT,D_3_COUNT,D_4_COUNT,HEIP_EDU_SYSTEM_NAME,D_6_COUNT,D_7_COUNT,S12.ACTIVE,SORTING_CODE
//ORDER BY UNIVERSITY_ID, YEAR,CLASS_ID,SORTING_CODE");
            base.Formtype = Type;
            base.DataBind();
        }
        public override void BeginCreateSumResult(ref DataTable dt)
        {
            dt = (from row in base.FilterDataTable.AsEnumerable()
                  group row by
                  new
                  {
                      YEAR = row.Field<int>("YEAR")

                  } into g
                  orderby g.Key.YEAR
                  select new
                  {
                      YEAR = g.Key.YEAR.ToString(),
                      D_1_COUNT = string.Empty,
                      D_8_COUNT = g.Sum(x => double.Parse(x["D_8_COUNT"].ToString())),
                      D_9_COUNT = g.Sum(x => double.Parse(x["D_9_COUNT"].ToString())),
                      D_10_COUNT = g.Sum(x => double.Parse(x["D_10_COUNT"].ToString()))

                  }).AsDataTable();
            base.BeginCreateSumResult(ref dt);
        }
        public IQueryable<Table> PagerResult()
        {
            throw new NotImplementedException();
        }
        public override void CreateExplainList()
        {
            base.CreateExplainList();
            switch (base.Formtype)
            {
                case FormType.Sum:
                    base.ExplainList.Add("1.", "本表學校類型係指【公立、市立、私立】大學校院等分類；學校體系係指【大學校院、技專校院、宗教研修學院】等；學校名稱係指【學校校名】。");
                    base.ExplainList.Add("2.", "本表「實習場所」係指學生實習之場所，可區分為【校外；學校附屬機構】二者。");
                    base.ExplainList.Add("2-1", "校外：係指政府機關、民間團體、學術研究機構等場所。");
                    base.ExplainList.Add("2-2", "學校附屬機構：係指學校附設之醫院、實習會館、旅館及實習林場等場所。");
                    base.ExplainList.Add("3.", "本表「證明文件類型」係指學校與實習單位實際簽訂之【合約；公函；其他證明文件】。");
                    base.ExplainList.Add("4.", "本表「全學年度全部學分實習人數」係指學生同一學年度之上、下學期修讀的學分(課程)均於校外或學校附屬機構實習者；「其他實習人數」係指非「全學年度全部學分實習」者；「實習時數」係指學生實際進行實習之時數。");
                    base.ExplainList.Add("5.", "資料統計時間：配合【大學校院校務資料庫】之「學10.學生實習人數及時數統計表」及【全國技專校院校務基本資料庫】之「表4-7.實習學生人數資料表」蒐集時間（每年10月統計前一學年度資料）統計、「表4-7-1.學生海外實習總時數調查表」(3、10月)蒐集時間（每年3.10月統計前一學期資料）統計；另本表100.10期不蒐集特殊專班資料。");
                    break;
                case FormType.Detail:
                    base.ExplainList.Add("1.", "本表學校類型係指【公立、市立、私立】大學校院等分類；學校體系係指【大學校院、技專校院、宗教研修學院】等；學校名稱係指【學校校名】；單位名稱係指【學校系、所、學位學程之名稱】。");
                    base.ExplainList.Add("2.", "本表「學制」係指【二專(日間)、二專(進修)、五專、學士班(日間)、學士班(進修)、碩士班(日間)、碩士在職專班、博士班】。");
                    base.ExplainList.Add("3.", "本表「實習場所」係指學生實習之場所，可區分為【校外；學校附屬機構】二者。");
                    base.ExplainList.Add("3-1", "校外：係指政府機關、民間團體、學術研究機構等場所。");
                    base.ExplainList.Add("3-2", "學校附屬機構：係指學校附設之醫院、實習會館、旅館及實習林場等場所。");
                    base.ExplainList.Add("4.", "本表「證明文件類型」係指學校與實習單位實際簽訂之【合約；公函；其他證明文件】。");
                    base.ExplainList.Add("5.", "本表「全學年度全部學分實習人數」係指學生同一學年度之上、下學期修讀的學分(課程)均於校外或學校附屬機構實習者；「其他實習人數」係指非「全學年度全部學分實習」者；「實習時數」係指學生實際進行實習之時數。");
                    base.ExplainList.Add("6.", "資料統計時間：配合【大學校院校務資料庫】之「學10.學生實習人數及時數統計表」及【全國技專校院校務基本資料庫】之「表4-7.實習學生人數資料表」蒐集時間（每年10月統計前一學年度資料）統計、「表4-7-1.學生海外實習總時數調查表」(3、10月)蒐集時間（每年3.10月統計前一學期資料）統計；另本表100.10期不蒐集特殊專班資料。");
                    break;
            }
        }
    }

    public class Student12 : Statisticalform, FormField
    {
        public Student12(FormType Type)
            : base()
        {
            base.Table = "Student12";
            base.SumHeaderColumns = 15;
            base.DetailHeaderColumns = 35;
            base.SumSql = string.Format(@"select *
from
(
	SELECT
	YEAR,SEMESTER,UNIVERSITY_ID,UKIND,UTYPE,D_1_COUNT,D_2_COUNT,D_3_COUNT,
	SUM(D_22_COUNT) AS D_22_COUNT,SUM(D_23_COUNT) AS D_23_COUNT,SUM(D_24_COUNT) AS D_24_COUNT,SUM(D_25_COUNT) AS D_25_COUNT,
	cast(SUM(cast(D_26_COUNT as int))as varchar) AS D_26_COUNT
	,'該期未蒐集' AS D_27_COUNT,'該期未蒐集' AS D_28_COUNT
	,SUM(D_29_COUNT) AS D_29_COUNT,SUM(D_30_COUNT) AS D_30_COUNT,SUM(D_31_COUNT) AS D_31_COUNT,SUM(D_32_COUNT) AS D_32_COUNT,SUM(D_33_COUNT) AS D_33_COUNT
	,ACTIVE
	FROM SYS_RPT_S13_SUM_VIEW
	WHERE UTYPE NOT IN ('Air') and DEP_DET_TYPE not in ('TNB1', 'TNB4') and year BETWEEN 99 AND 104
	GROUP BY
	YEAR,SEMESTER,UNIVERSITY_ID,UKIND,UTYPE,D_1_COUNT,D_2_COUNT,D_3_COUNT,ACTIVE
	union all
	SELECT
	YEAR,SEMESTER,UNIVERSITY_ID,UKIND,UTYPE,D_1_COUNT,D_2_COUNT,D_3_COUNT,
	SUM(D_22_COUNT) AS D_22_COUNT,SUM(D_23_COUNT) AS D_23_COUNT,SUM(D_24_COUNT) AS D_24_COUNT,SUM(D_25_COUNT) AS D_25_COUNT,
	'該期未蒐集' AS D_26_COUNT
	,cast(SUM(cast(D_27_COUNT as int))as varchar) AS D_27_COUNT,cast(SUM(cast(D_28_COUNT as int))as varchar) AS D_28_COUNT
	,SUM(D_29_COUNT) AS D_29_COUNT,SUM(D_30_COUNT) AS D_30_COUNT,SUM(D_31_COUNT) AS D_31_COUNT,SUM(D_32_COUNT) AS D_32_COUNT,SUM(D_33_COUNT) AS D_33_COUNT
	,ACTIVE
	FROM SYS_RPT_S13_SUM_VIEW
	WHERE UTYPE NOT IN ('Air') and DEP_DET_TYPE not in ('TNB1', 'TNB4') and year not BETWEEN 99 AND 104
	GROUP BY
	YEAR,SEMESTER,UNIVERSITY_ID,UKIND,UTYPE,D_1_COUNT,D_2_COUNT,D_3_COUNT,ACTIVE
)union1
ORDER BY UNIVERSITY_ID,YEAR,SEMESTER");
            base.DetailSql = string.Format(@"SELECT
YEAR,SEMESTER,UNIVERSITY_ID,UKIND,UTYPE,CLASS_ID,HEIP_EDU_SYSTEM AS DEP_DET_TYPE,GENDER AS FILTER1, ISRACE AS FILTER2,
D_1_COUNT,D_2_COUNT,D_3_COUNT,DEPARTMENT_ID,D_5_COUNT,HEIP_EDU_SYSTEM_NAME AS D_6_COUNT,D_7_COUNT,D_8_COUNT
,SUM(D_9_COUNT) AS D_9_COUNT,SUM(D_10_COUNT) AS D_10_COUNT,cast(SUM(cast(D_11_COUNT as int))as varchar) AS D_11_COUNT
,'該期未蒐集' AS D_12_COUNT,'該期未蒐集' AS D_13_COUNT
,SUM(D_14_COUNT) AS D_14_COUNT,SUM(D_15_COUNT) AS D_15_COUNT,SUM(D_16_COUNT) AS D_16_COUNT,SUM(D_17_COUNT) AS D_17_COUNT,SUM(D_18_COUNT) AS D_18_COUNT,SUM(D_19_COUNT) AS D_19_COUNT,SUM(D_20_COUNT) AS D_20_COUNT,
SUM(D_21_COUNT) AS D_21_COUNT,SUM(D_22_COUNT) AS D_22_COUNT,SUM(D_23_COUNT) AS D_23_COUNT,SUM(D_24_COUNT) AS D_24_COUNT,SUM(D_25_COUNT) AS D_25_COUNT,cast(SUM(cast(D_26_COUNT as int))as varchar) AS D_26_COUNT
,'該期未蒐集' AS D_27_COUNT,'該期未蒐集' AS D_28_COUNT
,SUM(D_29_COUNT) AS D_29_COUNT,SUM(D_30_COUNT) AS D_30_COUNT,SUM(D_31_COUNT) AS D_31_COUNT,SUM(D_32_COUNT) AS D_32_COUNT,SUM(D_33_COUNT) AS D_33_COUNT
, S13.ACTIVE
FROM SYS_RPT_S13_SUM_VIEW S13
JOIN SSYS_COMBOBOX_LIST SN ON S13.HEIP_EDU_SYSTEM = SN.DATA_ID AND SN.DATA_TYPE = 'EDU_SYSTEM'
WHERE UTYPE NOT IN ('Air') and DEP_DET_TYPE not in ('TNB1', 'TNB4') and year BETWEEN 99 AND 104
GROUP BY
YEAR,SEMESTER,UNIVERSITY_ID,UKIND,UTYPE,CLASS_ID,DEPARTMENT_ID,HEIP_EDU_SYSTEM,GENDER, ISRACE,
D_1_COUNT,D_2_COUNT,D_3_COUNT,D_5_COUNT,HEIP_EDU_SYSTEM_NAME,D_7_COUNT,D_8_COUNT, S13.ACTIVE,SORTING_CODE
--ORDER BY UNIVERSITY_ID, YEAR,SEMESTER,CLASS_ID,SORTING_CODE
UNION ALL
SELECT
YEAR,SEMESTER,UNIVERSITY_ID,UKIND,UTYPE,CLASS_ID,HEIP_EDU_SYSTEM AS DEP_DET_TYPE,GENDER AS FILTER1, ISRACE AS FILTER2,
D_1_COUNT,D_2_COUNT,D_3_COUNT,DEPARTMENT_ID,D_5_COUNT,HEIP_EDU_SYSTEM_NAME AS D_6_COUNT,D_7_COUNT,D_8_COUNT
,SUM(D_9_COUNT) AS D_9_COUNT,SUM(D_10_COUNT) AS D_10_COUNT,'該期未蒐集' AS D_11_COUNT
,CAST(SUM(cast(D_12_COUNT as int))as varchar) AS D_12_COUNT,cast(SUM(cast(D_13_COUNT as int))as varchar) AS D_13_COUNT
,SUM(D_14_COUNT) AS D_14_COUNT,SUM(D_15_COUNT) AS D_15_COUNT,SUM(D_16_COUNT) AS D_16_COUNT,SUM(D_17_COUNT) AS D_17_COUNT,SUM(D_18_COUNT) AS D_18_COUNT,SUM(D_19_COUNT) AS D_19_COUNT,SUM(D_20_COUNT) AS D_20_COUNT,
SUM(D_21_COUNT) AS D_21_COUNT,SUM(D_22_COUNT) AS D_22_COUNT,SUM(D_23_COUNT) AS D_23_COUNT,SUM(D_24_COUNT) AS D_24_COUNT,SUM(D_25_COUNT) AS D_25_COUNT,'該期未蒐集' AS D_26_COUNT
,cast(SUM(cast(D_27_COUNT as int))as varchar) AS D_27_COUNT,cast(SUM(cast(D_28_COUNT as int))as varchar) AS D_28_COUNT
,SUM(D_29_COUNT) AS D_29_COUNT,SUM(D_30_COUNT) AS D_30_COUNT,SUM(D_31_COUNT) AS D_31_COUNT,SUM(D_32_COUNT) AS D_32_COUNT,SUM(D_33_COUNT) AS D_33_COUNT
, S13.ACTIVE
FROM SYS_RPT_S13_SUM_VIEW S13
JOIN SSYS_COMBOBOX_LIST SN ON S13.HEIP_EDU_SYSTEM = SN.DATA_ID AND SN.DATA_TYPE = 'EDU_SYSTEM'
WHERE UTYPE NOT IN ('Air') and DEP_DET_TYPE not in ('TNB1', 'TNB4') and year not BETWEEN 99 AND 104
GROUP BY
YEAR,SEMESTER,UNIVERSITY_ID,UKIND,UTYPE,CLASS_ID,DEPARTMENT_ID,HEIP_EDU_SYSTEM,GENDER, ISRACE,
D_1_COUNT,D_2_COUNT,D_3_COUNT,D_5_COUNT,HEIP_EDU_SYSTEM_NAME,D_7_COUNT,D_8_COUNT, S13.ACTIVE,SORTING_CODE
--ORDER BY UNIVERSITY_ID, YEAR,SEMESTER,CLASS_ID,SORTING_CODE");
//            base.DetailSql = string.Format(@"
//SELECT
//YEAR,SEMESTER,UNIVERSITY_ID,UKIND,UTYPE,CLASS_ID,HEIP_EDU_SYSTEM AS DEP_DET_TYPE,GENDER AS FILTER1, ISRACE AS FILTER2,
//D_1_COUNT,D_2_COUNT,D_3_COUNT,D_5_COUNT,HEIP_EDU_SYSTEM_NAME AS D_6_COUNT,D_7_COUNT,D_8_COUNT
//,SUM(D_9_COUNT) AS D_9_COUNT,SUM(D_10_COUNT) AS D_10_COUNT,SUM(D_11_COUNT) AS D_11_COUNT,
//SUM(D_12_COUNT) AS D_12_COUNT,SUM(D_13_COUNT) AS D_13_COUNT,SUM(D_14_COUNT) AS D_14_COUNT,SUM(D_15_COUNT) AS D_15_COUNT,SUM(D_16_COUNT) AS D_16_COUNT,SUM(D_17_COUNT) AS D_17_COUNT,SUM(D_18_COUNT) AS D_18_COUNT,SUM(D_19_COUNT) AS D_19_COUNT,SUM(D_20_COUNT) AS D_20_COUNT,
//SUM(D_21_COUNT) AS D_21_COUNT,SUM(D_22_COUNT) AS D_22_COUNT,SUM(D_23_COUNT) AS D_23_COUNT,SUM(D_24_COUNT) AS D_24_COUNT,SUM(D_25_COUNT) AS D_25_COUNT,SUM(D_26_COUNT) AS D_26_COUNT,SUM(D_27_COUNT) AS D_27_COUNT,SUM(D_28_COUNT) AS D_28_COUNT,SUM(D_29_COUNT) AS D_29_COUNT
//, S13.ACTIVE
//FROM SYS_RPT_S13_SUM_VIEW S13
//JOIN SSYS_COMBOBOX_LIST SN ON S13.HEIP_EDU_SYSTEM = SN.DATA_ID AND SN.DATA_TYPE = 'EDU_SYSTEM'
//WHERE UTYPE NOT IN ('Air') and DEP_DET_TYPE not in ('TNB1', 'TNB4')
//GROUP BY
//YEAR,SEMESTER,UNIVERSITY_ID,UKIND,UTYPE,CLASS_ID,HEIP_EDU_SYSTEM,GENDER, ISRACE,
//D_1_COUNT,D_2_COUNT,D_3_COUNT,D_5_COUNT,HEIP_EDU_SYSTEM_NAME,D_7_COUNT,D_8_COUNT, S13.ACTIVE,SORTING_CODE
//ORDER BY UNIVERSITY_ID, YEAR,SEMESTER,CLASS_ID,SORTING_CODE");
            base.Formtype = Type;
            base.DataBind();
        }
        public override void BeginCreateSumResult(ref DataTable dt)
        {
            switch (Formtype)
            {
                case FormType.Sum:
                    foreach (DataRow row in FilterDataTable.Rows)
                    {
                        if (row["D_26_count"].ToString() == "該期未蒐集")
                            row["D_26_count"] = 0;
                        if (row["D_27_count"].ToString() == "該期未蒐集")
                            row["D_27_count"] = 0;
                        if (row["D_28_count"].ToString() == "該期未蒐集")
                            row["D_28_count"] = 0;
                    }
                    FilterDataTable.AcceptChanges();

                    dt = (from row in base.FilterDataTable.AsEnumerable()
                          group row by
                          new
                          {
                              YEAR = row.Field<int>("YEAR"),
                              SEMESTER = row.Field<int>("SEMESTER")

                          } into g
                          orderby g.Key.YEAR
                          select new
                          {
                              YEAR = g.Key.YEAR.ToString(),
                              SEMESTER = g.Key.SEMESTER.ToString(),
                              D_1_COUNT = string.Empty,
                              D_22_COUNT = g.Sum(x => double.Parse(x["D_22_COUNT"].ToString())),
                              D_23_COUNT = g.Sum(x => double.Parse(x["D_23_COUNT"].ToString())),
                              D_24_COUNT = g.Sum(x => double.Parse(x["D_24_COUNT"].ToString())),
                              D_25_COUNT = g.Sum(x => double.Parse(x["D_25_COUNT"].ToString())),
                              D_26_COUNT = g.Sum(x => double.Parse(x["D_26_COUNT"].ToString())),
                              D_27_COUNT = g.Sum(x => double.Parse(x["D_27_COUNT"].ToString())),
                              D_28_COUNT = g.Sum(x => double.Parse(x["D_28_COUNT"].ToString())),
                              D_29_COUNT = g.Sum(x => double.Parse(x["D_29_COUNT"].ToString())),
                              D_30_COUNT = g.Sum(x => double.Parse(x["D_30_COUNT"].ToString())),
                              D_31_COUNT = g.Sum(x => double.Parse(x["D_31_COUNT"].ToString())),
                              D_32_COUNT = g.Sum(x => double.Parse(x["D_32_COUNT"].ToString())),
                              D_33_COUNT = g.Sum(x => double.Parse(x["D_33_COUNT"].ToString()))
                          }).AsDataTable();
                    break;
                case FormType.Detail:                    
                    foreach (DataRow row in FilterDataTable.Rows)
                    {
                        if (row["D_11_count"].ToString() == "該期未蒐集")
                            row["D_11_count"] = 0;
                        if (row["D_12_count"].ToString() == "該期未蒐集")
                            row["D_12_count"] = 0;
                        if (row["D_13_count"].ToString() == "該期未蒐集")
                            row["D_13_count"] = 0;
                        if (row["D_26_count"].ToString() == "該期未蒐集")
                            row["D_26_count"] = 0;
                        if (row["D_27_count"].ToString() == "該期未蒐集")
                            row["D_27_count"] = 0;
                        if (row["D_28_count"].ToString() == "該期未蒐集")
                            row["D_28_count"] = 0;
                    }
                    FilterDataTable.AcceptChanges();
                    
                    
                    dt = (from row in base.FilterDataTable.AsEnumerable()                          
                          group row by
                          new
                          {
                              YEAR = row.Field<int>("YEAR"),
                              SEMESTER = row.Field<int>("SEMESTER")

                          } into g
                          orderby g.Key.YEAR
                          select new
                          {
                              YEAR = g.Key.YEAR.ToString(),
                              SEMESTER = g.Key.SEMESTER.ToString(),
                              D_1_COUNT = string.Empty,
                              D_9_COUNT = g.Sum(x => double.Parse(x["D_9_COUNT"].ToString())),
                              D_10_COUNT = g.Sum(x => double.Parse(x["D_10_COUNT"].ToString())),
                              D_11_COUNT = g.Sum(x => double.Parse(x["D_11_COUNT"].ToString())),
                              //D_12_COUNT = g.Sum(x => x["D_12_COUNT"] == "該期未蒐集" ? 0 : double.Parse(x["D_12_COUNT"].ToString())),
                              //D_13_COUNT = g.Sum(x => x["D_13_COUNT"] == "該期未蒐集" ? 0 : double.Parse(x["D_13_COUNT"].ToString())),                              
                              D_12_COUNT = g.Sum(x => double.Parse(x["D_12_COUNT"].ToString())),
                              D_13_COUNT = g.Sum(x => double.Parse(x["D_13_COUNT"].ToString())),
                              D_14_COUNT = g.Sum(x => double.Parse(x["D_14_COUNT"].ToString())),
                              D_15_COUNT = g.Sum(x => double.Parse(x["D_15_COUNT"].ToString())),
                              D_16_COUNT = g.Sum(x => double.Parse(x["D_16_COUNT"].ToString())),
                              D_17_COUNT = g.Sum(x => double.Parse(x["D_17_COUNT"].ToString())),
                              D_18_COUNT = g.Sum(x => double.Parse(x["D_18_COUNT"].ToString())),
                              D_19_COUNT = g.Sum(x => double.Parse(x["D_19_COUNT"].ToString())),
                              D_20_COUNT = g.Sum(x => double.Parse(x["D_20_COUNT"].ToString())),
                              D_21_COUNT = g.Sum(x => double.Parse(x["D_21_COUNT"].ToString())),
                              D_22_COUNT = g.Sum(x => double.Parse(x["D_22_COUNT"].ToString())),
                              D_23_COUNT = g.Sum(x => double.Parse(x["D_23_COUNT"].ToString())),
                              D_24_COUNT = g.Sum(x => double.Parse(x["D_24_COUNT"].ToString())),
                              D_25_COUNT = g.Sum(x => double.Parse(x["D_25_COUNT"].ToString())),
                              D_26_COUNT = g.Sum(x => double.Parse(x["D_26_COUNT"].ToString())),
                              D_27_COUNT = g.Sum(x => double.Parse(x["D_27_COUNT"].ToString())),
                              D_28_COUNT = g.Sum(x => double.Parse(x["D_28_COUNT"].ToString())),
                              //D_27_COUNT = g.Sum(x => x["D_27_COUNT"] == "該期未蒐集" ? 0 : double.Parse(x["D_27_COUNT"].ToString())),
                              //D_28_COUNT = g.Sum(x => x["D_28_COUNT"] == "該期未蒐集" ? 0 : double.Parse(x["D_28_COUNT"].ToString())),
                              D_29_COUNT = g.Sum(x => double.Parse(x["D_29_COUNT"].ToString())),
                              D_30_COUNT = g.Sum(x => double.Parse(x["D_30_COUNT"].ToString())),
                              D_31_COUNT = g.Sum(x => double.Parse(x["D_31_COUNT"].ToString())),
                              D_32_COUNT = g.Sum(x => double.Parse(x["D_32_COUNT"].ToString())),
                              D_33_COUNT = g.Sum(x => double.Parse(x["D_33_COUNT"].ToString()))

                          }).AsDataTable();
                    break;
            }

            base.BeginCreateSumResult(ref dt);
        }
                
        public IQueryable<Table> PagerResult()
        {
            throw new NotImplementedException();
        }
        public override void CreateExplainList()
        {
            base.CreateExplainList();
            switch (base.Formtype)
            {
                case FormType.Sum:
                    base.ExplainList.Add("1.", "本表學校類型係指【公立、市立、私立】大學校院等分類；學校體系係指【大學校院、技專校院、宗教研修學院】等；學校名稱係指【學校校名】。");
                    base.ExplainList.Add("2.", "本表「至學期底總休學人數」係指於資料統計之學期內，至學期底總休學人數，不包括選讀生、學分班、保留入學資格或無學籍之學生。學生休學因素說明如下：");
                    base.ExplainList.Add("2-1", "因病因素：係指因為身心狀況不佳而休學者。");
                    base.ExplainList.Add("2-2", "因經濟因素：係指考量經濟狀況而休學者。");
                    base.ExplainList.Add("2-3", "因學業志趣因素：係指因學業困難或志趣不合而休學者。");
                    base.ExplainList.Add("2-4", "因工作需求因素：係指因工作而辦理休學者。");
                    base.ExplainList.Add("2-5", "因懷孕因素：係指女性因懷孕而辦理休學者。");
                    base.ExplainList.Add("2-6", "因育嬰因素：係指因育嬰而辦理休學者。");
                    base.ExplainList.Add("2-7", "其他因素：係非屬上述原因者歸之。");
                    base.ExplainList.Add("3.", "資料統計時間：配合【大學校院校務資料庫】之「學12.學生休學人數統計表」及【全國技專校院校務基本資料庫】之「表4-4-1.休、退學人數暨原因資料表」蒐集時間（每年3月及10月統計前一學期資料）統計；另本表100.10期不蒐集特殊專班資料。");
                    break;
                case FormType.Detail:
                    base.ExplainList.Add("1.", "本表學校類型係指【公立、市立、私立】大學校院等分類；學校體系係指【大學校院、技專校院、宗教研修學院】等；學校名稱係指【學校校名】。");
                    base.ExplainList.Add("2.", "本表「學制」係指【二專(日間)、二專(進修)、五專、學士班(日間)、學士班(進修)、碩士班(日間)、碩士在職專班、博士班】。");
                    base.ExplainList.Add("3.", "本表學生「身分類別」包括「非原住民族學生」及「原住民學生」等2類：");
                    base.ExplainList.Add("3-1", "非原住民族學生：以具正式學籍之在學學生為計算基準，但不包括原住民。");
                    base.ExplainList.Add("3-2", "原住民族學生：以具正式學籍之在學學生，且具原住民族身份者為計算基準。");

                    base.ExplainList.Add("4.", "本表「學期內新辦理休學人數」係指於資料統計之學期內新申請之休學人數，不包括本學期提出續休者、選讀生、學分班、保留入學資格或無學籍之學生。學生休學因素包括：");
                    base.ExplainList.Add("4-1", "因病因素：係指因為身心狀況不佳而休學者。");
                    base.ExplainList.Add("4-2", "因經濟因素：係指考量經濟狀況而休學者。");
                    base.ExplainList.Add("4-3", "因學業志趣因素：係指因學業困難或志趣不合而休學者。");
                    base.ExplainList.Add("4-4", "因工作需求因素：係指因工作而辦理休學者。");
                    base.ExplainList.Add("4-5", "因懷孕因素：係指女性因懷孕而辦理休學者。");
                    base.ExplainList.Add("4-6", "因育嬰因素：係指因育嬰而辦理休學者。");
                    base.ExplainList.Add("4-7", "其他因素：係非屬上述原因者歸之。");
                    base.ExplainList.Add("5.", "本表「學期內休學減少人數」係指於資料統計之學期內，總休學減少之人數，包括因辦理復學、因懷孕因素消失復學、因育嬰因素消失復學、其他因素等。若學生為休學逾期未復學者或由「休學狀態」轉變為「退學狀態」者，則列計在「其他因素」。");
                    base.ExplainList.Add("6.", "本表「至學期底總休學人數」係指至學期底仍為「休學」之學生人數，亦即除學期內新增辦理休學人數外，尚包括以前學期休學尚未復學之人數，故本表無論全學年休學或僅休第1(或2)學期者，均須列計。");
                    base.ExplainList.Add("7.", "資料統計時間：配合【大學校院校務資料庫】之「學12.學生休學人數統計表」及【全國技專校院校務基本資料庫】之「表4-4-1.休、退學人數暨原因資料表」蒐集時間（每年3月及10月統計前一學期資料）統計；另本表100.10期不蒐集特殊專班資料。");
                    break;
            }
        }
    }

    public class Student13 : Statisticalform, FormField
    {
        public Student13(FormType Type)
            : base()
        {
            base.Table = "Student13";
            base.SumHeaderColumns = 19;
            base.DetailHeaderColumns = 24;
            base.SumSql = string.Format(@"SELECT *
FROM
(
	SELECT
	YEAR,SEMESTER,UNIVERSITY_ID,UKIND,UTYPE,D_1_COUNT,D_2_COUNT,D_3_COUNT,
	SUM(D_9_COUNT) AS D_9_COUNT,SUM(D_10_COUNT) AS D_10_COUNT,
	SUM(D_11_COUNT) AS D_11_COUNT,SUM(D_12_COUNT) AS D_12_COUNT,SUM(D_13_COUNT) AS D_13_COUNT,SUM(D_14_COUNT) AS D_14_COUNT,SUM(D_15_COUNT) AS D_15_COUNT
	,'該期未蒐集' AS D_16_COUNT
	,'該期未蒐集' AS D_17_COUNT
	,SUM(D_18_COUNT) AS D_18_COUNT,SUM(D_19_COUNT) AS D_19_COUNT,SUM(D_20_COUNT) AS D_20_COUNT,SUM(D_21_COUNT) AS D_21_COUNT,SUM(D_22_COUNT) AS D_22_COUNT, ACTIVE
	FROM SYS_RPT_S14_SUM_VIEW
	WHERE UTYPE NOT IN ('Air') and DEP_DET_TYPE not in ('TNB1', 'TNB4') AND YEAR BETWEEN 99 AND 104
	GROUP BY
	YEAR,SEMESTER,UNIVERSITY_ID,UKIND,UTYPE,D_1_COUNT,D_2_COUNT,D_3_COUNT, ACTIVE

	UNION ALL

	SELECT
	YEAR,SEMESTER,UNIVERSITY_ID,UKIND,UTYPE,D_1_COUNT,D_2_COUNT,D_3_COUNT,
	SUM(D_9_COUNT) AS D_9_COUNT,SUM(D_10_COUNT) AS D_10_COUNT,
	SUM(D_11_COUNT) AS D_11_COUNT,SUM(D_12_COUNT) AS D_12_COUNT,SUM(D_13_COUNT) AS D_13_COUNT,SUM(D_14_COUNT) AS D_14_COUNT,SUM(D_15_COUNT) AS D_15_COUNT
	,CAST(SUM(CAST (D_16_COUNT AS INT))AS VARCHAR) AS D_16_COUNT
	,CAST(SUM(CAST (D_17_COUNT AS INT))AS VARCHAR) AS D_17_COUNT
	,SUM(D_18_COUNT) AS D_18_COUNT,SUM(D_19_COUNT) AS D_19_COUNT,SUM(D_20_COUNT) AS D_20_COUNT,SUM(D_21_COUNT) AS D_21_COUNT,SUM(D_22_COUNT) AS D_22_COUNT, ACTIVE
	FROM SYS_RPT_S14_SUM_VIEW
	WHERE UTYPE NOT IN ('Air') and DEP_DET_TYPE not in ('TNB1', 'TNB4') AND YEAR NOT BETWEEN 99 AND 104
	GROUP BY
	YEAR,SEMESTER,UNIVERSITY_ID,UKIND,UTYPE,D_1_COUNT,D_2_COUNT,D_3_COUNT, ACTIVE
)UNION1
ORDER BY UNIVERSITY_ID,YEAR,SEMESTER");
            base.DetailSql = string.Format(@"SELECT *
FROM
(
	SELECT
	YEAR,SEMESTER,UNIVERSITY_ID,UKIND,UTYPE,CLASS_ID,HEIP_EDU_SYSTEM AS DEP_DET_TYPE, GENDER AS FILTER1, ISRACE AS FILTER2,
	D_1_COUNT,D_2_COUNT,D_3_COUNT,DEPARTMENT_ID,D_5_COUNT,HEIP_EDU_SYSTEM_NAME AS D_6_COUNT,D_7_COUNT,D_8_COUNT
	,SUM(D_9_COUNT) AS D_9_COUNT,SUM(D_10_COUNT) AS D_10_COUNT,SUM(D_11_COUNT) AS D_11_COUNT
	,SUM(D_12_COUNT) AS D_12_COUNT,SUM(D_13_COUNT) AS D_13_COUNT,SUM(D_14_COUNT) AS D_14_COUNT
	,SUM(D_15_COUNT) AS D_15_COUNT
	,'該期未蒐集' AS D_16_COUNT
	,'該期未蒐集' AS D_17_COUNT
	,SUM(D_18_COUNT) AS D_18_COUNT,SUM(D_19_COUNT) AS D_19_COUNT,SUM(D_20_COUNT) AS D_20_COUNT,SUM(D_21_COUNT) AS D_21_COUNT,SUM(D_22_COUNT) AS D_22_COUNT
	,S14.ACTIVE
	,SORTING_CODE
	FROM SYS_RPT_S14_SUM_VIEW S14
	JOIN SSYS_COMBOBOX_LIST SN ON S14.HEIP_EDU_SYSTEM = SN.DATA_ID AND SN.DATA_TYPE = 'EDU_SYSTEM'
	WHERE UTYPE NOT IN ('Air') and DEP_DET_TYPE not in ('TNB1', 'TNB4') AND YEAR BETWEEN 99 AND 104
	GROUP BY
	YEAR,SEMESTER,UNIVERSITY_ID,UKIND,UTYPE,CLASS_ID,DEPARTMENT_ID,HEIP_EDU_SYSTEM, GENDER, ISRACE,
	D_1_COUNT,D_2_COUNT,D_3_COUNT,D_5_COUNT,HEIP_EDU_SYSTEM_NAME,D_7_COUNT,D_8_COUNT,S14.ACTIVE,SORTING_CODE

	UNION ALL

	SELECT
	YEAR,SEMESTER,UNIVERSITY_ID,UKIND,UTYPE,CLASS_ID,HEIP_EDU_SYSTEM AS DEP_DET_TYPE, GENDER AS FILTER1, ISRACE AS FILTER2,
	D_1_COUNT,D_2_COUNT,D_3_COUNT,DEPARTMENT_ID,D_5_COUNT,HEIP_EDU_SYSTEM_NAME AS D_6_COUNT,D_7_COUNT,D_8_COUNT
	,SUM(D_9_COUNT) AS D_9_COUNT,SUM(D_10_COUNT) AS D_10_COUNT,SUM(D_11_COUNT) AS D_11_COUNT
	,SUM(D_12_COUNT) AS D_12_COUNT,SUM(D_13_COUNT) AS D_13_COUNT,SUM(D_14_COUNT) AS D_14_COUNT
	,SUM(D_15_COUNT) AS D_15_COUNT
	,CAST(SUM(CAST (D_16_COUNT AS INT))AS VARCHAR) AS D_16_COUNT
	,CAST(SUM(CAST (D_17_COUNT AS INT))AS VARCHAR) AS D_17_COUNT
	,SUM(D_18_COUNT) AS D_18_COUNT,SUM(D_19_COUNT) AS D_19_COUNT,SUM(D_20_COUNT) AS D_20_COUNT,SUM(D_21_COUNT) AS D_21_COUNT,SUM(D_22_COUNT) AS D_22_COUNT
	,S14.ACTIVE
	,SORTING_CODE
	FROM SYS_RPT_S14_SUM_VIEW S14
	JOIN SSYS_COMBOBOX_LIST SN ON S14.HEIP_EDU_SYSTEM = SN.DATA_ID AND SN.DATA_TYPE = 'EDU_SYSTEM'
	WHERE UTYPE NOT IN ('Air') and DEP_DET_TYPE not in ('TNB1', 'TNB4') AND YEAR NOT BETWEEN 99 AND 104
	GROUP BY
	YEAR,SEMESTER,UNIVERSITY_ID,UKIND,UTYPE,CLASS_ID,DEPARTMENT_ID,HEIP_EDU_SYSTEM, GENDER, ISRACE,
	D_1_COUNT,D_2_COUNT,D_3_COUNT,D_5_COUNT,HEIP_EDU_SYSTEM_NAME,D_7_COUNT,D_8_COUNT,S14.ACTIVE,SORTING_CODE
)UNION1
ORDER BY UNIVERSITY_ID, YEAR,SEMESTER,DEPARTMENT_ID,SORTING_CODE");
            base.Formtype = Type;
            base.DataBind();
        }
        public override void BeginCreateSumResult(ref DataTable dt)
        {
            foreach (DataRow row in FilterDataTable.Rows)
            {
                if (row["D_16_count"].ToString() == "該期未蒐集")
                    row["D_16_count"] = 0;
                if (row["D_17_count"].ToString() == "該期未蒐集")
                    row["D_17_count"] = 0;                
            }
            FilterDataTable.AcceptChanges();

            dt = (from row in base.FilterDataTable.AsEnumerable()
                  group row by
                  new
                  {
                      YEAR = row.Field<int>("YEAR"),
                      SEMESTER = row.Field<int>("SEMESTER")

                  } into g
                  orderby g.Key.YEAR
                  select new
                  {
                      YEAR = g.Key.YEAR.ToString(),
                      SEMESTER = g.Key.SEMESTER.ToString(),
                      D_1_COUNT = string.Empty,
                      D_9_COUNT = g.Sum(x => double.Parse(x["D_9_COUNT"].ToString())),
                      D_10_COUNT = g.Sum(x => double.Parse(x["D_10_COUNT"].ToString())),
                      D_11_COUNT = g.Sum(x => double.Parse(x["D_11_COUNT"].ToString())),
                      D_12_COUNT = g.Sum(x => double.Parse(x["D_12_COUNT"].ToString())),
                      D_13_COUNT = g.Sum(x => double.Parse(x["D_13_COUNT"].ToString())),
                      D_14_COUNT = g.Sum(x => double.Parse(x["D_14_COUNT"].ToString())),
                      D_15_COUNT = g.Sum(x => double.Parse(x["D_15_COUNT"].ToString())),
                      D_16_COUNT = g.Sum(x => double.Parse(x["D_16_COUNT"].ToString())),
                      D_17_COUNT = g.Sum(x => double.Parse(x["D_17_COUNT"].ToString())),
                      D_18_COUNT = g.Sum(x => double.Parse(x["D_18_COUNT"].ToString())),
                      D_19_COUNT = g.Sum(x => double.Parse(x["D_19_COUNT"].ToString())),
                      D_20_COUNT = g.Sum(x => double.Parse(x["D_20_COUNT"].ToString())),
                      D_21_COUNT = g.Sum(x => double.Parse(x["D_21_COUNT"].ToString())),
                      D_22_COUNT = g.Sum(x => double.Parse(x["D_22_COUNT"].ToString()))
                  }).AsDataTable();
            base.BeginCreateSumResult(ref dt);
        }
        public IQueryable<Table> PagerResult()
        {
            throw new NotImplementedException();
        }
        public override void CreateExplainList()
        {
            base.CreateExplainList();
            switch (base.Formtype)
            {
                case FormType.Sum:
                    base.ExplainList.Add("1.", "本表學校類型係指【公立、市立、私立】大學校院等分類；學校體系係指【大學校院、技專校院、宗教研修學院】等；學校名稱係指【學校校名】。");
                    base.ExplainList.Add("2.", "本表「至學期底總休學人數」係指於資料統計之學期內，至學期底總休學人數，不包括選讀生、學分班、保留入學資格或無學籍之學生。學生休學因素說明如下：");
                    base.ExplainList.Add("2-1", "因病因素：係指因為身心狀況不佳而休學者。");
                    base.ExplainList.Add("2-2", "因經濟因素：係指考量經濟狀況而休學者。");
                    base.ExplainList.Add("2-3", "因學業志趣因素：係指因學業困難或志趣不合而休學者。");
                    base.ExplainList.Add("2-4", "因工作需求因素：係指因工作而辦理休學者。");
                    base.ExplainList.Add("2-5", "因懷孕因素：係指女性因懷孕而辦理休學者。");
                    base.ExplainList.Add("2-6", "因育嬰因素：係指因育嬰而辦理休學者。");
                    base.ExplainList.Add("2-7", "其他因素：係非屬上述原因者歸之。");
                    base.ExplainList.Add("3.", "資料統計時間：配合【大學校院校務資料庫】之「學12.學生休學人數統計表」及【全國技專校院校務基本資料庫】之「表4-4-1.休、退學人數暨原因資料表」蒐集時間（每年3月及10月統計前一學期資料）統計；另本表100.10期不蒐集特殊專班資料。");
                    break;
                case FormType.Detail:
                    base.ExplainList.Add("1.", "本表學校類型係指【公立、市立、私立】大學校院等分類；學校體系係指【大學校院、技專校院、宗教研修學院】等；學校名稱係指【學校校名】。");
                    base.ExplainList.Add("2.", "本表「學制」係指【二專(日間)、二專(進修)、五專、學士班(日間)、學士班(進修)、碩士班(日間)、碩士在職專班、博士班】。");
                    base.ExplainList.Add("3.", "本表學生「身分類別」包括「非原住民族學生」及「原住民學生」等2類：");
                    base.ExplainList.Add("3-1", "非原住民族學生：以具正式學籍之在學學生為計算基準，但不包括原住民。");
                    base.ExplainList.Add("3-2", "原住民族學生：以具正式學籍之在學學生，且具原住民族身份者為計算基準。");

                    base.ExplainList.Add("4.", "本表「學期內新辦理休學人數」係指於資料統計之學期內新申請之休學人數，不包括本學期提出續休者、選讀生、學分班、保留入學資格或無學籍之學生。學生休學因素包括：");
                    base.ExplainList.Add("4-1", "因病因素：係指因為身心狀況不佳而休學者。");
                    base.ExplainList.Add("4-2", "因經濟因素：係指考量經濟狀況而休學者。");
                    base.ExplainList.Add("4-3", "因學業志趣因素：係指因學業困難或志趣不合而休學者。");
                    base.ExplainList.Add("4-4", "因工作需求因素：係指因工作而辦理休學者。");
                    base.ExplainList.Add("4-5", "因懷孕因素：係指女性因懷孕而辦理休學者。");
                    base.ExplainList.Add("4-6", "因育嬰因素：係指因育嬰而辦理休學者。");
                    base.ExplainList.Add("4-7", "其他因素：係非屬上述原因者歸之。");
                    base.ExplainList.Add("5.", "本表學生退學因素，除上述外，亦包括學生遭「開除學籍因素」及「死亡」等因素。");
                    base.ExplainList.Add("6.", "資料統計時間：配合【大學校院校務資料庫】之「學13.學生退學人數統計表」及【全國技專校院校務基本資料庫】之「表4-4-1.休、退學人數暨原因資料表」蒐集時間（每年3月及10月統計前一學期資料）統計；另本表100.10期不蒐集特殊專班資料。");
                    break;
            }
        }
    }

    public class 在學生休退學學生統計表 : Statisticalform, FormField
    {
        public 在學生休退學學生統計表(FormType Type)
            : base()
        {
            base.Table = "在學生休退學學生統計表";
            base.SumHeaderColumns = 9;
            base.DetailHeaderColumns = 0;
            base.SumSql = string.Format(@"--[學1 full join 休學(使用學1當期校名版)] full join 退學(使用學1當期校名版)
SELECT
CASE WHEN F1.YEAR IS NULL THEN F2.YEAR ELSE F1.YEAR END AS YEAR
,CASE WHEN F1.SEMESTER IS NULL THEN F2.SEMESTER ELSE F1.SEMESTER END AS SEMESTER
,CASE WHEN F1.UNIVERSITY_ID IS NULL THEN F2.UNIVERSITY_ID ELSE F1.UNIVERSITY_ID END AS UNIVERSITY_ID
,CASE WHEN F1.UKIND IS NULL THEN F2.UKIND ELSE F1.UKIND END AS UKIND
,CASE WHEN F1.UTYPE IS NULL THEN F2.UTYPE ELSE F1.UTYPE END AS UTYPE
,CASE WHEN F1.DEP_DET_TYPE IS NULL THEN F2.DEP_DET_TYPE ELSE F1.DEP_DET_TYPE END AS DEP_DET_TYPE
,CASE WHEN F1.D_1_COUNT IS NULL THEN F2.D_1_COUNT ELSE F1.D_1_COUNT END AS D_1_COUNT
,CASE WHEN F1.D_2_COUNT IS NULL THEN F2.D_2_COUNT ELSE F1.D_2_COUNT END AS D_2_COUNT
,CASE WHEN F1.D_3_COUNT IS NULL THEN F2.D_3_COUNT ELSE F1.D_3_COUNT END AS D_3_COUNT
,CASE WHEN F1.D_5_COUNT IS NULL THEN F2.D_5_COUNT ELSE F1.D_5_COUNT END AS D_5_COUNT

,CASE WHEN F2.YEAR = 101 AND F2.SEMESTER=2 AND F2.D_3_COUNT = '臺北市立大學' AND F1.D_10_COUNT IS NULL THEN '本期無資料'
WHEN F2.YEAR = 102 AND F2.SEMESTER=2 AND F2.D_3_COUNT = '國立屏東大學' AND F1.D_10_COUNT IS NULL THEN '本期無資料'
ELSE CONVERT(varchar,ISNULL(D_10_COUNT,'0'))
END AS D_6_COUNT
,CASE WHEN F2.YEAR = 101 AND F2.SEMESTER=2 AND F2.D_3_COUNT = '臺北市立大學' AND F1.D_10_COUNT IS NULL THEN '本期無資料'
WHEN F2.YEAR = 102 AND F2.SEMESTER=2 AND F2.D_3_COUNT = '國立屏東大學' AND F1.D_10_COUNT IS NULL THEN '本期無資料'
ELSE CONVERT(varchar,ISNULL(D_33_COUNT,'0'))
END AS D_7_COUNT
,CASE WHEN F1.YEAR = 101 AND F1.SEMESTER=2 AND F1.D_3_COUNT IN ('臺北市立教育大學','臺北市立體育學院') AND F2.D_22_COUNT IS NULL THEN '本期無資料'
WHEN F1.YEAR = 102 AND F1.SEMESTER=2 AND F1.D_3_COUNT IN ('國立屏東教育大學','國立屏東商業技術學院') AND F2.D_22_COUNT IS NULL THEN '本期無資料'
ELSE CONVERT(varchar,ISNULL(D_22_COUNT,'0'))
END AS D_8_COUNT
,CASE WHEN F1.ACTIVE IS NULL THEN F2.ACTIVE ELSE F1.ACTIVE END AS ACTIVE
,CASE WHEN F1.SORTING_CODE IS NULL THEN F2.SORTING_CODE ELSE F1.SORTING_CODE END AS SORTING_CODE
FROM
(
	select
	CASE WHEN T1.YEAR IS NULL THEN T2.YEAR ELSE T1.YEAR END AS YEAR
	,CASE WHEN T1.SEMESTER IS NULL THEN T2.SEMESTER ELSE T1.SEMESTER END AS SEMESTER
	,CASE WHEN T1.UNIVERSITY_ID IS NULL THEN T2.UNIVERSITY_ID ELSE T1.UNIVERSITY_ID END AS UNIVERSITY_ID
	,CASE WHEN T1.UKIND IS NULL THEN T2.UKIND ELSE T1.UKIND END AS UKIND
	,CASE WHEN T1.UTYPE IS NULL THEN T2.UTYPE ELSE T1.UTYPE END AS UTYPE
	,CASE WHEN T1.DEP_DET_TYPE IS NULL THEN T2.DEP_DET_TYPE ELSE T1.DEP_DET_TYPE END AS DEP_DET_TYPE
	,CASE WHEN T1.D_1_COUNT IS NULL THEN T2.D_1_COUNT ELSE T1.D_1_COUNT END AS D_1_COUNT
	,CASE WHEN T1.D_2_COUNT IS NULL THEN T2.D_2_COUNT ELSE T1.D_2_COUNT END AS D_2_COUNT
	,CASE WHEN T1.D_3_COUNT IS NULL THEN T2.D_3_COUNT ELSE T1.D_3_COUNT END AS D_3_COUNT
	,CASE WHEN T1.D_5_COUNT IS NULL THEN T2.D_5_COUNT ELSE T1.D_5_COUNT END AS D_5_COUNT
	
	,CASE WHEN T2.YEAR = 101 AND T2.SEMESTER=2 AND T2.D_3_COUNT = '臺北市立大學' AND T1.D_10_COUNT IS NULL THEN '本期無資料'
	WHEN T2.YEAR = 102 AND T2.SEMESTER=2 AND T2.D_3_COUNT = '國立屏東大學' AND T1.D_10_COUNT IS NULL THEN '本期無資料'
	ELSE CONVERT(varchar,ISNULL(D_10_COUNT,'0')) --CONVERT(varchar, D_10_COUNT)
	END AS D_10_COUNT
	--,CASE WHEN T1.D_10_COUNT IS NULL THEN '0' ELSE T1.D_10_COUNT END AS D_10_COUNT
	,CASE WHEN T1.YEAR = 101 AND T1.SEMESTER=2 AND T1.D_3_COUNT IN ('臺北市立教育大學','臺北市立體育學院') AND T2.D_33_COUNT IS NULL THEN '本期無資料'
	WHEN T1.YEAR = 102 AND T1.SEMESTER=2 AND T1.D_3_COUNT IN ('國立屏東教育大學','國立屏東商業技術學院') AND T2.D_33_COUNT IS NULL THEN '本期無資料'
	ELSE CONVERT(varchar,ISNULL(D_33_COUNT,'0')) --CONVERT(varchar, D_10_COUNT)
	END AS D_33_COUNT	
	--,CASE WHEN T2.D_33_COUNT IS NULL THEN '0' ELSE T2.D_33_COUNT END AS D_33_COUNT	
	
	--,CASE WHEN T2.D_22_COUNT IS NULL THEN 0 ELSE T2.D_22_COUNT END AS D_22_COUNT
	,CASE WHEN T1.ACTIVE IS NULL THEN T2.ACTIVE ELSE T1.ACTIVE END AS ACTIVE
	,CASE WHEN T1.SORTING_CODE IS NULL THEN T2.SORTING_CODE ELSE T1.SORTING_CODE END AS SORTING_CODE
	from
	(			
			--學1
			SELECT
			YEAR,SEMESTER,UNIVERSITY_ID,UKIND,UTYPE,HEIP_EDU_SYSTEM AS DEP_DET_TYPE,
			D_1_COUNT,D_2_COUNT,D_3_COUNT,HEIP_EDU_SYSTEM_NAME AS D_5_COUNT
			,SUM(D_10_COUNT) AS D_10_COUNT, S1.ACTIVE,SORTING_CODE
			FROM SYS_RPT_S1_SUM_VIEW S1
			JOIN SSYS_COMBOBOX_LIST SN ON S1.HEIP_EDU_SYSTEM = SN.DATA_ID AND SN.DATA_TYPE = 'EDU_SYSTEM'
			where UTYPE not in ('air') and DEP_DET_TYPE not in ('TNB1', 'TNB4') AND (YEAR != 106
			--(select top 1 year from SYS_RPT_S1_SUM_VIEW order by year desc)
			 --OR SEMESTER != 2
            )
			GROUP BY
			YEAR,SEMESTER,UNIVERSITY_ID,UKIND,UTYPE,HEIP_EDU_SYSTEM,
			D_1_COUNT,D_2_COUNT,D_3_COUNT,HEIP_EDU_SYSTEM_NAME, S1.ACTIVE,SORTING_CODE
			--ORDER BY YEAR,SEMESTER,UNIVERSITY_ID,SORTING_CODE		
	)t1
	full outer join
	(			
		select
		YEAR,SEMESTER
		, case when b.a is not null then b.a else a.UNIVERSITY_ID end as UNIVERSITY_ID
		,UKIND
		,UTYPE
		,DEP_DET_TYPE
		,D_1_COUNT,D_2_COUNT
		,case when b.b is not null then b.b else a.D_3_COUNT end as D_3_COUNT
		,D_5_COUNT
		,D_33_COUNT
		,ACTIVE
		,SORTING_CODE
		from
		(	
				--休學
				SELECT
				YEAR,SEMESTER,UNIVERSITY_ID,UKIND,UTYPE,HEIP_EDU_SYSTEM AS DEP_DET_TYPE,
				D_1_COUNT,D_2_COUNT,D_3_COUNT,HEIP_EDU_SYSTEM_NAME AS D_5_COUNT
				,SUM(D_33_COUNT) AS D_33_COUNT
				, S13.ACTIVE
				,SORTING_CODE
				FROM SYS_RPT_S13_SUM_VIEW S13
				JOIN SSYS_COMBOBOX_LIST SN ON S13.HEIP_EDU_SYSTEM = SN.DATA_ID AND SN.DATA_TYPE = 'EDU_SYSTEM'
				WHERE UTYPE NOT IN ('Air') AND YEAR <> 99 AND D_33_COUNT <> 0 and DEP_DET_TYPE not in ('TNB1', 'TNB4')-- and year BETWEEN 99 AND 104	 
				GROUP BY
				YEAR,SEMESTER,UNIVERSITY_ID,UKIND,UTYPE,HEIP_EDU_SYSTEM, 
				D_1_COUNT,D_2_COUNT,D_3_COUNT,HEIP_EDU_SYSTEM_NAME, S13.ACTIVE,SORTING_CODE
				--ORDER BY YEAR,SEMESTER,UNIVERSITY_ID,SORTING_CODE			
		)a
		left join
		(
			SELECT * FROM Table_3 where g is not null and a not in ('0040','0136','3001','3102')
		)b
		on a.UNIVERSITY_ID = b.c and a.year = b.g and a.semester = b.h

	)t2
	on T1.YEAR=T2.YEAR AND T1.SEMESTER = T2.SEMESTER AND T1.UNIVERSITY_ID = T2.UNIVERSITY_ID AND T1.DEP_DET_TYPE = T2.DEP_DET_TYPE
)F1
FULL OUTER JOIN
(
	--退學(使用學1當期校名版)
	select
	YEAR,SEMESTER
	, case when b.a is not null then b.a else a.UNIVERSITY_ID end as UNIVERSITY_ID
	,UKIND
	,UTYPE
	,DEP_DET_TYPE
	,D_1_COUNT,D_2_COUNT
	,case when b.b is not null then b.b else a.D_3_COUNT end as D_3_COUNT
	,D_5_COUNT
	,D_22_COUNT
	,ACTIVE
	,SORTING_CODE
	from
	(
		--退學
		SELECT
		YEAR,SEMESTER,UNIVERSITY_ID,UKIND,UTYPE,HEIP_EDU_SYSTEM AS DEP_DET_TYPE,
		D_1_COUNT,D_2_COUNT,D_3_COUNT,HEIP_EDU_SYSTEM_NAME AS D_5_COUNT
		,SUM(D_22_COUNT) AS D_22_COUNT
		,S14.ACTIVE
		,SORTING_CODE
		FROM SYS_RPT_S14_SUM_VIEW S14
		JOIN SSYS_COMBOBOX_LIST SN ON S14.HEIP_EDU_SYSTEM = SN.DATA_ID AND SN.DATA_TYPE = 'EDU_SYSTEM'
		WHERE UTYPE NOT IN ('Air') AND YEAR <> 99 and DEP_DET_TYPE not in ('TNB1', 'TNB4')
		GROUP BY
		YEAR,SEMESTER,UNIVERSITY_ID,UKIND,UTYPE,HEIP_EDU_SYSTEM,
		D_1_COUNT,D_2_COUNT,D_3_COUNT,HEIP_EDU_SYSTEM_NAME,S14.ACTIVE,SORTING_CODE
		--ORDER BY YEAR,SEMESTER,UNIVERSITY_ID,SORTING_CODE
	)a
	left join
	(
		SELECT * FROM Table_3 where g is not null and a not in ('0040','0136','3001','3102')
	)b
	on a.UNIVERSITY_ID = b.c and a.year = b.g and a.semester = b.h	
)F2
ON F1.YEAR=F2.YEAR AND F1.SEMESTER = F2.SEMESTER AND F1.UNIVERSITY_ID = F2.UNIVERSITY_ID AND F1.DEP_DET_TYPE = F2.DEP_DET_TYPE
ORDER BY YEAR,SEMESTER,UNIVERSITY_ID,SORTING_CODE");
            base.DetailSql = string.Format(@"");
            base.Formtype = Type;
            base.DataBind();
        }
        public override void BeginCreateSumResult(ref DataTable dt)
        {
            foreach (DataRow row in FilterDataTable.Rows)
            {
                if (row["D_6_count"].ToString() == "本期無資料")
                    row["D_6_count"] = 0;
                if (row["D_7_count"].ToString() == "本期無資料")
                    row["D_7_count"] = 0;
                if (row["D_8_count"].ToString() == "本期無資料")
                    row["D_8_count"] = 0;
            }
            FilterDataTable.AcceptChanges();

            dt = (from row in base.FilterDataTable.AsEnumerable()
                  group row by
                  new
                  {
                      YEAR = row.Field<int>("YEAR"),
                      SEMESTER = row.Field<int>("SEMESTER")

                  } into g
                  orderby g.Key.YEAR
                  select new
                  {
                      YEAR = g.Key.YEAR.ToString(),
                      SEMESTER = g.Key.SEMESTER.ToString(),
                      D_1_COUNT = string.Empty,
                      D_6_COUNT = g.Sum(x => double.Parse(x["D_6_COUNT"].ToString())),
                      D_7_COUNT = g.Sum(x => double.Parse(x["D_7_COUNT"].ToString())),
                      D_8_COUNT = g.Sum(x => double.Parse(x["D_8_COUNT"].ToString()))                      
                  }).AsDataTable();
            base.BeginCreateSumResult(ref dt);
        }
        public IQueryable<Table> PagerResult()
        {
            throw new NotImplementedException();
        }
        public override void CreateExplainList()
        {
            base.CreateExplainList();
            switch (base.Formtype)
            {
                case FormType.Sum:                    
                    break;
                case FormType.Detail:                    
                    break;
            }
        }
    }

    public class Student14 : Statisticalform, FormField
    {
        public Student14(FormType Type)
            : base()
        {
            base.Table = "Student14";
            base.SumHeaderColumns = 26;
            base.DetailHeaderColumns = 29;
            base.SumSql = string.Format(@"SELECT
YEAR,SEMESTER,UNIVERSITY_ID,UKIND,UTYPE,D_1_COUNT,D_2_COUNT,D_3_COUNT,
SUM(D_7_COUNT) AS D_7_COUNT,SUM(D_8_COUNT) AS D_8_COUNT,SUM(D_9_COUNT) AS D_9_COUNT,SUM(D_10_COUNT) AS D_10_COUNT,
SUM(D_11_COUNT) AS D_11_COUNT,SUM(D_12_COUNT) AS D_12_COUNT,
SUM(D_13_COUNT) AS D_13_COUNT,SUM(D_14_COUNT) AS D_14_COUNT,SUM(D_15_COUNT) AS D_15_COUNT,SUM(D_16_COUNT) AS D_16_COUNT,
SUM(D_17_COUNT) AS D_17_COUNT,SUM(D_18_COUNT) AS D_18_COUNT,SUM(D_19_COUNT) AS D_19_COUNT,SUM(D_20_COUNT) AS D_20_COUNT,
SUM(D_21_COUNT) AS D_21_COUNT,SUM(D_22_COUNT) AS D_22_COUNT,
SUM(D_23_COUNT) AS D_23_COUNT,SUM(D_24_COUNT) AS D_24_COUNT,
SUM(D_25_COUNT) AS D_25_COUNT,SUM(D_26_COUNT) AS D_26_COUNT,SUM(D_27_COUNT) AS D_27_COUNT,SUM(D_28_COUNT) AS D_28_COUNT,
ACTIVE
FROM SYS_RPT_S15_SUM_VIEW
WHERE UTYPE NOT IN ('Air') and DEP_DET_TYPE not in ('TNB1', 'TNB4')
GROUP BY
YEAR,SEMESTER,UNIVERSITY_ID,UKIND,UTYPE,D_1_COUNT,D_2_COUNT,D_3_COUNT,ACTIVE
ORDER BY UNIVERSITY_ID,YEAR,SEMESTER");
            base.DetailSql = string.Format(@"SELECT
YEAR,SEMESTER,UNIVERSITY_ID,UKIND,UTYPE,GRADE,HEIP_EDU_SYSTEM AS DEP_DET_TYPE,GENDER AS FILTER1,
D_1_COUNT,D_2_COUNT,D_3_COUNT,HEIP_EDU_SYSTEM_NAME AS D_4_COUNT,CONVERT(NVARCHAR,D_5_COUNT) AS D_5_COUNT,D_6_COUNT
,SUM(D_7_COUNT) AS D_7_COUNT,SUM(D_8_COUNT) AS D_8_COUNT,SUM(D_9_COUNT) AS D_9_COUNT
,SUM(D_10_COUNT) AS D_10_COUNT,SUM(D_11_COUNT) AS D_11_COUNT,SUM(D_12_COUNT) AS D_12_COUNT
,SUM(D_13_COUNT) AS D_13_COUNT,SUM(D_14_COUNT) AS D_14_COUNT,SUM(D_15_COUNT) AS D_15_COUNT
,SUM(D_16_COUNT) AS D_16_COUNT,SUM(D_17_COUNT) AS D_17_COUNT,SUM(D_18_COUNT) AS D_18_COUNT
,SUM(D_19_COUNT) AS D_19_COUNT,SUM(D_20_COUNT) AS D_20_COUNT,SUM(D_21_COUNT) AS D_21_COUNT
,SUM(D_22_COUNT) AS D_22_COUNT,SUM(D_23_COUNT) AS D_23_COUNT,SUM(D_24_COUNT) AS D_24_COUNT
,SUM(D_25_COUNT) AS D_25_COUNT,SUM(D_26_COUNT) AS D_26_COUNT,SUM(D_27_COUNT) AS D_27_COUNT,SUM(D_28_COUNT) AS D_28_COUNT
,S15.ACTIVE
FROM SYS_RPT_S15_SUM_VIEW S15
JOIN SSYS_COMBOBOX_LIST SN ON S15.HEIP_EDU_SYSTEM = SN.DATA_ID AND SN.DATA_TYPE = 'EDU_SYSTEM'
WHERE UTYPE NOT IN ('Air') and DEP_DET_TYPE not in ('TNB1', 'TNB4')
GROUP BY
YEAR,SEMESTER,UNIVERSITY_ID,UKIND,UTYPE,GRADE,HEIP_EDU_SYSTEM,GENDER,
D_1_COUNT,D_2_COUNT,D_3_COUNT,HEIP_EDU_SYSTEM_NAME,D_5_COUNT,D_6_COUNT,S15.ACTIVE,SORTING_CODE
ORDER BY UNIVERSITY_ID, YEAR,SEMESTER,SORTING_CODE,GRADE");
            base.Formtype = Type;
            base.DataBind();
        }
        public override void BeginCreateSumResult(ref DataTable dt)
        {
            dt = (from row in base.FilterDataTable.AsEnumerable()
                  group row by
                  new
                  {
                      YEAR = row.Field<int>("YEAR"),
                      SEMESTER = row.Field<int>("SEMESTER")

                  } into g
                  orderby g.Key.YEAR
                  select new
                  {
                      YEAR = g.Key.YEAR.ToString(),
                      SEMESTER = g.Key.SEMESTER.ToString(),
                      D_1_COUNT = string.Empty,
                      D_7_COUNT = g.Sum(x => double.Parse(x["D_7_COUNT"].ToString())),
                      D_8_COUNT = g.Sum(x => double.Parse(x["D_8_COUNT"].ToString())),
                      D_9_COUNT = g.Sum(x => double.Parse(x["D_9_COUNT"].ToString())),
                      D_10_COUNT = g.Sum(x => double.Parse(x["D_10_COUNT"].ToString())),
                      D_11_COUNT = g.Sum(x => double.Parse(x["D_11_COUNT"].ToString())),
                      D_12_COUNT = g.Sum(x => double.Parse(x["D_12_COUNT"].ToString())),
                      D_13_COUNT = g.Sum(x => double.Parse(x["D_13_COUNT"].ToString())),
                      D_14_COUNT = g.Sum(x => double.Parse(x["D_14_COUNT"].ToString())),
                      D_15_COUNT = g.Sum(x => double.Parse(x["D_15_COUNT"].ToString())),
                      D_16_COUNT = g.Sum(x => double.Parse(x["D_16_COUNT"].ToString())),
                      D_17_COUNT = g.Sum(x => double.Parse(x["D_17_COUNT"].ToString())),
                      D_18_COUNT = g.Sum(x => double.Parse(x["D_18_COUNT"].ToString())),
                      D_19_COUNT = g.Sum(x => double.Parse(x["D_19_COUNT"].ToString())),
                      D_20_COUNT = g.Sum(x => double.Parse(x["D_20_COUNT"].ToString())),
                      D_21_COUNT = g.Sum(x => double.Parse(x["D_21_COUNT"].ToString())),
                      D_22_COUNT = g.Sum(x => double.Parse(x["D_22_COUNT"].ToString())),
                      D_23_COUNT = g.Sum(x => double.Parse(x["D_23_COUNT"].ToString())),
                      D_24_COUNT = g.Sum(x => double.Parse(x["D_24_COUNT"].ToString())),
                      D_25_COUNT = g.Sum(x => double.Parse(x["D_25_COUNT"].ToString())),
                      D_26_COUNT = g.Sum(x => double.Parse(x["D_26_COUNT"].ToString())),
                      D_27_COUNT = g.Sum(x => double.Parse(x["D_27_COUNT"].ToString())),
                      D_28_COUNT = g.Sum(x => double.Parse(x["D_28_COUNT"].ToString()))

                  }).AsDataTable();
            base.BeginCreateSumResult(ref dt);
        }
        public IQueryable<Table> PagerResult()
        {
            throw new NotImplementedException();
        }
        public override void CreateExplainList()
        {
            base.CreateExplainList();
            switch (base.Formtype)
            {
                case FormType.Sum:
                    base.ExplainList.Add("1.", "本表學校類型係指【公立、市立、私立】大學校院等分類；學校體系係指【大學校院、技專校院、宗教研修學院】等；學校名稱係指【學校校名】。");
                    base.ExplainList.Add("2.", "本表「年齡」係指實足年齡，計算方法為：");
                    base.ExplainList.Add("2-1", "出生月份在1至9月間者：A＝(今年)－(出生年)應計入A歲欄。");
                    base.ExplainList.Add("2-2", "出生月份在10至12月間者：A＝(今年)－(出生年)應計入A－1歲欄。");
                    base.ExplainList.Add("3.", "學生數以每年度10月15日在學且具備正式學籍之在學學生為計算基準，另全學年均在校外實習之學生，亦列入計算，但不包括休、退學學生、選讀生、學分班或無學籍學生。");
                    base.ExplainList.Add("4.", "資料統計時間：配合【大學校院校務資料庫】之「學14.年齡別學生人數表」及【全國技專校院校務基本資料庫】之「表4-15.學齡別學生人數」蒐集時間（每年10月15日）統計；另本表100.10期不蒐集特殊專班資料。");
                    break;
                case FormType.Detail:
                    base.ExplainList.Add("1.", "本表學校類型係指【公立、市立、私立】大學校院等分類；學校體系係指【大學校院、技專校院、宗教研修學院】等；學校名稱係指【學校校名】。");
                    base.ExplainList.Add("2.", "本表「學制」係指【二專(日間)、二專(進修)、五專、學士班(日間)、學士班(進修)、碩士班(日間)、碩士在職專班、博士班】。");
                    base.ExplainList.Add("3.", "本表「年齡」係指實足年齡，計算方法為：");
                    base.ExplainList.Add("3-1", "出生月份在1至9月間者：A＝(今年)－(出生年)應計入A歲欄。");
                    base.ExplainList.Add("3-2", "出生月份在10至12月間者：A＝(今年)－(出生年)應計入A－1歲欄。");

                    base.ExplainList.Add("4.", "學生數以每年度10月15日在學且具備正式學籍之在學學生為計算基準，另全學年均在校外實習之學生，亦列入計算，但不包括休、退學學生、選讀生、學分班或無學籍學生。");
                    base.ExplainList.Add("5.", "資料統計時間：配合【大學校院校務資料庫】之「學14.年齡別學生人數表」及【全國技專校院校務基本資料庫】之「表4-15.學齡別學生人數」蒐集時間（每年10月15日）統計；另本表100.10期不蒐集特殊專班資料。");
                    break;
            }
        }
    }

    public class Student15 : Statisticalform, FormField
    {
        public Student15(FormType Type)
            : base()
        {
            base.Table = "Student15";
            base.SumHeaderColumns = 6;
            base.DetailHeaderColumns = 9;
            base.SumSql = string.Format(@"SELECT
YEAR,UNIVERSITY_ID,UKIND,UTYPE,STUDYTYPE AS FILTER1,D_1_COUNT,D_2_COUNT,D_3_COUNT,D_6_COUNT
,SUM(D_7_COUNT) AS D_7_COUNT,ACTIVE
FROM SYS_RPT_S16_SUM_VIEW
WHERE UTYPE NOT IN ('AIR') and DEP_DET_TYPE not in ('TNB1', 'TNB4')
GROUP BY 
YEAR,UNIVERSITY_ID,UKIND,UTYPE,STUDYTYPE,D_1_COUNT,D_2_COUNT,D_3_COUNT,D_6_COUNT,ACTIVE
ORDER BY UNIVERSITY_ID,YEAR");
            base.DetailSql = string.Format(@"SELECT
YEAR,UNIVERSITY_ID,UKIND,UTYPE,CLASS_ID,HEIP_EDU_SYSTEM AS DEP_DET_TYPE,STUDYTYPE AS FILTER1,
D_1_COUNT,D_2_COUNT,D_3_COUNT,DEPARTMENT_ID,D_4_COUNT,HEIP_EDU_SYSTEM_NAME AS D_5_COUNT,D_6_COUNT
,SUM(D_7_COUNT) AS D_7_COUNT
,S16.ACTIVE
FROM 
SYS_RPT_S16_SUM_VIEW S16
JOIN SSYS_COMBOBOX_LIST SN ON S16.HEIP_EDU_SYSTEM = SN.DATA_ID AND SN.DATA_TYPE = 'EDU_SYSTEM'
WHERE UTYPE NOT IN ('AIR') and DEP_DET_TYPE not in ('TNB1', 'TNB4')
GROUP BY
YEAR,UNIVERSITY_ID,UKIND,UTYPE,CLASS_ID,DEPARTMENT_ID,HEIP_EDU_SYSTEM,STUDYTYPE,
D_1_COUNT,D_2_COUNT,D_3_COUNT,D_4_COUNT,HEIP_EDU_SYSTEM_NAME,D_6_COUNT,S16.ACTIVE,SORTING_CODE
ORDER BY UNIVERSITY_ID, YEAR,DEPARTMENT_ID,SORTING_CODE");
            base.Formtype = Type;
            base.DataBind();
        }
        public override void BeginCreateSumResult(ref DataTable dt)
        {
            dt = (from row in base.FilterDataTable.AsEnumerable()
                  group row by
                  new
                  {
                      YEAR = row.Field<int>("YEAR")

                  } into g
                  orderby g.Key.YEAR
                  select new
                  {
                      YEAR = g.Key.YEAR.ToString(),
                      D_1_COUNT = string.Empty,
                      D_7_COUNT = g.Sum(x => double.Parse(x["D_7_COUNT"].ToString())),
                  }).AsDataTable();
            base.BeginCreateSumResult(ref dt);
        }
        public IQueryable<Table> PagerResult()
        {
            throw new NotImplementedException();
        }
        public override void CreateExplainList()
        {
            base.CreateExplainList();
            switch (base.Formtype)
            {
                case FormType.Sum:
                    base.ExplainList.Add("1.", "本表學校類型係指【公立、市立、私立】大學校院等分類；學校體系係指【大學校院、技專校院、宗教研修學院】等；學校名稱係指【學校校名】。");
                    base.ExplainList.Add("2.", "本表「學生在學情況」係指依據學生在學情況蒐集，包括【在學學生；當學年度畢業生】，在學學生與當學年度畢業生身份不重複統計：");
                    base.ExplainList.Add("2-1", "在學學生：係指具正式學籍之在學學生，不包括就讀學分班、選讀生、無學籍學生、休退學生及保留入學資格之學生。");
                    base.ExplainList.Add("2-2", "當學年度畢業生：係指當學年度畢業之學生，於當年10月31日前通過公職考試者。例如：A生於100年6月6日畢業，並於100年10月31日通過公職考試，則A生可以列計於通過公職考試人次。");
                    base.ExplainList.Add("3.", "本表「通過公職考試人次」係指通過考選部辦理可取得公務人員任用資格之考試之人次，包括公務人員初等、普通、高等、特種考試與專門職業及技術人員普通、高等考試等。");
                    base.ExplainList.Add("4.", "資料統計時間：配合【大學校院校務資料庫】之「學17.學生通過公職考試與證照統計表」及【全國技專校院校務基本資料庫】之「表4-8.學生技術證照資料表」蒐集時間（每年10月統計前一學年度資料）統計；另本表100.10期不蒐集特殊專班資料。");
                    break;
                case FormType.Detail:
                    base.ExplainList.Add("1.", "本表學校類型係指【公立、市立、私立】大學校院等分類；學校體系係指【大學校院、技專校院、宗教研修學院】等；學校名稱係指【學校校名】；單位名稱係指【學校系、所、學位學程之名稱】。");
                    base.ExplainList.Add("2.", "本表「學制」係指【二專(日間)、二專(進修)、五專、學士班(日間)、學士班(進修)、碩士班(日間)、碩士在職專班、博士班】。");
                    base.ExplainList.Add("3.", "本表「學生在學情況」係指依據學生在學情況蒐集，包括【在學學生；當學年度畢業生】，在學學生與當學年度畢業生身份不重複統計：");
                    base.ExplainList.Add("3-1", "在學學生：係指具正式學籍之在學學生，不包括就讀學分班、選讀生、無學籍學生、休退學生及保留入學資格之學生。");
                    base.ExplainList.Add("3-2", "當學年度畢業生：係指當學年度畢業之學生，於當年10月31日前通過公職考試者。例如：A生於100年6月6日畢業，並於100年10月31日通過公職考試，則A生可以列計於通過公職考試人次。");

                    base.ExplainList.Add("4.", "本表「通過公職考試人次」係指通過考選部辦理可取得公務人員任用資格之考試之人次，包括公務人員初等、普通、高等、特種考試與專門職業及技術人員普通、高等考試等。");
                    base.ExplainList.Add("5.", "資料統計時間：配合【大學校院校務資料庫】之「學17.學生通過公職考試與證照統計表」及【全國技專校院校務基本資料庫】之「表4-8.學生技術證照資料表」蒐集時間（每年10月統計前一學年度資料）統計；另本表100.10期不蒐集特殊專班資料。");
                    break;
            }
        }
    }

    public class Student16 : Statisticalform, FormField
    {
        public Student16(FormType Type)
            : base()
        {
            base.Table = "Student16";
            base.SumHeaderColumns = 8;
            base.DetailHeaderColumns = 11;
            base.SumSql = string.Format(@"SELECT
YEAR,UNIVERSITY_ID,UKIND,UTYPE,STUDYTYPE AS FILTER1,D_1_COUNT,D_2_COUNT,D_3_COUNT,D_6_COUNT,
SUM(CONVERT(INT,D_7_COUNT)) AS D_7_COUNT,SUM(CONVERT(INT,D_8_COUNT)) AS D_8_COUNT,SUM(D_9_COUNT) AS D_9_COUNT
,ACTIVE
FROM SYS_RPT_S19_SUM_VIEW
WHERE UTYPE NOT IN ('AIR') and DEP_DET_TYPE not in ('TNB1', 'TNB4')
GROUP BY
YEAR,UNIVERSITY_ID,UKIND,UTYPE,STUDYTYPE,D_1_COUNT,D_2_COUNT,D_3_COUNT,D_6_COUNT,ACTIVE
ORDER BY UNIVERSITY_ID,YEAR");
            base.DetailSql = string.Format(@"SELECT
YEAR,UNIVERSITY_ID,UKIND,UTYPE,CLASS_ID,HEIP_EDU_SYSTEM AS DEP_DET_TYPE,STUDYTYPE AS FILTER1,
D_1_COUNT,D_2_COUNT,D_3_COUNT,DEPARTMENT_ID,D_4_COUNT,HEIP_EDU_SYSTEM_NAME AS D_5_COUNT,D_6_COUNT
,SUM(CONVERT(INT,D_7_COUNT)) AS D_7_COUNT,SUM(CONVERT(INT,D_8_COUNT)) AS D_8_COUNT,SUM(CONVERT(INT,D_9_COUNT)) AS D_9_COUNT
,S19.ACTIVE
FROM SYS_RPT_S19_SUM_VIEW S19
JOIN SSYS_COMBOBOX_LIST SN ON S19.HEIP_EDU_SYSTEM = SN.DATA_ID AND SN.DATA_TYPE = 'EDU_SYSTEM'
WHERE UTYPE NOT IN ('AIR') AND (D_7_COUNT <> 0 OR D_8_COUNT <> 0 OR D_9_COUNT <> 0) and DEP_DET_TYPE not in ('TNB1', 'TNB4')
GROUP BY
YEAR,UNIVERSITY_ID,UKIND,UTYPE,DEPARTMENT_ID,CLASS_ID,HEIP_EDU_SYSTEM,STUDYTYPE,
D_1_COUNT,D_2_COUNT,D_3_COUNT,D_4_COUNT,HEIP_EDU_SYSTEM_NAME,D_6_COUNT,S19.ACTIVE,SORTING_CODE
ORDER BY UNIVERSITY_ID, YEAR,DEPARTMENT_ID,SORTING_CODE");
            base.Formtype = Type;
            base.DataBind();
        }
        public override void BeginCreateSumResult(ref DataTable dt)
        {
            dt = (from row in base.FilterDataTable.AsEnumerable()
                  group row by
                  new
                  {
                      YEAR = row.Field<int>("YEAR")

                  } into g
                  orderby g.Key.YEAR
                  select new
                  {
                      YEAR = g.Key.YEAR.ToString(),
                      D_1_COUNT = string.Empty,
                      D_7_COUNT = g.Sum(x => double.Parse(x["D_7_COUNT"].ToString())),
                      D_8_COUNT = g.Sum(x => double.Parse(x["D_8_COUNT"].ToString())),
                      D_9_COUNT = g.Sum(x => double.Parse(x["D_9_COUNT"].ToString()))
                  }).AsDataTable();
            base.BeginCreateSumResult(ref dt);
        }
        public IQueryable<Table> PagerResult()
        {
            throw new NotImplementedException();
        }
        public override void CreateExplainList()
        {
            base.CreateExplainList();
            switch (base.Formtype)
            {
                case FormType.Sum:
                    base.ExplainList.Add("1.", "本表學校類型係指【公立、市立、私立】大學校院等分類；學校體系係指【大學校院、技專校院、宗教研修學院】等；學校名稱係指【學校校名】。");
                    base.ExplainList.Add("2.", "本表「學生在學情況」係指依據學生在學情況蒐集，包括【在學學生；當學年度畢業生】，在學學生與當學年度畢業生身份不重複統計：");
                    base.ExplainList.Add("2-1", "在學學生：係指具正式學籍之在學學生，不包括就讀學分班、選讀生、無學籍學生、休退學生及保留入學資格之學生。");
                    base.ExplainList.Add("2-2", "當學年度畢業生：係指當學年度畢業之學生，於當年10月31日前通過公職考試者。例如：A生於100年6月6日畢業，並於100年10月31日通過公職考試，則A生可以列計於通過公職考試人次。");
                    base.ExplainList.Add("3.", "本表「通過公職考試人次」係指通過考選部辦理可取得公務人員任用資格之考試之人次，包括公務人員初等、普通、高等、特種考試與專門職業及技術人員普通、高等考試等。");
                    base.ExplainList.Add("4.", "資料統計時間：配合【大學校院校務資料庫】之「學17.學生通過公職考試與證照統計表」及【全國技專校院校務基本資料庫】之「表4-8.學生技術證照資料表」蒐集時間（每年10月統計前一學年度資料）統計；另本表100.10期不蒐集特殊專班資料。");
                    break;
                case FormType.Detail:
                    base.ExplainList.Add("1.", "本表學校類型係指【公立、市立、私立】大學校院等分類；學校體系係指【大學校院、技專校院、宗教研修學院】等；學校名稱係指【學校校名】；單位名稱係指【學校系、所、學位學程之名稱】。");
                    base.ExplainList.Add("2.", "本表「學制」係指【二專(日間)、二專(進修)、五專、學士班(日間)、學士班(進修)、碩士班(日間)、碩士在職專班、博士班】。");
                    base.ExplainList.Add("3.", "本表「學生在學情況」係指依據學生在學情況蒐集，包括【在學學生；當學年度畢業生】，在學學生與當學年度畢業生身份不重複統計：");
                    base.ExplainList.Add("3-1", "在學學生：係指具正式學籍之在學學生，不包括就讀學分班、選讀生、無學籍學生、休退學生及保留入學資格之學生。");
                    base.ExplainList.Add("3-2", "當學年度畢業生：係指當學年度畢業之學生，於當年10月31日前通過公職考試者。例如：A生於100年6月6日畢業，並於100年10月31日通過公職考試，則A生可以列計於通過公職考試人次。");

                    base.ExplainList.Add("4.", "本表「通過公職考試人次」係指通過考選部辦理可取得公務人員任用資格之考試之人次，包括公務人員初等、普通、高等、特種考試與專門職業及技術人員普通、高等考試等。");
                    base.ExplainList.Add("5.", "資料統計時間：配合【大學校院校務資料庫】之「學17.學生通過公職考試與證照統計表」及【全國技專校院校務基本資料庫】之「表4-8.學生技術證照資料表」蒐集時間（每年10月統計前一學年度資料）統計；另本表100.10期不蒐集特殊專班資料。");
                    break;
            }
        }
    }

    public class 通過英語類語文證照成效 : Statisticalform, FormField
    {
        public 通過英語類語文證照成效(FormType Type)
            : base()
        {
            base.Table = "通過英語類語文證照成效";
            base.SumHeaderColumns = 6;
            base.DetailHeaderColumns = 7;
            base.SumSql = string.Format(@"SELECT
YEAR,UNIVERSITY_ID,UKIND,UTYPE,	D_1_COUNT,D_2_COUNT,D_3_COUNT
,SUM(ISNULL(D_9_COUNT,0)) AS D_9_COUNT
,SUM(ISNULL(D_10_COUNT,0)) AS D_10_COUNT
,ACTIVE
FROM
(
	SELECT
	YEAR,UNIVERSITY_ID,UKIND,UTYPE,
	D_1_COUNT,D_2_COUNT,D_3_COUNT,D_6_COUNT
	,CASE WHEN STUDYTYPE = 'INSTUDY' THEN SUM(D_9_COUNT) END AS D_9_COUNT
	,CASE WHEN STUDYTYPE = 'GRADUATE' THEN SUM(D_9_COUNT) END AS D_10_COUNT
	,ACTIVE
	FROM SYS_RPT_S17_SUM_VIEW
	WHERE UTYPE NOT IN ('Air') and DEP_DET_TYPE not in ('TNB1', 'TNB4')and D_8_COUNT = 'Y'-- AND STUDYTYPE = 'INSTUDY' 
	GROUP BY
	YEAR,UNIVERSITY_ID,UKIND,UTYPE,D_1_COUNT,D_2_COUNT,D_3_COUNT,D_6_COUNT,STUDYTYPE,ACTIVE
)TOP1
GROUP BY
YEAR,UNIVERSITY_ID,UKIND,UTYPE,	D_1_COUNT,D_2_COUNT,D_3_COUNT,ACTIVE 
ORDER BY UNIVERSITY_ID,YEAR");
            base.DetailSql = string.Format(@"SELECT
YEAR,UNIVERSITY_ID,UKIND,UTYPE,STUDYTYPE AS FILTER1,
D_1_COUNT,D_2_COUNT,D_3_COUNT,D_6_COUNT
,CASE WHEN Datalength(D_7_COUNT) = 0 OR D_7_COUNT = 'NULL' THEN '未填報' ELSE D_7_COUNT END AS D_7_COUNT
,SUM(D_9_COUNT) AS D_9_COUNT, 0 AS D_10_COUNT
,S17.ACTIVE
FROM SYS_RPT_S17_SUM_VIEW S17
JOIN SSYS_COMBOBOX_LIST SN ON S17.HEIP_EDU_SYSTEM = SN.DATA_ID AND SN.DATA_TYPE = 'EDU_SYSTEM'
WHERE UTYPE NOT IN ('Air') and DEP_DET_TYPE not in ('TNB1', 'TNB4') AND D_8_COUNT = 'Y'
GROUP BY
YEAR,UNIVERSITY_ID,UKIND,UTYPE,STUDYTYPE,
D_1_COUNT,D_2_COUNT,D_3_COUNT,D_6_COUNT,D_7_COUNT,S17.ACTIVE,SORTING_CODE
ORDER BY UNIVERSITY_ID, YEAR,SORTING_CODE");
            base.Formtype = Type;
            base.DataBind();
        }
        public override void BeginCreateSumResult(ref DataTable dt)
        {
            dt = (from row in base.FilterDataTable.AsEnumerable()
                  group row by
                  new
                  {
                      YEAR = row.Field<int>("YEAR")

                  } into g
                  orderby g.Key.YEAR
                  select new
                  {
                      YEAR = g.Key.YEAR.ToString(),
                      D_1_COUNT = string.Empty,
                      D_9_COUNT = g.Sum(x => double.Parse(x["D_9_COUNT"].ToString())),
                      D_10_COUNT = g.Sum(x => double.Parse(x["D_10_COUNT"].ToString()))
                  }).AsDataTable();
            base.BeginCreateSumResult(ref dt);
        }
        public IQueryable<Table> PagerResult()
        {
            throw new NotImplementedException();
        }
    }

    public class Student17 : Statisticalform, FormField
    {
        public Student17(FormType Type)
            : base()
        {
            base.Table = "Student17";
            base.SumHeaderColumns = 8;
            base.DetailHeaderColumns = 11;
            base.SumSql = string.Format(@"SELECT
YEAR,UNIVERSITY_ID,UKIND,UTYPE,STUDYTYPE AS FILTER1, D_8_COUNT AS FILTER2,
D_1_COUNT,D_2_COUNT,D_3_COUNT,D_6_COUNT
,CASE WHEN Datalength(D_7_COUNT) = 0 OR D_7_COUNT = 'NULL' THEN '未填報' ELSE D_7_COUNT END AS D_7_COUNT
,CASE D_8_COUNT WHEN 'Y' THEN '是' ELSE '否' END AS D_8_COUNT
,SUM(D_9_COUNT) AS D_9_COUNT,ACTIVE
FROM SYS_RPT_S17_SUM_VIEW
WHERE UTYPE NOT IN ('Air') and DEP_DET_TYPE not in ('TNB1', 'TNB4')
GROUP BY
YEAR,UNIVERSITY_ID,UKIND,UTYPE,STUDYTYPE, D_8_COUNT,
D_1_COUNT,D_2_COUNT,D_3_COUNT,D_6_COUNT,D_7_COUNT,D_8_COUNT,ACTIVE
ORDER BY UNIVERSITY_ID,YEAR");
            base.DetailSql = string.Format(@"SELECT
YEAR,UNIVERSITY_ID,UKIND,UTYPE,CLASS_ID,HEIP_EDU_SYSTEM AS DEP_DET_TYPE,STUDYTYPE AS FILTER1, D_8_COUNT AS FILTER2,
D_1_COUNT,D_2_COUNT,D_3_COUNT,DEPARTMENT_ID,D_4_COUNT,HEIP_EDU_SYSTEM_NAME AS D_5_COUNT,D_6_COUNT
,CASE WHEN Datalength(D_7_COUNT) = 0 OR D_7_COUNT = 'NULL' THEN '未填報' ELSE D_7_COUNT END AS D_7_COUNT
,CASE D_8_COUNT WHEN 'Y' THEN '是' ELSE '否' END AS D_8_COUNT
,SUM(D_9_COUNT) AS D_9_COUNT
,S17.ACTIVE
FROM SYS_RPT_S17_SUM_VIEW S17
JOIN SSYS_COMBOBOX_LIST SN ON S17.HEIP_EDU_SYSTEM = SN.DATA_ID AND SN.DATA_TYPE = 'EDU_SYSTEM'
WHERE UTYPE NOT IN ('Air') and DEP_DET_TYPE not in ('TNB1', 'TNB4')
GROUP BY
YEAR,UNIVERSITY_ID,UKIND,UTYPE,DEPARTMENT_ID,CLASS_ID,HEIP_EDU_SYSTEM,STUDYTYPE, D_8_COUNT,
D_1_COUNT,D_2_COUNT,D_3_COUNT,D_4_COUNT,HEIP_EDU_SYSTEM_NAME,D_6_COUNT
,D_7_COUNT,D_8_COUNT,S17.ACTIVE,SORTING_CODE
ORDER BY UNIVERSITY_ID, YEAR,DEPARTMENT_ID,SORTING_CODE");
            base.Formtype = Type;
            base.DataBind();
        }
        public override void BeginCreateSumResult(ref DataTable dt)
        {
            dt = (from row in base.FilterDataTable.AsEnumerable()
                  group row by
                  new
                  {
                      YEAR = row.Field<int>("YEAR")

                  } into g
                  orderby g.Key.YEAR
                  select new
                  {
                      YEAR = g.Key.YEAR.ToString(),
                      D_1_COUNT = string.Empty,
                      D_9_COUNT = g.Sum(x => double.Parse(x["D_9_COUNT"].ToString()))
                  }).AsDataTable();
            base.BeginCreateSumResult(ref dt);
        }
        public IQueryable<Table> PagerResult()
        {
            throw new NotImplementedException();
        }
    }

    public class Student18 : Statisticalform, FormField
    {
        public Student18(FormType Type)
            : base()
        {
            base.Table = "Student18";
            base.SumHeaderColumns = 8;
            base.DetailHeaderColumns = 11;
            base.SumSql = string.Format(@"SELECT
YEAR,UNIVERSITY_ID,UKIND,UTYPE,STUDYTYPE AS FILTER1,
D_1_COUNT,D_2_COUNT,D_3_COUNT,D_6_COUNT,
CASE WHEN Datalength(D_7_COUNT) = 0 OR D_7_COUNT = 'NULL' THEN '未填報' ELSE D_7_COUNT END AS D_7_COUNT,
CASE WHEN Datalength(D_8_COUNT) = 0 OR D_8_COUNT = 'NULL' THEN '未填報' ELSE D_8_COUNT END AS D_8_COUNT,
SUM(D_9_COUNT) AS D_9_COUNT,ACTIVE
FROM SYS_RPT_S18_SUM_VIEW
WHERE UTYPE NOT IN ('AIR') and DEP_DET_TYPE not in ('TNB1', 'TNB4')
GROUP BY
YEAR,UNIVERSITY_ID,UKIND,UTYPE,STUDYTYPE,
D_1_COUNT,D_2_COUNT,D_3_COUNT,D_6_COUNT,D_7_COUNT,D_8_COUNT,ACTIVE
ORDER BY UNIVERSITY_ID,YEAR");
            base.DetailSql = string.Format(@"SELECT
YEAR,UNIVERSITY_ID,UKIND,UTYPE,CLASS_ID,HEIP_EDU_SYSTEM AS DEP_DET_TYPE,STUDYTYPE AS FILTER1,
D_1_COUNT,D_2_COUNT,D_3_COUNT,DEPARTMENT_ID,D_4_COUNT,HEIP_EDU_SYSTEM_NAME AS D_5_COUNT,D_6_COUNT
,CASE WHEN Datalength(D_7_COUNT) = 0 OR D_7_COUNT = 'NULL' THEN '未填報' ELSE D_7_COUNT END AS D_7_COUNT
,CASE WHEN Datalength(D_8_COUNT) = 0 OR D_8_COUNT = 'NULL' THEN '未填報' ELSE D_8_COUNT END AS D_8_COUNT
,SUM(D_9_COUNT) AS D_9_COUNT
,S18.ACTIVE
FROM SYS_RPT_S18_SUM_VIEW S18
JOIN SSYS_COMBOBOX_LIST SN ON S18.HEIP_EDU_SYSTEM = SN.DATA_ID AND SN.DATA_TYPE = 'EDU_SYSTEM'
WHERE UTYPE NOT IN ('Air') and DEP_DET_TYPE not in ('TNB1', 'TNB4')
GROUP BY
YEAR,UNIVERSITY_ID,UKIND,UTYPE,DEPARTMENT_ID,CLASS_ID,HEIP_EDU_SYSTEM,STUDYTYPE,
D_1_COUNT,D_2_COUNT,D_3_COUNT,D_4_COUNT,HEIP_EDU_SYSTEM_NAME,D_6_COUNT
,D_7_COUNT,D_8_COUNT,S18.ACTIVE,SORTING_CODE
ORDER BY UNIVERSITY_ID, YEAR,DEPARTMENT_ID,SORTING_CODE");
            base.Formtype = Type;
            base.DataBind();
        }
        public override void BeginCreateSumResult(ref DataTable dt)
        {
            dt = (from row in base.FilterDataTable.AsEnumerable()
                  group row by
                  new
                  {
                      YEAR = row.Field<int>("YEAR")

                  } into g
                  orderby g.Key.YEAR
                  select new
                  {
                      YEAR = g.Key.YEAR.ToString(),
                      D_1_COUNT = string.Empty,
                      D_9_COUNT = g.Sum(x => double.Parse(x["D_9_COUNT"].ToString()))
                  }).AsDataTable();
            base.BeginCreateSumResult(ref dt);
        }
        public IQueryable<Table> PagerResult()
        {
            throw new NotImplementedException();
        }
    }

    public class 學生參與競賽論文出版等成效 : Statisticalform, FormField
    {
        public 學生參與競賽論文出版等成效(FormType Type)
            : base()
        {
            base.Table = "學生參與競賽論文出版等成效明細表";
            base.SumHeaderColumns = 15;
            base.DetailHeaderColumns = 16;
            base.SumSql = string.Format(@"");
            base.DetailSql = string.Format(@"--學47.學生參與競賽、論文出版等成效明細表(10月)
--1
SELECT
TOP11.YEAR, TOP11.SEMESTER, TOP11.UKIND, TOP11.UTYPE,TOP11.UNIVERSITY_ID,TOP11.CLASS_ID,TOP11.DEP_DET_TYPE,TOP11.IN_SCHOOL AS FILTER1
,TOP11.D_1_COUNT
,TOP11.D_2_COUNT
,TOP11.D_3_COUNT
,SUBSTRING(TOP11.DEPARTMENT_ID , 1, 5) AS DEPARTMENT_ID 
,TOP11.DEPARTMENT_NAME as D_4_COUNT
,TOP11.HEIP_EDU_SYSTEM_NAME as D_5_COUNT
, TOP11.D_6_COUNT
, TOP11.STATE1 as D_8_COUNT
, TOP11.STATE2 as D_9_COUNT
, TOP11.STATE3 as D_10_COUNT
, TOP22.STATE4 as D_11_COUNT
, TOP22.STATE5 as D_12_COUNT
, TOP33.STATE6 as D_13_COUNT
, TOP33.STATE7 as D_14_COUNT
, TOP33.STATE8 as D_15_COUNT
, TOP11.ACTIVE
FROM
(
	SELECT
	YEAR,SEMESTER,UNIVERSITY_ID,UKIND,UTYPE
	,CLASS_ID,DEP_DET_TYPE
	,D_1_COUNT
	,D_2_COUNT
	,D_3_COUNT
	,DEPARTMENT_ID
	,DEPARTMENT_NAME
	,HEIP_EDU_SYSTEM_NAME
	,IN_SCHOOL
	,D_6_COUNT
	,SUM(ISNULL(STATE1,0)) AS STATE1
	,SUM(ISNULL(STATE2,0)) AS STATE2
	,SUM(ISNULL(STATE3,0)) AS STATE3
	,ACTIVE
	FROM
	(
		select
		RM.YEAR,RM.SEMESTER,U.UNIVERSITY_ID,u.UNIVERSITY_KIND AS UKIND, CASE U.UNIVERSITY_TYPE WHEN 'Rel' THEN 'Reg' ELSE U.UNIVERSITY_TYPE END AS UTYPE
		,SUBSTRING(ISCED_ID, 1, 4) AS CLASS_ID,HES.HEIP_EDU_SYSTEM AS DEP_DET_TYPE
		,SL.DATA_NAME AS D_1_COUNT
		, CASE SL2.DATA_NAME WHEN '宗教研修學院' THEN '一般大學' ELSE SL2.DATA_NAME END AS D_2_COUNT
		,U.UNIVERSITY_NAME AS D_3_COUNT
		,ISCED_ID AS DEPARTMENT_ID
		,DEPARTMENT_NAME
		,HES.HEIP_EDU_SYSTEM_NAME
		,IN_SCHOOL
		,SL3.DATA_NAME AS D_6_COUNT
		,CASE WHEN AREA = 'TAIWAN' THEN SUM(TOTAL_PARTICIPANTS) END AS STATE1
		,CASE WHEN AREA = 'CHINA' THEN SUM(TOTAL_PARTICIPANTS) END AS STATE2
		,CASE WHEN AREA = 'OTHER' THEN SUM(TOTAL_PARTICIPANTS) END AS STATE3
		,SP.ACTIVE
		from SBR_STUDENT_PARTICIPATE SP
		JOIN PARTICIPATE_COMPETITION_RESULT PC ON SP.STUDENT_PARTICIPATE_KEY = PC.STUDENT_PARTICIPATE_KEY
		JOIN SYS_RPT_MST RM ON SP.RPT_MST_KEY = RM.RPT_MST_KEY
		JOIN SYS_B_UNIVERSITY U ON SP.UNIVERSITY_KEY = U.UNIVERSITY_KEY
		JOIN SSYS_COMBOBOX_LIST SL ON U.UNIVERSITY_KIND = SL.DATA_ID AND SL.DATA_TYPE = 'BUILD_TYPE'
		JOIN SSYS_COMBOBOX_LIST SL2 ON U.UNIVERSITY_TYPE = SL2.DATA_ID AND SL2.DATA_TYPE = 'UNIVERSITY_TYPE'
		JOIN SSYS_COMBOBOX_LIST SL3 ON SP.IN_SCHOOL = SL3.DATA_ID AND SL3.DATA_TYPE = 'STUDY_SITUATION'
		JOIN SYS_SYSTEM_DET AS SD ON SP.DEP_DET_ID = SD.SYSTEM_DET_KEY 
		JOIN SYS_HEIP_EDU_SYSTEM AS HES ON SD.SCHOOL_SYSTEM = HES.BASIC_EDU_SYSTEM
		WHERE SD.SCHOOL_SYSTEM NOT IN ('TNB1','TNB4')
		group by
		RM.YEAR,RM.SEMESTER,U.UNIVERSITY_ID,u.UNIVERSITY_KIND, u.UNIVERSITY_TYPE
		,SL.DATA_NAME,SL2.DATA_NAME,SL3.DATA_NAME,U.UNIVERSITY_NAME,ISCED_ID
		,DEPARTMENT_NAME,HES.HEIP_EDU_SYSTEM,HES.HEIP_EDU_SYSTEM_NAME
		,IN_SCHOOL,area,SP.ACTIVE
	)TOP1
	GROUP BY
	YEAR,SEMESTER,UNIVERSITY_ID,UKIND,UTYPE
	,CLASS_ID,DEP_DET_TYPE
	,D_1_COUNT,D_2_COUNT,D_3_COUNT
	,DEPARTMENT_ID,DEPARTMENT_NAME
	,HEIP_EDU_SYSTEM_NAME,IN_SCHOOL,D_6_COUNT,ACTIVE
)TOP11
JOIN
(	--2
	SELECT
	YEAR,SEMESTER,UNIVERSITY_ID,UKIND,UTYPE
	,CLASS_ID,DEP_DET_TYPE
	,D_1_COUNT
	,D_2_COUNT
	,D_3_COUNT
	,DEPARTMENT_ID
	,DEPARTMENT_NAME
	,HEIP_EDU_SYSTEM_NAME
	,IN_SCHOOL
	,SUM(ISNULL(STATE4,0)) AS STATE4
	,SUM(ISNULL(STATE5,0)) AS STATE5
	,ACTIVE
	FROM
	(
		select
		RM.YEAR,RM.SEMESTER,U.UNIVERSITY_ID,u.UNIVERSITY_KIND AS UKIND, CASE U.UNIVERSITY_TYPE WHEN 'Rel' THEN 'Reg' ELSE U.UNIVERSITY_TYPE END AS UTYPE
		,SUBSTRING(ISCED_ID, 1, 4) AS CLASS_ID,HES.HEIP_EDU_SYSTEM AS DEP_DET_TYPE
		,SL.DATA_NAME AS D_1_COUNT
		, CASE SL2.DATA_NAME WHEN '宗教研修學院' THEN '一般大學' ELSE SL2.DATA_NAME END AS D_2_COUNT
		,U.UNIVERSITY_NAME AS D_3_COUNT
		,ISCED_ID AS DEPARTMENT_ID 
		,DEPARTMENT_NAME
		,HES.HEIP_EDU_SYSTEM_NAME
		,IN_SCHOOL
		,CASE WHEN ARTICLES = 'ARTICLES' THEN SUM(COUNT) END AS STATE4
		,CASE WHEN ARTICLES = 'PUBLISHING' THEN SUM(COUNT) END AS STATE5
		,SP.ACTIVE
		from SBR_STUDENT_PARTICIPATE SP
		JOIN PARTICIPATE_THESIS_RESULT PC ON SP.STUDENT_PARTICIPATE_KEY = PC.STUDENT_PARTICIPATE_KEY
		JOIN SYS_RPT_MST RM ON SP.RPT_MST_KEY = RM.RPT_MST_KEY
		JOIN SYS_B_UNIVERSITY U ON SP.UNIVERSITY_KEY = U.UNIVERSITY_KEY
		JOIN SSYS_COMBOBOX_LIST SL ON U.UNIVERSITY_KIND = SL.DATA_ID AND SL.DATA_TYPE = 'BUILD_TYPE'
		JOIN SSYS_COMBOBOX_LIST SL2 ON U.UNIVERSITY_TYPE = SL2.DATA_ID AND SL2.DATA_TYPE = 'UNIVERSITY_TYPE'
		JOIN SYS_SYSTEM_DET AS SD ON SP.DEP_DET_ID = SD.SYSTEM_DET_KEY 
		JOIN SYS_HEIP_EDU_SYSTEM AS HES ON SD.SCHOOL_SYSTEM = HES.BASIC_EDU_SYSTEM
		WHERE SD.SCHOOL_SYSTEM NOT IN ('TNB1','TNB4')
		group by
		RM.YEAR,RM.SEMESTER,U.UNIVERSITY_ID,u.UNIVERSITY_KIND, u.UNIVERSITY_TYPE
		,SL.DATA_NAME,SL2.DATA_NAME,U.UNIVERSITY_NAME,ISCED_ID
		,DEPARTMENT_NAME,HES.HEIP_EDU_SYSTEM,HES.HEIP_EDU_SYSTEM_NAME
		,IN_SCHOOL,ARTICLES,SP.ACTIVE
	)TOP2
	GROUP BY
	YEAR,SEMESTER,UNIVERSITY_ID,UKIND,UTYPE
	,CLASS_ID,DEP_DET_TYPE
	,D_1_COUNT,D_2_COUNT,D_3_COUNT
	,DEPARTMENT_ID,DEPARTMENT_NAME
	,HEIP_EDU_SYSTEM_NAME,IN_SCHOOL,ACTIVE
)TOP22 ON TOP11.YEAR = TOP22.YEAR AND  TOP11.SEMESTER = TOP22.SEMESTER
	AND TOP11.UNIVERSITY_ID = TOP22.UNIVERSITY_ID 
	AND TOP11.DEPARTMENT_ID = TOP22.DEPARTMENT_ID 
	AND TOP11.DEPARTMENT_NAME = TOP22.DEPARTMENT_NAME AND TOP11.DEP_DET_TYPE = TOP22.DEP_DET_TYPE
	AND TOP11.IN_SCHOOL = TOP22.IN_SCHOOL 
JOIN
(	--3
	SELECT
	YEAR,SEMESTER,UNIVERSITY_ID,UKIND,UTYPE
	,CLASS_ID,DEP_DET_TYPE
	,D_1_COUNT
	,D_2_COUNT
	,D_3_COUNT
	,DEPARTMENT_ID
	,DEPARTMENT_NAME
	,HEIP_EDU_SYSTEM_NAME
	,IN_SCHOOL
	,SUM(ISNULL(STATE6,0)) AS STATE6
	,SUM(ISNULL(STATE7,0)) AS STATE7
	,SUM(ISNULL(STATE8,0)) AS STATE8
	,ACTIVE
	FROM
	(
		select
		RM.YEAR,RM.SEMESTER,U.UNIVERSITY_ID,u.UNIVERSITY_KIND AS UKIND, CASE U.UNIVERSITY_TYPE WHEN 'Rel' THEN 'Reg' ELSE U.UNIVERSITY_TYPE END AS UTYPE
		,SUBSTRING(ISCED_ID, 1, 4) AS CLASS_ID,HES.HEIP_EDU_SYSTEM AS DEP_DET_TYPE
		,SL.DATA_NAME AS D_1_COUNT
		, CASE SL2.DATA_NAME WHEN '宗教研修學院' THEN '一般大學' ELSE SL2.DATA_NAME END AS D_2_COUNT
		,U.UNIVERSITY_NAME AS D_3_COUNT
		,ISCED_ID AS DEPARTMENT_ID
		,DEPARTMENT_NAME
		,HES.HEIP_EDU_SYSTEM_NAME
		,IN_SCHOOL
		,CASE WHEN AREA = 'TAIWAN' THEN SUM(NUMBER_OF_VISITED) END AS STATE6
		,CASE WHEN AREA = 'CHINA' THEN SUM(NUMBER_OF_VISITED) END AS STATE7
		,CASE WHEN AREA = 'OTHER' THEN SUM(NUMBER_OF_VISITED) END AS STATE8
		,SP.ACTIVE
		from SBR_STUDENT_PARTICIPATE SP
		JOIN PARTICIPATE_INTERNATIONAL_CONFERENCE_RESULT PC ON SP.STUDENT_PARTICIPATE_KEY = PC.STUDENT_PARTICIPATE_KEY
		JOIN SYS_RPT_MST RM ON SP.RPT_MST_KEY = RM.RPT_MST_KEY
		JOIN SYS_B_UNIVERSITY U ON SP.UNIVERSITY_KEY = U.UNIVERSITY_KEY
		JOIN SSYS_COMBOBOX_LIST SL ON U.UNIVERSITY_KIND = SL.DATA_ID AND SL.DATA_TYPE = 'BUILD_TYPE'
		JOIN SSYS_COMBOBOX_LIST SL2 ON U.UNIVERSITY_TYPE = SL2.DATA_ID AND SL2.DATA_TYPE = 'UNIVERSITY_TYPE'
		JOIN SYS_SYSTEM_DET AS SD ON SP.DEP_DET_ID = SD.SYSTEM_DET_KEY 
		JOIN SYS_HEIP_EDU_SYSTEM AS HES ON SD.SCHOOL_SYSTEM = HES.BASIC_EDU_SYSTEM
		WHERE SD.SCHOOL_SYSTEM NOT IN ('TNB1','TNB4')
		group by
		RM.YEAR,RM.SEMESTER,U.UNIVERSITY_ID,u.UNIVERSITY_KIND, u.UNIVERSITY_TYPE
		,SL.DATA_NAME,SL2.DATA_NAME,U.UNIVERSITY_NAME,ISCED_ID
		,DEPARTMENT_NAME,HES.HEIP_EDU_SYSTEM,HES.HEIP_EDU_SYSTEM_NAME
		,IN_SCHOOL,area,SP.ACTIVE
	)TOP3
	GROUP BY
	YEAR,SEMESTER,UNIVERSITY_ID,UKIND,UTYPE
	,CLASS_ID,DEP_DET_TYPE
	,D_1_COUNT,D_2_COUNT,D_3_COUNT
	,DEPARTMENT_ID,DEPARTMENT_NAME
	,HEIP_EDU_SYSTEM_NAME,IN_SCHOOL,ACTIVE
)TOP33
ON TOP11.YEAR = TOP33.YEAR AND  TOP11.SEMESTER = TOP33.SEMESTER
AND TOP11.UNIVERSITY_ID = TOP33.UNIVERSITY_ID 
AND TOP11.DEPARTMENT_ID = TOP33.DEPARTMENT_ID 
AND TOP11.DEPARTMENT_NAME = TOP33.DEPARTMENT_NAME
AND TOP11.DEP_DET_TYPE = TOP33.DEP_DET_TYPE
AND TOP11.IN_SCHOOL = TOP33.IN_SCHOOL
WHERE TOP11.UTYPE NOT IN ('AIR')");            
            base.Formtype = Type;
            base.DataBind();
        }
        public override void BeginCreateSumResult(ref DataTable dt)
        {
            switch (Formtype)
            {
                case FormType.Sum:                    
                    break;
                case FormType.Detail:
                    dt = (from row in base.FilterDataTable.AsEnumerable()
                          group row by
                          new
                          {
                              YEAR = row.Field<int>("YEAR")

                          } into g
                          orderby g.Key.YEAR
                          select new
                          {
                              YEAR = g.Key.YEAR.ToString(),
                              D_1_COUNT = string.Empty,
                              D_8_COUNT = g.Sum(x => double.Parse(x["D_8_COUNT"].ToString())),
                              D_9_COUNT = g.Sum(x => double.Parse(x["D_9_COUNT"].ToString())),
                              D_10_COUNT = g.Sum(x => double.Parse(x["D_10_COUNT"].ToString())),
                              D_11_COUNT = g.Sum(x => double.Parse(x["D_11_COUNT"].ToString())),
                              D_12_COUNT = g.Sum(x => double.Parse(x["D_12_COUNT"].ToString())),
                              D_13_COUNT = g.Sum(x => double.Parse(x["D_13_COUNT"].ToString())),
                              D_14_COUNT = g.Sum(x => double.Parse(x["D_14_COUNT"].ToString())),
                              D_15_COUNT = g.Sum(x => double.Parse(x["D_15_COUNT"].ToString()))
                          }).AsDataTable();
                    break;
            }

            base.BeginCreateSumResult(ref dt);
        }
        public IQueryable<Table> PagerResult()
        {
            throw new NotImplementedException();
        }
    }

    public class Student19 : Statisticalform, FormField
    {
        public Student19(FormType Type)
            : base()
        {
            base.Table = "Student19";
            base.SumHeaderColumns = 19;
            base.DetailHeaderColumns = 22;
            base.SumSql = string.Format(@"--統計處版 
SELECT
YEAR,UNIVERSITY_ID,UKIND,UTYPE,
UNIVERSITY_KIND AS D_1_COUNT,UNIVERSITY_TYPE AS D_2_COUNT,UNIVERSITY_NAME AS D_3_COUNT
,SUM(TOTAL_MALE) AS D_7_COUNT,SUM(TOTAL_FEMALE) AS D_8_COUNT,SUM(TOTAL) AS D_9_COUNT
,SUM(ABORIGINAL_MALE) AS D_10_COUNT,SUM(ABORIGINAL_FEMALE) AS D_11_COUNT,SUM(ABORIGINAL_TOTAL) AS D_12_COUNT
,SUM(OVERSEAS_MALE) AS D_13_COUNT,SUM(OVERSEAS_FEMALE) AS D_14_COUNT,SUM(OVERSEAS_TOTAL) AS D_15_COUNT
,'該期未蒐集' AS D_16_COUNT,'該期未蒐集' AS D_17_COUNT,'該期未蒐集' AS D_18_COUNT
,SUM(FOREIGN_MALE) AS D_19_COUNT,SUM(FOREIGN_FEMALE) AS D_20_COUNT,SUM(FOREIGN_TOTAL) AS D_21_COUNT
,ACTIVE
FROM SYS_RPT_GRADUATE_STAT
where utype not in ('air') and year BETWEEN 99 AND 104 
GROUP BY
YEAR,UNIVERSITY_ID,UKIND,UTYPE,UNIVERSITY_KIND,UNIVERSITY_TYPE,UNIVERSITY_NAME,ACTIVE
UNION ALL
--校庫版
SELECT
YEAR,UNIVERSITY_ID,UKIND,UTYPE
--,DID AS CLASS_ID,DEP_DET_TYPE
,D_1_COUNT,D_2_COUNT,D_3_COUNT
--,DEPARTMENT_ID,D_5_COUNT,D_6_COUNT
,SUM(D_7_COUNT) AS D_7_COUNT,SUM(D_8_COUNT) AS D_8_COUNT,SUM(D_9_COUNT) AS D_9_COUNT
,SUM(D_10_COUNT) AS D_10_COUNT,SUM(D_11_COUNT) AS D_11_COUNT,SUM(D_12_COUNT) AS D_12_COUNT
,SUM(D_13_COUNT) AS D_13_COUNT,SUM(D_14_COUNT) AS D_14_COUNT,SUM(D_15_COUNT) AS D_15_COUNT
--,SUM(D_16_COUNT) AS D_16_COUNT,SUM(D_17_COUNT) AS D_17_COUNT,SUM(D_18_COUNT) AS D_18_COUNT
,cast(SUM(cast(D_16_COUNT as int))as varchar) AS D_16_COUNT,cast(SUM(cast(D_17_COUNT as int))as varchar) AS D_17_COUNT,cast(SUM(cast(D_18_COUNT as int))as varchar) AS D_18_COUNT
,SUM(D_19_COUNT) AS D_19_COUNT,SUM(D_20_COUNT) AS D_20_COUNT,SUM(D_21_COUNT) AS D_21_COUNT
,ACTIVE
FROM 
(
	--畢業生
	SELECT TOP (100) PERCENT
	  YEAR
	  , SEMESTER
	  , UNIVERSITY_ID
	  , UKIND
	  , UTYPE
	  , Substring(DEPARTMENT_ID, 1, 2)                                      AS DID
	  , Substring(DEPARTMENT_ID, 1, 4)                                      AS DID1  
	  , DEP_DET_TYPE  
	  , UNIVERSITY_KIND                                                     AS D_1_COUNT
	  , UNIVERSITY_TYPE                                                     AS D_2_COUNT
	  , UNIVERSITY_NAME                                                     AS D_3_COUNT
	  , Substring(DEPARTMENT_ID, 1, 5)                                      AS DEPARTMENT_ID  
	  , DEPARTMENT_NAME                                                     AS D_5_COUNT  
	  , DEP_DET_NAME                                                              AS D_6_COUNT
	  , Sum(Isnull(T_Male, 0))                      AS D_7_COUNT
	  , Sum(Isnull(T_Female, 0))                     AS D_8_COUNT
	  , Sum(Isnull(T_Male, 0) + Isnull(T_Female, 0)) AS D_9_COUNT
	  , Sum(Isnull(N_Male, 0))                       AS D_10_COUNT
	  , Sum(Isnull(N_Female, 0))                     AS D_11_COUNT
	  , Sum(Isnull(N_Male, 0) + Isnull(N_Female, 0)) AS D_12_COUNT
	  , Sum(Isnull(O_Male, 0))                       AS D_13_COUNT
	  , Sum(Isnull(O_Female, 0))                     AS D_14_COUNT
	  , Sum(Isnull(O_Male, 0) + Isnull(O_Female, 0)) AS D_15_COUNT
	  , Sum(Isnull(C_Male, 0))                       AS D_16_COUNT
	  , Sum(Isnull(C_Female, 0))                     AS D_17_COUNT
	  , Sum(Isnull(C_Male, 0) + Isnull(C_Female, 0)) AS D_18_COUNT
	  , Sum(Isnull(F_Male, 0))                       AS D_19_COUNT
	  , Sum(Isnull(F_Female, 0))                     AS D_20_COUNT
	  , Sum(Isnull(F_Male, 0) + Isnull(F_Female, 0)) AS D_21_COUNT
	  , ACTIVE
	  , SORTING_CODE
	FROM
	  (SELECT
		 RM.YEAR
		 , RM.SEMESTER
		 , U.UNIVERSITY_ID
		 , U.UNIVERSITY_KIND AS UKIND
		 , CASE U.UNIVERSITY_TYPE WHEN 'Rel' THEN 'Reg' ELSE U.UNIVERSITY_TYPE END AS UTYPE
		 , S14.DEPARTMENT_ID     
		 , SL.DATA_NAME      AS UNIVERSITY_KIND
		 , CASE SL1.DATA_NAME WHEN '宗教研修學院' THEN '一般大學' ELSE SL1.DATA_NAME END AS UNIVERSITY_TYPE
		 , U.UNIVERSITY_NAME
		 , S14.DEPARTMENT_NAME
		 --, SL2.DATA_NAME     AS DNS
		 --, SL3.DATA_NAME     AS LEVEL1
		 , HES.HEIP_EDU_SYSTEM AS DEP_DET_TYPE, HES.HEIP_EDU_SYSTEM_NAME AS DEP_DET_NAME,HES.SORTING_CODE
		 , CASE WHEN S14.STATUS = 'Total' AND S14.GENDER = 'Male' THEN Sum(S14.COUNT) END               AS T_Male
		 , CASE WHEN S14.STATUS = 'Total' AND S14.GENDER = 'Female' THEN Sum(S14.COUNT) END               AS T_Female
		 , CASE WHEN S14.STATUS = 'Native' AND S14.GENDER = 'Male' THEN Sum(S14.COUNT) END               AS N_Male
		 , CASE WHEN S14.STATUS = 'Native' AND S14.GENDER = 'Female' THEN Sum(S14.COUNT) END               AS N_Female
		 , CASE WHEN S14.STATUS = 'Overseas' AND S14.GENDER = 'Male' THEN Sum(S14.COUNT) END               AS O_Male
		 , CASE WHEN S14.STATUS = 'Overseas' AND S14.GENDER = 'Female' THEN Sum(S14.COUNT) END               AS O_Female
		 , CASE WHEN S14.STATUS = 'China' AND S14.GENDER = 'Male' THEN Sum(S14.COUNT) END               AS C_Male
		 , CASE WHEN S14.STATUS = 'China' AND S14.GENDER = 'Female' THEN Sum(S14.COUNT) END               AS C_Female
		 , CASE WHEN S14.STATUS = 'Foreign' AND S14.GENDER = 'Male' THEN Sum(S14.COUNT) END               AS F_Male
		 , CASE WHEN S14.STATUS = 'Foreign' AND S14.GENDER = 'Female' THEN Sum(S14.COUNT) END               AS F_Female
		 , S14.ACTIVE
	   FROM	SIRD_GRADUATING_STUDENTS_STATISTICS S14
		 JOIN SYS_RPT_MST AS RM ON RM.RPT_MST_KEY = S14.RPT_MST_KEY
		 JOIN SYS_B_UNIVERSITY U ON S14.UNIVERSITY_KEY = U.UNIVERSITY_KEY
		 JOIN SSYS_COMBOBOX_LIST SL ON Upper(U.UNIVERSITY_KIND) = SL.DATA_ID AND SL.DATA_TYPE = 'BUILD_TYPE'
		 JOIN SSYS_COMBOBOX_LIST SL1 ON U.UNIVERSITY_TYPE = SL1.DATA_ID AND SL1.DATA_TYPE = 'UNIVERSITY_TYPE'
		 JOIN SYS_SYSTEM_DET AS SD ON S14.SYSTEM_ID = SD.SYSTEM_DET_KEY 
		 JOIN SYS_HEIP_EDU_SYSTEM AS HES ON SD.SCHOOL_SYSTEM = HES.BASIC_EDU_SYSTEM
	   WHERE  U.ACTIVE = 'Y' AND SL.ACTIVE = 'Y' AND SL1.ACTIVE = 'Y' AND SD.SCHOOL_SYSTEM NOT IN ('TNB1','TNB4')
	   GROUP  BY
		 RM.YEAR, RM.SEMESTER, U.UNIVERSITY_ID, U.UNIVERSITY_KIND, U.UNIVERSITY_TYPE
		 , S14.DEPARTMENT_ID, SL.DATA_NAME, SL1.DATA_NAME, U.UNIVERSITY_NAME, S14.DEPARTMENT_NAME     
		 , HES.HEIP_EDU_SYSTEM, HES.HEIP_EDU_SYSTEM_NAME,HES.SORTING_CODE
		 , STATUS, GENDER,S14.ACTIVE
	   ) A
	GROUP  BY
	  YEAR , SEMESTER , UNIVERSITY_ID , UKIND , UTYPE , DEP_DET_TYPE  
	  , UNIVERSITY_KIND, UNIVERSITY_TYPE , UNIVERSITY_NAME, DEPARTMENT_ID
	  , DEPARTMENT_NAME, DEP_DET_NAME, ACTIVE , SORTING_CODE
	ORDER  BY YEAR, UNIVERSITY_ID, DEPARTMENT_ID,SORTING_CODE
)
SYS_RPT_S21_SUM_VIEW
WHERE utype not in ('air')
GROUP BY
YEAR,UNIVERSITY_ID,UKIND,UTYPE
--,DID ,DEP_DET_TYPE
,D_1_COUNT,D_2_COUNT,D_3_COUNT,ACTIVE
--,DEPARTMENT_ID,D_5_COUNT,D_6_COUNT,SORTING_CODE
ORDER BY YEAR,UNIVERSITY_ID--,DEPARTMENT_ID,SORTING_CODE");
            //            base.SumSql = string.Format(@"--統計處版 SELECT
            //YEAR,UNIVERSITY_ID,UKIND,UTYPE,
            //UNIVERSITY_KIND AS D_1_COUNT,UNIVERSITY_TYPE AS D_2_COUNT,UNIVERSITY_NAME AS D_3_COUNT
            //,SUM(TOTAL_MALE) AS D_7_COUNT,SUM(TOTAL_FEMALE) AS D_8_COUNT,SUM(TOTAL) AS D_9_COUNT
            //,SUM(ABORIGINAL_MALE) AS D_10_COUNT,SUM(ABORIGINAL_FEMALE) AS D_11_COUNT,SUM(ABORIGINAL_TOTAL) AS D_12_COUNT
            //,SUM(OVERSEAS_MALE) AS D_13_COUNT,SUM(OVERSEAS_FEMALE) AS D_14_COUNT,SUM(OVERSEAS_TOTAL) AS D_15_COUNT
            //,'該期未蒐集' AS D_16_COUNT,'該期未蒐集' AS D_17_COUNT,'該期未蒐集' AS D_18_COUNT
            //,SUM(FOREIGN_MALE) AS D_19_COUNT,SUM(FOREIGN_FEMALE) AS D_20_COUNT,SUM(FOREIGN_TOTAL) AS D_21_COUNT
            //,ACTIVE
            //FROM SYS_RPT_GRADUATE_STAT
            //where utype not in ('air') and year BETWEEN 99 AND 104 
            //GROUP BY
            //YEAR,UNIVERSITY_ID,UKIND,UTYPE,UNIVERSITY_KIND,UNIVERSITY_TYPE,UNIVERSITY_NAME,ACTIVE
            //UNION ALL
            //SELECT
            //YEAR,UNIVERSITY_ID,UKIND,UTYPE,
            //UNIVERSITY_KIND AS D_1_COUNT,UNIVERSITY_TYPE AS D_2_COUNT,UNIVERSITY_NAME AS D_3_COUNT
            //,SUM(TOTAL_MALE) AS D_7_COUNT,SUM(TOTAL_FEMALE) AS D_8_COUNT,SUM(TOTAL) AS D_9_COUNT
            //,SUM(ABORIGINAL_MALE) AS D_10_COUNT,SUM(ABORIGINAL_FEMALE) AS D_11_COUNT,SUM(ABORIGINAL_TOTAL) AS D_12_COUNT
            //,SUM(OVERSEAS_MALE) AS D_13_COUNT,SUM(OVERSEAS_FEMALE) AS D_14_COUNT,SUM(OVERSEAS_TOTAL) AS D_15_COUNT
            //,cast(SUM(cast(CHINA_MALE as int))as varchar) AS D_16_COUNT,cast(SUM(cast(CHINA_FEMALE as int))as varchar) AS D_17_COUNT,cast(SUM(cast(CHINA_TOTAL as int))as varchar) AS D_18_COUNT
            //,SUM(FOREIGN_MALE) AS D_19_COUNT,SUM(FOREIGN_FEMALE) AS D_20_COUNT,SUM(FOREIGN_TOTAL) AS D_21_COUNT
            //,ACTIVE
            //FROM SYS_RPT_GRADUATE_STAT
            //where utype not in ('air') and year not BETWEEN 99 AND 104 
            //GROUP BY
            //YEAR,UNIVERSITY_ID,UKIND,UTYPE,UNIVERSITY_KIND,UNIVERSITY_TYPE,UNIVERSITY_NAME,ACTIVE
            //ORDER BY YEAR,UNIVERSITY_ID");
            //            base.SumSql = string.Format(@"SELECT
            //YEAR,UNIVERSITY_ID,UKIND,UTYPE,
            //D_1_COUNT,D_2_COUNT,D_3_COUNT,
            //SUM(D_7_COUNT) AS D_7_COUNT,SUM(D_8_COUNT) AS D_8_COUNT,SUM(D_9_COUNT) AS D_9_COUNT,SUM(D_10_COUNT) AS D_10_COUNT,
            //SUM(D_11_COUNT) AS D_11_COUNT,SUM(D_12_COUNT) AS D_12_COUNT,SUM(D_13_COUNT) AS D_13_COUNT,SUM(D_14_COUNT) AS D_14_COUNT,
            //SUM(D_15_COUNT) AS D_15_COUNT,SUM(D_16_COUNT) AS D_16_COUNT,SUM(D_17_COUNT) AS D_17_COUNT,SUM(D_18_COUNT) AS D_18_COUNT,
            //ACTIVE
            //FROM SYS_RPT_S21_SUM_VIEW
            //where utype not in ('air')
            //GROUP BY
            //YEAR,UNIVERSITY_ID,UKIND,UTYPE,D_1_COUNT,D_2_COUNT,D_3_COUNT,ACTIVE
            //ORDER BY UNIVERSITY_ID,YEAR");
            base.DetailSql = string.Format(@"--統計處版
SELECT
YEAR,UNIVERSITY_ID,UKIND,UTYPE, CLASS_ID, DEPARTMENT_ID, SYSTEM_ID AS DEP_DET_TYPE
,UNIVERSITY_KIND AS D_1_COUNT,UNIVERSITY_TYPE AS D_2_COUNT,UNIVERSITY_NAME AS D_3_COUNT
,DEPARTMENT_NAME AS D_5_COUNT,SYSTEM_NAME AS D_6_COUNT
,SUM(TOTAL_MALE) AS D_7_COUNT,SUM(TOTAL_FEMALE) AS D_8_COUNT,SUM(TOTAL) AS D_9_COUNT
,SUM(ABORIGINAL_MALE) AS D_10_COUNT,SUM(ABORIGINAL_FEMALE) AS D_11_COUNT,SUM(ABORIGINAL_TOTAL) AS D_12_COUNT
,SUM(OVERSEAS_MALE) AS D_13_COUNT,SUM(OVERSEAS_FEMALE) AS D_14_COUNT,SUM(OVERSEAS_TOTAL) AS D_15_COUNT
,'該期未蒐集' AS D_16_COUNT,'該期未蒐集' AS D_17_COUNT,'該期未蒐集' AS D_18_COUNT
,SUM(FOREIGN_MALE) AS D_19_COUNT,SUM(FOREIGN_FEMALE) AS D_20_COUNT,SUM(FOREIGN_TOTAL) AS D_21_COUNT
,ACTIVE
,SYSTEM_SORTING_CODE
FROM SYS_RPT_GRADUATE_STAT
where utype not in ('air') and year BETWEEN 99 AND 104 
GROUP BY
YEAR,UNIVERSITY_ID,UKIND,UTYPE,UNIVERSITY_KIND,UNIVERSITY_TYPE,UNIVERSITY_NAME
, CLASS_ID, DEPARTMENT_ID, SYSTEM_ID,DEPARTMENT_NAME,SYSTEM_NAME
,ACTIVE,SYSTEM_SORTING_CODE
UNION ALL
--校庫版
SELECT
YEAR,UNIVERSITY_ID,UKIND,UTYPE,DID AS CLASS_ID,DEPARTMENT_ID,DEP_DET_TYPE,
D_1_COUNT,D_2_COUNT,D_3_COUNT,D_5_COUNT,D_6_COUNT
,SUM(D_7_COUNT) AS D_7_COUNT,SUM(D_8_COUNT) AS D_8_COUNT,SUM(D_9_COUNT) AS D_9_COUNT
,SUM(D_10_COUNT) AS D_10_COUNT,SUM(D_11_COUNT) AS D_11_COUNT,SUM(D_12_COUNT) AS D_12_COUNT
,SUM(D_13_COUNT) AS D_13_COUNT,SUM(D_14_COUNT) AS D_14_COUNT,SUM(D_15_COUNT) AS D_15_COUNT
,cast(SUM(cast(D_16_COUNT as int))as varchar) AS D_16_COUNT,cast(SUM(cast(D_17_COUNT as int))as varchar) AS D_17_COUNT,cast(SUM(cast(D_18_COUNT as int))as varchar) AS D_18_COUNT
,SUM(D_19_COUNT) AS D_19_COUNT,SUM(D_20_COUNT) AS D_20_COUNT,SUM(D_21_COUNT) AS D_21_COUNT
,ACTIVE
,SORTING_CODE AS SYSTEM_SORTING_CODE
FROM 
(
	--畢業生
	SELECT TOP (100) PERCENT
	  YEAR
	  , SEMESTER
	  , UNIVERSITY_ID
	  , UKIND
	  , UTYPE
	  , Substring(DEPARTMENT_ID, 1, 2)                                      AS DID
	  , Substring(DEPARTMENT_ID, 1, 4)                                      AS DID1  
	  , DEP_DET_TYPE  
	  , UNIVERSITY_KIND                                                     AS D_1_COUNT
	  , UNIVERSITY_TYPE                                                     AS D_2_COUNT
	  , UNIVERSITY_NAME                                                     AS D_3_COUNT
	  , Substring(DEPARTMENT_ID, 1, 5)                                      AS DEPARTMENT_ID  
	  , DEPARTMENT_NAME                                                     AS D_5_COUNT  
	  , DEP_DET_NAME                                                              AS D_6_COUNT
	  , Sum(Isnull(T_Male, 0))                      AS D_7_COUNT
	  , Sum(Isnull(T_Female, 0))                     AS D_8_COUNT
	  , Sum(Isnull(T_Male, 0) + Isnull(T_Female, 0)) AS D_9_COUNT
	  , Sum(Isnull(N_Male, 0))                       AS D_10_COUNT
	  , Sum(Isnull(N_Female, 0))                     AS D_11_COUNT
	  , Sum(Isnull(N_Male, 0) + Isnull(N_Female, 0)) AS D_12_COUNT
	  , Sum(Isnull(O_Male, 0))                       AS D_13_COUNT
	  , Sum(Isnull(O_Female, 0))                     AS D_14_COUNT
	  , Sum(Isnull(O_Male, 0) + Isnull(O_Female, 0)) AS D_15_COUNT
	  , Sum(Isnull(C_Male, 0))                       AS D_16_COUNT
	  , Sum(Isnull(C_Female, 0))                     AS D_17_COUNT
	  , Sum(Isnull(C_Male, 0) + Isnull(C_Female, 0)) AS D_18_COUNT
	  , Sum(Isnull(F_Male, 0))                       AS D_19_COUNT
	  , Sum(Isnull(F_Female, 0))                     AS D_20_COUNT
	  , Sum(Isnull(F_Male, 0) + Isnull(F_Female, 0)) AS D_21_COUNT
	  , ACTIVE
	  , SORTING_CODE
	FROM
	  (SELECT
		 RM.YEAR
		 , RM.SEMESTER
		 , U.UNIVERSITY_ID
		 , U.UNIVERSITY_KIND AS UKIND
		 , CASE U.UNIVERSITY_TYPE WHEN 'Rel' THEN 'Reg' ELSE U.UNIVERSITY_TYPE END AS UTYPE
		 , S14.DEPARTMENT_ID     
		 , SL.DATA_NAME      AS UNIVERSITY_KIND
		 , CASE SL1.DATA_NAME WHEN '宗教研修學院' THEN '一般大學' ELSE SL1.DATA_NAME END AS UNIVERSITY_TYPE
		 , U.UNIVERSITY_NAME
		 , S14.DEPARTMENT_NAME
		 --, SL2.DATA_NAME     AS DNS
		 --, SL3.DATA_NAME     AS LEVEL1
		 , HES.HEIP_EDU_SYSTEM AS DEP_DET_TYPE, HES.HEIP_EDU_SYSTEM_NAME AS DEP_DET_NAME,HES.SORTING_CODE
		 , CASE WHEN S14.STATUS = 'Total' AND S14.GENDER = 'Male' THEN Sum(S14.COUNT) END               AS T_Male
		 , CASE WHEN S14.STATUS = 'Total' AND S14.GENDER = 'Female' THEN Sum(S14.COUNT) END               AS T_Female
		 , CASE WHEN S14.STATUS = 'Native' AND S14.GENDER = 'Male' THEN Sum(S14.COUNT) END               AS N_Male
		 , CASE WHEN S14.STATUS = 'Native' AND S14.GENDER = 'Female' THEN Sum(S14.COUNT) END               AS N_Female
		 , CASE WHEN S14.STATUS = 'Overseas' AND S14.GENDER = 'Male' THEN Sum(S14.COUNT) END               AS O_Male
		 , CASE WHEN S14.STATUS = 'Overseas' AND S14.GENDER = 'Female' THEN Sum(S14.COUNT) END               AS O_Female
		 , CASE WHEN S14.STATUS = 'China' AND S14.GENDER = 'Male' THEN Sum(S14.COUNT) END               AS C_Male
		 , CASE WHEN S14.STATUS = 'China' AND S14.GENDER = 'Female' THEN Sum(S14.COUNT) END               AS C_Female
		 , CASE WHEN S14.STATUS = 'Foreign' AND S14.GENDER = 'Male' THEN Sum(S14.COUNT) END               AS F_Male
		 , CASE WHEN S14.STATUS = 'Foreign' AND S14.GENDER = 'Female' THEN Sum(S14.COUNT) END               AS F_Female
		 , S14.ACTIVE
	   FROM	SIRD_GRADUATING_STUDENTS_STATISTICS S14
		 JOIN SYS_RPT_MST AS RM ON RM.RPT_MST_KEY = S14.RPT_MST_KEY
		 JOIN SYS_B_UNIVERSITY U ON S14.UNIVERSITY_KEY = U.UNIVERSITY_KEY
		 JOIN SSYS_COMBOBOX_LIST SL ON Upper(U.UNIVERSITY_KIND) = SL.DATA_ID AND SL.DATA_TYPE = 'BUILD_TYPE'
		 JOIN SSYS_COMBOBOX_LIST SL1 ON U.UNIVERSITY_TYPE = SL1.DATA_ID AND SL1.DATA_TYPE = 'UNIVERSITY_TYPE'
		 JOIN SYS_SYSTEM_DET AS SD ON S14.SYSTEM_ID = SD.SYSTEM_DET_KEY 
		 JOIN SYS_HEIP_EDU_SYSTEM AS HES ON SD.SCHOOL_SYSTEM = HES.BASIC_EDU_SYSTEM		 
	   WHERE  U.ACTIVE = 'Y' AND SL.ACTIVE = 'Y' AND SL1.ACTIVE = 'Y' and sd.SCHOOL_SYSTEM not in ('TNB1','TNB4')
	   GROUP  BY
		 RM.YEAR, RM.SEMESTER, U.UNIVERSITY_ID, U.UNIVERSITY_KIND, U.UNIVERSITY_TYPE
		 , S14.DEPARTMENT_ID, SL.DATA_NAME, SL1.DATA_NAME, U.UNIVERSITY_NAME, S14.DEPARTMENT_NAME     
		 , HES.HEIP_EDU_SYSTEM, HES.HEIP_EDU_SYSTEM_NAME,HES.SORTING_CODE
		 , STATUS, GENDER,S14.ACTIVE
	   ) A
	GROUP  BY
	  YEAR , SEMESTER , UNIVERSITY_ID , UKIND , UTYPE , DEP_DET_TYPE  
	  , UNIVERSITY_KIND, UNIVERSITY_TYPE , UNIVERSITY_NAME, DEPARTMENT_ID
	  , DEPARTMENT_NAME, DEP_DET_NAME, ACTIVE , SORTING_CODE
	ORDER  BY YEAR, UNIVERSITY_ID, DEPARTMENT_ID,SORTING_CODE
)
SYS_RPT_S21_SUM_VIEW
WHERE utype not in ('air')
GROUP BY
YEAR,UNIVERSITY_ID,UKIND,UTYPE,DID ,DEP_DET_TYPE,
D_1_COUNT,D_2_COUNT,D_3_COUNT,DEPARTMENT_ID,D_5_COUNT,D_6_COUNT,ACTIVE,SORTING_CODE
ORDER BY YEAR,UNIVERSITY_ID,DEPARTMENT_ID,SYSTEM_SORTING_CODE");
//            base.DetailSql = string.Format(@"--統計處版 SELECT
//YEAR,UNIVERSITY_ID,UKIND,UTYPE, CLASS_ID, DEPARTMENT_ID, SYSTEM_ID AS DEP_DET_TYPE
//,UNIVERSITY_KIND AS D_1_COUNT,UNIVERSITY_TYPE AS D_2_COUNT,UNIVERSITY_NAME AS D_3_COUNT
//,DEPARTMENT_NAME AS D_5_COUNT,SYSTEM_NAME AS D_6_COUNT
//,SUM(TOTAL_MALE) AS D_7_COUNT,SUM(TOTAL_FEMALE) AS D_8_COUNT,SUM(TOTAL) AS D_9_COUNT
//,SUM(ABORIGINAL_MALE) AS D_10_COUNT,SUM(ABORIGINAL_FEMALE) AS D_11_COUNT,SUM(ABORIGINAL_TOTAL) AS D_12_COUNT
//,SUM(OVERSEAS_MALE) AS D_13_COUNT,SUM(OVERSEAS_FEMALE) AS D_14_COUNT,SUM(OVERSEAS_TOTAL) AS D_15_COUNT
//,'該期未蒐集' AS D_16_COUNT,'該期未蒐集' AS D_17_COUNT,'該期未蒐集' AS D_18_COUNT
//,SUM(FOREIGN_MALE) AS D_19_COUNT,SUM(FOREIGN_FEMALE) AS D_20_COUNT,SUM(FOREIGN_TOTAL) AS D_21_COUNT
//,ACTIVE
//,SYSTEM_SORTING_CODE
//FROM SYS_RPT_GRADUATE_STAT
//where utype not in ('air') and year BETWEEN 99 AND 104 
//GROUP BY
//YEAR,UNIVERSITY_ID,UKIND,UTYPE,UNIVERSITY_KIND,UNIVERSITY_TYPE,UNIVERSITY_NAME
//, CLASS_ID, DEPARTMENT_ID, SYSTEM_ID,DEPARTMENT_NAME,SYSTEM_NAME
//,ACTIVE,SYSTEM_SORTING_CODE
//UNION ALL
//SELECT
//YEAR,UNIVERSITY_ID,UKIND,UTYPE, CLASS_ID, DEPARTMENT_ID, SYSTEM_ID AS DEP_DET_TYPE
//,UNIVERSITY_KIND AS D_1_COUNT,UNIVERSITY_TYPE AS D_2_COUNT,UNIVERSITY_NAME AS D_3_COUNT
//,DEPARTMENT_NAME AS D_5_COUNT,SYSTEM_NAME AS D_6_COUNT
//,SUM(TOTAL_MALE) AS D_7_COUNT,SUM(TOTAL_FEMALE) AS D_8_COUNT,SUM(TOTAL) AS D_9_COUNT
//,SUM(ABORIGINAL_MALE) AS D_10_COUNT,SUM(ABORIGINAL_FEMALE) AS D_11_COUNT,SUM(ABORIGINAL_TOTAL) AS D_12_COUNT
//,SUM(OVERSEAS_MALE) AS D_13_COUNT,SUM(OVERSEAS_FEMALE) AS D_14_COUNT,SUM(OVERSEAS_TOTAL) AS D_15_COUNT
//,cast(SUM(cast(CHINA_MALE as int))as varchar) AS D_16_COUNT,cast(SUM(cast(CHINA_FEMALE as int))as varchar) AS D_17_COUNT,cast(SUM(cast(CHINA_TOTAL as int))as varchar) AS D_18_COUNT
//,SUM(FOREIGN_MALE) AS D_19_COUNT,SUM(FOREIGN_FEMALE) AS D_20_COUNT,SUM(FOREIGN_TOTAL) AS D_21_COUNT
//,ACTIVE
//,SYSTEM_SORTING_CODE
//FROM SYS_RPT_GRADUATE_STAT
//where utype not in ('air') and year not BETWEEN 99 AND 104 
//GROUP BY
//YEAR,UNIVERSITY_ID,UKIND,UTYPE,UNIVERSITY_KIND,UNIVERSITY_TYPE,UNIVERSITY_NAME
//, CLASS_ID, DEPARTMENT_ID, SYSTEM_ID,DEPARTMENT_NAME,SYSTEM_NAME
//,ACTIVE,SYSTEM_SORTING_CODE
//ORDER BY YEAR,UNIVERSITY_ID,DEPARTMENT_ID,SYSTEM_SORTING_CODE");
            //            base.DetailSql = string.Format(@"SELECT
            //YEAR,UNIVERSITY_ID,UKIND,UTYPE,CLASS_ID,STATIC_DNS,STATIC_LV,
            //D_1_COUNT,D_2_COUNT,D_3_COUNT,D_4_COUNT,D_5_COUNT,D_6_COUNT,SUM(D_7_COUNT) AS D_7_COUNT,SUM(D_8_COUNT) AS D_8_COUNT,
            //SUM(D_9_COUNT) AS D_9_COUNT,ACTIVE
            //FROM SYS_RPT_S21_SUM_VIEW
            //WHERE utype not in ('air') and D_7_COUNT != 0 OR D_8_COUNT !=0 OR D_9_COUNT != 0
            //GROUP BY
            //YEAR,UNIVERSITY_ID,UKIND,UTYPE,CLASS_ID,STATIC_DNS,STATIC_LV,
            //D_1_COUNT,D_2_COUNT,D_3_COUNT,D_4_COUNT,D_5_COUNT,D_6_COUNT,ACTIVE
            //ORDER BY UNIVERSITY_ID,YEAR");
            base.Formtype = Type;
            base.DataBind();
        }
        public override void BeginCreateSumResult(ref DataTable dt)
        {
            switch (Formtype)
            {
                case FormType.Sum:
                    foreach (DataRow row in FilterDataTable.Rows)
                    {
                        if (row["D_16_count"].ToString() == "該期未蒐集")
                            row["D_16_count"] = 0;
                        if (row["D_17_count"].ToString() == "該期未蒐集")
                            row["D_17_count"] = 0;
                        if (row["D_18_count"].ToString() == "該期未蒐集")
                            row["D_18_count"] = 0;
                    }
                    FilterDataTable.AcceptChanges();

                    dt = (from row in base.FilterDataTable.AsEnumerable()
                          group row by
                          new
                          {
                              YEAR = row.Field<int>("YEAR")

                          } into g
                          orderby g.Key.YEAR
                          select new
                          {
                              YEAR = g.Key.YEAR.ToString(),
                              D_1_COUNT = string.Empty,
                              D_7_COUNT = g.Sum(x => double.Parse(x["D_7_COUNT"].ToString())),
                              D_8_COUNT = g.Sum(x => double.Parse(x["D_8_COUNT"].ToString())),
                              D_9_COUNT = g.Sum(x => double.Parse(x["D_9_COUNT"].ToString())),
                              D_10_COUNT = g.Sum(x => double.Parse(x["D_10_COUNT"].ToString())),
                              D_11_COUNT = g.Sum(x => double.Parse(x["D_11_COUNT"].ToString())),
                              D_12_COUNT = g.Sum(x => double.Parse(x["D_12_COUNT"].ToString())),
                              D_13_COUNT = g.Sum(x => double.Parse(x["D_13_COUNT"].ToString())),
                              D_14_COUNT = g.Sum(x => double.Parse(x["D_14_COUNT"].ToString())),
                              D_15_COUNT = g.Sum(x => double.Parse(x["D_15_COUNT"].ToString())),
                              D_16_COUNT = g.Sum(x => double.Parse(x["D_16_COUNT"].ToString())),
                              D_17_COUNT = g.Sum(x => double.Parse(x["D_17_COUNT"].ToString())),
                              D_18_COUNT = g.Sum(x => double.Parse(x["D_18_COUNT"].ToString())),
                              D_19_COUNT = g.Sum(x => double.Parse(x["D_19_COUNT"].ToString())),
                              D_20_COUNT = g.Sum(x => double.Parse(x["D_20_COUNT"].ToString())),
                              D_21_COUNT = g.Sum(x => double.Parse(x["D_21_COUNT"].ToString()))
                          }).AsDataTable();
                    break;
                case FormType.Detail:
                    foreach (DataRow row in FilterDataTable.Rows)
                    {
                        if (row["D_16_count"].ToString() == "該期未蒐集")
                            row["D_16_count"] = 0;
                        if (row["D_17_count"].ToString() == "該期未蒐集")
                            row["D_17_count"] = 0;
                        if (row["D_18_count"].ToString() == "該期未蒐集")
                            row["D_18_count"] = 0;
                    }
                    FilterDataTable.AcceptChanges();

                    dt = (from row in base.FilterDataTable.AsEnumerable()
                          group row by
                          new
                          {
                              YEAR = row.Field<int>("YEAR")

                          } into g
                          orderby g.Key.YEAR
                          select new
                          {
                              YEAR = g.Key.YEAR.ToString(),
                              D_1_COUNT = string.Empty,
                              D_7_COUNT = g.Sum(x => double.Parse(x["D_7_COUNT"].ToString())),
                              D_8_COUNT = g.Sum(x => double.Parse(x["D_8_COUNT"].ToString())),
                              D_9_COUNT = g.Sum(x => double.Parse(x["D_9_COUNT"].ToString())),
                              D_10_COUNT = g.Sum(x => double.Parse(x["D_10_COUNT"].ToString())),
                              D_11_COUNT = g.Sum(x => double.Parse(x["D_11_COUNT"].ToString())),
                              D_12_COUNT = g.Sum(x => double.Parse(x["D_12_COUNT"].ToString())),
                              D_13_COUNT = g.Sum(x => double.Parse(x["D_13_COUNT"].ToString())),
                              D_14_COUNT = g.Sum(x => double.Parse(x["D_14_COUNT"].ToString())),
                              D_15_COUNT = g.Sum(x => double.Parse(x["D_15_COUNT"].ToString())),
                              D_16_COUNT = g.Sum(x => double.Parse(x["D_16_COUNT"].ToString())),
                              D_17_COUNT = g.Sum(x => double.Parse(x["D_17_COUNT"].ToString())),
                              D_18_COUNT = g.Sum(x => double.Parse(x["D_18_COUNT"].ToString())),
                              D_19_COUNT = g.Sum(x => double.Parse(x["D_19_COUNT"].ToString())),
                              D_20_COUNT = g.Sum(x => double.Parse(x["D_20_COUNT"].ToString())),
                              D_21_COUNT = g.Sum(x => double.Parse(x["D_21_COUNT"].ToString()))
                          }).AsDataTable();
                    break;
            }

            base.BeginCreateSumResult(ref dt);
        }
        public IQueryable<Table> PagerResult()
        {
            throw new NotImplementedException();
        }
    }

//    public class Student19_2_2 : Statisticalform, FormField
//    {
//        public Student19_2_2(FormType Type)
//            : base()
//        {
//            base.Table = "Student19_2_2";
//            base.SumHeaderColumns = 16;
//            base.DetailHeaderColumns = 17;
//            base.SumSql = string.Format(@"");
//            base.DetailSql = string.Format(@"SELECT
//YEAR,UNIVERSITY_ID,UKIND,UTYPE,DID1 AS CLASS_ID,
//D_1_COUNT,D_2_COUNT,D_3_COUNT,DEPARTMENT_ID,D_5_COUNT,D_6_COUNT,SUM(D_10_COUNT) AS D_10_COUNT,SUM(D_11_COUNT) AS D_11_COUNT
//,SUM(D_12_COUNT) AS D_12_COUNT,SUM(D_13_COUNT) AS D_13_COUNT,SUM(D_14_COUNT) AS D_14_COUNT,SUM(D_15_COUNT) AS D_15_COUNT,ACTIVE
//FROM 
//(
//--畢業生
//SELECT TOP (100) PERCENT
//  YEAR
//  , SEMESTER
//  , UNIVERSITY_ID
//  , UKIND
//  , UTYPE
//  , Substring(DEPARTMENT_ID, 1, 2)                                      AS DID
//  , Substring(DEPARTMENT_ID, 1, 4)                                      AS DID1  
//  , DEP_DET_TYPE  
//  , UNIVERSITY_KIND                                                     AS D_1_COUNT
//  , UNIVERSITY_TYPE                                                     AS D_2_COUNT
//  , UNIVERSITY_NAME                                                     AS D_3_COUNT
//  , DEPARTMENT_ID
//  , DEPARTMENT_NAME                                                     AS D_5_COUNT  
//  , DEP_DET_NAME                                                              AS D_6_COUNT
//  , Sum(Isnull(T_Male, 0))                      AS D_7_COUNT
//  , Sum(Isnull(T_Female, 0))                     AS D_8_COUNT
//  , Sum(Isnull(T_Male, 0) + Isnull(T_Female, 0)) AS D_9_COUNT
//  , Sum(Isnull(N_Male, 0))                       AS D_10_COUNT
//  , Sum(Isnull(N_Female, 0))                     AS D_11_COUNT
//  , Sum(Isnull(N_Male, 0) + Isnull(N_Female, 0)) AS D_12_COUNT
//  , Sum(Isnull(O_Male, 0))                       AS D_13_COUNT
//  , Sum(Isnull(O_Female, 0))                     AS D_14_COUNT
//  , Sum(Isnull(O_Male, 0) + Isnull(O_Female, 0)) AS D_15_COUNT
//  , Sum(Isnull(F_Male, 0))                       AS D_16_COUNT
//  , Sum(Isnull(F_Female, 0))                     AS D_17_COUNT
//  , Sum(Isnull(F_Male, 0) + Isnull(F_Female, 0)) AS D_18_COUNT
//  , ACTIVE
//  , SORTING_CODE
//FROM
//  (SELECT
//     RM.YEAR
//     , RM.SEMESTER
//     , U.UNIVERSITY_ID
//     , U.UNIVERSITY_KIND AS UKIND
//     , CASE U.UNIVERSITY_TYPE WHEN 'Rel' THEN 'Reg' ELSE U.UNIVERSITY_TYPE END AS UTYPE
//     , S14.DEPARTMENT_ID     
//     , SL.DATA_NAME      AS UNIVERSITY_KIND     
//     , CASE SL1.DATA_NAME WHEN '宗教研修學院' THEN '一般大學' ELSE SL1.DATA_NAME END AS UNIVERSITY_TYPE
//     , U.UNIVERSITY_NAME
//     , S14.DEPARTMENT_NAME
//     --, SL2.DATA_NAME     AS DNS
//     --, SL3.DATA_NAME     AS LEVEL1
//     , HES.HEIP_EDU_SYSTEM AS DEP_DET_TYPE, HES.HEIP_EDU_SYSTEM_NAME AS DEP_DET_NAME,HES.SORTING_CODE
//     , CASE WHEN S14.STATUS = 'Total' AND S14.GENDER = 'Male' THEN Sum(S14.COUNT) END               AS T_Male
//     , CASE WHEN S14.STATUS = 'Total' AND S14.GENDER = 'Female' THEN Sum(S14.COUNT) END               AS T_Female
//     , CASE WHEN S14.STATUS = 'Native' AND S14.GENDER = 'Male' THEN Sum(S14.COUNT) END               AS N_Male
//     , CASE WHEN S14.STATUS = 'Native' AND S14.GENDER = 'Female' THEN Sum(S14.COUNT) END               AS N_Female
//     , CASE WHEN S14.STATUS = 'Overseas' AND S14.GENDER = 'Male' THEN Sum(S14.COUNT) END               AS O_Male
//     , CASE WHEN S14.STATUS = 'Overseas' AND S14.GENDER = 'Female' THEN Sum(S14.COUNT) END               AS O_Female
//     , CASE WHEN S14.STATUS = 'Foreign' AND S14.GENDER = 'Male' THEN Sum(S14.COUNT) END               AS F_Male
//     , CASE WHEN S14.STATUS = 'Foreign' AND S14.GENDER = 'Female' THEN Sum(S14.COUNT) END               AS F_Female
//     , S14.ACTIVE
//   FROM	SYS_RPT_STUDENT14 S14
//     JOIN SYS_RPT_MST AS RM ON RM.RPT_MST_KEY = S14.RPT_MST_KEY
//     JOIN SYS_B_UNIVERSITY U ON S14.UNIVERSITY_KEY = U.UNIVERSITY_KEY
//     JOIN SSYS_COMBOBOX_LIST SL ON Upper(U.UNIVERSITY_KIND) = SL.DATA_ID AND SL.DATA_TYPE = 'BUILD_TYPE'
//     JOIN SSYS_COMBOBOX_LIST SL1 ON U.UNIVERSITY_TYPE = SL1.DATA_ID AND SL1.DATA_TYPE = 'UNIVERSITY_TYPE'
//     JOIN
//       (
//		SELECT *
//		FROM
//		(
//			SELECT
//			SYSTEM_DET_KEY,SCHOOL_SYSTEM,LV,DNS,SYSTEM_NAME
//			, ROW_NUMBER() OVER(PARTITION BY LV,DNS ORDER BY SCHOOL_SYSTEM) AS SEQ
//			FROM SYS_SYSTEM_DET --where system_type = 'day' 
//		)A
//		WHERE A.SEQ=1 
//       )SD ON S14.LEVEL = SD.LV AND S14.DNS = SD.DNS
//       JOIN  SYS_HEIP_EDU_SYSTEM AS HES ON SD.SCHOOL_SYSTEM = HES.BASIC_EDU_SYSTEM
//     --LEFT JOIN SSYS_COMBOBOX_LIST SL2 ON S14.DNS = SL2.DATA_ID AND SL2.DATA_TYPE = 'STATIC_DNS'
//     --LEFT JOIN SSYS_COMBOBOX_LIST SL3 ON S14. LEVEL = SL3.DATA_ID AND SL3.DATA_TYPE = 'STATIC_LEVEL'
//   WHERE  U.ACTIVE = 'Y' AND SL.ACTIVE = 'Y' AND SL1.ACTIVE = 'Y'
//   GROUP  BY
//	 RM.YEAR, RM.SEMESTER, U.UNIVERSITY_ID, U.UNIVERSITY_KIND, U.UNIVERSITY_TYPE
//     , S14.DEPARTMENT_ID, SL.DATA_NAME, SL1.DATA_NAME, U.UNIVERSITY_NAME, S14.DEPARTMENT_NAME     
//     , HES.HEIP_EDU_SYSTEM, HES.HEIP_EDU_SYSTEM_NAME,HES.SORTING_CODE
//     , STATUS, GENDER,S14.ACTIVE
//   ) A
//GROUP  BY
//  YEAR , SEMESTER , UNIVERSITY_ID , UKIND , UTYPE , DEP_DET_TYPE  
//  , UNIVERSITY_KIND, UNIVERSITY_TYPE , UNIVERSITY_NAME, DEPARTMENT_ID
//  , DEPARTMENT_NAME, DEP_DET_NAME, ACTIVE , SORTING_CODE
//ORDER  BY YEAR, UNIVERSITY_ID, DEPARTMENT_ID,SORTING_CODE          


//)SYS_RPT_S21_SUM_VIEW
//WHERE utype not in ('air') AND (D_12_COUNT != 0 OR D_15_COUNT != 0)
//GROUP BY
//YEAR,UNIVERSITY_ID,UKIND,UTYPE,DID1,SORTING_CODE
//,D_1_COUNT,D_2_COUNT,D_3_COUNT,DEPARTMENT_ID,D_5_COUNT,D_6_COUNT,ACTIVE
//ORDER BY YEAR,UNIVERSITY_ID,DID1,SORTING_CODE");
////            base.DetailSql = string.Format(@"SELECT
////YEAR,UNIVERSITY_ID,UKIND,UTYPE,CLASS_ID,CASE WHEN STATIC_DNS = '' THEN '該期未蒐集' ELSE STATIC_DNS END AS STATIC_DNS,STATIC_LV,
////D_1_COUNT,D_2_COUNT,D_3_COUNT,D_4_COUNT,CASE WHEN D_5_COUNT = '' THEN '該期未蒐集' ELSE D_5_COUNT END AS D_5_COUNT,D_6_COUNT,SUM(D_10_COUNT) AS D_10_COUNT,SUM(D_11_COUNT) AS D_11_COUNT
////,SUM(D_12_COUNT) AS D_12_COUNT,SUM(D_13_COUNT) AS D_13_COUNT,SUM(D_14_COUNT) AS D_14_COUNT,SUM(D_15_COUNT) AS D_15_COUNT,ACTIVE
////FROM SYS_RPT_S21_SUM_VIEW
////WHERE utype not in ('air') AND (D_12_COUNT != 0 OR D_15_COUNT != 0)
////GROUP BY
////YEAR,UNIVERSITY_ID,UKIND,UTYPE,CLASS_ID,STATIC_DNS,STATIC_LV,
////D_1_COUNT,D_2_COUNT,D_3_COUNT,D_4_COUNT,D_5_COUNT,D_6_COUNT,ACTIVE
////ORDER BY UNIVERSITY_ID,YEAR");
//            base.Formtype = Type;
//            base.DataBind();
//        }
//        public override void BeginCreateSumResult(ref DataTable dt)
//        {
//            switch (Formtype)
//            {
//                case FormType.Sum:
//                    //dt = (from row in base.FilterDataTable.AsEnumerable()
//                    //      group row by
//                    //      new
//                    //      {
//                    //          YEAR = row.Field<int>("YEAR")

//                    //      } into g
//                    //      select new
//                    //      {
//                    //          YEAR = g.Key.YEAR.ToString(),
//                    //          D_1_COUNT = string.Empty,                              
//                    //          D_10_COUNT = g.Sum(x => double.Parse(x["D_10_COUNT"].ToString())),
//                    //          D_11_COUNT = g.Sum(x => double.Parse(x["D_11_COUNT"].ToString())),
//                    //          D_12_COUNT = g.Sum(x => double.Parse(x["D_12_COUNT"].ToString())),
//                    //          D_13_COUNT = g.Sum(x => double.Parse(x["D_13_COUNT"].ToString())),
//                    //          D_14_COUNT = g.Sum(x => double.Parse(x["D_14_COUNT"].ToString())),
//                    //          D_15_COUNT = g.Sum(x => double.Parse(x["D_15_COUNT"].ToString()))
//                    //      }).AsDataTable();
//                    break;
//                case FormType.Detail:
//                    dt = (from row in base.FilterDataTable.AsEnumerable()
//                          group row by
//                          new
//                          {
//                              YEAR = row.Field<int>("YEAR")

//                          } into g
//                          orderby g.Key.YEAR
//                          select new
//                          {
//                              YEAR = g.Key.YEAR.ToString(),
//                              D_1_COUNT = string.Empty,
//                              D_10_COUNT = g.Sum(x => double.Parse(x["D_10_COUNT"].ToString())),
//                              D_11_COUNT = g.Sum(x => double.Parse(x["D_11_COUNT"].ToString())),
//                              D_12_COUNT = g.Sum(x => double.Parse(x["D_12_COUNT"].ToString())),
//                              D_13_COUNT = g.Sum(x => double.Parse(x["D_13_COUNT"].ToString())),
//                              D_14_COUNT = g.Sum(x => double.Parse(x["D_14_COUNT"].ToString())),
//                              D_15_COUNT = g.Sum(x => double.Parse(x["D_15_COUNT"].ToString()))
//                          }).AsDataTable();
//                    break;
//            }

//            base.BeginCreateSumResult(ref dt);
//        }
//        public IQueryable<Table> PagerResult()
//        {
//            throw new NotImplementedException();
//        }
//    }

//    public class Student19_2_3 : Statisticalform, FormField
//    {
//        public Student19_2_3(FormType Type)
//            : base()
//        {
//            base.Table = "Student19_2_3";
//            base.SumHeaderColumns = 16;
//            base.DetailHeaderColumns = 17;
//            base.SumSql = string.Format(@"");
//            base.DetailSql = string.Format(@"
//SELECT
//TOP (100) PERCENT YEAR, SEMESTER, UNIVERSITY_ID, UKIND, UTYPE, SUBSTRING(DID, 1, 2) AS DID, SUBSTRING(DID, 1, 4) AS DID1, DEP_DET_TYPE, KIND AS FILTER1
//,UNIVERSITY_KIND AS D_1_COUNT, UNIVERSITY_TYPE AS D_2_COUNT, UNIVERSITY_NAME AS D_3_COUNT,DID AS DEPARTMENT_ID, DEPARTMENT_NAME AS D_5_COUNT
//, ABROAD_KIND AS D_6_COUNT, DEP_DET_NAME AS D_7_COUNT
//, SUM(ISNULL(Male, 0)) AS D_8_COUNT
//, SUM(ISNULL(Female, 0)) AS D_9_COUNT
//, SUM(ISNULL(Male, 0) + ISNULL(Female, 0)) AS D_10_COUNT,ACTIVE
//FROM
//(
//	SELECT  
//	(RM.YEAR - 1) YEAR, RM.SEMESTER, U.UNIVERSITY_ID, U.UNIVERSITY_KIND AS UKIND
//	, CASE U.UNIVERSITY_TYPE WHEN 'Rel' THEN 'Reg' ELSE U.UNIVERSITY_TYPE END AS UTYPE
//	, S4.DEPARTMENT_ID AS DID
//	, SL.DATA_NAME AS UNIVERSITY_KIND	
//	, CASE SL1.DATA_NAME WHEN '宗教研修學院' THEN '一般大學' ELSE SL1.DATA_NAME END AS UNIVERSITY_TYPE
//	, U.UNIVERSITY_NAME, S4.DEPARTMENT_NAME
//	, S4.ABROAD_KIND AS KIND
//	, HES.HEIP_EDU_SYSTEM AS DEP_DET_TYPE, HES.HEIP_EDU_SYSTEM_NAME AS DEP_DET_NAME, HES.SORTING_CODE
//	, CASE S4.ABROAD_KIND WHEN 'Foreign' THEN '依就學辦法' WHEN 'Aborad' THEN '境外專班' WHEN 'Domestic' THEN '在臺雙聯學制' END AS ABROAD_KIND
//	, CASE WHEN S4.GENDER = 'Male' THEN SUM(S4.COUNT) END AS Male
//	, CASE WHEN S4.GENDER = 'Female' THEN SUM(S4.COUNT) END AS Female
//	, S4.ACTIVE
//	FROM SYS_RPT_STUDENT4 S4 JOIN
//	SYS_RPT_MST AS RM ON RM.RPT_MST_KEY = S4.RPT_MST_KEY JOIN                             
//	SYS_B_UNIVERSITY U ON S4.UNIVERSITY_KEY = U.UNIVERSITY_KEY JOIN
//	SSYS_COMBOBOX_LIST SL ON UPPER(U.UNIVERSITY_KIND) = SL.DATA_ID AND SL.DATA_TYPE = 'BUILD_TYPE' JOIN
//	SSYS_COMBOBOX_LIST SL1 ON U.UNIVERSITY_TYPE = SL1.DATA_ID AND SL1.DATA_TYPE = 'UNIVERSITY_TYPE' 
//	--JOIN SSYS_COMBOBOX_LIST SL2 ON S4. LEVEL = SL2.DATA_ID AND SL2.DATA_TYPE = 'STATIC_LEVEL'
//	JOIN
//	(
//		SELECT *
//		FROM
//		(
//			SELECT
//			SYSTEM_DET_KEY,SCHOOL_SYSTEM,LV,SYSTEM_NAME
//			, ROW_NUMBER() OVER(PARTITION BY LV ORDER BY SCHOOL_SYSTEM) AS SEQ
//			FROM SYS_SYSTEM_DET
//		)A
//		WHERE A.SEQ=1 
//	)SD ON S4.LEVEL = SD.LV
//	JOIN  SYS_HEIP_EDU_SYSTEM AS HES ON SD.SCHOOL_SYSTEM = HES.BASIC_EDU_SYSTEM
//	WHERE U.ACTIVE = 'Y' AND SL.ACTIVE = 'Y' AND SL1.ACTIVE = 'Y' AND S4.GRADE = 'G'
//	GROUP BY 
//	RM.YEAR, RM.SEMESTER, U.UNIVERSITY_ID, U.UNIVERSITY_KIND, U.UNIVERSITY_TYPE, S4.DEPARTMENT_ID
//	, SL.DATA_NAME, SL1.DATA_NAME, U.UNIVERSITY_NAME, S4.DEPARTMENT_NAME, S4.ABROAD_KIND,S4.GENDER
//	, HES.HEIP_EDU_SYSTEM, HES.HEIP_EDU_SYSTEM_NAME, HES.SORTING_CODE,S4.ACTIVE
//) A
//where utype not in ('air')
//GROUP BY 
//YEAR, SEMESTER, UNIVERSITY_ID, UKIND, UTYPE, DID, DEP_DET_TYPE, KIND,
//UNIVERSITY_KIND, UNIVERSITY_TYPE, UNIVERSITY_NAME,DEPARTMENT_NAME, ABROAD_KIND, DEP_DET_NAME,SORTING_CODE,ACTIVE
//ORDER BY UNIVERSITY_ID,YEAR,SEMESTER");
//            base.Formtype = Type;
//            base.DataBind();
//        }
//        public override void BeginCreateSumResult(ref DataTable dt)
//        {
//            switch (Formtype)
//            {
//                case FormType.Sum:
//                    break;
//                case FormType.Detail:
//                    dt = (from row in base.FilterDataTable.AsEnumerable()
//                          group row by
//                          new
//                          {
//                              YEAR = row.Field<int>("YEAR")

//                          } into g
//                          orderby g.Key.YEAR
//                          select new
//                          {
//                              YEAR = g.Key.YEAR.ToString(),
//                              D_1_COUNT = string.Empty,
//                              D_8_COUNT = g.Sum(x => double.Parse(x["D_8_COUNT"].ToString())),
//                              D_9_COUNT = g.Sum(x => double.Parse(x["D_9_COUNT"].ToString())),
//                              D_10_COUNT = g.Sum(x => double.Parse(x["D_10_COUNT"].ToString()))
//                          }).AsDataTable();
//                    break;
//            }

//            base.BeginCreateSumResult(ref dt);
//        }
//        public IQueryable<Table> PagerResult()
//        {
//            throw new NotImplementedException();
//        }
//    }

    public class Student20 : Statisticalform, FormField
    {
        public Student20(FormType Type)
            : base()
        {
            base.Table = "Student20";
            base.SumSql = string.Format(@"SELECT distinct
CONVERT(INT,YEAR) AS YEAR,SEMESTER,UNIVERSITY_ID,UKIND,UTYPE,
D_1_COUNT,D_2_COUNT,D_3_COUNT
,SUM(D_5_COUNT) AS D_4_COUNT,SUM(CONVERT(INT,D_4_COUNT)) AS D_5_COUNT
,SUM(D_7_COUNT) AS D_6_COUNT,SUM(D_6_COUNT) AS D_7_COUNT,SUM(D_9_COUNT) AS D_8_COUNT,SUM(D_8_COUNT) AS D_9_COUNT
,ACTIVE
FROM SYS_RPT_S20_SUM_VIEW
WHERE UTYPE NOT IN ('Air')
GROUP BY
YEAR,SEMESTER,UNIVERSITY_ID,UKIND,UTYPE,
D_1_COUNT,D_2_COUNT,D_3_COUNT,ACTIVE
ORDER BY UNIVERSITY_ID,YEAR,SEMESTER");
            base.DetailSql = string.Format(@"");
            base.Formtype = Type;
            base.DataBind();
        }
        public override void BeginCreateSumResult(ref DataTable dt)
        {
            dt = (from row in base.FilterDataTable.AsEnumerable()
                  group row by
                  new
                  {
                      YEAR = row.Field<int>("YEAR"),
                      SEMESTER = row.Field<int>("SEMESTER")

                  } into g
                  orderby g.Key.YEAR
                  select new
                  {
                      YEAR = g.Key.YEAR.ToString(),
                      SEMESTER = g.Key.SEMESTER.ToString(),
                      D_1_COUNT = string.Empty,
                      D_4_COUNT = g.Sum(x => double.Parse(x["D_4_COUNT"].ToString())),
                      D_5_COUNT = g.Sum(x => double.Parse(x["D_5_COUNT"].ToString())),
                      D_6_COUNT = g.Sum(x => double.Parse(x["D_6_COUNT"].ToString())),
                      D_7_COUNT = g.Sum(x => double.Parse(x["D_7_COUNT"].ToString())),
                      D_8_COUNT = g.Sum(x => double.Parse(x["D_8_COUNT"].ToString())),
                      D_9_COUNT = g.Sum(x => double.Parse(x["D_9_COUNT"].ToString()))

                  }).AsDataTable();
            base.BeginCreateSumResult(ref dt);
        }
        public IQueryable<Table> PagerResult()
        {
            throw new NotImplementedException();
        }
    }

    public class Student21 : Statisticalform, FormField
    {
        public Student21(FormType Type)
            : base()
        {
            base.Table = "Student21";
            base.SumHeaderColumns = 10;
            base.DetailHeaderColumns = 15;
            base.SumSql = string.Format(@"SELECT
YEAR,UNIVERSITY_ID,UKIND,UTYPE,DEP_DET_TYPE,FILTER1,
UNIVERSITY_KIND AS D_1_COUNT,
UNIVERSITY_TYPE AS D_2_COUNT,
UNIVERSITY_NAME AS D_3_COUNT,
HEIP_EDU_SYSTEM_NAME AS D_4_COUNT,
DATA_NAME AS D_5_COUNT,
--AREA AS D_6_COUNT,
SUM(ISNULL(Male_Count,0)) AS D_7_COUNT,
SUM(ISNULL(Female_Count,0)) AS D_8_COUNT,
SUM(ISNULL(Male_Count,0)+ISNULL(Female_Count,0)) AS D_9_COUNT,ACTIVE
FROM
(
	SELECT
	RM.YEAR,
	U.UNIVERSITY_ID, U.UNIVERSITY_KIND AS UKIND
	, CASE U.UNIVERSITY_TYPE WHEN 'Rel' THEN 'Reg' ELSE U.UNIVERSITY_TYPE END AS UTYPE
	,HES.HEIP_EDU_SYSTEM AS DEP_DET_TYPE,S17.COUNTY_ID AS FILTER1,
	SL.DATA_NAME AS UNIVERSITY_KIND	
	, CASE SL1.DATA_NAME WHEN '宗教研修學院' THEN '一般大學' ELSE SL1.DATA_NAME END AS UNIVERSITY_TYPE
	, U.UNIVERSITY_NAME
	,HES.HEIP_EDU_SYSTEM_NAME
	,CASE WHEN S17.GENDER = 'Male' THEN SUM(S17.COUNT) END AS Male_Count
	, CASE WHEN S17.GENDER = 'Female' THEN SUM(S17.COUNT) END AS Female_Count
	,SL2.DATA_NAME
	,S17.AREA
	,S17.ACTIVE
	FROM SYS_RPT_STUDENT17 AS S17 
	INNER JOIN SYS_RPT_MST AS RM ON RM.RPT_MST_KEY = S17.RPT_MST_KEY
	INNER JOIN dbo.SYS_B_UNIVERSITY AS U ON S17.UNIVERSITY_KEY = U.UNIVERSITY_KEY 
	INNER JOIN dbo.SSYS_COMBOBOX_LIST AS SL ON UPPER(U.UNIVERSITY_KIND) = SL.DATA_ID AND SL.DATA_TYPE = 'BUILD_TYPE' 
	INNER JOIN dbo.SSYS_COMBOBOX_LIST AS SL1 ON U.UNIVERSITY_TYPE = SL1.DATA_ID AND SL1.DATA_TYPE = 'UNIVERSITY_TYPE'
	INNER JOIN dbo.SYS_SYSTEM_DET AS SD ON S17.DEP_DET_ID = SD.SYSTEM_DET_KEY
	INNER JOIN dbo.SYS_HEIP_EDU_SYSTEM HES ON SD.SCHOOL_SYSTEM=HES.BASIC_EDU_SYSTEM
	INNER JOIN dbo.SSYS_COMBOBOX_LIST AS SL2 ON S17.COUNTY_ID = SL2.DATA_ID AND SL2.DATA_TYPE = 'CITY'
	WHERE U.ACTIVE = 'Y' and sd.SCHOOL_SYSTEM not in ('TNB1', 'TNB4') and HES.LEVEL in ('B1','B')
	GROUP BY
	S17.ACTIVE,RM.YEAR,
	U.UNIVERSITY_ID, U.UNIVERSITY_KIND, U.UNIVERSITY_TYPE, SL.DATA_NAME, SL1.DATA_NAME, U.UNIVERSITY_NAME,HES.HEIP_EDU_SYSTEM,HES.HEIP_EDU_SYSTEM_NAME,GENDER
	,S17.COUNTY_ID,SL2.DATA_NAME,S17.AREA
) A
WHERE UTYPE NOT IN ('Air') AND DEP_DET_TYPE NOT LIKE '%T%'
GROUP BY
YEAR,UNIVERSITY_ID,UKIND,UTYPE,DEP_DET_TYPE,FILTER1,UNIVERSITY_KIND,UNIVERSITY_TYPE,UNIVERSITY_NAME,HEIP_EDU_SYSTEM_NAME,DATA_NAME--,AREA
,ACTIVE
ORDER BY UNIVERSITY_ID, YEAR", "");
            base.DetailSql = string.Format(@"SELECT
YEAR,UNIVERSITY_ID,UKIND,UTYPE,DEP_DET_TYPE,FILTER1,
UNIVERSITY_KIND AS D_1_COUNT,
UNIVERSITY_TYPE AS D_2_COUNT,
UNIVERSITY_NAME AS D_3_COUNT,
HEIP_EDU_SYSTEM_NAME AS D_4_COUNT,
DATA_NAME AS D_5_COUNT,
AREA AS D_6_COUNT,
SUM(ISNULL(Male_Count,0)) AS D_7_COUNT,
SUM(ISNULL(Female_Count,0)) AS D_8_COUNT,
SUM(ISNULL(Male_Count,0)+ISNULL(Female_Count,0)) AS D_9_COUNT,ACTIVE
FROM
(
	SELECT
	RM.YEAR,
	U.UNIVERSITY_ID, U.UNIVERSITY_KIND AS UKIND
	, CASE U.UNIVERSITY_TYPE WHEN 'Rel' THEN 'Reg' ELSE U.UNIVERSITY_TYPE END AS UTYPE
	,HES.HEIP_EDU_SYSTEM AS DEP_DET_TYPE,S17.COUNTY_ID AS FILTER1,
	SL.DATA_NAME AS UNIVERSITY_KIND	
	, CASE SL1.DATA_NAME WHEN '宗教研修學院' THEN '一般大學' ELSE SL1.DATA_NAME END AS UNIVERSITY_TYPE
	, U.UNIVERSITY_NAME
	,HES.HEIP_EDU_SYSTEM_NAME
	,CASE WHEN S17.GENDER = 'Male' THEN SUM(S17.COUNT) END AS Male_Count
	, CASE WHEN S17.GENDER = 'Female' THEN SUM(S17.COUNT) END AS Female_Count
	,SL2.DATA_NAME
	,S17.AREA
	,S17.ACTIVE
	FROM SYS_RPT_STUDENT17 AS S17 
	INNER JOIN SYS_RPT_MST AS RM ON RM.RPT_MST_KEY = S17.RPT_MST_KEY
	INNER JOIN dbo.SYS_B_UNIVERSITY AS U ON S17.UNIVERSITY_KEY = U.UNIVERSITY_KEY 
	INNER JOIN dbo.SSYS_COMBOBOX_LIST AS SL ON UPPER(U.UNIVERSITY_KIND) = SL.DATA_ID AND SL.DATA_TYPE = 'BUILD_TYPE' 
	INNER JOIN dbo.SSYS_COMBOBOX_LIST AS SL1 ON U.UNIVERSITY_TYPE = SL1.DATA_ID AND SL1.DATA_TYPE = 'UNIVERSITY_TYPE'
	INNER JOIN dbo.SYS_SYSTEM_DET AS SD ON S17.DEP_DET_ID = SD.SYSTEM_DET_KEY
	INNER JOIN dbo.SYS_HEIP_EDU_SYSTEM HES ON SD.SCHOOL_SYSTEM=HES.BASIC_EDU_SYSTEM
	INNER JOIN dbo.SSYS_COMBOBOX_LIST AS SL2 ON S17.COUNTY_ID = SL2.DATA_ID AND SL2.DATA_TYPE = 'CITY'
	WHERE U.ACTIVE = 'Y' and sd.SCHOOL_SYSTEM not in ('TNB1', 'TNB4') and HES.LEVEL in ('B1','B')
	GROUP BY
	S17.ACTIVE,RM.YEAR,
	U.UNIVERSITY_ID, U.UNIVERSITY_KIND, U.UNIVERSITY_TYPE, SL.DATA_NAME, SL1.DATA_NAME, U.UNIVERSITY_NAME,HES.HEIP_EDU_SYSTEM,HES.HEIP_EDU_SYSTEM_NAME,GENDER
	,S17.COUNTY_ID,SL2.DATA_NAME,S17.AREA
) A
WHERE UTYPE NOT IN ('Air') AND DEP_DET_TYPE NOT LIKE '%T%'
GROUP BY
YEAR,UNIVERSITY_ID,UKIND,UTYPE,DEP_DET_TYPE,FILTER1,UNIVERSITY_KIND,UNIVERSITY_TYPE,UNIVERSITY_NAME,HEIP_EDU_SYSTEM_NAME,DATA_NAME,AREA,ACTIVE
ORDER BY UNIVERSITY_ID, YEAR", "");
            base.Formtype = Type;
            base.SumResultHeader = string.Empty;
            base.DataBind();
        }
        public override void BeginCreateSumResult(ref DataTable dt)
        {
            dt = (from row in base.FilterDataTable.AsEnumerable()
                  group row by
                  new
                  {
                      YEAR = row.Field<int>("YEAR")
                  } into g
                  orderby g.Key.YEAR
                  select new
                  {
                      YEAR = g.Key.YEAR.ToString(),
                      D_1_COUNT = string.Empty,
                      D_7_COUNT = g.Sum(x => double.Parse(x["D_7_COUNT"].ToString())),
                      D_8_COUNT = g.Sum(x => double.Parse(x["D_8_COUNT"].ToString())),
                      D_9_COUNT = g.Sum(x => double.Parse(x["D_9_COUNT"].ToString()))
                  }).AsDataTable();
            base.BeginCreateSumResult(ref dt);
        }

        public IQueryable<Table> PagerResult()
        {
            throw new NotImplementedException();
        }
    }

    public class Student22_1 : Statisticalform, FormField
    {
        public Student22_1(FormType Type)
            : base()
        {
            base.Table = "Student22_1";
            base.SumHeaderColumns = 19;
            base.DetailHeaderColumns = 23;
            base.SumSql = string.Format(@"SELECT 
YEAR,UNIVERSITY_ID,UKIND,UTYPE,D_1_COUNT,D_2_COUNT,D_3_COUNT
,SUM(ISNULL(D_7_COUNT,0)) AS D_7_COUNT
,SUM(ISNULL(D_8_COUNT,0)) AS D_8_COUNT
,SUM(ISNULL(D_9_COUNT,0)) AS D_9_COUNT
,SUM(ISNULL(D_10_COUNT,0)) AS D_10_COUNT
,SUM(ISNULL(D_11_COUNT,0)) AS D_11_COUNT
,SUM(ISNULL(D_12_COUNT,0)) AS D_12_COUNT
,SUM(ISNULL(D_13_COUNT,0)) AS D_13_COUNT
,SUM(ISNULL(D_14_COUNT,0)) AS D_14_COUNT
,SUM(ISNULL(D_15_COUNT,0)) AS D_15_COUNT
,SUM(ISNULL(D_16_COUNT,0)) AS D_16_COUNT
,SUM(ISNULL(D_17_COUNT,0)) AS D_17_COUNT
,SUM(ISNULL(D_18_COUNT,0)) AS D_18_COUNT
,SUM(ISNULL(D_19_COUNT,0)) AS D_19_COUNT
,SUM(ISNULL(D_20_COUNT,0))+SUM(ISNULL(D_21_COUNT,0)) AS D_20_COUNT
,SUM(ISNULL(D_20_1_COUNT,0)) AS D_21_COUNT
,ACTIVE
FROM
(
	SELECT
	RM.YEAR, U.UNIVERSITY_ID, U.UNIVERSITY_KIND AS UKIND
	, CASE U.UNIVERSITY_TYPE WHEN 'Rel' THEN 'Reg' ELSE U.UNIVERSITY_TYPE END AS UTYPE
	, SL.DATA_NAME AS D_1_COUNT	
	, CASE SL1.DATA_NAME WHEN '宗教研修學院' THEN '一般大學' ELSE SL1.DATA_NAME END AS D_2_COUNT
	, U.UNIVERSITY_NAME AS D_3_COUNT
	,CASE WHEN S18.GET_JOB = 'Y' AND S18.KIND='A' THEN SUM(S18.COUNT) END AS D_7_COUNT
	,CASE WHEN S18.GET_JOB = 'Y' AND S18.KIND = 'B' and S18.JOB_TYPE = 'Full' THEN SUM(S18.COUNT) END AS D_8_COUNT
	,CASE WHEN S18.GET_JOB = 'Y' AND S18.KIND = 'B' and S18.JOB_TYPE = 'Part' THEN SUM(S18.COUNT) END AS D_9_COUNT
	,CASE WHEN S18.GET_JOB = 'Y' AND S18.KIND = 'C' and S18.JOB_TYPE = 'Full' THEN SUM(S18.COUNT) END AS D_10_COUNT
	,CASE WHEN S18.GET_JOB = 'Y' AND S18.KIND = 'C' and S18.JOB_TYPE = 'Part' THEN SUM(S18.COUNT) END AS D_11_COUNT
	,CASE WHEN S18.GET_JOB = 'Y' AND S18.KIND = 'D' and S18.JOB_TYPE = 'Full' THEN SUM(S18.COUNT) END AS D_12_COUNT
	,CASE WHEN S18.GET_JOB = 'Y' AND S18.KIND = 'D' and S18.JOB_TYPE = 'Part' THEN SUM(S18.COUNT) END AS D_13_COUNT
	,CASE WHEN S18.GET_JOB = 'Y' AND S18.KIND = 'E' and S18.JOB_TYPE = 'Full' THEN SUM(S18.COUNT) END AS D_14_COUNT
	,CASE WHEN S18.GET_JOB = 'Y' AND S18.KIND = 'E' and S18.JOB_TYPE = 'Part' THEN SUM(S18.COUNT) END AS D_15_COUNT
	,CASE WHEN S18.GET_JOB = 'Y' AND S18.KIND = 'F' and S18.JOB_TYPE = 'Full' THEN SUM(S18.COUNT) END AS D_16_COUNT
	,CASE WHEN S18.GET_JOB = 'Y' AND S18.KIND = 'F' and S18.JOB_TYPE = 'Part' THEN SUM(S18.COUNT) END AS D_17_COUNT
	,CASE WHEN S18.GET_JOB = 'Y' AND S18.KIND = 'G' and S18.JOB_TYPE = 'Full' THEN SUM(S18.COUNT) END AS D_18_COUNT
	,CASE WHEN S18.GET_JOB = 'Y' AND S18.KIND = 'G' and S18.JOB_TYPE = 'Part' THEN SUM(S18.COUNT) END AS D_19_COUNT
	,CASE WHEN S18.GET_JOB = 'N' AND S18.KIND='H' THEN SUM(S18.COUNT) END AS D_20_COUNT
	,CASE WHEN S18.GET_JOB = 'N' AND S18.KIND='I' THEN SUM(S18.COUNT) END AS D_20_1_COUNT
	,CASE WHEN S18.GET_JOB = 'N' AND S18.KIND='J' THEN SUM(S18.COUNT) END AS D_21_COUNT
	,S18.ACTIVE
	FROM SYS_RPT_STUDENT18 S18
	JOIN dbo.SYS_RPT_MST AS RM ON RM.RPT_MST_KEY = S18.RPT_MST_KEY 
	JOIN dbo.SYS_B_UNIVERSITY AS U ON S18.UNIVERSITY_KEY = U.UNIVERSITY_KEY 
	JOIN dbo.SSYS_COMBOBOX_LIST AS SL ON UPPER(U.UNIVERSITY_KIND) = SL.DATA_ID AND SL.DATA_TYPE = 'BUILD_TYPE' 
	JOIN dbo.SSYS_COMBOBOX_LIST AS SL1 ON U.UNIVERSITY_TYPE = SL1.DATA_ID AND SL1.DATA_TYPE = 'UNIVERSITY_TYPE'
	JOIN dbo.SSYS_COMBOBOX_LIST AS SL2 ON S18.JOB_TYPE = SL2.DATA_ID AND SL2.DATA_TYPE='JOB_TYPE'
	JOIN (
	select distinct DISCIPLINE_ID ,DISCIPLINE_NAME
	  from SYS_DEP_CODE
	) DI ON DI.DISCIPLINE_NAME = S18.DISCIPLINE_NAME
	WHERE U.UNIVERSITY_TYPE NOT IN ('AIR') AND U.ACTIVE = 'Y' AND G_TYPE = 'FullYear'
	GROUP BY
	RM.YEAR, U.UNIVERSITY_ID, U.UNIVERSITY_KIND, U.UNIVERSITY_TYPE
	, SL.DATA_NAME, SL1.DATA_NAME, U.UNIVERSITY_NAME,SL2.DATA_NAME,S18.KIND,S18.ACTIVE,S18.GET_JOB,S18.JOB_TYPE
)A
WHERE UTYPE NOT IN ('AIR')
GROUP BY
YEAR,UNIVERSITY_ID,UKIND,UTYPE,D_1_COUNT,D_2_COUNT,D_3_COUNT,D_7_COUNT,ACTIVE
ORDER BY YEAR,UNIVERSITY_ID", "");
            base.DetailSql = string.Format(@"SELECT
YEAR,UNIVERSITY_ID,UKIND,UTYPE
,CASE WHEN D_4_COUNT = '工程及工程業學門' THEN '52' WHEN D_4_COUNT = '物理、化學及地球科學學門' THEN '44' ELSE FILTER1 END FILTER1
,D_1_COUNT,D_2_COUNT,D_3_COUNT,D_4_COUNT,D_5_COUNT,DEPARTMENT_ID,D_6_COUNT
,SUM(ISNULL(D_7_COUNT,0)) AS D_7_COUNT
,SUM(ISNULL(D_8_COUNT,0)) AS D_8_COUNT
,SUM(ISNULL(D_9_COUNT,0)) AS D_9_COUNT
,SUM(ISNULL(D_10_COUNT,0)) AS D_10_COUNT
,SUM(ISNULL(D_11_COUNT,0)) AS D_11_COUNT
,SUM(ISNULL(D_12_COUNT,0)) AS D_12_COUNT
,SUM(ISNULL(D_13_COUNT,0)) AS D_13_COUNT
,SUM(ISNULL(D_14_COUNT,0)) AS D_14_COUNT
,SUM(ISNULL(D_15_COUNT,0)) AS D_15_COUNT
,SUM(ISNULL(D_16_COUNT,0)) AS D_16_COUNT
,SUM(ISNULL(D_17_COUNT,0)) AS D_17_COUNT
,SUM(ISNULL(D_18_COUNT,0)) AS D_18_COUNT
,SUM(ISNULL(D_19_COUNT,0)) AS D_19_COUNT
,SUM(ISNULL(D_20_COUNT,0))+SUM(ISNULL(D_21_COUNT,0)) AS D_20_COUNT
,SUM(ISNULL(D_20_1_COUNT,0)) AS D_21_COUNT
,ACTIVE
from
(
	SELECT
	RM.YEAR, U.UNIVERSITY_ID, U.UNIVERSITY_KIND AS UKIND
	, CASE U.UNIVERSITY_TYPE WHEN 'Rel' THEN 'Reg' ELSE U.UNIVERSITY_TYPE END AS UTYPE
	, DI.DISCIPLINE_ID AS FILTER1
	, SL.DATA_NAME AS D_1_COUNT	
	, CASE SL1.DATA_NAME WHEN '宗教研修學院' THEN '一般大學' ELSE SL1.DATA_NAME END AS D_2_COUNT
	, U.UNIVERSITY_NAME AS D_3_COUNT
	,S18.DISCIPLINE_NAME AS D_4_COUNT
	,COLLEGE_NAME AS D_5_COUNT
	,DEPARTMENT_ID
	,S18.DEPARTMENT_NAME AS D_6_COUNT
	,CASE WHEN S18.GET_JOB = 'Y' AND S18.KIND='A' THEN SUM(S18.COUNT) END AS D_7_COUNT
	,CASE WHEN S18.GET_JOB = 'Y' AND S18.KIND = 'B' and S18.JOB_TYPE = 'Full' THEN SUM(S18.COUNT) END AS D_8_COUNT
	,CASE WHEN S18.GET_JOB = 'Y' AND S18.KIND = 'B' and S18.JOB_TYPE = 'Part' THEN SUM(S18.COUNT) END AS D_9_COUNT
	,CASE WHEN S18.GET_JOB = 'Y' AND S18.KIND = 'C' and S18.JOB_TYPE = 'Full' THEN SUM(S18.COUNT) END AS D_10_COUNT
	,CASE WHEN S18.GET_JOB = 'Y' AND S18.KIND = 'C' and S18.JOB_TYPE = 'Part' THEN SUM(S18.COUNT) END AS D_11_COUNT
	,CASE WHEN S18.GET_JOB = 'Y' AND S18.KIND = 'D' and S18.JOB_TYPE = 'Full' THEN SUM(S18.COUNT) END AS D_12_COUNT
	,CASE WHEN S18.GET_JOB = 'Y' AND S18.KIND = 'D' and S18.JOB_TYPE = 'Part' THEN SUM(S18.COUNT) END AS D_13_COUNT
	,CASE WHEN S18.GET_JOB = 'Y' AND S18.KIND = 'E' and S18.JOB_TYPE = 'Full' THEN SUM(S18.COUNT) END AS D_14_COUNT
	,CASE WHEN S18.GET_JOB = 'Y' AND S18.KIND = 'E' and S18.JOB_TYPE = 'Part' THEN SUM(S18.COUNT) END AS D_15_COUNT
	,CASE WHEN S18.GET_JOB = 'Y' AND S18.KIND = 'F' and S18.JOB_TYPE = 'Full' THEN SUM(S18.COUNT) END AS D_16_COUNT
	,CASE WHEN S18.GET_JOB = 'Y' AND S18.KIND = 'F' and S18.JOB_TYPE = 'Part' THEN SUM(S18.COUNT) END AS D_17_COUNT
	,CASE WHEN S18.GET_JOB = 'Y' AND S18.KIND = 'G' and S18.JOB_TYPE = 'Full' THEN SUM(S18.COUNT) END AS D_18_COUNT
	,CASE WHEN S18.GET_JOB = 'Y' AND S18.KIND = 'G' and S18.JOB_TYPE = 'Part' THEN SUM(S18.COUNT) END AS D_19_COUNT
	,CASE WHEN S18.GET_JOB = 'N' AND S18.KIND='H' THEN SUM(S18.COUNT) END AS D_20_COUNT
	,CASE WHEN S18.GET_JOB = 'N' AND S18.KIND='I' THEN SUM(S18.COUNT) END AS D_20_1_COUNT
	,CASE WHEN S18.GET_JOB = 'N' AND S18.KIND='J' THEN SUM(S18.COUNT) END AS D_21_COUNT
	,S18.ACTIVE
	FROM SYS_RPT_STUDENT18 S18
	JOIN dbo.SYS_RPT_MST AS RM ON RM.RPT_MST_KEY = S18.RPT_MST_KEY 
	JOIN dbo.SYS_B_UNIVERSITY AS U ON S18.UNIVERSITY_KEY = U.UNIVERSITY_KEY 
	JOIN dbo.SSYS_COMBOBOX_LIST AS SL ON UPPER(U.UNIVERSITY_KIND) = SL.DATA_ID AND SL.DATA_TYPE = 'BUILD_TYPE' 
	JOIN dbo.SSYS_COMBOBOX_LIST AS SL1 ON U.UNIVERSITY_TYPE = SL1.DATA_ID AND SL1.DATA_TYPE = 'UNIVERSITY_TYPE'
	JOIN dbo.SSYS_COMBOBOX_LIST AS SL3 ON S18.KIND = SL3.DATA_ID AND SL3.DATA_TYPE='STUDENT18'
	LEFT JOIN (
	select distinct DISCIPLINE_ID ,DISCIPLINE_NAME
	  from SYS_DEP_CODE
	) DI ON DI.DISCIPLINE_NAME = S18.DISCIPLINE_NAME
	WHERE U.UNIVERSITY_TYPE NOT IN ('AIR') AND U.ACTIVE = 'Y' AND G_TYPE = 'FullYear'
	GROUP BY
	RM.YEAR, RM.SEMESTER, U.UNIVERSITY_ID, U.UNIVERSITY_KIND, U.UNIVERSITY_TYPE, DI.DISCIPLINE_ID 
	,DEPARTMENT_ID
	, SL.DATA_NAME, SL1.DATA_NAME, U.UNIVERSITY_NAME,S18.DISCIPLINE_NAME,COLLEGE_NAME,S18.DEPARTMENT_NAME,S18.ACTIVE
	,S18.GET_JOB,S18.KIND,S18.JOB_TYPE
)A
WHERE UTYPE NOT IN ('AIR') and active = 'n'
GROUP BY 
YEAR,UNIVERSITY_ID,UKIND,UTYPE,FILTER1
,DEPARTMENT_ID,D_1_COUNT,D_2_COUNT,D_3_COUNT,D_4_COUNT,D_5_COUNT,D_6_COUNT,D_7_COUNT,ACTIVE
ORDER BY YEAR,UNIVERSITY_ID,DEPARTMENT_ID", "");            
            base.Formtype = Type;
            base.SumResultHeader = string.Empty;
            base.DataBind();
        }
        public override void BeginCreateSumResult(ref DataTable dt)
        {
            dt = (from row in base.FilterDataTable.AsEnumerable()
                  group row by
                  new
                  {
                      YEAR = row.Field<int>("YEAR")
                  } into g
                  orderby g.Key.YEAR
                  select new
                  {
                      YEAR = g.Key.YEAR.ToString(),
                      D_1_COUNT = string.Empty
                      ,
                      D_7_COUNT = g.Sum(x => double.Parse(x["D_7_COUNT"].ToString()))
                      ,
                      D_8_COUNT = g.Sum(x => double.Parse(x["D_8_COUNT"].ToString()))
                      ,
                      D_9_COUNT = g.Sum(x => double.Parse(x["D_9_COUNT"].ToString()))
                      ,
                      D_10_COUNT = g.Sum(x => double.Parse(x["D_10_COUNT"].ToString()))
                      ,
                      D_11_COUNT = g.Sum(x => double.Parse(x["D_11_COUNT"].ToString()))
                      ,
                      D_12_COUNT = g.Sum(x => double.Parse(x["D_12_COUNT"].ToString()))
                      ,
                      D_13_COUNT = g.Sum(x => double.Parse(x["D_13_COUNT"].ToString()))
                      ,
                      D_14_COUNT = g.Sum(x => double.Parse(x["D_14_COUNT"].ToString())),
                      D_15_COUNT = g.Sum(x => double.Parse(x["D_15_COUNT"].ToString())),
                      D_16_COUNT = g.Sum(x => double.Parse(x["D_16_COUNT"].ToString())),
                      D_17_COUNT = g.Sum(x => double.Parse(x["D_17_COUNT"].ToString())),
                      D_18_COUNT = g.Sum(x => double.Parse(x["D_18_COUNT"].ToString())),
                      D_19_COUNT = g.Sum(x => double.Parse(x["D_19_COUNT"].ToString())),
                      D_20_COUNT = g.Sum(x => double.Parse(x["D_20_COUNT"].ToString())),
                      D_21_COUNT = g.Sum(x => double.Parse(x["D_21_COUNT"].ToString()))
                  }).AsDataTable();
            base.BeginCreateSumResult(ref dt);
        }

        public IQueryable<Table> PagerResult()
        {
            throw new NotImplementedException();
        }
    }

    public class Student22_2 : Statisticalform, FormField
    {
        public Student22_2(FormType Type)
            : base()
        {
            base.Table = "Student22_2";
            base.SumHeaderColumns = 8;
            base.DetailHeaderColumns = 11;
            base.SumSql = string.Format(@"SELECT 
YEAR,SEMESTER,UNIVERSITY_ID,UKIND,UTYPE
--,FILTER1
,UNIVERSITY_KIND AS D_1_COUNT
,UNIVERSITY_TYPE AS D_2_COUNT
,UNIVERSITY_NAME AS D_3_COUNT
--,DISCIPLINE_NAME AS D_4_COUNT
--,COLLEGE_NAME AS D_5_COUNT
--,DEPARTMENT_NAME AS D_6_COUNT
,SUM(ISNULL(D_7_COUNT, 0)) AS D_7_COUNT
,SUM(ISNULL(D_8_COUNT, 0)) AS D_8_COUNT
,SUM(ISNULL(D_9_COUNT, 0)) AS D_9_COUNT
,SUM(ISNULL(D_10_COUNT, 0)) AS D_10_COUNT
,ACTIVE
FROM
(
	SELECT
	RM.YEAR, RM.SEMESTER, U.UNIVERSITY_ID, U.UNIVERSITY_KIND AS UKIND
	, CASE U.UNIVERSITY_TYPE WHEN 'Rel' THEN 'Reg' ELSE U.UNIVERSITY_TYPE END AS UTYPE
	--,DI.DISCIPLINE_ID AS FILTER1
	,SL.DATA_NAME AS UNIVERSITY_KIND	
	, CASE SL1.DATA_NAME WHEN '宗教研修學院' THEN '一般大學' ELSE SL1.DATA_NAME END AS UNIVERSITY_TYPE
	,U.UNIVERSITY_NAME
	--,S18.DISCIPLINE_NAME
	--,COLLEGE_NAME
	--,S18.DEPARTMENT_NAME
	,CASE WHEN S18.GET_JOB = 'Y' AND S18.KIND='A' THEN SUM(S18.COUNT) END AS D_7_COUNT
	,CASE WHEN S18.GET_JOB = 'N' AND S18.KIND='H' THEN SUM(S18.COUNT) END AS D_8_COUNT
	,CASE WHEN S18.GET_JOB = 'N' AND S18.KIND='I' THEN SUM(S18.COUNT) END AS D_9_COUNT
	,CASE WHEN S18.GET_JOB = 'N' AND S18.KIND='J' THEN SUM(S18.COUNT) END AS D_10_COUNT
	,S18.ACTIVE
	FROM SYS_RPT_STUDENT18 S18
	JOIN dbo.SYS_RPT_MST AS RM ON RM.RPT_MST_KEY = S18.RPT_MST_KEY 
	JOIN dbo.SYS_B_UNIVERSITY AS U ON S18.UNIVERSITY_KEY = U.UNIVERSITY_KEY 
	JOIN dbo.SSYS_COMBOBOX_LIST AS SL ON UPPER(U.UNIVERSITY_KIND) = SL.DATA_ID AND SL.DATA_TYPE = 'BUILD_TYPE' 
	JOIN dbo.SSYS_COMBOBOX_LIST AS SL1 ON U.UNIVERSITY_TYPE = SL1.DATA_ID AND SL1.DATA_TYPE = 'UNIVERSITY_TYPE'
	JOIN (
	select distinct DISCIPLINE_ID ,DISCIPLINE_NAME
	from SYS_DEP_CODE
	) DI ON DI.DISCIPLINE_NAME = S18.DISCIPLINE_NAME
	WHERE U.ACTIVE = 'Y' AND G_TYPE = 'FullYear'
	GROUP BY
	RM.YEAR, RM.SEMESTER, U.UNIVERSITY_ID, U.UNIVERSITY_KIND, U.UNIVERSITY_TYPE, DI.DISCIPLINE_ID
	, SL.DATA_NAME, SL1.DATA_NAME, U.UNIVERSITY_NAME,S18.DISCIPLINE_NAME,COLLEGE_NAME,S18.DEPARTMENT_NAME
	,S18.GET_JOB, S18.KIND, S18.JOB_TYPE,S18.ACTIVE
) A
WHERE UTYPE NOT IN ('AIR') AND (D_7_COUNT <> 0 OR D_8_COUNT <> 0 OR D_9_COUNT <> 0 OR D_10_COUNT <> 0)
GROUP BY
YEAR,SEMESTER,UNIVERSITY_ID,UKIND,UTYPE
--,FILTER1
,UNIVERSITY_KIND,UNIVERSITY_TYPE,UNIVERSITY_NAME
--,DISCIPLINE_NAME,COLLEGE_NAME,DEPARTMENT_NAME
,ACTIVE
ORDER BY YEAR,UNIVERSITY_ID--,FILTER1", "");
            base.DetailSql = string.Format(@"SELECT 
YEAR,SEMESTER,UNIVERSITY_ID,UKIND,UTYPE,FILTER1
,UNIVERSITY_KIND AS D_1_COUNT
,UNIVERSITY_TYPE AS D_2_COUNT
,UNIVERSITY_NAME AS D_3_COUNT
,DISCIPLINE_NAME AS D_4_COUNT
,COLLEGE_NAME AS D_5_COUNT
,DEPARTMENT_NAME AS D_6_COUNT
,SUM(ISNULL(D_7_COUNT, 0)) AS D_7_COUNT
,SUM(ISNULL(D_8_COUNT, 0)) AS D_8_COUNT
,SUM(ISNULL(D_9_COUNT, 0)) AS D_9_COUNT
,SUM(ISNULL(D_10_COUNT, 0)) AS D_10_COUNT
,ACTIVE
FROM
(
	SELECT
	RM.YEAR, RM.SEMESTER, U.UNIVERSITY_ID, U.UNIVERSITY_KIND AS UKIND
	, CASE U.UNIVERSITY_TYPE WHEN 'Rel' THEN 'Reg' ELSE U.UNIVERSITY_TYPE END AS UTYPE
	, DI.DISCIPLINE_ID AS FILTER1
	,SL.DATA_NAME AS UNIVERSITY_KIND
	, CASE SL1.DATA_NAME WHEN '宗教研修學院' THEN '一般大學' ELSE SL1.DATA_NAME END AS UNIVERSITY_TYPE
	,U.UNIVERSITY_NAME
	,S18.DISCIPLINE_NAME
	,COLLEGE_NAME
	,S18.DEPARTMENT_NAME
	,CASE WHEN S18.GET_JOB = 'Y' AND S18.KIND='A' THEN SUM(S18.COUNT) END AS D_7_COUNT
	,CASE WHEN S18.GET_JOB = 'N' AND S18.KIND='H' THEN SUM(S18.COUNT) END AS D_8_COUNT
	,CASE WHEN S18.GET_JOB = 'N' AND S18.KIND='I' THEN SUM(S18.COUNT) END AS D_9_COUNT
	,CASE WHEN S18.GET_JOB = 'N' AND S18.KIND='J' THEN SUM(S18.COUNT) END AS D_10_COUNT
	,S18.ACTIVE
	FROM SYS_RPT_STUDENT18 S18
	JOIN dbo.SYS_RPT_MST AS RM ON RM.RPT_MST_KEY = S18.RPT_MST_KEY 
	JOIN dbo.SYS_B_UNIVERSITY AS U ON S18.UNIVERSITY_KEY = U.UNIVERSITY_KEY 
	JOIN dbo.SSYS_COMBOBOX_LIST AS SL ON UPPER(U.UNIVERSITY_KIND) = SL.DATA_ID AND SL.DATA_TYPE = 'BUILD_TYPE' 
	JOIN dbo.SSYS_COMBOBOX_LIST AS SL1 ON U.UNIVERSITY_TYPE = SL1.DATA_ID AND SL1.DATA_TYPE = 'UNIVERSITY_TYPE'
	JOIN (
	select distinct DISCIPLINE_ID ,DISCIPLINE_NAME
	  from SYS_DEP_CODE
	) DI ON DI.DISCIPLINE_NAME = S18.DISCIPLINE_NAME
	WHERE U.ACTIVE = 'Y' AND G_TYPE = 'FullYear'
	GROUP BY
	RM.YEAR, RM.SEMESTER, U.UNIVERSITY_ID, U.UNIVERSITY_KIND, U.UNIVERSITY_TYPE, DI.DISCIPLINE_ID
	, SL.DATA_NAME, SL1.DATA_NAME, U.UNIVERSITY_NAME,S18.DISCIPLINE_NAME,COLLEGE_NAME,S18.DEPARTMENT_NAME
	,S18.GET_JOB, S18.KIND, S18.JOB_TYPE,S18.ACTIVE
) A
WHERE UTYPE NOT IN ('AIR') AND (D_7_COUNT <> 0 OR D_8_COUNT <> 0 OR D_9_COUNT <> 0 OR D_10_COUNT <> 0)
GROUP BY
YEAR,SEMESTER,UNIVERSITY_ID,UKIND,UTYPE,FILTER1,
UNIVERSITY_KIND,UNIVERSITY_TYPE,UNIVERSITY_NAME,DISCIPLINE_NAME,COLLEGE_NAME,DEPARTMENT_NAME,ACTIVE
ORDER BY YEAR,UNIVERSITY_ID,FILTER1", "");
            base.Formtype = Type;
            base.SumResultHeader = string.Empty;
            base.DataBind();
        }
        public override void BeginCreateSumResult(ref DataTable dt)
        {
            dt = (from row in base.FilterDataTable.AsEnumerable()
                  group row by
                  new
                  {
                      YEAR = row.Field<int>("YEAR")
                  } into g
                  orderby g.Key.YEAR
                  select new
                  {
                      YEAR = g.Key.YEAR.ToString(),
                      D_1_COUNT = string.Empty,
                      D_7_COUNT = g.Sum(x => double.Parse(x["D_7_COUNT"].ToString())),
                      D_8_COUNT = g.Sum(x => double.Parse(x["D_8_COUNT"].ToString())),
                      D_9_COUNT = g.Sum(x => double.Parse(x["D_9_COUNT"].ToString())),
                      D_10_COUNT = g.Sum(x => double.Parse(x["D_10_COUNT"].ToString()))
                  }).AsDataTable();
            base.BeginCreateSumResult(ref dt);
        }

        public IQueryable<Table> PagerResult()
        {
            throw new NotImplementedException();
        }
    }
    //學生類50.學校「應屆博士畢業生」之工作情形調查表(10月)
    public class 學校應屆博士畢業生之工作情形調查表 : Statisticalform, FormField
    {
        public 學校應屆博士畢業生之工作情形調查表(FormType Type)
            : base()
        {
            base.Table = "學校應屆博士畢業生之工作情形調查表";
            base.SumHeaderColumns = 24;
            base.DetailHeaderColumns = 28;
            base.SumSql = string.Format(@"SELECT
YEAR, UNIVERSITY_ID, UKIND, UTYPE
,UNIVERSITY_KIND AS D_1_COUNT, UNIVERSITY_TYPE AS D_2_COUNT, UNIVERSITY_NAME AS D_3_COUNT
,SUM(ISNULL(D_8_COUNT,0)) AS D_8_COUNT
,SUM(ISNULL(D_9_COUNT,0)) AS D_9_COUNT
,SUM(ISNULL(D_10_COUNT,0)) AS D_10_COUNT
,SUM(ISNULL(D_11_COUNT,0)) AS D_11_COUNT
,SUM(ISNULL(D_12_COUNT,0)) AS D_12_COUNT
,SUM(ISNULL(D_13_COUNT,0)) AS D_13_COUNT
,SUM(ISNULL(D_14_COUNT,0)) AS D_14_COUNT
,SUM(ISNULL(D_15_COUNT,0)) AS D_15_COUNT
,SUM(ISNULL(D_16_COUNT,0)) AS D_16_COUNT
,SUM(ISNULL(D_17_COUNT,0)) AS D_17_COUNT
,SUM(ISNULL(D_18_COUNT,0)) AS D_18_COUNT
,SUM(ISNULL(D_19_COUNT,0)) AS D_19_COUNT
,SUM(ISNULL(D_20_COUNT,0)) AS D_20_COUNT
,SUM(ISNULL(D_9_COUNT,0))+SUM(ISNULL(D_11_COUNT,0))+SUM(ISNULL(D_13_COUNT,0))+SUM(ISNULL(D_15_COUNT,0))+SUM(ISNULL(D_17_COUNT,0))+SUM(ISNULL(D_19_COUNT,0)) AS D_21_COUNT
,SUM(ISNULL(D_10_COUNT,0))+SUM(ISNULL(D_12_COUNT,0))+SUM(ISNULL(D_14_COUNT,0))+SUM(ISNULL(D_16_COUNT,0))+SUM(ISNULL(D_18_COUNT,0))+SUM(ISNULL(D_20_COUNT,0)) AS D_22_COUNT
,SUM(ISNULL(D_21_COUNT,0)) AS D_23_COUNT
,SUM(ISNULL(D_22_COUNT,0)) AS D_24_COUNT
,SUM(ISNULL(D_23_COUNT,0)) AS D_25_COUNT
,SUM(ISNULL(D_8_COUNT,0))+SUM(ISNULL(D_9_COUNT,0))+SUM(ISNULL(D_10_COUNT,0))+SUM(ISNULL(D_11_COUNT,0))+SUM(ISNULL(D_12_COUNT,0))+SUM(ISNULL(D_13_COUNT,0))+SUM(ISNULL(D_14_COUNT,0))+SUM(ISNULL(D_15_COUNT,0))+SUM(ISNULL(D_16_COUNT,0))+SUM(ISNULL(D_17_COUNT,0))+SUM(ISNULL(D_18_COUNT,0))+SUM(ISNULL(D_19_COUNT,0))+SUM(ISNULL(D_20_COUNT,0))+SUM(ISNULL(D_21_COUNT,0))+SUM(ISNULL(D_22_COUNT,0))+SUM(ISNULL(D_23_COUNT,0)) AS D_26_COUNT
,ACTIVE
FROM
(
	SELECT
	RM.YEAR, U.UNIVERSITY_ID, U.UNIVERSITY_KIND AS UKIND
	, CASE U.UNIVERSITY_TYPE WHEN 'Rel' THEN 'Reg' ELSE U.UNIVERSITY_TYPE END AS UTYPE
	,SUBSTRING(S18.DEPARTMENT_ID, 1, 4) AS CLASS_ID
	,SL.DATA_NAME AS UNIVERSITY_KIND	
	, CASE SL1.DATA_NAME WHEN '宗教研修學院' THEN '一般大學' ELSE SL1.DATA_NAME END AS UNIVERSITY_TYPE
	, U.UNIVERSITY_NAME 
	,S18.DISCIPLINE_NAME
	,S18.COLLEGE_NAME
	,S18.DEPARTMENT_ID
	,S18.DEPARTMENT_NAME
	,AVG_G_YEAR

	,CASE WHEN KIND = 'A' AND JOB_TYPE = 'N' THEN SUM(COUNT) END AS D_8_COUNT
	,CASE WHEN KIND = 'B' AND JOB_TYPE = 'Full' THEN SUM(COUNT) END AS D_9_COUNT
	,CASE WHEN KIND = 'B' AND JOB_TYPE = 'Part' THEN SUM(COUNT) END AS D_10_COUNT
	,CASE WHEN KIND = 'C' AND JOB_TYPE = 'Full' THEN SUM(COUNT) END AS D_11_COUNT
	,CASE WHEN KIND = 'C' AND JOB_TYPE = 'Part' THEN SUM(COUNT) END AS D_12_COUNT
	,CASE WHEN KIND = 'D' AND JOB_TYPE = 'Full' THEN SUM(COUNT) END AS D_13_COUNT
	,CASE WHEN KIND = 'D' AND JOB_TYPE = 'Part' THEN SUM(COUNT) END AS D_14_COUNT
	,CASE WHEN KIND = 'E' AND JOB_TYPE = 'Full' THEN SUM(COUNT) END AS D_15_COUNT
	,CASE WHEN KIND = 'E' AND JOB_TYPE = 'Part' THEN SUM(COUNT) END AS D_16_COUNT
	,CASE WHEN KIND = 'F' AND JOB_TYPE = 'Full' THEN SUM(COUNT) END AS D_17_COUNT
	,CASE WHEN KIND = 'F' AND JOB_TYPE = 'Part' THEN SUM(COUNT) END AS D_18_COUNT
	,CASE WHEN KIND = 'G' AND JOB_TYPE = 'Full' THEN SUM(COUNT) END AS D_19_COUNT
	,CASE WHEN KIND = 'G' AND JOB_TYPE = 'Part' THEN SUM(COUNT) END AS D_20_COUNT

	,CASE WHEN KIND = 'H' AND JOB_TYPE = 'N' THEN SUM(COUNT) END AS D_21_COUNT
	,CASE WHEN KIND = 'I' AND JOB_TYPE = 'N' THEN SUM(COUNT) END AS D_22_COUNT
	,CASE WHEN KIND = 'J' AND JOB_TYPE = 'N' THEN SUM(COUNT) END AS D_23_COUNT
	,s18.ACTIVE
	from SYS_RPT_STUDENT18 AS S18
	INNER JOIN dbo.SYS_RPT_MST AS RM ON RM.RPT_MST_KEY = S18.RPT_MST_KEY
	INNER JOIN dbo.SYS_B_UNIVERSITY AS U ON S18.UNIVERSITY_KEY = U.UNIVERSITY_KEY 
	INNER JOIN dbo.SSYS_COMBOBOX_LIST AS SL ON UPPER(U.UNIVERSITY_KIND) = SL.DATA_ID AND SL.DATA_TYPE = 'BUILD_TYPE' 
	INNER JOIN dbo.SSYS_COMBOBOX_LIST AS SL1 ON U.UNIVERSITY_TYPE = SL1.DATA_ID AND SL1.DATA_TYPE = 'UNIVERSITY_TYPE' 
	WHERE U.UNIVERSITY_TYPE NOT IN ('Air') and G_TYPE = 'Fresh'
	GROUP BY
	RM.YEAR, U.UNIVERSITY_ID, U.UNIVERSITY_KIND, U.UNIVERSITY_TYPE
	, S18.DEPARTMENT_ID,SL.DATA_NAME, SL1.DATA_NAME, U.UNIVERSITY_NAME 
	,S18.DISCIPLINE_NAME,S18.COLLEGE_NAME,S18.DEPARTMENT_NAME,AVG_G_YEAR,KIND,JOB_TYPE,s18.ACTIVE
)A
GROUP BY
YEAR, UNIVERSITY_ID, UKIND, UTYPE
,UNIVERSITY_KIND, UNIVERSITY_TYPE, UNIVERSITY_NAME,ACTIVE", "");
            base.DetailSql = string.Format(@"SELECT
YEAR, UNIVERSITY_ID, UKIND, UTYPE, SUBSTRING(CLASS_ID, 1, 2) as FILTER1
,UNIVERSITY_KIND AS D_1_COUNT, UNIVERSITY_TYPE AS D_2_COUNT, UNIVERSITY_NAME AS D_3_COUNT
,A.DISCIPLINE_NAME AS D_4_COUNT, COLLEGE_NAME AS D_5_COUNT, CASE WHEN DEPARTMENT_ID IS NULL THEN '統計處編碼中' ELSE SUBSTRING(DEPARTMENT_ID, 1, 5) END as DEPARTMENT_ID, DEPARTMENT_NAME AS D_6_COUNT
,AVG_G_YEAR AS D_7_COUNT
,SUM(ISNULL(D_8_COUNT,0)) AS D_8_COUNT
,SUM(ISNULL(D_9_COUNT,0)) AS D_9_COUNT
,SUM(ISNULL(D_10_COUNT,0)) AS D_10_COUNT
,SUM(ISNULL(D_11_COUNT,0)) AS D_11_COUNT
,SUM(ISNULL(D_12_COUNT,0)) AS D_12_COUNT
,SUM(ISNULL(D_13_COUNT,0)) AS D_13_COUNT
,SUM(ISNULL(D_14_COUNT,0)) AS D_14_COUNT
,SUM(ISNULL(D_15_COUNT,0)) AS D_15_COUNT
,SUM(ISNULL(D_16_COUNT,0)) AS D_16_COUNT
,SUM(ISNULL(D_17_COUNT,0)) AS D_17_COUNT
,SUM(ISNULL(D_18_COUNT,0)) AS D_18_COUNT
,SUM(ISNULL(D_19_COUNT,0)) AS D_19_COUNT
,SUM(ISNULL(D_20_COUNT,0)) AS D_20_COUNT
,SUM(ISNULL(D_9_COUNT,0))+SUM(ISNULL(D_11_COUNT,0))+SUM(ISNULL(D_13_COUNT,0))+SUM(ISNULL(D_15_COUNT,0))+SUM(ISNULL(D_17_COUNT,0))+SUM(ISNULL(D_19_COUNT,0)) AS D_21_COUNT
,SUM(ISNULL(D_10_COUNT,0))+SUM(ISNULL(D_12_COUNT,0))+SUM(ISNULL(D_14_COUNT,0))+SUM(ISNULL(D_16_COUNT,0))+SUM(ISNULL(D_18_COUNT,0))+SUM(ISNULL(D_20_COUNT,0)) AS D_22_COUNT
,SUM(ISNULL(D_21_COUNT,0)) AS D_23_COUNT
,SUM(ISNULL(D_22_COUNT,0)) AS D_24_COUNT
,SUM(ISNULL(D_23_COUNT,0)) AS D_25_COUNT
,SUM(ISNULL(D_8_COUNT,0))+SUM(ISNULL(D_9_COUNT,0))+SUM(ISNULL(D_10_COUNT,0))+SUM(ISNULL(D_11_COUNT,0))+SUM(ISNULL(D_12_COUNT,0))+SUM(ISNULL(D_13_COUNT,0))+SUM(ISNULL(D_14_COUNT,0))+SUM(ISNULL(D_15_COUNT,0))+SUM(ISNULL(D_16_COUNT,0))+SUM(ISNULL(D_17_COUNT,0))+SUM(ISNULL(D_18_COUNT,0))+SUM(ISNULL(D_19_COUNT,0))+SUM(ISNULL(D_20_COUNT,0))+SUM(ISNULL(D_21_COUNT,0))+SUM(ISNULL(D_22_COUNT,0))+SUM(ISNULL(D_23_COUNT,0)) AS D_26_COUNT
,ACTIVE
FROM
(
	SELECT
	RM.YEAR, U.UNIVERSITY_ID, U.UNIVERSITY_KIND AS UKIND
	, CASE U.UNIVERSITY_TYPE WHEN 'Rel' THEN 'Reg' ELSE U.UNIVERSITY_TYPE END AS UTYPE
	,SUBSTRING(S18.ISCED_ID, 1, 4) AS CLASS_ID
	,SL.DATA_NAME AS UNIVERSITY_KIND
	, CASE SL1.DATA_NAME WHEN '宗教研修學院' THEN '一般大學' ELSE SL1.DATA_NAME END AS UNIVERSITY_TYPE
	, U.UNIVERSITY_NAME 
	,S18.DISCIPLINE_NAME
	,S18.COLLEGE_NAME
	,S18.ISCED_ID AS DEPARTMENT_ID
	,S18.DEPARTMENT_NAME
	,AVG_G_YEAR

	,CASE WHEN KIND = 'A' AND JOB_TYPE = 'N' THEN SUM(COUNT) END AS D_8_COUNT
	,CASE WHEN KIND = 'B' AND JOB_TYPE = 'Full' THEN SUM(COUNT) END AS D_9_COUNT
	,CASE WHEN KIND = 'B' AND JOB_TYPE = 'Part' THEN SUM(COUNT) END AS D_10_COUNT
	,CASE WHEN KIND = 'C' AND JOB_TYPE = 'Full' THEN SUM(COUNT) END AS D_11_COUNT
	,CASE WHEN KIND = 'C' AND JOB_TYPE = 'Part' THEN SUM(COUNT) END AS D_12_COUNT
	,CASE WHEN KIND = 'D' AND JOB_TYPE = 'Full' THEN SUM(COUNT) END AS D_13_COUNT
	,CASE WHEN KIND = 'D' AND JOB_TYPE = 'Part' THEN SUM(COUNT) END AS D_14_COUNT
	,CASE WHEN KIND = 'E' AND JOB_TYPE = 'Full' THEN SUM(COUNT) END AS D_15_COUNT
	,CASE WHEN KIND = 'E' AND JOB_TYPE = 'Part' THEN SUM(COUNT) END AS D_16_COUNT
	,CASE WHEN KIND = 'F' AND JOB_TYPE = 'Full' THEN SUM(COUNT) END AS D_17_COUNT
	,CASE WHEN KIND = 'F' AND JOB_TYPE = 'Part' THEN SUM(COUNT) END AS D_18_COUNT
	,CASE WHEN KIND = 'G' AND JOB_TYPE = 'Full' THEN SUM(COUNT) END AS D_19_COUNT
	,CASE WHEN KIND = 'G' AND JOB_TYPE = 'Part' THEN SUM(COUNT) END AS D_20_COUNT

	,CASE WHEN KIND = 'H' AND JOB_TYPE = 'N' THEN SUM(COUNT) END AS D_21_COUNT
	,CASE WHEN KIND = 'I' AND JOB_TYPE = 'N' THEN SUM(COUNT) END AS D_22_COUNT
	,CASE WHEN KIND = 'J' AND JOB_TYPE = 'N' THEN SUM(COUNT) END AS D_23_COUNT
	,s18.ACTIVE
	from SYS_RPT_STUDENT18 AS S18
	INNER JOIN dbo.SYS_RPT_MST AS RM ON RM.RPT_MST_KEY = S18.RPT_MST_KEY
	INNER JOIN dbo.SYS_B_UNIVERSITY AS U ON S18.UNIVERSITY_KEY = U.UNIVERSITY_KEY 
	INNER JOIN dbo.SSYS_COMBOBOX_LIST AS SL ON UPPER(U.UNIVERSITY_KIND) = SL.DATA_ID AND SL.DATA_TYPE = 'BUILD_TYPE' 
	INNER JOIN dbo.SSYS_COMBOBOX_LIST AS SL1 ON U.UNIVERSITY_TYPE = SL1.DATA_ID AND SL1.DATA_TYPE = 'UNIVERSITY_TYPE' 
	WHERE U.UNIVERSITY_TYPE NOT IN ('Air') and G_TYPE = 'Fresh'
	GROUP BY
	RM.YEAR, U.UNIVERSITY_ID, U.UNIVERSITY_KIND, U.UNIVERSITY_TYPE
	, S18.ISCED_ID,SL.DATA_NAME, SL1.DATA_NAME, U.UNIVERSITY_NAME 
	,S18.DISCIPLINE_NAME,S18.COLLEGE_NAME,S18.DEPARTMENT_NAME,AVG_G_YEAR,KIND,JOB_TYPE,s18.ACTIVE
)A
GROUP BY
YEAR, UNIVERSITY_ID, UKIND, UTYPE, CLASS_ID,DEPARTMENT_ID,UNIVERSITY_KIND, UNIVERSITY_TYPE, UNIVERSITY_NAME
,A.DISCIPLINE_NAME, COLLEGE_NAME, DEPARTMENT_NAME,AVG_G_YEAR,ACTIVE", "");
            base.Formtype = Type;
            base.SumResultHeader = string.Empty;
            base.DataBind();
        }
        public override void BeginCreateSumResult(ref DataTable dt)
        {
            dt = (from row in base.FilterDataTable.AsEnumerable()
                  group row by
                  new
                  {
                      YEAR = row.Field<int>("YEAR")
                  } into g
                  orderby g.Key.YEAR
                  select new
                  {
                      YEAR = g.Key.YEAR.ToString(),
                      D_1_COUNT = string.Empty,
                      D_6_COUNT = g.Sum(x => double.Parse(x["D_6_COUNT"].ToString())),
                      D_7_COUNT = g.Sum(x => double.Parse(x["D_7_COUNT"].ToString())),
                      D_8_COUNT = g.Sum(x => double.Parse(x["D_8_COUNT"].ToString()))
                  }).AsDataTable();
            base.BeginCreateSumResult(ref dt);
        }

        public IQueryable<Table> PagerResult()
        {
            throw new NotImplementedException();
        }
    }
    public class 大學學校院核定招生名額總量內新生註冊率 : Statisticalform, FormField
    {
        public 大學學校院核定招生名額總量內新生註冊率(FormType Type)
            : base()
        {
            base.Table = "大學學校院核定招生名額總量內新生註冊率";
            base.SumHeaderColumns = 8;
            base.DetailHeaderColumns = 5;
            base.SumSql = string.Format(@"SELECT 
YEAR,UNIVERSITY_ID,UKIND,UTYPE, DID, DID1 AS CLASS_ID
,HEIP_EDU_SYSTEM AS DEP_DET_TYPE
,D_1_COUNT,D_2_COUNT,D_3_COUNT, CASE WHEN DEPARTMENT_ID IS NULL THEN '統計處編碼中' ELSE SUBSTRING(DEPARTMENT_ID, 1, 5) END as DEPARTMENT_ID,D_4_COUNT,D_5_COUNT
--,SUM(D_6_COUNT) AS D_6_COUNT
--,SUM(D_7_COUNT) AS D_7_COUNT
--,SUM(D_8_COUNT) AS D_8_COUNT
--,CASE WHEN SUM(D_6_COUNT) > 0 AND (cast(SUM(D_6_COUNT) as float)-cast(SUM(D_7_COUNT) as float)) >0 THEN cast(round(cast(SUM(D_8_COUNT) as float)/(cast(SUM(D_6_COUNT) as float)-cast(SUM(D_7_COUNT) as float)),3)*100 as varchar(10)) +'%' ELSE 'N' END AS D_9_COUNT
,CASE WHEN SUM(D_6_COUNT) > 0 AND (cast(SUM(D_6_COUNT) as decimal(10,5))-cast(SUM(D_7_COUNT) as decimal(10,5))) >0 
THEN cast(
			cast( round(cast(SUM(D_8_COUNT) as decimal(10,5))/(cast(SUM(D_6_COUNT) as decimal(10,5))-cast(SUM(D_7_COUNT) as decimal(10,5))),4)*100 as decimal(5,2))
			 as varchar(30)
	)
		 +'%' ELSE 'N' END AS D_9_COUNT
--, cast(D_9_COUNT as varchar(10))+ '%' as D_9_COUNT
,ACTIVE
FROM
(
SELECT 
RM.YEAR, RM.SEMESTER, U.UNIVERSITY_ID, U.UNIVERSITY_KIND AS UKIND
, CASE U.UNIVERSITY_TYPE WHEN 'Rel' THEN 'Reg' ELSE U.UNIVERSITY_TYPE END AS UTYPE
,SUBSTRING(S19.ISCED_ID, 1, 2) AS DID, SUBSTRING(S19.ISCED_ID, 1, 4) AS DID1
,HES.HEIP_EDU_SYSTEM,HES.SORTING_CODE
, SL.DATA_NAME AS D_1_COUNT
, CASE SL1.DATA_NAME WHEN '宗教研修學院' THEN '一般大學' ELSE SL1.DATA_NAME END AS D_2_COUNT
, U.UNIVERSITY_NAME AS D_3_COUNT
,S19.ISCED_ID AS DEPARTMENT_ID
, S19.DEPARTMENT_NAME AS D_4_COUNT
,HES.HEIP_EDU_SYSTEM_NAME AS D_5_COUNT
,NEW_STUDENT_ALLOWED_COUNT AS D_6_COUNT
,KEEP_QUALIFICATION_COUNT AS D_7_COUNT
,REGISTER_COUNT AS D_8_COUNT
,CASE WHEN REGISTER_COUNT > 0 AND (cast(NEW_STUDENT_ALLOWED_COUNT as float)-cast(KEEP_QUALIFICATION_COUNT as float)) >0 THEN cast(round(cast(REGISTER_COUNT as float)/(cast(NEW_STUDENT_ALLOWED_COUNT as float)-cast(KEEP_QUALIFICATION_COUNT as float)),3)*100 as varchar(10)) +'%' ELSE 'N' END AS D_9_COUNT
----,ROUND(CAST(REGISTER_PERCENT AS decimal(10,1)),0) AS D_9_COUNT
--, ROUND(CAST(REGISTER_PERCENT AS float),1) as D_9_COUNT
,REGISTER_PERCENT
,S19.ACTIVE
FROM SYS_RPT_STUDENT19 S19
JOIN dbo.SYS_RPT_MST AS RM ON RM.RPT_MST_KEY = S19.RPT_MST_KEY 
JOIN dbo.SYS_B_UNIVERSITY AS U ON S19.UNIVERSITY_KEY = U.UNIVERSITY_KEY 
JOIN dbo.SSYS_COMBOBOX_LIST AS SL ON UPPER(U.UNIVERSITY_KIND) = SL.DATA_ID AND SL.DATA_TYPE = 'BUILD_TYPE' 
JOIN dbo.SSYS_COMBOBOX_LIST AS SL1 ON U.UNIVERSITY_TYPE = SL1.DATA_ID AND SL1.DATA_TYPE = 'UNIVERSITY_TYPE' 
JOIN dbo.SYS_SYSTEM_DET AS SD ON S19.DEP_DET_ID = SD.SYSTEM_DET_KEY                                               
JOIN dbo.SYS_HEIP_EDU_SYSTEM HES ON SD.SCHOOL_SYSTEM=HES.BASIC_EDU_SYSTEM
WHERE U.UNIVERSITY_TYPE NOT IN ('Air') and U.ACTIVE = 'Y' and sd.SCHOOL_SYSTEM not in ('TNB1', 'TNB4')
)A
--WHERE HEIP_EDU_SYSTEM NOT LIKE '%T'
GROUP BY
YEAR,UNIVERSITY_ID,UKIND,UTYPE, DID, DID1,HEIP_EDU_SYSTEM
,D_1_COUNT,D_2_COUNT,D_3_COUNT,D_4_COUNT,DEPARTMENT_ID,D_5_COUNT,D_9_COUNT,ACTIVE
ORDER BY UNIVERSITY_ID, YEAR,DEPARTMENT_ID", "");
            base.DetailSql = string.Format(@"SELECT 
YEAR,UNIVERSITY_ID,UKIND,UTYPE
--, DID, DID1 AS CLASS_ID,HEIP_EDU_SYSTEM AS DEP_DET_TYPE
,D_1_COUNT,D_2_COUNT,D_3_COUNT
--,D_4_COUNT,D_5_COUNT,SUM(D_6_COUNT) AS D_6_COUNT
--,SUM(D_7_COUNT) AS D_7_COUNT
--,SUM(D_8_COUNT) AS D_8_COUNT
--,CASE WHEN SUM(D_6_COUNT) > 0 AND (cast(SUM(D_6_COUNT) as float)-cast(SUM(D_7_COUNT) as float)) >0 THEN cast(round(cast(SUM(D_8_COUNT) as float)/(cast(SUM(D_6_COUNT) as float)-cast(SUM(D_7_COUNT) as float)),3)*100 as varchar(10)) +'%' ELSE 'N' END AS D_9_COUNT
,CASE WHEN SUM(D_6_COUNT) > 0 AND (cast(SUM(D_6_COUNT) as decimal(10,5))-cast(SUM(D_7_COUNT) as decimal(10,5))) >0 
THEN cast(
			cast( round(cast(SUM(D_8_COUNT) as decimal(10,5))/(cast(SUM(D_6_COUNT) as decimal(10,5))-cast(SUM(D_7_COUNT) as decimal(10,5))),4)*100 as decimal(5,2))
			 as varchar(30)
	)
		 +'%' ELSE 'N' END AS D_9_COUNT
--, cast(D_9_COUNT as varchar(10))+ '%' as D_9_COUNT
,ACTIVE
FROM
(
	SELECT 
	RM.YEAR, RM.SEMESTER, U.UNIVERSITY_ID, U.UNIVERSITY_KIND AS UKIND
	, CASE U.UNIVERSITY_TYPE WHEN 'Rel' THEN 'Reg' ELSE U.UNIVERSITY_TYPE END AS UTYPE
	,SUBSTRING(S19.DEPARTMENT_ID, 1, 2) AS DID, SUBSTRING(S19.DEPARTMENT_ID, 1, 4) AS DID1
	,HES.HEIP_EDU_SYSTEM,HES.SORTING_CODE
	, SL.DATA_NAME AS D_1_COUNT	
	, CASE SL1.DATA_NAME WHEN '宗教研修學院' THEN '一般大學' ELSE SL1.DATA_NAME END AS D_2_COUNT
	, U.UNIVERSITY_NAME AS D_3_COUNT
	, S19.DEPARTMENT_NAME AS D_4_COUNT
	,HES.HEIP_EDU_SYSTEM_NAME AS D_5_COUNT
	,NEW_STUDENT_ALLOWED_COUNT AS D_6_COUNT
	,KEEP_QUALIFICATION_COUNT AS D_7_COUNT
	,REGISTER_COUNT AS D_8_COUNT
	,CASE WHEN REGISTER_COUNT > 0 AND (cast(NEW_STUDENT_ALLOWED_COUNT as float)-cast(KEEP_QUALIFICATION_COUNT as float)) >0 THEN cast(round(cast(REGISTER_COUNT as float)/(cast(NEW_STUDENT_ALLOWED_COUNT as float)-cast(KEEP_QUALIFICATION_COUNT as float)),3)*100 as varchar(10)) +'%' ELSE 'N' END AS D_9_COUNT
	--,ROUND(CAST(REGISTER_PERCENT AS decimal(10,1)),2) AS D_9_COUNT
	--, ROUND(CAST(REGISTER_PERCENT AS float),1) as D_9_COUNT 
	,S19.ACTIVE
	FROM SYS_RPT_STUDENT19 S19
	JOIN dbo.SYS_RPT_MST AS RM ON RM.RPT_MST_KEY = S19.RPT_MST_KEY 
	JOIN dbo.SYS_B_UNIVERSITY AS U ON S19.UNIVERSITY_KEY = U.UNIVERSITY_KEY 
	JOIN dbo.SSYS_COMBOBOX_LIST AS SL ON UPPER(U.UNIVERSITY_KIND) = SL.DATA_ID AND SL.DATA_TYPE = 'BUILD_TYPE' 
	JOIN dbo.SSYS_COMBOBOX_LIST AS SL1 ON U.UNIVERSITY_TYPE = SL1.DATA_ID AND SL1.DATA_TYPE = 'UNIVERSITY_TYPE' 
	JOIN dbo.SYS_SYSTEM_DET AS SD ON S19.DEP_DET_ID = SD.SYSTEM_DET_KEY                                               
	JOIN dbo.SYS_HEIP_EDU_SYSTEM HES ON SD.SCHOOL_SYSTEM=HES.BASIC_EDU_SYSTEM
	WHERE U.UNIVERSITY_TYPE NOT IN ('Air') and U.ACTIVE = 'Y' and sd.SCHOOL_SYSTEM not in ('TNB1', 'TNB4')
)A
WHERE HEIP_EDU_SYSTEM NOT LIKE '%T' 
GROUP BY
YEAR,UNIVERSITY_ID,UKIND,UTYPE,D_1_COUNT,D_2_COUNT,D_3_COUNT,ACTIVE
ORDER BY UNIVERSITY_ID, YEAR", "");
            base.Formtype = Type;
            base.SumResultHeader = string.Empty;
            base.DataBind();
        }
        public override void BeginCreateSumResult(ref DataTable dt)
        {
            dt = (from row in base.FilterDataTable.AsEnumerable()
                  group row by
                  new
                  {
                      YEAR = row.Field<int>("YEAR")
                  } into g
                  orderby g.Key.YEAR
                  select new
                  {
                      YEAR = g.Key.YEAR.ToString(),
                      D_1_COUNT = string.Empty,
                      D_6_COUNT = g.Sum(x => double.Parse(x["D_6_COUNT"].ToString())),
                      D_7_COUNT = g.Sum(x => double.Parse(x["D_7_COUNT"].ToString())),
                      D_8_COUNT = g.Sum(x => double.Parse(x["D_8_COUNT"].ToString()))
                  }).AsDataTable();
            base.BeginCreateSumResult(ref dt);
        }

        public IQueryable<Table> PagerResult()
        {
            throw new NotImplementedException();
        }
    }
    //學生類51、52_總量內日間學制新生註冊率
    public class 大學學系所學位學程核定招生名額總量內新生註冊率 : Statisticalform, FormField
    {
        public 大學學系所學位學程核定招生名額總量內新生註冊率(FormType Type)
            : base()
        {
            base.Table = "大學學系所學位學程核定招生名額總量內新生註冊率";
            base.SumHeaderColumns = 6;
            base.DetailHeaderColumns = 10;
            base.SumSql = string.Format(@"SELECT 
YEAR,UNIVERSITY_ID,UKIND,UTYPE,HEIP_EDU_SYSTEM AS DEP_DET_TYPE
,D_1_COUNT,D_2_COUNT,D_3_COUNT,D_5_COUNT
,SUM(D_6_COUNT) AS D_6_COUNT
,SUM(D_7_COUNT) AS D_7_COUNT
,SUM(D_8_COUNT) AS D_8_COUNT
--,CASE WHEN SUM(D_6_COUNT) > 0 AND (cast(SUM(D_6_COUNT) as float)-cast(SUM(D_7_COUNT) as float)) >0 THEN cast(round(cast(SUM(D_8_COUNT) as float)/(cast(SUM(D_6_COUNT) as float)-cast(SUM(D_7_COUNT) as float)),2)*100 as varchar(10)) +'%' ELSE 'N' END AS D_9_COUNT
,CASE WHEN SUM(D_6_COUNT) > 0 AND (cast(SUM(D_6_COUNT) as decimal(10,5))-cast(SUM(D_7_COUNT) as decimal(10,5))) >0 
THEN cast(
			cast( round(cast(SUM(D_8_COUNT) as decimal(10,5))/(cast(SUM(D_6_COUNT) as decimal(10,5))-cast(SUM(D_7_COUNT) as decimal(10,5))),4)*100 as decimal(5,2))
			 as varchar(30)
	)
		 +'%' ELSE 'N' END AS D_9_COUNT
,ACTIVE
FROM
(
	SELECT 
	RM.YEAR, RM.SEMESTER, U.UNIVERSITY_ID, U.UNIVERSITY_KIND AS UKIND
	, CASE U.UNIVERSITY_TYPE WHEN 'Rel' THEN 'Reg' ELSE U.UNIVERSITY_TYPE END AS UTYPE
	,SUBSTRING(S19.ISCED_ID, 1, 2) AS DID, SUBSTRING(S19.ISCED_ID, 1, 4) AS DID1
	,HES.HEIP_EDU_SYSTEM,HES.SORTING_CODE
	, SL.DATA_NAME AS D_1_COUNT
	, CASE SL1.DATA_NAME WHEN '宗教研修學院' THEN '一般大學' ELSE SL1.DATA_NAME END AS D_2_COUNT
	, U.UNIVERSITY_NAME AS D_3_COUNT
	, S19.DEPARTMENT_NAME AS D_4_COUNT
	,HES.HEIP_EDU_SYSTEM_NAME AS D_5_COUNT
	,NEW_STUDENT_ALLOWED_COUNT AS D_6_COUNT
	,KEEP_QUALIFICATION_COUNT AS D_7_COUNT
	,REGISTER_COUNT AS D_8_COUNT
	,CASE WHEN REGISTER_COUNT > 0 AND (cast(NEW_STUDENT_ALLOWED_COUNT as float)-cast(KEEP_QUALIFICATION_COUNT as float)) >0 THEN cast(round(cast(REGISTER_COUNT as float)/(cast(NEW_STUDENT_ALLOWED_COUNT as float)-cast(KEEP_QUALIFICATION_COUNT as float)),2)*100 as varchar(10)) +'%' ELSE 'N' END AS D_9_COUNT
	,S19.ACTIVE
	FROM SYS_RPT_STUDENT19 S19
	JOIN dbo.SYS_RPT_MST AS RM ON RM.RPT_MST_KEY = S19.RPT_MST_KEY 
	JOIN dbo.SYS_B_UNIVERSITY AS U ON S19.UNIVERSITY_KEY = U.UNIVERSITY_KEY 
	JOIN dbo.SSYS_COMBOBOX_LIST AS SL ON UPPER(U.UNIVERSITY_KIND) = SL.DATA_ID AND SL.DATA_TYPE = 'BUILD_TYPE' 
	JOIN dbo.SSYS_COMBOBOX_LIST AS SL1 ON U.UNIVERSITY_TYPE = SL1.DATA_ID AND SL1.DATA_TYPE = 'UNIVERSITY_TYPE' 
	JOIN dbo.SYS_SYSTEM_DET AS SD ON S19.DEP_DET_ID = SD.SYSTEM_DET_KEY                                               
	JOIN dbo.SYS_HEIP_EDU_SYSTEM HES ON SD.SCHOOL_SYSTEM=HES.BASIC_EDU_SYSTEM
	WHERE u.UNIVERSITY_TYPE not in ('air') and U.ACTIVE = 'Y' and sd.SCHOOL_SYSTEM not in ('TNB1', 'TNB4')
)A
WHERE HEIP_EDU_SYSTEM NOT LIKE '%T'
GROUP BY
YEAR,UNIVERSITY_ID,UKIND,UTYPE,HEIP_EDU_SYSTEM,D_1_COUNT,D_2_COUNT,D_3_COUNT,D_5_COUNT,SORTING_CODE,ACTIVE
ORDER BY UNIVERSITY_ID, YEAR,SORTING_CODE", "");
            base.DetailSql = string.Format(@"SELECT 
RM.YEAR, RM.SEMESTER, U.UNIVERSITY_ID, U.UNIVERSITY_KIND AS UKIND
, CASE U.UNIVERSITY_TYPE WHEN 'Rel' THEN 'Reg' ELSE U.UNIVERSITY_TYPE END AS UTYPE
,SUBSTRING(S19.ISCED_ID, 1, 2) AS DID, SUBSTRING(S19.ISCED_ID, 1, 4) AS CLASS_ID
,HES.HEIP_EDU_SYSTEM AS DEP_DET_TYPE
, SL.DATA_NAME AS D_1_COUNT
, CASE SL1.DATA_NAME WHEN '宗教研修學院' THEN '一般大學' ELSE SL1.DATA_NAME END AS D_2_COUNT
, U.UNIVERSITY_NAME AS D_3_COUNT
, S19.DEPARTMENT_NAME AS D_4_COUNT
,HES.HEIP_EDU_SYSTEM_NAME AS D_5_COUNT
,NEW_STUDENT_ALLOWED_COUNT AS D_6_COUNT
,KEEP_QUALIFICATION_COUNT AS D_7_COUNT
,REGISTER_COUNT AS D_8_COUNT
--,CASE WHEN REGISTER_COUNT > 0 AND (cast(NEW_STUDENT_ALLOWED_COUNT as float)-cast(KEEP_QUALIFICATION_COUNT as float)) >0 THEN cast(round(cast(REGISTER_COUNT as float)/(cast(NEW_STUDENT_ALLOWED_COUNT as float)-cast(KEEP_QUALIFICATION_COUNT as float)),2)*100 as varchar(10)) +'%' ELSE 'N' END AS D_9_COUNT
,CASE WHEN REGISTER_COUNT > 0 AND (cast(NEW_STUDENT_ALLOWED_COUNT as decimal(10,5))-cast(KEEP_QUALIFICATION_COUNT as decimal(10,5))) >0 
THEN cast(
			cast( round(cast(REGISTER_COUNT as decimal(10,5))/(cast(NEW_STUDENT_ALLOWED_COUNT as decimal(10,5))-cast(KEEP_QUALIFICATION_COUNT as decimal(10,5))),4)*100 as decimal(5,2))
			 as varchar(30)
	)
		 +'%' ELSE 'N' END AS D_9_COUNT
,S19.ACTIVE
FROM SYS_RPT_STUDENT19 S19
JOIN dbo.SYS_RPT_MST AS RM ON RM.RPT_MST_KEY = S19.RPT_MST_KEY 
JOIN dbo.SYS_B_UNIVERSITY AS U ON S19.UNIVERSITY_KEY = U.UNIVERSITY_KEY 
JOIN dbo.SSYS_COMBOBOX_LIST AS SL ON UPPER(U.UNIVERSITY_KIND) = SL.DATA_ID AND SL.DATA_TYPE = 'BUILD_TYPE' 
JOIN dbo.SSYS_COMBOBOX_LIST AS SL1 ON U.UNIVERSITY_TYPE = SL1.DATA_ID AND SL1.DATA_TYPE = 'UNIVERSITY_TYPE' 
JOIN dbo.SYS_SYSTEM_DET AS SD ON S19.DEP_DET_ID = SD.SYSTEM_DET_KEY                                               
JOIN dbo.SYS_HEIP_EDU_SYSTEM HES ON SD.SCHOOL_SYSTEM=HES.BASIC_EDU_SYSTEM
WHERE U.UNIVERSITY_TYPE NOT IN ('AIR') AND U.ACTIVE = 'Y' and sd.SCHOOL_SYSTEM not in ('TNB1', 'TNB4')
ORDER BY UNIVERSITY_ID, YEAR, SEMESTER,S19.DEPARTMENT_ID,HES.SORTING_CODE", "");
            base.Formtype = Type;
            base.SumResultHeader = string.Empty;
            base.DataBind();
        }
        public override void BeginCreateSumResult(ref DataTable dt)
        {
            dt = (from row in base.FilterDataTable.AsEnumerable()
                  group row by
                  new
                  {
                      YEAR = row.Field<int>("YEAR")
                  } into g
                  orderby g.Key.YEAR
                  select new
                  {
                      YEAR = g.Key.YEAR.ToString(),
                      D_1_COUNT = string.Empty,
                      D_6_COUNT = g.Sum(x => double.Parse(x["D_6_COUNT"].ToString())),
                      D_7_COUNT = g.Sum(x => double.Parse(x["D_7_COUNT"].ToString())),
                      D_8_COUNT = g.Sum(x => double.Parse(x["D_8_COUNT"].ToString()))
                  }).AsDataTable();
            base.BeginCreateSumResult(ref dt);
        }

        public IQueryable<Table> PagerResult()
        {
            throw new NotImplementedException();
        }
    }
    //學生類53_大學校院博士畢業生畢業於23學門之統計表_以校統計
    public class 大學校院博士畢業生畢業於23學門之統計表_以校統計 : Statisticalform, FormField
    {
        public 大學校院博士畢業生畢業於23學門之統計表_以校統計(FormType Type)
            : base()
        {
            base.Table = "大學校院博士畢業生畢業於23學門之統計表_以校統計";
            base.SumHeaderColumns = 28;
            base.DetailHeaderColumns = 10;
            base.SumSql = string.Format(@"SELECT 
YEAR,UKIND,UTYPE,UNIVERSITY_ID,D_1_COUNT,D_2_COUNT,D_3_COUNT
,SUM(ISNULL(D_5_COUNT,0)) AS D_5_COUNT
,SUM(ISNULL(D_6_COUNT,0)) AS D_6_COUNT
,SUM(ISNULL(D_7_COUNT,0)) AS D_7_COUNT
,SUM(ISNULL(D_8_COUNT,0)) AS D_8_COUNT
,SUM(ISNULL(D_9_COUNT,0)) AS D_9_COUNT
,SUM(ISNULL(D_10_COUNT,0)) AS D_10_COUNT
,SUM(ISNULL(D_11_COUNT,0)) AS D_11_COUNT
,SUM(ISNULL(D_12_COUNT,0)) AS D_12_COUNT
,SUM(ISNULL(D_13_COUNT,0)) AS D_13_COUNT
,SUM(ISNULL(D_14_COUNT,0)) AS D_14_COUNT
,SUM(ISNULL(D_15_COUNT,0)) AS D_15_COUNT
,SUM(ISNULL(D_16_COUNT,0)) AS D_16_COUNT
,SUM(ISNULL(D_17_COUNT,0)) AS D_17_COUNT
,SUM(ISNULL(D_18_COUNT,0)) AS D_18_COUNT
,SUM(ISNULL(D_19_COUNT,0)) AS D_19_COUNT
,SUM(ISNULL(D_20_COUNT,0)) AS D_20_COUNT
,SUM(ISNULL(D_21_COUNT,0)) AS D_21_COUNT
,SUM(ISNULL(D_22_COUNT,0)) AS D_22_COUNT
,SUM(ISNULL(D_23_COUNT,0)) AS D_23_COUNT
,SUM(ISNULL(D_24_COUNT,0)) AS D_24_COUNT
,SUM(ISNULL(D_25_COUNT,0)) AS D_25_COUNT
,SUM(ISNULL(D_26_COUNT,0)) AS D_26_COUNT
,SUM(ISNULL(D_27_COUNT,0)) AS D_27_COUNT
,SUM(ISNULL(D_28_COUNT,0)) AS D_28_COUNT
,ACTIVE
FROM
(
	SELECT 
	YEAR,UKIND,UTYPE,UNIVERSITY_ID,D_1_COUNT,D_2_COUNT,D_3_COUNT
	,CASE WHEN DISCIPLINE_NAME = '教育學門' THEN SUM(D_9_COUNT) END AS D_5_COUNT
	,CASE WHEN DISCIPLINE_NAME = '藝術學門' THEN SUM(D_9_COUNT) END AS D_6_COUNT
	,CASE WHEN DISCIPLINE_NAME = '人文學門' THEN SUM(D_9_COUNT) END AS D_7_COUNT
	,CASE WHEN DISCIPLINE_NAME = '設計學門' THEN SUM(D_9_COUNT) END AS D_8_COUNT
	,CASE WHEN DISCIPLINE_NAME = '軍警國防安全學門' THEN SUM(D_9_COUNT) END AS D_9_COUNT
	,CASE WHEN DISCIPLINE_NAME = '其他' THEN SUM(D_9_COUNT) END AS D_10_COUNT
	,CASE WHEN DISCIPLINE_NAME = '社會及行為科學學門' THEN SUM(D_9_COUNT) END AS D_11_COUNT
	,CASE WHEN DISCIPLINE_NAME = '傳播學門' THEN SUM(D_9_COUNT) END AS D_12_COUNT
	,CASE WHEN DISCIPLINE_NAME = '商業及管理學門' THEN SUM(D_9_COUNT) END AS D_13_COUNT
	,CASE WHEN DISCIPLINE_NAME = '法律學門' THEN SUM(D_9_COUNT) END AS D_14_COUNT
	,CASE WHEN DISCIPLINE_NAME = '社會服務學門' THEN SUM(D_9_COUNT) END AS D_15_COUNT
	,CASE WHEN DISCIPLINE_NAME = '民生學門' THEN SUM(D_9_COUNT) END AS D_16_COUNT
	,CASE WHEN DISCIPLINE_NAME = '生命科學學門' THEN SUM(D_9_COUNT) END AS D_17_COUNT
	,CASE WHEN DISCIPLINE_NAME = '自然科學學門' THEN SUM(D_9_COUNT) END AS D_18_COUNT
	,CASE WHEN DISCIPLINE_NAME = '數學及統計學門' THEN SUM(D_9_COUNT) END AS D_19_COUNT
	,CASE WHEN DISCIPLINE_NAME = '電算機學門' THEN SUM(D_9_COUNT) END AS D_20_COUNT
	,CASE WHEN DISCIPLINE_NAME = '工程學門' THEN SUM(D_9_COUNT) END AS D_21_COUNT
	,CASE WHEN DISCIPLINE_NAME = '建築及都市規劃學門' THEN SUM(D_9_COUNT) END AS D_22_COUNT
	,CASE WHEN DISCIPLINE_NAME = '農業科學學門' THEN SUM(D_9_COUNT) END AS D_23_COUNT
	,CASE WHEN DISCIPLINE_NAME = '獸醫學門' THEN SUM(D_9_COUNT) END AS D_24_COUNT
	,CASE WHEN DISCIPLINE_NAME = '醫藥衛生學門' THEN SUM(D_9_COUNT) END AS D_25_COUNT
	,CASE WHEN DISCIPLINE_NAME = '運輸服務學門' THEN SUM(D_9_COUNT) END AS D_26_COUNT
	,CASE WHEN DISCIPLINE_NAME = '環境保護學門' THEN SUM(D_9_COUNT) END AS D_27_COUNT
	,SUM(D_9_COUNT) AS D_28_COUNT
	,ACTIVE
	FROM
	(
		SELECT
		YEAR,UNIVERSITY_ID,UKIND,UTYPE,CLASS_ID,STATIC_DNS,STATIC_LV,
		D_1_COUNT,D_2_COUNT,D_3_COUNT,D_4_COUNT,D_5_COUNT,D_6_COUNT
		,SUM(D_9_COUNT) AS D_9_COUNT,ACTIVE
		FROM SYS_RPT_S21_SUM_VIEW
		WHERE utype not in ('air') AND D_9_COUNT != 0
		GROUP BY
		YEAR,UNIVERSITY_ID,UKIND,UTYPE,CLASS_ID,STATIC_DNS,STATIC_LV,
		D_1_COUNT,D_2_COUNT,D_3_COUNT,D_4_COUNT,D_5_COUNT,D_6_COUNT,ACTIVE
	)A
	LEFT JOIN (
		select distinct KIND,DISCIPLINE_ID ,DISCIPLINE_NAME
		  from SYS_DEP_CODE
		  WHERE DISCIPLINE_NAME <> '其他學門'
		) DI ON DI.DISCIPLINE_ID = SUBSTRING(A.CLASS_ID, 1, 2)
	WHERE STATIC_LV = 'D'
	GROUP BY
	YEAR,UKIND,UTYPE,UNIVERSITY_ID,D_1_COUNT,D_2_COUNT,D_3_COUNT,DISCIPLINE_NAME,ACTIVE
)TOTAL
WHERE UTYPE NOT IN ('AIR')
GROUP BY YEAR,UKIND,UTYPE,UNIVERSITY_ID,D_1_COUNT,D_2_COUNT,D_3_COUNT,ACTIVE
ORDER BY UNIVERSITY_ID,YEAR", "");
            base.DetailSql = string.Format(@"", "");
            base.Formtype = Type;
            base.SumResultHeader = string.Empty;
            base.DataBind();
        }
        public override void BeginCreateSumResult(ref DataTable dt)
        {
            dt = (from row in base.FilterDataTable.AsEnumerable()
                  group row by
                  new
                  {
                      YEAR = row.Field<int>("YEAR")
                  } into g
                  orderby g.Key.YEAR
                  select new
                  {
                      YEAR = g.Key.YEAR.ToString(),
                      D_1_COUNT = string.Empty,
                      D_6_COUNT = g.Sum(x => double.Parse(x["D_6_COUNT"].ToString())),
                      D_7_COUNT = g.Sum(x => double.Parse(x["D_7_COUNT"].ToString())),
                      D_8_COUNT = g.Sum(x => double.Parse(x["D_8_COUNT"].ToString()))
                  }).AsDataTable();
            base.BeginCreateSumResult(ref dt);
        }

        public IQueryable<Table> PagerResult()
        {
            throw new NotImplementedException();
        }
    }
    //學生類57.碩士(含碩士在職)班、博士班總量內核定招生情形調查表(10月)
    public class 碩士_碩士在職班_博士班總量內核定招生情形調查表 : Statisticalform, FormField
    {
        public 碩士_碩士在職班_博士班總量內核定招生情形調查表(FormType Type)
            : base()
        {
            base.Table = "碩士_碩士在職班_博士班總量內核定招生情形調查表";
            base.SumHeaderColumns = 12;
            base.DetailHeaderColumns = 20;
            base.SumSql = string.Format(@"SELECT
YEAR, UNIVERSITY_ID, UKIND, UTYPE, CLASS_ID, 
HEIP_EDU_SYSTEM AS DEP_DET_TYPE
, UNIVERSITY_KIND AS D_1_COUNT, UNIVERSITY_TYPE AS D_2_COUNT , UNIVERSITY_NAME AS D_3_COUNT
, COLLEGE_NAME AS D_4_COUNT
, CASE WHEN DEPARTMENT_ID IS NULL THEN '統計處編碼中' ELSE SUBSTRING(DEPARTMENT_ID, 1, 5) END as DEPARTMENT_ID
, DEPARTMENT_NAME AS D_5_COUNT
, HEIP_EDU_SYSTEM_NAME AS D_6_COUNT
, SUM(ISNULL(D_15_COUNT, 0)) AS D_15_COUNT
, SUM(ISNULL(D_16_COUNT, 0)) AS D_16_COUNT
, SUM(ISNULL(D_17_COUNT, 0)) AS D_17_COUNT
, SUM(ISNULL(D_15_COUNT, 0))+SUM(ISNULL(D_16_COUNT, 0))+SUM(ISNULL(D_17_COUNT, 0)) AS D_18_COUNT
, ACTIVE
FROM
(
	SELECT
	RM.YEAR, U.UNIVERSITY_ID, U.UNIVERSITY_KIND AS UKIND
	, CASE U.UNIVERSITY_TYPE WHEN 'Rel' THEN 'Reg' ELSE U.UNIVERSITY_TYPE END AS UTYPE
	, SUBSTRING(S20.ISCED_ID, 1, 4) AS CLASS_ID, 
	SD.SCHOOL_SYSTEM AS DEP_DET_TYPE
	, SL.DATA_NAME AS UNIVERSITY_KIND	
	, CASE SL1.DATA_NAME WHEN '宗教研修學院' THEN '一般大學' ELSE SL1.DATA_NAME END AS UNIVERSITY_TYPE
	, U.UNIVERSITY_NAME 
	,S20.COLLEGE_NAME
	,S20.ISCED_ID AS DEPARTMENT_ID
	,S20.DEPARTMENT_NAME, SD.SYSTEM_NAME, HES.HEIP_EDU_SYSTEM, HES.HEIP_EDU_SYSTEM_NAME
	--,CASE WHEN KIND = 'A' THEN SUM(AUDITION_COUNT) END AS D_7_COUNT
	--,CASE WHEN KIND = 'A' THEN SUM(EXAMINATION_COUNT) END AS D_8_COUNT
	--,CASE WHEN KIND = 'B' THEN SUM(AUDITION_COUNT) END AS D_9_COUNT
	--,CASE WHEN KIND = 'B' THEN SUM(EXAMINATION_COUNT) END AS D_10_COUNT
	--,CASE WHEN KIND = 'B' THEN SUM(PHD_COUNT) END AS D_11_COUNT
	--,CASE WHEN KIND = 'C' THEN SUM(AUDITION_COUNT) END AS D_12_COUNT
	--,CASE WHEN KIND = 'C' THEN SUM(EXAMINATION_COUNT) END AS D_13_COUNT
	--,CASE WHEN KIND = 'C' THEN SUM(PHD_COUNT) END AS D_14_COUNT
	,CASE WHEN KIND = 'D' THEN SUM(AUDITION_COUNT) END AS D_15_COUNT
	,CASE WHEN KIND = 'D' THEN SUM(EXAMINATION_COUNT) END AS D_16_COUNT
	,CASE WHEN KIND = 'D' THEN SUM(PHD_COUNT) END AS D_17_COUNT
	, S20.ACTIVE
	FROM SYS_RPT_STUDENT20 AS S20 INNER JOIN
	dbo.SYS_RPT_MST AS RM ON RM.RPT_MST_KEY = S20.RPT_MST_KEY INNER JOIN
	dbo.SYS_B_UNIVERSITY AS U ON S20.UNIVERSITY_KEY = U.UNIVERSITY_KEY INNER JOIN
	dbo.SSYS_COMBOBOX_LIST AS SL ON UPPER(U.UNIVERSITY_KIND) = SL.DATA_ID AND SL.DATA_TYPE = 'BUILD_TYPE' INNER JOIN
	dbo.SSYS_COMBOBOX_LIST AS SL1 ON U.UNIVERSITY_TYPE = SL1.DATA_ID AND SL1.DATA_TYPE = 'UNIVERSITY_TYPE' INNER JOIN
	dbo.SYS_SYSTEM_DET AS SD ON S20.DEP_DET_ID = SD.SYSTEM_DET_KEY AND SL.ACTIVE = 'Y' AND SL1.ACTIVE = 'Y' AND SD.ACTIVE = 'Y' INNER JOIN
	dbo.SYS_HEIP_EDU_SYSTEM AS HES ON SD.SCHOOL_SYSTEM = HES.BASIC_EDU_SYSTEM
	WHERE U.UNIVERSITY_TYPE NOT IN ('AIR') and SCHOOL_SYSTEM not in ('TNB1', 'TNB4')
	GROUP BY
	RM.YEAR, U.UNIVERSITY_ID, U.UNIVERSITY_KIND, U.UNIVERSITY_TYPE, S20.ISCED_ID, 
	SD.SCHOOL_SYSTEM, SL.DATA_NAME, SL1.DATA_NAME, U.UNIVERSITY_NAME 
	,S20.COLLEGE_NAME
	,S20.DEPARTMENT_NAME, SD.SYSTEM_NAME, HES.HEIP_EDU_SYSTEM, HES.HEIP_EDU_SYSTEM_NAME,KIND, S20.ACTIVE
) A
GROUP BY
YEAR, UNIVERSITY_ID, UKIND, UTYPE, CLASS_ID, HEIP_EDU_SYSTEM
, UNIVERSITY_KIND, UNIVERSITY_TYPE, UNIVERSITY_NAME, COLLEGE_NAME, DEPARTMENT_ID
, DEPARTMENT_NAME, HEIP_EDU_SYSTEM_NAME, ACTIVE
ORDER BY YEAR,UNIVERSITY_ID,CLASS_ID,HEIP_EDU_SYSTEM", "");
            base.DetailSql = string.Format(@"SELECT
YEAR, UNIVERSITY_ID, UKIND, UTYPE, CLASS_ID, 
HEIP_EDU_SYSTEM AS DEP_DET_TYPE
, UNIVERSITY_KIND AS D_1_COUNT, UNIVERSITY_TYPE AS D_2_COUNT , UNIVERSITY_NAME AS D_3_COUNT
, COLLEGE_NAME AS D_4_COUNT
, CASE WHEN DEPARTMENT_ID IS NULL THEN '統計處編碼中' ELSE SUBSTRING(DEPARTMENT_ID, 1, 5) END as DEPARTMENT_ID
, DEPARTMENT_NAME AS D_5_COUNT
, HEIP_EDU_SYSTEM_NAME AS D_6_COUNT
, SUM(ISNULL(D_7_COUNT, 0)) AS D_7_COUNT
, SUM(ISNULL(D_8_COUNT, 0)) AS D_8_COUNT
, SUM(ISNULL(D_9_COUNT, 0)) AS D_9_COUNT
, SUM(ISNULL(D_10_COUNT, 0)) AS D_10_COUNT
, SUM(ISNULL(D_11_COUNT, 0)) AS D_11_COUNT
, SUM(ISNULL(D_12_COUNT, 0)) AS D_12_COUNT
, SUM(ISNULL(D_13_COUNT, 0)) AS D_13_COUNT
, SUM(ISNULL(D_14_COUNT, 0)) AS D_14_COUNT
, SUM(ISNULL(D_15_COUNT, 0)) AS D_15_COUNT
, SUM(ISNULL(D_16_COUNT, 0)) AS D_16_COUNT
, SUM(ISNULL(D_17_COUNT, 0)) AS D_17_COUNT
, SUM(ISNULL(D_15_COUNT, 0))+SUM(ISNULL(D_16_COUNT, 0))+SUM(ISNULL(D_17_COUNT, 0)) AS D_18_COUNT
, ACTIVE
FROM
(
	SELECT
	RM.YEAR, U.UNIVERSITY_ID, U.UNIVERSITY_KIND AS UKIND
	, CASE U.UNIVERSITY_TYPE WHEN 'Rel' THEN 'Reg' ELSE U.UNIVERSITY_TYPE END AS UTYPE
	, SUBSTRING(S20.ISCED_ID, 1, 4) AS CLASS_ID, 
	SD.SCHOOL_SYSTEM AS DEP_DET_TYPE
	, SL.DATA_NAME AS UNIVERSITY_KIND
	, CASE SL1.DATA_NAME WHEN '宗教研修學院' THEN '一般大學' ELSE SL1.DATA_NAME END AS UNIVERSITY_TYPE
	, U.UNIVERSITY_NAME 
	,S20.COLLEGE_NAME
	,S20.ISCED_ID AS DEPARTMENT_ID
	,S20.DEPARTMENT_NAME, SD.SYSTEM_NAME, HES.HEIP_EDU_SYSTEM, HES.HEIP_EDU_SYSTEM_NAME
	,CASE WHEN KIND = 'A' THEN SUM(AUDITION_COUNT) END AS D_7_COUNT
	,CASE WHEN KIND = 'A' THEN SUM(EXAMINATION_COUNT) END AS D_8_COUNT
	,CASE WHEN KIND = 'B' THEN SUM(AUDITION_COUNT) END AS D_9_COUNT
	,CASE WHEN KIND = 'B' THEN SUM(EXAMINATION_COUNT) END AS D_10_COUNT
	,CASE WHEN KIND = 'B' THEN SUM(PHD_COUNT) END AS D_11_COUNT
	,CASE WHEN KIND = 'C' THEN SUM(AUDITION_COUNT) END AS D_12_COUNT
	,CASE WHEN KIND = 'C' THEN SUM(EXAMINATION_COUNT) END AS D_13_COUNT
	,CASE WHEN KIND = 'C' THEN SUM(PHD_COUNT) END AS D_14_COUNT
	,CASE WHEN KIND = 'D' THEN SUM(AUDITION_COUNT) END AS D_15_COUNT
	,CASE WHEN KIND = 'D' THEN SUM(EXAMINATION_COUNT) END AS D_16_COUNT
	,CASE WHEN KIND = 'D' THEN SUM(PHD_COUNT) END AS D_17_COUNT
	, S20.ACTIVE
	FROM SYS_RPT_STUDENT20 AS S20 INNER JOIN
	dbo.SYS_RPT_MST AS RM ON RM.RPT_MST_KEY = S20.RPT_MST_KEY INNER JOIN
	dbo.SYS_B_UNIVERSITY AS U ON S20.UNIVERSITY_KEY = U.UNIVERSITY_KEY INNER JOIN
	dbo.SSYS_COMBOBOX_LIST AS SL ON UPPER(U.UNIVERSITY_KIND) = SL.DATA_ID AND SL.DATA_TYPE = 'BUILD_TYPE' INNER JOIN
	dbo.SSYS_COMBOBOX_LIST AS SL1 ON U.UNIVERSITY_TYPE = SL1.DATA_ID AND SL1.DATA_TYPE = 'UNIVERSITY_TYPE' INNER JOIN
	dbo.SYS_SYSTEM_DET AS SD ON S20.DEP_DET_ID = SD.SYSTEM_DET_KEY AND SL.ACTIVE = 'Y' AND SL1.ACTIVE = 'Y' AND SD.ACTIVE = 'Y' INNER JOIN
	dbo.SYS_HEIP_EDU_SYSTEM AS HES ON SD.SCHOOL_SYSTEM = HES.BASIC_EDU_SYSTEM
	WHERE U.UNIVERSITY_TYPE NOT IN ('AIR') and SCHOOL_SYSTEM not in ('TNB1', 'TNB4')
	GROUP BY
	RM.YEAR, U.UNIVERSITY_ID, U.UNIVERSITY_KIND, U.UNIVERSITY_TYPE, S20.ISCED_ID, 
	SD.SCHOOL_SYSTEM, SL.DATA_NAME, SL1.DATA_NAME, U.UNIVERSITY_NAME 
	,S20.COLLEGE_NAME
	,S20.DEPARTMENT_NAME, SD.SYSTEM_NAME, HES.HEIP_EDU_SYSTEM, HES.HEIP_EDU_SYSTEM_NAME,KIND, S20.ACTIVE
) A
GROUP BY
YEAR, UNIVERSITY_ID, UKIND, UTYPE, CLASS_ID, HEIP_EDU_SYSTEM
, UNIVERSITY_KIND, UNIVERSITY_TYPE, UNIVERSITY_NAME, COLLEGE_NAME, DEPARTMENT_ID
, DEPARTMENT_NAME, HEIP_EDU_SYSTEM_NAME, ACTIVE
ORDER BY YEAR,UNIVERSITY_ID,CLASS_ID,HEIP_EDU_SYSTEM", "");
            base.Formtype = Type;
            base.SumResultHeader = string.Empty;
            base.DataBind();
        }
        public override void BeginCreateSumResult(ref DataTable dt)
        {
            dt = (from row in base.FilterDataTable.AsEnumerable()
                  group row by
                  new
                  {
                      YEAR = row.Field<int>("YEAR")
                  } into g
                  orderby g.Key.YEAR
                  select new
                  {
                      YEAR = g.Key.YEAR.ToString(),
                      D_1_COUNT = string.Empty,
                      D_15_COUNT = g.Sum(x => double.Parse(x["D_15_COUNT"].ToString())),
                      D_16_COUNT = g.Sum(x => double.Parse(x["D_16_COUNT"].ToString())),
                      D_17_COUNT = g.Sum(x => double.Parse(x["D_17_COUNT"].ToString())),
                      D_18_COUNT = g.Sum(x => double.Parse(x["D_18_COUNT"].ToString()))
                  }).AsDataTable();
            base.BeginCreateSumResult(ref dt);
        }

        public IQueryable<Table> PagerResult()
        {
            throw new NotImplementedException();
        }
    }
    //學生類58.碩士(含碩士在職)班、博士班總量內核定招生情形調查表(10月)-以「校」統計
    public class 碩士_含碩士在職班_博士班總量內核定招生情形調查表_以校統計 : Statisticalform, FormField
    {
        public 碩士_含碩士在職班_博士班總量內核定招生情形調查表_以校統計(FormType Type)
            : base()
        {
            base.Table = "碩士_含碩士在職班_博士班總量內核定招生情形調查表_以校統計";
            base.SumHeaderColumns = 16;
            base.DetailHeaderColumns = 10;
            base.SumSql = string.Format(@"SELECT
YEAR, SEMESTER, UNIVERSITY_ID, UKIND, UTYPE
, UNIVERSITY_KIND AS D_1_COUNT, UNIVERSITY_TYPE AS D_2_COUNT , UNIVERSITY_NAME AS D_3_COUNT
, SUM(ISNULL(D_7_COUNT, 0)) AS D_7_COUNT
, SUM(ISNULL(D_8_COUNT, 0)) AS D_8_COUNT
, SUM(ISNULL(D_9_COUNT, 0)) AS D_9_COUNT
, SUM(ISNULL(D_10_COUNT, 0)) AS D_10_COUNT
, SUM(ISNULL(D_11_COUNT, 0)) AS D_11_COUNT
, SUM(ISNULL(D_12_COUNT, 0)) AS D_12_COUNT
, SUM(ISNULL(D_13_COUNT, 0)) AS D_13_COUNT
, SUM(ISNULL(D_14_COUNT, 0)) AS D_14_COUNT
, SUM(ISNULL(D_15_COUNT, 0)) AS D_15_COUNT
, SUM(ISNULL(D_16_COUNT, 0)) AS D_16_COUNT
, SUM(ISNULL(D_17_COUNT, 0)) AS D_17_COUNT
, SUM(ISNULL(D_15_COUNT, 0))+SUM(ISNULL(D_16_COUNT, 0))+SUM(ISNULL(D_17_COUNT, 0)) AS D_18_COUNT
, ACTIVE
FROM
(
	SELECT
	RM.YEAR, RM.SEMESTER, U.UNIVERSITY_ID, U.UNIVERSITY_KIND AS UKIND
	, CASE U.UNIVERSITY_TYPE WHEN 'Rel' THEN 'Reg' ELSE U.UNIVERSITY_TYPE END AS UTYPE
	, SUBSTRING(S20.ISCED_ID, 1, 4) AS CLASS_ID, 
	SD.SCHOOL_SYSTEM AS DEP_DET_TYPE
	, SL.DATA_NAME AS UNIVERSITY_KIND
	, CASE SL1.DATA_NAME WHEN '宗教研修學院' THEN '一般大學' ELSE SL1.DATA_NAME END AS UNIVERSITY_TYPE
	, U.UNIVERSITY_NAME 
	,S20.COLLEGE_NAME
	,S20.DEPARTMENT_NAME, SD.SYSTEM_NAME, HES.HEIP_EDU_SYSTEM, HES.HEIP_EDU_SYSTEM_NAME
	,CASE WHEN KIND = 'A' THEN SUM(AUDITION_COUNT) END AS D_7_COUNT
	,CASE WHEN KIND = 'A' THEN SUM(EXAMINATION_COUNT) END AS D_8_COUNT
	,CASE WHEN KIND = 'B' THEN SUM(AUDITION_COUNT) END AS D_9_COUNT
	,CASE WHEN KIND = 'B' THEN SUM(EXAMINATION_COUNT) END AS D_10_COUNT
	,CASE WHEN KIND = 'B' THEN SUM(PHD_COUNT) END AS D_11_COUNT
	,CASE WHEN KIND = 'C' THEN SUM(AUDITION_COUNT) END AS D_12_COUNT
	,CASE WHEN KIND = 'C' THEN SUM(EXAMINATION_COUNT) END AS D_13_COUNT
	,CASE WHEN KIND = 'C' THEN SUM(PHD_COUNT) END AS D_14_COUNT
	,CASE WHEN KIND = 'D' THEN SUM(AUDITION_COUNT) END AS D_15_COUNT
	,CASE WHEN KIND = 'D' THEN SUM(EXAMINATION_COUNT) END AS D_16_COUNT
	,CASE WHEN KIND = 'D' THEN SUM(PHD_COUNT) END AS D_17_COUNT
	, S20.ACTIVE
	FROM SYS_RPT_STUDENT20 AS S20 INNER JOIN
	dbo.SYS_RPT_MST AS RM ON RM.RPT_MST_KEY = S20.RPT_MST_KEY INNER JOIN
	dbo.SYS_B_UNIVERSITY AS U ON S20.UNIVERSITY_KEY = U.UNIVERSITY_KEY INNER JOIN
	dbo.SSYS_COMBOBOX_LIST AS SL ON UPPER(U.UNIVERSITY_KIND) = SL.DATA_ID AND SL.DATA_TYPE = 'BUILD_TYPE' INNER JOIN
	dbo.SSYS_COMBOBOX_LIST AS SL1 ON U.UNIVERSITY_TYPE = SL1.DATA_ID AND SL1.DATA_TYPE = 'UNIVERSITY_TYPE' INNER JOIN
	dbo.SYS_SYSTEM_DET AS SD ON S20.DEP_DET_ID = SD.SYSTEM_DET_KEY AND SL.ACTIVE = 'Y' AND SL1.ACTIVE = 'Y' AND SD.ACTIVE = 'Y' INNER JOIN
	dbo.SYS_HEIP_EDU_SYSTEM AS HES ON SD.SCHOOL_SYSTEM = HES.BASIC_EDU_SYSTEM
	WHERE U.UNIVERSITY_TYPE NOT IN ('AIR') and SCHOOL_SYSTEM not in ('TNB1', 'TNB4')
	GROUP BY
	RM.YEAR, RM.SEMESTER, U.UNIVERSITY_ID, U.UNIVERSITY_KIND, U.UNIVERSITY_TYPE, S20.ISCED_ID, 
	SD.SCHOOL_SYSTEM, SL.DATA_NAME, SL1.DATA_NAME, U.UNIVERSITY_NAME 
	,S20.COLLEGE_NAME
	,S20.DEPARTMENT_NAME, SD.SYSTEM_NAME, HES.HEIP_EDU_SYSTEM, HES.HEIP_EDU_SYSTEM_NAME,KIND, S20.ACTIVE
) A
GROUP BY
YEAR, SEMESTER, UNIVERSITY_ID, UKIND, UTYPE, UNIVERSITY_KIND, UNIVERSITY_TYPE, UNIVERSITY_NAME, ACTIVE
ORDER BY YEAR,UNIVERSITY_ID", "");
            base.DetailSql = string.Format(@"", "");
            base.Formtype = Type;
            base.SumResultHeader = string.Empty;
            base.DataBind();
        }
        public override void BeginCreateSumResult(ref DataTable dt)
        {
            dt = (from row in base.FilterDataTable.AsEnumerable()
                  group row by
                  new
                  {
                      YEAR = row.Field<int>("YEAR")
                  } into g
                  orderby g.Key.YEAR
                  select new
                  {
                      YEAR = g.Key.YEAR.ToString(),
                      D_1_COUNT = string.Empty,
                      D_6_COUNT = g.Sum(x => double.Parse(x["D_7_COUNT"].ToString())),
                      D_7_COUNT = g.Sum(x => double.Parse(x["D_8_COUNT"].ToString())),
                      D_8_COUNT = g.Sum(x => double.Parse(x["D_9_COUNT"].ToString()))
                  }).AsDataTable();
            base.BeginCreateSumResult(ref dt);
        }

        public IQueryable<Table> PagerResult()
        {
            throw new NotImplementedException();
        }
    }
    //學生類59.碩士(含碩士在職)班、博士班總量內核定招生情形調查表(10月) 以「學制」統計
    public class 碩士_含碩士在職班_博士班總量內核定招生情形調查表_以學制統計 : Statisticalform, FormField
    {
        public 碩士_含碩士在職班_博士班總量內核定招生情形調查表_以學制統計(FormType Type)
            : base()
        {
            base.Table = "碩士_含碩士在職班_博士班總量內核定招生情形調查表_以學制統計";
            base.SumHeaderColumns = 17;
            base.DetailHeaderColumns = 10;
            base.SumSql = string.Format(@"SELECT
YEAR, SEMESTER, UNIVERSITY_ID, UKIND, UTYPE, 
HEIP_EDU_SYSTEM AS DEP_DET_TYPE
, UNIVERSITY_KIND AS D_1_COUNT, UNIVERSITY_TYPE AS D_2_COUNT , UNIVERSITY_NAME AS D_3_COUNT
, HEIP_EDU_SYSTEM_NAME AS D_6_COUNT
, SUM(ISNULL(D_7_COUNT, 0)) AS D_7_COUNT
, SUM(ISNULL(D_8_COUNT, 0)) AS D_8_COUNT
, SUM(ISNULL(D_9_COUNT, 0)) AS D_9_COUNT
, SUM(ISNULL(D_10_COUNT, 0)) AS D_10_COUNT
, SUM(ISNULL(D_11_COUNT, 0)) AS D_11_COUNT
, SUM(ISNULL(D_12_COUNT, 0)) AS D_12_COUNT
, SUM(ISNULL(D_13_COUNT, 0)) AS D_13_COUNT
, SUM(ISNULL(D_14_COUNT, 0)) AS D_14_COUNT
, SUM(ISNULL(D_15_COUNT, 0)) AS D_15_COUNT
, SUM(ISNULL(D_16_COUNT, 0)) AS D_16_COUNT
, SUM(ISNULL(D_17_COUNT, 0)) AS D_17_COUNT
, SUM(ISNULL(D_15_COUNT, 0))+SUM(ISNULL(D_16_COUNT, 0))+SUM(ISNULL(D_17_COUNT, 0)) AS D_18_COUNT

, ACTIVE
FROM
(
	SELECT
	RM.YEAR, RM.SEMESTER, U.UNIVERSITY_ID, U.UNIVERSITY_KIND AS UKIND
	, CASE U.UNIVERSITY_TYPE WHEN 'Rel' THEN 'Reg' ELSE U.UNIVERSITY_TYPE END AS UTYPE
	, SUBSTRING(S20.ISCED_ID, 1, 4) AS CLASS_ID, 
	SD.SCHOOL_SYSTEM AS DEP_DET_TYPE
	, SL.DATA_NAME AS UNIVERSITY_KIND	
	, CASE SL1.DATA_NAME WHEN '宗教研修學院' THEN '一般大學' ELSE SL1.DATA_NAME END AS UNIVERSITY_TYPE
	, U.UNIVERSITY_NAME 
	,S20.COLLEGE_NAME
	,S20.DEPARTMENT_NAME, SD.SYSTEM_NAME, HES.HEIP_EDU_SYSTEM, HES.HEIP_EDU_SYSTEM_NAME
	,CASE WHEN KIND = 'A' THEN SUM(AUDITION_COUNT) END AS D_7_COUNT
	,CASE WHEN KIND = 'A' THEN SUM(EXAMINATION_COUNT) END AS D_8_COUNT
	,CASE WHEN KIND = 'B' THEN SUM(AUDITION_COUNT) END AS D_9_COUNT
	,CASE WHEN KIND = 'B' THEN SUM(EXAMINATION_COUNT) END AS D_10_COUNT
	,CASE WHEN KIND = 'B' THEN SUM(PHD_COUNT) END AS D_11_COUNT
	,CASE WHEN KIND = 'C' THEN SUM(AUDITION_COUNT) END AS D_12_COUNT
	,CASE WHEN KIND = 'C' THEN SUM(EXAMINATION_COUNT) END AS D_13_COUNT
	,CASE WHEN KIND = 'C' THEN SUM(PHD_COUNT) END AS D_14_COUNT
	,CASE WHEN KIND = 'D' THEN SUM(AUDITION_COUNT) END AS D_15_COUNT
	,CASE WHEN KIND = 'D' THEN SUM(EXAMINATION_COUNT) END AS D_16_COUNT
	,CASE WHEN KIND = 'D' THEN SUM(PHD_COUNT) END AS D_17_COUNT
	, S20.ACTIVE
	,HES.SORTING_CODE
	FROM SYS_RPT_STUDENT20 AS S20 INNER JOIN
	dbo.SYS_RPT_MST AS RM ON RM.RPT_MST_KEY = S20.RPT_MST_KEY INNER JOIN
	dbo.SYS_B_UNIVERSITY AS U ON S20.UNIVERSITY_KEY = U.UNIVERSITY_KEY INNER JOIN
	dbo.SSYS_COMBOBOX_LIST AS SL ON UPPER(U.UNIVERSITY_KIND) = SL.DATA_ID AND SL.DATA_TYPE = 'BUILD_TYPE' INNER JOIN
	dbo.SSYS_COMBOBOX_LIST AS SL1 ON U.UNIVERSITY_TYPE = SL1.DATA_ID AND SL1.DATA_TYPE = 'UNIVERSITY_TYPE' INNER JOIN
	dbo.SYS_SYSTEM_DET AS SD ON S20.DEP_DET_ID = SD.SYSTEM_DET_KEY AND SL.ACTIVE = 'Y' AND SL1.ACTIVE = 'Y' AND SD.ACTIVE = 'Y' INNER JOIN
	dbo.SYS_HEIP_EDU_SYSTEM AS HES ON SD.SCHOOL_SYSTEM = HES.BASIC_EDU_SYSTEM
	WHERE U.UNIVERSITY_TYPE NOT IN ('AIR') and SCHOOL_SYSTEM not in ('TNB1', 'TNB4')
	GROUP BY
	RM.YEAR, RM.SEMESTER, U.UNIVERSITY_ID, U.UNIVERSITY_KIND, U.UNIVERSITY_TYPE, S20.ISCED_ID, 
	SD.SCHOOL_SYSTEM, SL.DATA_NAME, SL1.DATA_NAME, U.UNIVERSITY_NAME 
	,S20.COLLEGE_NAME,HES.SORTING_CODE
	,S20.DEPARTMENT_NAME, SD.SYSTEM_NAME, HES.HEIP_EDU_SYSTEM, HES.HEIP_EDU_SYSTEM_NAME,KIND, S20.ACTIVE
) A
GROUP BY
YEAR, SEMESTER, UNIVERSITY_ID, UKIND, UTYPE, 
HEIP_EDU_SYSTEM, UNIVERSITY_KIND, UNIVERSITY_TYPE, UNIVERSITY_NAME
, HEIP_EDU_SYSTEM_NAME, SORTING_CODE,ACTIVE
ORDER BY YEAR,UNIVERSITY_ID,SORTING_CODE", "");
            base.DetailSql = string.Format(@"", "");
            base.Formtype = Type;
            base.SumResultHeader = string.Empty;
            base.DataBind();
        }
        public override void BeginCreateSumResult(ref DataTable dt)
        {
            dt = (from row in base.FilterDataTable.AsEnumerable()
                  group row by
                  new
                  {
                      YEAR = row.Field<int>("YEAR")
                  } into g
                  orderby g.Key.YEAR
                  select new
                  {
                      YEAR = g.Key.YEAR.ToString(),
                      D_1_COUNT = string.Empty,
                      D_6_COUNT = g.Sum(x => double.Parse(x["D_7_COUNT"].ToString())),
                      D_7_COUNT = g.Sum(x => double.Parse(x["D_8_COUNT"].ToString())),
                      D_8_COUNT = g.Sum(x => double.Parse(x["D_9_COUNT"].ToString()))
                  }).AsDataTable();
            base.BeginCreateSumResult(ref dt);
        }

        public IQueryable<Table> PagerResult()
        {
            throw new NotImplementedException();
        }
    }
    //61.學士班以下學生延長修業年限統計表-以「校」統計(3、10月) 
    public class 副學士_學士班學生延長修業年限統計表_以校統計 : Statisticalform, FormField
    {
        public 副學士_學士班學生延長修業年限統計表_以校統計(FormType Type)
            : base()
        {
            base.Table = "副學士_學士班學生延長修業年限統計表_以校統計_以校統計";
            base.SumHeaderColumns = 14;
            base.DetailHeaderColumns = 10;
            base.SumSql = string.Format(@"select
	YEAR,SEMESTER, UNIVERSITY_ID, UKIND, UTYPE--,HEIP_EDU_SYSTEM AS DEP_DET_TYPE, FILTER1,FILTER2
	,D_1_COUNT, D_2_COUNT, D_3_COUNT	
	--,D_4_COUNT,D_5_COUNT	,D_6_COUNT
	,DELAY_TIME AS D_7_COUNT
	,sum(ISNULL(factor1,0)) as D_8_COUNT
	,sum(ISNULL(factor2,0)) as D_9_COUNT
	,sum(ISNULL(factor3,0)) as D_10_COUNT
	,sum(ISNULL(factor4,0)) as D_11_COUNT
	,sum(ISNULL(factor5,0)) as D_12_COUNT
	,sum(ISNULL(factor6,0)) as D_13_COUNT
	,sum(ISNULL(factor7,0)) as D_14_COUNT
	,sum(ISNULL(factor1,0))+sum(ISNULL(factor2,0))+sum(ISNULL(factor3,0))+sum(ISNULL(factor4,0))+sum(ISNULL(factor5,0))+sum(ISNULL(factor6,0))+sum(ISNULL(factor7,0)) as D_15_COUNT
	,ACTIVE
	--,SORTING_CODE
	from
	(
		SELECT
		RM.YEAR,RM.SEMESTER, UNIVERSITY_ID, U.UNIVERSITY_KIND AS UKIND
		, CASE U.UNIVERSITY_TYPE WHEN 'Rel' THEN 'Reg' ELSE U.UNIVERSITY_TYPE END AS UTYPE
		--,HEIP_EDU_SYSTEM,GENDER AS FILTER1, STATUS AS FILTER2
		,SL.DATA_NAME AS D_1_COUNT		
		, CASE SL1.DATA_NAME WHEN '宗教研修學院' THEN '一般大學' ELSE SL1.DATA_NAME END AS D_2_COUNT
		, UNIVERSITY_NAME AS D_3_COUNT
		--,HEIP_EDU_SYSTEM_NAME AS D_4_COUNT
		--,SL2.DATA_NAME AS D_5_COUNT
		--,CASE WHEN STATUS = 'Y' THEN '原住民族學生' ELSE '非原住民族學生' END AS D_6_COUNT
		,DELAY_TIME
		,case when FACTOR = '1' then sum(count) end as factor1
		,case when FACTOR = '2' then sum(count) end as factor2
		,case when FACTOR = '3' then sum(count) end as factor3
		,case when FACTOR = '4' then sum(count) end as factor4
		,case when FACTOR = '5' then sum(count) end as factor5
		,case when FACTOR = '6' then sum(count) end as factor6
		,case when FACTOR = '7' then sum(count) end as factor7
		,S21.ACTIVE
		--,HES.SORTING_CODE
		FROM SYS_RPT_STUDENT21 S21
		INNER JOIN SYS_RPT_MST AS RM ON RM.RPT_MST_KEY = S21.RPT_MST_KEY
		INNER JOIN SYS_B_UNIVERSITY AS U ON S21.UNIVERSITY_KEY = U.UNIVERSITY_KEY
		INNER JOIN SSYS_COMBOBOX_LIST AS SL ON UPPER(U.UNIVERSITY_KIND) = SL.DATA_ID AND SL.DATA_TYPE = 'BUILD_TYPE' 
		INNER JOIN SSYS_COMBOBOX_LIST AS SL1 ON U.UNIVERSITY_TYPE = SL1.DATA_ID AND SL1.DATA_TYPE = 'UNIVERSITY_TYPE'
		INNER JOIN SSYS_COMBOBOX_LIST AS SL2 ON S21.GENDER = SL2.DATA_ID AND SL2.DATA_TYPE = 'GENDER'
		INNER JOIN SYS_SYSTEM_DET AS SD ON S21.DEP_DET_ID = SD.SYSTEM_DET_KEY
		INNER JOIN SYS_HEIP_EDU_SYSTEM AS HES ON SD.SCHOOL_SYSTEM = HES.BASIC_EDU_SYSTEM
		where hes.level in ('B1','B') and HEIP_EDU_SYSTEM NOT LIKE '%T%'
		group by 
		S21.ACTIVE, FACTOR,DELAY_TIME,RM.YEAR,RM.SEMESTER, UNIVERSITY_ID, U.UNIVERSITY_KIND, U.UNIVERSITY_TYPE
		,SL.DATA_NAME, SL1.DATA_NAME, UNIVERSITY_NAME
		--, SL2.DATA_NAME,STATUS,GENDER,HEIP_EDU_SYSTEM,HEIP_EDU_SYSTEM_NAME,HES.SORTING_CODE		
	)a	
	GROUP BY
	YEAR,SEMESTER, UNIVERSITY_ID, UKIND, UTYPE,D_1_COUNT, D_2_COUNT, D_3_COUNT
	,DELAY_TIME,ACTIVE
	--,D_4_COUNT,D_5_COUNT,D_6_COUNT,FILTER1,FILTER2,HEIP_EDU_SYSTEM,SORTING_CODE
	order by YEAR,SEMESTER,UNIVERSITY_ID", "");
            base.DetailSql = string.Format(@"", "");
            base.Formtype = Type;
            base.SumResultHeader = string.Empty;
            base.DataBind();
        }
        public override void BeginCreateSumResult(ref DataTable dt)
        {
            dt = (from row in base.FilterDataTable.AsEnumerable()
                  group row by
                  new
                  {
                      YEAR = row.Field<int>("YEAR"),
                      SEMESTER = row.Field<int>("SEMESTER")
                  } into g
                  orderby g.Key.YEAR
                  select new
                  {
                      YEAR = g.Key.YEAR.ToString(),
                      SEMESTER = g.Key.SEMESTER.ToString(),
                      D_1_COUNT = string.Empty,
                      D_6_COUNT = g.Sum(x => double.Parse(x["D_7_COUNT"].ToString())),
                      D_7_COUNT = g.Sum(x => double.Parse(x["D_8_COUNT"].ToString())),
                      D_8_COUNT = g.Sum(x => double.Parse(x["D_9_COUNT"].ToString()))
                  }).AsDataTable();
            base.BeginCreateSumResult(ref dt);
        }

        public IQueryable<Table> PagerResult()
        {
            throw new NotImplementedException();
        }
    }
    //62.學士班以下學生延長修業年限統計表-以「系」統計(3、10月) 
    public class 副學士_學士班學生延長修業年限統計表_以系統計 : Statisticalform, FormField
    {
        public 副學士_學士班學生延長修業年限統計表_以系統計(FormType Type)
            : base()
        {
            base.Table = "副學士_學士班學生延長修業年限統計表_以系統計_以系統計";
            base.SumHeaderColumns = 17;
            base.DetailHeaderColumns = 10;
            base.SumSql = string.Format(@"select
	YEAR,SEMESTER, UNIVERSITY_ID, UKIND, UTYPE
	, SUBSTRING(DID, 1, 4) AS CLASS_ID, HEIP_EDU_SYSTEM AS DEP_DET_TYPE
	,D_1_COUNT, D_2_COUNT, D_3_COUNT
	, CASE WHEN DID IS NULL THEN '統計處編碼中' ELSE SUBSTRING(DID, 1, 5) END as DEPARTMENT_ID
	,D_4_COUNT
	, HEIP_EDU_SYSTEM_NAME AS D_6_COUNT
	,DELAY_TIME AS D_7_COUNT
	,sum(ISNULL(factor1,0)) as D_8_COUNT
	,sum(ISNULL(factor2,0)) as D_9_COUNT
	,sum(ISNULL(factor3,0)) as D_10_COUNT
	,sum(ISNULL(factor4,0)) as D_11_COUNT
	,sum(ISNULL(factor5,0)) as D_12_COUNT
	,sum(ISNULL(factor6,0)) as D_13_COUNT
	,sum(ISNULL(factor7,0)) as D_14_COUNT
	,sum(ISNULL(factor1,0))+sum(ISNULL(factor2,0))+sum(ISNULL(factor3,0))+sum(ISNULL(factor4,0))+sum(ISNULL(factor5,0))+sum(ISNULL(factor6,0))+sum(ISNULL(factor7,0)) as D_15_COUNT
	,ACTIVE	
	--,SORTING_CODE
	from
	(
		SELECT
		RM.YEAR,RM.SEMESTER, UNIVERSITY_ID, U.UNIVERSITY_KIND AS UKIND
		, CASE U.UNIVERSITY_TYPE WHEN 'Rel' THEN 'Reg' ELSE U.UNIVERSITY_TYPE END AS UTYPE
		--,DEPARTMENT_ID AS DID
		,ISCED_ID AS DID
		,SL.DATA_NAME AS D_1_COUNT		
		, CASE SL1.DATA_NAME WHEN '宗教研修學院' THEN '一般大學' ELSE SL1.DATA_NAME END AS D_2_COUNT
		, UNIVERSITY_NAME AS D_3_COUNT
		,DEPARTMENT_NAME AS D_4_COUNT
		, HES.HEIP_EDU_SYSTEM, HES.HEIP_EDU_SYSTEM_NAME
		,DELAY_TIME
		,case when FACTOR = '1' then sum(count) end as factor1
		,case when FACTOR = '2' then sum(count) end as factor2
		,case when FACTOR = '3' then sum(count) end as factor3
		,case when FACTOR = '4' then sum(count) end as factor4
		,case when FACTOR = '5' then sum(count) end as factor5
		,case when FACTOR = '6' then sum(count) end as factor6
		,case when FACTOR = '7' then sum(count) end as factor7
		,S21.ACTIVE
		--,HES.SORTING_CODE
		FROM SYS_RPT_STUDENT21 S21
		INNER JOIN SYS_RPT_MST AS RM ON RM.RPT_MST_KEY = S21.RPT_MST_KEY
		INNER JOIN SYS_B_UNIVERSITY AS U ON S21.UNIVERSITY_KEY = U.UNIVERSITY_KEY
		INNER JOIN SSYS_COMBOBOX_LIST AS SL ON UPPER(U.UNIVERSITY_KIND) = SL.DATA_ID AND SL.DATA_TYPE = 'BUILD_TYPE' 
		INNER JOIN SSYS_COMBOBOX_LIST AS SL1 ON U.UNIVERSITY_TYPE = SL1.DATA_ID AND SL1.DATA_TYPE = 'UNIVERSITY_TYPE'
		INNER JOIN SSYS_COMBOBOX_LIST AS SL2 ON S21.GENDER = SL2.DATA_ID AND SL2.DATA_TYPE = 'GENDER'
		INNER JOIN SYS_SYSTEM_DET AS SD ON S21.DEP_DET_ID = SD.SYSTEM_DET_KEY
		INNER JOIN SYS_HEIP_EDU_SYSTEM AS HES ON SD.SCHOOL_SYSTEM = HES.BASIC_EDU_SYSTEM
		group by 
		S21.ACTIVE, FACTOR,DELAY_TIME,RM.YEAR,RM.SEMESTER, UNIVERSITY_ID, U.UNIVERSITY_KIND, U.UNIVERSITY_TYPE
		,SL.DATA_NAME, SL1.DATA_NAME, SL2.DATA_NAME, UNIVERSITY_NAME,DEPARTMENT_NAME
		--,DEPARTMENT_ID
		,ISCED_ID
		, HES.HEIP_EDU_SYSTEM, HES.HEIP_EDU_SYSTEM_NAME--,HES.SORTING_CODE
	)a
	WHERE HEIP_EDU_SYSTEM IN ('2R','5','4R')
	GROUP BY
	YEAR,SEMESTER, UNIVERSITY_ID, UKIND, UTYPE,DID,D_1_COUNT, D_2_COUNT, D_3_COUNT
	,D_4_COUNT,DELAY_TIME,ACTIVE, HEIP_EDU_SYSTEM, HEIP_EDU_SYSTEM_NAME--,SORTING_CODE
	ORDER BY
	YEAR,SEMESTER,UNIVERSITY_ID,DID--,SORTING_CODE", "");
            base.DetailSql = string.Format(@"", "");
            base.Formtype = Type;
            base.SumResultHeader = string.Empty;
            base.DataBind();
        }
        public override void BeginCreateSumResult(ref DataTable dt)
        {
            dt = (from row in base.FilterDataTable.AsEnumerable()
                  group row by
                  new
                  {
                      YEAR = row.Field<int>("YEAR"),
                      SEMESTER = row.Field<int>("SEMESTER")
                  } into g
                  orderby g.Key.YEAR
                  select new
                  {
                      YEAR = g.Key.YEAR.ToString(),
                      SEMESTER = g.Key.SEMESTER.ToString(),
                      D_1_COUNT = string.Empty,
                      D_6_COUNT = g.Sum(x => double.Parse(x["D_7_COUNT"].ToString())),
                      D_7_COUNT = g.Sum(x => double.Parse(x["D_8_COUNT"].ToString())),
                      D_8_COUNT = g.Sum(x => double.Parse(x["D_9_COUNT"].ToString()))
                  }).AsDataTable();
            base.BeginCreateSumResult(ref dt);
        }

        public IQueryable<Table> PagerResult()
        {
            throw new NotImplementedException();
        }
    }
    //學生類63.學士班以下學生延長修業年限統計表(3、10月)
    public class 副學士_學士班學生延長修業年限統計表 : Statisticalform, FormField
    {
        public 副學士_學士班學生延長修業年限統計表(FormType Type)
            : base()
        {
            base.Table = "副學士_學士班學生延長修業年限統計表";
            base.SumHeaderColumns = 20;
            base.DetailHeaderColumns = 11;
            base.SumSql = string.Format(@"select
	YEAR,SEMESTER, UNIVERSITY_ID, UKIND, UTYPE, SUBSTRING(DID, 1, 4) AS CLASS_ID, HEIP_EDU_SYSTEM AS DEP_DET_TYPE, FILTER1,FILTER2
	,D_1_COUNT, D_2_COUNT, D_3_COUNT	
	,D_4_COUNT
	--,DID AS DEPARTMENT_ID
	, CASE WHEN DID IS NULL THEN '統計處編碼中' ELSE SUBSTRING(DID, 1, 5) END as DEPARTMENT_ID
	,D_5_COUNT
	,D_6_COUNT
	,D_7_COUNT
	,D_8_COUNT
	,DELAY_TIME AS D_9_COUNT
	,sum(ISNULL(factor1,0)) as D_10_COUNT
	,sum(ISNULL(factor2,0)) as D_11_COUNT
	,sum(ISNULL(factor3,0)) as D_12_COUNT
	,sum(ISNULL(factor4,0)) as D_13_COUNT
	,sum(ISNULL(factor5,0)) as D_14_COUNT
	,sum(ISNULL(factor6,0)) as D_15_COUNT
	,sum(ISNULL(factor7,0)) as D_16_COUNT
	,sum(ISNULL(factor1,0))+sum(ISNULL(factor2,0))+sum(ISNULL(factor3,0))+sum(ISNULL(factor4,0))+sum(ISNULL(factor5,0))+sum(ISNULL(factor6,0))+sum(ISNULL(factor7,0)) as D_17_COUNT
	,ACTIVE
	,SORTING_CODE
	from
	(
		SELECT
		RM.YEAR,RM.SEMESTER, UNIVERSITY_ID, U.UNIVERSITY_KIND AS UKIND
		, CASE U.UNIVERSITY_TYPE WHEN 'Rel' THEN 'Reg' ELSE U.UNIVERSITY_TYPE END AS UTYPE
		--,DEPARTMENT_ID AS DID
		,ISCED_ID AS DID
		,HEIP_EDU_SYSTEM,GENDER AS FILTER1, STATUS AS FILTER2
		,SL.DATA_NAME AS D_1_COUNT		
		, CASE SL1.DATA_NAME WHEN '宗教研修學院' THEN '一般大學' ELSE SL1.DATA_NAME END AS D_2_COUNT
		, UNIVERSITY_NAME AS D_3_COUNT
		,COLLEGE_NAME AS D_4_COUNT
		,DEPARTMENT_NAME AS D_5_COUNT
		,HEIP_EDU_SYSTEM_NAME AS D_6_COUNT
		,SL2.DATA_NAME AS D_7_COUNT
		,CASE WHEN STATUS = 'Y' THEN '原住民族學生' ELSE '非原住民族學生' END AS D_8_COUNT
		,DELAY_TIME
		,case when FACTOR = '1' then sum(count) end as factor1
		,case when FACTOR = '2' then sum(count) end as factor2
		,case when FACTOR = '3' then sum(count) end as factor3
		,case when FACTOR = '4' then sum(count) end as factor4
		,case when FACTOR = '5' then sum(count) end as factor5
		,case when FACTOR = '6' then sum(count) end as factor6
		,case when FACTOR = '7' then sum(count) end as factor7
		,S21.ACTIVE
		,HES.SORTING_CODE
		FROM SYS_RPT_STUDENT21 S21
		INNER JOIN SYS_RPT_MST AS RM ON RM.RPT_MST_KEY = S21.RPT_MST_KEY
		INNER JOIN SYS_B_UNIVERSITY AS U ON S21.UNIVERSITY_KEY = U.UNIVERSITY_KEY
		INNER JOIN SSYS_COMBOBOX_LIST AS SL ON UPPER(U.UNIVERSITY_KIND) = SL.DATA_ID AND SL.DATA_TYPE = 'BUILD_TYPE' 
		INNER JOIN SSYS_COMBOBOX_LIST AS SL1 ON U.UNIVERSITY_TYPE = SL1.DATA_ID AND SL1.DATA_TYPE = 'UNIVERSITY_TYPE'
		INNER JOIN SSYS_COMBOBOX_LIST AS SL2 ON S21.GENDER = SL2.DATA_ID AND SL2.DATA_TYPE = 'GENDER'
		INNER JOIN SYS_SYSTEM_DET AS SD ON S21.DEP_DET_ID = SD.SYSTEM_DET_KEY
		INNER JOIN SYS_HEIP_EDU_SYSTEM AS HES ON SD.SCHOOL_SYSTEM = HES.BASIC_EDU_SYSTEM
		where hes.level in ('B1','B') --AND HEIP_EDU_SYSTEM NOT LIKE '%T%'
		group by 
		S21.ACTIVE, FACTOR,DELAY_TIME,RM.YEAR,RM.SEMESTER, UNIVERSITY_ID, U.UNIVERSITY_KIND, U.UNIVERSITY_TYPE
		,SL.DATA_NAME, SL1.DATA_NAME, SL2.DATA_NAME, UNIVERSITY_NAME,HEIP_EDU_SYSTEM,HEIP_EDU_SYSTEM_NAME,GENDER,STATUS
		,HES.SORTING_CODE,DEPARTMENT_NAME,COLLEGE_NAME
		--,DEPARTMENT_ID
		,ISCED_ID
	)a
	where HEIP_EDU_SYSTEM NOT LIKE '%T%'
	GROUP BY
	YEAR,SEMESTER, UNIVERSITY_ID, UKIND, UTYPE,DID,HEIP_EDU_SYSTEM,D_1_COUNT, D_2_COUNT, D_3_COUNT
	,D_4_COUNT,D_5_COUNT,D_6_COUNT,D_7_COUNT,D_8_COUNT,FILTER1,FILTER2,DELAY_TIME,ACTIVE,SORTING_CODE
ORDER BY
YEAR,SEMESTER,UNIVERSITY_ID,DID,SORTING_CODE,FILTER1 DESC, FILTER2 DESC", "");            
            base.DetailSql = string.Format(@"", "");
            base.Formtype = Type;
            base.SumResultHeader = string.Empty;
            base.DataBind();
        }
        public override void BeginCreateSumResult(ref DataTable dt)
        {
            dt = (from row in base.FilterDataTable.AsEnumerable()
                  group row by
                  new
                  {
                      YEAR = row.Field<int>("YEAR"),
                      SEMESTER = row.Field<int>("SEMESTER")
                  } into g
                  orderby g.Key.YEAR
                  select new
                  {
                      YEAR = g.Key.YEAR.ToString(),
                      SEMESTER = g.Key.SEMESTER.ToString(),
                      D_1_COUNT = string.Empty,
                      D_6_COUNT = g.Sum(x => double.Parse(x["D_7_COUNT"].ToString())),
                      D_7_COUNT = g.Sum(x => double.Parse(x["D_8_COUNT"].ToString())),
                      D_8_COUNT = g.Sum(x => double.Parse(x["D_9_COUNT"].ToString()))
                  }).AsDataTable();
            base.BeginCreateSumResult(ref dt);
        }

        public IQueryable<Table> PagerResult()
        {
            throw new NotImplementedException();
        }
    }
    //日間學士班(含副學士)畢業生通過全校性英語能力
    public class 日間學士班_含副學士畢業生通過全校性英語能力 : Statisticalform, FormField
    {
        public 日間學士班_含副學士畢業生通過全校性英語能力(FormType Type)
            : base()
        {
            base.Table = "日間學士班_含副學士畢業生通過全校性英語能力";
            base.SumHeaderColumns = 9;
            base.DetailHeaderColumns = 10;
            base.SumSql = string.Format(@"SELECT
YEAR	
,UNIVERSITY_ID	
,UKIND	
,UTYPE	
,[REQUIRED]	AS FILTER1
,D_1_COUNT	
,D_2_COUNT	
,D_3_COUNT	
,D_4_COUNT	
,SUM(ISNULL(YMaleCount,0)) AS D_8_COUNT	
,SUM(ISNULL(YFemaleCount,0)) AS D_9_COUNT	
,SUM(ISNULL(NMaleCount,0)) AS D_10_COUNT	
,SUM(ISNULL(NFemaleCount,0)) AS D_11_COUNT	
,ACTIVE	
FROM
(	
	select
	RM.YEAR
	,U.UNIVERSITY_ID
	,U.UNIVERSITY_KIND AS UKIND
	, CASE U.UNIVERSITY_TYPE WHEN 'Rel' THEN 'Reg' ELSE U.UNIVERSITY_TYPE END AS UTYPE
	,[REQUIRED]	
	,SL1.DATA_NAME AS D_1_COUNT
	, CASE SL2.DATA_NAME WHEN '宗教研修學院' THEN '一般大學' ELSE SL2.DATA_NAME END AS D_2_COUNT
	,U.UNIVERSITY_NAME AS D_3_COUNT		
	,SL3.DATA_NAME AS D_4_COUNT	
	,CASE WHEN GRADUATION = 'Y' AND GENDER = 'Male' then sum(count) ELSE 0 END as YMaleCount
	,CASE WHEN GRADUATION = 'Y' AND GENDER = 'Female' then sum(count) ELSE 0 END as YFemaleCount
	,CASE WHEN GRADUATION = 'N' AND GENDER = 'Male' then sum(count) ELSE 0 END as NMaleCount
	,CASE WHEN GRADUATION = 'N' AND GENDER = 'Female' then sum(count) ELSE 0 END as NFemaleCount	
	,SRG.ACTIVE
	from SBR_REQUIREMENT_FOR_GRADUATION SRG
	JOIN ENGLISH_REQUIREMENT_FOR_GRADUATION ERG ON ERG.REQUIREMENT_KEY = UNIVERSITY_REQUIREMENT_KEY
	JOIN dbo.SYS_RPT_MST RM ON RM.RPT_MST_KEY = SRG.RPT_MST_KEY
	JOIN dbo.SYS_B_UNIVERSITY U ON SRG.UNIVERSITY_KEY = U.UNIVERSITY_KEY	
	JOIN dbo.SSYS_COMBOBOX_LIST AS SL1 ON Upper(U.UNIVERSITY_KIND) = SL1.DATA_ID AND SL1.DATA_TYPE = 'BUILD_TYPE'
	JOIN dbo.SSYS_COMBOBOX_LIST AS SL2 ON U.UNIVERSITY_TYPE = SL2.DATA_ID AND SL2.DATA_TYPE = 'UNIVERSITY_TYPE'
	JOIN dbo.SSYS_COMBOBOX_LIST AS SL3 ON SRG.[REQUIRED] = SL3.DATA_ID AND SL3.DATA_TYPE = 'YN'
	--JOIN dbo.SSYS_COMBOBOX_LIST AS SL4 ON ERG.[TARGET] = SL4.DATA_ID AND SL4.DATA_TYPE = 'YN'	
	WHERE U.UNIVERSITY_TYPE NOT IN ('AIR') and [REQUIRED] = 'Y'
	GROUP BY
	RM.YEAR	,U.UNIVERSITY_ID,U.UNIVERSITY_KIND,U.UNIVERSITY_TYPE
	,[REQUIRED],SL1.DATA_NAME,SL2.DATA_NAME,U.UNIVERSITY_NAME,SL3.DATA_NAME
	, GRADUATION, GENDER
	,SRG.ACTIVE
)TOP1
GROUP BY
YEAR,UNIVERSITY_ID,UKIND,UTYPE,[REQUIRED]
,D_1_COUNT,D_2_COUNT,D_3_COUNT,D_4_COUNT,ACTIVE
ORDER BY 
YEAR,UNIVERSITY_ID,FILTER1", "");
            base.DetailSql = string.Format(@"SELECT
YEAR	
,UNIVERSITY_ID	
,UKIND	
,UTYPE	
,[REQUIRED]	AS FILTER1
,[TARGET] AS FILTER2
,D_1_COUNT	
,D_2_COUNT	
,D_3_COUNT	
,D_4_COUNT
,D_5_COUNT
,D_6_COUNT
,CEFB1 AS D_7_COUNT
,SUM(ISNULL(YMaleCount,0)) AS D_8_COUNT	
,SUM(ISNULL(YFemaleCount,0)) AS D_9_COUNT	
--,SUM(ISNULL(NMaleCount,0)) AS D_10_COUNT	
--,SUM(ISNULL(NFemaleCount,0)) AS D_11_COUNT	
,ACTIVE	
FROM
(	
	select
	RM.YEAR
	,U.UNIVERSITY_ID
	,U.UNIVERSITY_KIND AS UKIND
	, CASE U.UNIVERSITY_TYPE WHEN 'Rel' THEN 'Reg' ELSE U.UNIVERSITY_TYPE END AS UTYPE
	,[REQUIRED]	
	,[TARGET]
	,SL1.DATA_NAME AS D_1_COUNT
	, CASE SL2.DATA_NAME WHEN '宗教研修學院' THEN '一般大學' ELSE SL2.DATA_NAME END AS D_2_COUNT
	,U.UNIVERSITY_NAME AS D_3_COUNT		
	,SL3.DATA_NAME AS D_4_COUNT
	,EXAMINATION_CHT_NAME AS D_5_COUNT
	,SCORE AS D_6_COUNT
	,SL4.DATA_NAME AS CEFB1
	,CASE WHEN GRADUATION = 'Y' AND GENDER = 'Male' then sum(count) ELSE 0 END as YMaleCount
	,CASE WHEN GRADUATION = 'Y' AND GENDER = 'Female' then sum(count) ELSE 0 END as YFemaleCount
	--,CASE WHEN GRADUATION = 'N' AND GENDER = 'Male' then sum(count) ELSE 0 END as NMaleCount
	--,CASE WHEN GRADUATION = 'N' AND GENDER = 'Female' then sum(count) ELSE 0 END as NFemaleCount	
	,SRG.ACTIVE
	from SBR_REQUIREMENT_FOR_GRADUATION SRG
	JOIN ENGLISH_REQUIREMENT_FOR_GRADUATION ERG ON ERG.REQUIREMENT_KEY = UNIVERSITY_REQUIREMENT_KEY
	JOIN dbo.SYS_RPT_MST RM ON RM.RPT_MST_KEY = SRG.RPT_MST_KEY
	JOIN dbo.SYS_B_UNIVERSITY U ON SRG.UNIVERSITY_KEY = U.UNIVERSITY_KEY	
	JOIN dbo.SSYS_COMBOBOX_LIST AS SL1 ON Upper(U.UNIVERSITY_KIND) = SL1.DATA_ID AND SL1.DATA_TYPE = 'BUILD_TYPE'
	JOIN dbo.SSYS_COMBOBOX_LIST AS SL2 ON U.UNIVERSITY_TYPE = SL2.DATA_ID AND SL2.DATA_TYPE = 'UNIVERSITY_TYPE'
	JOIN dbo.SSYS_COMBOBOX_LIST AS SL3 ON SRG.[REQUIRED] = SL3.DATA_ID AND SL3.DATA_TYPE = 'YN'
	JOIN dbo.SSYS_COMBOBOX_LIST AS SL4 ON ERG.[TARGET] = SL4.DATA_ID AND SL4.DATA_TYPE = 'YN'	
	WHERE U.UNIVERSITY_TYPE NOT IN ('AIR') AND [REQUIRED] = 'Y'
	GROUP BY
	RM.YEAR	,U.UNIVERSITY_ID,U.UNIVERSITY_KIND,U.UNIVERSITY_TYPE
	,[REQUIRED],SL1.DATA_NAME,SL2.DATA_NAME,U.UNIVERSITY_NAME,SL3.DATA_NAME
	, GRADUATION, GENDER,EXAMINATION_CHT_NAME,SCORE,SL4.DATA_NAME,[TARGET]
	,SRG.ACTIVE
)TOP1
GROUP BY
YEAR,UNIVERSITY_ID,UKIND,UTYPE,[REQUIRED]
,D_1_COUNT,D_2_COUNT,D_3_COUNT,D_4_COUNT,D_5_COUNT,D_6_COUNT,CEFB1,[TARGET]
,ACTIVE
ORDER BY 
YEAR,UNIVERSITY_ID,FILTER1", "");
            base.Formtype = Type;
            base.SumResultHeader = string.Empty;
            base.DataBind();
        }
        public override void BeginCreateSumResult(ref DataTable dt)
        {
            dt = (from row in base.FilterDataTable.AsEnumerable()
                  group row by
                  new
                  {
                      YEAR = row.Field<int>("YEAR"),
                      SEMESTER = row.Field<int>("SEMESTER")
                  } into g
                  orderby g.Key.YEAR
                  select new
                  {
                      YEAR = g.Key.YEAR.ToString(),
                      SEMESTER = g.Key.SEMESTER.ToString(),
                      D_1_COUNT = string.Empty,
                      D_8_COUNT = g.Sum(x => double.Parse(x["D_8_COUNT"].ToString())),
                      D_9_COUNT = g.Sum(x => double.Parse(x["D_9_COUNT"].ToString()))

                  }).AsDataTable();
            base.BeginCreateSumResult(ref dt);
        }

        public IQueryable<Table> PagerResult()
        {
            throw new NotImplementedException();
        }
    }
    //日間學士班_含副學士畢業生通過各系英語能力
    public class 日間學士班_含副學士畢業生通過各系英語能力 : Statisticalform, FormField
    {
        public 日間學士班_含副學士畢業生通過各系英語能力(FormType Type)
            : base()
        {
            base.Table = "副學士_日間學士班_含副學士畢業生通過各系英語能力";
            base.SumHeaderColumns = 13;
            base.DetailHeaderColumns = 14;
            base.SumSql = string.Format(@"--學生類69.日間學士班(含副學士)畢業生通過各系(學位學程)英語能力統計表(10月)
SELECT	
YEAR	
,UNIVERSITY_ID	
,UKIND	
,UTYPE	
,CLASS_ID	
,DEP_DET_TYPE	
,IS_ENGLISH_CLASS AS FILTER1
,[REQUIRED]	AS FILTER2
--,[TARGET]	
,D_1_COUNT	
,D_2_COUNT	
,D_3_COUNT
, SUBSTRING(DEPARTMENT_ID, 1, 5) AS DEPARTMENT_ID
,D_4_COUNT	
,D_5_COUNT	
,D_6_COUNT	
,D_7_COUNT	
--,D_8_COUNT	
--,D_9_COUNT	
--,CEFB1 AS D_10_COUNT	
,SUM(ISNULL(YMaleCount,0)) AS D_11_COUNT	
,SUM(ISNULL(YFemaleCount,0)) AS D_12_COUNT	
,SUM(ISNULL(NMaleCount,0)) AS D_13_COUNT	
,SUM(ISNULL(NFemaleCount,0)) AS D_14_COUNT	
,ACTIVE	
,SORTING_CODE	
FROM	
(	
	SELECT
	RM.YEAR
	,U.UNIVERSITY_ID
	,U.UNIVERSITY_KIND AS UKIND
	, CASE U.UNIVERSITY_TYPE WHEN 'Rel' THEN 'Reg' ELSE U.UNIVERSITY_TYPE END AS UTYPE
	, SUBSTRING(ISCED_ID, 1, 4) AS CLASS_ID
	,HES.HEIP_EDU_SYSTEM AS DEP_DET_TYPE
	,IS_ENGLISH_CLASS
	,[REQUIRED]
	,[TARGET]
	,SL1.DATA_NAME AS D_1_COUNT	
	, CASE SL2.DATA_NAME WHEN '宗教研修學院' THEN '一般大學' ELSE SL2.DATA_NAME END AS D_2_COUNT
	,U.UNIVERSITY_NAME AS D_3_COUNT
	--,DEPARTMENT_ID
	,ISCED_ID AS DEPARTMENT_ID
	,DEPARTMENT_NAME AS D_4_COUNT
	,HES.HEIP_EDU_SYSTEM_NAME AS D_5_COUNT
	,CASE WHEN IS_ENGLISH_CLASS = 'Y' THEN '英語類' ELSE '非英語類' END AS D_6_COUNT
	,SL3.DATA_NAME AS D_7_COUNT
	,EXAMINATION_CHT_NAME AS D_8_COUNT
	,SCORE AS D_9_COUNT
	--,SL4.DATA_NAME AS CEFB1
	,CASE WHEN GRADUATION = 'Y' AND GENDER = 'Male' then sum(count) END as YMaleCount
	,CASE WHEN GRADUATION = 'Y' AND GENDER = 'Female' then sum(count) END as YFemaleCount
	,CASE WHEN GRADUATION = 'N' AND GENDER = 'Male' then sum(count) END as NMaleCount
	,CASE WHEN GRADUATION = 'N' AND GENDER = 'Female' then sum(count) END as NFemaleCount
	,HES.SORTING_CODE
	,SRG.ACTIVE
	from SBR_DEPARTMENT_REQUIREMENT_FOR_GRADUATION SRG
	JOIN ENGLISH_REQUIREMENT_FOR_GRADUATION ERG ON ERG.REQUIREMENT_KEY = DEPARTMENT_REQUIREMENT_KEY
	JOIN dbo.SYS_RPT_MST RM ON RM.RPT_MST_KEY = SRG.RPT_MST_KEY
	JOIN dbo.SYS_B_UNIVERSITY U ON SRG.UNIVERSITY_KEY = U.UNIVERSITY_KEY
	JOIN dbo.SYS_SYSTEM_DET AS SD ON SRG.DEP_DET_ID = SD.SYSTEM_DET_KEY 
	JOIN dbo.SYS_HEIP_EDU_SYSTEM AS HES ON SD.SCHOOL_SYSTEM = HES.BASIC_EDU_SYSTEM
	JOIN dbo.SSYS_COMBOBOX_LIST AS SL1 ON Upper(U.UNIVERSITY_KIND) = SL1.DATA_ID AND SL1.DATA_TYPE = 'BUILD_TYPE'
	JOIN dbo.SSYS_COMBOBOX_LIST AS SL2 ON U.UNIVERSITY_TYPE = SL2.DATA_ID AND SL2.DATA_TYPE = 'UNIVERSITY_TYPE'
	JOIN dbo.SSYS_COMBOBOX_LIST AS SL3 ON SRG.[REQUIRED] = SL3.DATA_ID AND SL3.DATA_TYPE = 'YN'
	--JOIN dbo.SSYS_COMBOBOX_LIST AS SL4 ON ERG.[TARGET] = SL4.DATA_ID AND SL4.DATA_TYPE = 'YN'
	--JOIN dbo.SSYS_COMBOBOX_LIST AS SL5 ON SRG.IS_ENGLISH_CLASS = SL5.DATA_ID AND SL5.DATA_TYPE = 'YN'
	WHERE U.UNIVERSITY_TYPE NOT IN ('AIR') AND HES.BASIC_EDU_SYSTEM NOT IN ('TNB1','TNB4') AND [REQUIRED] = 'Y'
	GROUP BY
	RM.YEAR,U.UNIVERSITY_ID,U.UNIVERSITY_KIND,U.UNIVERSITY_TYPE
	,[REQUIRED],[TARGET],SL1.DATA_NAME,SL2.DATA_NAME
	,U.UNIVERSITY_NAME,ISCED_ID,DEPARTMENT_NAME,HES.HEIP_EDU_SYSTEM
	,HES.HEIP_EDU_SYSTEM_NAME,SL3.DATA_NAME,EXAMINATION_CHT_NAME,SCORE--,SL4.DATA_NAME
	,GRADUATION,GENDER,HES.SORTING_CODE,IS_ENGLISH_CLASS,SRG.ACTIVE
)TOP1	
GROUP BY	
YEAR,UNIVERSITY_ID,UKIND,UTYPE	
,CLASS_ID,DEP_DET_TYPE,IS_ENGLISH_CLASS,[REQUIRED]	
,D_1_COUNT,D_2_COUNT,D_3_COUNT
,DEPARTMENT_ID
,D_4_COUNT,D_5_COUNT,D_6_COUNT	
,D_7_COUNT,ACTIVE	,SORTING_CODE
ORDER BY	
YEAR,UNIVERSITY_ID,UKIND,UTYPE,DEPARTMENT_ID,DEP_DET_TYPE,IS_ENGLISH_CLASS,[REQUIRED],SORTING_CODE", "");
            base.DetailSql = string.Format(@"--學生類70.日間學士班(含副學士)畢業生通過各系(學位學程)英語能力明細表(10月)	
SELECT	
YEAR	
,UNIVERSITY_ID	
,UKIND	
,UTYPE	
,CLASS_ID	
,DEP_DET_TYPE	
,IS_ENGLISH_CLASS AS FILTER1	
,[REQUIRED]	AS FILTER2
,[TARGET] AS FILTER3
,D_1_COUNT	
,D_2_COUNT	
,D_3_COUNT
, SUBSTRING(DEPARTMENT_ID, 1, 5) AS DEPARTMENT_ID
,D_4_COUNT	
,D_5_COUNT	
,D_6_COUNT	
,D_7_COUNT	
,D_8_COUNT	
,D_9_COUNT	
,CEFB1 AS D_10_COUNT	
,SUM(ISNULL(YMaleCount,0)) AS D_11_COUNT	
,SUM(ISNULL(YFemaleCount,0)) AS D_12_COUNT	
--,SUM(ISNULL(NMaleCount,0)) AS D_13_COUNT	
--,SUM(ISNULL(NFemaleCount,0)) AS D_14_COUNT	
,ACTIVE	
,SORTING_CODE	
FROM	
(	
	SELECT
	RM.YEAR
	,U.UNIVERSITY_ID
	,U.UNIVERSITY_KIND AS UKIND
	, CASE U.UNIVERSITY_TYPE WHEN 'Rel' THEN 'Reg' ELSE U.UNIVERSITY_TYPE END AS UTYPE
	, SUBSTRING(ISCED_ID, 1, 4) AS CLASS_ID
	,HES.HEIP_EDU_SYSTEM AS DEP_DET_TYPE
	,IS_ENGLISH_CLASS
	,[REQUIRED]
	,[TARGET]
	,SL1.DATA_NAME AS D_1_COUNT
	, CASE SL2.DATA_NAME WHEN '宗教研修學院' THEN '一般大學' ELSE SL2.DATA_NAME END AS D_2_COUNT
	,U.UNIVERSITY_NAME AS D_3_COUNT
	,ISCED_ID AS DEPARTMENT_ID
	,DEPARTMENT_NAME AS D_4_COUNT
	,HES.HEIP_EDU_SYSTEM_NAME AS D_5_COUNT
	,CASE WHEN IS_ENGLISH_CLASS = 'Y' THEN '英語類' ELSE '非英語類' END AS D_6_COUNT
	,SL3.DATA_NAME AS D_7_COUNT
	,EXAMINATION_CHT_NAME AS D_8_COUNT
	,SCORE AS D_9_COUNT
	,SL4.DATA_NAME AS CEFB1
	,CASE WHEN GRADUATION = 'Y' AND GENDER = 'Male' then sum(count) END as YMaleCount
	,CASE WHEN GRADUATION = 'Y' AND GENDER = 'Female' then sum(count) END as YFemaleCount
	,CASE WHEN GRADUATION = 'N' AND GENDER = 'Male' then sum(count) END as NMaleCount
	,CASE WHEN GRADUATION = 'N' AND GENDER = 'Female' then sum(count) END as NFemaleCount
	,HES.SORTING_CODE
	,SRG.ACTIVE
	from SBR_DEPARTMENT_REQUIREMENT_FOR_GRADUATION SRG
	JOIN ENGLISH_REQUIREMENT_FOR_GRADUATION ERG ON ERG.REQUIREMENT_KEY = DEPARTMENT_REQUIREMENT_KEY
	JOIN dbo.SYS_RPT_MST RM ON RM.RPT_MST_KEY = SRG.RPT_MST_KEY
	JOIN dbo.SYS_B_UNIVERSITY U ON SRG.UNIVERSITY_KEY = U.UNIVERSITY_KEY
	JOIN dbo.SYS_SYSTEM_DET AS SD ON SRG.DEP_DET_ID = SD.SYSTEM_DET_KEY 
	JOIN dbo.SYS_HEIP_EDU_SYSTEM AS HES ON SD.SCHOOL_SYSTEM = HES.BASIC_EDU_SYSTEM
	JOIN dbo.SSYS_COMBOBOX_LIST AS SL1 ON Upper(U.UNIVERSITY_KIND) = SL1.DATA_ID AND SL1.DATA_TYPE = 'BUILD_TYPE'
	JOIN dbo.SSYS_COMBOBOX_LIST AS SL2 ON U.UNIVERSITY_TYPE = SL2.DATA_ID AND SL2.DATA_TYPE = 'UNIVERSITY_TYPE'
	JOIN dbo.SSYS_COMBOBOX_LIST AS SL3 ON SRG.[REQUIRED] = SL3.DATA_ID AND SL3.DATA_TYPE = 'YN'
	JOIN dbo.SSYS_COMBOBOX_LIST AS SL4 ON ERG.[TARGET] = SL4.DATA_ID AND SL4.DATA_TYPE = 'YN'
	--JOIN dbo.SSYS_COMBOBOX_LIST AS SL5 ON SRG.IS_ENGLISH_CLASS = SL5.DATA_ID AND SL5.DATA_TYPE = 'YN'
	WHERE U.UNIVERSITY_TYPE NOT IN ('AIR') AND HES.BASIC_EDU_SYSTEM NOT IN ('TNB1','TNB4') AND [REQUIRED] = 'Y'
	GROUP BY
	RM.YEAR,U.UNIVERSITY_ID,U.UNIVERSITY_KIND,U.UNIVERSITY_TYPE
	,[REQUIRED],[TARGET],SL1.DATA_NAME,SL2.DATA_NAME
	,U.UNIVERSITY_NAME,ISCED_ID,DEPARTMENT_NAME,HES.HEIP_EDU_SYSTEM
	,HES.HEIP_EDU_SYSTEM_NAME,SL3.DATA_NAME,EXAMINATION_CHT_NAME,SCORE,SL4.DATA_NAME
	,GRADUATION,GENDER,HES.SORTING_CODE,IS_ENGLISH_CLASS,SRG.ACTIVE
)TOP1	
GROUP BY	
YEAR,UNIVERSITY_ID,UKIND,UTYPE,CLASS_ID,DEP_DET_TYPE,IS_ENGLISH_CLASS,[REQUIRED],[TARGET]	
,D_1_COUNT,D_2_COUNT,D_3_COUNT,D_4_COUNT,D_5_COUNT,D_6_COUNT,D_7_COUNT,D_8_COUNT,D_9_COUNT,CEFB1	
,SORTING_CODE,ACTIVE,DEPARTMENT_ID	
ORDER BY	
YEAR,UNIVERSITY_ID,UKIND,UTYPE,DEPARTMENT_ID,DEP_DET_TYPE,IS_ENGLISH_CLASS,[REQUIRED],[TARGET],SORTING_CODE", "");
            base.Formtype = Type;
            base.SumResultHeader = string.Empty;
            base.DataBind();
        }
        public override void BeginCreateSumResult(ref DataTable dt)
        {
            dt = (from row in base.FilterDataTable.AsEnumerable()
                  group row by
                  new
                  {
                      YEAR = row.Field<int>("YEAR"),
                      SEMESTER = row.Field<int>("SEMESTER")
                  } into g
                  orderby g.Key.YEAR
                  select new
                  {
                      YEAR = g.Key.YEAR.ToString(),
                      SEMESTER = g.Key.SEMESTER.ToString(),
                      D_1_COUNT = string.Empty,
                      D_11_COUNT = g.Sum(x => double.Parse(x["D_11_COUNT"].ToString())),
                      D_12_COUNT = g.Sum(x => double.Parse(x["D_12_COUNT"].ToString()))
                      
                  }).AsDataTable();
            base.BeginCreateSumResult(ref dt);
        }

        public IQueryable<Table> PagerResult()
        {
            throw new NotImplementedException();
        }
    }
    #endregion
    #region 教職類
    //大專校院「教師分類」之專、兼任教師表-以「校」統計
    public class 教師分類之專_兼任教師表_以校統計 : Statisticalform, FormField
    {
        public 教師分類之專_兼任教師表_以校統計(FormType Type)
            : base()
        {
            base.Table = "教師分類之專_兼任教師表_以校統計";
            base.SumHeaderColumns = 14;
            base.DetailHeaderColumns = 10;
            base.SumSql = string.Format(@"SELECT
YEAR,SEMESTER,UNIVERSITY_ID,UKIND,UTYPE
,D_1_COUNT,D_2_COUNT,D_3_COUNT
,SUM(ISNULL(D_9_COUNT,0)) AS D_9_COUNT
,SUM(ISNULL(D_10_COUNT,0)) AS D_10_COUNT
,SUM(ISNULL(D_11_COUNT,0)) AS D_11_COUNT
,SUM(ISNULL(D_12_COUNT,0)) AS D_12_COUNT
,SUM(ISNULL(D_13_COUNT,0)) AS D_13_COUNT
,SUM(ISNULL(D_14_COUNT,0)) AS D_14_COUNT
,SUM(ISNULL(D_15_COUNT,0)) AS D_15_COUNT
,SUM(ISNULL(D_16_COUNT,0)) AS D_16_COUNT
,SUM(ISNULL(D_17_COUNT,0)) AS D_17_COUNT
,ACTIVE
FROM
(
	SELECT
	YEAR,SEMESTER,UNIVERSITY_ID,UKIND,UTYPE
	,D_1_COUNT
	,D_2_COUNT
	,D_3_COUNT
    ,CASE WHEN IN_OUT = 'IN' AND POSITION = 'Full' AND D_12_COUNT in ('一般教師') THEN COUNT(D_4_COUNT) END AS D_9_COUNT
    ,CASE WHEN IN_OUT = 'IN' AND POSITION = 'Full' AND D_12_COUNT = '專業技術人員' THEN COUNT(D_4_COUNT) END AS D_10_COUNT
    ,CASE WHEN IN_OUT = 'IN' AND POSITION = 'Full' AND D_12_COUNT = '運動教練' THEN COUNT(D_4_COUNT) END AS D_11_COUNT
    ,CASE WHEN IN_OUT = 'IN' AND POSITION = 'Full' AND D_12_COUNT in ('軍訓教官','護理教師') THEN COUNT(D_4_COUNT) END AS D_12_COUNT
    
	,CASE WHEN IN_OUT = 'OUT' AND POSITION = 'Full' AND D_12_COUNT = '專案教學人員' THEN COUNT(D_4_COUNT) END AS D_13_COUNT
    ,CASE WHEN IN_OUT = 'OUT' AND POSITION = 'Full' AND D_12_COUNT = '專業技術人員' THEN COUNT(D_4_COUNT) END AS D_14_COUNT
    ,CASE WHEN IN_OUT = 'OUT' AND POSITION = 'Full' AND D_12_COUNT in ('軍訓教官','護理教師','運動教練') THEN COUNT(D_4_COUNT) END AS D_15_COUNT
    
    ,CASE WHEN POSITION = 'Part' AND D_12_COUNT = '一般兼任教師' THEN COUNT(D_4_COUNT) END AS D_16_COUNT
    ,CASE WHEN POSITION = 'Part' AND D_12_COUNT = '專業技術人員' THEN COUNT(D_4_COUNT) END AS D_17_COUNT    
	,ACTIVE
	FROM SYS_RPT_T1_SUM_VIEW
	GROUP BY
	YEAR,SEMESTER,UNIVERSITY_ID,UKIND,UTYPE,POSITION,IN_OUT
	,D_1_COUNT,D_2_COUNT,D_3_COUNT,D_12_COUNT,ACTIVE
)A
WHERE UTYPE NOT IN ('AIR')
GROUP BY
YEAR,SEMESTER,UNIVERSITY_ID,UKIND,UTYPE
,D_1_COUNT,D_2_COUNT,D_3_COUNT,ACTIVE
ORDER BY UNIVERSITY_ID,YEAR,SEMESTER");
            base.DetailSql = string.Format(@"");
            base.Formtype = Type;
            base.DataBind();
        }
        public override void BeginCreateSumResult(ref DataTable dt)
        {
            dt = (from row in base.FilterDataTable.AsEnumerable()
                  group row by
                  new
                  {
                      YEAR = row.Field<int>("YEAR"),
                      SEMESTER = row.Field<int>("SEMESTER")

                  } into g
                  orderby g.Key.YEAR
                  select new
                  {
                      YEAR = g.Key.YEAR.ToString(),
                      SEMESTER = g.Key.SEMESTER.ToString(),
                      D_1_COUNT = string.Empty,
                      D_14_COUNT = g.Sum(x => double.Parse(x["D_14_COUNT"].ToString()))

                  }).AsDataTable();
            base.BeginCreateSumResult(ref dt);
        }
        public IQueryable<Table> PagerResult()
        {
            throw new NotImplementedException();
        }
    }

    public class Teacher3 : Statisticalform, FormField
    {
        public Teacher3(FormType Type)
            : base()
        {
            base.Table = "Teacher3_1";
            base.SumHeaderColumns = 15;
            base.DetailHeaderColumns = 13;
            base.SumSql = string.Format(@"SELECT
YEAR,SEMESTER,UNIVERSITY_ID,UKIND,UTYPE,FILTER1,FILTER2,FILTER3
,D_1_COUNT,D_2_COUNT,D_3_COUNT,D_8_COUNT,D_9_COUNT,D_10_COUNT
,SUM(ISNULL(D_14_COUNT,0)) AS D_14_COUNT
,SUM(ISNULL(D_15_COUNT,0)) AS D_15_COUNT
,SUM(ISNULL(D_16_COUNT,0)) AS D_16_COUNT
,SUM(ISNULL(D_17_COUNT,0)) AS D_17_COUNT
,SUM(ISNULL(D_18_COUNT,0)) AS D_18_COUNT
,SUM(ISNULL(D_19_COUNT,0)) AS D_19_COUNT
,SUM(ISNULL(D_14_COUNT,0)+ISNULL(D_15_COUNT,0)+ISNULL(D_16_COUNT,0)+ISNULL(D_17_COUNT,0)+ISNULL(D_18_COUNT,0)+ISNULL(D_19_COUNT,0)) AS D_20_COUNT
,ACTIVE
FROM
(
	SELECT
	YEAR,SEMESTER,UNIVERSITY_ID,UKIND,UTYPE,POSITION AS FILTER1,IN_OUT AS FILTER2,CASE D_7_COUNT WHEN '中華民國' THEN 'Y' ELSE 'N' END AS FILTER3
	,D_1_COUNT,D_2_COUNT,D_3_COUNT	
	,D_8_COUNT	
    ,CASE IN_OUT WHEN 'IN' THEN '編制內' WHEN 'OUT' THEN '編制外' WHEN '' THEN '該期未蒐集' ELSE IN_OUT END AS D_9_COUNT
	,CASE D_7_COUNT WHEN '中華民國' THEN '本國籍' ELSE '外國籍' END AS D_10_COUNT
	,CASE WHEN D_13_COUNT = '教授' THEN COUNT(D_4_COUNT) END AS D_14_COUNT
	,CASE WHEN D_13_COUNT = '副教授' THEN COUNT(D_4_COUNT) END AS D_15_COUNT
	,CASE WHEN D_13_COUNT = '助理教授' THEN COUNT(D_4_COUNT) END AS D_16_COUNT
	,CASE WHEN D_13_COUNT = '講師' THEN COUNT(D_4_COUNT) END AS D_17_COUNT
	,CASE WHEN D_13_COUNT = '運動教練' THEN COUNT(D_4_COUNT) END AS D_18_COUNT
	,CASE WHEN D_13_COUNT NOT IN ('教授','副教授','助理教授','講師','運動教練') THEN COUNT(D_4_COUNT) END AS D_19_COUNT
	,ACTIVE
	FROM SYS_RPT_T1_SUM_VIEW
	GROUP BY
	YEAR,SEMESTER,UNIVERSITY_ID,UKIND,UTYPE,POSITION,IN_OUT
	,D_1_COUNT,D_2_COUNT,D_3_COUNT,D_8_COUNT,D_13_COUNT,D_7_COUNT,ACTIVE
)A
WHERE UTYPE NOT IN ('AIR')
GROUP BY
YEAR,SEMESTER,UNIVERSITY_ID,UKIND,UTYPE,FILTER1,FILTER2,FILTER3
,D_1_COUNT,D_2_COUNT,D_3_COUNT,D_8_COUNT,D_9_COUNT,D_10_COUNT,ACTIVE
ORDER BY UNIVERSITY_ID,YEAR,SEMESTER,FILTER1");
            base.DetailSql = string.Format(@"");
            base.Formtype = Type;
            base.DataBind();
        }
        public override void BeginCreateSumResult(ref DataTable dt)
        {
            dt = (from row in base.FilterDataTable.AsEnumerable()
                  group row by
                  new
                  {
                      YEAR = row.Field<int>("YEAR"),
                      SEMESTER = row.Field<int>("SEMESTER")

                  } into g
                  orderby g.Key.YEAR
                  select new
                  {
                      YEAR = g.Key.YEAR.ToString(),
                      SEMESTER = g.Key.SEMESTER.ToString(),
                      D_1_COUNT = string.Empty
                      ,
                      D_20_COUNT = g.Sum(x => double.Parse(x["D_20_COUNT"].ToString()))

                  }).AsDataTable();
            base.BeginCreateSumResult(ref dt);
        }
        public IQueryable<Table> PagerResult()
        {
            throw new NotImplementedException();
        }
    }

    public class Teacher4 : Statisticalform, FormField
    {
        public Teacher4(FormType Type)
            : base()
        {
            base.Table = "Teacher4_1";
            base.SumHeaderColumns = 17;
            base.DetailHeaderColumns = 15;
            base.SumSql = string.Format(@"SELECT
YEAR,SEMESTER,UNIVERSITY_ID,UKIND,UTYPE,FILTER1,FILTER2,FILTER3
--,CASE WHEN CLASS_ID = '' THEN '9999' ELSE CLASS_ID END AS CLASS_ID
,CLASS_ID
,D_1_COUNT,D_2_COUNT,D_3_COUNT
--,CASE WHEN DEPARTMENT_ID = '' THEN '999999' ELSE DEPARTMENT_ID END AS DEPARTMENT_ID
,case WHEN DEPARTMENT_ID IS NULL THEN '' when DEPARTMENT_ID <> '統計處編碼中' then substring(DEPARTMENT_ID,1,5) else DEPARTMENT_ID end as DEPARTMENT_ID
,D_4_COUNT,D_5_COUNT,D_8_COUNT,D_9_COUNT
,SUM(ISNULL(D_14_COUNT,0)) AS D_14_COUNT
,SUM(ISNULL(D_15_COUNT,0)) AS D_15_COUNT
,SUM(ISNULL(D_16_COUNT,0)) AS D_16_COUNT
,SUM(ISNULL(D_17_COUNT,0)) AS D_17_COUNT
,SUM(ISNULL(D_18_COUNT,0)) AS D_18_COUNT
,SUM(ISNULL(D_19_COUNT,0)) AS D_19_COUNT
,SUM(ISNULL(D_14_COUNT,0)+ISNULL(D_15_COUNT,0)+ISNULL(D_16_COUNT,0)+ISNULL(D_17_COUNT,0)+ISNULL(D_18_COUNT,0)+ISNULL(D_19_COUNT,0)) AS D_20_COUNT
,ACTIVE
FROM
(
	SELECT
	YEAR,SEMESTER,UNIVERSITY_ID,UKIND,UTYPE,POSITION AS FILTER1,IN_OUT AS FILTER2
	,CASE D_7_COUNT WHEN '中華民國' THEN 'Y' ELSE 'N' END AS FILTER3
	,SUBSTRING(D_9_COUNT,1,4) AS CLASS_ID
	,D_9_COUNT AS DEPARTMENT_ID
	,D_1_COUNT,D_2_COUNT,D_3_COUNT,D_10_COUNT AS D_4_COUNT,CHT_IN_OUT AS D_5_COUNT,D_8_COUNT
	,CASE D_7_COUNT WHEN '中華民國' THEN '本國籍' ELSE '外國籍' END AS D_9_COUNT
	,CASE WHEN D_13_COUNT = '教授' THEN COUNT(D_4_COUNT) END AS D_14_COUNT
		,CASE WHEN D_13_COUNT = '副教授' THEN COUNT(D_4_COUNT) END AS D_15_COUNT
		,CASE WHEN D_13_COUNT = '助理教授' THEN COUNT(D_4_COUNT) END AS D_16_COUNT
		,CASE WHEN D_13_COUNT = '講師' THEN COUNT(D_4_COUNT) END AS D_17_COUNT
		,CASE WHEN D_13_COUNT = '運動教練' THEN COUNT(D_4_COUNT) END AS D_18_COUNT
	,CASE WHEN D_13_COUNT NOT IN ('教授','副教授','助理教授','講師','運動教練') THEN COUNT(D_4_COUNT) END AS D_19_COUNT
	,ACTIVE
	FROM SYS_RPT_T1_SUM_VIEW
	WHERE UTYPE NOT IN ('AIR')
	GROUP BY
	YEAR,SEMESTER,UNIVERSITY_ID,UKIND,UTYPE,POSITION, RANK,CHT_IN_OUT,IN_OUT,
	D_1_COUNT,D_2_COUNT,D_3_COUNT,D_7_COUNT,D_8_COUNT,D_9_COUNT,D_10_COUNT,D_13_COUNT,ACTIVE
) A
GROUP BY
YEAR,SEMESTER,UNIVERSITY_ID,UKIND,UTYPE,FILTER1,FILTER2,FILTER3,CLASS_ID,DEPARTMENT_ID,
D_1_COUNT,D_2_COUNT,D_3_COUNT,D_4_COUNT,D_5_COUNT,D_8_COUNT,D_9_COUNT,ACTIVE
ORDER BY YEAR,UNIVERSITY_ID,SEMESTER,FILTER1,DEPARTMENT_ID");
            base.DetailSql = string.Format(@"");
            base.Formtype = Type;
            base.DataBind();
        }
        public override void BeginCreateSumResult(ref DataTable dt)
        {
            dt = (from row in base.FilterDataTable.AsEnumerable()
                  group row by
                  new
                  {
                      YEAR = row.Field<int>("YEAR"),
                      SEMESTER = row.Field<int>("SEMESTER")

                  } into g
                  orderby g.Key.YEAR
                  select new
                  {
                      YEAR = g.Key.YEAR.ToString(),
                      SEMESTER = g.Key.SEMESTER.ToString(),
                      D_1_COUNT = string.Empty,
                      D_20_COUNT = g.Sum(x => double.Parse(x["D_20_COUNT"].ToString()))

                  }).AsDataTable();
            base.BeginCreateSumResult(ref dt);
        }
        public IQueryable<Table> PagerResult()
        {
            throw new NotImplementedException();
        }
    }
    //11.大專校院專任教師數-按單齡資料分布-以「學校類別」統計
    public class 大專校院專任教師數_按單齡資料分布_以學校類別統計 : Statisticalform, FormField
    {
        public 大專校院專任教師數_按單齡資料分布_以學校類別統計(FormType Type)
            : base()
        {
            base.Table = "Teacher01_3-1";
            base.SumHeaderColumns = 5;
            base.DetailHeaderColumns = 5;
            base.SumSql = string.Format(@"select
YEAR,UKIND,UTYPE,D_3_COUNT,D_1_COUNT,D_2_COUNT, sum(isnull(d_4_count,0)) as D_4_COUNT,ACTIVE
from
(
	select
	YEAR,UKIND	
	,case when UTYPE = 'Rel' then 'Reg' else UTYPE end as UTYPE
	,CONDITION as D_3_COUNT
	,UNIVERSITY_KIND as D_1_COUNT
	,case when UNIVERSITY_TYPE = '宗教研修學院' then '大學校院' else UNIVERSITY_TYPE end as D_2_COUNT
	,SUM(count) as D_4_COUNT
	,ACTIVE
	from SYS_RPT_T1_AGE_SUM_VIEW
	where SEMESTER = 1
	group by 
	ACTIVE,YEAR,UKIND,UTYPE,CONDITION,UNIVERSITY_KIND,UNIVERSITY_TYPE
)a
group by
YEAR,UKIND,UTYPE,D_3_COUNT,D_1_COUNT,D_2_COUNT,ACTIVE
order by
YEAR,D_1_COUNT,D_2_COUNT
,(CASE D_3_COUNT WHEN '小於30' then 0 WHEN '大於70' THEN 99 ELSE D_3_COUNT END)");
            //            base.SumSql = string.Format(@"select
            //YEAR,UKIND,UTYPE,CONDITION as d_3_count
            //,UNIVERSITY_KIND as d_1_count
            //,UNIVERSITY_TYPE as d_2_count
            //,SUM(count) as d_4_count
            //,ACTIVE
            //from SYS_RPT_T1_AGE_SUM_VIEW
            //group by 
            //ACTIVE,YEAR,UKIND,UTYPE,CONDITION,UNIVERSITY_KIND,UNIVERSITY_TYPE
            //order by
            //YEAR,UNIVERSITY_KIND,UNIVERSITY_TYPE
            //,(CASE CONDITION WHEN '<30' then 0 WHEN '>70' THEN 99 ELSE CONDITION END)");
            base.DetailSql = string.Format(@"");
            base.Formtype = Type;
            base.DataBind();
        }
        public override void BeginCreateSumResult(ref DataTable dt)
        {
            dt = (from row in base.FilterDataTable.AsEnumerable()
                  group row by
                  new
                  {
                      YEAR = row.Field<int>("YEAR")
                  } into g
                  orderby g.Key.YEAR
                  select new
                  {
                      YEAR = g.Key.YEAR.ToString(),
                      D_1_COUNT = string.Empty,
                      D_19_COUNT = g.Sum(x => double.Parse(x["D_19_COUNT"].ToString()))

                  }).AsDataTable();
            base.BeginCreateSumResult(ref dt);
        }
        public IQueryable<Table> PagerResult()
        {
            throw new NotImplementedException();
        }
    }

    //12.大專校院專任教師數-按單齡資料分布-以「學門」統計(10月)
    public class 大專校院專任教師數_按單齡資料分布_以學門統計 : Statisticalform, FormField
    {
        public 大專校院專任教師數_按單齡資料分布_以學門統計(FormType Type)
            : base()
        {
            base.Table = "Teacher01_3-2";
            base.SumHeaderColumns = 8;
            base.DetailHeaderColumns = 6;
            base.SumSql = string.Format(@"SELECT
YEAR, FILTER1, FILTER2, FILTER3
, D_1_COUNT, D_2_COUNT, D_3_COUNT ,D_4_COUNT
, SUM(ISNULL(D_5_COUNT,0)) AS D_5_COUNT
, SUM(ISNULL(D_6_COUNT,0)) AS D_6_COUNT
,SUM(ISNULL(D_7_COUNT,0)) as D_7_COUNT
,ACTIVE
FROM
(
	select
	YEAR, KIND AS FILTER1, AREA_NAME AS FILTER2, DISCIPLINE_NAME AS FILTER3
	, KIND AS D_1_COUNT, AREA_NAME AS D_2_COUNT, DISCIPLINE_NAME AS D_3_COUNT
	,CONDITION as D_4_COUNT
	,case when UTYPE IN ('Reg','Rel') then sum(count) END AS D_5_COUNT
	,case when UTYPE IN ('TECH') then sum(count) END AS D_6_COUNT
	,SUM(count) as D_7_COUNT
	,ACTIVE
	,DISCIPLINE_ID
	from SYS_RPT_T1_AGE_SUM_VIEW
	group by 
	ACTIVE,YEAR, KIND,UTYPE, AREA_NAME, DISCIPLINE_NAME,CONDITION,DISCIPLINE_ID
)TOP1
GROUP BY
YEAR, FILTER1, FILTER2, FILTER3, D_1_COUNT, D_2_COUNT, D_3_COUNT ,D_4_COUNT,ACTIVE,DISCIPLINE_ID
order by
YEAR,DISCIPLINE_ID
,(CASE WHEN FILTER2 = '其他' THEN 99 END)
,(CASE WHEN FILTER3 = '其他' THEN 99 END)
,(CASE D_4_COUNT WHEN '小於30' then 0 WHEN '大於70' THEN 99 ELSE D_4_COUNT END)");
            base.DetailSql = string.Format(@"");
            base.Formtype = Type;
            base.DataBind();
        }
        public override void BeginCreateSumResult(ref DataTable dt)
        {
            dt = (from row in base.FilterDataTable.AsEnumerable()
                  group row by
                  new
                  {
                      YEAR = row.Field<int>("YEAR")
                  } into g
                  orderby g.Key.YEAR
                  select new
                  {
                      YEAR = g.Key.YEAR.ToString(),
                      D_1_COUNT = string.Empty,
                      D_5_COUNT = g.Sum(x => double.Parse(x["D_5_COUNT"].ToString()))
                  }).AsDataTable();
            base.BeginCreateSumResult(ref dt);
        }
        public IQueryable<Table> PagerResult()
        {
            throw new NotImplementedException();
        }
    }

    //大專校院「聘書職級」及「部頒教師證書」之專、兼任教師表-以「校」統計(3月、10月)
    public class 大專校院聘書職級及部頒教師證書之專兼任教師表 : Statisticalform, FormField
    {
        public 大專校院聘書職級及部頒教師證書之專兼任教師表(FormType Type)
            : base()
        {
            base.Table = "大專校院聘書職級及部頒教師證書之專兼任教師表";
            base.SumHeaderColumns = 22;
            base.DetailHeaderColumns = 19;
            base.SumSql = string.Format(@"select
YEAR, SEMESTER, UNIVERSITY_ID, UKIND, UTYPE, POSITION AS FILTER1, IN_OUT AS FILTER2, IS_TAIWAN AS FILTER3
, D_1_COUNT, D_2_COUNT, D_3_COUNT, D_4_COUNT, D_5_COUNT
, D_6_COUNT, D_7_COUNT, D_8_COUNT, D_9_COUNT, D_10_COUNT, D_11_COUNT
, D_12_COUNT, D_13_COUNT, D_14_COUNT, D_15_COUNT, D_16_COUNT, D_17_COUNT, D_18_COUNT, D_19_COUNT
,ACTIVE
from SYS_RPT_T2_SUM_VIEW");
            base.DetailSql = string.Format(@"");
            base.Formtype = Type;
            base.DataBind();
        }
        public override void BeginCreateSumResult(ref DataTable dt)
        {
            dt = (from row in base.FilterDataTable.AsEnumerable()
                  group row by
                  new
                  {
                      YEAR = row.Field<int>("YEAR"),
                      SEMESTER = row.Field<int>("SEMESTER")
                  } into g
                  orderby g.Key.YEAR
                  select new
                  {
                      YEAR = g.Key.YEAR.ToString(),
                      SEMESTER = g.Key.SEMESTER.ToString(),
                      D_1_COUNT = string.Empty,
                      D_13_COUNT = g.Sum(x => double.Parse(x["D_13_COUNT"].ToString())),
                      D_19_COUNT = g.Sum(x => double.Parse(x["D_19_COUNT"].ToString()))

                  }).AsDataTable();
            base.BeginCreateSumResult(ref dt);
        }
        public IQueryable<Table> PagerResult()
        {
            throw new NotImplementedException();
        }
    }

    //教職類12.大專校院「聘書職級」之任教中專、兼任教師表-以「校」統計(3月、10月)
    public class 大專校院聘書職級之任教中專兼任教師表 : Statisticalform, FormField
    {
        public 大專校院聘書職級之任教中專兼任教師表(FormType Type)
            : base()
        {
            base.Table = "大專校院聘書職級之任教中專兼任教師表";
            base.SumHeaderColumns = 21;
            base.DetailHeaderColumns = 13;
            base.SumSql = string.Format(@"SELECT
YEAR, SEMESTER, UNIVERSITY_ID, UKIND, UTYPE, POSITION AS FILTER1,IN_OUT AS FILTER2, IS_TAIWAN AS FILTER3
, D_1_COUNT, D_2_COUNT, D_3_COUNT, D_4_COUNT
,D_5_COUNT
,D_6_COUNT
,D_7_COUNT
,D_8_COUNT
,D_9_COUNT
,D_10_COUNT
,D_11_COUNT
,D_12_COUNT
,D_13_COUNT
,D_14_COUNT
,D_15_COUNT
,D_16_COUNT
,D_17_COUNT
,D_18_COUNT
,D_19_COUNT
,ACTIVE
FROM SYS_RPT_T3_SUM_VIEW");
            base.DetailSql = string.Format(@"");
            base.Formtype = Type;
            base.DataBind();
        }
        public override void BeginCreateSumResult(ref DataTable dt)
        {
            dt = (from row in base.FilterDataTable.AsEnumerable()
                  group row by
                  new
                  {
                      YEAR = row.Field<int>("YEAR"),
                      SEMESTER = row.Field<int>("SEMESTER")

                  } into g
                  orderby g.Key.YEAR
                  select new
                  {
                      YEAR = g.Key.YEAR.ToString(),
                      SEMESTER = g.Key.SEMESTER.ToString(),
                      D_1_COUNT = string.Empty,
                      D_13_COUNT = g.Sum(x => double.Parse(x["D_13_COUNT"].ToString()))
                      ,
                      D_19_COUNT = g.Sum(x => double.Parse(x["D_19_COUNT"].ToString()))
                  }).AsDataTable();
            base.BeginCreateSumResult(ref dt);
        }
        public IQueryable<Table> PagerResult()
        {
            throw new NotImplementedException();
        }
    }

    public class Teacher5 : Statisticalform, FormField
    {
        public Teacher5(FormType Type)
            : base()
        {
            base.Table = "Teacher5";
            base.SumHeaderColumns = 13;
            base.DetailHeaderColumns = 11;
            base.SumSql = string.Format(@"SELECT
YEAR, SEMESTER, UNIVERSITY_ID, UKIND, UTYPE, IN_OUT AS FILTER1, IS_TAIWAN AS FILTER2
, D_1_COUNT, D_2_COUNT, D_3_COUNT
, D_4_COUNT
, D_5_COUNT
, SUM(ISNULL(D_6_COUNT,0)) AS D_6_COUNT
, SUM(ISNULL(D_7_COUNT,0)) AS D_7_COUNT
, SUM(ISNULL(D_6_COUNT,0))+SUM(ISNULL(D_7_COUNT,0)) AS D_8_COUNT
, SUM(ISNULL(D_9_COUNT,0)) AS D_9_COUNT
, SUM(ISNULL(D_10_COUNT,0)) AS D_10_COUNT
, SUM(ISNULL(D_9_COUNT,0))+SUM(ISNULL(D_10_COUNT,0)) AS D_11_COUNT
, ACTIVE
FROM
(
	select
	RM.YEAR, RM.SEMESTER, U.UNIVERSITY_ID, U.UNIVERSITY_KIND AS UKIND
	, CASE U.UNIVERSITY_TYPE WHEN 'Rel' THEN 'Reg' ELSE U.UNIVERSITY_TYPE END AS UTYPE
	, ISNULL(T1.IN_OUT, '') AS IN_OUT, CASE SYS_NATION.NAME WHEN '中華民國' THEN 'Y' ELSE 'N' END AS IS_TAIWAN
	, SL3.DATA_NAME AS D_1_COUNT
	, CASE SL4.DATA_NAME WHEN '宗教研修學院' THEN '一般大學' ELSE SL4.DATA_NAME END AS D_2_COUNT
	, U.UNIVERSITY_NAME AS D_3_COUNT
	, CASE IN_OUT WHEN 'IN' THEN '編制內' WHEN 'OUT' THEN '編制外' ELSE ISNULL(IN_OUT, '該期未蒐集') END AS D_4_COUNT
	, CASE SYS_NATION.NAME WHEN '中華民國' THEN '本國籍' ELSE '外國籍' END AS D_5_COUNT
	, CASE WHEN ELASTICITY_PAY = 'Y' AND GENDER = 'Male' THEN COUNT(T1.NAME) END AS D_6_COUNT
	, CASE WHEN ELASTICITY_PAY = 'Y' AND GENDER = 'Female' THEN COUNT(T1.NAME) END AS D_7_COUNT
	, CASE WHEN ELASTICITY_PAY = 'N' AND GENDER = 'Male' THEN COUNT(T1.NAME) END AS D_9_COUNT
	, CASE WHEN ELASTICITY_PAY = 'N' AND GENDER = 'Female' THEN COUNT(T1.NAME) END AS D_10_COUNT
	, T1.ACTIVE
	FROM dbo.SYS_RPT_TEACHER1 AS T1 INNER JOIN
	dbo.SYS_RPT_MST AS RM ON RM.RPT_MST_KEY = T1.RPT_MST_KEY INNER JOIN
	dbo.SYS_B_UNIVERSITY AS U ON T1.UNIVERSITY_KEY = U.UNIVERSITY_KEY INNER JOIN
	dbo.SSYS_COMBOBOX_LIST AS S1 ON T1.GENDER = S1.DATA_ID AND S1.DATA_TYPE = 'GENDER' INNER JOIN
	dbo.SYS_NATION ON dbo.PadLeft(dbo.SYS_NATION.NATION_ID, N'0', 3) = dbo.PadLeft(T1.NATION, N'0', 3) INNER JOIN
	dbo.SSYS_COMBOBOX_LIST AS SL3 ON UPPER(U.UNIVERSITY_KIND) = SL3.DATA_ID AND SL3.DATA_TYPE = 'BUILD_TYPE' INNER JOIN
	dbo.SSYS_COMBOBOX_LIST AS SL4 ON U.UNIVERSITY_TYPE = SL4.DATA_ID AND SL4.DATA_TYPE = 'UNIVERSITY_TYPE' INNER JOIN
	dbo.SSYS_COMBOBOX_LIST AS SL5 ON T1.POSITION = SL5.DATA_ID AND SL5.DATA_TYPE = 'WORK_TYPE' INNER JOIN
	dbo.SSYS_COMBOBOX_LIST AS S2 ON T1.CONTRACT_RANK = S2.DATA_NAME AND S2.DATA_TYPE = 'RANK'
	WHERE FIRST_FULL_A = 'Y' AND HIGHEST_DEGREE = '博士' and u.UNIVERSITY_type not in ('mil','air')
	GROUP BY T1.ACTIVE,
	RM.YEAR, RM.SEMESTER, U.UNIVERSITY_ID, U.UNIVERSITY_KIND, U.UNIVERSITY_TYPE, T1.IN_OUT, SYS_NATION.NAME
	, SL3.DATA_NAME, SL4.DATA_NAME, U.UNIVERSITY_NAME, IN_OUT, SYS_NATION.NAME, ELASTICITY_PAY, GENDER
)A
GROUP BY
YEAR, SEMESTER, UNIVERSITY_ID, UKIND, UTYPE, IN_OUT, IS_TAIWAN
, D_1_COUNT, D_2_COUNT, D_3_COUNT, D_4_COUNT, D_5_COUNT, ACTIVE
ORDER BY UNIVERSITY_ID,YEAR,SEMESTER,IN_OUT, IS_TAIWAN DESC", "");
            //            base.SumSql = string.Format(@"SELECT
            //YEAR,SEMESTER,UNIVERSITY_ID,UKIND,UTYPE,ORG AS FILTER1,
            //D_1_COUNT,D_2_COUNT,D_3_COUNT,
            //D_4_COUNT,
            //--D_5_COUNT,
            //SUM(ISNULL(YMaleCount,0)) AS D_6_COUNT,
            //SUM(ISNULL(YFemaleCount,0)) AS D_7_COUNT,
            //SUM(ISNULL(YMaleCount,0)+ISNULL(YFemaleCount,0)) AS D_8_COUNT,
            //SUM(ISNULL(NMaleCount,0)) AS D_9_COUNT,
            //SUM(ISNULL(NFemaleCount,0)) AS D_10_COUNT,
            //SUM(ISNULL(NMaleCount,0)+ISNULL(NFemaleCount,0)) AS D_11_COUNT,
            //ACTIVE
            //FROM
            //(
            //	SELECT
            //	RM.YEAR,RM.SEMESTER, 
            //	U.UNIVERSITY_ID, U.UNIVERSITY_KIND AS UKIND, U.UNIVERSITY_TYPE AS UTYPE, 
            //	SL3.DATA_NAME AS D_1_COUNT, SL4.DATA_NAME AS D_2_COUNT, U.UNIVERSITY_NAME AS D_3_COUNT
            //	,T4.ORG
            //	,CASE WHEN T4.ORG = 'IN' THEN '編制內' WHEN T4.ORG = 'OUT' THEN '編制外' END AS D_4_COUNT
            //	,CASE WHEN T4.GENDER = 'Male' AND T4.PAY = 'Y' THEN SUM(T4.COUNT) END AS YMaleCount
            //	,CASE WHEN T4.GENDER = 'Female' AND T4.PAY = 'Y' THEN SUM(T4.COUNT) END AS YFemaleCount
            //	,CASE WHEN T4.GENDER = 'Male' AND T4.PAY = 'N' THEN SUM(T4.COUNT) END AS NMaleCount
            //	,CASE WHEN T4.GENDER = 'Female' AND T4.PAY = 'N' THEN SUM(T4.COUNT) END AS NFemaleCount
            //	,T4.ACTIVE
            //	FROM SYS_RPT_TEACHER4 T4
            //	INNER JOIN dbo.SYS_RPT_MST AS RM ON RM.RPT_MST_KEY = T4.RPT_MST_KEY 
            //	INNER JOIN dbo.SYS_B_UNIVERSITY AS U ON T4.UNIVERSITY_KEY = U.UNIVERSITY_KEY 
            //	INNER JOIN dbo.SSYS_COMBOBOX_LIST AS SL3 ON UPPER(U.UNIVERSITY_KIND) = SL3.DATA_ID AND SL3.DATA_TYPE = 'BUILD_TYPE'
            //	INNER JOIN dbo.SSYS_COMBOBOX_LIST AS SL4 ON U.UNIVERSITY_TYPE = SL4.DATA_ID AND SL4.DATA_TYPE = 'UNIVERSITY_TYPE'
            //	INNER JOIN dbo.SSYS_COMBOBOX_LIST AS SL5 ON T4.PAY = SL5.DATA_ID AND SL5.DATA_TYPE = 'YN'
            //	WHERE U.UNIVERSITY_TYPE NOT IN ('Air','Mil') AND U.ACTIVE = 'Y'
            //	GROUP BY 
            //	T4.ACTIVE,RM.YEAR,RM.SEMESTER, U.UNIVERSITY_ID, U.UNIVERSITY_KIND, U.UNIVERSITY_TYPE, T4.GENDER,
            //	SL3.DATA_NAME, SL4.DATA_NAME, U.UNIVERSITY_NAME,T4.ORG,T4.PAY
            //) A
            //GROUP BY
            //YEAR,SEMESTER,UNIVERSITY_ID,UKIND,UTYPE,ORG, D_1_COUNT,D_2_COUNT,D_3_COUNT,D_4_COUNT,ACTIVE
            //ORDER BY UNIVERSITY_ID,YEAR,SEMESTER,FILTER1", "");
            base.DetailSql = string.Format(@"", "");
            base.Formtype = Type;
            base.SumResultHeader = string.Empty;
            base.DataBind();
        }
        public override void BeginCreateSumResult(ref DataTable dt)
        {
            dt = (from row in base.FilterDataTable.AsEnumerable()
                  group row by
                  new
                  {
                      YEAR = row.Field<int>("YEAR"),
                      SEMESTER = row.Field<int>("SEMESTER")
                  } into g
                  orderby g.Key.YEAR
                  select new
                  {
                      YEAR = g.Key.YEAR.ToString(),
                      SEMESTER = g.Key.SEMESTER.ToString(),
                      D_1_COUNT = string.Empty,
                      D_8_COUNT = g.Sum(x => double.Parse(x["D_8_COUNT"].ToString())),
                      D_11_COUNT = g.Sum(x => double.Parse(x["D_11_COUNT"].ToString()))
                  }).AsDataTable();
            base.BeginCreateSumResult(ref dt);
        }

        public IQueryable<Table> PagerResult()
        {
            throw new NotImplementedException();
        }
    }

    public class 全校英語授課教師人數表 : Statisticalform, FormField
    {
        public 全校英語授課教師人數表(FormType Type)
            : base()
        {
            base.Table = "全校英語授課教師人數表";
            base.SumHeaderColumns = 14;
            base.DetailHeaderColumns = 18;
            base.SumSql = string.Format(@"select
YEAR, SEMESTER,UNIVERSITY_ID,UKIND,UTYPE,
D_1_COUNT, D_2_COUNT, D_3_COUNT
,SUM(STAT1) AS D_5_COUNT
,SUM(STAT2) AS D_6_COUNT
,SUM(STAT3) AS D_7_COUNT
,SUM(STAT4) AS D_8_COUNT
,SUM(STAT5) AS D_9_COUNT
,SUM(STAT6) AS D_10_COUNT
,SUM(STAT7) AS D_11_COUNT
,SUM(STAT8) AS D_12_COUNT
,SUM(STAT1)+SUM(STAT2)+SUM(STAT3)+SUM(STAT4)+SUM(STAT5)+SUM(STAT6)+SUM(STAT7)+SUM(STAT8) AS D_13_COUNT
, ACTIVE
from
(	
	select
	RM.YEAR,RM.SEMESTER,UNIVERSITY_ID,UNIVERSITY_KIND AS UKIND
	, CASE U.UNIVERSITY_TYPE WHEN 'Rel' THEN 'Reg' ELSE U.UNIVERSITY_TYPE END AS UTYPE
	,SL.DATA_NAME AS D_1_COUNT
	, CASE SL2.DATA_NAME WHEN '宗教研修學院' THEN '一般大學' ELSE SL2.DATA_NAME END AS D_2_COUNT
	,U.UNIVERSITY_NAME AS D_3_COUNT
	,CASE WHEN DEPARTMENT_TYPE = 'English' AND REGULAR = 'Full' AND GENDER = 'Male' THEN SUM(COUNT) ELSE 0 END AS STAT1
	,CASE WHEN DEPARTMENT_TYPE = 'English' AND REGULAR = 'Full' AND GENDER = 'Female' THEN SUM(COUNT) ELSE 0 END AS STAT2
	,CASE WHEN DEPARTMENT_TYPE = 'English' AND REGULAR = 'Part' AND GENDER = 'Male' THEN SUM(COUNT) ELSE 0 END AS STAT3
	,CASE WHEN DEPARTMENT_TYPE = 'English' AND REGULAR = 'Part' AND GENDER = 'Female' THEN SUM(COUNT) ELSE 0 END AS STAT4
	,CASE WHEN DEPARTMENT_TYPE = 'NonEnglish' AND REGULAR = 'Full' AND GENDER = 'Male' THEN SUM(COUNT) ELSE 0 END AS STAT5
	,CASE WHEN DEPARTMENT_TYPE = 'NonEnglish' AND REGULAR = 'Full' AND GENDER = 'Female' THEN SUM(COUNT) ELSE 0 END AS STAT6
	,CASE WHEN DEPARTMENT_TYPE = 'NonEnglish' AND REGULAR = 'Part' AND GENDER = 'Male' THEN SUM(COUNT) ELSE 0 END AS STAT7
	,CASE WHEN DEPARTMENT_TYPE = 'NonEnglish' AND REGULAR = 'Part' AND GENDER = 'Female' THEN SUM(COUNT) ELSE 0 END AS STAT8
	,J2.ACTIVE
	from SBR_COURSES_TAUGHT_IN_ENGLISH J2
	JOIN SYS_RPT_MST RM ON J2.RPT_MST_KEY = RM.RPT_MST_KEY
	JOIN SYS_B_UNIVERSITY U ON J2.UNIVERSITY_KEY = U.UNIVERSITY_KEY
	JOIN SSYS_COMBOBOX_LIST SL ON U.UNIVERSITY_KIND = SL.DATA_ID AND SL.DATA_TYPE = 'BUILD_TYPE'
	JOIN SSYS_COMBOBOX_LIST SL2 ON U.UNIVERSITY_TYPE = SL2.DATA_ID AND SL2.DATA_TYPE = 'UNIVERSITY_TYPE'
	WHERE U.UNIVERSITY_TYPE NOT IN ('Air')
	group by
	RM.YEAR,RM.SEMESTER,UNIVERSITY_ID,UNIVERSITY_KIND, UNIVERSITY_TYPE,
	SL.DATA_NAME,SL2.DATA_NAME,U.UNIVERSITY_NAME
	,DEPARTMENT_TYPE,REGULAR,GENDER,J2.ACTIVE
)top1
GROUP BY
YEAR, SEMESTER,UNIVERSITY_ID,UKIND,UTYPE,
D_1_COUNT, D_2_COUNT, D_3_COUNT,ACTIVE
ORDER BY
YEAR,SEMESTER,UNIVERSITY_ID", "");            
            base.DetailSql = string.Format(@"", "");
            base.Formtype = Type;
            base.SumResultHeader = string.Empty;
            base.DataBind();
        }
        public override void BeginCreateSumResult(ref DataTable dt)
        {
            dt = (from row in base.FilterDataTable.AsEnumerable()
                  group row by
                  new
                  {
                      YEAR = row.Field<int>("YEAR"),
                      SEMESTER = row.Field<int>("SEMESTER")
                  } into g
                  orderby g.Key.YEAR
                  select new
                  {
                      YEAR = g.Key.YEAR.ToString(),
                      SEMESTER = g.Key.SEMESTER.ToString(),
                      D_1_COUNT = string.Empty,
                      D_8_COUNT = g.Sum(x => double.Parse(x["D_8_COUNT"].ToString())),
                      D_11_COUNT = g.Sum(x => double.Parse(x["D_11_COUNT"].ToString()))
                  }).AsDataTable();
            base.BeginCreateSumResult(ref dt);
        }

        public IQueryable<Table> PagerResult()
        {
            throw new NotImplementedException();
        }
    }

    public class 兼任教師聘任情形 : Statisticalform, FormField
    {
        public 兼任教師聘任情形(FormType Type)
            : base()
        {
            base.Table = "兼任教師聘任情形";
            base.SumHeaderColumns = 10;
            base.DetailHeaderColumns = 11;
            base.SumSql = string.Format(@"SELECT
YEAR
,SEMESTER
,UNIVERSITY_ID
,UKIND
,UTYPE
,D_1_COUNT
,D_2_COUNT
,D_3_COUNT
,FILTER1
,D_4_COUNT
,SUM(STATE1) AS D_5_COUNT
,SUM(STATE2) AS D_6_COUNT
,SUM(STATE1)+SUM(STATE2) AS D_7_COUNT
,SUM(STATE3) AS D_8_COUNT
,ACTIVE
FROM
(	
	select
	RM.YEAR
	,RM.SEMESTER
	,U.UNIVERSITY_ID
	,U.UNIVERSITY_KIND AS UKIND
	, CASE U.UNIVERSITY_TYPE WHEN 'Rel' THEN 'Reg' ELSE U.UNIVERSITY_TYPE END AS UTYPE
	,SL1.DATA_NAME AS D_1_COUNT
	, CASE SL2.DATA_NAME WHEN '宗教研修學院' THEN '一般大學' ELSE SL2.DATA_NAME END AS D_2_COUNT
	,U.UNIVERSITY_NAME AS D_3_COUNT
	,QUALIFICATION AS FILTER1
	,SL3.DATA_NAME AS D_4_COUNT
	,CASE WHEN HIRE_TYPE = 'RECRUIT' THEN SUM(COUNT) ELSE 0 END STATE1
	,CASE WHEN HIRE_TYPE = 'NEW' THEN SUM(COUNT) ELSE 0 END STATE2	
	,CASE WHEN HIRE_TYPE = 'DISMISS' THEN SUM(COUNT) ELSE 0 END STATE3
	,T1.ACTIVE
	from dbo.SBR_ADJUNT_TEACHER_HIRING_STATISTICS AS T1 
	INNER JOIN dbo.SYS_RPT_MST AS RM ON RM.RPT_MST_KEY = T1.RPT_MST_KEY 
	INNER JOIN dbo.SYS_B_UNIVERSITY AS U ON T1.UNIVERSITY_KEY = U.UNIVERSITY_KEY 
	INNER JOIN dbo.SSYS_COMBOBOX_LIST AS SL1 ON UPPER(U.UNIVERSITY_KIND) = SL1.DATA_ID AND SL1.DATA_TYPE = 'BUILD_TYPE' 
	INNER JOIN dbo.SSYS_COMBOBOX_LIST AS SL2 ON U.UNIVERSITY_TYPE = SL2.DATA_ID AND SL2.DATA_TYPE = 'UNIVERSITY_TYPE' 
	INNER JOIN dbo.SSYS_COMBOBOX_LIST AS SL3 ON T1.QUALIFICATION = SL3.DATA_ID AND SL3.DATA_TYPE = 'YN' 
	WHERE QUALIFICATION NOT IN ('TOTAL')
	GROUP BY
	RM.YEAR,RM.SEMESTER,U.UNIVERSITY_ID,U.UNIVERSITY_KIND,U.UNIVERSITY_TYPE
	,SL1.DATA_NAME,SL2.DATA_NAME,SL3.DATA_NAME,U.UNIVERSITY_NAME,QUALIFICATION
	,HIRE_TYPE,T1.ACTIVE
)TOP1
WHERE UTYPE NOT IN ('AIR')
GROUP BY
YEAR,SEMESTER,UNIVERSITY_ID,UKIND,UTYPE,D_1_COUNT
,D_2_COUNT,D_3_COUNT,FILTER1,D_4_COUNT, ACTIVE
ORDER BY YEAR,SEMESTER,UNIVERSITY_ID,FILTER1 DESC", "");
            base.DetailSql = string.Format(@"SELECT
YEAR
,SEMESTER
,UNIVERSITY_ID
,UKIND
,UTYPE
,D_1_COUNT
,D_2_COUNT
,D_3_COUNT
,D_4_COUNT
,SUM(STATE4) AS D_9_COUNT
,SUM(STATE1) AS D_5_COUNT
,SUM(STATE2) AS D_6_COUNT
,SUM(STATE1)+SUM(STATE2) AS D_7_COUNT
,SUM(STATE3) AS D_8_COUNT
,ACTIVE
FROM
(	
	select
	RM.YEAR
	,RM.SEMESTER
	,U.UNIVERSITY_ID
	,U.UNIVERSITY_KIND AS UKIND
	, CASE U.UNIVERSITY_TYPE WHEN 'Rel' THEN 'Reg' ELSE U.UNIVERSITY_TYPE END AS UTYPE
	,SL1.DATA_NAME AS D_1_COUNT
	, CASE SL2.DATA_NAME WHEN '宗教研修學院' THEN '一般大學' ELSE SL2.DATA_NAME END AS D_2_COUNT
	,U.UNIVERSITY_NAME AS D_3_COUNT
	,case QUALIFICATION when 'Y' THEN '具本職' WHEN 'N' THEN '未具本職' ELSE '總人數' END AS D_4_COUNT
	--,SL3.DATA_NAME AS D_4_COUNT
	,CASE WHEN HIRE_TYPE = 'HISTORY' THEN SUM(COUNT) ELSE 0 END STATE4
	,CASE WHEN HIRE_TYPE = 'RECRUIT' THEN SUM(COUNT) ELSE 0 END STATE1
	,CASE WHEN HIRE_TYPE = 'NEW' THEN SUM(COUNT) ELSE 0 END STATE2	
	,CASE WHEN HIRE_TYPE = 'DISMISS' THEN SUM(COUNT) ELSE 0 END STATE3
	,T1.ACTIVE
	from dbo.SBR_ADJUNT_TEACHER_HIRING_STATISTICS AS T1 
	INNER JOIN dbo.SYS_RPT_MST AS RM ON RM.RPT_MST_KEY = T1.RPT_MST_KEY 
	INNER JOIN dbo.SYS_B_UNIVERSITY AS U ON T1.UNIVERSITY_KEY = U.UNIVERSITY_KEY 
	INNER JOIN dbo.SSYS_COMBOBOX_LIST AS SL1 ON UPPER(U.UNIVERSITY_KIND) = SL1.DATA_ID AND SL1.DATA_TYPE = 'BUILD_TYPE' 
	INNER JOIN dbo.SSYS_COMBOBOX_LIST AS SL2 ON U.UNIVERSITY_TYPE = SL2.DATA_ID AND SL2.DATA_TYPE = 'UNIVERSITY_TYPE' 
	--INNER JOIN dbo.SSYS_COMBOBOX_LIST AS SL3 ON T1.QUALIFICATION = SL3.DATA_ID AND SL3.DATA_TYPE = 'YN' 
	--WHERE QUALIFICATION NOT IN ('TOTAL')
	GROUP BY
	RM.YEAR,RM.SEMESTER,U.UNIVERSITY_ID,U.UNIVERSITY_KIND,U.UNIVERSITY_TYPE
	,SL1.DATA_NAME,SL2.DATA_NAME--,SL3.DATA_NAME
	,U.UNIVERSITY_NAME,QUALIFICATION
	,HIRE_TYPE,T1.ACTIVE
)TOP1
WHERE UTYPE NOT IN ('AIR')
GROUP BY
YEAR,SEMESTER,UNIVERSITY_ID,UKIND,UTYPE,D_1_COUNT
,D_2_COUNT,D_3_COUNT,D_4_COUNT, ACTIVE
ORDER BY YEAR,SEMESTER,UNIVERSITY_ID, D_4_COUNT DESC", "");
            base.Formtype = Type;
            base.SumResultHeader = string.Empty;
            base.DataBind();
        }
        public override void BeginCreateSumResult(ref DataTable dt)
        {
            dt = (from row in base.FilterDataTable.AsEnumerable()
                  group row by
                  new
                  {
                      YEAR = row.Field<int>("YEAR"),
                      SEMESTER = row.Field<int>("SEMESTER")
                  } into g
                  orderby g.Key.YEAR
                  select new
                  {
                      YEAR = g.Key.YEAR.ToString(),
                      SEMESTER = g.Key.SEMESTER.ToString(),
                      D_1_COUNT = string.Empty,
                      D_8_COUNT = g.Sum(x => double.Parse(x["D_8_COUNT"].ToString())),
                      D_11_COUNT = g.Sum(x => double.Parse(x["D_11_COUNT"].ToString()))
                  }).AsDataTable();
            base.BeginCreateSumResult(ref dt);
        }

        public IQueryable<Table> PagerResult()
        {
            throw new NotImplementedException();
        }
    }

    public class 兼任教師不予再聘理由 : Statisticalform, FormField
    {
        public 兼任教師不予再聘理由(FormType Type)
            : base()
        {
            base.Table = "兼任教師不予再聘理由";
            base.SumHeaderColumns = 18;
            base.DetailHeaderColumns = 20;
            base.SumSql = string.Format(@"--教21-1.兼任教師不予再聘理由統計表(3、10月)
SELECT
YEAR, SEMESTER, UNIVERSITY_ID, UKIND, UTYPE
, UNIVERSITY_KIND AS D_1_COUNT
, UNIVERSITY_TYPE AS D_2_COUNT
, UNIVERSITY_NAME AS D_3_COUNT
, SUM(ISNULL(STATE1_COUNT,0)) AS D_5_COUNT
, SUM(ISNULL(STATE2_COUNT,0)) AS D_6_COUNT
, ACTIVE
FROM
(
	select
	RM.YEAR, RM.SEMESTER, U.UNIVERSITY_ID, U.UNIVERSITY_KIND AS UKIND
	, CASE U.UNIVERSITY_TYPE WHEN 'Rel' THEN 'Reg' ELSE U.UNIVERSITY_TYPE END AS UTYPE
	, QUALIFICATION
	, SL.DATA_NAME AS UNIVERSITY_KIND
	--, SL1.DATA_NAME AS UNIVERSITY_TYPE
	, CASE SL1.DATA_NAME WHEN '宗教研修學院' THEN '一般大學' ELSE SL1.DATA_NAME END AS UNIVERSITY_TYPE
	, U.UNIVERSITY_NAME
	, CASE WHEN QUALIFICATION = 'Y' THEN SUM(COUNT) ELSE 0 END AS STATE1_COUNT
	, CASE WHEN QUALIFICATION = 'N' THEN SUM(COUNT) ELSE 0 END AS STATE2_COUNT	
	, NT.ACTIVE
	from SBR_REASONS_TO_NOT_REHIRE_ADJUNCT_TEACHER NT
	JOIN SYS_RPT_MST AS RM ON RM.RPT_MST_KEY = NT.RPT_MST_KEY
	JOIN SYS_B_UNIVERSITY AS U ON NT.UNIVERSITY_KEY = U.UNIVERSITY_KEY
	JOIN SSYS_COMBOBOX_LIST AS SL ON UPPER(U.UNIVERSITY_KIND) = SL.DATA_ID AND SL.DATA_TYPE = 'BUILD_TYPE'
	JOIN SSYS_COMBOBOX_LIST AS SL1 ON U.UNIVERSITY_TYPE = SL1.DATA_ID AND SL1.DATA_TYPE = 'UNIVERSITY_TYPE'
	GROUP BY RM.YEAR, RM.SEMESTER, U.UNIVERSITY_ID, U.UNIVERSITY_KIND, U.UNIVERSITY_TYPE
	, QUALIFICATION, SL.DATA_NAME
	, SL1.DATA_NAME, U.UNIVERSITY_NAME, QUALIFICATION, NT.ACTIVE
)TOP1
WHERE UTYPE NOT IN ('AIR')
GROUP BY
YEAR, SEMESTER, UNIVERSITY_ID, UKIND, UTYPE, UNIVERSITY_KIND, UNIVERSITY_TYPE, UNIVERSITY_NAME, ACTIVE
ORDER BY YEAR, SEMESTER, UNIVERSITY_ID", "");
            base.DetailSql = string.Format(@"--教21-1.兼任教師不予再聘理由統計表(3、10月)
SELECT
YEAR, SEMESTER, UNIVERSITY_ID, UKIND, UTYPE
, QUALIFICATION AS FILTER1
, UNIVERSITY_KIND AS D_1_COUNT
, UNIVERSITY_TYPE AS D_2_COUNT
, UNIVERSITY_NAME AS D_3_COUNT
, D_4_COUNT
, SUM(ISNULL(STATE1_COUNT,0)) AS D_5_COUNT
, SUM(ISNULL(STATE2_COUNT,0)) AS D_6_COUNT
, SUM(ISNULL(STATE3_COUNT,0)) AS D_7_COUNT
, SUM(ISNULL(STATE4_COUNT,0)) AS D_8_COUNT
, SUM(ISNULL(STATE5_COUNT,0)) AS D_9_COUNT
, SUM(ISNULL(STATE6_COUNT,0)) AS D_10_COUNT
, SUM(ISNULL(STATE7_COUNT,0)) AS D_11_COUNT
, SUM(ISNULL(STATE8_COUNT,0)) AS D_12_COUNT
, SUM(ISNULL(STATE9_COUNT,0)) AS D_13_COUNT
, SUM(ISNULL(STATE10_COUNT,0)) AS D_14_COUNT
, SUM(ISNULL(STATE11_COUNT,0)) AS D_15_COUNT
, SUM(ISNULL(TOTAL,0)) AS D_16_COUNT
, ACTIVE
FROM
(
	select
	RM.YEAR, RM.SEMESTER, U.UNIVERSITY_ID, U.UNIVERSITY_KIND AS UKIND
	, CASE U.UNIVERSITY_TYPE WHEN 'Rel' THEN 'Reg' ELSE U.UNIVERSITY_TYPE END AS UTYPE
	, QUALIFICATION
	, SL.DATA_NAME AS UNIVERSITY_KIND	
	, CASE SL1.DATA_NAME WHEN '宗教研修學院' THEN '一般大學' ELSE SL1.DATA_NAME END AS UNIVERSITY_TYPE
	, U.UNIVERSITY_NAME
	, CASE WHEN QUALIFICATION = 'Y' THEN '具本職' ELSE '未具本職' END AS D_4_COUNT
	, CASE WHEN REASON = 'OnlyPlanOneterm' THEN SUM(COUNT) END AS STATE1_COUNT
	, CASE WHEN REASON = 'NoRequirementForTeaching' THEN SUM(COUNT) END AS STATE2_COUNT
	, CASE WHEN REASON = 'DoNotMatchTeacherSpecialty' THEN SUM(COUNT) END AS STATE3_COUNT
	, CASE WHEN REASON = 'ChangeToRegularTeacher' THEN SUM(COUNT) END AS STATE4_COUNT
	, CASE WHEN REASON = 'ChangeToAdjunctTeacher' THEN SUM(COUNT) END AS STATE5_COUNT
	, CASE WHEN REASON = 'OnTransferToTheRegular' THEN SUM(COUNT) END AS STATE6_COUNT
	, CASE WHEN REASON = 'OnTransferToOtherJob' THEN SUM(COUNT) END AS STATE7_COUNT
	, CASE WHEN REASON = 'TeacherDemotivated' THEN SUM(COUNT) END AS STATE8_COUNT
	, CASE WHEN REASON = 'LowLevelOfTeacherSatisfaction' THEN SUM(COUNT) END AS STATE9_COUNT
	, CASE WHEN REASON = 'Death' THEN SUM(COUNT) END AS STATE10_COUNT
	, CASE WHEN REASON = 'Other' THEN SUM(COUNT) END AS STATE11_COUNT
	, SUM(COUNT) AS TOTAL
	, NT.ACTIVE
	from SBR_REASONS_TO_NOT_REHIRE_ADJUNCT_TEACHER NT
	JOIN SYS_RPT_MST AS RM ON RM.RPT_MST_KEY = NT.RPT_MST_KEY
	JOIN SYS_B_UNIVERSITY AS U ON NT.UNIVERSITY_KEY = U.UNIVERSITY_KEY
	JOIN SSYS_COMBOBOX_LIST AS SL ON UPPER(U.UNIVERSITY_KIND) = SL.DATA_ID AND SL.DATA_TYPE = 'BUILD_TYPE'
	JOIN SSYS_COMBOBOX_LIST AS SL1 ON U.UNIVERSITY_TYPE = SL1.DATA_ID AND SL1.DATA_TYPE = 'UNIVERSITY_TYPE'
	GROUP BY NT.ACTIVE,REASON,QUALIFICATION,RM.YEAR, RM.SEMESTER, U.UNIVERSITY_ID, U.UNIVERSITY_KIND, U.UNIVERSITY_TYPE
	, QUALIFICATION, SL.DATA_NAME, SL1.DATA_NAME, U.UNIVERSITY_NAME
)TOP1
WHERE UTYPE NOT IN ('AIR')
GROUP BY
YEAR, SEMESTER, UNIVERSITY_ID, UKIND, UTYPE, QUALIFICATION, UNIVERSITY_KIND, UNIVERSITY_TYPE, UNIVERSITY_NAME, D_4_COUNT,ACTIVE
ORDER BY YEAR, SEMESTER, UNIVERSITY_ID, QUALIFICATION DESC", "");
            base.Formtype = Type;
            base.SumResultHeader = string.Empty;
            base.DataBind();
        }
        public override void BeginCreateSumResult(ref DataTable dt)
        {
            dt = (from row in base.FilterDataTable.AsEnumerable()
                  group row by
                  new
                  {
                      YEAR = row.Field<int>("YEAR"),
                      SEMESTER = row.Field<int>("SEMESTER")
                  } into g
                  orderby g.Key.YEAR
                  select new
                  {
                      YEAR = g.Key.YEAR.ToString(),
                      SEMESTER = g.Key.SEMESTER.ToString(),
                      D_1_COUNT = string.Empty,
                      D_5_COUNT = g.Sum(x => double.Parse(x["D_5_COUNT"].ToString())),
                      D_6_COUNT = g.Sum(x => double.Parse(x["D_6_COUNT"].ToString()))
                  }).AsDataTable();
            base.BeginCreateSumResult(ref dt);
        }

        public IQueryable<Table> PagerResult()
        {
            throw new NotImplementedException();
        }
    }

    public class 職技人員統計表 : Statisticalform, FormField
    {
        public 職技人員統計表(FormType Type)
            : base()
        {
            base.Table = "職技人員統計表";
            base.SumHeaderColumns = 12;
            base.DetailHeaderColumns = 11;
            base.SumSql = string.Format(@"SELECT
YEAR, UNIVERSITY_ID, UKIND, UTYPE, FILTER1, 
D_1_COUNT,
D_2_COUNT,
D_3_COUNT,
D_4_COUNT,
SUM(ISNULL(D_6_COUNT,0)) AS D_6_COUNT,
SUM(ISNULL(D_7_COUNT,0)) AS D_7_COUNT,
SUM(ISNULL(D_8_COUNT,0)) AS D_8_COUNT,
SUM(ISNULL(D_9_COUNT,0)) AS D_9_COUNT,
SUM(ISNULL(D_10_COUNT,0)) AS D_10_COUNT,
SUM(ISNULL(D_11_COUNT,0)) AS D_11_COUNT,
SUM(ISNULL(D_6_COUNT,0))+SUM(ISNULL(D_7_COUNT,0))+SUM(ISNULL(D_8_COUNT,0))+SUM(ISNULL(D_9_COUNT,0))+SUM(ISNULL(D_10_COUNT,0))+SUM(ISNULL(D_11_COUNT,0)) AS D_12_COUNT
,ACTIVE
FROM
(
	SELECT RM.YEAR, U.UNIVERSITY_ID, U.UNIVERSITY_KIND AS UKIND
	, CASE U.UNIVERSITY_TYPE WHEN 'Rel' THEN 'Reg' ELSE U.UNIVERSITY_TYPE END AS UTYPE
	, HIRE_KIND AS FILTER1
	,SL3.DATA_NAME AS D_1_COUNT	
	, CASE SL4.DATA_NAME WHEN '宗教研修學院' THEN '一般大學' ELSE SL4.DATA_NAME END AS D_2_COUNT
	,U.UNIVERSITY_NAME AS D_3_COUNT,
	CASE HIRE_KIND WHEN 'Hire' THEN '學校聘僱人力' ELSE '派遣人力' END AS D_4_COUNT,	
	CASE WHEN JOB_TYPE NOT IN ('職員','警衛','工友') AND GENDER = 'Male' THEN SUM(COUNT) END AS D_6_COUNT,
	CASE WHEN JOB_TYPE NOT IN ('職員','警衛','工友') AND GENDER = 'Female' THEN SUM(COUNT) END AS D_7_COUNT,	
	CASE WHEN JOB_TYPE = '警衛' AND GENDER = 'Male' THEN SUM(COUNT) END AS D_8_COUNT,
	CASE WHEN JOB_TYPE = '警衛' AND GENDER = 'Female' THEN SUM(COUNT) END AS D_9_COUNT,
	CASE WHEN JOB_TYPE = '工友' AND GENDER = 'Male'  THEN SUM(COUNT) END AS D_10_COUNT,
	CASE WHEN JOB_TYPE = '工友' AND GENDER = 'Female'  THEN SUM(COUNT) END AS D_11_COUNT
	,SUM(COUNT) AS COUNT
	,J1.ACTIVE
	FROM SYS_RPT_JOB1 J1
	LEFT JOIN SYS_B_UNIVERSITY U ON J1.UNIVERSITY_KEY =U.UNIVERSITY_KEY
	INNER JOIN SYS_RPT_MST AS RM ON RM.RPT_MST_KEY = J1.RPT_MST_KEY
	INNER JOIN SSYS_COMBOBOX_LIST AS SL3 ON UPPER(U.UNIVERSITY_KIND) = SL3.DATA_ID AND SL3.DATA_TYPE = 'BUILD_TYPE'
	INNER JOIN SSYS_COMBOBOX_LIST AS SL4 ON U.UNIVERSITY_TYPE = SL4.DATA_ID AND SL4.DATA_TYPE = 'UNIVERSITY_TYPE'
	INNER JOIN SSYS_COMBOBOX_LIST AS SL5 ON J1.GENDER = SL5.DATA_ID AND SL5.DATA_TYPE = 'Gender'
	WHERE U.UNIVERSITY_TYPE NOT IN ('AIR') AND U.ACTIVE = 'Y'
	GROUP BY
	RM.YEAR, U.UNIVERSITY_ID, U.UNIVERSITY_KIND , U.UNIVERSITY_TYPE, HIRE_KIND , J1.GENDER ,
	SL3.DATA_NAME, SL4.DATA_NAME,
	U.UNIVERSITY_NAME,JOB_TYPE,J1.GENDER,J1.ACTIVE
) A
GROUP BY
YEAR, UNIVERSITY_ID, UKIND, UTYPE, FILTER1, 
D_1_COUNT,D_2_COUNT,D_3_COUNT,D_4_COUNT,ACTIVE
ORDER BY YEAR,UNIVERSITY_ID,FILTER1 DESC", "");            
            base.DetailSql = string.Format(@"", "");
            base.Formtype = Type;
            base.SumResultHeader = string.Empty;
            base.DataBind();
        }
        public override void BeginCreateSumResult(ref DataTable dt)
        {
            dt = (from row in base.FilterDataTable.AsEnumerable()
                  group row by
                  new
                  {
                      YEAR = row.Field<int>("YEAR")                      
                  } into g
                  orderby g.Key.YEAR
                  select new
                  {
                      YEAR = g.Key.YEAR.ToString(),                      
                      D_1_COUNT = string.Empty,
                      D_6_COUNT = g.Sum(x => double.Parse(x["D_6_COUNT"].ToString())),
                      D_7_COUNT = g.Sum(x => double.Parse(x["D_7_COUNT"].ToString())),
                      D_8_COUNT = g.Sum(x => double.Parse(x["D_8_COUNT"].ToString())),
                      D_9_COUNT = g.Sum(x => double.Parse(x["D_9_COUNT"].ToString())),
                      D_10_COUNT = g.Sum(x => double.Parse(x["D_10_COUNT"].ToString())),                      
                      D_11_COUNT = g.Sum(x => double.Parse(x["D_11_COUNT"].ToString())),
                      D_12_COUNT = g.Sum(x => double.Parse(x["D_12_COUNT"].ToString()))
                  }).AsDataTable();
            base.BeginCreateSumResult(ref dt);
        }

        public IQueryable<Table> PagerResult()
        {
            throw new NotImplementedException();
        }
    }

    public class Teacher6 : Statisticalform, FormField
    {
        public Teacher6(FormType Type)
            : base()
        {
            base.Table = "Teacher6";
            base.SumSql = string.Format(@"");
            base.DetailSql = string.Format(@"SELECT
YEAR, UNIVERSITY_ID, UKIND, UTYPE, FILTER1, FILTER2,
D_1_COUNT,
D_2_COUNT,
D_3_COUNT,
D_4_COUNT,
D_5_COUNT,
SUM(ISNULL(D_6_COUNT,0)) AS D_6_COUNT,
SUM(ISNULL(D_7_COUNT,0)) AS D_7_COUNT,
SUM(ISNULL(D_8_COUNT,0)) AS D_8_COUNT,
SUM(ISNULL(D_9_COUNT,0)) AS D_9_COUNT,
SUM(ISNULL(D_10_COUNT,0)) AS D_10_COUNT,
SUM(ISNULL(D_11_COUNT,0)) AS D_11_COUNT,
SUM(ISNULL(D_12_COUNT,0)) AS D_12_COUNT,
SUM(ISNULL(D_13_COUNT,0)) AS D_13_COUNT,
SUM(ISNULL(D_14_COUNT,0)) AS D_14_COUNT,
SUM(ISNULL(D_15_COUNT,0)) AS D_15_COUNT,
SUM(ISNULL(D_16_COUNT,0)) AS D_16_COUNT,
SUM(ISNULL(D_17_COUNT,0)) AS D_17_COUNT,
SUM(ISNULL(D_18_COUNT,0)) AS D_18_COUNT,
SUM(ISNULL(D_19_COUNT,0)) AS D_19_COUNT,
SUM(ISNULL(D_20_COUNT,0)) AS D_20_COUNT,
SUM(ISNULL(D_21_COUNT,0)) AS D_21_COUNT,
SUM(ISNULL(D_6_COUNT,0)+ISNULL(D_7_COUNT,0)+ISNULL(D_8_COUNT,0)+ISNULL(D_9_COUNT,0)+ISNULL(D_10_COUNT,0)+ISNULL(D_11_COUNT,0)+ISNULL(D_12_COUNT,0)
+ISNULL(D_13_COUNT,0)+ISNULL(D_14_COUNT,0)+ISNULL(D_15_COUNT,0)+ISNULL(D_16_COUNT,0)+ISNULL(D_17_COUNT,0)+ISNULL(D_18_COUNT,0)+ISNULL(D_19_COUNT,0)
+ISNULL(D_20_COUNT,0)+ISNULL(D_21_COUNT,0)) AS D_22_COUNT,ACTIVE
FROM
(
	SELECT RM.YEAR, U.UNIVERSITY_ID, U.UNIVERSITY_KIND AS UKIND
	, CASE U.UNIVERSITY_TYPE WHEN 'Rel' THEN 'Reg' ELSE U.UNIVERSITY_TYPE END AS UTYPE
	, HIRE_KIND AS FILTER1, J1.GENDER AS FILTER2
	,SL3.DATA_NAME AS D_1_COUNT	
	, CASE SL4.DATA_NAME WHEN '宗教研修學院' THEN '一般大學' ELSE SL4.DATA_NAME END AS D_2_COUNT
	,U.UNIVERSITY_NAME AS D_3_COUNT,
	CASE HIRE_KIND WHEN 'Hire' THEN '學校聘僱人力' ELSE '派遣人力' END AS D_4_COUNT,
	SL5.DATA_NAME AS D_5_COUNT,
	CASE JOB_TYPE WHEN '秘書' THEN SUM(COUNT) END AS D_6_COUNT,
	CASE JOB_TYPE WHEN '教務' THEN SUM(COUNT) END AS D_7_COUNT,
	CASE JOB_TYPE WHEN '學務' THEN SUM(COUNT) END AS D_8_COUNT,
	CASE JOB_TYPE WHEN '總務' THEN SUM(COUNT) END AS D_9_COUNT,
	CASE JOB_TYPE WHEN '會計' THEN SUM(COUNT) END AS D_10_COUNT,
	CASE JOB_TYPE WHEN '人事' THEN SUM(COUNT) END AS D_11_COUNT,
	CASE JOB_TYPE WHEN '圖書管理' THEN SUM(COUNT) END AS D_12_COUNT,
	CASE JOB_TYPE WHEN '體育衛生' THEN SUM(COUNT) END AS D_13_COUNT,
	CASE JOB_TYPE WHEN '產學合作(含育成)' THEN SUM(COUNT) END AS D_14_COUNT,
	CASE JOB_TYPE WHEN '國際交流' THEN SUM(COUNT) END AS D_15_COUNT,
	CASE JOB_TYPE WHEN '資訊' THEN SUM(COUNT) END AS D_16_COUNT,
	CASE JOB_TYPE WHEN '環境安全' THEN SUM(COUNT) END AS D_17_COUNT,
	CASE JOB_TYPE WHEN '助教' THEN SUM(COUNT) END AS D_18_COUNT,
	CASE JOB_TYPE WHEN '其他' THEN SUM(COUNT) END AS D_19_COUNT,
	CASE JOB_TYPE WHEN '警衛' THEN SUM(COUNT) END AS D_20_COUNT,
	CASE JOB_TYPE WHEN '工友' THEN SUM(COUNT) END AS D_21_COUNT,J1.ACTIVE
	FROM SYS_RPT_JOB1 J1
	LEFT JOIN SYS_B_UNIVERSITY U ON J1.UNIVERSITY_KEY =U.UNIVERSITY_KEY
	INNER JOIN SYS_RPT_MST AS RM ON RM.RPT_MST_KEY = J1.RPT_MST_KEY
	INNER JOIN SSYS_COMBOBOX_LIST AS SL3 ON UPPER(U.UNIVERSITY_KIND) = SL3.DATA_ID AND SL3.DATA_TYPE = 'BUILD_TYPE'
	INNER JOIN SSYS_COMBOBOX_LIST AS SL4 ON U.UNIVERSITY_TYPE = SL4.DATA_ID AND SL4.DATA_TYPE = 'UNIVERSITY_TYPE'
	INNER JOIN SSYS_COMBOBOX_LIST AS SL5 ON J1.GENDER = SL5.DATA_ID AND SL5.DATA_TYPE = 'Gender'
	WHERE U.UNIVERSITY_TYPE NOT IN ('AIR') AND U.ACTIVE = 'Y'
	GROUP BY
	RM.YEAR, U.UNIVERSITY_ID, U.UNIVERSITY_KIND, U.UNIVERSITY_TYPE, HIRE_KIND,
	SL3.DATA_NAME,SL4.DATA_NAME,U.UNIVERSITY_NAME,SL5.DATA_NAME,JOB_TYPE,J1.GENDER,J1.ACTIVE
) A
GROUP BY
YEAR, UNIVERSITY_ID, UKIND, UTYPE, FILTER1,FILTER2,D_1_COUNT,D_2_COUNT,D_3_COUNT,D_4_COUNT,D_5_COUNT,ACTIVE
ORDER BY UNIVERSITY_ID,YEAR,FILTER1 DESC,FILTER2 DESC");
            base.Formtype = Type;
            base.DataBind();
        }
        public override void BeginCreateSumResult(ref DataTable dt)
        {
            dt = (from row in base.FilterDataTable.AsEnumerable()
                  group row by
                  new
                  {
                      YEAR = row.Field<int>("YEAR"),

                  } into g
                  orderby g.Key.YEAR
                  select new
                  {
                      YEAR = g.Key.YEAR.ToString(),
                      D_1_COUNT = string.Empty,
                      D_2_COUNT = g.Sum(x => double.Parse(x["D_6_COUNT"].ToString())
                          + double.Parse(x["D_7_COUNT"].ToString())
                          + double.Parse(x["D_8_COUNT"].ToString())
                          + double.Parse(x["D_9_COUNT"].ToString())
                          + double.Parse(x["D_10_COUNT"].ToString())
                          + double.Parse(x["D_11_COUNT"].ToString())
                          + double.Parse(x["D_12_COUNT"].ToString())
                          + double.Parse(x["D_13_COUNT"].ToString())
                          + double.Parse(x["D_14_COUNT"].ToString())
                          + double.Parse(x["D_15_COUNT"].ToString())
                          + double.Parse(x["D_16_COUNT"].ToString())
                          + double.Parse(x["D_17_COUNT"].ToString())
                          + double.Parse(x["D_18_COUNT"].ToString())
                          + double.Parse(x["D_19_COUNT"].ToString())
                          ),
                      D_3_COUNT = g.Sum(x => double.Parse(x["D_20_COUNT"].ToString())),
                      D_4_COUNT = g.Sum(x => double.Parse(x["D_21_COUNT"].ToString())),
                      D_5_COUNT = g.Sum(x => double.Parse(x["D_22_COUNT"].ToString()))

                  }).AsDataTable();
            base.BeginCreateSumResult(ref dt);
        }
        public IQueryable<Table> PagerResult()
        {
            throw new NotImplementedException();
        }
    }

//    public class Teacher7 : Statisticalform, FormField
//    {
//        public Teacher7(FormType Type)
//            : base()
//        {
//            base.Table = "Teacher7";
//            base.SumSql = string.Format(@"SELECT RM.YEAR, RM.SEMESTER, U.UNIVERSITY_ID, U.UNIVERSITY_KIND AS UKIND, U.UNIVERSITY_TYPE AS UTYPE,
//SL3.DATA_NAME AS D_1_COUNT,
//SL4.DATA_NAME AS D_2_COUNT,
//U.UNIVERSITY_NAME AS D_3_COUNT,
//T3.NAME AS D_4_COUNT,
//T3.PHONE AS D_5_COUNT,
//T3.EXTENSION AS D_6_COUNT,
//T3.FAX AS D_7_COUNT,
//T3.EMAIL AS D_8_COUNT,
//ISNULL(SL6.DATA_NAME,'未填報') AS D_9_COUNT,
//ISNULL(SL7.DATA_NAME,'未填報') AS D_10_COUNT,
//T3.ACTIVE
//FROM SYS_RPT_TEACHER3 T3
//LEFT JOIN SYS_B_UNIVERSITY U ON T3.UNIVERSITY_KEY =U.UNIVERSITY_KEY
//INNER JOIN SYS_RPT_MST AS RM ON RM.RPT_MST_KEY = T3.RPT_MST_KEY
//INNER JOIN SSYS_COMBOBOX_LIST AS SL3 ON UPPER(U.UNIVERSITY_KIND) = SL3.DATA_ID AND SL3.DATA_TYPE = 'BUILD_TYPE'
//INNER JOIN SSYS_COMBOBOX_LIST AS SL4 ON U.UNIVERSITY_TYPE = SL4.DATA_ID AND SL4.DATA_TYPE = 'UNIVERSITY_TYPE'
//LEFT JOIN SSYS_COMBOBOX_LIST AS SL6 ON T3.IS_NATIVE=SL6.DATA_ID AND SL6.DATA_TYPE='YN'
//LEFT JOIN SSYS_COMBOBOX_LIST AS SL7 ON T3.IS_AGENCY=SL7.DATA_ID AND SL7.DATA_TYPE='YN'
//WHERE T3.JOB_TITLE='校長' AND U.ACTIVE = 'Y' AND U.UNIVERSITY_TYPE NOT IN ('Mil','Air')
//ORDER BY U.UNIVERSITY_ID,YEAR,SEMESTER");
//            base.DetailSql = string.Format(@"");
//            base.Formtype = Type;
//            base.DataBind();
//        }
//        public override void BeginCreateSumResult(ref DataTable dt)
//        {
//            dt = (from row in base.FilterDataTable.AsEnumerable()
//                  group row by
//                  new
//                  {
//                      YEAR = row.Field<int>("YEAR"),
//                      SEMESTER = row.Field<int>("SEMESTER")

//                  } into g
//                  orderby g.Key.YEAR
//                  select new
//                  {
//                      YEAR = g.Key.YEAR.ToString(),
//                      SEMESTER = g.Key.SEMESTER.ToString(),
//                      D_1_COUNT = string.Empty,
//                      D_4_COUNT = g.Sum(x => double.Parse(x["D_4_COUNT"].ToString())),
//                      D_5_COUNT = g.Sum(x => double.Parse(x["D_5_COUNT"].ToString())),
//                      D_6_COUNT = g.Sum(x => double.Parse(x["D_6_COUNT"].ToString())),
//                      D_7_COUNT = g.Sum(x => double.Parse(x["D_7_COUNT"].ToString())),
//                      D_8_COUNT = g.Sum(x => double.Parse(x["D_8_COUNT"].ToString())),
//                      D_9_COUNT = g.Sum(x => double.Parse(x["D_9_COUNT"].ToString()))

//                  }).AsDataTable();
//            base.BeginCreateSumResult(ref dt);
//        }
//        public IQueryable<Table> PagerResult()
//        {
//            throw new NotImplementedException();
//        }
//    }

//    public class Teacher8 : Statisticalform, FormField
//    {
//        public Teacher8(FormType Type)
//            : base()
//        {
//            base.Table = "Teacher8";
//            base.SumSql = string.Format(@"SELECT RM.YEAR, RM.SEMESTER, U.UNIVERSITY_ID, U.UNIVERSITY_KIND AS UKIND, U.UNIVERSITY_TYPE AS UTYPE,
//SL3.DATA_NAME AS D_1_COUNT,
//SL4.DATA_NAME AS D_2_COUNT,
//U.UNIVERSITY_NAME AS D_3_COUNT,
//T3.UNIT AS D_4_COUNT ,
//T3.JOB_TITLE AS D_5_COUNT,
//T3.NAME AS D_6_COUNT,
//T3.PHONE AS D_7_COUNT,
//T3.EXTENSION AS D_8_COUNT,
//T3.FAX AS D_9_COUNT,
//T3.EMAIL AS D_10_COUNT,
//--ISNULL(SL6.DATA_NAME,'未填報') AS D_11_COUNT,
//--ISNULL(SL7.DATA_NAME,'未填報') AS D_12_COUNT,
//T3.ACTIVE
//FROM SYS_RPT_TEACHER3 T3
//INNER JOIN SYS_RPT_MST AS RM ON RM.RPT_MST_KEY = T3.RPT_MST_KEY
//INNER JOIN SYS_B_UNIVERSITY U ON T3.UNIVERSITY_KEY =U.UNIVERSITY_KEY
//JOIN SSYS_COMBOBOX_LIST AS SL3 ON UPPER(U.UNIVERSITY_KIND) = SL3.DATA_ID AND SL3.DATA_TYPE = 'BUILD_TYPE'
//JOIN SSYS_COMBOBOX_LIST AS SL4 ON U.UNIVERSITY_TYPE = SL4.DATA_ID AND SL4.DATA_TYPE = 'UNIVERSITY_TYPE'
//--LEFT JOIN SSYS_COMBOBOX_LIST AS SL6 ON T3.IS_NATIVE=SL6.DATA_ID AND SL6.DATA_TYPE='YN'
//--LEFT JOIN SSYS_COMBOBOX_LIST AS SL7 ON T3.IS_AGENCY=SL7.DATA_ID AND SL7.DATA_TYPE='YN'
//WHERE T3.DATA_TYPE='Admin' AND IS_AGENCY = '' AND U.ACTIVE='Y' AND U.UNIVERSITY_TYPE NOT IN ('Mil','Air') AND U.ACTIVE = 'Y' AND T3.JOB_TITLE NOT LIKE '%校長'
//ORDER BY U.UNIVERSITY_ID,YEAR,SEMESTER");
//            base.DetailSql = string.Format(@"");
//            base.Formtype = Type;
//            base.DataBind();
//        }
//        public override void BeginCreateSumResult(ref DataTable dt)
//        {
//            dt = (from row in base.FilterDataTable.AsEnumerable()
//                  group row by
//                  new
//                  {
//                      YEAR = row.Field<int>("YEAR"),
//                      SEMESTER = row.Field<int>("SEMESTER")

//                  } into g
//                  orderby g.Key.YEAR
//                  select new
//                  {
//                      YEAR = g.Key.YEAR.ToString(),
//                      SEMESTER = g.Key.SEMESTER.ToString(),
//                      D_1_COUNT = string.Empty,
//                      D_4_COUNT = g.Sum(x => double.Parse(x["D_4_COUNT"].ToString())),
//                      D_5_COUNT = g.Sum(x => double.Parse(x["D_5_COUNT"].ToString())),
//                      D_6_COUNT = g.Sum(x => double.Parse(x["D_6_COUNT"].ToString())),
//                      D_7_COUNT = g.Sum(x => double.Parse(x["D_7_COUNT"].ToString())),
//                      D_8_COUNT = g.Sum(x => double.Parse(x["D_8_COUNT"].ToString())),
//                      D_9_COUNT = g.Sum(x => double.Parse(x["D_9_COUNT"].ToString()))

//                  }).AsDataTable();
//            base.BeginCreateSumResult(ref dt);
//        }
//        public IQueryable<Table> PagerResult()
//        {
//            throw new NotImplementedException();
//        }
//    }

//    public class Teacher9 : Statisticalform, FormField
//    {
//        public Teacher9(FormType Type)
//            : base()
//        {
//            base.Table = "Teacher9";
//            base.SumSql = string.Format(@"SELECT RM.YEAR, U.UNIVERSITY_ID, U.UNIVERSITY_KIND AS UKIND, U.UNIVERSITY_TYPE AS UTYPE,
//SL3.DATA_NAME AS D_1_COUNT,
//SL4.DATA_NAME AS D_2_COUNT,
//U.UNIVERSITY_NAME AS D_3_COUNT,
//T3.UNIT AS D_4_COUNT ,
//T3.JOB_TITLE AS D_5_COUNT,
//T3.NAME AS D_6_COUNT,
//T3.PHONE AS D_7_COUNT,
//T3.EXTENSION AS D_8_COUNT,
//T3.FAX AS D_9_COUNT,
//T3.EMAIL AS D_10_COUNT,
//--ISNULL(SL6.DATA_NAME,'未填報') AS D_11_COUNT,
//--ISNULL(SL7.DATA_NAME,'未填報') AS D_12_COUNT,
//T3.ACTIVE
//FROM SYS_RPT_TEACHER3 T3
//INNER JOIN SYS_RPT_MST AS RM ON RM.RPT_MST_KEY = T3.RPT_MST_KEY
//INNER JOIN SYS_B_UNIVERSITY U ON T3.UNIVERSITY_KEY =U.UNIVERSITY_KEY
//JOIN SSYS_COMBOBOX_LIST AS SL3 ON UPPER(U.UNIVERSITY_KIND) = SL3.DATA_ID AND SL3.DATA_TYPE = 'BUILD_TYPE'
//JOIN SSYS_COMBOBOX_LIST AS SL4 ON U.UNIVERSITY_TYPE = SL4.DATA_ID AND SL4.DATA_TYPE = 'UNIVERSITY_TYPE'
//--LEFT JOIN SSYS_COMBOBOX_LIST AS SL6 ON T3.IS_NATIVE=SL6.DATA_ID AND SL6.DATA_TYPE='YN'
//--LEFT JOIN SSYS_COMBOBOX_LIST AS SL7 ON T3.IS_AGENCY=SL7.DATA_ID AND SL7.DATA_TYPE='YN'
//WHERE T3.DATA_TYPE='Science' AND U.ACTIVE='Y' AND U.UNIVERSITY_TYPE NOT IN ('Mil','Air')
//ORDER BY  U.UNIVERSITY_ID,YEAR");
//            base.DetailSql = string.Format(@"");
//            base.Formtype = Type;
//            base.DataBind();
//        }
//        public override void BeginCreateSumResult(ref DataTable dt)
//        {
//            dt = (from row in base.FilterDataTable.AsEnumerable()
//                  group row by
//                  new
//                  {
//                      YEAR = row.Field<int>("YEAR"),
//                      SEMESTER = row.Field<int>("SEMESTER")

//                  } into g
//                  orderby g.Key.YEAR
//                  select new
//                  {
//                      YEAR = g.Key.YEAR.ToString(),
//                      SEMESTER = g.Key.SEMESTER.ToString(),
//                      D_1_COUNT = string.Empty,
//                      D_4_COUNT = g.Sum(x => double.Parse(x["D_4_COUNT"].ToString())),
//                      D_5_COUNT = g.Sum(x => double.Parse(x["D_5_COUNT"].ToString())),
//                      D_6_COUNT = g.Sum(x => double.Parse(x["D_6_COUNT"].ToString())),
//                      D_7_COUNT = g.Sum(x => double.Parse(x["D_7_COUNT"].ToString())),
//                      D_8_COUNT = g.Sum(x => double.Parse(x["D_8_COUNT"].ToString())),
//                      D_9_COUNT = g.Sum(x => double.Parse(x["D_9_COUNT"].ToString()))

//                  }).AsDataTable();
//            base.BeginCreateSumResult(ref dt);
//        }
//        public IQueryable<Table> PagerResult()
//        {
//            throw new NotImplementedException();
//        }
//    }

    public class Teacher10 : Statisticalform, FormField
    {
        public Teacher10(FormType Type)
            : base()
        {
            base.Table = "Teacher10";
            base.SumHeaderColumns = 7;
            base.DetailHeaderColumns = 10;
            base.SumSql = string.Format(@"");
            base.DetailSql = string.Format(@"SELECT
YEAR,SEMESTER, UNIVERSITY_ID, UKIND, UTYPE,FILTER1
,D_1_COUNT, D_2_COUNT, D_3_COUNT, D_4_COUNT
,SUM(ISNULL(D_5_COUNT,0)) AS D_5_COUNT
,SUM(ISNULL(D_6_COUNT,0)) AS D_6_COUNT
,SUM(ISNULL(D_7_COUNT,0)) AS D_7_COUNT
,SUM(ISNULL(D_8_COUNT,0)) AS D_8_COUNT
,ACTIVE
FROM
(
	select
	RM.YEAR, U.UNIVERSITY_ID, U.UNIVERSITY_KIND AS UKIND	
	, CASE U.UNIVERSITY_TYPE WHEN 'Rel' THEN 'Reg' ELSE U.UNIVERSITY_TYPE END AS UTYPE
	,J4.SERVICE_KIND AS FILTER1
	,RM.SEMESTER
	,SL3.DATA_NAME AS D_1_COUNT	
	, CASE SL4.DATA_NAME WHEN '宗教研修學院' THEN '一般大學' ELSE SL4.DATA_NAME END AS D_2_COUNT
	,U.UNIVERSITY_NAME AS D_3_COUNT
	,SL5.DATA_NAME AS D_4_COUNT
	,CASE WHEN HAVE_LICENSE = 'Y' THEN SUM(COUNSELOR) END AS D_5_COUNT
	,CASE WHEN HAVE_LICENSE = 'N' THEN SUM(COUNSELOR) END AS D_6_COUNT
	,CASE WHEN HAVE_LICENSE = 'Y' THEN SUM(EMPLOYMENT_COUNSELOR) END AS D_7_COUNT
	,CASE WHEN HAVE_LICENSE = 'N' THEN SUM(EMPLOYMENT_COUNSELOR) END AS D_8_COUNT
	,J4.ACTIVE
	from SYS_RPT_EMPLOYMENT_COUNSELOR J4
	JOIN SYS_B_UNIVERSITY U ON U.UNIVERSITY_KEY=J4.UNIVERSITY_KEY
	JOIN SYS_RPT_MST AS RM ON RM.RPT_MST_KEY = J4.RPT_MST_KEY
	JOIN SSYS_COMBOBOX_LIST SL3 ON UPPER(U.UNIVERSITY_KIND) = SL3.DATA_ID AND SL3.DATA_TYPE = 'BUILD_TYPE'
	JOIN SSYS_COMBOBOX_LIST SL4 ON U.UNIVERSITY_TYPE = SL4.DATA_ID AND SL4.DATA_TYPE = 'UNIVERSITY_TYPE'
	JOIN SSYS_COMBOBOX_LIST SL5 ON j4.SERVICE_KIND= SL5.DATA_ID AND SL5.DATA_TYPE = 'WORK_TYPE'
	WHERE U.UNIVERSITY_TYPE NOT IN ('Mil','Air')
	group by
	RM.YEAR, U.UNIVERSITY_ID, U.UNIVERSITY_KIND, U.UNIVERSITY_TYPE
	,J4.SERVICE_KIND, HAVE_LICENSE,RM.SEMESTER,SL3.DATA_NAME,SL4.DATA_NAME,SL5.DATA_NAME
	,U.UNIVERSITY_NAME,HAVE_LICENSE,J4.ACTIVE
)A1
GROUP BY
YEAR,SEMESTER, UNIVERSITY_ID, UKIND, UTYPE,FILTER1
,D_1_COUNT, D_2_COUNT, D_3_COUNT, D_4_COUNT,ACTIVE
ORDER BY YEAR,SEMESTER,UNIVERSITY_ID,FILTER1");
//            base.DetailSql = string.Format(@"SELECT * FROM
//(
//
//SELECT RM.YEAR, U.UNIVERSITY_ID, U.UNIVERSITY_KIND AS UKIND, U.UNIVERSITY_TYPE AS UTYPE, J4.SERVICE_KIND AS FILTER1, 'Y' AS FILTER2,
//RM.SEMESTER,
//SL3.DATA_NAME AS D_1_COUNT,
//SL4.DATA_NAME AS D_2_COUNT, 
//U.UNIVERSITY_NAME AS D_3_COUNT
//,SL5.DATA_NAME AS D_4_COUNT
//,'是' AS D_5_COUNT
//,SUM(NormalCOUNT_Y) AS D_6_COUNT
//,SUM(JobCOUNT_Y) AS D_7_COUNT,
//J4.ACTIVE
//FROM SYS_RPT_JOB4 J4
//JOIN SYS_B_UNIVERSITY U ON U.UNIVERSITY_KEY=J4.UNIVERSITY_KEY
//JOIN SYS_RPT_MST AS RM ON RM.RPT_MST_KEY = J4.RPT_MST_KEY
//JOIN SSYS_COMBOBOX_LIST SL3 ON UPPER(U.UNIVERSITY_KIND) = SL3.DATA_ID AND SL3.DATA_TYPE = 'BUILD_TYPE'
//JOIN SSYS_COMBOBOX_LIST SL4 ON U.UNIVERSITY_TYPE = SL4.DATA_ID AND SL4.DATA_TYPE = 'UNIVERSITY_TYPE'
//JOIN SSYS_COMBOBOX_LIST SL5 ON j4.SERVICE_KIND= SL5.DATA_ID AND SL5.DATA_TYPE = 'WORK_TYPE'
//WHERE U.UNIVERSITY_TYPE NOT IN ('Mil','Air') AND U.ACTIVE = 'Y'
//GROUP BY U.UNIVERSITY_ID, U.UNIVERSITY_KIND, U.UNIVERSITY_TYPE, SL3.DATA_NAME, SL4.DATA_NAME,
//U.UNIVERSITY_NAME, SL5.DATA_NAME,J4.SEMESTER, SL5.SORTING_CODE, J4.SERVICE_KIND, RM.YEAR, RM.SEMESTER,J4.ACTIVE
//
//UNION
//
//SELECT RM.YEAR, U.UNIVERSITY_ID, U.UNIVERSITY_KIND AS UKIND, U.UNIVERSITY_TYPE AS UTYPE, J4.SERVICE_KIND AS FILTER1, 'N' AS FILTER2,
//RM.SEMESTER,
//SL3.DATA_NAME AS D_1_COUNT,
//SL4.DATA_NAME AS D_2_COUNT, 
//U.UNIVERSITY_NAME AS D_3_COUNT
//,SL5.DATA_NAME AS D_4_COUNT
//,'否' AS D_5_COUNT
//,SUM(NormalCOUNT_N)AS D_6_COUNT
//,SUM(JobCOUNT_N) AS D_7_COUNT
//,J4.ACTIVE
//FROM SYS_RPT_JOB4 J4
//JOIN SYS_B_UNIVERSITY U ON U.UNIVERSITY_KEY=J4.UNIVERSITY_KEY
//JOIN SYS_RPT_MST AS RM ON RM.RPT_MST_KEY = J4.RPT_MST_KEY
//JOIN SSYS_COMBOBOX_LIST SL3 ON UPPER(U.UNIVERSITY_KIND) = SL3.DATA_ID AND SL3.DATA_TYPE = 'BUILD_TYPE'
//JOIN SSYS_COMBOBOX_LIST SL4 ON U.UNIVERSITY_TYPE = SL4.DATA_ID AND SL4.DATA_TYPE = 'UNIVERSITY_TYPE'
//JOIN SSYS_COMBOBOX_LIST SL5 ON j4.SERVICE_KIND= SL5.DATA_ID AND SL5.DATA_TYPE = 'WORK_TYPE'
//WHERE U.UNIVERSITY_TYPE NOT IN ('Mil','Air') AND U.ACTIVE = 'Y'
//GROUP BY U.UNIVERSITY_ID, U.UNIVERSITY_KIND, U.UNIVERSITY_TYPE, SL3.DATA_NAME, SL4.DATA_NAME,
//U.UNIVERSITY_NAME, SL5.DATA_NAME,J4.SEMESTER, SL5.SORTING_CODE, J4.SERVICE_KIND, RM.YEAR, RM.SEMESTER,J4.ACTIVE
//) A
//ORDER BY UNIVERSITY_ID,YEAR,SEMESTER,FILTER2 DESC");
            base.Formtype = Type;
            base.DataBind();
        }
        public override void BeginCreateSumResult(ref DataTable dt)
        {
            dt = (from row in base.FilterDataTable.AsEnumerable()
                  group row by
                  new
                  {
                      YEAR = row.Field<int>("YEAR"),
                      SEMESTER = row.Field<int>("SEMESTER")

                  } into g
                  orderby g.Key.YEAR
                  select new
                  {
                      YEAR = g.Key.YEAR.ToString(),
                      SEMESTER = g.Key.SEMESTER.ToString(),
                      D_1_COUNT = string.Empty,
                      D_5_COUNT = g.Sum(x => double.Parse(x["D_5_COUNT"].ToString())),
                      D_6_COUNT = g.Sum(x => double.Parse(x["D_6_COUNT"].ToString())),
                      D_7_COUNT = g.Sum(x => double.Parse(x["D_7_COUNT"].ToString())),
                      D_8_COUNT = g.Sum(x => double.Parse(x["D_8_COUNT"].ToString()))
                  }).AsDataTable();
            base.BeginCreateSumResult(ref dt);
        }
        public IQueryable<Table> PagerResult()
        {
            throw new NotImplementedException();
        }
    }

    public class Teacher11 : Statisticalform, FormField
    {
        public Teacher11(FormType Type)
            : base()
        {
            base.Table = "Teacher11";
            base.SumHeaderColumns = 10;
            base.DetailHeaderColumns = 13;
            base.SumSql = string.Format(@"SELECT
YEAR,SEMESTER,UNIVERSITY_ID,UKIND,UTYPE,FILTER1,FILTER2,
D_1_COUNT,D_2_COUNT,D_3_COUNT,D_4_COUNT,
D_5_COUNT,
SUM(ISNULL(D_6_COUNT,0)) AS D_6_COUNT,
SUM(ISNULL(D_7_COUNT,0)) AS D_7_COUNT,
SUM(ISNULL(D_6_COUNT,0) + ISNULL(D_7_COUNT,0)) AS D_8_COUNT,
ACTIVE
FROM
(
	SELECT
	RM.YEAR,RM.SEMESTER,UNIVERSITY_ID,UNIVERSITY_KIND AS UKIND
	, CASE U.UNIVERSITY_TYPE WHEN 'Rel' THEN 'Reg' ELSE U.UNIVERSITY_TYPE END AS UTYPE
	, RESEARCH_LEVEL AS FILTER1,ISNULL(J2.IS_PAY,'') AS FILTER2
	,SL.DATA_NAME AS D_1_COUNT
	, CASE SL2.DATA_NAME WHEN '宗教研修學院' THEN '一般大學' ELSE SL2.DATA_NAME END AS D_2_COUNT
	,U.UNIVERSITY_NAME AS D_3_COUNT
	,SL3.DATA_NAME AS D_4_COUNT,
	CASE WHEN J2.IS_PAY = 'N' THEN '否' WHEN J2.IS_PAY = 'Y' THEN '是' ELSE '該期未蒐集' END AS D_5_COUNT,
	CASE WHEN J2.GENDER = 'Male' THEN SUM(J2.COUNT) END AS D_6_COUNT,
	CASE WHEN J2.GENDER = 'Female' THEN SUM(J2.COUNT) END AS D_7_COUNT,
	J2.ACTIVE
	FROM SYS_RPT_JOB2 J2
	JOIN SYS_RPT_MST RM ON J2.RPT_MST_KEY = RM.RPT_MST_KEY
	JOIN SYS_B_UNIVERSITY U ON J2.UNIVERSITY_KEY = U.UNIVERSITY_KEY
	JOIN SSYS_COMBOBOX_LIST SL ON U.UNIVERSITY_KIND = SL.DATA_ID AND SL.DATA_TYPE = 'BUILD_TYPE'
	JOIN SSYS_COMBOBOX_LIST SL2 ON U.UNIVERSITY_TYPE = SL2.DATA_ID AND SL2.DATA_TYPE = 'UNIVERSITY_TYPE'
	JOIN SSYS_COMBOBOX_LIST SL3 ON J2.RESEARCH_LEVEL = SL3.DATA_ID AND SL3.DATA_TYPE = 'RESEARCH'
	WHERE U.UNIVERSITY_TYPE NOT IN ('Mil','Air') AND U.ACTIVE = 'Y'
	GROUP BY
	RM.YEAR,RM.SEMESTER,UNIVERSITY_ID,UNIVERSITY_KIND, UNIVERSITY_TYPE, RESEARCH_LEVEL,
	SL.DATA_NAME, SL2.DATA_NAME, U.UNIVERSITY_NAME, SL3.DATA_NAME, J2.GENDER,J2.IS_PAY,J2.ACTIVE
) A
GROUP BY
YEAR,SEMESTER,UNIVERSITY_ID,UKIND,UTYPE,FILTER1,FILTER2,
D_1_COUNT,D_2_COUNT,D_3_COUNT,D_4_COUNT,D_5_COUNT,ACTIVE
ORDER BY
UNIVERSITY_ID,YEAR,SEMESTER,D_5_COUNT DESC");
            base.DetailSql = string.Format(@"SELECT
YEAR,SEMESTER,UNIVERSITY_ID,UKIND,UTYPE,SUBSTRING(CLASS_ID,1,4) AS CLASS_ID,FILTER1,FILTER2,NATION,
D_1_COUNT,D_2_COUNT,D_3_COUNT
--,case when CLASS_ID = '' then '-' else CLASS_ID end AS DEPARTMENT_ID
,CLASS_ID
,case when CLASS_ID IS NULL THEN '統計處編碼中' WHEN CLASS_ID = '-' THEN '' ELSE substring(CLASS_ID,1,5)  end as DEPARTMENT_ID
,D_4_COUNT
,D_5_COUNT,
D_10_COUNT,
D_6_COUNT,
SUM(ISNULL(D_7_COUNT,0)) AS D_7_COUNT,
SUM(ISNULL(D_8_COUNT,0)) AS D_8_COUNT,
SUM(ISNULL(D_7_COUNT,0) + ISNULL(D_8_COUNT,0)) AS D_9_COUNT,
ACTIVE
FROM
(
	SELECT
	RM.YEAR,RM.SEMESTER,UNIVERSITY_ID,UNIVERSITY_KIND AS UKIND
	, CASE U.UNIVERSITY_TYPE WHEN 'Rel' THEN 'Reg' ELSE U.UNIVERSITY_TYPE END AS UTYPE
	, J2.ISCED_ID AS CLASS_ID, RESEARCH_LEVEL AS FILTER1,ISNULL(J2.IS_PAY,'') AS FILTER2,ISNULL(dbo.Padleft(J2.NATION, N'0', 3),'') AS NATION,
	SL.DATA_NAME AS D_1_COUNT
	, CASE SL2.DATA_NAME WHEN '宗教研修學院' THEN '一般大學' ELSE SL2.DATA_NAME END AS D_2_COUNT
	,U.UNIVERSITY_NAME AS D_3_COUNT,
	J2.DEPARTMENT_NAME AS D_4_COUNT,
	ISNULL(SN.NAME,'該期未蒐集') AS D_10_COUNT,
	SL3.DATA_NAME AS D_5_COUNT,
	CASE WHEN J2.IS_PAY = 'N' THEN '否' WHEN J2.IS_PAY = 'Y' THEN '是' ELSE '該期未蒐集' END AS D_6_COUNT,
	CASE WHEN J2.GENDER = 'Male' THEN SUM(J2.COUNT) END AS D_7_COUNT,
	CASE WHEN J2.GENDER = 'Female' THEN SUM(J2.COUNT) END AS D_8_COUNT,
	J2.ACTIVE
	FROM SYS_RPT_JOB2 J2
	JOIN SYS_RPT_MST RM ON J2.RPT_MST_KEY = RM.RPT_MST_KEY
	JOIN SYS_B_UNIVERSITY U ON J2.UNIVERSITY_KEY = U.UNIVERSITY_KEY
	JOIN SSYS_COMBOBOX_LIST SL ON U.UNIVERSITY_KIND = SL.DATA_ID AND SL.DATA_TYPE = 'BUILD_TYPE'
	JOIN SSYS_COMBOBOX_LIST SL2 ON U.UNIVERSITY_TYPE = SL2.DATA_ID AND SL2.DATA_TYPE = 'UNIVERSITY_TYPE'
	JOIN SSYS_COMBOBOX_LIST SL3 ON J2.RESEARCH_LEVEL = SL3.DATA_ID AND SL3.DATA_TYPE = 'RESEARCH'
	LEFT OUTER JOIN dbo.SYS_NATION AS SN ON dbo.Padleft(J2.NATION, N'0', 3) = dbo.Padleft(SN.NATION_ID, N'0', 3)
	WHERE U.UNIVERSITY_TYPE NOT IN ('Mil','Air') AND U.ACTIVE = 'Y'
	GROUP BY
	RM.YEAR,RM.SEMESTER,UNIVERSITY_ID,UNIVERSITY_KIND, UNIVERSITY_TYPE, RESEARCH_LEVEL,
	SL.DATA_NAME, SL2.DATA_NAME, U.UNIVERSITY_NAME, SL3.DATA_NAME, J2.GENDER,J2.ISCED_ID,J2.DEPARTMENT_NAME
	,J2.ACTIVE,J2.IS_PAY,SN.NAME,J2.NATION
) A
GROUP BY
YEAR,SEMESTER,UNIVERSITY_ID,UKIND,UTYPE,FILTER1,FILTER2,NATION,CLASS_ID,
D_1_COUNT,D_2_COUNT,D_3_COUNT,D_4_COUNT,D_5_COUNT,D_6_COUNT,D_10_COUNT,ACTIVE
ORDER BY
YEAR,SEMESTER,UNIVERSITY_ID,NATION,D_6_COUNT DESC");
            base.Formtype = Type;
            base.DataBind();
        }
        public override void BeginCreateSumResult(ref DataTable dt)
        {
            switch (Formtype)
            {
                case FormType.Sum:
                    dt = (from row in base.FilterDataTable.AsEnumerable()
                          group row by
                          new
                          {
                              YEAR = row.Field<int>("YEAR"),
                              SEMESTER = row.Field<int>("SEMESTER")

                          } into g
                          orderby g.Key.YEAR
                          select new
                          {
                              YEAR = g.Key.YEAR.ToString(),
                              SEMESTER = g.Key.SEMESTER.ToString(),
                              D_1_COUNT = string.Empty,
                              D_6_COUNT = g.Sum(x => double.Parse(x["D_6_COUNT"].ToString())),
                              D_7_COUNT = g.Sum(x => double.Parse(x["D_7_COUNT"].ToString())),
                              D_8_COUNT = g.Sum(x => double.Parse(x["D_8_COUNT"].ToString())),

                          }).AsDataTable();
                    break;
                case FormType.Detail:
                    dt = (from row in base.FilterDataTable.AsEnumerable()
                          group row by
                          new
                          {
                              YEAR = row.Field<int>("YEAR"),
                              SEMESTER = row.Field<int>("SEMESTER")

                          } into g
                          orderby g.Key.YEAR
                          select new
                          {
                              YEAR = g.Key.YEAR.ToString(),
                              SEMESTER = g.Key.SEMESTER.ToString(),
                              D_1_COUNT = string.Empty,
                              D_7_COUNT = g.Sum(x => double.Parse(x["D_7_COUNT"].ToString())),
                              D_8_COUNT = g.Sum(x => double.Parse(x["D_8_COUNT"].ToString())),
                              D_9_COUNT = g.Sum(x => double.Parse(x["D_9_COUNT"].ToString())),
                          }).AsDataTable();
                    break;
            }

            base.BeginCreateSumResult(ref dt);
        }
        public IQueryable<Table> PagerResult()
        {
            throw new NotImplementedException();
        }
    }

    public class 全國各大學校院聘任_第一次擔任專任助理教授_之明細表 : Statisticalform, FormField
    {
        public 全國各大學校院聘任_第一次擔任專任助理教授_之明細表(FormType Type)
            : base()
        {
            base.Table = "全國各大學校院聘任_第一次擔任專任助理教授_之明細表";
            base.SumHeaderColumns = 5;
            base.DetailHeaderColumns = 13;
            base.SumSql = string.Format(@"SELECT
YEAR, UNIVERSITY_ID, UKIND, UTYPE
, D_1_COUNT, D_2_COUNT, D_3_COUNT
, SUM(ISNULL(D_6_COUNT,0))+SUM(ISNULL(D_7_COUNT,0)) + SUM(ISNULL(D_9_COUNT,0))+SUM(ISNULL(D_10_COUNT,0)) AS D_4_COUNT
, ACTIVE
FROM
(
	select
	RM.YEAR, RM.SEMESTER, U.UNIVERSITY_ID, U.UNIVERSITY_KIND AS UKIND
	, CASE U.UNIVERSITY_TYPE WHEN 'Rel' THEN 'Reg' ELSE U.UNIVERSITY_TYPE END AS UTYPE
	, ISNULL(T1.IN_OUT, '') AS IN_OUT, CASE SYS_NATION.NAME WHEN '中華民國' THEN 'Y' ELSE 'N' END AS IS_TAIWAN
	, SL3.DATA_NAME AS D_1_COUNT
	, CASE SL4.DATA_NAME WHEN '宗教研修學院' THEN '一般大學' ELSE SL4.DATA_NAME END AS D_2_COUNT
	, U.UNIVERSITY_NAME AS D_3_COUNT
	, CASE IN_OUT WHEN 'IN' THEN '編制內' WHEN 'OUT' THEN '編制外' ELSE ISNULL(IN_OUT, '該期未蒐集') END AS D_4_COUNT
	, CASE SYS_NATION.NAME WHEN '中華民國' THEN '本國籍' ELSE '外國籍' END AS D_5_COUNT
	, CASE WHEN ELASTICITY_PAY = 'Y' AND GENDER = 'Male' THEN COUNT(T1.NAME) END AS D_6_COUNT
	, CASE WHEN ELASTICITY_PAY = 'Y' AND GENDER = 'Female' THEN COUNT(T1.NAME) END AS D_7_COUNT
	, CASE WHEN ELASTICITY_PAY = 'N' AND GENDER = 'Male' THEN COUNT(T1.NAME) END AS D_9_COUNT
	, CASE WHEN ELASTICITY_PAY = 'N' AND GENDER = 'Female' THEN COUNT(T1.NAME) END AS D_10_COUNT
	, COUNT(t1.name) as count
	, T1.ACTIVE
	FROM dbo.SYS_RPT_TEACHER1 AS T1 INNER JOIN
	dbo.SYS_RPT_MST AS RM ON RM.RPT_MST_KEY = T1.RPT_MST_KEY INNER JOIN
	dbo.SYS_B_UNIVERSITY AS U ON T1.UNIVERSITY_KEY = U.UNIVERSITY_KEY INNER JOIN
	dbo.SSYS_COMBOBOX_LIST AS S1 ON T1.GENDER = S1.DATA_ID AND S1.DATA_TYPE = 'GENDER' INNER JOIN
	dbo.SYS_NATION ON dbo.PadLeft(dbo.SYS_NATION.NATION_ID, N'0', 3) = dbo.PadLeft(T1.NATION, N'0', 3) INNER JOIN
	dbo.SSYS_COMBOBOX_LIST AS SL3 ON UPPER(U.UNIVERSITY_KIND) = SL3.DATA_ID AND SL3.DATA_TYPE = 'BUILD_TYPE' INNER JOIN
	dbo.SSYS_COMBOBOX_LIST AS SL4 ON U.UNIVERSITY_TYPE = SL4.DATA_ID AND SL4.DATA_TYPE = 'UNIVERSITY_TYPE' INNER JOIN
	dbo.SSYS_COMBOBOX_LIST AS SL5 ON T1.POSITION = SL5.DATA_ID AND SL5.DATA_TYPE = 'WORK_TYPE' INNER JOIN
	dbo.SSYS_COMBOBOX_LIST AS S2 ON T1.CONTRACT_RANK = S2.DATA_NAME AND S2.DATA_TYPE = 'RANK'
	WHERE rm.SEMESTER = 1 and POSITION = 'Full' and CONTRACT_RANK = '助理教授' and HIGHEST_DEGREE = '博士' and FIRST_FULL_A = 'Y'
	 AND U.UNIVERSITY_TYPE NOT IN ('mil','air')
	GROUP BY T1.ACTIVE,
	RM.YEAR, RM.SEMESTER, U.UNIVERSITY_ID, U.UNIVERSITY_KIND, U.UNIVERSITY_TYPE, T1.IN_OUT, SYS_NATION.NAME
	, SL3.DATA_NAME, SL4.DATA_NAME, U.UNIVERSITY_NAME, IN_OUT, SYS_NATION.NAME, ELASTICITY_PAY, GENDER
)A
GROUP BY
YEAR, UNIVERSITY_ID, UKIND, UTYPE, D_1_COUNT, D_2_COUNT, D_3_COUNT, ACTIVE
ORDER BY UNIVERSITY_ID,YEAR");
            //            base.SumSql = string.Format(@"SELECT
            //YEAR,SEMESTER,UNIVERSITY_ID,UKIND,UTYPE
            //,D_1_COUNT,D_2_COUNT,D_3_COUNT
            //,SUM(ISNULL(YMaleCount,0))+SUM(ISNULL(YFemaleCount,0))+ SUM(ISNULL(NMaleCount,0))+SUM(ISNULL(NFemaleCount,0)) AS D_4_COUNT
            //,ACTIVE
            //FROM
            //(
            //SELECT
            //RM.YEAR,RM.SEMESTER, 
            //U.UNIVERSITY_ID, U.UNIVERSITY_KIND AS UKIND, U.UNIVERSITY_TYPE AS UTYPE, 
            //SL3.DATA_NAME AS D_1_COUNT, SL4.DATA_NAME AS D_2_COUNT, U.UNIVERSITY_NAME AS D_3_COUNT
            //,T4.ORG
            //,CASE WHEN T4.ORG = 'IN' THEN '編制內' WHEN T4.ORG = 'OUT' THEN '編制外' END AS D_4_COUNT
            //,CASE WHEN T4.GENDER = 'Male' AND T4.PAY = 'Y' THEN SUM(T4.COUNT) END AS YMaleCount
            //,CASE WHEN T4.GENDER = 'Female' AND T4.PAY = 'Y' THEN SUM(T4.COUNT) END AS YFemaleCount
            //,CASE WHEN T4.GENDER = 'Male' AND T4.PAY = 'N' THEN SUM(T4.COUNT) END AS NMaleCount
            //,CASE WHEN T4.GENDER = 'Female' AND T4.PAY = 'N' THEN SUM(T4.COUNT) END AS NFemaleCount
            //,T4.ACTIVE
            //FROM SYS_RPT_TEACHER4 T4
            //INNER JOIN dbo.SYS_RPT_MST AS RM ON RM.RPT_MST_KEY = T4.RPT_MST_KEY 
            //INNER JOIN dbo.SYS_B_UNIVERSITY AS U ON T4.UNIVERSITY_KEY = U.UNIVERSITY_KEY 
            //INNER JOIN dbo.SSYS_COMBOBOX_LIST AS SL3 ON UPPER(U.UNIVERSITY_KIND) = SL3.DATA_ID AND SL3.DATA_TYPE = 'BUILD_TYPE'
            //INNER JOIN dbo.SSYS_COMBOBOX_LIST AS SL4 ON U.UNIVERSITY_TYPE = SL4.DATA_ID AND SL4.DATA_TYPE = 'UNIVERSITY_TYPE'
            //INNER JOIN dbo.SSYS_COMBOBOX_LIST AS SL5 ON T4.PAY = SL5.DATA_ID AND SL5.DATA_TYPE = 'YN'
            //WHERE U.UNIVERSITY_TYPE NOT IN ('Air','Mil') AND U.ACTIVE = 'Y' and SEMESTER = 1
            //GROUP BY 
            //T4.ACTIVE,RM.YEAR,RM.SEMESTER, U.UNIVERSITY_ID, U.UNIVERSITY_KIND, U.UNIVERSITY_TYPE, T4.GENDER,
            //SL3.DATA_NAME, SL4.DATA_NAME, U.UNIVERSITY_NAME,T4.ORG,T4.PAY
            //) A
            //GROUP BY
            //YEAR,SEMESTER,UNIVERSITY_ID,UKIND,UTYPE
            //,D_1_COUNT,D_2_COUNT,D_3_COUNT,ACTIVE
            //ORDER BY UNIVERSITY_ID,YEAR,SEMESTER");
            base.DetailSql = string.Format(@"");
            base.Formtype = Type;
            base.DataBind();
        }
        public override void BeginCreateSumResult(ref DataTable dt)
        {
            switch (Formtype)
            {
                case FormType.Sum:
                    dt = (from row in base.FilterDataTable.AsEnumerable()
                          group row by
                          new
                          {
                              YEAR = row.Field<int>("YEAR")
                              //SEMESTER = row.Field<int>("SEMESTER")
                          } into g
                          orderby g.Key.YEAR
                          select new
                          {
                              YEAR = g.Key.YEAR.ToString(),
                              //SEMESTER = g.Key.SEMESTER.ToString(),
                              D_1_COUNT = string.Empty,
                              D_4_COUNT = g.Sum(x => double.Parse(x["D_4_COUNT"].ToString()))
                          }).AsDataTable();
                    break;
                case FormType.Detail:
                    break;
            }

            base.BeginCreateSumResult(ref dt);
        }
        public IQueryable<Table> PagerResult()
        {
            throw new NotImplementedException();
        }
    }

    public class 聘書職級之教師授課時數明細表 : Statisticalform, FormField
    {
        public 聘書職級之教師授課時數明細表(FormType Type)
            : base()
        {
            base.Table = "聘書職級之教師授課時數明細表";
            base.SumHeaderColumns = 17;
            base.DetailHeaderColumns = 14;
            base.SumSql = string.Format(@"SELECT
YEAR,SEMESTER,UNIVERSITY_ID,UKIND,UTYPE,POSITION AS FILTER1,TEACH_HOUR AS FILTER2,IN_OUT AS FILTER3,IS_TAIWAN AS FILTER4
,[D_1_COUNT],[D_2_COUNT],[D_3_COUNT],[D_4_COUNT],CHT_IN_OUT AS [D_5_COUNT],D_5_COUNT AS D_6_COUNT,NATION AS [D_7_COUNT]
, D_6_COUNT AS D_8_COUNT, D_7_COUNT AS D_9_COUNT, D_8_COUNT AS D_10_COUNT, D_9_COUNT AS D_11_COUNT, D_10_COUNT AS D_12_COUNT
, D_11_COUNT AS D_13_COUNT, D_12_COUNT AS D_14_COUNT
,ACTIVE
FROM SYS_RPT_T1_TEACH_HOUR_SUM_VIEW
where UTYPE not in ('air')");
            base.DetailSql = string.Format(@"");
            base.Formtype = Type;
            base.DataBind();
        }
        public override void BeginCreateSumResult(ref DataTable dt)
        {
            switch (Formtype)
            {
                case FormType.Sum:
                    dt = (from row in base.FilterDataTable.AsEnumerable()
                          group row by
                          new
                          {
                              YEAR = row.Field<int>("YEAR"),
                              SEMESTER = row.Field<int>("SEMESTER")

                          } into g
                          orderby g.Key.YEAR
                          select new
                          {
                              YEAR = g.Key.YEAR.ToString(),
                              SEMESTER = g.Key.SEMESTER.ToString(),
                              D_1_COUNT = string.Empty,
                              D_14_COUNT = g.Sum(x => double.Parse(x["D_14_COUNT"].ToString()))
                          }).AsDataTable();
                    break;
                case FormType.Detail:
                    break;
            }

            base.BeginCreateSumResult(ref dt);
        }
        public IQueryable<Table> PagerResult()
        {
            throw new NotImplementedException();
        }
    }

    public class 聘書職級之專任講師以上教師任職狀態統計表 : Statisticalform, FormField
    {
        public 聘書職級之專任講師以上教師任職狀態統計表(FormType Type)
            : base()
        {
            base.Table = "聘書職級之專任講師以上教師任職狀態統計表";
            base.SumHeaderColumns = 12;
            base.DetailHeaderColumns = 12;
            //base.SumSql = string.Format(@"select * from dbo.[「聘書職級」之專任講師以上教師任職狀態統計表]");
            base.SumSql = string.Format(@"SELECT
YEAR,SEMESTER,UNIVERSITY_ID,UKIND,UTYPE,IN_OUT AS FILTER1, IS_TAIWAN AS FILTER2
,[D_1_COUNT],[D_2_COUNT],[D_3_COUNT],[D_4_COUNT],[D_5_COUNT],[D_6_COUNT],[D_7_COUNT]
,[D_8_COUNT],[D_9_COUNT],[D_10_COUNT],ACTIVE
FROM SYS_RPT_WORK_STATUS_SUM where UTYPE not in ('air')
ORDER BY YEAR,SEMESTER,UNIVERSITY_ID");
            base.DetailSql = string.Format(@"");
            base.Formtype = Type;
            base.DataBind();
        }
        public override void BeginCreateSumResult(ref DataTable dt)
        {
            switch (Formtype)
            {
                case FormType.Sum:
                    dt = (from row in base.FilterDataTable.AsEnumerable()
                          group row by
                          new
                          {
                              YEAR = row.Field<int>("YEAR"),
                              SEMESTER = row.Field<int>("SEMESTER")

                          } into g
                          orderby g.Key.YEAR
                          select new
                          {
                              YEAR = g.Key.YEAR.ToString(),
                              SEMESTER = g.Key.SEMESTER.ToString(),
                              D_1_COUNT = string.Empty,
                              D_10_COUNT = g.Sum(x => double.Parse(x["D_10_COUNT"].ToString()))
                          }).AsDataTable();
                    break;
                case FormType.Detail:
                    break;
            }

            base.BeginCreateSumResult(ref dt);
        }
        public IQueryable<Table> PagerResult()
        {
            throw new NotImplementedException();
        }
    }
    //教職類20.「聘書職級」之專任講師以上教師借調狀態統計表(3月、10月)
    public class 聘書職級之專任講師以上教師借調狀態 : Statisticalform, FormField
    {
        public 聘書職級之專任講師以上教師借調狀態(FormType Type)
            : base()
        {
            base.Table = "聘書職級之專任講師以上教師借調狀態";
            base.SumHeaderColumns = 15;
            base.DetailHeaderColumns = 14;
            base.SumSql = string.Format(@"SELECT 
YEAR,SEMESTER,UNIVERSITY_ID,UKIND,UTYPE,INOUT AS FILTER1,IS_TAIWAN AS FILTER2
,[D_1_COUNT],[D_2_COUNT],[D_3_COUNT],[D_4_COUNT],[D_5_COUNT],[D_6_COUNT],[D_7_COUNT]
,[D_8_COUNT],[D_9_COUNT] ,[D_10_COUNT],[D_11_COUNT],[D_12_COUNT],[D_13_COUNT]
,[ACTIVE]
FROM SYS_RPT_T1_SECONDMENT_SUM_VIEW
ORDER BY YEAR,SEMESTER,UNIVERSITY_ID");
            base.DetailSql = string.Format(@"");
            base.Formtype = Type;
            base.DataBind();
        }
        public override void BeginCreateSumResult(ref DataTable dt)
        {
            dt = (from row in base.FilterDataTable.AsEnumerable()
                  group row by
                  new
                  {
                      YEAR = row.Field<int>("YEAR"),
                      SEMESTER = row.Field<int>("SEMESTER")

                  } into g
                  orderby g.Key.YEAR
                  select new
                  {
                      YEAR = g.Key.YEAR.ToString(),
                      SEMESTER = g.Key.SEMESTER.ToString(),
                      D_1_COUNT = string.Empty,
                      D_13_COUNT = g.Sum(x => double.Parse(x["D_13_COUNT"].ToString()))

                  }).AsDataTable();
            base.BeginCreateSumResult(ref dt);
        }
        public IQueryable<Table> PagerResult()
        {
            throw new NotImplementedException();
        }
    }
    #endregion
    #region 研究類
    //現已不使用
    public class Research1 : Statisticalform, FormField
    {
        public Research1(FormType Type)
            : base()
        {
            base.Table = "Research1";
            base.SumHeaderColumns = 9;
            base.DetailHeaderColumns = 10;
            base.SumSql = string.Format(@"SELECT 
RM.YEAR, U.UNIVERSITY_ID, U.UNIVERSITY_KIND AS UKIND, U.UNIVERSITY_TYPE AS UTYPE, 
SL.DATA_NAME AS D_1_COUNT, 
SL1.DATA_NAME AS D_2_COUNT, 
U.UNIVERSITY_NAME AS D_3_COUNT,
CASE WHEN THESIS = 'SCIE' THEN SUM(RE1.COUNT) END AS D_4_COUNT,
CASE WHEN THESIS = 'SCIE' THEN SUM(RE1.QUOTE_COUNT) END AS D_5_COUNT,
CASE WHEN THESIS = 'SCCI' THEN SUM(RE1.COUNT) END AS D_6_COUNT,
CASE WHEN THESIS = 'SCCI' THEN SUM(RE1.QUOTE_COUNT) END AS D_7_COUNT,
CASE WHEN THESIS = 'A&HCI' THEN SUM(RE1.COUNT) END AS D_8_COUNT,
CASE WHEN THESIS = 'A&HCI' THEN SUM(RE1.QUOTE_COUNT) END AS D_9_COUNT,
CASE WHEN THESIS = 'EI' THEN SUM(RE1.COUNT) END AS D_10_COUNT,
CASE WHEN THESIS = 'EI' THEN SUM(RE1.QUOTE_COUNT) END AS D_11_COUNT,
CASE WHEN THESIS = 'TSSCI' THEN SUM(RE1.COUNT) END AS D_12_COUNT,
CASE WHEN THESIS = 'TSSCI' THEN SUM(RE1.QUOTE_COUNT) END AS D_13_COUNT,
CASE WHEN THESIS = 'HiCi' THEN SUM(RE1.COUNT) END AS D_14_COUNT,
RE1.ACTIVE
FROM SYS_RPT_RESEARCH1 RE1
JOIN SYS_RPT_MST AS RM ON RM.RPT_MST_KEY = RE1.RPT_MST_KEY
JOIN SYS_B_UNIVERSITY U ON RE1.UNIVERSITY_KEY = U.UNIVERSITY_KEY
JOIN SSYS_COMBOBOX_LIST AS SL ON UPPER(U.UNIVERSITY_KIND) = SL.DATA_ID AND SL.DATA_TYPE = 'BUILD_TYPE'
JOIN SSYS_COMBOBOX_LIST AS SL1 ON U.UNIVERSITY_TYPE = SL1.DATA_ID AND SL1.DATA_TYPE = 'UNIVERSITY_TYPE'
WHERE U.ACTIVE = 'Y'
GROUP BY 
RM.YEAR, U.UNIVERSITY_ID, U.UNIVERSITY_KIND, U.UNIVERSITY_TYPE, SL.DATA_NAME, SL1.DATA_NAME, U.UNIVERSITY_NAME, THESIS,RE1.ACTIVE
ORDER BY UNIVERSITY_ID, YEAR");
            base.DetailSql = "";
            base.Formtype = Type;
            base.DataBind();
        }
        public override void BeginCreateSumResult(ref DataTable dt)
        {
            switch (Formtype)
            {
                case FormType.Sum:
                    dt = (from row in base.FilterDataTable.AsEnumerable()
                          group row by
                          new
                          {
                              YEAR = row.Field<int>("YEAR"),
                              SEMESTER = row.Field<int>("SEMESTER")

                          } into g
                          orderby g.Key.YEAR
                          select new
                          {
                              YEAR = g.Key.YEAR.ToString(),
                              SEMESTER = g.Key.SEMESTER.ToString(),
                              D_1_COUNT = string.Empty,
                              D_5_COUNT = g.Sum(x => double.Parse(x["D_5_COUNT"].ToString())),
                              D_6_COUNT = g.Sum(x => double.Parse(x["D_6_COUNT"].ToString())),
                              D_7_COUNT = g.Sum(x => double.Parse(x["D_7_COUNT"].ToString())),

                          }).AsDataTable();
                    break;
                case FormType.Detail:
                    dt = (from row in base.FilterDataTable.AsEnumerable()
                          group row by
                          new
                          {
                              YEAR = row.Field<int>("YEAR"),
                              SEMESTER = row.Field<int>("SEMESTER")

                          } into g
                          orderby g.Key.YEAR
                          select new
                          {
                              YEAR = g.Key.YEAR.ToString(),
                              SEMESTER = g.Key.SEMESTER.ToString(),
                              D_1_COUNT = string.Empty,
                              D_6_COUNT = g.Sum(x => double.Parse(x["D_6_COUNT"].ToString())),
                              D_7_COUNT = g.Sum(x => double.Parse(x["D_7_COUNT"].ToString())),
                              D_8_COUNT = g.Sum(x => double.Parse(x["D_8_COUNT"].ToString())),

                          }).AsDataTable();
                    break;
            }

            base.BeginCreateSumResult(ref dt);
        }
        public IQueryable<Table> PagerResult()
        {
            throw new NotImplementedException();
        }
    }

    public class Research2 : Statisticalform, FormField
    {
        public Research2(FormType Type)
            : base()
        {
            base.Table = "Research2";
            base.SumHeaderColumns = 9;
            base.DetailHeaderColumns = 10;
            base.SumSql = string.Format(@"SELECT 
RM.YEAR, U.UNIVERSITY_ID, U.UNIVERSITY_KIND AS UKIND
, CASE U.UNIVERSITY_TYPE WHEN 'Rel' THEN 'Reg' ELSE U.UNIVERSITY_TYPE END AS UTYPE
,SL.DATA_NAME AS D_1_COUNT
, CASE SL1.DATA_NAME WHEN '宗教研修學院' THEN '一般大學' ELSE SL1.DATA_NAME END AS D_2_COUNT
, U.UNIVERSITY_NAME AS D_3_COUNT,
NATIONAL_SCIENCE AS D_5_COUNT,
INTERNATIONAL_SCIENCE AS D_6_COUNT,
NATIONAL_OTHER AS D_7_COUNT,
INTERNATIONAL_OTHER AS D_8_COUNT,
RE2.ACTIVE
FROM SYS_RPT_RESEARCH2 RE2
JOIN SYS_RPT_MST AS RM ON RM.RPT_MST_KEY = RE2.RPT_MST_KEY
JOIN SYS_B_UNIVERSITY U ON RE2.UNIVERSITY_KEY = U.UNIVERSITY_KEY
JOIN SSYS_COMBOBOX_LIST AS SL ON UPPER(U.UNIVERSITY_KIND) = SL.DATA_ID AND SL.DATA_TYPE = 'BUILD_TYPE'
JOIN SSYS_COMBOBOX_LIST AS SL1 ON U.UNIVERSITY_TYPE = SL1.DATA_ID AND SL1.DATA_TYPE = 'UNIVERSITY_TYPE'
WHERE U.UNIVERSITY_TYPE NOT IN ('Air') AND U.ACTIVE = 'Y'
ORDER BY UNIVERSITY_ID, YEAR");
            base.DetailSql = "";
            base.Formtype = Type;
            base.DataBind();
        }
        public override void BeginCreateSumResult(ref DataTable dt)
        {
            switch (Formtype)
            {
                case FormType.Sum:
                    dt = (from row in base.FilterDataTable.AsEnumerable()
                          group row by
                          new
                          {
                              YEAR = row.Field<int>("YEAR"),
                              SEMESTER = row.Field<int>("SEMESTER")

                          } into g
                          orderby g.Key.YEAR
                          select new
                          {
                              YEAR = g.Key.YEAR.ToString(),
                              SEMESTER = g.Key.SEMESTER.ToString(),
                              D_1_COUNT = string.Empty,
                              D_5_COUNT = g.Sum(x => double.Parse(x["D_5_COUNT"].ToString())),
                              D_6_COUNT = g.Sum(x => double.Parse(x["D_6_COUNT"].ToString())),
                              D_7_COUNT = g.Sum(x => double.Parse(x["D_7_COUNT"].ToString())),

                          }).AsDataTable();
                    break;
                case FormType.Detail:
                    dt = (from row in base.FilterDataTable.AsEnumerable()
                          group row by
                          new
                          {
                              YEAR = row.Field<int>("YEAR"),
                              SEMESTER = row.Field<int>("SEMESTER")

                          } into g
                          orderby g.Key.YEAR
                          select new
                          {
                              YEAR = g.Key.YEAR.ToString(),
                              SEMESTER = g.Key.SEMESTER.ToString(),
                              D_1_COUNT = string.Empty,
                              D_6_COUNT = g.Sum(x => double.Parse(x["D_6_COUNT"].ToString())),
                              D_7_COUNT = g.Sum(x => double.Parse(x["D_7_COUNT"].ToString())),
                              D_8_COUNT = g.Sum(x => double.Parse(x["D_8_COUNT"].ToString())),

                          }).AsDataTable();
                    break;
            }

            base.BeginCreateSumResult(ref dt);
        }
        public IQueryable<Table> PagerResult()
        {
            throw new NotImplementedException();
        }
    }

    public class Research3 : Statisticalform, FormField
    {
        public Research3(FormType Type)
            : base()
        {
            base.Table = "Research3";
            base.SumHeaderColumns = 6;
            base.DetailHeaderColumns = 8;
            base.SumSql = string.Format(@"SELECT 
RM.YEAR, U.UNIVERSITY_ID, U.UNIVERSITY_KIND AS UKIND
, CASE U.UNIVERSITY_TYPE WHEN 'Rel' THEN 'Reg' ELSE U.UNIVERSITY_TYPE END AS UTYPE
, SL.DATA_NAME AS D_1_COUNT
, CASE SL1.DATA_NAME WHEN '宗教研修學院' THEN '一般大學' ELSE SL1.DATA_NAME END AS D_2_COUNT
, U.UNIVERSITY_NAME AS D_3_COUNT,
SUM(FELLOW_COUNT) AS D_4_COUNT,
SUM(ACADEMICIAN_COUNT) AS D_5_COUNT,
RE3.ACTIVE
FROM SYS_RPT_RESEARCH3 RE3
JOIN SYS_RPT_MST AS RM ON RM.RPT_MST_KEY = RE3.RPT_MST_KEY
JOIN SYS_B_UNIVERSITY U ON RE3.UNIVERSITY_KEY = U.UNIVERSITY_KEY
JOIN SSYS_COMBOBOX_LIST AS SL ON UPPER(U.UNIVERSITY_KIND) = SL.DATA_ID AND SL.DATA_TYPE = 'BUILD_TYPE'
JOIN SSYS_COMBOBOX_LIST AS SL1 ON U.UNIVERSITY_TYPE = SL1.DATA_ID AND SL1.DATA_TYPE = 'UNIVERSITY_TYPE'
WHERE U.UNIVERSITY_TYPE NOT IN ('Air') and U.ACTIVE = 'Y'
GROUP BY RM.YEAR, U.UNIVERSITY_ID, U.UNIVERSITY_KIND, U.UNIVERSITY_TYPE,SL.DATA_NAME,SL1.DATA_NAME,U.UNIVERSITY_NAME,RE3.ACTIVE
ORDER BY UNIVERSITY_ID, YEAR");
            base.DetailSql = string.Format(@"SELECT 
RM.YEAR, U.UNIVERSITY_ID, U.UNIVERSITY_KIND AS UKIND
, CASE U.UNIVERSITY_TYPE WHEN 'Rel' THEN 'Reg' ELSE U.UNIVERSITY_TYPE END AS UTYPE
, SUBSTRING(RE3.DEPARTMENT_ID, 1, 4) AS CLASS_ID
, SL.DATA_NAME AS D_1_COUNT
, CASE SL1.DATA_NAME WHEN '宗教研修學院' THEN '一般大學' ELSE SL1.DATA_NAME END AS D_2_COUNT
, U.UNIVERSITY_NAME AS D_3_COUNT,
DEPARTMENT_ID,
DEPARTMENT_NAME AS D_4_COUNT,
sum(FELLOW_COUNT) AS D_5_COUNT,
sum(ACADEMICIAN_COUNT) AS D_6_COUNT,
RE3.ACTIVE
FROM SYS_RPT_RESEARCH3 RE3
JOIN SYS_RPT_MST AS RM ON RM.RPT_MST_KEY = RE3.RPT_MST_KEY
JOIN SYS_B_UNIVERSITY U ON RE3.UNIVERSITY_KEY = U.UNIVERSITY_KEY
JOIN SSYS_COMBOBOX_LIST AS SL ON UPPER(U.UNIVERSITY_KIND) = SL.DATA_ID AND SL.DATA_TYPE = 'BUILD_TYPE'
JOIN SSYS_COMBOBOX_LIST AS SL1 ON U.UNIVERSITY_TYPE = SL1.DATA_ID AND SL1.DATA_TYPE = 'UNIVERSITY_TYPE'
WHERE U.UNIVERSITY_TYPE NOT IN ('AIR') AND U.ACTIVE = 'Y'
group by 
RM.YEAR, U.UNIVERSITY_ID, U.UNIVERSITY_KIND, U.UNIVERSITY_TYPE, RE3.DEPARTMENT_ID,SL.DATA_NAME, 
SL1.DATA_NAME, U.UNIVERSITY_NAME, DEPARTMENT_NAME,RE3.ACTIVE
ORDER BY UNIVERSITY_ID, YEAR");
            base.Formtype = Type;
            base.DataBind();
        }
        public override void BeginCreateSumResult(ref DataTable dt)
        {
            switch (Formtype)
            {
                case FormType.Sum:
                    dt = (from row in base.FilterDataTable.AsEnumerable()
                          group row by
                          new
                          {
                              YEAR = row.Field<int>("YEAR"),
                              SEMESTER = row.Field<int>("SEMESTER")

                          } into g
                          orderby g.Key.YEAR
                          select new
                          {
                              YEAR = g.Key.YEAR.ToString(),
                              SEMESTER = g.Key.SEMESTER.ToString(),
                              D_1_COUNT = string.Empty,
                              D_5_COUNT = g.Sum(x => double.Parse(x["D_5_COUNT"].ToString())),
                              D_6_COUNT = g.Sum(x => double.Parse(x["D_6_COUNT"].ToString())),
                              D_7_COUNT = g.Sum(x => double.Parse(x["D_7_COUNT"].ToString())),

                          }).AsDataTable();
                    break;
                case FormType.Detail:
                    dt = (from row in base.FilterDataTable.AsEnumerable()
                          group row by
                          new
                          {
                              YEAR = row.Field<int>("YEAR"),
                              SEMESTER = row.Field<int>("SEMESTER")

                          } into g
                          orderby g.Key.YEAR
                          select new
                          {
                              YEAR = g.Key.YEAR.ToString(),
                              SEMESTER = g.Key.SEMESTER.ToString(),
                              D_1_COUNT = string.Empty,
                              D_6_COUNT = g.Sum(x => double.Parse(x["D_6_COUNT"].ToString())),
                              D_7_COUNT = g.Sum(x => double.Parse(x["D_7_COUNT"].ToString())),
                              D_8_COUNT = g.Sum(x => double.Parse(x["D_8_COUNT"].ToString())),

                          }).AsDataTable();
                    break;
            }

            base.BeginCreateSumResult(ref dt);
        }
        public IQueryable<Table> PagerResult()
        {
            throw new NotImplementedException();
        }
    }

    //    public class Research4_0 : Statisticalform, FormField
    //    {
    //        public Research4_0(FormType Type)
    //            : base()
    //        {
    //            base.Table = "Research4_0";
    //            base.SumHeaderColumns = 9;
    //            base.DetailHeaderColumns = 12;
    //            base.SumSql = string.Format(@"SELECT 
    //RM.YEAR, U.UNIVERSITY_ID, U.UNIVERSITY_KIND AS UKIND, U.UNIVERSITY_TYPE AS UTYPE
    //--, DIRECTOR_TYPE AS FILTER1
    //,SL.DATA_NAME AS D_1_COUNT, 
    //SL1.DATA_NAME AS D_2_COUNT, 
    //U.UNIVERSITY_NAME AS D_3_COUNT,
    //--SL2.DATA_NAME AS D_4_COUNT,
    //SUM(CONVERT(float,G_DOLLAR)) AS D_5_COUNT,
    //SUM(CONVERT(float,E_DOLLAR)) AS D_6_COUNT,
    //SUM(CONVERT(float,O_DOLLAR)) AS D_7_COUNT,
    //SUM(CONVERT(float,S_DOLLAR)) AS D_8_COUNT,
    //SUM(CONVERT(float,TOTAL_DOLLAR)) AS D_9_COUNT,
    //RE4.ACTIVE
    //FROM SYS_RPT_RESEARCH4 RE4
    //JOIN SYS_RPT_MST AS RM ON RM.RPT_MST_KEY = RE4.RPT_MST_KEY
    //JOIN SYS_B_UNIVERSITY U ON RE4.UNIVERSITY_KEY = U.UNIVERSITY_KEY
    //JOIN SSYS_COMBOBOX_LIST AS SL ON UPPER(U.UNIVERSITY_KIND) = SL.DATA_ID AND SL.DATA_TYPE = 'BUILD_TYPE'
    //JOIN SSYS_COMBOBOX_LIST AS SL1 ON U.UNIVERSITY_TYPE = SL1.DATA_ID AND SL1.DATA_TYPE = 'UNIVERSITY_TYPE'
    //JOIN SSYS_COMBOBOX_LIST AS SL2 ON RE4.DIRECTOR_TYPE = SL2.DATA_ID AND SL2.DATA_TYPE = 'RESEARCH4'
    //WHERE U.UNIVERSITY_TYPE IN ('Reg','Rel','Tech') AND U.ACTIVE = 'Y'
    //GROUP BY
    //RM.YEAR, U.UNIVERSITY_ID, U.UNIVERSITY_KIND, U.UNIVERSITY_TYPE,SL.DATA_NAME, 
    //SL1.DATA_NAME, U.UNIVERSITY_NAME,RE4.ACTIVE
    //ORDER BY UNIVERSITY_ID, YEAR");
    //            base.DetailSql = string.Format(@"");
    //            base.Formtype = Type;
    //            base.DataBind();
    //        }
    //        public override void BeginCreateSumResult(ref DataTable dt)
    //        {
    //            switch (Formtype)
    //            {
    //                case FormType.Sum:
    //                    dt = (from row in base.FilterDataTable.AsEnumerable()
    //                          group row by
    //                          new
    //                          {
    //                              YEAR = row.Field<int>("YEAR"),
    //                              SEMESTER = row.Field<int>("SEMESTER")

    //                          } into g
    //                          orderby g.Key.YEAR
    //                          select new
    //                          {
    //                              YEAR = g.Key.YEAR.ToString(),
    //                              SEMESTER = g.Key.SEMESTER.ToString(),
    //                              D_1_COUNT = string.Empty,
    //                              D_5_COUNT = g.Sum(x => double.Parse(x["D_5_COUNT"].ToString())),
    //                              D_6_COUNT = g.Sum(x => double.Parse(x["D_6_COUNT"].ToString())),
    //                              D_7_COUNT = g.Sum(x => double.Parse(x["D_7_COUNT"].ToString())),

    //                          }).AsDataTable();
    //                    break;
    //                case FormType.Detail:
    //                    dt = (from row in base.FilterDataTable.AsEnumerable()
    //                          group row by
    //                          new
    //                          {
    //                              YEAR = row.Field<int>("YEAR"),
    //                              SEMESTER = row.Field<int>("SEMESTER")

    //                          } into g
    //                          orderby g.Key.YEAR
    //                          select new
    //                          {
    //                              YEAR = g.Key.YEAR.ToString(),
    //                              SEMESTER = g.Key.SEMESTER.ToString(),
    //                              D_1_COUNT = string.Empty,
    //                              D_6_COUNT = g.Sum(x => double.Parse(x["D_6_COUNT"].ToString())),
    //                              D_7_COUNT = g.Sum(x => double.Parse(x["D_7_COUNT"].ToString())),
    //                              D_8_COUNT = g.Sum(x => double.Parse(x["D_8_COUNT"].ToString())),

    //                          }).AsDataTable();
    //                    break;
    //            }

    //            base.BeginCreateSumResult(ref dt);
    //        }
    //        public IQueryable<Table> PagerResult()
    //        {
    //            throw new NotImplementedException();
    //        }
    //    }

    public class Research4 : Statisticalform, FormField
    {
        public Research4(FormType Type)
            : base()
        {
            base.Table = "Research4";
            base.SumHeaderColumns = 10;
            base.DetailHeaderColumns = 16;
            base.SumSql = string.Format(@"--研究類5.學校承接學術研究計畫成效明細表(3月)
select
YEAR, UNIVERSITY_ID, UKIND, UTYPE, FILTER1,
D_1_COUNT, 
D_2_COUNT, 
D_3_COUNT,
D_5_COUNT,
--SUM(isnull(G1,0)) AS D_7_COUNT,
--SUM(isnull(G2,0)) AS D_8_COUNT,
--SUM(isnull(G3,0)) AS D_9_COUNT,
--SUM(isnull(G4,0)) AS D_10_COUNT,
--SUM(isnull(G5,0)) AS D_11_COUNT,
--SUM(isnull(G6,0)) AS D_12_COUNT,
SUM(isnull(G1,0))+SUM(isnull(G2,0))+SUM(isnull(G3,0))+SUM(isnull(G4,0))+SUM(isnull(G5,0))+SUM(isnull(G6,0)) AS D_13_COUNT,
SUM(isnull(E,0)) AS D_14_COUNT,
SUM(isnull(O,0)) AS D_15_COUNT,
SUM(isnull(S,0)) AS D_16_COUNT,
SUM(isnull(DOLLAR,0)) AS D_17_COUNT,
ACTIVE
from
(	
	select
	RM.YEAR, U.UNIVERSITY_ID, U.UNIVERSITY_KIND AS UKIND
	, CASE U.UNIVERSITY_TYPE WHEN 'Rel' THEN 'Reg' ELSE U.UNIVERSITY_TYPE END AS UTYPE
	, DIRECTOR_TYPE AS FILTER1,
	SL.DATA_NAME AS D_1_COUNT
	, CASE SL1.DATA_NAME WHEN '宗教研修學院' THEN '一般大學' ELSE SL1.DATA_NAME END AS D_2_COUNT
	, U.UNIVERSITY_NAME AS D_3_COUNT,
	SL2.DATA_NAME AS D_5_COUNT,
	CASE WHEN SPONSOR = 'G1' THEN SUM(CONVERT(bigint, DOLLAR)) END AS G1,
	CASE WHEN SPONSOR = 'G2' THEN SUM(CONVERT(bigint, DOLLAR)) END AS G2,
	CASE WHEN SPONSOR = 'G3' THEN SUM(CONVERT(bigint, DOLLAR)) END AS G3,
	CASE WHEN SPONSOR = 'G4' THEN SUM(CONVERT(bigint, DOLLAR)) END AS G4,
	CASE WHEN SPONSOR = 'G5' THEN SUM(CONVERT(bigint, DOLLAR)) END AS G5,
	CASE WHEN SPONSOR = 'G6' THEN SUM(CONVERT(bigint, DOLLAR)) END AS G6,
	CASE WHEN SPONSOR = 'E' THEN SUM(CONVERT(bigint, DOLLAR)) END AS E,
	CASE WHEN SPONSOR = 'O' THEN SUM(CONVERT(bigint, DOLLAR)) END AS O,
	CASE WHEN SPONSOR = 'S' THEN SUM(CONVERT(bigint, DOLLAR)) END AS S,
	SUM(CONVERT(bigint, DOLLAR)) AS DOLLAR,
	RE4.ACTIVE
	from SYS_RPT_TEACHER_RESEARCH_SPONSOR RE4
	JOIN SYS_RPT_MST AS RM ON RM.RPT_MST_KEY = RE4.RPT_MST_KEY
	JOIN SYS_B_UNIVERSITY U ON RE4.UNIVERSITY_KEY = U.UNIVERSITY_KEY
	JOIN SSYS_COMBOBOX_LIST AS SL ON UPPER(U.UNIVERSITY_KIND) = SL.DATA_ID AND SL.DATA_TYPE = 'BUILD_TYPE'
	JOIN SSYS_COMBOBOX_LIST AS SL1 ON U.UNIVERSITY_TYPE = SL1.DATA_ID AND SL1.DATA_TYPE = 'UNIVERSITY_TYPE'
	JOIN SSYS_COMBOBOX_LIST AS SL2 ON RE4.DIRECTOR_TYPE = SL2.DATA_ID AND SL2.DATA_TYPE = 'RESEARCH4'
	WHERE U.UNIVERSITY_TYPE IN ('Reg','Rel','Tech') AND U.ACTIVE = 'Y'
	GROUP BY
	RM.YEAR, U.UNIVERSITY_ID, U.UNIVERSITY_KIND, U.UNIVERSITY_TYPE, DIRECTOR_TYPE,
	SL.DATA_NAME, SL1.DATA_NAME, U.UNIVERSITY_NAME, SL2.DATA_NAME, SPONSOR, RE4.ACTIVE
)top1
group by
YEAR, UNIVERSITY_ID, UKIND, UTYPE, FILTER1,D_1_COUNT, D_2_COUNT, D_3_COUNT,D_5_COUNT,ACTIVE
ORDER BY UNIVERSITY_ID, YEAR");
//            base.SumSql = string.Format(@"SELECT 
//RM.YEAR, U.UNIVERSITY_ID, U.UNIVERSITY_KIND AS UKIND, U.UNIVERSITY_TYPE AS UTYPE, 
//DIRECTOR_TYPE AS FILTER1,
//SL.DATA_NAME AS D_1_COUNT, 
//SL1.DATA_NAME AS D_2_COUNT, 
//U.UNIVERSITY_NAME AS D_3_COUNT,
//SL2.DATA_NAME AS D_4_COUNT,
//SUM(CONVERT(float,G_DOLLAR)) AS D_5_COUNT,
//SUM(CONVERT(float,E_DOLLAR)) AS D_6_COUNT,
//SUM(CONVERT(float,O_DOLLAR)) AS D_7_COUNT,
//SUM(CONVERT(float,S_DOLLAR)) AS D_8_COUNT,
//SUM(CONVERT(float,TOTAL_DOLLAR)) AS D_9_COUNT,
//RE4.ACTIVE
//FROM SYS_RPT_RESEARCH4 RE4
//JOIN SYS_RPT_MST AS RM ON RM.RPT_MST_KEY = RE4.RPT_MST_KEY
//JOIN SYS_B_UNIVERSITY U ON RE4.UNIVERSITY_KEY = U.UNIVERSITY_KEY
//JOIN SSYS_COMBOBOX_LIST AS SL ON UPPER(U.UNIVERSITY_KIND) = SL.DATA_ID AND SL.DATA_TYPE = 'BUILD_TYPE'
//JOIN SSYS_COMBOBOX_LIST AS SL1 ON U.UNIVERSITY_TYPE = SL1.DATA_ID AND SL1.DATA_TYPE = 'UNIVERSITY_TYPE'
//JOIN SSYS_COMBOBOX_LIST AS SL2 ON RE4.DIRECTOR_TYPE = SL2.DATA_ID AND SL2.DATA_TYPE = 'RESEARCH4'
//WHERE U.UNIVERSITY_TYPE IN ('Reg','Rel','Tech') AND U.ACTIVE = 'Y'
//GROUP BY
//RM.YEAR, U.UNIVERSITY_ID, U.UNIVERSITY_KIND, U.UNIVERSITY_TYPE, DIRECTOR_TYPE,SL.DATA_NAME, 
//SL1.DATA_NAME, U.UNIVERSITY_NAME,SL2.DATA_NAME,RE4.ACTIVE
//ORDER BY UNIVERSITY_ID, YEAR, FILTER1");
            base.DetailSql = string.Format(@"select
YEAR, UNIVERSITY_ID, UKIND, UTYPE, FILTER1,
D_1_COUNT, 
D_2_COUNT, 
D_3_COUNT,
D_5_COUNT,
SUM(isnull(G1,0)) AS D_7_COUNT,
SUM(isnull(G2,0)) AS D_8_COUNT,
SUM(isnull(G3,0)) AS D_9_COUNT,
SUM(isnull(G4,0)) AS D_10_COUNT,
SUM(isnull(G5,0)) AS D_11_COUNT,
SUM(isnull(G6,0)) AS D_12_COUNT,
SUM(isnull(G1,0))+SUM(isnull(G2,0))+SUM(isnull(G3,0))+SUM(isnull(G4,0))+SUM(isnull(G5,0))+SUM(isnull(G6,0)) AS D_13_COUNT,
SUM(isnull(E,0)) AS D_14_COUNT,
SUM(isnull(O,0)) AS D_15_COUNT,
SUM(isnull(S,0)) AS D_16_COUNT,
SUM(isnull(DOLLAR,0)) AS D_17_COUNT,
ACTIVE
from
(	
	select
	RM.YEAR, U.UNIVERSITY_ID, U.UNIVERSITY_KIND AS UKIND
	, CASE U.UNIVERSITY_TYPE WHEN 'Rel' THEN 'Reg' ELSE U.UNIVERSITY_TYPE END AS UTYPE
	, DIRECTOR_TYPE AS FILTER1
	,SL.DATA_NAME AS D_1_COUNT
	, CASE SL1.DATA_NAME WHEN '宗教研修學院' THEN '一般大學' ELSE SL1.DATA_NAME END AS D_2_COUNT
	, U.UNIVERSITY_NAME AS D_3_COUNT,
	SL2.DATA_NAME AS D_5_COUNT,
	CASE WHEN SPONSOR = 'G1' THEN SUM(CONVERT(bigint, DOLLAR)) END AS G1,
	CASE WHEN SPONSOR = 'G2' THEN SUM(CONVERT(bigint, DOLLAR)) END AS G2,
	CASE WHEN SPONSOR = 'G3' THEN SUM(CONVERT(bigint, DOLLAR)) END AS G3,
	CASE WHEN SPONSOR = 'G4' THEN SUM(CONVERT(bigint, DOLLAR)) END AS G4,
	CASE WHEN SPONSOR = 'G5' THEN SUM(CONVERT(bigint, DOLLAR)) END AS G5,
	CASE WHEN SPONSOR = 'G6' THEN SUM(CONVERT(bigint, DOLLAR)) END AS G6,
	CASE WHEN SPONSOR = 'E' THEN SUM(CONVERT(bigint, DOLLAR)) END AS E,
	CASE WHEN SPONSOR = 'O' THEN SUM(CONVERT(bigint, DOLLAR)) END AS O,
	CASE WHEN SPONSOR = 'S' THEN SUM(CONVERT(bigint, DOLLAR)) END AS S,
	SUM(CONVERT(bigint, DOLLAR)) AS DOLLAR,
	RE4.ACTIVE
	from SYS_RPT_TEACHER_RESEARCH_SPONSOR RE4
	JOIN SYS_RPT_MST AS RM ON RM.RPT_MST_KEY = RE4.RPT_MST_KEY
	JOIN SYS_B_UNIVERSITY U ON RE4.UNIVERSITY_KEY = U.UNIVERSITY_KEY
	JOIN SSYS_COMBOBOX_LIST AS SL ON UPPER(U.UNIVERSITY_KIND) = SL.DATA_ID AND SL.DATA_TYPE = 'BUILD_TYPE'
	JOIN SSYS_COMBOBOX_LIST AS SL1 ON U.UNIVERSITY_TYPE = SL1.DATA_ID AND SL1.DATA_TYPE = 'UNIVERSITY_TYPE'
	JOIN SSYS_COMBOBOX_LIST AS SL2 ON RE4.DIRECTOR_TYPE = SL2.DATA_ID AND SL2.DATA_TYPE = 'RESEARCH4'
	WHERE U.UNIVERSITY_TYPE IN ('Reg','Rel','Tech') AND U.ACTIVE = 'Y'
	GROUP BY
	RM.YEAR, U.UNIVERSITY_ID, U.UNIVERSITY_KIND, U.UNIVERSITY_TYPE, DIRECTOR_TYPE,
	SL.DATA_NAME, SL1.DATA_NAME, U.UNIVERSITY_NAME, SL2.DATA_NAME, SPONSOR, RE4.ACTIVE
)top1
group by
YEAR, UNIVERSITY_ID, UKIND, UTYPE, FILTER1,D_1_COUNT, D_2_COUNT, D_3_COUNT,D_5_COUNT,ACTIVE
ORDER BY UNIVERSITY_ID, YEAR");
//            base.DetailSql = string.Format(@"SELECT 
//RM.YEAR, U.UNIVERSITY_ID, U.UNIVERSITY_KIND AS UKIND, U.UNIVERSITY_TYPE AS UTYPE, DIRECTOR_TYPE AS FILTER1,
//SL.DATA_NAME AS D_1_COUNT, 
//SL1.DATA_NAME AS D_2_COUNT, 
//U.UNIVERSITY_NAME AS D_3_COUNT,
//DEPARTMENT_NAME AS D_4_COUNT,
//SL2.DATA_NAME AS D_5_COUNT,
//PROJECT_NAME AS D_6_COUNT,
//G_DOLLAR AS D_7_COUNT,
//E_DOLLAR AS D_8_COUNT,
//O_DOLLAR AS D_9_COUNT,
//S_DOLLAR AS D_10_COUNT,
//TOTAL_DOLLAR AS D_11_COUNT,
//RE4.ACTIVE
//FROM SYS_RPT_RESEARCH4 RE4
//JOIN SYS_RPT_MST AS RM ON RM.RPT_MST_KEY = RE4.RPT_MST_KEY
//JOIN SYS_B_UNIVERSITY U ON RE4.UNIVERSITY_KEY = U.UNIVERSITY_KEY
//JOIN SSYS_COMBOBOX_LIST AS SL ON UPPER(U.UNIVERSITY_KIND) = SL.DATA_ID AND SL.DATA_TYPE = 'BUILD_TYPE'
//JOIN SSYS_COMBOBOX_LIST AS SL1 ON U.UNIVERSITY_TYPE = SL1.DATA_ID AND SL1.DATA_TYPE = 'UNIVERSITY_TYPE'
//JOIN SSYS_COMBOBOX_LIST AS SL2 ON RE4.DIRECTOR_TYPE = SL2.DATA_ID AND SL2.DATA_TYPE = 'RESEARCH4'
//WHERE U.UNIVERSITY_TYPE IN ('Reg','Rel','Tech') AND U.ACTIVE = 'Y'
//ORDER BY UNIVERSITY_ID, YEAR");
            base.Formtype = Type;
            base.DataBind();
        }
        public override void BeginCreateSumResult(ref DataTable dt)
        {
            switch (Formtype)
            {
                case FormType.Sum:
                    dt = (from row in base.FilterDataTable.AsEnumerable()
                          group row by
                          new
                          {
                              YEAR = row.Field<int>("YEAR"),
                              SEMESTER = row.Field<int>("SEMESTER")

                          } into g
                          orderby g.Key.YEAR
                          select new
                          {
                              YEAR = g.Key.YEAR.ToString(),
                              SEMESTER = g.Key.SEMESTER.ToString(),
                              D_1_COUNT = string.Empty,
                              D_5_COUNT = g.Sum(x => double.Parse(x["D_5_COUNT"].ToString())),
                              D_6_COUNT = g.Sum(x => double.Parse(x["D_6_COUNT"].ToString())),
                              D_7_COUNT = g.Sum(x => double.Parse(x["D_7_COUNT"].ToString())),

                          }).AsDataTable();
                    break;
                case FormType.Detail:
                    dt = (from row in base.FilterDataTable.AsEnumerable()
                          group row by
                          new
                          {
                              YEAR = row.Field<int>("YEAR"),
                              SEMESTER = row.Field<int>("SEMESTER")

                          } into g
                          orderby g.Key.YEAR
                          select new
                          {
                              YEAR = g.Key.YEAR.ToString(),
                              SEMESTER = g.Key.SEMESTER.ToString(),
                              D_1_COUNT = string.Empty,
                              D_6_COUNT = g.Sum(x => double.Parse(x["D_6_COUNT"].ToString())),
                              D_7_COUNT = g.Sum(x => double.Parse(x["D_7_COUNT"].ToString())),
                              D_8_COUNT = g.Sum(x => double.Parse(x["D_8_COUNT"].ToString())),

                          }).AsDataTable();
                    break;
            }

            base.BeginCreateSumResult(ref dt);
        }
        public IQueryable<Table> PagerResult()
        {
            throw new NotImplementedException();
        }
    }

    public class Research5_0 : Statisticalform, FormField
    {
        public Research5_0(FormType Type)
            : base()
        {
            base.Table = "Reserach5_0";
            base.SumHeaderColumns = 7;
            base.DetailHeaderColumns = 9;
            base.SumSql = string.Format(@"SELECT
YEAR,UNIVERSITY_ID,UKIND,UTYPE
--,NATION
,D_1_COUNT,D_2_COUNT,D_3_COUNT
--,D_4_COUNT
,SUM(ISNULL(D_5_COUNT,0)) AS D_5_COUNT
,SUM(ISNULL(D_6_COUNT,0)) AS D_6_COUNT
,SUM(ISNULL(D_5_COUNT,0)+ISNULL(D_6_COUNT,0)) AS D_7_COUNT
,ACTIVE
FROM
(
SELECT 
RM.YEAR, U.UNIVERSITY_ID, U.UNIVERSITY_KIND AS UKIND
, CASE U.UNIVERSITY_TYPE WHEN 'Rel' THEN 'Reg' ELSE U.UNIVERSITY_TYPE END AS UTYPE
--, dbo.Padleft(AREA,'0',3) AS NATION
,SL.DATA_NAME AS D_1_COUNT
, CASE SL1.DATA_NAME WHEN '宗教研修學院' THEN '一般大學' ELSE SL1.DATA_NAME END AS D_2_COUNT
, U.UNIVERSITY_NAME AS D_3_COUNT,
--SN.NAME AS D_4_COUNT,
CASE WHEN EXHIBITION_MODE = 'A' THEN COUNT(RE5.CONFERENCE_NAME) END AS D_5_COUNT,
CASE WHEN EXHIBITION_MODE = 'B' THEN COUNT(RE5.CONFERENCE_NAME) END AS D_6_COUNT,
RE5.ACTIVE
FROM SYS_RPT_RESEARCH5 RE5
JOIN SYS_RPT_MST AS RM ON RM.RPT_MST_KEY = RE5.RPT_MST_KEY
JOIN SYS_B_UNIVERSITY U ON RE5.UNIVERSITY_KEY = U.UNIVERSITY_KEY
JOIN SSYS_COMBOBOX_LIST AS SL ON UPPER(U.UNIVERSITY_KIND) = SL.DATA_ID AND SL.DATA_TYPE = 'BUILD_TYPE'
JOIN SSYS_COMBOBOX_LIST AS SL1 ON U.UNIVERSITY_TYPE = SL1.DATA_ID AND SL1.DATA_TYPE = 'UNIVERSITY_TYPE'
JOIN SYS_NATION AS SN ON dbo.Padleft(RE5.AREA,'0',3) = dbo.Padleft(SN.NATION_ID,'0',3)
WHERE U.UNIVERSITY_TYPE NOT IN ('Mil','Air') AND U.ACTIVE = 'Y'
GROUP BY
RM.YEAR, U.UNIVERSITY_ID, U.UNIVERSITY_KIND, U.UNIVERSITY_TYPE, SL.DATA_NAME, SL1.DATA_NAME, U.UNIVERSITY_NAME, AREA, EXHIBITION_MODE
--,SN.NAME
,RE5.ACTIVE
) A
GROUP BY
ACTIVE,YEAR,UNIVERSITY_ID,UKIND,UTYPE
--,NATION
,D_1_COUNT,D_2_COUNT,D_3_COUNT--,D_4_COUNT
ORDER BY UNIVERSITY_ID, YEAR");
            base.DetailSql = string.Format(@"SELECT
YEAR,UNIVERSITY_ID,UKIND,UTYPE
,CASE WHEN FILTER1 IN ('1','2','9') THEN '1' WHEN FILTER1 IN ('5','6','7') THEN '7' ELSE FILTER1 END AS FILTER1
,NATION
,D_1_COUNT,D_2_COUNT,D_3_COUNT
,CASE WHEN D_4_COUNT IN ('北美','中南美','南美') THEN '美洲' WHEN D_4_COUNT IN ('亞西','亞太','亞洲') THEN '亞洲' ELSE D_4_COUNT END AS D_4_COUNT
,D_5_COUNT
,SUM(ISNULL(D_6_COUNT,0)) AS D_6_COUNT
,SUM(ISNULL(D_7_COUNT,0)) AS D_7_COUNT
,SUM(ISNULL(D_6_COUNT,0))+SUM(ISNULL(D_7_COUNT,0)) AS D_8_COUNT
,ACTIVE
FROM
(
SELECT 
RM.YEAR, U.UNIVERSITY_ID, U.UNIVERSITY_KIND AS UKIND
, CASE U.UNIVERSITY_TYPE WHEN 'Rel' THEN 'Reg' ELSE U.UNIVERSITY_TYPE END AS UTYPE
,SN.STATE AS FILTER1, dbo.Padleft(AREA,'0',3) AS NATION
,SL.DATA_NAME AS D_1_COUNT
, CASE SL1.DATA_NAME WHEN '宗教研修學院' THEN '一般大學' ELSE SL1.DATA_NAME END AS D_2_COUNT
, U.UNIVERSITY_NAME AS D_3_COUNT,
SL3.DATA_NAME AS D_4_COUNT,
SN.NAME AS D_5_COUNT,
CASE WHEN EXHIBITION_MODE = 'A' THEN COUNT(RE5.CONFERENCE_NAME) END AS D_6_COUNT,
CASE WHEN EXHIBITION_MODE = 'B' THEN COUNT(RE5.CONFERENCE_NAME) END AS D_7_COUNT,
RE5.ACTIVE
FROM SYS_RPT_RESEARCH5 RE5
JOIN SYS_RPT_MST AS RM ON RM.RPT_MST_KEY = RE5.RPT_MST_KEY
JOIN SYS_B_UNIVERSITY U ON RE5.UNIVERSITY_KEY = U.UNIVERSITY_KEY
JOIN SSYS_COMBOBOX_LIST AS SL ON UPPER(U.UNIVERSITY_KIND) = SL.DATA_ID AND SL.DATA_TYPE = 'BUILD_TYPE'
JOIN SSYS_COMBOBOX_LIST AS SL1 ON U.UNIVERSITY_TYPE = SL1.DATA_ID AND SL1.DATA_TYPE = 'UNIVERSITY_TYPE'
JOIN SYS_NATION AS SN ON dbo.Padleft(RE5.AREA,'0',3) = dbo.Padleft(SN.NATION_ID,'0',3)
JOIN SSYS_COMBOBOX_LIST SL3 ON SN.STATE = SL3.DATA_ID AND SL3.DATA_TYPE = 'STATE'
WHERE U.UNIVERSITY_TYPE NOT IN ('Mil','Air') AND U.ACTIVE = 'Y'
GROUP BY
RM.YEAR, U.UNIVERSITY_ID, U.UNIVERSITY_KIND, U.UNIVERSITY_TYPE,SN.STATE, SL.DATA_NAME, SL1.DATA_NAME, U.UNIVERSITY_NAME, EXHIBITION_MODE
,SL3.DATA_NAME,SN.NAME,AREA,RE5.ACTIVE
) A
GROUP BY
ACTIVE,YEAR,UNIVERSITY_ID,UKIND,UTYPE
,FILTER1
,D_1_COUNT,D_2_COUNT,D_3_COUNT,D_4_COUNT,D_5_COUNT,NATION
ORDER BY UNIVERSITY_ID, YEAR, NATION");
            //            base.DetailSql = string.Format(@"SELECT
            //YEAR,UNIVERSITY_ID,UKIND,UTYPE
            //,CASE WHEN FILTER1 IN ('1','2','9') THEN '1' WHEN FILTER1 IN ('5','6','7') THEN '7' ELSE FILTER1 END AS FILTER1
            //,D_1_COUNT,D_2_COUNT,D_3_COUNT
            //,CASE WHEN D_4_COUNT IN ('北美','中南美','南美') THEN '美洲' WHEN D_4_COUNT IN ('亞西','亞太','亞洲') THEN '亞洲' ELSE D_4_COUNT END AS D_4_COUNT
            //,SUM(ISNULL(D_5_COUNT,0)) AS D_5_COUNT,
            //SUM(ISNULL(D_6_COUNT,0)) AS D_6_COUNT,
            //ACTIVE
            //FROM
            //(
            //SELECT 
            //RM.YEAR, U.UNIVERSITY_ID, U.UNIVERSITY_KIND AS UKIND, U.UNIVERSITY_TYPE AS UTYPE
            //,SN.STATE AS FILTER1
            //,SL.DATA_NAME AS D_1_COUNT, 
            //SL1.DATA_NAME AS D_2_COUNT, 
            //U.UNIVERSITY_NAME AS D_3_COUNT,
            //SL3.DATA_NAME AS D_4_COUNT,
            //CASE WHEN EXHIBITION_MODE = 'A' THEN COUNT(RE5.CONFERENCE_NAME) END AS D_5_COUNT,
            //CASE WHEN EXHIBITION_MODE = 'B' THEN COUNT(RE5.CONFERENCE_NAME) END AS D_6_COUNT,
            //RE5.ACTIVE
            //FROM SYS_RPT_RESEARCH5 RE5
            //JOIN SYS_RPT_MST AS RM ON RM.RPT_MST_KEY = RE5.RPT_MST_KEY
            //JOIN SYS_B_UNIVERSITY U ON RE5.UNIVERSITY_KEY = U.UNIVERSITY_KEY
            //JOIN SSYS_COMBOBOX_LIST AS SL ON UPPER(U.UNIVERSITY_KIND) = SL.DATA_ID AND SL.DATA_TYPE = 'BUILD_TYPE'
            //JOIN SSYS_COMBOBOX_LIST AS SL1 ON U.UNIVERSITY_TYPE = SL1.DATA_ID AND SL1.DATA_TYPE = 'UNIVERSITY_TYPE'
            //JOIN SYS_NATION AS SN ON dbo.Padleft(RE5.AREA,'0',3) = dbo.Padleft(SN.NATION_ID,'0',3)
            //JOIN SSYS_COMBOBOX_LIST SL3 ON SN.STATE = SL3.DATA_ID AND SL3.DATA_TYPE = 'STATE'
            //WHERE U.UNIVERSITY_TYPE NOT IN ('Mil','Air') AND U.ACTIVE = 'Y'
            //GROUP BY
            //RM.YEAR, U.UNIVERSITY_ID, U.UNIVERSITY_KIND, U.UNIVERSITY_TYPE,SN.STATE, SL.DATA_NAME, SL1.DATA_NAME, U.UNIVERSITY_NAME, EXHIBITION_MODE
            //,SL3.DATA_NAME,RE5.ACTIVE
            //) A
            //GROUP BY
            //ACTIVE,YEAR,UNIVERSITY_ID,UKIND,UTYPE
            //,FILTER1
            //,D_1_COUNT,D_2_COUNT,D_3_COUNT,D_4_COUNT
            //ORDER BY UNIVERSITY_ID, YEAR, FILTER1");
            base.Formtype = Type;
            base.DataBind();
        }
        public override void BeginCreateSumResult(ref DataTable dt)
        {
            switch (Formtype)
            {
                case FormType.Sum:
                    dt = (from row in base.FilterDataTable.AsEnumerable()
                          group row by
                          new
                          {
                              YEAR = row.Field<int>("YEAR")

                          } into g
                          orderby g.Key.YEAR
                          select new
                          {
                              YEAR = g.Key.YEAR.ToString(),
                              D_1_COUNT = string.Empty,
                              D_5_COUNT = g.Sum(x => double.Parse(x["D_5_COUNT"].ToString())),
                              D_6_COUNT = g.Sum(x => double.Parse(x["D_6_COUNT"].ToString()))

                          }).AsDataTable();
                    break;
                case FormType.Detail:

                    break;
            }

            base.BeginCreateSumResult(ref dt);
        }
        public IQueryable<Table> PagerResult()
        {
            throw new NotImplementedException();
        }
    }

    public class Research5 : Statisticalform, FormField
    {
        public Research5(FormType Type)
            : base()
        {
            base.Table = "Reserach5";
            base.SumHeaderColumns = 7;
            base.DetailHeaderColumns = 10;
            base.SumSql = string.Format(@"SELECT
YEAR,UNIVERSITY_ID,UKIND,UTYPE,NATION,
D_1_COUNT,D_2_COUNT,D_3_COUNT,D_4_COUNT,
SUM(ISNULL(D_5_COUNT,0)) AS D_5_COUNT,
SUM(ISNULL(D_6_COUNT,0)) AS D_6_COUNT,
ACTIVE
FROM
(
	SELECT 
	RM.YEAR, U.UNIVERSITY_ID, U.UNIVERSITY_KIND AS UKIND
	, CASE U.UNIVERSITY_TYPE WHEN 'Rel' THEN 'Reg' ELSE U.UNIVERSITY_TYPE END AS UTYPE
	, dbo.Padleft(AREA,'0',3) AS NATION
	,SL.DATA_NAME AS D_1_COUNT
	, CASE SL1.DATA_NAME WHEN '宗教研修學院' THEN '一般大學' ELSE SL1.DATA_NAME END AS D_2_COUNT
	, U.UNIVERSITY_NAME AS D_3_COUNT,
	SN.NAME AS D_4_COUNT,
	CASE WHEN EXHIBITION_MODE = 'A' THEN COUNT(RE5.CONFERENCE_NAME) END AS D_5_COUNT,
	CASE WHEN EXHIBITION_MODE = 'B' THEN COUNT(RE5.CONFERENCE_NAME) END AS D_6_COUNT,
	RE5.ACTIVE
	FROM SYS_RPT_RESEARCH5 RE5
	JOIN SYS_RPT_MST AS RM ON RM.RPT_MST_KEY = RE5.RPT_MST_KEY
	JOIN SYS_B_UNIVERSITY U ON RE5.UNIVERSITY_KEY = U.UNIVERSITY_KEY
	JOIN SSYS_COMBOBOX_LIST AS SL ON UPPER(U.UNIVERSITY_KIND) = SL.DATA_ID AND SL.DATA_TYPE = 'BUILD_TYPE'
	JOIN SSYS_COMBOBOX_LIST AS SL1 ON U.UNIVERSITY_TYPE = SL1.DATA_ID AND SL1.DATA_TYPE = 'UNIVERSITY_TYPE'
	JOIN SYS_NATION AS SN ON dbo.Padleft(RE5.AREA,'0',3) = dbo.Padleft(SN.NATION_ID,'0',3)
	WHERE U.UNIVERSITY_TYPE NOT IN ('Mil','Air') AND U.ACTIVE = 'Y'
	GROUP BY
	RM.YEAR, U.UNIVERSITY_ID, U.UNIVERSITY_KIND, U.UNIVERSITY_TYPE, SL.DATA_NAME, SL1.DATA_NAME, U.UNIVERSITY_NAME, AREA, EXHIBITION_MODE,SN.NAME,RE5.ACTIVE
) A
GROUP BY
ACTIVE,YEAR,UNIVERSITY_ID,UKIND,UTYPE,NATION,D_1_COUNT,D_2_COUNT,D_3_COUNT,D_4_COUNT
ORDER BY UNIVERSITY_ID, YEAR");
            base.DetailSql = string.Format(@"SELECT 
RM.YEAR, U.UNIVERSITY_ID
, U.UNIVERSITY_KIND AS UKIND
, CASE U.UNIVERSITY_TYPE WHEN 'Rel' THEN 'Reg' ELSE U.UNIVERSITY_TYPE END AS UTYPE
, EXHIBITION_MODE AS FILTER1, dbo.Padleft(AREA,'0',3) AS NATION,
SL.DATA_NAME AS D_1_COUNT
, CASE SL1.DATA_NAME WHEN '宗教研修學院' THEN '一般大學' ELSE SL1.DATA_NAME END AS D_2_COUNT
, U.UNIVERSITY_NAME AS D_3_COUNT,
SL2.DATA_NAME AS D_4_COUNT,
SN.NAME AS D_5_COUNT,
CONFERENCE_NAME AS D_6_COUNT,
BEGIN_DATE AS D_7_COUNT,
END_DATE AS D_8_COUNT,
RE5.ACTIVE
FROM SYS_RPT_RESEARCH5 RE5
JOIN SYS_RPT_MST AS RM ON RM.RPT_MST_KEY = RE5.RPT_MST_KEY
JOIN SYS_B_UNIVERSITY U ON RE5.UNIVERSITY_KEY = U.UNIVERSITY_KEY
JOIN SSYS_COMBOBOX_LIST AS SL ON UPPER(U.UNIVERSITY_KIND) = SL.DATA_ID AND SL.DATA_TYPE = 'BUILD_TYPE'
JOIN SSYS_COMBOBOX_LIST AS SL1 ON U.UNIVERSITY_TYPE = SL1.DATA_ID AND SL1.DATA_TYPE = 'UNIVERSITY_TYPE'
JOIN SSYS_COMBOBOX_LIST AS SL2 ON RE5.EXHIBITION_MODE = SL2.DATA_ID AND SL2.DATA_TYPE = 'RESEARCH5'
JOIN SYS_NATION AS SN ON dbo.Padleft(RE5.AREA,'0',3) = dbo.Padleft(SN.NATION_ID,'0',3)
WHERE U.UNIVERSITY_TYPE NOT IN ('Mil','Air') AND U.ACTIVE = 'Y'
ORDER BY UNIVERSITY_ID, YEAR");
            base.Formtype = Type;
            base.DataBind();
        }
        public override void BeginCreateSumResult(ref DataTable dt)
        {
            switch (Formtype)
            {
                case FormType.Sum:
                    dt = (from row in base.FilterDataTable.AsEnumerable()
                          group row by
                          new
                          {
                              YEAR = row.Field<int>("YEAR")

                          } into g
                          orderby g.Key.YEAR
                          select new
                          {
                              YEAR = g.Key.YEAR.ToString(),
                              D_1_COUNT = string.Empty,
                              D_5_COUNT = g.Sum(x => double.Parse(x["D_5_COUNT"].ToString())),
                              D_6_COUNT = g.Sum(x => double.Parse(x["D_6_COUNT"].ToString()))

                          }).AsDataTable();
                    break;
                case FormType.Detail:

                    break;
            }

            base.BeginCreateSumResult(ref dt);
        }
        public IQueryable<Table> PagerResult()
        {
            throw new NotImplementedException();
        }
    }

    public class Research6_0 : Statisticalform, FormField
    {
        public Research6_0(FormType Type)
            : base()
        {
            base.Table = "Research6_0";
            base.SumHeaderColumns = 8;
            base.DetailHeaderColumns = 10;
            base.SumSql = string.Format(@"SELECT 
RM.YEAR, U.UNIVERSITY_ID, U.UNIVERSITY_KIND AS UKIND
, CASE U.UNIVERSITY_TYPE WHEN 'Rel' THEN 'Reg' ELSE U.UNIVERSITY_TYPE END AS UTYPE
--,dbo.Padleft(AREA,'0',3) AS NATION
,SL.DATA_NAME AS D_1_COUNT
, CASE SL1.DATA_NAME WHEN '宗教研修學院' THEN '一般大學' ELSE SL1.DATA_NAME END AS D_2_COUNT
, U.UNIVERSITY_NAME AS D_3_COUNT,
--SN.NAME AS D_4_COUNT,
SUM(ALLIANCE_COUNT) AS D_5_COUNT,
SUM(TRANSNATIONAL_COUNT) AS D_6_COUNT,
SUM(OTHER_COUNT) AS D_7_COUNT,
--SUM(OTHER_DOLLAR) AS D_8_COUNT,
SUM(CAST(OTHER_DOLLAR AS decimal(18,0))) AS D_8_COUNT,
RE6.ACTIVE
FROM SYS_RPT_RESEARCH6 RE6
JOIN SYS_RPT_MST AS RM ON RM.RPT_MST_KEY = RE6.RPT_MST_KEY
JOIN SYS_B_UNIVERSITY U ON RE6.UNIVERSITY_KEY = U.UNIVERSITY_KEY
JOIN SSYS_COMBOBOX_LIST AS SL ON UPPER(U.UNIVERSITY_KIND) = SL.DATA_ID AND SL.DATA_TYPE = 'BUILD_TYPE'
JOIN SSYS_COMBOBOX_LIST AS SL1 ON U.UNIVERSITY_TYPE = SL1.DATA_ID AND SL1.DATA_TYPE = 'UNIVERSITY_TYPE'
JOIN SYS_NATION AS SN ON dbo.Padleft(RE6.AREA,'0',3) = dbo.Padleft(SN.NATION_ID,'0',3)
WHERE U.UNIVERSITY_TYPE NOT IN ('Mil','AIR') AND U.ACTIVE = 'Y'
GROUP BY
RM.YEAR, U.UNIVERSITY_ID, U.UNIVERSITY_KIND, U.UNIVERSITY_TYPE
,SL.DATA_NAME, SL1.DATA_NAME, 
U.UNIVERSITY_NAME,RE6.ACTIVE
ORDER BY UNIVERSITY_ID, YEAR");
            base.DetailSql = @"SELECT 
YEAR, UNIVERSITY_ID, UKIND, UTYPE ,FILTER1,NATION
,D_1_COUNT, D_2_COUNT, D_3_COUNT, D_4_COUNT,  D_5_COUNT,
SUM(D_6_COUNT) AS D_6_COUNT,
SUM(D_7_COUNT) AS D_7_COUNT,
SUM(D_8_COUNT) AS D_8_COUNT,
SUM(CAST(D_9_COUNT AS decimal(18,0))) AS D_9_COUNT
,ACTIVE
FROM
(
	SELECT 
	RM.YEAR, U.UNIVERSITY_ID, U.UNIVERSITY_KIND AS UKIND
	, CASE U.UNIVERSITY_TYPE WHEN 'Rel' THEN 'Reg' ELSE U.UNIVERSITY_TYPE END AS UTYPE
	,CASE WHEN SN.STATE IN ('1','2','9') THEN '1' WHEN SN.STATE IN ('5','6','7') THEN '7' ELSE SN.STATE END AS FILTER1
	, dbo.Padleft(AREA,'0',3) AS NATION
	,SL.DATA_NAME AS D_1_COUNT
	, CASE SL1.DATA_NAME WHEN '宗教研修學院' THEN '一般大學' ELSE SL1.DATA_NAME END AS D_2_COUNT
	, U.UNIVERSITY_NAME AS D_3_COUNT
	,CASE WHEN SL3.DATA_NAME IN ('北美','中南美','南美') THEN '美洲' WHEN SL3.DATA_NAME IN ('亞西','亞太','亞洲') THEN '亞洲' ELSE SL3.DATA_NAME END AS D_4_COUNT,
	SN.NAME AS D_5_COUNT,
	ALLIANCE_COUNT AS D_6_COUNT,
	TRANSNATIONAL_COUNT AS D_7_COUNT,
	OTHER_COUNT AS D_8_COUNT,
	CAST(OTHER_DOLLAR AS decimal(18,0)) AS D_9_COUNT,
	RE6.ACTIVE
	FROM SYS_RPT_RESEARCH6 RE6
	JOIN SYS_RPT_MST AS RM ON RM.RPT_MST_KEY = RE6.RPT_MST_KEY
	JOIN SYS_B_UNIVERSITY U ON RE6.UNIVERSITY_KEY = U.UNIVERSITY_KEY
	JOIN SSYS_COMBOBOX_LIST AS SL ON UPPER(U.UNIVERSITY_KIND) = SL.DATA_ID AND SL.DATA_TYPE = 'BUILD_TYPE'
	JOIN SSYS_COMBOBOX_LIST AS SL1 ON U.UNIVERSITY_TYPE = SL1.DATA_ID AND SL1.DATA_TYPE = 'UNIVERSITY_TYPE'
	JOIN SYS_NATION AS SN ON dbo.Padleft(RE6.AREA,'0',3) = dbo.Padleft(SN.NATION_ID,'0',3)
	JOIN SSYS_COMBOBOX_LIST SL3 ON SN.STATE = SL3.DATA_ID AND SL3.DATA_TYPE = 'STATE'
	WHERE U.UNIVERSITY_TYPE NOT IN ('Mil','AIR') AND U.ACTIVE = 'Y'
)A
GROUP BY YEAR, UNIVERSITY_ID, UKIND, UTYPE ,FILTER1,NATION,D_1_COUNT, D_2_COUNT, D_3_COUNT, D_4_COUNT, D_5_COUNT,ACTIVE
ORDER BY UNIVERSITY_ID, YEAR,NATION";
            //            base.DetailSql = @"SELECT 
            //YEAR, UNIVERSITY_ID, UKIND, UTYPE ,FILTER1
            //,D_1_COUNT, D_2_COUNT, D_3_COUNT, D_4_COUNT,
            //SUM(D_5_COUNT) AS D_5_COUNT,
            //SUM(D_6_COUNT) AS D_6_COUNT,
            //SUM(D_7_COUNT) AS D_7_COUNT,
            //SUM(CAST(D_8_COUNT AS decimal(18,0))) AS D_8_COUNT,
            //ACTIVE
            //FROM
            //(
            //	SELECT 
            //	RM.YEAR, U.UNIVERSITY_ID, U.UNIVERSITY_KIND AS UKIND, U.UNIVERSITY_TYPE AS UTYPE
            //	,CASE WHEN SN.STATE IN ('1','2','9') THEN '1' WHEN SN.STATE IN ('5','6','7') THEN '7' ELSE SN.STATE END AS FILTER1
            //	,SL.DATA_NAME AS D_1_COUNT, 
            //	SL1.DATA_NAME AS D_2_COUNT, 
            //	U.UNIVERSITY_NAME AS D_3_COUNT
            //	,CASE WHEN SL3.DATA_NAME IN ('北美','中南美','南美') THEN '美洲' WHEN SL3.DATA_NAME IN ('亞西','亞太','亞洲') THEN '亞洲' ELSE SL3.DATA_NAME END AS D_4_COUNT,
            //	ALLIANCE_COUNT AS D_5_COUNT,
            //	TRANSNATIONAL_COUNT AS D_6_COUNT,
            //	OTHER_COUNT AS D_7_COUNT,
            //	CAST(OTHER_DOLLAR AS decimal(18,0)) AS D_8_COUNT,
            //	RE6.ACTIVE
            //	FROM SYS_RPT_RESEARCH6 RE6
            //	JOIN SYS_RPT_MST AS RM ON RM.RPT_MST_KEY = RE6.RPT_MST_KEY
            //	JOIN SYS_B_UNIVERSITY U ON RE6.UNIVERSITY_KEY = U.UNIVERSITY_KEY
            //	JOIN SSYS_COMBOBOX_LIST AS SL ON UPPER(U.UNIVERSITY_KIND) = SL.DATA_ID AND SL.DATA_TYPE = 'BUILD_TYPE'
            //	JOIN SSYS_COMBOBOX_LIST AS SL1 ON U.UNIVERSITY_TYPE = SL1.DATA_ID AND SL1.DATA_TYPE = 'UNIVERSITY_TYPE'
            //	JOIN SYS_NATION AS SN ON dbo.Padleft(RE6.AREA,'0',3) = dbo.Padleft(SN.NATION_ID,'0',3)
            //	JOIN SSYS_COMBOBOX_LIST SL3 ON SN.STATE = SL3.DATA_ID AND SL3.DATA_TYPE = 'STATE'
            //	WHERE U.UNIVERSITY_TYPE NOT IN ('Mil','AIR') AND U.ACTIVE = 'Y'
            //)A
            //GROUP BY YEAR, UNIVERSITY_ID, UKIND, UTYPE ,FILTER1,D_1_COUNT, D_2_COUNT, D_3_COUNT, D_4_COUNT,ACTIVE
            //ORDER BY UNIVERSITY_ID, YEAR,FILTER1";
            base.Formtype = Type;
            base.DataBind();
        }
        public override void BeginCreateSumResult(ref DataTable dt)
        {
            switch (Formtype)
            {
                case FormType.Sum:
                    dt = (from row in base.FilterDataTable.AsEnumerable()
                          group row by
                          new
                          {
                              YEAR = row.Field<int>("YEAR")

                          } into g
                          orderby g.Key.YEAR
                          select new
                          {
                              YEAR = g.Key.YEAR.ToString(),
                              D_1_COUNT = string.Empty,
                              D_6_COUNT = g.Sum(x => double.Parse(x["D_6_COUNT"].ToString())),
                              D_7_COUNT = g.Sum(x => double.Parse(x["D_7_COUNT"].ToString())),
                              D_8_COUNT = g.Sum(x => double.Parse(x["D_8_COUNT"].ToString()))
                          }).AsDataTable();
                    break;
                case FormType.Detail:
                    break;
            }

            base.BeginCreateSumResult(ref dt);
        }
        public IQueryable<Table> PagerResult()
        {
            throw new NotImplementedException();
        }
    }

    public class Research6 : Statisticalform, FormField
    {
        public Research6(FormType Type)
            : base()
        {
            base.Table = "Research6";
            base.SumHeaderColumns = 9;
            base.DetailHeaderColumns = 10;
            base.SumSql = string.Format(@"SELECT 
RM.YEAR, U.UNIVERSITY_ID, U.UNIVERSITY_KIND AS UKIND
, CASE U.UNIVERSITY_TYPE WHEN 'Rel' THEN 'Reg' ELSE U.UNIVERSITY_TYPE END AS UTYPE
, dbo.Padleft(AREA,'0',3) AS NATION,
SL.DATA_NAME AS D_1_COUNT 
, CASE SL1.DATA_NAME WHEN '宗教研修學院' THEN '一般大學' ELSE SL1.DATA_NAME END AS D_2_COUNT
, U.UNIVERSITY_NAME AS D_3_COUNT,
SN.NAME AS D_4_COUNT,
ALLIANCE_COUNT AS D_5_COUNT,
TRANSNATIONAL_COUNT AS D_6_COUNT,
OTHER_COUNT AS D_7_COUNT,
OTHER_DOLLAR AS D_8_COUNT,
RE6.ACTIVE
FROM SYS_RPT_RESEARCH6 RE6
JOIN SYS_RPT_MST AS RM ON RM.RPT_MST_KEY = RE6.RPT_MST_KEY
JOIN SYS_B_UNIVERSITY U ON RE6.UNIVERSITY_KEY = U.UNIVERSITY_KEY
JOIN SSYS_COMBOBOX_LIST AS SL ON UPPER(U.UNIVERSITY_KIND) = SL.DATA_ID AND SL.DATA_TYPE = 'BUILD_TYPE'
JOIN SSYS_COMBOBOX_LIST AS SL1 ON U.UNIVERSITY_TYPE = SL1.DATA_ID AND SL1.DATA_TYPE = 'UNIVERSITY_TYPE'
JOIN SYS_NATION AS SN ON dbo.Padleft(RE6.AREA,'0',3) = dbo.Padleft(SN.NATION_ID,'0',3)
WHERE U.UNIVERSITY_TYPE NOT IN ('Mil','AIR') AND U.ACTIVE = 'Y'
ORDER BY UNIVERSITY_ID, YEAR");
            base.DetailSql = "";
            base.Formtype = Type;
            base.DataBind();
        }
        public override void BeginCreateSumResult(ref DataTable dt)
        {
            switch (Formtype)
            {
                case FormType.Sum:
                    dt = (from row in base.FilterDataTable.AsEnumerable()
                          group row by
                          new
                          {
                              YEAR = row.Field<int>("YEAR")

                          } into g
                          orderby g.Key.YEAR
                          select new
                          {
                              YEAR = g.Key.YEAR.ToString(),
                              D_1_COUNT = string.Empty,
                              D_6_COUNT = g.Sum(x => double.Parse(x["D_6_COUNT"].ToString())),
                              D_7_COUNT = g.Sum(x => double.Parse(x["D_7_COUNT"].ToString())),
                              D_8_COUNT = g.Sum(x => double.Parse(x["D_8_COUNT"].ToString()))
                          }).AsDataTable();
                    break;
                case FormType.Detail:
                    break;
            }

            base.BeginCreateSumResult(ref dt);
        }
        public IQueryable<Table> PagerResult()
        {
            throw new NotImplementedException();
        }
    }

    public class Research7 : Statisticalform, FormField
    {
        public Research7(FormType Type)
            : base()
        {
            base.Table = "Research7";
            base.SumHeaderColumns = 16;
            base.DetailHeaderColumns = 10;
            base.SumSql = string.Format(@"SELECT 
YEAR, UNIVERSITY_ID,A.UNIVERSITY_KEY, UKIND, UTYPE,
D_1_COUNT,
D_2_COUNT,
D_3_COUNT,
SUM(ISNULL(N_DOLLAR,0)) AS D_4_COUNT,
SUM(ISNULL(GA_DOLLAR,0)) AS D_5_COUNT,
SUM(ISNULL(GB_DOLLAR,0)) AS D_6_COUNT,
SUM(ISNULL(GC_DOLLAR,0)) AS D_7_COUNT,
SUM(ISNULL(GD_DOLLAR,0)) AS D_8_COUNT,
SUM(ISNULL(GE1_DOLLAR,0)) AS D_9_COUNT,
SUM(ISNULL(EA_DOLLAR,0)) AS D_10_COUNT,
SUM(ISNULL(EB_DOLLAR,0)) AS D_11_COUNT,
SUM(ISNULL(ED_DOLLAR,0)) AS D_12_COUNT,
SUM(ISNULL(OA_DOLLAR,0)) AS D_13_COUNT,
SUM(ISNULL(OB_DOLLAR,0)) AS D_14_COUNT,
SUM(ISNULL(OD_DOLLAR,0)) AS D_15_COUNT
,A.ACTIVE
FROM
(
	SELECT 
	RM.YEAR, U.UNIVERSITY_ID,U.UNIVERSITY_KEY, U.UNIVERSITY_KIND AS UKIND
	, CASE U.UNIVERSITY_TYPE WHEN 'Rel' THEN 'Reg' ELSE U.UNIVERSITY_TYPE END AS UTYPE
	,SL.DATA_NAME AS D_1_COUNT
	, CASE SL1.DATA_NAME WHEN '宗教研修學院' THEN '一般大學' ELSE SL1.DATA_NAME END AS D_2_COUNT
	, U.UNIVERSITY_NAME AS D_3_COUNT,
	CASE WHEN PROJECT_CATEGORY = 'N' THEN SUM(RE7.DOLLAR) END AS N_DOLLAR,
	CASE WHEN FUND_CATEGORY = 'G' AND PROJECT_CATEGORY = 'A' THEN SUM(RE7.DOLLAR) END AS GA_DOLLAR,
	CASE WHEN FUND_CATEGORY = 'G' AND PROJECT_CATEGORY = 'B' THEN SUM(RE7.DOLLAR) END AS GB_DOLLAR,
	CASE WHEN FUND_CATEGORY = 'G' AND PROJECT_CATEGORY = 'C' THEN SUM(RE7.DOLLAR) END AS GC_DOLLAR,
	CASE WHEN FUND_CATEGORY = 'G' AND PROJECT_CATEGORY = 'D' THEN SUM(RE7.DOLLAR) END AS GD_DOLLAR,
	CASE WHEN FUND_CATEGORY = 'G' AND PROJECT_CATEGORY = 'E1' THEN SUM(RE7.DOLLAR) END AS GE1_DOLLAR,
	CASE WHEN FUND_CATEGORY = 'E' AND PROJECT_CATEGORY = 'A' THEN SUM(RE7.DOLLAR) END AS EA_DOLLAR,
	CASE WHEN FUND_CATEGORY = 'E' AND PROJECT_CATEGORY = 'B' THEN SUM(RE7.DOLLAR) END AS EB_DOLLAR,
	CASE WHEN FUND_CATEGORY = 'E' AND PROJECT_CATEGORY = 'D' THEN SUM(RE7.DOLLAR) END AS ED_DOLLAR,
	CASE WHEN FUND_CATEGORY = 'O' AND PROJECT_CATEGORY = 'A' THEN SUM(RE7.DOLLAR) END AS OA_DOLLAR,
	CASE WHEN FUND_CATEGORY = 'O' AND PROJECT_CATEGORY = 'B' THEN SUM(RE7.DOLLAR) END AS OB_DOLLAR,
	CASE WHEN FUND_CATEGORY = 'O' AND PROJECT_CATEGORY = 'D' THEN SUM(RE7.DOLLAR) END AS OD_DOLLAR,
	RE7.ACTIVE
	FROM SYS_RPT_RESEARCH7 RE7
	JOIN SYS_RPT_MST AS RM ON RM.RPT_MST_KEY = RE7.RPT_MST_KEY
	JOIN SYS_B_UNIVERSITY U ON RE7.UNIVERSITY_KEY = U.UNIVERSITY_KEY
	JOIN SSYS_COMBOBOX_LIST AS SL ON UPPER(U.UNIVERSITY_KIND) = SL.DATA_ID AND SL.DATA_TYPE = 'BUILD_TYPE'
	JOIN SSYS_COMBOBOX_LIST AS SL1 ON U.UNIVERSITY_TYPE = SL1.DATA_ID AND SL1.DATA_TYPE = 'UNIVERSITY_TYPE'
	JOIN SSYS_COMBOBOX_LIST AS SL2 ON RE7.FUND_CATEGORY = SL2.DATA_ID AND SL2.DATA_TYPE = 'RESEARCH7'
	WHERE U.UNIVERSITY_TYPE NOT IN ('MIL','AIR') AND U.ACTIVE = 'Y'
	GROUP BY 
	RM.YEAR, U.UNIVERSITY_ID,U.UNIVERSITY_KEY, U.UNIVERSITY_KIND, U.UNIVERSITY_TYPE, FUND_CATEGORY,
	SL.DATA_NAME, SL1.DATA_NAME, U.UNIVERSITY_NAME,FUND_CATEGORY,PROJECT_CATEGORY,RE7.ACTIVE
) A
GROUP BY 
YEAR, UNIVERSITY_ID,A.UNIVERSITY_KEY, UKIND, UTYPE, D_1_COUNT,D_2_COUNT,D_3_COUNT,A.ACTIVE
ORDER BY UNIVERSITY_ID, YEAR");
            base.DetailSql = "";
            base.Formtype = Type;
            base.DataBind();
        }
        public override void BeginCreateSumResult(ref DataTable dt)
        {
            switch (Formtype)
            {
                case FormType.Sum:
                    dt = (from row in base.FilterDataTable.AsEnumerable()
                          group row by
                          new
                          {
                              YEAR = row.Field<int>("YEAR"),
                              SEMESTER = row.Field<int>("SEMESTER")

                          } into g
                          orderby g.Key.YEAR
                          select new
                          {
                              YEAR = g.Key.YEAR.ToString(),
                              SEMESTER = g.Key.SEMESTER.ToString(),
                              D_1_COUNT = string.Empty,
                              D_5_COUNT = g.Sum(x => double.Parse(x["D_5_COUNT"].ToString())),
                              D_6_COUNT = g.Sum(x => double.Parse(x["D_6_COUNT"].ToString())),
                              D_7_COUNT = g.Sum(x => double.Parse(x["D_7_COUNT"].ToString())),

                          }).AsDataTable();
                    break;
                case FormType.Detail:
                    dt = (from row in base.FilterDataTable.AsEnumerable()
                          group row by
                          new
                          {
                              YEAR = row.Field<int>("YEAR"),
                              SEMESTER = row.Field<int>("SEMESTER")

                          } into g
                          orderby g.Key.YEAR
                          select new
                          {
                              YEAR = g.Key.YEAR.ToString(),
                              SEMESTER = g.Key.SEMESTER.ToString(),
                              D_1_COUNT = string.Empty,
                              D_6_COUNT = g.Sum(x => double.Parse(x["D_6_COUNT"].ToString())),
                              D_7_COUNT = g.Sum(x => double.Parse(x["D_7_COUNT"].ToString())),
                              D_8_COUNT = g.Sum(x => double.Parse(x["D_8_COUNT"].ToString())),

                          }).AsDataTable();
                    break;
            }

            base.BeginCreateSumResult(ref dt);
        }
        public IQueryable<Table> PagerResult()
        {
            throw new NotImplementedException();
        }
    }

    public class Research8 : Statisticalform, FormField
    {
        public Research8(FormType Type)
            : base()
        {
            base.Table = "Research8";
            base.SumHeaderColumns = 10;
            base.DetailHeaderColumns = 10;
            base.SumSql = string.Format(@"SELECT 
YEAR, UNIVERSITY_ID, UKIND, UTYPE,
UNIVERSITY_KIND AS D_1_COUNT, 
UNIVERSITY_TYPE AS D_2_COUNT, 
UNIVERSITY_NAME AS D_3_COUNT,
SUM(ISNULL(G_C_COUNT,0)) AS D_4_COUNT,
SUM(ISNULL(G_D_COUNT,0)) AS D_5_COUNT,
SUM(ISNULL(E_C_COUNT,0)) AS D_6_COUNT,
SUM(ISNULL(E_D_COUNT,0)) AS D_7_COUNT,
SUM(ISNULL(O_C_COUNT,0)) AS D_8_COUNT,
SUM(ISNULL(O_D_COUNT,0)) AS D_9_COUNT,
ACTIVE
FROM
(
	SELECT 
	RM.YEAR, U.UNIVERSITY_ID, U.UNIVERSITY_KIND AS UKIND
	, CASE U.UNIVERSITY_TYPE WHEN 'Rel' THEN 'Reg' ELSE U.UNIVERSITY_TYPE END AS UTYPE	
	,SL.DATA_NAME AS UNIVERSITY_KIND
	, CASE SL1.DATA_NAME WHEN '宗教研修學院' THEN '一般大學' ELSE SL1.DATA_NAME END AS UNIVERSITY_TYPE
	, U.UNIVERSITY_NAME,
	CASE WHEN OBJECT = 'G' AND PROJECT_KIND = 'COOPERATION' THEN SUM(RE8.COUNT) END AS G_C_COUNT,
	CASE WHEN OBJECT = 'G' AND PROJECT_KIND = 'DELEGATE' THEN SUM(RE8.COUNT) END AS G_D_COUNT,
	CASE WHEN OBJECT = 'E' AND PROJECT_KIND = 'COOPERATION' THEN SUM(RE8.COUNT) END AS E_C_COUNT,
	CASE WHEN OBJECT = 'E' AND PROJECT_KIND = 'DELEGATE' THEN SUM(RE8.COUNT) END AS E_D_COUNT,
	CASE WHEN OBJECT = 'O' AND PROJECT_KIND = 'COOPERATION' THEN SUM(RE8.COUNT) END AS O_C_COUNT,
	CASE WHEN OBJECT = 'O' AND PROJECT_KIND = 'DELEGATE' THEN SUM(RE8.COUNT) END AS O_D_COUNT,
	RE8.ACTIVE
	FROM SYS_RPT_RESEARCH8 RE8
	JOIN SYS_RPT_MST AS RM ON RM.RPT_MST_KEY = RE8.RPT_MST_KEY
	JOIN SYS_B_UNIVERSITY U ON RE8.UNIVERSITY_KEY = U.UNIVERSITY_KEY
	JOIN SSYS_COMBOBOX_LIST AS SL ON UPPER(U.UNIVERSITY_KIND) = SL.DATA_ID AND SL.DATA_TYPE = 'BUILD_TYPE'
	JOIN SSYS_COMBOBOX_LIST AS SL1 ON U.UNIVERSITY_TYPE = SL1.DATA_ID AND SL1.DATA_TYPE = 'UNIVERSITY_TYPE'
	JOIN SSYS_COMBOBOX_LIST AS SL2 ON RE8.OBJECT = SL2.DATA_ID AND SL2.DATA_TYPE = 'RESEARCH8'
	WHERE TYPE = 'A' AND U.UNIVERSITY_TYPE NOT IN ('Air','Mil') AND U.ACTIVE = 'Y'
	GROUP BY 
	RM.YEAR, U.UNIVERSITY_ID, U.UNIVERSITY_KIND, U.UNIVERSITY_TYPE,SL.DATA_NAME,
	SL1.DATA_NAME, U.UNIVERSITY_NAME,OBJECT,PROJECT_KIND,RE8.ACTIVE
) A
GROUP BY 
YEAR, UNIVERSITY_ID, UKIND, UTYPE,UNIVERSITY_KIND, UNIVERSITY_TYPE, UNIVERSITY_NAME,ACTIVE
ORDER BY UNIVERSITY_ID, YEAR");
            base.DetailSql = "";
            base.Formtype = Type;
            base.DataBind();
        }
        public override void BeginCreateSumResult(ref DataTable dt)
        {
            switch (Formtype)
            {
                case FormType.Sum:
                    dt = (from row in base.FilterDataTable.AsEnumerable()
                          group row by
                          new
                          {
                              YEAR = row.Field<int>("YEAR")
                          } into g
                          orderby g.Key.YEAR
                          select new
                          {
                              YEAR = g.Key.YEAR.ToString(),
                              D_1_COUNT = string.Empty,
                              D_4_COUNT = g.Sum(x => double.Parse(x["D_4_COUNT"].ToString())),
                              D_5_COUNT = g.Sum(x => double.Parse(x["D_5_COUNT"].ToString())),
                              D_6_COUNT = g.Sum(x => double.Parse(x["D_6_COUNT"].ToString())),
                              D_7_COUNT = g.Sum(x => double.Parse(x["D_7_COUNT"].ToString())),
                              D_8_COUNT = g.Sum(x => double.Parse(x["D_8_COUNT"].ToString())),
                              D_9_COUNT = g.Sum(x => double.Parse(x["D_9_COUNT"].ToString()))
                          }).AsDataTable();
                    break;
                case FormType.Detail:
                    dt = (from row in base.FilterDataTable.AsEnumerable()
                          group row by
                          new
                          {
                              YEAR = row.Field<int>("YEAR")
                          } into g
                          orderby g.Key.YEAR
                          select new
                          {
                              YEAR = g.Key.YEAR.ToString(),
                              D_1_COUNT = string.Empty,
                              D_4_COUNT = g.Sum(x => double.Parse(x["D_4_COUNT"].ToString())),
                              D_5_COUNT = g.Sum(x => double.Parse(x["D_5_COUNT"].ToString())),
                              D_6_COUNT = g.Sum(x => double.Parse(x["D_6_COUNT"].ToString())),
                              D_7_COUNT = g.Sum(x => double.Parse(x["D_7_COUNT"].ToString())),
                              D_8_COUNT = g.Sum(x => double.Parse(x["D_8_COUNT"].ToString())),
                              D_9_COUNT = g.Sum(x => double.Parse(x["D_9_COUNT"].ToString()))
                          }).AsDataTable();
                    break;
            }

            base.BeginCreateSumResult(ref dt);
        }
        public IQueryable<Table> PagerResult()
        {
            throw new NotImplementedException();
        }
    }

    public class Research9 : Statisticalform, FormField
    {
        public Research9(FormType Type)
            : base()
        {
            base.Table = "Research9";
            base.SumHeaderColumns = 8;
            base.DetailHeaderColumns = 10;
            base.SumSql = string.Format(@"SELECT 
YEAR, UNIVERSITY_ID, UKIND, UTYPE, 
UNIVERSITY_KIND AS D_1_COUNT, 
UNIVERSITY_TYPE AS D_2_COUNT, 
UNIVERSITY_NAME AS D_3_COUNT,
SUM(ISNULL(EC_COUNT,0)) AS D_4_COUNT,
SUM(ISNULL(ED_COUNT,0)) AS D_5_COUNT,
SUM(ISNULL(OC_COUNT,0)) AS D_6_COUNT,
SUM(ISNULL(OD_COUNT,0)) AS D_7_COUNT,
ACTIVE
FROM
(
	SELECT 
	RM.YEAR, U.UNIVERSITY_ID, U.UNIVERSITY_KIND AS UKIND
	, CASE U.UNIVERSITY_TYPE WHEN 'Rel' THEN 'Reg' ELSE U.UNIVERSITY_TYPE END AS UTYPE
	, SL.DATA_NAME AS UNIVERSITY_KIND	
	, CASE SL1.DATA_NAME WHEN '宗教研修學院' THEN '一般大學' ELSE SL1.DATA_NAME END AS UNIVERSITY_TYPE
	, U.UNIVERSITY_NAME,
	CASE WHEN OBJECT = 'E' AND PROJECT_KIND = 'COOPERATION' THEN SUM(RE8.COUNT) END AS EC_COUNT,
	CASE WHEN OBJECT = 'E' AND PROJECT_KIND = 'DELEGATE' THEN SUM(RE8.COUNT) END AS ED_COUNT,
	CASE WHEN OBJECT = 'O' AND PROJECT_KIND = 'COOPERATION' THEN SUM(RE8.COUNT) END AS OC_COUNT,
	CASE WHEN OBJECT = 'O' AND PROJECT_KIND = 'DELEGATE' THEN SUM(RE8.COUNT) END AS OD_COUNT
	,RE8.ACTIVE
	FROM SYS_RPT_RESEARCH8 RE8
	JOIN SYS_RPT_MST AS RM ON RM.RPT_MST_KEY = RE8.RPT_MST_KEY
	JOIN SYS_B_UNIVERSITY U ON RE8.UNIVERSITY_KEY = U.UNIVERSITY_KEY
	JOIN SSYS_COMBOBOX_LIST AS SL ON UPPER(U.UNIVERSITY_KIND) = SL.DATA_ID AND SL.DATA_TYPE = 'BUILD_TYPE'
	JOIN SSYS_COMBOBOX_LIST AS SL1 ON U.UNIVERSITY_TYPE = SL1.DATA_ID AND SL1.DATA_TYPE = 'UNIVERSITY_TYPE'
	WHERE TYPE = 'B' AND U.UNIVERSITY_TYPE NOT IN ('Mil','Air') AND U.ACTIVE = 'Y'
	GROUP BY 
	RM.YEAR, U.UNIVERSITY_ID, U.UNIVERSITY_KIND, U.UNIVERSITY_TYPE, SL.DATA_NAME, SL1.DATA_NAME, U.UNIVERSITY_NAME,OBJECT,PROJECT_KIND,RE8.ACTIVE
) A
GROUP BY 
YEAR, UNIVERSITY_ID, UKIND, UTYPE, UNIVERSITY_KIND, UNIVERSITY_TYPE, UNIVERSITY_NAME, ACTIVE
ORDER BY UNIVERSITY_ID, YEAR");
            base.DetailSql = "";
            base.Formtype = Type;
            base.DataBind();
        }
        public override void BeginCreateSumResult(ref DataTable dt)
        {
            switch (Formtype)
            {
                case FormType.Sum:
                    dt = (from row in base.FilterDataTable.AsEnumerable()
                          group row by
                          new
                          {
                              YEAR = row.Field<int>("YEAR"),
                              SEMESTER = row.Field<int>("SEMESTER")

                          } into g
                          orderby g.Key.YEAR
                          select new
                          {
                              YEAR = g.Key.YEAR.ToString(),
                              SEMESTER = g.Key.SEMESTER.ToString(),
                              D_1_COUNT = string.Empty,
                              D_5_COUNT = g.Sum(x => double.Parse(x["D_5_COUNT"].ToString())),
                              D_6_COUNT = g.Sum(x => double.Parse(x["D_6_COUNT"].ToString())),
                              D_7_COUNT = g.Sum(x => double.Parse(x["D_7_COUNT"].ToString())),

                          }).AsDataTable();
                    break;
                case FormType.Detail:
                    dt = (from row in base.FilterDataTable.AsEnumerable()
                          group row by
                          new
                          {
                              YEAR = row.Field<int>("YEAR"),
                              SEMESTER = row.Field<int>("SEMESTER")

                          } into g
                          orderby g.Key.YEAR
                          select new
                          {
                              YEAR = g.Key.YEAR.ToString(),
                              SEMESTER = g.Key.SEMESTER.ToString(),
                              D_1_COUNT = string.Empty,
                              D_6_COUNT = g.Sum(x => double.Parse(x["D_6_COUNT"].ToString())),
                              D_7_COUNT = g.Sum(x => double.Parse(x["D_7_COUNT"].ToString())),
                              D_8_COUNT = g.Sum(x => double.Parse(x["D_8_COUNT"].ToString())),

                          }).AsDataTable();
                    break;
            }

            base.BeginCreateSumResult(ref dt);
        }
        public IQueryable<Table> PagerResult()
        {
            throw new NotImplementedException();
        }
    }

    public class Research10 : Statisticalform, FormField
    {
        public Research10(FormType Type)
            : base()
        {
            base.Table = "Research10";
            base.SumHeaderColumns = 8;
            base.DetailHeaderColumns = 10;
            base.SumSql = string.Format(@"SELECT *
FROM
(
	SELECT
	YEAR, UNIVERSITY_ID, UKIND, UTYPE, 
	D_1_COUNT, D_2_COUNT, D_3_COUNT,
	SUM(ISNULL(ROC,0)) AS D_4_COUNT,
	SUM(ISNULL(US,0)) AS D_5_COUNT,
	SUM(ISNULL(O,0)) AS D_6_COUNT,
	SUM(ISNULL(A,0)) AS D_7_COUNT,
	ACTIVE
	FROM
	(
		SELECT
		RM.YEAR, U.UNIVERSITY_ID, U.UNIVERSITY_KIND AS UKIND
		, CASE U.UNIVERSITY_TYPE WHEN 'Rel' THEN 'Reg' ELSE U.UNIVERSITY_TYPE END AS UTYPE
		, SL.DATA_NAME AS D_1_COUNT
		, CASE SL1.DATA_NAME WHEN '宗教研修學院' THEN '一般大學' ELSE SL1.DATA_NAME END AS D_2_COUNT
		, U.UNIVERSITY_NAME AS D_3_COUNT,		
		CASE WHEN INVESTIGATE = 'ROC' THEN SUM(COUNT) END AS ROC
		,CASE WHEN INVESTIGATE = 'US' THEN SUM(COUNT) END AS US
		,CASE WHEN INVESTIGATE = 'OTHER' THEN SUM(COUNT) END AS O
		,CASE WHEN INVESTIGATE = 'AUTHORISED' THEN SUM(COUNT) END AS A
		,RE9.ACTIVE
		FROM SYS_RPT_RESEARCH_AUTHORIZATION	RE9
		JOIN SYS_RPT_MST AS RM ON RM.RPT_MST_KEY = RE9.RPT_MST_KEY
		JOIN SYS_B_UNIVERSITY U ON RE9.UNIVERSITY_KEY = U.UNIVERSITY_KEY
		JOIN SSYS_COMBOBOX_LIST AS SL ON UPPER(U.UNIVERSITY_KIND) = SL.DATA_ID AND SL.DATA_TYPE = 'BUILD_TYPE'
		JOIN SSYS_COMBOBOX_LIST AS SL1 ON U.UNIVERSITY_TYPE = SL1.DATA_ID AND SL1.DATA_TYPE = 'UNIVERSITY_TYPE'
		WHERE U.UNIVERSITY_TYPE IN ('REG','REL') AND U.ACTIVE = 'Y' AND TYPE = 'TOTAL'   AND RM.YEAR BETWEEN 100 AND 104
		GROUP BY
		RM.YEAR, U.UNIVERSITY_ID, U.UNIVERSITY_KIND, U.UNIVERSITY_TYPE
		,SL.DATA_NAME, SL1.DATA_NAME, U.UNIVERSITY_NAME,INVESTIGATE ,RE9.ACTIVE
	)TOP1
	GROUP BY
	YEAR, UNIVERSITY_ID, UKIND, UTYPE, D_1_COUNT, D_2_COUNT, D_3_COUNT,ACTIVE

	UNION ALL

	SELECT
	YEAR, UNIVERSITY_ID, UKIND, UTYPE, 
	D_1_COUNT, D_2_COUNT, D_3_COUNT,
	SUM(ISNULL(ROC1,0))+SUM(ISNULL(ROC2,0)) AS D_4_COUNT,
	SUM(ISNULL(US,0)) AS D_5_COUNT,
	SUM(ISNULL(O1,0))+SUM(ISNULL(O2,0)) AS D_6_COUNT,
	SUM(ISNULL(A1,0))+SUM(ISNULL(A2,0)) AS D_7_COUNT,
	ACTIVE
	FROM
	(
		SELECT
		RM.YEAR, U.UNIVERSITY_ID, U.UNIVERSITY_KIND AS UKIND
		, CASE U.UNIVERSITY_TYPE WHEN 'Rel' THEN 'Reg' ELSE U.UNIVERSITY_TYPE END AS UTYPE
		, SL.DATA_NAME AS D_1_COUNT 
		, CASE SL1.DATA_NAME WHEN '宗教研修學院' THEN '一般大學' ELSE SL1.DATA_NAME END AS D_2_COUNT
		,U.UNIVERSITY_NAME AS D_3_COUNT,
		CASE WHEN INVESTIGATE = 'ROC' AND TYPE = 'PATENT' THEN SUM(COUNT) END AS ROC1
		,CASE WHEN INVESTIGATE = 'ROC' AND TYPE = 'NEW_ITEM' THEN SUM(COUNT) END AS ROC2
		,CASE WHEN INVESTIGATE = 'US' AND TYPE = 'TOTAL' THEN SUM(COUNT) END AS US
		,CASE WHEN INVESTIGATE = 'OTHER' AND TYPE = 'PATENT' THEN SUM(COUNT) END AS O1
		,CASE WHEN INVESTIGATE = 'OTHER' AND TYPE = 'NEW_ITEM' THEN SUM(COUNT) END AS O2
		,CASE WHEN INVESTIGATE = 'AUTHORISED' AND TYPE = 'PATENT' THEN SUM(COUNT) END AS A1
		,CASE WHEN INVESTIGATE = 'AUTHORISED' AND TYPE = 'NEW_ITEM' THEN SUM(COUNT) END AS A2
		,RE9.ACTIVE
		FROM SYS_RPT_RESEARCH_AUTHORIZATION	RE9		
		JOIN SYS_RPT_MST AS RM ON RM.RPT_MST_KEY = RE9.RPT_MST_KEY
		JOIN SYS_B_UNIVERSITY U ON RE9.UNIVERSITY_KEY = U.UNIVERSITY_KEY
		JOIN SSYS_COMBOBOX_LIST AS SL ON UPPER(U.UNIVERSITY_KIND) = SL.DATA_ID AND SL.DATA_TYPE = 'BUILD_TYPE'
		JOIN SSYS_COMBOBOX_LIST AS SL1 ON U.UNIVERSITY_TYPE = SL1.DATA_ID AND SL1.DATA_TYPE = 'UNIVERSITY_TYPE'
		WHERE U.UNIVERSITY_TYPE IN ('reg','rel') AND U.ACTIVE = 'Y' AND RM.YEAR NOT BETWEEN 100 AND 104
		GROUP BY
		RM.YEAR, U.UNIVERSITY_ID, U.UNIVERSITY_KIND, U.UNIVERSITY_TYPE,TYPE 
		,SL.DATA_NAME, SL1.DATA_NAME, U.UNIVERSITY_NAME,INVESTIGATE ,RE9.ACTIVE
	)TOP1
	GROUP BY
	YEAR, UNIVERSITY_ID, UKIND, UTYPE, D_1_COUNT, D_2_COUNT, D_3_COUNT,ACTIVE

	UNION ALL

	SELECT
	YEAR, UNIVERSITY_ID, UKIND, UTYPE, 
	D_1_COUNT, D_2_COUNT, D_3_COUNT,
	SUM(ISNULL(ROC,0)) AS D_4_COUNT,
	SUM(ISNULL(US,0)) AS D_5_COUNT,
	SUM(ISNULL(O,0)) AS D_6_COUNT,
	SUM(ISNULL(A,0)) AS D_7_COUNT,
	ACTIVE
	FROM
	(
		SELECT
		RM.YEAR, U.UNIVERSITY_ID, U.UNIVERSITY_KIND AS UKIND
		, CASE U.UNIVERSITY_TYPE WHEN 'Rel' THEN 'Reg' ELSE U.UNIVERSITY_TYPE END AS UTYPE
		, SL.DATA_NAME AS D_1_COUNT
		, CASE SL1.DATA_NAME WHEN '宗教研修學院' THEN '一般大學' ELSE SL1.DATA_NAME END AS D_2_COUNT
		, U.UNIVERSITY_NAME AS D_3_COUNT,		
		CASE WHEN INVESTIGATE = 'ROC' THEN SUM(COUNT) END AS ROC
		,CASE WHEN INVESTIGATE = 'US' THEN SUM(COUNT) END AS US
		,CASE WHEN INVESTIGATE = 'OTHER' THEN SUM(COUNT) END AS O
		,CASE WHEN INVESTIGATE = 'AUTHORISED' THEN SUM(COUNT) END AS A
		,RE9.ACTIVE
		FROM SYS_RPT_RESEARCH_AUTHORIZATION	RE9
		JOIN SYS_RPT_MST AS RM ON RM.RPT_MST_KEY = RE9.RPT_MST_KEY
		JOIN SYS_B_UNIVERSITY U ON RE9.UNIVERSITY_KEY = U.UNIVERSITY_KEY
		JOIN SSYS_COMBOBOX_LIST AS SL ON UPPER(U.UNIVERSITY_KIND) = SL.DATA_ID AND SL.DATA_TYPE = 'BUILD_TYPE'
		JOIN SSYS_COMBOBOX_LIST AS SL1 ON U.UNIVERSITY_TYPE = SL1.DATA_ID AND SL1.DATA_TYPE = 'UNIVERSITY_TYPE'
		WHERE U.UNIVERSITY_TYPE IN ('tech') AND U.ACTIVE = 'Y' AND TYPE = 'TOTAL'
		GROUP BY
		RM.YEAR, U.UNIVERSITY_ID, U.UNIVERSITY_KIND, U.UNIVERSITY_TYPE
		,SL.DATA_NAME, SL1.DATA_NAME, U.UNIVERSITY_NAME,INVESTIGATE ,RE9.ACTIVE
	)TOP1
	GROUP BY
	YEAR, UNIVERSITY_ID, UKIND, UTYPE, D_1_COUNT, D_2_COUNT, D_3_COUNT,ACTIVE
)U123
ORDER BY UNIVERSITY_ID, YEAR");
//            base.SumSql = string.Format(@"SELECT 
//RM.YEAR, U.UNIVERSITY_ID, U.UNIVERSITY_KIND AS UKIND, U.UNIVERSITY_TYPE AS UTYPE, 
//SL.DATA_NAME AS D_1_COUNT, 
//SL1.DATA_NAME AS D_2_COUNT, 
//U.UNIVERSITY_NAME AS D_3_COUNT,
//T_COUNT AS D_4_COUNT, 
//A_COUNT AS D_5_COUNT, 
//O_COUNT AS D_6_COUNT, 
//TOTAL AS D_7_COUNT,
//RE9.ACTIVE
//FROM SYS_RPT_RESEARCH9 RE9
//JOIN SYS_RPT_MST AS RM ON RM.RPT_MST_KEY = RE9.RPT_MST_KEY
//JOIN SYS_B_UNIVERSITY U ON RE9.UNIVERSITY_KEY = U.UNIVERSITY_KEY
//JOIN SSYS_COMBOBOX_LIST AS SL ON UPPER(U.UNIVERSITY_KIND) = SL.DATA_ID AND SL.DATA_TYPE = 'BUILD_TYPE'
//JOIN SSYS_COMBOBOX_LIST AS SL1 ON U.UNIVERSITY_TYPE = SL1.DATA_ID AND SL1.DATA_TYPE = 'UNIVERSITY_TYPE'
//WHERE U.UNIVERSITY_TYPE NOT IN ('Mil','Air') AND U.ACTIVE = 'Y'
//ORDER BY UNIVERSITY_ID, YEAR");
            base.DetailSql = "";
            base.Formtype = Type;
            base.DataBind();
        }
        public override void BeginCreateSumResult(ref DataTable dt)
        {
            switch (Formtype)
            {
                case FormType.Sum:
                    dt = (from row in base.FilterDataTable.AsEnumerable()
                          group row by
                          new
                          {
                              YEAR = row.Field<int>("YEAR"),
                              SEMESTER = row.Field<int>("SEMESTER")

                          } into g
                          orderby g.Key.YEAR
                          select new
                          {
                              YEAR = g.Key.YEAR.ToString(),
                              SEMESTER = g.Key.SEMESTER.ToString(),
                              D_1_COUNT = string.Empty,
                              D_5_COUNT = g.Sum(x => double.Parse(x["D_5_COUNT"].ToString())),
                              D_6_COUNT = g.Sum(x => double.Parse(x["D_6_COUNT"].ToString())),
                              D_7_COUNT = g.Sum(x => double.Parse(x["D_7_COUNT"].ToString())),

                          }).AsDataTable();
                    break;
                case FormType.Detail:
                    dt = (from row in base.FilterDataTable.AsEnumerable()
                          group row by
                          new
                          {
                              YEAR = row.Field<int>("YEAR"),
                              SEMESTER = row.Field<int>("SEMESTER")

                          } into g
                          orderby g.Key.YEAR
                          select new
                          {
                              YEAR = g.Key.YEAR.ToString(),
                              SEMESTER = g.Key.SEMESTER.ToString(),
                              D_1_COUNT = string.Empty,
                              D_6_COUNT = g.Sum(x => double.Parse(x["D_6_COUNT"].ToString())),
                              D_7_COUNT = g.Sum(x => double.Parse(x["D_7_COUNT"].ToString())),
                              D_8_COUNT = g.Sum(x => double.Parse(x["D_8_COUNT"].ToString())),

                          }).AsDataTable();
                    break;
            }

            base.BeginCreateSumResult(ref dt);
        }
        public IQueryable<Table> PagerResult()
        {
            throw new NotImplementedException();
        }
    }

    public class Research11 : Statisticalform, FormField
    {
        public Research11(FormType Type)
            : base()
        {
            base.Table = "Research11";
            base.SumHeaderColumns = 16;
            base.DetailHeaderColumns = 10;
            base.SumSql = string.Format(@"SELECT
YEAR, UNIVERSITY_ID, UKIND, UTYPE, 
UNIVERSITY_KIND AS D_1_COUNT, 
UNIVERSITY_TYPE AS D_2_COUNT, 
UNIVERSITY_NAME AS D_3_COUNT,
SUM(ISNULL(A_DOLLAR,0)) AS D_4_COUNT,
SUM(ISNULL(B_DOLLAR,0)) AS D_5_COUNT,
SUM(ISNULL(C_DOLLAR,0)) AS D_6_COUNT,
SUM(ISNULL(D_DOLLAR,0)) AS D_7_COUNT,
SUM(ISNULL(E_DOLLAR,0)) AS D_8_COUNT,
SUM(ISNULL(H_DOLLAR,0)) AS D_9_COUNT,
SUM(ISNULL(I_DOLLAR,0)) AS D_10_COUNT,
SUM(ISNULL(J_DOLLAR,0)) AS D_11_COUNT,
SUM(ISNULL(K_DOLLAR,0)) AS D_12_COUNT,
SUM(ISNULL(L_DOLLAR,0)) AS D_13_COUNT,
SUM(ISNULL(A_DOLLAR,0)+ISNULL(B_DOLLAR,0)+ISNULL(C_DOLLAR,0)+ISNULL(D_DOLLAR,0)+ISNULL(E_DOLLAR,0)+ISNULL(H_DOLLAR,0)+ISNULL(I_DOLLAR,0)+ISNULL(J_DOLLAR,0)+ISNULL(K_DOLLAR,0)+ISNULL(L_DOLLAR,0)) AS D_14_COUNT,
SUM(ISNULL(M_DOLLAR,0)) AS D_15_COUNT
,ACTIVE
FROM
(
	SELECT 
	RM.YEAR, U.UNIVERSITY_ID, U.UNIVERSITY_KIND AS UKIND
	, CASE U.UNIVERSITY_TYPE WHEN 'Rel' THEN 'Reg' ELSE U.UNIVERSITY_TYPE END AS UTYPE
	, SL.DATA_NAME AS UNIVERSITY_KIND	
	, CASE SL1.DATA_NAME WHEN '宗教研修學院' THEN '一般大學' ELSE SL1.DATA_NAME END AS UNIVERSITY_TYPE
	, U.UNIVERSITY_NAME,
	CASE WHEN ORGANIZE = 'A' THEN SUM(RE10.DOLLAR) END AS A_DOLLAR,
	CASE WHEN ORGANIZE = 'B' THEN SUM(RE10.DOLLAR) END AS B_DOLLAR,
	CASE WHEN ORGANIZE = 'C' THEN SUM(RE10.DOLLAR) END AS C_DOLLAR,
	CASE WHEN ORGANIZE = 'D' THEN SUM(RE10.DOLLAR) END AS D_DOLLAR,
	CASE WHEN ORGANIZE = 'E' THEN SUM(RE10.DOLLAR) END AS E_DOLLAR,
	CASE WHEN ORGANIZE = 'H' THEN SUM(RE10.DOLLAR) END AS H_DOLLAR,
	CASE WHEN ORGANIZE = 'I' THEN SUM(RE10.DOLLAR) END AS I_DOLLAR,
	CASE WHEN ORGANIZE = 'J' THEN SUM(RE10.DOLLAR) END AS J_DOLLAR,
	CASE WHEN ORGANIZE = 'K' THEN SUM(RE10.DOLLAR) END AS K_DOLLAR,
	CASE WHEN ORGANIZE = 'L' THEN SUM(RE10.DOLLAR) END AS L_DOLLAR,
	CASE WHEN ORGANIZE = 'M' THEN SUM(RE10.DOLLAR) END AS M_DOLLAR
	,RE10.ACTIVE
	FROM SYS_RPT_RESEARCH10 RE10
	JOIN SYS_RPT_MST AS RM ON RM.RPT_MST_KEY = RE10.RPT_MST_KEY
	JOIN SYS_B_UNIVERSITY U ON RE10.UNIVERSITY_KEY = U.UNIVERSITY_KEY
	JOIN SSYS_COMBOBOX_LIST AS SL ON UPPER(U.UNIVERSITY_KIND) = SL.DATA_ID AND SL.DATA_TYPE = 'BUILD_TYPE'
	JOIN SSYS_COMBOBOX_LIST AS SL1 ON U.UNIVERSITY_TYPE = SL1.DATA_ID AND SL1.DATA_TYPE = 'UNIVERSITY_TYPE'
	WHERE U.UNIVERSITY_TYPE NOT IN ('Air','Mil') AND U.ACTIVE = 'Y'
	GROUP BY
	RM.YEAR, U.UNIVERSITY_ID, U.UNIVERSITY_KIND, U.UNIVERSITY_TYPE, SL.DATA_NAME, SL1.DATA_NAME, U.UNIVERSITY_NAME, ORGANIZE,RE10.ACTIVE
) A
GROUP BY
YEAR, UNIVERSITY_ID, UKIND, UTYPE, UNIVERSITY_KIND, UNIVERSITY_TYPE, UNIVERSITY_NAME,ACTIVE
ORDER BY UNIVERSITY_ID, YEAR");
            base.DetailSql = "";
            base.Formtype = Type;
            base.DataBind();
        }
        public override void BeginCreateSumResult(ref DataTable dt)
        {
            switch (Formtype)
            {
                case FormType.Sum:
                    dt = (from row in base.FilterDataTable.AsEnumerable()
                          group row by
                          new
                          {
                              YEAR = row.Field<int>("YEAR"),
                              SEMESTER = row.Field<int>("SEMESTER")

                          } into g
                          orderby g.Key.YEAR
                          select new
                          {
                              YEAR = g.Key.YEAR.ToString(),
                              SEMESTER = g.Key.SEMESTER.ToString(),
                              D_1_COUNT = string.Empty,
                              D_5_COUNT = g.Sum(x => double.Parse(x["D_5_COUNT"].ToString())),
                              D_6_COUNT = g.Sum(x => double.Parse(x["D_6_COUNT"].ToString())),
                              D_7_COUNT = g.Sum(x => double.Parse(x["D_7_COUNT"].ToString())),

                          }).AsDataTable();
                    break;
                case FormType.Detail:
                    dt = (from row in base.FilterDataTable.AsEnumerable()
                          group row by
                          new
                          {
                              YEAR = row.Field<int>("YEAR"),
                              SEMESTER = row.Field<int>("SEMESTER")

                          } into g
                          orderby g.Key.YEAR
                          select new
                          {
                              YEAR = g.Key.YEAR.ToString(),
                              SEMESTER = g.Key.SEMESTER.ToString(),
                              D_1_COUNT = string.Empty,
                              D_6_COUNT = g.Sum(x => double.Parse(x["D_6_COUNT"].ToString())),
                              D_7_COUNT = g.Sum(x => double.Parse(x["D_7_COUNT"].ToString())),
                              D_8_COUNT = g.Sum(x => double.Parse(x["D_8_COUNT"].ToString())),

                          }).AsDataTable();
                    break;
            }

            base.BeginCreateSumResult(ref dt);
        }
        public IQueryable<Table> PagerResult()
        {
            throw new NotImplementedException();
        }
    }

    public class Research12 : Statisticalform, FormField
    {
        public Research12(FormType Type)
            : base()
        {
            base.Table = "Research12";
            base.SumHeaderColumns = 7;
            base.DetailHeaderColumns = 10;
            base.SumSql = string.Format(@"SELECT 
RM.YEAR, U.UNIVERSITY_ID, U.UNIVERSITY_KIND AS UKIND
, CASE U.UNIVERSITY_TYPE WHEN 'Rel' THEN 'Reg' ELSE U.UNIVERSITY_TYPE END AS UTYPE
, SL.DATA_NAME AS D_1_COUNT
, CASE SL1.DATA_NAME WHEN '宗教研修學院' THEN '一般大學' ELSE SL1.DATA_NAME END AS D_2_COUNT
, U.UNIVERSITY_NAME AS D_3_COUNT,
TECH_TRANSFER AS D_4_COUNT, 
N_TECH_TRANSFER AS D_5_COUNT, 
Y_TECH_TRANSFER AS D_6_COUNT,
RE11.ACTIVE
FROM SYS_RPT_RESEARCH11 RE11
JOIN SYS_RPT_MST AS RM ON RM.RPT_MST_KEY = RE11.RPT_MST_KEY
JOIN SYS_B_UNIVERSITY U ON RE11.UNIVERSITY_KEY = U.UNIVERSITY_KEY
JOIN SSYS_COMBOBOX_LIST AS SL ON UPPER(U.UNIVERSITY_KIND) = SL.DATA_ID AND SL.DATA_TYPE = 'BUILD_TYPE'
JOIN SSYS_COMBOBOX_LIST AS SL1 ON U.UNIVERSITY_TYPE = SL1.DATA_ID AND SL1.DATA_TYPE = 'UNIVERSITY_TYPE'
WHERE U.UNIVERSITY_TYPE NOT IN ('AIR') AND U.ACTIVE = 'Y'
ORDER BY UNIVERSITY_ID, YEAR");
            base.DetailSql = "";
            base.Formtype = Type;
            base.DataBind();
        }
        public override void BeginCreateSumResult(ref DataTable dt)
        {
            switch (Formtype)
            {
                case FormType.Sum:
                    dt = (from row in base.FilterDataTable.AsEnumerable()
                          group row by
                          new
                          {
                              YEAR = row.Field<int>("YEAR"),
                              SEMESTER = row.Field<int>("SEMESTER")

                          } into g
                          orderby g.Key.YEAR
                          select new
                          {
                              YEAR = g.Key.YEAR.ToString(),
                              SEMESTER = g.Key.SEMESTER.ToString(),
                              D_1_COUNT = string.Empty,
                              D_5_COUNT = g.Sum(x => double.Parse(x["D_5_COUNT"].ToString())),
                              D_6_COUNT = g.Sum(x => double.Parse(x["D_6_COUNT"].ToString())),
                              D_7_COUNT = g.Sum(x => double.Parse(x["D_7_COUNT"].ToString())),

                          }).AsDataTable();
                    break;
                case FormType.Detail:
                    dt = (from row in base.FilterDataTable.AsEnumerable()
                          group row by
                          new
                          {
                              YEAR = row.Field<int>("YEAR"),
                              SEMESTER = row.Field<int>("SEMESTER")

                          } into g
                          orderby g.Key.YEAR
                          select new
                          {
                              YEAR = g.Key.YEAR.ToString(),
                              SEMESTER = g.Key.SEMESTER.ToString(),
                              D_1_COUNT = string.Empty,
                              D_6_COUNT = g.Sum(x => double.Parse(x["D_6_COUNT"].ToString())),
                              D_7_COUNT = g.Sum(x => double.Parse(x["D_7_COUNT"].ToString())),
                              D_8_COUNT = g.Sum(x => double.Parse(x["D_8_COUNT"].ToString())),

                          }).AsDataTable();
                    break;
            }

            base.BeginCreateSumResult(ref dt);
        }
        public IQueryable<Table> PagerResult()
        {
            throw new NotImplementedException();
        }
    }

    public class Research13 : Statisticalform, FormField
    {
        public Research13(FormType Type)
            : base()
        {
            base.Table = "Research13";
            base.SumHeaderColumns = 9;
            base.DetailHeaderColumns = 10;
            base.SumSql = string.Format(@"SELECT
YEAR, UNIVERSITY_ID, UKIND, UTYPE,
UNIVERSITY_KIND AS D_1_COUNT,
UNIVERSITY_TYPE AS D_2_COUNT,
UNIVERSITY_NAME AS D_3_COUNT,
SUM(ISNULL(A_COUNT,0)) AS D_4_COUNT,
SUM(ISNULL(B_COUNT,0)) AS D_5_COUNT,
SUM(ISNULL(C_COUNT,0)) AS D_6_COUNT,
SUM(ISNULL(D_COUNT,0)) AS D_7_COUNT,
SUM(ISNULL(E_COUNT,0)) AS D_8_COUNT
,ACTIVE
FROM
(
	SELECT
	RM.YEAR, U.UNIVERSITY_ID, U.UNIVERSITY_KIND AS UKIND
	, CASE U.UNIVERSITY_TYPE WHEN 'Rel' THEN 'Reg' ELSE U.UNIVERSITY_TYPE END AS UTYPE
	, SL.DATA_NAME AS UNIVERSITY_KIND	
	, CASE SL1.DATA_NAME WHEN '宗教研修學院' THEN '一般大學' ELSE SL1.DATA_NAME END AS UNIVERSITY_TYPE
	, U.UNIVERSITY_NAME,
	CASE WHEN KIND = 'A' THEN SUM(RE12.COUNT) END AS A_COUNT,
	CASE WHEN KIND = 'B' THEN SUM(RE12.COUNT) END AS B_COUNT,
	CASE WHEN KIND = 'C' THEN SUM(RE12.COUNT) END AS C_COUNT,
	CASE WHEN KIND = 'D' THEN SUM(RE12.COUNT) END AS D_COUNT,
	CASE WHEN KIND = 'E' THEN SUM(RE12.COUNT) END AS E_COUNT
	,RE12.ACTIVE
	FROM SYS_RPT_RESEARCH12 RE12
	JOIN SYS_RPT_MST AS RM ON RM.RPT_MST_KEY = RE12.RPT_MST_KEY
	JOIN SYS_B_UNIVERSITY U ON RE12.UNIVERSITY_KEY = U.UNIVERSITY_KEY
	JOIN SSYS_COMBOBOX_LIST AS SL ON UPPER(U.UNIVERSITY_KIND) = SL.DATA_ID AND SL.DATA_TYPE = 'BUILD_TYPE'
	JOIN SSYS_COMBOBOX_LIST AS SL1 ON U.UNIVERSITY_TYPE = SL1.DATA_ID AND SL1.DATA_TYPE = 'UNIVERSITY_TYPE'
	WHERE U.ACTIVE = 'Y'
	GROUP BY
	RM.YEAR, U.UNIVERSITY_ID, U.UNIVERSITY_KIND, U.UNIVERSITY_TYPE, SL.DATA_NAME, SL1.DATA_NAME, U.UNIVERSITY_NAME, KIND,RE12.ACTIVE
)A
WHERE UTYPE NOT IN ('Air')
GROUP BY YEAR,UNIVERSITY_ID,UKIND,UTYPE,UNIVERSITY_KIND,UNIVERSITY_TYPE,UNIVERSITY_NAME,ACTIVE
ORDER BY UNIVERSITY_ID, YEAR");
            base.DetailSql = "";
            base.Formtype = Type;
            base.DataBind();
        }
        public override void BeginCreateSumResult(ref DataTable dt)
        {
            switch (Formtype)
            {
                case FormType.Sum:
                    dt = (from row in base.FilterDataTable.AsEnumerable()
                          group row by
                          new
                          {
                              YEAR = row.Field<int>("YEAR"),
                              SEMESTER = row.Field<int>("SEMESTER")

                          } into g
                          orderby g.Key.YEAR
                          select new
                          {
                              YEAR = g.Key.YEAR.ToString(),
                              SEMESTER = g.Key.SEMESTER.ToString(),
                              D_1_COUNT = string.Empty,
                              D_5_COUNT = g.Sum(x => double.Parse(x["D_5_COUNT"].ToString())),
                              D_6_COUNT = g.Sum(x => double.Parse(x["D_6_COUNT"].ToString())),
                              D_7_COUNT = g.Sum(x => double.Parse(x["D_7_COUNT"].ToString())),

                          }).AsDataTable();
                    break;
                case FormType.Detail:
                    dt = (from row in base.FilterDataTable.AsEnumerable()
                          group row by
                          new
                          {
                              YEAR = row.Field<int>("YEAR"),
                              SEMESTER = row.Field<int>("SEMESTER")

                          } into g
                          orderby g.Key.YEAR
                          select new
                          {
                              YEAR = g.Key.YEAR.ToString(),
                              SEMESTER = g.Key.SEMESTER.ToString(),
                              D_1_COUNT = string.Empty,
                              D_6_COUNT = g.Sum(x => double.Parse(x["D_6_COUNT"].ToString())),
                              D_7_COUNT = g.Sum(x => double.Parse(x["D_7_COUNT"].ToString())),
                              D_8_COUNT = g.Sum(x => double.Parse(x["D_8_COUNT"].ToString())),

                          }).AsDataTable();
                    break;
            }

            base.BeginCreateSumResult(ref dt);
        }
        public IQueryable<Table> PagerResult()
        {
            throw new NotImplementedException();
        }
    }

    public class Research14 : Statisticalform, FormField
    {
        public Research14(FormType Type)
            : base()
        {
            base.Table = "Research14";
            base.SumHeaderColumns = 7;
            base.DetailHeaderColumns = 14;
            base.SumSql = string.Format(@"SELECT 
RM.YEAR, U.UNIVERSITY_ID, U.UNIVERSITY_KIND AS UKIND
, CASE U.UNIVERSITY_TYPE WHEN 'Rel' THEN 'Reg' ELSE U.UNIVERSITY_TYPE END AS UTYPE
, PUBLISH_KIND AS FILTER1, EXAMINE AS FILTER2,
SL.DATA_NAME AS D_1_COUNT
, CASE SL1.DATA_NAME WHEN '宗教研修學院' THEN '一般大學' ELSE SL1.DATA_NAME END AS D_2_COUNT
, U.UNIVERSITY_NAME AS D_3_COUNT,
SL2.DATA_NAME AS D_4_COUNT,
SL3.DATA_NAME AS D_5_COUNT,
COUNT(THESIS_NAME) AS D_6_COUNT
,RE13.ACTIVE
FROM SYS_RPT_RESEARCH13 RE13
JOIN SYS_RPT_MST AS RM ON RM.RPT_MST_KEY = RE13.RPT_MST_KEY
JOIN SYS_B_UNIVERSITY U ON RE13.UNIVERSITY_KEY = U.UNIVERSITY_KEY
JOIN SSYS_COMBOBOX_LIST AS SL ON UPPER(U.UNIVERSITY_KIND) = SL.DATA_ID AND SL.DATA_TYPE = 'BUILD_TYPE'
JOIN SSYS_COMBOBOX_LIST AS SL1 ON U.UNIVERSITY_TYPE = SL1.DATA_ID AND SL1.DATA_TYPE = 'UNIVERSITY_TYPE'
JOIN SSYS_COMBOBOX_LIST AS SL2 ON RE13.PUBLISH_KIND = SL2.DATA_ID AND SL2.DATA_TYPE = 'RESEARCH13'
JOIN SSYS_COMBOBOX_LIST AS SL3 ON RE13.EXAMINE = SL3.DATA_ID AND SL3.DATA_TYPE = 'YN'
JOIN SYS_NATION AS SN ON dbo.Padleft(SN.NATION_ID,'0',3) = dbo.Padleft(RE13.PUBLISH_NATION,'0',3)
WHERE UNIVERSITY_TYPE NOT IN ('Air') AND U.ACTIVE = 'Y'
GROUP BY
RM.YEAR, U.UNIVERSITY_ID, U.UNIVERSITY_KIND, U.UNIVERSITY_TYPE, SL.DATA_NAME, SL1.DATA_NAME, U.UNIVERSITY_NAME, PUBLISH_KIND, EXAMINE, SL2.DATA_NAME, SL3.DATA_NAME
,RE13.ACTIVE
ORDER BY UNIVERSITY_ID, YEAR,FILTER1,FILTER2 DESC");
            base.DetailSql = string.Format(@"SELECT 
RM.YEAR, U.UNIVERSITY_ID, U.UNIVERSITY_KIND AS UKIND
, CASE U.UNIVERSITY_TYPE WHEN 'Rel' THEN 'Reg' ELSE U.UNIVERSITY_TYPE END AS UTYPE
, PUBLISH_KIND AS FILTER1, EXAMINE AS FILTER2, dbo.Padleft(PUBLISH_NATION,'0',3) AS NATION, SUBSTRING(RE13.DEPARTMENT_ID, 1, 4) AS CLASS_ID,
SL.DATA_NAME AS D_1_COUNT
, CASE SL1.DATA_NAME WHEN '宗教研修學院' THEN '一般大學' ELSE SL1.DATA_NAME END AS D_2_COUNT
, U.UNIVERSITY_NAME AS D_3_COUNT,
DEPARTMENT_ID,
DEPARTMENT_NAME AS D_4_COUNT,
THESIS_NAME AS D_5_COUNT,
PERIODICAL_NAME AS D_6_COUNT,
PUBLISH_COUNT AS D_7_COUNT,
PUBLISH_PERIOD AS D_8_COUNT,
PUBLISH_DATE AS D_9_COUNT,
SL2.DATA_NAME AS D_10_COUNT,
SN.NAME AS D_11_COUNT,
SL3.DATA_NAME AS D_12_COUNT,
RE13.ACTIVE
FROM SYS_RPT_RESEARCH13 RE13
JOIN SYS_RPT_MST AS RM ON RM.RPT_MST_KEY = RE13.RPT_MST_KEY
JOIN SYS_B_UNIVERSITY U ON RE13.UNIVERSITY_KEY = U.UNIVERSITY_KEY
JOIN SSYS_COMBOBOX_LIST AS SL ON UPPER(U.UNIVERSITY_KIND) = SL.DATA_ID AND SL.DATA_TYPE = 'BUILD_TYPE'
JOIN SSYS_COMBOBOX_LIST AS SL1 ON U.UNIVERSITY_TYPE = SL1.DATA_ID AND SL1.DATA_TYPE = 'UNIVERSITY_TYPE'
JOIN SSYS_COMBOBOX_LIST AS SL2 ON RE13.PUBLISH_KIND = SL2.DATA_ID AND SL2.DATA_TYPE = 'RESEARCH13'
JOIN SSYS_COMBOBOX_LIST AS SL3 ON RE13.EXAMINE = SL3.DATA_ID AND SL3.DATA_TYPE = 'YN'
JOIN SYS_NATION AS SN ON dbo.Padleft(SN.NATION_ID,'0',3) = dbo.Padleft(RE13.PUBLISH_NATION,'0',3)
WHERE UNIVERSITY_TYPE NOT IN ('Air') AND U.ACTIVE = 'Y'
ORDER BY UNIVERSITY_ID, YEAR,FILTER1, FILTER2 DESC,SN.NATION_ID");
            base.Formtype = Type;
            base.DataBind();
        }
        public override void BeginCreateSumResult(ref DataTable dt)
        {
            switch (Formtype)
            {
                case FormType.Sum:
                    dt = (from row in base.FilterDataTable.AsEnumerable()
                          group row by
                          new
                          {
                              YEAR = row.Field<int>("YEAR"),
                              SEMESTER = row.Field<int>("SEMESTER")

                          } into g
                          orderby g.Key.YEAR
                          select new
                          {
                              YEAR = g.Key.YEAR.ToString(),
                              SEMESTER = g.Key.SEMESTER.ToString(),
                              D_1_COUNT = string.Empty,
                              D_5_COUNT = g.Sum(x => double.Parse(x["D_5_COUNT"].ToString())),
                              D_6_COUNT = g.Sum(x => double.Parse(x["D_6_COUNT"].ToString())),
                              D_7_COUNT = g.Sum(x => double.Parse(x["D_7_COUNT"].ToString())),

                          }).AsDataTable();
                    break;
                case FormType.Detail:
                    dt = (from row in base.FilterDataTable.AsEnumerable()
                          group row by
                          new
                          {
                              YEAR = row.Field<int>("YEAR"),
                              SEMESTER = row.Field<int>("SEMESTER")

                          } into g
                          orderby g.Key.YEAR
                          select new
                          {
                              YEAR = g.Key.YEAR.ToString(),
                              SEMESTER = g.Key.SEMESTER.ToString(),
                              D_1_COUNT = string.Empty,
                              D_6_COUNT = g.Sum(x => double.Parse(x["D_6_COUNT"].ToString())),
                              D_7_COUNT = g.Sum(x => double.Parse(x["D_7_COUNT"].ToString())),
                              D_8_COUNT = g.Sum(x => double.Parse(x["D_8_COUNT"].ToString())),

                          }).AsDataTable();
                    break;
            }

            base.BeginCreateSumResult(ref dt);
        }
        public IQueryable<Table> PagerResult()
        {
            throw new NotImplementedException();
        }
    }

    public class Research15 : Statisticalform, FormField
    {
        public Research15(FormType Type)
            : base()
        {
            base.Table = "Research15";
            base.SumHeaderColumns = 8;
            base.DetailHeaderColumns = 13;
            base.SumSql = string.Format(@"SELECT
YEAR,UNIVERSITY_ID,UKIND
, CASE UTYPE WHEN 'Rel' THEN 'Reg' ELSE UTYPE END AS UTYPE
,NATION_ID AS NATION,IS_REVIEW AS FILTER1, ISLAND AS FILTER2
,UNIVERSITY_KIND AS D_1_COUNT
, CASE UNIVERSITY_TYPE WHEN '宗教研修學院' THEN '一般大學' ELSE UNIVERSITY_TYPE END AS D_2_COUNT
, UNIVERSITY_NAME AS D_3_COUNT
,ISLAND_NAME AS D_4_COUNT, NATION_NAME AS D_5_COUNT, IS_REVIEW_NAME AS D_6_COUNT
, SUM(COUNT) AS D_7_COUNT,ACTIVE
FROM SYS_RPT_RESEARCH_SEMINAR_STAT
GROUP BY
YEAR,UNIVERSITY_ID,UKIND,UTYPE,NATION_ID,IS_REVIEW, ISLAND
,UNIVERSITY_KIND,UNIVERSITY_TYPE, UNIVERSITY_NAME
,ISLAND_NAME, NATION_NAME, IS_REVIEW_NAME,ACTIVE
ORDER BY YEAR,UNIVERSITY_ID,NATION_ID, IS_REVIEW DESC");
            base.DetailSql = string.Format(@"SELECT 
RM.YEAR, U.UNIVERSITY_ID, U.UNIVERSITY_KIND AS UKIND
, CASE U.UNIVERSITY_TYPE WHEN 'Rel' THEN 'Reg' ELSE U.UNIVERSITY_TYPE END AS UTYPE
, dbo.Padleft(NATION_ID,'0',3) AS NATION, EXAMINE AS FILTER1,
CASE WHEN SN.STATE IN ('1','2','9') THEN '1' WHEN SN.STATE IN ('5','6','7') THEN '7' ELSE SN.STATE END AS FILTER2,
SL.DATA_NAME AS D_1_COUNT
, CASE SL1.DATA_NAME WHEN '宗教研修學院' THEN '一般大學' ELSE SL1.DATA_NAME END AS D_2_COUNT
, U.UNIVERSITY_NAME AS D_3_COUNT,
DEPARTMENT_ID,
DEPARTMENT_NAME AS D_4_COUNT,
THESIS_NAME AS D_5_COUNT,
DISCUSSION_NAME AS D_6_COUNT,
BEGIN_DATE AS D_7_COUNT,
END_DATE AS D_8_COUNT,
CASE WHEN SL3.DATA_NAME IN ('北美','中南美','南美') THEN '美洲' WHEN SL3.DATA_NAME IN ('亞西','亞太','亞洲') THEN '亞洲' ELSE SL3.DATA_NAME END AS D_9_COUNT,
SN.NAME AS D_10_COUNT,
SL2.DATA_NAME AS D_11_COUNT,
RE14.ACTIVE
FROM SYS_RPT_RESEARCH14 RE14
JOIN SYS_RPT_MST AS RM ON RM.RPT_MST_KEY = RE14.RPT_MST_KEY
JOIN SYS_B_UNIVERSITY U ON RE14.UNIVERSITY_KEY = U.UNIVERSITY_KEY
JOIN SSYS_COMBOBOX_LIST AS SL ON UPPER(U.UNIVERSITY_KIND) = SL.DATA_ID AND SL.DATA_TYPE = 'BUILD_TYPE'
JOIN SSYS_COMBOBOX_LIST AS SL1 ON U.UNIVERSITY_TYPE = SL1.DATA_ID AND SL1.DATA_TYPE = 'UNIVERSITY_TYPE'
JOIN SSYS_COMBOBOX_LIST AS SL2 ON RE14.EXAMINE = SL2.DATA_ID AND SL2.DATA_TYPE = 'YN'
JOIN SYS_NATION AS SN ON dbo.Padleft(SN.NATION_ID,'0',3) = dbo.Padleft(RE14.NATION,'0',3)
JOIN SSYS_COMBOBOX_LIST SL3 ON SN.STATE = SL3.DATA_ID AND SL3.DATA_TYPE = 'STATE'
WHERE UNIVERSITY_TYPE NOT IN ('Air') AND U.ACTIVE = 'Y'
ORDER BY UNIVERSITY_ID, YEAR,NATION_ID,FILTER1 DESC");
            base.Formtype = Type;
            base.DataBind();
        }
        public override void BeginCreateSumResult(ref DataTable dt)
        {
            switch (Formtype)
            {
                case FormType.Sum:
                    dt = (from row in base.FilterDataTable.AsEnumerable()
                          group row by
                          new
                          {
                              YEAR = row.Field<int>("YEAR"),
                              SEMESTER = row.Field<int>("SEMESTER")

                          } into g
                          orderby g.Key.YEAR
                          select new
                          {
                              YEAR = g.Key.YEAR.ToString(),
                              SEMESTER = g.Key.SEMESTER.ToString(),
                              D_1_COUNT = string.Empty,
                              D_5_COUNT = g.Sum(x => double.Parse(x["D_5_COUNT"].ToString())),
                              D_6_COUNT = g.Sum(x => double.Parse(x["D_6_COUNT"].ToString())),
                              D_7_COUNT = g.Sum(x => double.Parse(x["D_7_COUNT"].ToString())),

                          }).AsDataTable();
                    break;
                case FormType.Detail:
                    dt = (from row in base.FilterDataTable.AsEnumerable()
                          group row by
                          new
                          {
                              YEAR = row.Field<int>("YEAR"),
                              SEMESTER = row.Field<int>("SEMESTER")

                          } into g
                          orderby g.Key.YEAR
                          select new
                          {
                              YEAR = g.Key.YEAR.ToString(),
                              SEMESTER = g.Key.SEMESTER.ToString(),
                              D_1_COUNT = string.Empty,
                              D_6_COUNT = g.Sum(x => double.Parse(x["D_6_COUNT"].ToString())),
                              D_7_COUNT = g.Sum(x => double.Parse(x["D_7_COUNT"].ToString())),
                              D_8_COUNT = g.Sum(x => double.Parse(x["D_8_COUNT"].ToString())),

                          }).AsDataTable();
                    break;
            }

            base.BeginCreateSumResult(ref dt);
        }
        public IQueryable<Table> PagerResult()
        {
            throw new NotImplementedException();
        }
    }

    public class Research16 : Statisticalform, FormField
    {
        public Research16(FormType Type)
            : base()
        {
            base.Table = "Research16";
            base.SumHeaderColumns = 9;
            base.DetailHeaderColumns = 14;
            base.SumSql = string.Format(@"SELECT 
RM.YEAR, U.UNIVERSITY_ID, U.UNIVERSITY_KIND AS UKIND
, CASE U.UNIVERSITY_TYPE WHEN 'Rel' THEN 'Reg' ELSE U.UNIVERSITY_TYPE END AS UTYPE
, BOOK_KIND AS FILTER1, SL3.DATA_ID AS FILTER2, HAVE_ISBN AS FILTER3, IS_EXAMINE AS FILTER4,
SL.DATA_NAME AS D_1_COUNT
, CASE SL1.DATA_NAME WHEN '宗教研修學院' THEN '一般大學' ELSE SL1.DATA_NAME END AS D_2_COUNT
, U.UNIVERSITY_NAME AS D_3_COUNT,
SL2.DATA_NAME AS D_4_COUNT,
SL3.DATA_NAME AS D_5_COUNT,
SL5.DATA_NAME AS D_6_COUNT,
SL4.DATA_NAME AS D_7_COUNT,
COUNT(BOOK_NAME) AS D_8_COUNT,
RE15.ACTIVE
FROM SYS_RPT_RESEARCH15 RE15
JOIN SYS_RPT_MST AS RM ON RM.RPT_MST_KEY = RE15.RPT_MST_KEY
JOIN SYS_B_UNIVERSITY U ON RE15.UNIVERSITY_KEY = U.UNIVERSITY_KEY
JOIN SSYS_COMBOBOX_LIST AS SL ON UPPER(U.UNIVERSITY_KIND) = SL.DATA_ID AND SL.DATA_TYPE = 'BUILD_TYPE'
JOIN SSYS_COMBOBOX_LIST AS SL1 ON U.UNIVERSITY_TYPE = SL1.DATA_ID AND SL1.DATA_TYPE = 'UNIVERSITY_TYPE'
JOIN SSYS_COMBOBOX_LIST AS SL2 ON RE15.BOOK_KIND = SL2.DATA_ID AND SL2.DATA_TYPE = 'RESEARCH15'
JOIN SSYS_COMBOBOX_LIST AS SL3 ON RE15.LANGUAGE = SL3.DATA_ID AND SL3.DATA_TYPE = 'RESEARCH15'
JOIN SSYS_COMBOBOX_LIST AS SL4 ON RE15.IS_EXAMINE = SL4.DATA_ID AND SL4.DATA_TYPE = 'YN'
JOIN SSYS_COMBOBOX_LIST AS SL5 ON RE15.HAVE_ISBN = SL5.DATA_ID AND SL5.DATA_TYPE = 'YN'
WHERE UNIVERSITY_TYPE NOT IN ('Air') AND U.ACTIVE = 'Y'
GROUP BY
RM.YEAR, U.UNIVERSITY_ID, U.UNIVERSITY_KIND , U.UNIVERSITY_TYPE, BOOK_KIND, SL3.DATA_ID , HAVE_ISBN , IS_EXAMINE,
SL.DATA_NAME, SL1.DATA_NAME, U.UNIVERSITY_NAME,SL2.DATA_NAME,SL3.DATA_NAME,SL5.DATA_NAME,SL4.DATA_NAME,RE15.ACTIVE
ORDER BY UNIVERSITY_ID, YEAR,FILTER1,FILTER2,FILTER3 DESC,FILTER4 DESC");
            base.DetailSql = string.Format(@"SELECT 
RM.YEAR, U.UNIVERSITY_ID, U.UNIVERSITY_KIND AS UKIND
, CASE U.UNIVERSITY_TYPE WHEN 'Rel' THEN 'Reg' ELSE U.UNIVERSITY_TYPE END AS UTYPE
, SUBSTRING(RE15.DEPARTMENT_ID, 1, 4) AS CLASS_ID, BOOK_KIND AS FILTER1, SL3.DATA_ID AS FILTER2, HAVE_ISBN AS FILTER3, IS_EXAMINE AS FILTER4, IS_AUTHOR AS FILTER5,
SL.DATA_NAME AS D_1_COUNT
, CASE SL1.DATA_NAME WHEN '宗教研修學院' THEN '一般大學' ELSE SL1.DATA_NAME END AS D_2_COUNT
, U.UNIVERSITY_NAME AS D_3_COUNT,
DEPARTMENT_ID,
DEPARTMENT_NAME AS D_4_COUNT,
BOOK_NAME AS D_5_COUNT,
SL2.DATA_NAME AS D_6_COUNT,
SL3.DATA_NAME AS D_7_COUNT,
PUBLISH_DATE AS D_8_COUNT,
PRESS_NAME AS D_9_COUNT,
--HAVE_ISBN AS D_10_COUNT,
SL6.DATA_NAME AS D_10_COUNT,
SL5.DATA_NAME AS D_11_COUNT,
SL4.DATA_NAME AS D_12_COUNT
,RE15.ACTIVE
FROM SYS_RPT_RESEARCH15 RE15
JOIN SYS_RPT_MST AS RM ON RM.RPT_MST_KEY = RE15.RPT_MST_KEY
JOIN SYS_B_UNIVERSITY U ON RE15.UNIVERSITY_KEY = U.UNIVERSITY_KEY
JOIN SSYS_COMBOBOX_LIST AS SL ON UPPER(U.UNIVERSITY_KIND) = SL.DATA_ID AND SL.DATA_TYPE = 'BUILD_TYPE'
JOIN SSYS_COMBOBOX_LIST AS SL1 ON U.UNIVERSITY_TYPE = SL1.DATA_ID AND SL1.DATA_TYPE = 'UNIVERSITY_TYPE'
JOIN SSYS_COMBOBOX_LIST AS SL2 ON RE15.BOOK_KIND = SL2.DATA_ID AND SL2.DATA_TYPE = 'RESEARCH15'
JOIN SSYS_COMBOBOX_LIST AS SL3 ON RE15.LANGUAGE = SL3.DATA_ID AND SL3.DATA_TYPE = 'RESEARCH15'
JOIN SSYS_COMBOBOX_LIST AS SL4 ON RE15.IS_EXAMINE = SL4.DATA_ID AND SL4.DATA_TYPE = 'YN'
JOIN SSYS_COMBOBOX_LIST AS SL5 ON RE15.IS_AUTHOR = SL5.DATA_ID AND SL5.DATA_TYPE = 'YN'
JOIN SSYS_COMBOBOX_LIST AS SL6 ON RE15.HAVE_ISBN = SL6.DATA_ID AND SL6.DATA_TYPE = 'YN'
WHERE UNIVERSITY_TYPE NOT IN ('Air') AND U.ACTIVE = 'Y'
ORDER BY UNIVERSITY_ID, YEAR,FILTER1,FILTER2,FILTER3 DESC,FILTER4 DESC,FILTER5 DESC");
            base.Formtype = Type;
            base.DataBind();
        }
        public override void BeginCreateSumResult(ref DataTable dt)
        {
            switch (Formtype)
            {
                case FormType.Sum:
                    dt = (from row in base.FilterDataTable.AsEnumerable()
                          group row by
                          new
                          {
                              YEAR = row.Field<int>("YEAR"),
                              SEMESTER = row.Field<int>("SEMESTER")

                          } into g
                          orderby g.Key.YEAR
                          select new
                          {
                              YEAR = g.Key.YEAR.ToString(),
                              SEMESTER = g.Key.SEMESTER.ToString(),
                              D_1_COUNT = string.Empty,
                              D_5_COUNT = g.Sum(x => double.Parse(x["D_5_COUNT"].ToString())),
                              D_6_COUNT = g.Sum(x => double.Parse(x["D_6_COUNT"].ToString())),
                              D_7_COUNT = g.Sum(x => double.Parse(x["D_7_COUNT"].ToString())),

                          }).AsDataTable();
                    break;
                case FormType.Detail:
                    dt = (from row in base.FilterDataTable.AsEnumerable()
                          group row by
                          new
                          {
                              YEAR = row.Field<int>("YEAR"),
                              SEMESTER = row.Field<int>("SEMESTER")

                          } into g
                          orderby g.Key.YEAR
                          select new
                          {
                              YEAR = g.Key.YEAR.ToString(),
                              SEMESTER = g.Key.SEMESTER.ToString(),
                              D_1_COUNT = string.Empty,
                              D_6_COUNT = g.Sum(x => double.Parse(x["D_6_COUNT"].ToString())),
                              D_7_COUNT = g.Sum(x => double.Parse(x["D_7_COUNT"].ToString())),
                              D_8_COUNT = g.Sum(x => double.Parse(x["D_8_COUNT"].ToString())),

                          }).AsDataTable();
                    break;
            }

            base.BeginCreateSumResult(ref dt);
        }
        public IQueryable<Table> PagerResult()
        {
            throw new NotImplementedException();
        }
    }

    public class Research17_0 : Statisticalform, FormField
    {
        public Research17_0(FormType Type)
            : base()
        {
            base.Table = "Research17_0";
            base.SumHeaderColumns = 5;
            base.DetailHeaderColumns = 7;
            base.SumSql = string.Format(@"SELECT 
RM.YEAR, U.UNIVERSITY_ID, U.UNIVERSITY_KIND AS UKIND
, CASE U.UNIVERSITY_TYPE WHEN 'Rel' THEN 'Reg' ELSE U.UNIVERSITY_TYPE END AS UTYPE
--, dbo.Padleft(SN.NATION_ID,'0',3) AS NATION
,SL.DATA_NAME AS D_1_COUNT
, CASE SL1.DATA_NAME WHEN '宗教研修學院' THEN '一般大學' ELSE SL1.DATA_NAME END AS D_2_COUNT
, U.UNIVERSITY_NAME AS D_3_COUNT,
--SN.NAME AS D_4_COUNT,
COUNT(DISPLAY_NAME) AS D_5_COUNT,
RE16.ACTIVE
FROM SYS_RPT_RESEARCH16 RE16
JOIN SYS_RPT_MST AS RM ON RM.RPT_MST_KEY = RE16.RPT_MST_KEY
JOIN SYS_B_UNIVERSITY U ON RE16.UNIVERSITY_KEY = U.UNIVERSITY_KEY
JOIN SSYS_COMBOBOX_LIST AS SL ON UPPER(U.UNIVERSITY_KIND) = SL.DATA_ID AND SL.DATA_TYPE = 'BUILD_TYPE'
JOIN SSYS_COMBOBOX_LIST AS SL1 ON U.UNIVERSITY_TYPE = SL1.DATA_ID AND SL1.DATA_TYPE = 'UNIVERSITY_TYPE'
JOIN SYS_NATION AS SN ON dbo.Padleft(RE16.DISPLAY_NATION,'0',3) = dbo.Padleft(SN.NATION_ID,'0',3)
WHERE U.ACTIVE = 'Y' AND U.UNIVERSITY_TYPE NOT IN ('AIR')
GROUP BY
RM.YEAR, U.UNIVERSITY_ID, U.UNIVERSITY_KIND, U.UNIVERSITY_TYPE, SL.DATA_NAME, SL1.DATA_NAME, U.UNIVERSITY_NAME,RE16.ACTIVE
--,SN.NAME,SN.NATION_ID
ORDER BY UNIVERSITY_ID, YEAR--,SN.NATION_ID");
            base.DetailSql = string.Format(@"SELECT 
YEAR, UNIVERSITY_ID, UKIND, UTYPE,FILTER1,NATION
,D_1_COUNT,D_2_COUNT,D_3_COUNT,D_4_COUNT,D_5_COUNT
,COUNT(D_6_COUNT) AS D_6_COUNT
,ACTIVE
FROM
(
	SELECT 
	RM.YEAR, U.UNIVERSITY_ID, U.UNIVERSITY_KIND AS UKIND
	, CASE U.UNIVERSITY_TYPE WHEN 'Rel' THEN 'Reg' ELSE U.UNIVERSITY_TYPE END AS UTYPE
	,CASE WHEN SN.STATE IN ('1','2','9') THEN '1' WHEN SN.STATE IN ('5','6','7') THEN '7' ELSE SN.STATE END AS FILTER1
	, dbo.Padleft(NATION_ID,'0',3) AS NATION
	,SL.DATA_NAME AS D_1_COUNT	
	, CASE SL1.DATA_NAME WHEN '宗教研修學院' THEN '一般大學' ELSE SL1.DATA_NAME END AS D_2_COUNT
	, U.UNIVERSITY_NAME AS D_3_COUNT
	,CASE WHEN SL3.DATA_NAME IN ('北美','中南美','南美') THEN '美洲' WHEN SL3.DATA_NAME IN ('亞西','亞太','亞洲') THEN '亞洲' ELSE SL3.DATA_NAME END AS D_4_COUNT
	,SN.NAME AS D_5_COUNT
	,DISPLAY_NAME AS D_6_COUNT,
	RE16.ACTIVE
	FROM SYS_RPT_RESEARCH16 RE16
	JOIN SYS_RPT_MST AS RM ON RM.RPT_MST_KEY = RE16.RPT_MST_KEY
	JOIN SYS_B_UNIVERSITY U ON RE16.UNIVERSITY_KEY = U.UNIVERSITY_KEY
	JOIN SSYS_COMBOBOX_LIST AS SL ON UPPER(U.UNIVERSITY_KIND) = SL.DATA_ID AND SL.DATA_TYPE = 'BUILD_TYPE'
	JOIN SSYS_COMBOBOX_LIST AS SL1 ON U.UNIVERSITY_TYPE = SL1.DATA_ID AND SL1.DATA_TYPE = 'UNIVERSITY_TYPE'
	JOIN SYS_NATION AS SN ON dbo.Padleft(RE16.DISPLAY_NATION,'0',3) = dbo.Padleft(SN.NATION_ID,'0',3)
	JOIN SSYS_COMBOBOX_LIST SL3 ON SN.STATE = SL3.DATA_ID AND SL3.DATA_TYPE = 'STATE'
	WHERE U.UNIVERSITY_TYPE NOT IN ('Air') and U.ACTIVE = 'Y'
)A
GROUP BY
YEAR, UNIVERSITY_ID, UKIND, UTYPE,FILTER1,NATION,D_1_COUNT,D_2_COUNT,D_3_COUNT,D_4_COUNT,D_5_COUNT,ACTIVE
ORDER BY UNIVERSITY_ID, YEAR, NATION");
            base.Formtype = Type;
            base.DataBind();
        }
        public override void BeginCreateSumResult(ref DataTable dt)
        {
            switch (Formtype)
            {
                case FormType.Sum:
                    dt = (from row in base.FilterDataTable.AsEnumerable()
                          group row by
                          new
                          {
                              YEAR = row.Field<int>("YEAR"),
                              SEMESTER = row.Field<int>("SEMESTER")

                          } into g
                          orderby g.Key.YEAR
                          select new
                          {
                              YEAR = g.Key.YEAR.ToString(),
                              SEMESTER = g.Key.SEMESTER.ToString(),
                              D_1_COUNT = string.Empty,
                              D_5_COUNT = g.Sum(x => double.Parse(x["D_5_COUNT"].ToString())),
                              D_6_COUNT = g.Sum(x => double.Parse(x["D_6_COUNT"].ToString())),
                              D_7_COUNT = g.Sum(x => double.Parse(x["D_7_COUNT"].ToString())),

                          }).AsDataTable();
                    break;
                case FormType.Detail:
                    dt = (from row in base.FilterDataTable.AsEnumerable()
                          group row by
                          new
                          {
                              YEAR = row.Field<int>("YEAR"),
                              SEMESTER = row.Field<int>("SEMESTER")

                          } into g
                          orderby g.Key.YEAR
                          select new
                          {
                              YEAR = g.Key.YEAR.ToString(),
                              SEMESTER = g.Key.SEMESTER.ToString(),
                              D_1_COUNT = string.Empty,
                              D_6_COUNT = g.Sum(x => double.Parse(x["D_6_COUNT"].ToString())),
                              D_7_COUNT = g.Sum(x => double.Parse(x["D_7_COUNT"].ToString())),
                              D_8_COUNT = g.Sum(x => double.Parse(x["D_8_COUNT"].ToString())),

                          }).AsDataTable();
                    break;
            }

            base.BeginCreateSumResult(ref dt);
        }
        public IQueryable<Table> PagerResult()
        {
            throw new NotImplementedException();
        }
    }

    public class Research17 : Statisticalform, FormField
    {
        public Research17(FormType Type)
            : base()
        {
            base.Table = "Research17";
            base.SumHeaderColumns = 6;
            base.DetailHeaderColumns = 11;
            base.SumSql = string.Format(@"SELECT 
RM.YEAR, U.UNIVERSITY_ID, U.UNIVERSITY_KIND AS UKIND
, CASE U.UNIVERSITY_TYPE WHEN 'Rel' THEN 'Reg' ELSE U.UNIVERSITY_TYPE END AS UTYPE
, dbo.Padleft(SN.NATION_ID,'0',3) AS NATION,
SL.DATA_NAME AS D_1_COUNT
, CASE SL1.DATA_NAME WHEN '宗教研修學院' THEN '一般大學' ELSE SL1.DATA_NAME END AS D_2_COUNT
, U.UNIVERSITY_NAME AS D_3_COUNT,
SN.NAME AS D_4_COUNT,
COUNT(DISPLAY_NAME) AS D_5_COUNT,
RE16.ACTIVE
FROM SYS_RPT_RESEARCH16 RE16
JOIN SYS_RPT_MST AS RM ON RM.RPT_MST_KEY = RE16.RPT_MST_KEY
JOIN SYS_B_UNIVERSITY U ON RE16.UNIVERSITY_KEY = U.UNIVERSITY_KEY
JOIN SSYS_COMBOBOX_LIST AS SL ON UPPER(U.UNIVERSITY_KIND) = SL.DATA_ID AND SL.DATA_TYPE = 'BUILD_TYPE'
JOIN SSYS_COMBOBOX_LIST AS SL1 ON U.UNIVERSITY_TYPE = SL1.DATA_ID AND SL1.DATA_TYPE = 'UNIVERSITY_TYPE'
JOIN SYS_NATION AS SN ON dbo.Padleft(RE16.DISPLAY_NATION,'0',3) = dbo.Padleft(SN.NATION_ID,'0',3)
WHERE u.UNIVERSITY_TYPE not in ('air') and U.ACTIVE = 'Y'
GROUP BY
RM.YEAR, U.UNIVERSITY_ID, U.UNIVERSITY_KIND, U.UNIVERSITY_TYPE, SL.DATA_NAME, SL1.DATA_NAME, U.UNIVERSITY_NAME,RE16.ACTIVE,SN.NAME,SN.NATION_ID
ORDER BY UNIVERSITY_ID, YEAR,SN.NATION_ID");
            base.DetailSql = string.Format(@"SELECT 
RM.YEAR, U.UNIVERSITY_ID, U.UNIVERSITY_KIND AS UKIND
, CASE U.UNIVERSITY_TYPE WHEN 'Rel' THEN 'Reg' ELSE U.UNIVERSITY_TYPE END AS UTYPE
, SUBSTRING(RE16.DEPARTMENT_ID,1,4) AS CLASS_ID,dbo.Padleft(SN.NATION_ID,'0',3) AS NATION,
SL.DATA_NAME AS D_1_COUNT 
, CASE SL1.DATA_NAME WHEN '宗教研修學院' THEN '一般大學' ELSE SL1.DATA_NAME END AS D_2_COUNT
, U.UNIVERSITY_NAME AS D_3_COUNT,
DEPARTMENT_ID ,
DEPARTMENT_NAME AS D_4_COUNT,
DISPLAY_NAME AS D_5_COUNT,
DISPLAY_UNIT AS D_6_COUNT,
SN.NAME AS D_7_COUNT,
BEGIN_DATE AS D_8_COUNT,
END_DATE AS D_9_COUNT,
RE16.ACTIVE
FROM SYS_RPT_RESEARCH16 RE16
JOIN SYS_RPT_MST AS RM ON RM.RPT_MST_KEY = RE16.RPT_MST_KEY
JOIN SYS_B_UNIVERSITY U ON RE16.UNIVERSITY_KEY = U.UNIVERSITY_KEY
JOIN SSYS_COMBOBOX_LIST AS SL ON UPPER(U.UNIVERSITY_KIND) = SL.DATA_ID AND SL.DATA_TYPE = 'BUILD_TYPE'
JOIN SSYS_COMBOBOX_LIST AS SL1 ON U.UNIVERSITY_TYPE = SL1.DATA_ID AND SL1.DATA_TYPE = 'UNIVERSITY_TYPE'
JOIN SYS_NATION AS SN ON dbo.Padleft(RE16.DISPLAY_NATION,'0',3) = dbo.Padleft(SN.NATION_ID,'0',3)
WHERE U.UNIVERSITY_TYPE NOT IN ('AIR') AND U.ACTIVE = 'Y'
ORDER BY UNIVERSITY_ID, YEAR,SN.NATION_ID");
            base.Formtype = Type;
            base.DataBind();
        }
        public override void BeginCreateSumResult(ref DataTable dt)
        {
            switch (Formtype)
            {
                case FormType.Sum:
                    dt = (from row in base.FilterDataTable.AsEnumerable()
                          group row by
                          new
                          {
                              YEAR = row.Field<int>("YEAR"),
                              SEMESTER = row.Field<int>("SEMESTER")

                          } into g
                          orderby g.Key.YEAR
                          select new
                          {
                              YEAR = g.Key.YEAR.ToString(),
                              SEMESTER = g.Key.SEMESTER.ToString(),
                              D_1_COUNT = string.Empty,
                              D_5_COUNT = g.Sum(x => double.Parse(x["D_5_COUNT"].ToString())),
                              D_6_COUNT = g.Sum(x => double.Parse(x["D_6_COUNT"].ToString())),
                              D_7_COUNT = g.Sum(x => double.Parse(x["D_7_COUNT"].ToString())),

                          }).AsDataTable();
                    break;
                case FormType.Detail:
                    dt = (from row in base.FilterDataTable.AsEnumerable()
                          group row by
                          new
                          {
                              YEAR = row.Field<int>("YEAR"),
                              SEMESTER = row.Field<int>("SEMESTER")

                          } into g
                          orderby g.Key.YEAR
                          select new
                          {
                              YEAR = g.Key.YEAR.ToString(),
                              SEMESTER = g.Key.SEMESTER.ToString(),
                              D_1_COUNT = string.Empty,
                              D_6_COUNT = g.Sum(x => double.Parse(x["D_6_COUNT"].ToString())),
                              D_7_COUNT = g.Sum(x => double.Parse(x["D_7_COUNT"].ToString())),
                              D_8_COUNT = g.Sum(x => double.Parse(x["D_8_COUNT"].ToString())),

                          }).AsDataTable();
                    break;
            }

            base.BeginCreateSumResult(ref dt);
        }
        public IQueryable<Table> PagerResult()
        {
            throw new NotImplementedException();
        }
    }

    public class 大學校院推動創新育成及技術移轉 : Statisticalform, FormField
    {
        public 大學校院推動創新育成及技術移轉(FormType Type)
            : base()
        {
            base.Table = "大學校院推動創新育成及技術移轉";
            base.SumHeaderColumns = 19;
            base.DetailHeaderColumns = 21;
            base.SumSql = string.Format(@"select			
A1.YEAR, A1.UNIVERSITY_ID, A1.UKIND, A1.UTYPE,			
	A1.D_1_COUNT, 		
	A1.D_2_COUNT		
	, A1.D_3_COUNT		
	, A1.D_4_COUNT		
	, A1.D_5_COUNT		
	, A1.D_6_COUNT		
	, A1.D_7_COUNT		
	, A1.D_8_COUNT		
	, A1.D_9_COUNT		
	, A1.D_10_COUNT		
	, ISNULL(A2.D_11_COUNT, '-') AS D_15_COUNT		
	, A1.D_12_COUNT		
	, A1.D_13_COUNT		
	, A1.D_14_COUNT		
	, A1.ACTIVE		
from			
(			
	select		
	RM.YEAR, U.UNIVERSITY_ID, U.UNIVERSITY_KIND AS UKIND
	, CASE U.UNIVERSITY_TYPE WHEN 'Rel' THEN 'Reg' ELSE U.UNIVERSITY_TYPE END AS UTYPE
	, SL.DATA_NAME AS D_1_COUNT
	, CASE SL1.DATA_NAME WHEN '宗教研修學院' THEN '一般大學' ELSE SL1.DATA_NAME END AS D_2_COUNT
	, U.UNIVERSITY_NAME AS D_3_COUNT		
	, (SUM(A1)+SUM(A3)+SUM(B1)+SUM(B3)) AS D_4_COUNT, (SUM(A2)+SUM(B2)) AS D_5_COUNT		
	, SUM(C1) AS D_6_COUNT	, SUM(C2) AS D_7_COUNT	, SUM(D) AS D_8_COUNT
	, SUM(E1) AS D_9_COUNT	, SUM(E2) AS D_10_COUNT	
	, SUM(F3) AS D_12_COUNT, (SUM(F4)+SUM(F5)) AS D_13_COUNT		
	, SUM(F6) AS D_14_COUNT		
	,RE17.ACTIVE		
	from SYS_RPT_RESEARCH17 RE17		
	JOIN SYS_RPT_MST AS RM ON RM.RPT_MST_KEY = RE17.RPT_MST_KEY		
	JOIN SYS_B_UNIVERSITY U ON RE17.UNIVERSITY_KEY = U.UNIVERSITY_KEY		
	JOIN SSYS_COMBOBOX_LIST AS SL ON UPPER(U.UNIVERSITY_KIND) = SL.DATA_ID AND SL.DATA_TYPE = 'BUILD_TYPE'		
	JOIN SSYS_COMBOBOX_LIST AS SL1 ON U.UNIVERSITY_TYPE = SL1.DATA_ID AND SL1.DATA_TYPE = 'UNIVERSITY_TYPE'		
	where u.UNIVERSITY_TYPE not in ('air') AND U.ACTIVE = 'Y'		
	GROUP BY		
	RM.YEAR, U.UNIVERSITY_ID, U.UNIVERSITY_KIND, U.UNIVERSITY_TYPE,		
	SL.DATA_NAME,SL1.DATA_NAME,	U.UNIVERSITY_NAME,RE17.ACTIVE	
)A1			
FULL OUTER JOIN			
(			
	SELECT		
	RM.YEAR, U.UNIVERSITY_ID, U.UNIVERSITY_KIND AS UKIND
	, CASE U.UNIVERSITY_TYPE WHEN 'Rel' THEN 'Reg' ELSE U.UNIVERSITY_TYPE END AS UTYPE
	, SL.DATA_NAME AS D_1_COUNT 		
	, CASE SL1.DATA_NAME WHEN '宗教研修學院' THEN '一般大學' ELSE SL1.DATA_NAME END AS D_2_COUNT
	,U.UNIVERSITY_NAME AS D_3_COUNT,		
	SUM(NTD) AS D_11_COUNT		
	FROM SYS_RPT_RESEARCH18 RE18		
	JOIN SYS_RPT_MST AS RM ON RM.RPT_MST_KEY = RE18.RPT_MST_KEY		
	JOIN SYS_B_UNIVERSITY U ON RE18.UNIVERSITY_KEY = U.UNIVERSITY_KEY		
	JOIN SSYS_COMBOBOX_LIST AS SL ON UPPER(U.UNIVERSITY_KIND) = SL.DATA_ID AND SL.DATA_TYPE = 'BUILD_TYPE'		
	JOIN SSYS_COMBOBOX_LIST AS SL1 ON U.UNIVERSITY_TYPE = SL1.DATA_ID AND SL1.DATA_TYPE = 'UNIVERSITY_TYPE'		
	where u.UNIVERSITY_TYPE not in ('air') AND U.ACTIVE = 'Y'		
	GROUP BY		
	RM.YEAR, U.UNIVERSITY_ID, U.UNIVERSITY_KIND, U.UNIVERSITY_TYPE,		
	SL.DATA_NAME, SL1.DATA_NAME, U.UNIVERSITY_NAME		
)A2			
ON A1.YEAR = A2.YEAR AND A1.UNIVERSITY_ID = A2.UNIVERSITY_ID			
ORDER BY A1.UNIVERSITY_ID,A1.YEAR");
            base.DetailSql = string.Format(@"select
A1.YEAR, A1.UNIVERSITY_ID, A1.UKIND, A1.UTYPE,
	A1.D_1_COUNT, 
	A1.D_2_COUNT
	, A1.D_3_COUNT
	, A1.D_4_COUNT
	, A1.D_5_COUNT
	, A1.D_6_COUNT
	, A1.D_7_COUNT
	, A1.D_8_COUNT
	, A1.D_9_COUNT
	, A1.D_10_COUNT
	, A1.D_11_COUNT
	, A1.D_12_COUNT
	, A1.D_13_COUNT
	, A1.D_14_COUNT
	, ISNULL(A2.D_4_COUNT, '-') AS D_15_COUNT
	, ISNULL(A2.D_5_COUNT, '-') AS D_16_COUNT
	, A1.D_17_COUNT
	, A1.D_18_COUNT
	, A1.D_19_COUNT
	, A1.D_20_COUNT
	, A1.ACTIVE
from
(
	select
	RM.YEAR, U.UNIVERSITY_ID, U.UNIVERSITY_KIND AS UKIND
	, CASE U.UNIVERSITY_TYPE WHEN 'Rel' THEN 'Reg' ELSE U.UNIVERSITY_TYPE END AS UTYPE
	,SL.DATA_NAME AS D_1_COUNT	
	, CASE SL1.DATA_NAME WHEN '宗教研修學院' THEN '一般大學' ELSE SL1.DATA_NAME END AS D_2_COUNT
	, U.UNIVERSITY_NAME AS D_3_COUNT
	, SUM(A1) AS D_4_COUNT	, SUM(A2) AS D_5_COUNT	, SUM(A3) AS D_6_COUNT
	, SUM(B1) AS D_7_COUNT	, SUM(B2) AS D_8_COUNT	, SUM(B3) AS D_9_COUNT
	, SUM(C1) AS D_10_COUNT	, SUM(C2) AS D_11_COUNT	, SUM(D) AS D_12_COUNT
	, SUM(E1) AS D_13_COUNT	, SUM(E2) AS D_14_COUNT
	--, F1 AS D_15_COUNT 
	--, SUM(F2) AS D_16_COUNT	
	, SUM(F3) AS D_17_COUNT	, SUM(F4) AS D_18_COUNT
	, SUM(F5) AS D_19_COUNT	, SUM(F6) AS D_20_COUNT
	,RE17.ACTIVE
	from SYS_RPT_RESEARCH17 RE17
	JOIN SYS_RPT_MST AS RM ON RM.RPT_MST_KEY = RE17.RPT_MST_KEY
	JOIN SYS_B_UNIVERSITY U ON RE17.UNIVERSITY_KEY = U.UNIVERSITY_KEY
	JOIN SSYS_COMBOBOX_LIST AS SL ON UPPER(U.UNIVERSITY_KIND) = SL.DATA_ID AND SL.DATA_TYPE = 'BUILD_TYPE'
	JOIN SSYS_COMBOBOX_LIST AS SL1 ON U.UNIVERSITY_TYPE = SL1.DATA_ID AND SL1.DATA_TYPE = 'UNIVERSITY_TYPE'
	where u.UNIVERSITY_TYPE not in ('air') AND U.ACTIVE = 'Y'
	GROUP BY
	RM.YEAR, U.UNIVERSITY_ID, U.UNIVERSITY_KIND, U.UNIVERSITY_TYPE,
	SL.DATA_NAME, SL1.DATA_NAME, U.UNIVERSITY_NAME--, F1 
	,RE17.ACTIVE
	--ORDER BY YEAR,UNIVERSITY_ID
)A1
FULL OUTER JOIN
(
	SELECT
	RM.YEAR, U.UNIVERSITY_ID, U.UNIVERSITY_KIND AS UKIND	
	, CASE U.UNIVERSITY_TYPE WHEN 'Rel' THEN 'Reg' ELSE U.UNIVERSITY_TYPE END AS UTYPE
	,SL.DATA_NAME AS D_1_COUNT
	, CASE SL1.DATA_NAME WHEN '宗教研修學院' THEN '一般大學' ELSE SL1.DATA_NAME END AS D_2_COUNT
	, U.UNIVERSITY_NAME AS D_3_COUNT,
	NAME AS D_4_COUNT,
	SUM(NTD) AS D_5_COUNT
	FROM SYS_RPT_RESEARCH18 RE18
	JOIN SYS_RPT_MST AS RM ON RM.RPT_MST_KEY = RE18.RPT_MST_KEY
	JOIN SYS_B_UNIVERSITY U ON RE18.UNIVERSITY_KEY = U.UNIVERSITY_KEY
	JOIN SSYS_COMBOBOX_LIST AS SL ON UPPER(U.UNIVERSITY_KIND) = SL.DATA_ID AND SL.DATA_TYPE = 'BUILD_TYPE'
	JOIN SSYS_COMBOBOX_LIST AS SL1 ON U.UNIVERSITY_TYPE = SL1.DATA_ID AND SL1.DATA_TYPE = 'UNIVERSITY_TYPE'
	where u.UNIVERSITY_TYPE not in ('air') AND U.ACTIVE = 'Y'
	GROUP BY
	RM.YEAR, U.UNIVERSITY_ID, U.UNIVERSITY_KIND, U.UNIVERSITY_TYPE,
	SL.DATA_NAME, SL1.DATA_NAME, U.UNIVERSITY_NAME,NAME,RE18.ACTIVE
	--ORDER BY UNIVERSITY_ID,YEAR
)A2
ON A1.YEAR = A2.YEAR AND A1.UNIVERSITY_ID = A2.UNIVERSITY_ID
ORDER BY A1.UNIVERSITY_ID,A1.YEAR");
            base.Formtype = Type;
            base.DataBind();
        }
        public override void BeginCreateSumResult(ref DataTable dt)
        {
            switch (Formtype)
            {
                case FormType.Sum:
                    dt = (from row in base.FilterDataTable.AsEnumerable()
                          group row by
                          new
                          {
                              YEAR = row.Field<int>("YEAR"),
                              SEMESTER = row.Field<int>("SEMESTER")

                          } into g
                          orderby g.Key.YEAR
                          select new
                          {
                              YEAR = g.Key.YEAR.ToString(),
                              SEMESTER = g.Key.SEMESTER.ToString(),
                              D_1_COUNT = string.Empty,
                              D_5_COUNT = g.Sum(x => double.Parse(x["D_5_COUNT"].ToString())),
                              D_6_COUNT = g.Sum(x => double.Parse(x["D_6_COUNT"].ToString())),
                              D_7_COUNT = g.Sum(x => double.Parse(x["D_7_COUNT"].ToString())),

                          }).AsDataTable();
                    break;
                case FormType.Detail:
                    dt = (from row in base.FilterDataTable.AsEnumerable()
                          group row by
                          new
                          {
                              YEAR = row.Field<int>("YEAR"),
                              SEMESTER = row.Field<int>("SEMESTER")

                          } into g
                          orderby g.Key.YEAR
                          select new
                          {
                              YEAR = g.Key.YEAR.ToString(),
                              SEMESTER = g.Key.SEMESTER.ToString(),
                              D_1_COUNT = string.Empty,
                              D_6_COUNT = g.Sum(x => double.Parse(x["D_6_COUNT"].ToString())),
                              D_7_COUNT = g.Sum(x => double.Parse(x["D_7_COUNT"].ToString())),
                              D_8_COUNT = g.Sum(x => double.Parse(x["D_8_COUNT"].ToString())),

                          }).AsDataTable();
                    break;
            }

            base.BeginCreateSumResult(ref dt);
        }
        public IQueryable<Table> PagerResult()
        {
            throw new NotImplementedException();
        }
    }

    public class 學校師生創新創業 : Statisticalform, FormField
    {
        public 學校師生創新創業(FormType Type)
            : base()
        {
            base.Table = "學校師生創新創業";
            base.SumHeaderColumns = 23;
            base.DetailHeaderColumns = 23;
            base.SumSql = string.Format(@"SELECT
RM.YEAR, U.UNIVERSITY_ID, U.UNIVERSITY_KIND AS UKIND
, CASE U.UNIVERSITY_TYPE WHEN 'Rel' THEN 'Reg' ELSE U.UNIVERSITY_TYPE END AS UTYPE
, TYPE AS FILTER1, YN_RESEARCH AS FILTER2, YN_S_SUBSIDY AS FILTER3, YN_SUBSIDY AS FILTER4, YN_STUDY AS FILTER5, YN_CONTRACT AS FILTER6
,SL.DATA_NAME AS D_1_COUNT
, CASE SL1.DATA_NAME WHEN '宗教研修學院' THEN '一般大學' ELSE SL1.DATA_NAME END AS D_2_COUNT
, U.UNIVERSITY_NAME AS D_3_COUNT
,TYPE AS D_4_COUNT
,NAME AS D_5_COUNT
,UNICODE AS D_6_COUNT
,B_DATE AS D_7_COUNT
,SUM(T1_COUNT) AS D_8_COUNT
,SUM(T2_COUNT) AS D_9_COUNT
,SUM(T3_COUNT) AS D_10_COUNT
,SUM(S1_COUNT) AS D_11_COUNT
,SUM(S3_COUNT) AS D_12_COUNT
,SUM(S3) AS D_13_COUNT
,SL2.DATA_NAME AS D_14_COUNT
,SL3.DATA_NAME AS D_15_COUNT
,SL4.DATA_NAME AS D_16_COUNT
,SL5.DATA_NAME AS D_17_COUNT
,CASE WHEN UNIT_NAME = '' THEN '-' ELSE UNIT_NAME END AS D_18_COUNT
,CASE WHEN UNIT_B_DATE = '' THEN '-' ELSE UNIT_B_DATE + '~' + UNIT_E_DATE END AS D_19_COUNT
,SL6.DATA_NAME AS D_20_COUNT
,SUM(YN_NTD) AS D_21_COUNT 
,SUM(YN_STOCK) AS D_22_COUNT
,RE19.ACTIVE
from SYS_RPT_RESEARCH19 RE19
JOIN SYS_RPT_MST AS RM ON RM.RPT_MST_KEY = RE19.RPT_MST_KEY
JOIN SYS_B_UNIVERSITY U ON RE19.UNIVERSITY_KEY = U.UNIVERSITY_KEY
JOIN SSYS_COMBOBOX_LIST AS SL ON UPPER(U.UNIVERSITY_KIND) = SL.DATA_ID AND SL.DATA_TYPE = 'BUILD_TYPE'
JOIN SSYS_COMBOBOX_LIST AS SL1 ON U.UNIVERSITY_TYPE = SL1.DATA_ID AND SL1.DATA_TYPE = 'UNIVERSITY_TYPE'
JOIN SSYS_COMBOBOX_LIST AS SL2 ON YN_RESEARCH = SL2.DATA_ID AND SL2.DATA_TYPE = 'YN'
JOIN SSYS_COMBOBOX_LIST AS SL3 ON YN_S_SUBSIDY = SL3.DATA_ID AND SL3.DATA_TYPE = 'YN'
JOIN SSYS_COMBOBOX_LIST AS SL4 ON YN_SUBSIDY = SL4.DATA_ID AND SL4.DATA_TYPE = 'YN'
JOIN SSYS_COMBOBOX_LIST AS SL5 ON YN_STUDY = SL5.DATA_ID AND SL5.DATA_TYPE = 'YN'
JOIN SSYS_COMBOBOX_LIST AS SL6 ON YN_CONTRACT = SL6.DATA_ID AND SL6.DATA_TYPE = 'YN'
where u.UNIVERSITY_TYPE not in ('air') AND U.ACTIVE = 'Y'
GROUP BY
RM.YEAR, U.UNIVERSITY_ID, U.UNIVERSITY_KIND, U.UNIVERSITY_TYPE, SL.DATA_NAME
, YN_RESEARCH, YN_S_SUBSIDY, YN_SUBSIDY, YN_STUDY, YN_CONTRACT
,SL1.DATA_NAME, U.UNIVERSITY_NAME,TYPE ,NAME ,UNICODE ,B_DATE,SL2.DATA_NAME
,SL3.DATA_NAME,SL4.DATA_NAME,SL5.DATA_NAME,UNIT_NAME
,UNIT_B_DATE,UNIT_E_DATE,SL6.DATA_NAME,RE19.ACTIVE
ORDER BY UNIVERSITY_ID,YEAR,TYPE, YN_RESEARCH, YN_S_SUBSIDY, YN_SUBSIDY, YN_STUDY, YN_CONTRACT");
            base.DetailSql = string.Format(@"");
            base.Formtype = Type;
            base.DataBind();
        }
        public override void BeginCreateSumResult(ref DataTable dt)
        {
            switch (Formtype)
            {
                case FormType.Sum:
                    dt = (from row in base.FilterDataTable.AsEnumerable()
                          group row by
                          new
                          {
                              YEAR = row.Field<int>("YEAR"),
                              SEMESTER = row.Field<int>("SEMESTER")

                          } into g
                          orderby g.Key.YEAR
                          select new
                          {
                              YEAR = g.Key.YEAR.ToString(),
                              SEMESTER = g.Key.SEMESTER.ToString(),
                              D_1_COUNT = string.Empty,
                              D_5_COUNT = g.Sum(x => double.Parse(x["D_5_COUNT"].ToString())),
                              D_6_COUNT = g.Sum(x => double.Parse(x["D_6_COUNT"].ToString())),
                              D_7_COUNT = g.Sum(x => double.Parse(x["D_7_COUNT"].ToString())),

                          }).AsDataTable();
                    break;
                case FormType.Detail:
                    dt = (from row in base.FilterDataTable.AsEnumerable()
                          group row by
                          new
                          {
                              YEAR = row.Field<int>("YEAR"),
                              SEMESTER = row.Field<int>("SEMESTER")

                          } into g
                          orderby g.Key.YEAR
                          select new
                          {
                              YEAR = g.Key.YEAR.ToString(),
                              SEMESTER = g.Key.SEMESTER.ToString(),
                              D_1_COUNT = string.Empty,
                              D_6_COUNT = g.Sum(x => double.Parse(x["D_6_COUNT"].ToString())),
                              D_7_COUNT = g.Sum(x => double.Parse(x["D_7_COUNT"].ToString())),
                              D_8_COUNT = g.Sum(x => double.Parse(x["D_8_COUNT"].ToString())),

                          }).AsDataTable();
                    break;
            }

            base.BeginCreateSumResult(ref dt);
        }
        public IQueryable<Table> PagerResult()
        {
            throw new NotImplementedException();
        }
    }

    public class 學校衍生企業明細表 : Statisticalform, FormField
    {
        public 學校衍生企業明細表(FormType Type)
            : base()
        {
            base.Table = "學校衍生企業明細表";
            base.SumHeaderColumns = 20;
            base.DetailHeaderColumns = 20;
            //base.SumSql = string.Format(@"SELECT * FROM SYS_RPT_R20_SUM_VIEW WHERE UTYPE NOT IN ('AIR')");
            base.SumSql = string.Format(@"select
RM.YEAR
,U.UNIVERSITY_ID, U.UNIVERSITY_KIND AS UKIND, CASE U.UNIVERSITY_TYPE WHEN 'Rel' THEN 'Reg' ELSE U.UNIVERSITY_TYPE END AS UTYPE
, SL.DATA_NAME AS D_1_COUNT
, CASE SL1.DATA_NAME WHEN '宗教研修學院' THEN '一般大學' ELSE SL1.DATA_NAME END AS D_2_COUNT
, U.UNIVERSITY_NAME AS D_3_COUNT
,NAME AS D_4_COUNT,UNICODE AS D_5_COUNT,B_DATE AS D_6_COUNT
,SUM(T1_COUNT) AS D_7_COUNT,SUM(T2_COUNT) AS D_8_COUNT,SUM(T3_COUNT) AS D_9_COUNT
,SUM(S1_COUNT) AS D_10_COUNT,SUM(S3_COUNT) AS D_11_COUNT,SUM(S3) AS D_12_COUNT,SUM(OTHER_COUNT) AS D_13_COUNT
,SUM(A1) AS D_14_COUNT,SUM(A2) AS D_15_COUNT,SUM(A3) AS D_16_COUNT,SUM(A4) AS D_17_COUNT,SUM(A5) AS D_18_COUNT
,CASE WHEN UNIT_B_DATE = '' THEN '否' ELSE UNIT_B_DATE + ' - ' + UNIT_E_DATE END AS D_19_COUNT
,RE20.ACTIVE
from SYS_RPT_RESEARCH20 RE20
INNER JOIN dbo.SYS_RPT_MST AS RM ON RM.RPT_MST_KEY = RE20.RPT_MST_KEY 
INNER JOIN dbo.SYS_B_UNIVERSITY AS U ON RE20.UNIVERSITY_KEY = U.UNIVERSITY_KEY 
INNER JOIN dbo.SSYS_COMBOBOX_LIST AS SL ON UPPER(U.UNIVERSITY_KIND) = SL.DATA_ID AND SL.DATA_TYPE = 'BUILD_TYPE' 
INNER JOIN dbo.SSYS_COMBOBOX_LIST AS SL1 ON U.UNIVERSITY_TYPE = SL1.DATA_ID AND SL1.DATA_TYPE = 'UNIVERSITY_TYPE'
where u.ACTIVE = 'Y' and YEAR not in ('100','101','102')
GROUP BY
RM.YEAR,U.UNIVERSITY_ID, U.UNIVERSITY_KIND, U.UNIVERSITY_TYPE
, SL.DATA_NAME, SL1.DATA_NAME, U.UNIVERSITY_NAME
,NAME,UNICODE,B_DATE,UNIT_B_DATE,UNIT_E_DATE,RE20.ACTIVE
ORDER BY YEAR,UNIVERSITY_ID,D_5_COUNT");
            base.DetailSql = string.Format(@"select
RM.YEAR
,U.UNIVERSITY_ID, U.UNIVERSITY_KIND AS UKIND, CASE U.UNIVERSITY_TYPE WHEN 'Rel' THEN 'Reg' ELSE U.UNIVERSITY_TYPE END AS UTYPE
, SL.DATA_NAME AS D_1_COUNT
, CASE SL1.DATA_NAME WHEN '宗教研修學院' THEN '一般大學' ELSE SL1.DATA_NAME END AS D_2_COUNT
, U.UNIVERSITY_NAME AS D_3_COUNT
,NAME AS D_4_COUNT,UNICODE AS D_5_COUNT,B_DATE AS D_6_COUNT
,SUM(T1_COUNT) AS D_7_COUNT,SUM(T2_COUNT) AS D_8_COUNT,SUM(T3_COUNT) AS D_9_COUNT
,SUM(S1_COUNT) AS D_10_COUNT,SUM(S3_COUNT) AS D_11_COUNT,SUM(S3) AS D_12_COUNT,SUM(OTHER_COUNT) AS D_13_COUNT
,SUM(A1) AS D_14_COUNT,SUM(A2) AS D_15_COUNT,SUM(A3) AS D_16_COUNT,SUM(A4) AS D_17_COUNT,SUM(A5) AS D_18_COUNT
,CASE WHEN UNIT_B_DATE = '' THEN '否' ELSE UNIT_B_DATE + ' - ' + UNIT_E_DATE END AS D_19_COUNT
from SYS_RPT_RESEARCH20 RE20
INNER JOIN dbo.SYS_RPT_MST AS RM ON RM.RPT_MST_KEY = RE20.RPT_MST_KEY 
INNER JOIN dbo.SYS_B_UNIVERSITY AS U ON RE20.UNIVERSITY_KEY = U.UNIVERSITY_KEY 
INNER JOIN dbo.SSYS_COMBOBOX_LIST AS SL ON UPPER(U.UNIVERSITY_KIND) = SL.DATA_ID AND SL.DATA_TYPE = 'BUILD_TYPE' 
INNER JOIN dbo.SSYS_COMBOBOX_LIST AS SL1 ON U.UNIVERSITY_TYPE = SL1.DATA_ID AND SL1.DATA_TYPE = 'UNIVERSITY_TYPE'
where u.ACTIVE = 'Y'
GROUP BY
RM.YEAR,U.UNIVERSITY_ID, U.UNIVERSITY_KIND, U.UNIVERSITY_TYPE
, SL.DATA_NAME, SL1.DATA_NAME, U.UNIVERSITY_NAME
,NAME,UNICODE,B_DATE,UNIT_B_DATE,UNIT_E_DATE
ORDER BY YEAR,UNIVERSITY_ID,D_5_COUNT");
            base.Formtype = Type;
            base.DataBind();
        }
        public override void BeginCreateSumResult(ref DataTable dt)
        {
            switch (Formtype)
            {
                case FormType.Sum:
                    dt = (from row in base.FilterDataTable.AsEnumerable()
                          group row by
                          new
                          {
                              YEAR = row.Field<int>("YEAR"),
                              SEMESTER = row.Field<int>("SEMESTER")

                          } into g
                          orderby g.Key.YEAR
                          select new
                          {
                              YEAR = g.Key.YEAR.ToString(),
                              D_1_COUNT = string.Empty,
                              D_7_COUNT = g.Sum(x => double.Parse(x["D_7_COUNT"].ToString())),
                              D_8_COUNT = g.Sum(x => double.Parse(x["D_8_COUNT"].ToString())),
                              D_9_COUNT = g.Sum(x => double.Parse(x["D_9_COUNT"].ToString())),

                          }).AsDataTable();
                    break;
                case FormType.Detail:
                    dt = (from row in base.FilterDataTable.AsEnumerable()
                          group row by
                          new
                          {
                              YEAR = row.Field<int>("YEAR"),
                              SEMESTER = row.Field<int>("SEMESTER")

                          } into g
                          orderby g.Key.YEAR
                          select new
                          {
                              YEAR = g.Key.YEAR.ToString(),
                              D_1_COUNT = string.Empty,
                              D_7_COUNT = g.Sum(x => double.Parse(x["D_7_COUNT"].ToString())),
                              D_8_COUNT = g.Sum(x => double.Parse(x["D_8_COUNT"].ToString())),
                              D_9_COUNT = g.Sum(x => double.Parse(x["D_9_COUNT"].ToString())),

                          }).AsDataTable();
                    break;
            }

            base.BeginCreateSumResult(ref dt);
        }
        public IQueryable<Table> PagerResult()
        {
            throw new NotImplementedException();
        }
    }
    #endregion
    #region 校務類
    public class School1 : Statisticalform, FormField
    {
        public School1(FormType Type)
            : base()
        {
            base.Table = "School1";
            base.SumHeaderColumns = 12;
            base.DetailHeaderColumns = 17;
            base.SumSql = string.Format(@"SELECT
RM.YEAR, U.UNIVERSITY_ID, U.UNIVERSITY_KIND AS UKIND
, CASE U.UNIVERSITY_TYPE WHEN 'Rel' THEN 'Reg' ELSE U.UNIVERSITY_TYPE END AS UTYPE
, SL2.DATA_ID AS FILTER1, S1.UNIVERSITY_AREA AS FILTER2, 
SL.DATA_NAME AS D_1_COUNT
, CASE SL1.DATA_NAME WHEN '宗教研修學院' THEN '一般大學' ELSE SL1.DATA_NAME END AS D_2_COUNT
, U.UNIVERSITY_NAME AS D_3_COUNT,
SL2.DATA_NAME AS D_4_COUNT, 
S1.UNIVERSITY_AREA AS D_5_COUNT, 
SUM(ISNULL(S1.AREA_TYPE_A,0)) AS D_6_COUNT,
SUM(ISNULL(S1.AREA_TYPE_B,0)) AS D_7_COUNT,
SUM(ISNULL(S1.AREA_TYPE_C,0)) AS D_8_COUNT,
SUM(ISNULL(S1.AREA_TYPE_D,0)) AS D_9_COUNT,
SUM(ISNULL(S1.AREA_TYPE_E,0)) AS D_10_COUNT
,S1.ACTIVE
FROM SYS_RPT_SCHOOL1 AS S1 
JOIN SYS_RPT_MST AS RM ON RM.RPT_MST_KEY = S1.RPT_MST_KEY
JOIN SYS_B_UNIVERSITY U ON S1.UNIVERSITY_KEY = U.UNIVERSITY_KEY
JOIN SSYS_COMBOBOX_LIST AS SL ON UPPER(U.UNIVERSITY_KIND) = SL.DATA_ID AND SL.DATA_TYPE = 'BUILD_TYPE'
JOIN SSYS_COMBOBOX_LIST AS SL1 ON U.UNIVERSITY_TYPE = SL1.DATA_ID AND SL1.DATA_TYPE = 'UNIVERSITY_TYPE'
JOIN SSYS_COMBOBOX_LIST AS SL2 ON S1.ARCHITECTRUE_SITE = SL2.DATA_ID AND SL2.DATA_TYPE = 'CITY'
WHERE U.UNIVERSITY_TYPE NOT IN ('Air','Mil') AND U.ACTIVE = 'Y'
GROUP BY
RM.YEAR, U.UNIVERSITY_ID, U.UNIVERSITY_KIND, U.UNIVERSITY_TYPE, SL.DATA_NAME, SL1.DATA_NAME, U.UNIVERSITY_NAME,
S1.ARCHITECTRUE_SITE, S1.UNIVERSITY_AREA, SL2.DATA_ID, SL2.DATA_NAME,S1.ACTIVE
ORDER BY UNIVERSITY_ID, YEAR");
            base.DetailSql = string.Format(@"SELECT
RM.YEAR, U.UNIVERSITY_ID, U.UNIVERSITY_KIND AS UKIND
, CASE U.UNIVERSITY_TYPE WHEN 'Rel' THEN 'Reg' ELSE U.UNIVERSITY_TYPE END AS UTYPE
, SL2.DATA_ID AS FILTER1, S1.UNIVERSITY_AREA AS FILTER2, S1.ARCHITECTRUE_KIND AS FILTER3, ISNULL(S1.RENT_STATUS,'') AS FILTER4, ISNULL(S1.ARCHITECTRUE_TYPE,'') AS FILTER5
,SL.DATA_NAME AS D_1_COUNT
, CASE SL1.DATA_NAME WHEN '宗教研修學院' THEN '一般大學' ELSE SL1.DATA_NAME END AS D_2_COUNT
, U.UNIVERSITY_NAME AS D_3_COUNT,
SL2.DATA_NAME AS D_4_COUNT, 
S1.UNIVERSITY_AREA AS D_5_COUNT, 
S1.ARCHITECTRUE_KIND AS D_6_COUNT, 
ISNULL(SL3.DATA_NAME,'該期未蒐集') AS D_15_COUNT,
ISNULL(SL4.DATA_NAME,'該期未蒐集') AS D_16_COUNT,
--STUFF ((SELECT ', ' + SL.DATA_NAME
-- FROM SYS_RPT_SCHOOL1_DET S
-- LEFT JOIN SSYS_COMBOBOX_LIST SL ON S.ARCHITECTRUE_CERT=SL.DATA_ID AND SL.DATA_TYPE='ARCHITECTRUE_CERT' 
--WHERE S.RPT_KEY = S1.RPT_KEY FOR XML PATH('')),1,1,'')  AS D_7_COUNT, 
--S1.ARCHITECTRUE_NAME AS D_8_COUNT,
--SUM(ISNULL(S1.AREA_TYPE_A,0)) AS D_9_COUNT,
SUM(ISNULL(S1.AREA_TYPE_B,0)) AS D_10_COUNT,
SUM(ISNULL(S1.AREA_TYPE_C,0)) AS D_11_COUNT,
SUM(ISNULL(S1.AREA_TYPE_D,0)) AS D_12_COUNT,
SUM(ISNULL(S1.AREA_TYPE_E,0)) AS D_13_COUNT
--,S1.COMMENT AS D_14_COUNT
--,ISNULL(SD.CERTIFICATE_NUMBER,'-') AS D_15_COUNT
,S1.ACTIVE
FROM SYS_RPT_SCHOOL1 AS S1 
LEFT JOIN SYS_RPT_SCHOOL1_DET SD ON S1.RPT_KEY=SD.RPT_KEY AND SD.ARCHITECTRUE_CERT='A'
JOIN SYS_RPT_MST AS RM ON RM.RPT_MST_KEY = S1.RPT_MST_KEY
JOIN SYS_B_UNIVERSITY U ON S1.UNIVERSITY_KEY = U.UNIVERSITY_KEY
JOIN SSYS_COMBOBOX_LIST AS SL ON UPPER(U.UNIVERSITY_KIND) = SL.DATA_ID AND SL.DATA_TYPE = 'BUILD_TYPE'
JOIN SSYS_COMBOBOX_LIST AS SL1 ON U.UNIVERSITY_TYPE = SL1.DATA_ID AND SL1.DATA_TYPE = 'UNIVERSITY_TYPE'
JOIN SSYS_COMBOBOX_LIST AS SL2 ON S1.ARCHITECTRUE_SITE = SL2.DATA_ID AND SL2.DATA_TYPE = 'CITY'
LEFT JOIN SSYS_COMBOBOX_LIST AS SL3 ON S1.RENT_STATUS = SL3.DATA_ID AND SL3.DATA_TYPE = 'RENT_STATUS'
LEFT JOIN SSYS_COMBOBOX_LIST AS SL4 ON S1.ARCHITECTRUE_TYPE = SL4.DATA_ID AND SL4.DATA_TYPE = 'ARCHITECTRUE_TYPE'
WHERE U.UNIVERSITY_TYPE NOT IN ('Air','Mil') AND U.ACTIVE = 'Y'
GROUP BY
RM.YEAR, U.UNIVERSITY_ID, U.UNIVERSITY_KIND, U.UNIVERSITY_TYPE, SL.DATA_NAME, SL1.DATA_NAME, U.UNIVERSITY_NAME,
S1.ARCHITECTRUE_SITE, S1.UNIVERSITY_AREA, S1.ARCHITECTRUE_KIND--, S1.ARCHITECTRUE_NAME, S1.COMMENT,SD.CERTIFICATE_NUMBER,S1.RPT_KEY,
, SL2.DATA_NAME,SL2.DATA_ID
,S1.ACTIVE,RENT_STATUS,ARCHITECTRUE_TYPE,SL3.DATA_NAME,SL4.DATA_NAME
ORDER BY UNIVERSITY_ID, YEAR
, SL2.DATA_ID, S1.UNIVERSITY_AREA desc, S1.ARCHITECTRUE_KIND, S1.RENT_STATUS, S1.ARCHITECTRUE_TYPE");            
            base.Formtype = Type;
            base.DataBind();
        }
        public override void BeginCreateSumResult(ref DataTable dt)
        {
            switch (Formtype)
            {
                case FormType.Sum:
                    dt = (from row in base.FilterDataTable.AsEnumerable()
                          group row by
                          new
                          {
                              YEAR = row.Field<int>("YEAR"),
                              SEMESTER = row.Field<int>("SEMESTER")

                          } into g
                          orderby g.Key.YEAR
                          select new
                          {
                              YEAR = g.Key.YEAR.ToString(),
                              SEMESTER = g.Key.SEMESTER.ToString(),
                              D_1_COUNT = string.Empty,
                              D_5_COUNT = g.Sum(x => double.Parse(x["D_5_COUNT"].ToString())),
                              D_6_COUNT = g.Sum(x => double.Parse(x["D_6_COUNT"].ToString())),
                              D_7_COUNT = g.Sum(x => double.Parse(x["D_7_COUNT"].ToString())),

                          }).AsDataTable();
                    break;
                case FormType.Detail:
                    dt = (from row in base.FilterDataTable.AsEnumerable()
                          group row by
                          new
                          {
                              YEAR = row.Field<int>("YEAR"),
                              SEMESTER = row.Field<int>("SEMESTER")

                          } into g
                          orderby g.Key.YEAR
                          select new
                          {
                              YEAR = g.Key.YEAR.ToString(),
                              SEMESTER = g.Key.SEMESTER.ToString(),
                              D_1_COUNT = string.Empty,
                              D_6_COUNT = g.Sum(x => double.Parse(x["D_6_COUNT"].ToString())),
                              D_7_COUNT = g.Sum(x => double.Parse(x["D_7_COUNT"].ToString())),
                              D_8_COUNT = g.Sum(x => double.Parse(x["D_8_COUNT"].ToString())),

                          }).AsDataTable();
                    break;
            }

            base.BeginCreateSumResult(ref dt);
        }
        public IQueryable<Table> PagerResult()
        {
            throw new NotImplementedException();
        }
    }

    public class School2 : Statisticalform, FormField
    {
        public School2(FormType Type)
            : base()
        {
            base.Table = "School2";
            base.SumHeaderColumns = 17;
            base.DetailHeaderColumns = 10;
            base.SumSql = string.Format(@"SELECT
YEAR, UNIVERSITY_ID, UKIND, UTYPE, COUNTY AS FILTER1,
UNIVERSITY_KIND AS D_1_COUNT, 
UNIVERSITY_TYPE AS D_2_COUNT, 
UNIVERSITY_NAME AS D_3_COUNT, 
DATA_NAME AS D_4_COUNT,
SUM(ISNULL(A_AREA,0)) AS D_5_COUNT,
SUM(ISNULL(B_AREA,0)) AS D_6_COUNT,
SUM(ISNULL(C_AREA,0)) AS D_7_COUNT,
SUM(ISNULL(D_AREA,0)) AS D_8_COUNT,
SUM(ISNULL(E_AREA,0)) AS D_9_COUNT,
SUM(ISNULL(F_AREA,0)) AS D_10_COUNT,
SUM(ISNULL(G_AREA,0)) AS D_11_COUNT,
SUM(ISNULL(H_AREA,0)) AS D_12_COUNT,
SUM(ISNULL(F_AREA,0)+ISNULL(G_AREA,0)+ISNULL(H_AREA,0)) AS D_13_COUNT,
SUM(ISNULL(I_AREA,0)) AS D_14_COUNT,
SUM(ISNULL(J_AREA,0)) AS D_15_COUNT,
SUM(ISNULL(L_AREA,0)) AS D_16_COUNT,
ACTIVE
FROM
(
	SELECT
	RM.YEAR, U.UNIVERSITY_ID, U.UNIVERSITY_KIND AS UKIND	
	, CASE U.UNIVERSITY_TYPE WHEN 'Rel' THEN 'Reg' ELSE U.UNIVERSITY_TYPE END AS UTYPE
	, SL.DATA_NAME AS UNIVERSITY_KIND	
	, CASE SL1.DATA_NAME WHEN '宗教研修學院' THEN '一般大學' ELSE SL1.DATA_NAME END AS UNIVERSITY_TYPE
	, U.UNIVERSITY_NAME
	, SL2.DATA_NAME
	, S2.COUNTY
	,CASE WHEN S2.ARCHITECTRUE_TYPE = 'A' THEN SUM(S2.AREA) END AS A_AREA,
	CASE WHEN S2.ARCHITECTRUE_TYPE = 'B' THEN SUM(S2.AREA) END AS B_AREA,
	CASE WHEN S2.ARCHITECTRUE_TYPE = 'C' THEN SUM(S2.AREA) END AS C_AREA,
	CASE WHEN S2.ARCHITECTRUE_TYPE = 'D' THEN SUM(S2.AREA) END AS D_AREA,
	CASE WHEN S2.ARCHITECTRUE_TYPE = 'E' THEN SUM(S2.AREA) END AS E_AREA,
	CASE WHEN S2.ARCHITECTRUE_TYPE = 'F' THEN SUM(S2.AREA) END AS F_AREA,
	CASE WHEN S2.ARCHITECTRUE_TYPE = 'G' THEN SUM(S2.AREA) END AS G_AREA,
	CASE WHEN S2.ARCHITECTRUE_TYPE = 'H' THEN SUM(S2.AREA) END AS H_AREA,
	CASE WHEN S2.ARCHITECTRUE_TYPE = 'I' THEN SUM(S2.AREA) END AS I_AREA,
	CASE WHEN S2.ARCHITECTRUE_TYPE = 'J' THEN SUM(S2.AREA) END AS J_AREA,
	CASE WHEN S2.ARCHITECTRUE_TYPE = 'L' THEN SUM(S2.AREA) END AS L_AREA,
	S2.ACTIVE
	FROM SYS_RPT_SCHOOL2 AS S2
	JOIN SYS_RPT_MST AS RM ON RM.RPT_MST_KEY = S2.RPT_MST_KEY
	JOIN SYS_B_UNIVERSITY U ON S2.UNIVERSITY_KEY = U.UNIVERSITY_KEY
	JOIN SSYS_COMBOBOX_LIST AS SL ON UPPER(U.UNIVERSITY_KIND) = SL.DATA_ID AND SL.DATA_TYPE = 'BUILD_TYPE'
	JOIN SSYS_COMBOBOX_LIST AS SL1 ON U.UNIVERSITY_TYPE = SL1.DATA_ID AND SL1.DATA_TYPE = 'UNIVERSITY_TYPE'
	JOIN SSYS_COMBOBOX_LIST AS SL2 ON S2.COUNTY = SL2.DATA_ID AND SL2.DATA_TYPE = 'CITY'
	WHERE U.UNIVERSITY_TYPE NOT IN ('Air') and U.ACTIVE = 'Y'
	GROUP BY
	RM.YEAR, U.UNIVERSITY_ID, U.UNIVERSITY_KIND, U.UNIVERSITY_TYPE, SL.DATA_NAME, SL1.DATA_NAME, U.UNIVERSITY_NAME,
	SL2.DATA_NAME, S2.COUNTY,S2.ARCHITECTRUE_TYPE,S2.ACTIVE
) 
A
GROUP BY
YEAR, UNIVERSITY_ID, UKIND, UTYPE, COUNTY,UNIVERSITY_KIND, UNIVERSITY_TYPE, 
UNIVERSITY_NAME, DATA_NAME,ACTIVE
ORDER BY UNIVERSITY_ID, YEAR,FILTER1");
            base.DetailSql = "";
            base.Formtype = Type;
            base.DataBind();
        }
        public override void BeginCreateSumResult(ref DataTable dt)
        {
            switch (Formtype)
            {
                case FormType.Sum:
                    dt = (from row in base.FilterDataTable.AsEnumerable()
                          group row by
                          new
                          {
                              YEAR = row.Field<int>("YEAR")
                          } into g
                          orderby g.Key.YEAR
                          select new
                          {
                              YEAR = g.Key.YEAR.ToString(),
                              D_1_COUNT = string.Empty,
                              D_5_COUNT = g.Sum(x => double.Parse(x["D_5_COUNT"].ToString())),
                              D_6_COUNT = g.Sum(x => double.Parse(x["D_6_COUNT"].ToString())),
                              D_7_COUNT = g.Sum(x => double.Parse(x["D_7_COUNT"].ToString())),

                          }).AsDataTable();
                    break;
                case FormType.Detail:
                    dt = (from row in base.FilterDataTable.AsEnumerable()
                          group row by
                          new
                          {
                              YEAR = row.Field<int>("YEAR")
                          } into g
                          orderby g.Key.YEAR
                          select new
                          {
                              YEAR = g.Key.YEAR.ToString(),
                              D_1_COUNT = string.Empty,
                              D_5_COUNT = g.Sum(x => double.Parse(x["D_5_COUNT"].ToString())),
                              D_6_COUNT = g.Sum(x => double.Parse(x["D_6_COUNT"].ToString())),
                              D_7_COUNT = g.Sum(x => double.Parse(x["D_7_COUNT"].ToString())),

                          }).AsDataTable();
                    break;
            }

            base.BeginCreateSumResult(ref dt);
        }
        public IQueryable<Table> PagerResult()
        {
            throw new NotImplementedException();
        }
    }

    public class School3 : Statisticalform, FormField
    {
        public School3(FormType Type)
            : base()
        {
            base.Table = "School3";
            base.SumHeaderColumns = 7;
            base.DetailHeaderColumns = 11;
            base.SumSql = string.Format(@"SELECT
YEAR, UNIVERSITY_ID, UKIND, UTYPE, COUNTY AS FILTER1,
UNIVERSITY_KIND AS D_1_COUNT, 
UNIVERSITY_TYPE AS D_2_COUNT, 
UNIVERSITY_NAME AS D_3_COUNT, 
DATA_NAME AS D_4_COUNT,
--DORMITORY_NAME AS D_5_COUNT,
SUM(ISNULL(M_D_AREA,0) + ISNULL(F_D_AREA,0)) AS D_6_COUNT,
SUM(ISNULL(M_B_AREA,0) + ISNULL(F_B_AREA,0)) AS D_7_COUNT
,ACTIVE
--,MAX_OUTLAYS AS D_8_COUNT,MIN_OUTLAYS AS D_9_COUNT
FROM
(
	SELECT
	RM.YEAR, U.UNIVERSITY_ID, U.UNIVERSITY_KIND AS UKIND	
	, CASE U.UNIVERSITY_TYPE WHEN 'Rel' THEN 'Reg' ELSE U.UNIVERSITY_TYPE END AS UTYPE
	, SL.DATA_NAME AS UNIVERSITY_KIND
	, CASE SL1.DATA_NAME WHEN '宗教研修學院' THEN '一般大學' ELSE SL1.DATA_NAME END AS UNIVERSITY_TYPE
	, U.UNIVERSITY_NAME
	,S3.COUNTY
	--S3.DORMITORY_NAME,
	,SL2.DATA_NAME,
	CASE WHEN S3.GENDER = 'Male' THEN SUM(S3.DORMITORY_AREA) END AS M_D_AREA,
	CASE WHEN S3.GENDER = 'Female' THEN SUM(S3.DORMITORY_AREA) END AS F_D_AREA,
	CASE WHEN S3.GENDER = 'Male' THEN SUM(S3.COUNT) END AS M_B_AREA,
	CASE WHEN S3.GENDER = 'Female' THEN SUM(S3.COUNT) END AS F_B_AREA,
	S3.ACTIVE
	--,S3.MAX_OUTLAYS
	--,S3.MIN_OUTLAYS
	FROM SYS_RPT_SCHOOL3 AS S3
	JOIN SYS_RPT_MST AS RM ON RM.RPT_MST_KEY = S3.RPT_MST_KEY
	JOIN SYS_B_UNIVERSITY U ON S3.UNIVERSITY_KEY = U.UNIVERSITY_KEY
	JOIN SSYS_COMBOBOX_LIST AS SL ON UPPER(U.UNIVERSITY_KIND) = SL.DATA_ID AND SL.DATA_TYPE = 'BUILD_TYPE'
	JOIN SSYS_COMBOBOX_LIST AS SL1 ON U.UNIVERSITY_TYPE = SL1.DATA_ID AND SL1.DATA_TYPE = 'UNIVERSITY_TYPE'
	JOIN SSYS_COMBOBOX_LIST AS SL2 ON S3.COUNTY = SL2.DATA_ID AND SL2.DATA_TYPE = 'CITY'
	WHERE U.UNIVERSITY_TYPE NOT IN ('AIR') AND U.ACTIVE = 'Y'
	GROUP BY
	RM.YEAR, U.UNIVERSITY_ID, U.UNIVERSITY_KIND, U.UNIVERSITY_TYPE, SL.DATA_NAME, SL1.DATA_NAME, U.UNIVERSITY_NAME,
	S3.COUNTY,S3.DORMITORY_NAME,S3.GENDER,S3.MAX_OUTLAYS,S3.MIN_OUTLAYS,SL2.DATA_NAME,S3.ACTIVE
) 
A
GROUP BY
YEAR, UNIVERSITY_ID, UKIND, UTYPE, UNIVERSITY_KIND, UNIVERSITY_TYPE, UNIVERSITY_NAME, 
COUNTY
--,DORMITORY_NAME,MAX_OUTLAYS,MIN_OUTLAYS
,DATA_NAME,ACTIVE
ORDER BY UNIVERSITY_ID, YEAR");
            base.DetailSql = string.Format(@"SELECT
YEAR, UNIVERSITY_ID, UKIND, UTYPE, COUNTY AS FILTER1,
UNIVERSITY_KIND AS D_1_COUNT, 
UNIVERSITY_TYPE AS D_2_COUNT, 
UNIVERSITY_NAME AS D_3_COUNT, 
DATA_NAME AS D_4_COUNT,
--DORMITORY_NAME AS D_5_COUNT,
SUM(ISNULL(M_D_AREA,0)) AS D_6_COUNT,
SUM(ISNULL(F_D_AREA,0)) AS D_7_COUNT,
SUM(ISNULL(M_D_AREA,0) + ISNULL(F_D_AREA,0)) AS D_8_COUNT,
SUM(ISNULL(M_B_AREA,0)) AS D_9_COUNT,
SUM(ISNULL(F_B_AREA,0)) AS D_10_COUNT,
SUM(ISNULL(M_B_AREA,0) + ISNULL(F_B_AREA,0)) AS D_11_COUNT,
ACTIVE
--,MAX_OUTLAYS AS D_12_COUNT
--,MIN_OUTLAYS AS D_13_COUNT
FROM
(
	SELECT
	RM.YEAR, U.UNIVERSITY_ID, U.UNIVERSITY_KIND AS UKIND
	, CASE U.UNIVERSITY_TYPE WHEN 'Rel' THEN 'Reg' ELSE U.UNIVERSITY_TYPE END AS UTYPE
	, SL.DATA_NAME AS UNIVERSITY_KIND
	, CASE SL1.DATA_NAME WHEN '宗教研修學院' THEN '一般大學' ELSE SL1.DATA_NAME END AS UNIVERSITY_TYPE
	, U.UNIVERSITY_NAME,
	S3.COUNTY,
	S3.DORMITORY_NAME,
	SL2.DATA_NAME,
	CASE WHEN S3.GENDER = 'Male' THEN SUM(S3.DORMITORY_AREA) END AS M_D_AREA,
	CASE WHEN S3.GENDER = 'Female' THEN SUM(S3.DORMITORY_AREA) END AS F_D_AREA,
	CASE WHEN S3.GENDER = 'Male' THEN SUM(S3.COUNT) END AS M_B_AREA,
	CASE WHEN S3.GENDER = 'Female' THEN SUM(S3.COUNT) END AS F_B_AREA,
	S3.MAX_OUTLAYS,
	S3.MIN_OUTLAYS,
	S3.ACTIVE
	FROM SYS_RPT_SCHOOL3 AS S3
	JOIN SYS_RPT_MST AS RM ON RM.RPT_MST_KEY = S3.RPT_MST_KEY
	JOIN SYS_B_UNIVERSITY U ON S3.UNIVERSITY_KEY = U.UNIVERSITY_KEY
	JOIN SSYS_COMBOBOX_LIST AS SL ON UPPER(U.UNIVERSITY_KIND) = SL.DATA_ID AND SL.DATA_TYPE = 'BUILD_TYPE'
	JOIN SSYS_COMBOBOX_LIST AS SL1 ON U.UNIVERSITY_TYPE = SL1.DATA_ID AND SL1.DATA_TYPE = 'UNIVERSITY_TYPE'
	JOIN SSYS_COMBOBOX_LIST AS SL2 ON S3.COUNTY = SL2.DATA_ID AND SL2.DATA_TYPE = 'CITY'
	WHERE U.UNIVERSITY_TYPE NOT IN ('AIR') AND U.ACTIVE = 'Y'
	GROUP BY
	RM.YEAR, U.UNIVERSITY_ID, U.UNIVERSITY_KIND, U.UNIVERSITY_TYPE, SL.DATA_NAME, SL1.DATA_NAME, U.UNIVERSITY_NAME,
	S3.COUNTY,S3.DORMITORY_NAME,S3.GENDER,S3.MAX_OUTLAYS,S3.MIN_OUTLAYS,SL2.DATA_NAME,S3.ACTIVE
) A
GROUP BY
YEAR, UNIVERSITY_ID, UKIND, UTYPE, UNIVERSITY_KIND, UNIVERSITY_TYPE, UNIVERSITY_NAME, DATA_NAME,
COUNTY,ACTIVE
--,DORMITORY_NAME,MAX_OUTLAYS,MIN_OUTLAYS
ORDER BY UNIVERSITY_ID, YEAR");
            base.Formtype = Type;
            base.DataBind();
        }
        public override void BeginCreateSumResult(ref DataTable dt)
        {
            switch (Formtype)
            {
                case FormType.Sum:
                    dt = (from row in base.FilterDataTable.AsEnumerable()
                          group row by
                          new
                          {
                              YEAR = row.Field<int>("YEAR")
                          } into g
                          orderby g.Key.YEAR
                          select new
                          {
                              YEAR = g.Key.YEAR.ToString(),
                              D_1_COUNT = string.Empty,
                              D_6_COUNT = g.Sum(x => double.Parse(x["D_6_COUNT"].ToString())),
                              D_7_COUNT = g.Sum(x => double.Parse(x["D_7_COUNT"].ToString())),

                          }).AsDataTable();
                    break;
                case FormType.Detail:
                    dt = (from row in base.FilterDataTable.AsEnumerable()
                          group row by
                          new
                          {
                              YEAR = row.Field<int>("YEAR")
                          } into g
                          orderby g.Key.YEAR
                          select new
                          {
                              YEAR = g.Key.YEAR.ToString(),
                              D_1_COUNT = string.Empty,
                              D_8_COUNT = g.Sum(x => double.Parse(x["D_8_COUNT"].ToString())),
                              D_11_COUNT = g.Sum(x => double.Parse(x["D_11_COUNT"].ToString()))

                          }).AsDataTable();
                    break;
            }

            base.BeginCreateSumResult(ref dt);
        }
        public IQueryable<Table> PagerResult()
        {
            throw new NotImplementedException();
        }
    }

    public class School4 : Statisticalform, FormField
    {
        public School4(FormType Type)
            : base()
        {
            base.Table = "School4";
            base.SumHeaderColumns = 12;
            base.DetailHeaderColumns = 10;
            base.SumSql = string.Format(@"SELECT
YEAR, UNIVERSITY_ID, UKIND, UTYPE,FILTER1, IS_NOTARIZE AS FILTER2,
UNIVERSITY_KIND AS D_1_COUNT, 
UNIVERSITY_TYPE AS D_2_COUNT, 
UNIVERSITY_NAME AS D_3_COUNT,
CITY_NAME AS D_4_COUNT,
SUM(ISNULL(RENT_YEAR,0)) AS D_5_COUNT,
D_6_COUNT,
SUM(ISNULL(BUNK_MALE,0)) AS D_7_COUNT,
SUM(ISNULL(BUNK_FEMALE,0)) AS D_8_COUNT,
SUM(ISNULL(BUNK_MALE,0) + ISNULL(BUNK_FEMALE,0)) AS D_9_COUNT,
SUM(ISNULL(MUNIMENT_AREA,0)) AS D_10_COUNT,
SUM(ISNULL(LICENSE_NAME,0)) AS D_11_COUNT
,ACTIVE
--,BEGIN_DATE AS D_9_COUNT
--,END_DATE AS D_10_COUNT
FROM
(
	SELECT
	RM.YEAR, U.UNIVERSITY_ID, U.UNIVERSITY_KIND AS UKIND
	, CASE U.UNIVERSITY_TYPE WHEN 'Rel' THEN 'Reg' ELSE U.UNIVERSITY_TYPE END AS UTYPE
	, SL.DATA_NAME AS UNIVERSITY_KIND
	,ISNULL(S4.CITY,'') AS FILTER1
	, CASE SL1.DATA_NAME WHEN '宗教研修學院' THEN '一般大學' ELSE SL1.DATA_NAME END AS UNIVERSITY_TYPE
	, U.UNIVERSITY_NAME
	,ISNULL(SL3.DATA_NAME,'該期未蒐集') AS CITY_NAME	
	,S4.RENT_YEAR,
	S4.IS_NOTARIZE,
	S4.BUNK_MALE,
	S4.BUNK_FEMALE,
	S4.MUNIMENT_AREA,
	S4.LICENSE_NAME,
	--S4.BEGIN_DATE,
	--S4.END_DATE,
	SL2.DATA_NAME AS D_6_COUNT,
	S4.ACTIVE
	FROM SYS_RPT_SCHOOL4 AS S4
	JOIN SYS_RPT_MST AS RM ON RM.RPT_MST_KEY = S4.RPT_MST_KEY
	JOIN SYS_B_UNIVERSITY U ON S4.UNIVERSITY_KEY = U.UNIVERSITY_KEY
	JOIN SSYS_COMBOBOX_LIST AS SL ON UPPER(U.UNIVERSITY_KIND) = SL.DATA_ID AND SL.DATA_TYPE = 'BUILD_TYPE'
	JOIN SSYS_COMBOBOX_LIST AS SL1 ON U.UNIVERSITY_TYPE = SL1.DATA_ID AND SL1.DATA_TYPE = 'UNIVERSITY_TYPE'
	JOIN SSYS_COMBOBOX_LIST AS SL2 ON S4.IS_NOTARIZE = SL2.DATA_ID AND SL2.DATA_TYPE = 'YN'
	LEFT JOIN SSYS_COMBOBOX_LIST AS SL3 ON S4.CITY = SL3.DATA_ID AND SL3.DATA_TYPE = 'CITY'
	WHERE U.UNIVERSITY_TYPE NOT IN ('AIR') AND U.ACTIVE = 'Y'
) 
A
GROUP BY
YEAR, UNIVERSITY_ID, UKIND, UTYPE,FILTER1, IS_NOTARIZE,
UNIVERSITY_KIND,UNIVERSITY_TYPE, 
UNIVERSITY_NAME,D_6_COUNT,CITY_NAME,ACTIVE
ORDER BY UNIVERSITY_ID,YEAR DESC,FILTER1");
            base.DetailSql = "";
            base.Formtype = Type;
            base.DataBind();
        }
        public override void BeginCreateSumResult(ref DataTable dt)
        {
            switch (Formtype)
            {
                case FormType.Sum:
                    dt = (from row in base.FilterDataTable.AsEnumerable()
                          group row by
                          new
                          {
                              YEAR = row.Field<int>("YEAR")
                          } into g
                          orderby g.Key.YEAR
                          select new
                          {
                              YEAR = g.Key.YEAR.ToString(),
                              D_1_COUNT = string.Empty,
                              D_6_COUNT = g.Sum(x => double.Parse(x["D_6_COUNT"].ToString())),
                              D_7_COUNT = g.Sum(x => double.Parse(x["D_7_COUNT"].ToString())),
                              D_8_COUNT = g.Sum(x => double.Parse(x["D_8_COUNT"].ToString())),

                          }).AsDataTable();
                    break;
                case FormType.Detail:
                    break;
            }

            base.BeginCreateSumResult(ref dt);
        }
        public IQueryable<Table> PagerResult()
        {
            throw new NotImplementedException();
        }
    }

    public class School5 : Statisticalform, FormField
    {
        public School5(FormType Type)
            : base()
        {
            base.Table = "School5";
            base.SumHeaderColumns = 18;
            base.DetailHeaderColumns = 10;
            base.SumSql = string.Format(@"SELECT
YEAR, UNIVERSITY_ID, UKIND, UTYPE, 
COUNTY AS FILTER1, RESIDENT_IDENTIFICATION AS FILTER2,
DATA_NAME AS D_1_COUNT,
UNIVERSITY_KIND AS D_2_COUNT, 
UNIVERSITY_TYPE AS D_3_COUNT, 
UNIVERSITY_NAME AS D_4_COUNT,
CASE RESIDENT_IDENTIFICATION WHEN 'Y' THEN '一年級學生' WHEN 'N' THEN '非一年級學生' WHEN 'O' THEN '其他' ELSE '該期未蒐集' END AS D_17_COUNT,
SUM(ISNULL(M_A_COUNT,0)) AS D_5_COUNT,
SUM(ISNULL(F_A_COUNT,0)) AS D_6_COUNT,
SUM(ISNULL(M_A_COUNT,0) + ISNULL(F_A_COUNT,0)) AS D_7_COUNT,
SUM(ISNULL(M_B_COUNT,0)) AS D_8_COUNT,
SUM(ISNULL(F_B_COUNT,0)) AS D_9_COUNT,
SUM(ISNULL(M_B_COUNT,0) + ISNULL(F_B_COUNT,0)) AS D_10_COUNT,
SUM(ISNULL(M_C_COUNT,0)) AS D_11_COUNT,
SUM(ISNULL(F_C_COUNT,0)) AS D_12_COUNT,
SUM(ISNULL(M_C_COUNT,0) + ISNULL(F_C_COUNT,0)) AS D_13_COUNT,
SUM(ISNULL(M_D_COUNT,0)) AS D_14_COUNT,
SUM(ISNULL(F_D_COUNT,0)) AS D_15_COUNT,
SUM(ISNULL(M_D_COUNT,0) + ISNULL(F_D_COUNT,0)) AS D_16_COUNT,
ACTIVE
FROM
(
	SELECT
	RM.YEAR, U.UNIVERSITY_ID, U.UNIVERSITY_KIND AS UKIND
	, CASE U.UNIVERSITY_TYPE WHEN 'Rel' THEN 'Reg' ELSE U.UNIVERSITY_TYPE END AS UTYPE
	, SL.DATA_NAME AS UNIVERSITY_KIND
	, CASE SL1.DATA_NAME WHEN '宗教研修學院' THEN '一般大學' ELSE SL1.DATA_NAME END AS UNIVERSITY_TYPE
	, U.UNIVERSITY_NAME,
	S5.COUNTY, SL2.DATA_NAME,
	CASE WHEN S5.DORMITORY_TYPE = 'A' AND S5.GENDER = 'Male' THEN SUM(S5.COUNT) END AS M_A_COUNT,
	CASE WHEN S5.DORMITORY_TYPE = 'A' AND S5.GENDER = 'Female' THEN SUM(S5.COUNT) END AS F_A_COUNT,
	CASE WHEN S5.DORMITORY_TYPE = 'B' AND S5.GENDER = 'Male' THEN SUM(S5.COUNT) END AS M_B_COUNT,
	CASE WHEN S5.DORMITORY_TYPE = 'B' AND S5.GENDER = 'Female' THEN SUM(S5.COUNT) END AS F_B_COUNT,
	CASE WHEN S5.DORMITORY_TYPE = 'C' AND S5.GENDER = 'Male' THEN SUM(S5.COUNT) END AS M_C_COUNT,
	CASE WHEN S5.DORMITORY_TYPE = 'C' AND S5.GENDER = 'Female' THEN SUM(S5.COUNT) END AS F_C_COUNT,
	CASE WHEN S5.DORMITORY_TYPE = 'D' AND S5.GENDER = 'Male' THEN SUM(S5.COUNT) END AS M_D_COUNT,
	CASE WHEN S5.DORMITORY_TYPE = 'D' AND S5.GENDER = 'Female' THEN SUM(S5.COUNT) END AS F_D_COUNT,
	S5.ACTIVE
	,RESIDENT_IDENTIFICATION
	FROM SYS_RPT_SCHOOL5 AS S5
	JOIN SYS_RPT_MST AS RM ON RM.RPT_MST_KEY = S5.RPT_MST_KEY
	JOIN SYS_B_UNIVERSITY U ON S5.UNIVERSITY_KEY = U.UNIVERSITY_KEY
	JOIN SSYS_COMBOBOX_LIST AS SL ON UPPER(U.UNIVERSITY_KIND) = SL.DATA_ID AND SL.DATA_TYPE = 'BUILD_TYPE'
	JOIN SSYS_COMBOBOX_LIST AS SL1 ON U.UNIVERSITY_TYPE = SL1.DATA_ID AND SL1.DATA_TYPE = 'UNIVERSITY_TYPE'
	JOIN SSYS_COMBOBOX_LIST AS SL2 ON S5.COUNTY = SL2.DATA_ID AND SL2.DATA_TYPE = 'CITY'
	WHERE U.ACTIVE = 'Y'
	GROUP BY
	RM.YEAR, U.UNIVERSITY_ID, U.UNIVERSITY_KIND, U.UNIVERSITY_TYPE, SL.DATA_NAME, SL1.DATA_NAME, U.UNIVERSITY_NAME, S5.COUNTY,
	S5.DORMITORY_TYPE, S5.GENDER,SL2.DATA_NAME,S5.ACTIVE,RESIDENT_IDENTIFICATION
) A
WHERE UTYPE NOT IN ('Air')
GROUP BY
YEAR, UNIVERSITY_ID, UKIND, UTYPE, UNIVERSITY_KIND, UNIVERSITY_TYPE, UNIVERSITY_NAME, DATA_NAME,
COUNTY,ACTIVE,RESIDENT_IDENTIFICATION
--,M_B_COUNT,F_B_COUNT,M_C_COUNT,F_C_COUNT,DATA_NAME
ORDER BY UNIVERSITY_ID, YEAR,COUNTY,RESIDENT_IDENTIFICATION");
            base.DetailSql = "";
            base.Formtype = Type;
            base.DataBind();
        }
        public override void BeginCreateSumResult(ref DataTable dt)
        {
            switch (Formtype)
            {
                case FormType.Sum:
                    dt = (from row in base.FilterDataTable.AsEnumerable()
                          group row by
                          new
                          {
                              YEAR = row.Field<int>("YEAR")
                          } into g
                          orderby g.Key.YEAR
                          select new
                          {
                              YEAR = g.Key.YEAR.ToString(),
                              D_1_COUNT = string.Empty,
                              D_7_COUNT = g.Sum(x => double.Parse(x["D_7_COUNT"].ToString())),
                              D_10_COUNT = g.Sum(x => double.Parse(x["D_10_COUNT"].ToString())),
                              D_13_COUNT = g.Sum(x => double.Parse(x["D_13_COUNT"].ToString())),
                              D_16_COUNT = g.Sum(x => double.Parse(x["D_16_COUNT"].ToString()))
                          }).AsDataTable();
                    break;
                case FormType.Detail:
                    break;
            }

            base.BeginCreateSumResult(ref dt);
        }
        public IQueryable<Table> PagerResult()
        {
            throw new NotImplementedException();
        }
    }

    public class School6 : Statisticalform, FormField
    {
        public School6(FormType Type)
            : base()
        {
            base.Table = "School6";
            base.SumHeaderColumns = 11;
            base.DetailHeaderColumns = 31;
            base.SumSql = string.Format(@"SELECT
A.YEAR, A.UNIVERSITY_ID, A.UKIND, A.UTYPE, 
A.UNIVERSITY_KIND AS D_1_COUNT, 
A.UNIVERSITY_TYPE AS D_2_COUNT, 
A.UNIVERSITY_NAME AS D_3_COUNT,
SUM(ISNULL(C1_COUNT,0)+ISNULL(C2_COUNT,0)+ISNULL(C3_COUNT,0)+ISNULL(C4_COUNT,0)+ISNULL(C5_COUNT,0)+ISNULL(C6_COUNT,0)+ISNULL(C7_COUNT,0)+ISNULL(C8_COUNT,0)+ISNULL(C9_COUNT,0)) AS D_4_COUNT,
SUM(ISNULL(A.F1_COUNT,0)) AS D_5_COUNT,
SUM(ISNULL(C1_COUNT,0)+ISNULL(C2_COUNT,0)+ISNULL(C3_COUNT,0)+ISNULL(C4_COUNT,0)+ISNULL(C5_COUNT,0)+ISNULL(C6_COUNT,0)+ISNULL(C7_COUNT,0)+ISNULL(C8_COUNT,0)+ISNULL(C9_COUNT,0)+ISNULL(A.F1_COUNT,0)) AS D_6_COUNT,
SUM(ISNULL(A.P1_COUNT,0)) AS D_7_COUNT,
SUM(ISNULL(E1_COUNT,0)+ISNULL(E2_COUNT,0)+ISNULL(E3_COUNT,0)+ISNULL(E4_COUNT,0)) AS D_8_COUNT,
SUM(ISNULL(M1_COUNT,0)+ISNULL(M2_COUNT,0)+ISNULL(M3_COUNT,0)+ISNULL(O1_COUNT,0)) AS D_9_COUNT,
SUM(ISNULL(P2_COUNT,0)+ISNULL(P3_COUNT,0)+ISNULL(P4_COUNT,0)) AS D_10_COUNT,
ACTIVE
FROM
(
	SELECT
	RM.YEAR, U.UNIVERSITY_ID, U.UNIVERSITY_KIND AS UKIND
	, CASE U.UNIVERSITY_TYPE WHEN 'Rel' THEN 'Reg' ELSE U.UNIVERSITY_TYPE END AS UTYPE
	, SL.DATA_NAME AS UNIVERSITY_KIND
	, CASE SL1.DATA_NAME WHEN '宗教研修學院' THEN '一般大學' ELSE SL1.DATA_NAME END AS UNIVERSITY_TYPE
	, U.UNIVERSITY_NAME,
	CASE WHEN S6.MIDEA = 'C1' THEN SUM(S6.COUNT) END AS C1_COUNT,
	CASE WHEN S6.MIDEA = 'C2' THEN SUM(S6.COUNT) END AS C2_COUNT,
	CASE WHEN S6.MIDEA = 'C3' THEN SUM(S6.COUNT) END AS C3_COUNT,
	CASE WHEN S6.MIDEA = 'C4' THEN SUM(S6.COUNT) END AS C4_COUNT,
	CASE WHEN S6.MIDEA = 'C5' THEN SUM(S6.COUNT) END AS C5_COUNT,
	CASE WHEN S6.MIDEA = 'C6' THEN SUM(S6.COUNT) END AS C6_COUNT,
	CASE WHEN S6.MIDEA = 'C7' THEN SUM(S6.COUNT) END AS C7_COUNT,
	CASE WHEN S6.MIDEA = 'C8' THEN SUM(S6.COUNT) END AS C8_COUNT,
	CASE WHEN S6.MIDEA = 'C9' THEN SUM(S6.COUNT) END AS C9_COUNT,
	CASE WHEN S6.MIDEA = 'F1' THEN SUM(S6.COUNT) END AS F1_COUNT,
	CASE WHEN S6.MIDEA = 'P1' THEN SUM(S6.COUNT) END AS P1_COUNT,
	CASE WHEN S6.MIDEA = 'E1' THEN SUM(S6.COUNT) END AS E1_COUNT,
	CASE WHEN S6.MIDEA = 'E2' THEN SUM(S6.COUNT) END AS E2_COUNT,
	CASE WHEN S6.MIDEA = 'E3' THEN SUM(S6.COUNT) END AS E3_COUNT,
	CASE WHEN S6.MIDEA = 'E4' THEN SUM(S6.COUNT) END AS E4_COUNT,
	CASE WHEN S6.MIDEA = 'M1' THEN SUM(S6.COUNT) END AS M1_COUNT,
	CASE WHEN S6.MIDEA = 'M2' THEN SUM(S6.COUNT) END AS M2_COUNT,
	CASE WHEN S6.MIDEA = 'M3' THEN SUM(S6.COUNT) END AS M3_COUNT,
	CASE WHEN S6.MIDEA = 'O1' THEN SUM(S6.COUNT) END AS O1_COUNT,
	CASE WHEN S6.MIDEA = 'P2' THEN SUM(S6.COUNT) END AS P2_COUNT,
	CASE WHEN S6.MIDEA = 'P3' THEN SUM(S6.COUNT) END AS P3_COUNT,
	CASE WHEN S6.MIDEA = 'P4' THEN SUM(S6.COUNT) END AS P4_COUNT,
	S6.ACTIVE
	FROM SYS_RPT_SCHOOL6 AS S6
	JOIN SYS_RPT_MST AS RM ON RM.RPT_MST_KEY = S6.RPT_MST_KEY
	JOIN SYS_B_UNIVERSITY U ON S6.UNIVERSITY_KEY = U.UNIVERSITY_KEY
	JOIN SSYS_COMBOBOX_LIST AS SL ON UPPER(U.UNIVERSITY_KIND) = SL.DATA_ID AND SL.DATA_TYPE = 'BUILD_TYPE'
	JOIN SSYS_COMBOBOX_LIST AS SL1 ON U.UNIVERSITY_TYPE = SL1.DATA_ID AND SL1.DATA_TYPE = 'UNIVERSITY_TYPE'
	WHERE U.ACTIVE = 'Y'
	GROUP BY
	RM.YEAR, U.UNIVERSITY_ID, U.UNIVERSITY_KIND, U.UNIVERSITY_TYPE, SL.DATA_NAME, SL1.DATA_NAME, U.UNIVERSITY_NAME, S6.MIDEA,S6.ACTIVE
) A
where UTYPE not in ('air','mil')
GROUP BY
A.YEAR, A.UNIVERSITY_ID, A.UKIND, A.UTYPE, A.UNIVERSITY_KIND, A.UNIVERSITY_TYPE, A.UNIVERSITY_NAME,ACTIVE
ORDER BY UNIVERSITY_ID, YEAR");
            base.DetailSql = @"SELECT
YEAR,UNIVERSITY_ID,UKIND,UTYPE,
D_1_COUNT,
D_2_COUNT,
D_3_COUNT,
SUM(ISNULL(C1_COUNT,0)) AS D_4_COUNT,
SUM(ISNULL(C2_COUNT,0)) AS D_5_COUNT,
SUM(ISNULL(C3_COUNT,0)) AS D_6_COUNT,
SUM(ISNULL(C4_COUNT,0)) AS D_7_COUNT,
SUM(ISNULL(C5_COUNT,0)) AS D_8_COUNT,
SUM(ISNULL(C6_COUNT,0)) AS D_9_COUNT,
SUM(ISNULL(C7_COUNT,0)) AS D_10_COUNT,
SUM(ISNULL(C8_COUNT,0)) AS D_11_COUNT,
SUM(ISNULL(C9_COUNT,0)) AS D_12_COUNT,
SUM(ISNULL(C9_COUNT,0)+ISNULL(C8_COUNT,0)+ISNULL(C7_COUNT,0)+ISNULL(C6_COUNT,0)+ISNULL(C5_COUNT,0)+ISNULL(C4_COUNT,0)+ISNULL(C3_COUNT,0)+ISNULL(C2_COUNT,0)+ISNULL(C1_COUNT,0)) AS D_13_COUNT,
SUM(ISNULL(F1_COUNT,0)) AS D_14_COUNT,
SUM(ISNULL(C9_COUNT,0)+ISNULL(C8_COUNT,0)+ISNULL(C7_COUNT,0)+ISNULL(C6_COUNT,0)+ISNULL(C5_COUNT,0)+ISNULL(C4_COUNT,0)+ISNULL(C3_COUNT,0)+ISNULL(C2_COUNT,0)+ISNULL(C1_COUNT,0)+ISNULL(F1_COUNT,0)) AS D_15_COUNT,
SUM(ISNULL(P1_COUNT,0)) AS D_16_COUNT,
SUM(ISNULL(E1_COUNT,0)) AS D_17_COUNT,
SUM(ISNULL(E2_COUNT,0)) AS D_18_COUNT,
SUM(ISNULL(E3_COUNT,0)) AS D_19_COUNT,
SUM(ISNULL(E4_COUNT,0)) AS D_20_COUNT,
SUM(ISNULL(E1_COUNT,0)+ISNULL(E2_COUNT,0)+ISNULL(E3_COUNT,0)+ISNULL(E4_COUNT,0)) AS D_21_COUNT,
SUM(ISNULL(M1_COUNT,0)) AS D_22_COUNT,
SUM(ISNULL(M2_COUNT,0)) AS D_23_COUNT,
SUM(ISNULL(M3_COUNT,0)) AS D_24_COUNT,
SUM(ISNULL(O1_COUNT,0)) AS D_25_COUNT,
SUM(ISNULL(M1_COUNT,0)+ISNULL(M2_COUNT,0)+ISNULL(M3_COUNT,0)+ISNULL(O1_COUNT,0)) AS D_26_COUNT,
SUM(ISNULL(P2_COUNT,0)) AS D_27_COUNT,
SUM(ISNULL(P3_COUNT,0)) AS D_28_COUNT,
SUM(ISNULL(P4_COUNT,0)) AS D_29_COUNT,
SUM(ISNULL(P2_COUNT,0)+ISNULL(P3_COUNT,0)+ISNULL(P4_COUNT,0)) AS D_30_COUNT,
ACTIVE
FROM
(
	SELECT
	RM.YEAR, U.UNIVERSITY_ID, U.UNIVERSITY_KIND AS UKIND
	, CASE U.UNIVERSITY_TYPE WHEN 'Rel' THEN 'Reg' ELSE U.UNIVERSITY_TYPE END AS UTYPE
	, SL.DATA_NAME AS D_1_COUNT	
	, CASE SL1.DATA_NAME WHEN '宗教研修學院' THEN '一般大學' ELSE SL1.DATA_NAME END AS D_2_COUNT
	, U.UNIVERSITY_NAME D_3_COUNT,
	CASE WHEN S6.MIDEA = 'C1' THEN SUM(S6.COUNT) END AS C1_COUNT,
	CASE WHEN S6.MIDEA = 'C2' THEN SUM(S6.COUNT) END AS C2_COUNT,
	CASE WHEN S6.MIDEA = 'C3' THEN SUM(S6.COUNT) END AS C3_COUNT,
	CASE WHEN S6.MIDEA = 'C4' THEN SUM(S6.COUNT) END AS C4_COUNT,
	CASE WHEN S6.MIDEA = 'C5' THEN SUM(S6.COUNT) END AS C5_COUNT,
	CASE WHEN S6.MIDEA = 'C6' THEN SUM(S6.COUNT) END AS C6_COUNT,
	CASE WHEN S6.MIDEA = 'C7' THEN SUM(S6.COUNT) END AS C7_COUNT,
	CASE WHEN S6.MIDEA = 'C8' THEN SUM(S6.COUNT) END AS C8_COUNT,
	CASE WHEN S6.MIDEA = 'C9' THEN SUM(S6.COUNT) END AS C9_COUNT,
	CASE WHEN S6.MIDEA = 'F1' THEN SUM(S6.COUNT) END AS F1_COUNT,
	CASE WHEN S6.MIDEA = 'P1' THEN SUM(S6.COUNT) END AS P1_COUNT,
	CASE WHEN S6.MIDEA = 'E1' THEN SUM(S6.COUNT) END AS E1_COUNT,
	CASE WHEN S6.MIDEA = 'E2' THEN SUM(S6.COUNT) END AS E2_COUNT,
	CASE WHEN S6.MIDEA = 'E3' THEN SUM(S6.COUNT) END AS E3_COUNT,
	CASE WHEN S6.MIDEA = 'E4' THEN SUM(S6.COUNT) END AS E4_COUNT,
	CASE WHEN S6.MIDEA = 'M1' THEN SUM(S6.COUNT) END AS M1_COUNT,
	CASE WHEN S6.MIDEA = 'M2' THEN SUM(S6.COUNT) END AS M2_COUNT,
	CASE WHEN S6.MIDEA = 'M3' THEN SUM(S6.COUNT) END AS M3_COUNT,
	CASE WHEN S6.MIDEA = 'O1' THEN SUM(S6.COUNT) END AS O1_COUNT,
	CASE WHEN S6.MIDEA = 'P2' THEN SUM(S6.COUNT) END AS P2_COUNT,
	CASE WHEN S6.MIDEA = 'P3' THEN SUM(S6.COUNT) END AS P3_COUNT,
	CASE WHEN S6.MIDEA = 'P4' THEN SUM(S6.COUNT) END AS P4_COUNT,
	S6.ACTIVE
	FROM SYS_RPT_SCHOOL6 AS S6
	JOIN SYS_RPT_MST AS RM ON RM.RPT_MST_KEY = S6.RPT_MST_KEY
	JOIN SYS_B_UNIVERSITY U ON S6.UNIVERSITY_KEY = U.UNIVERSITY_KEY
	JOIN SSYS_COMBOBOX_LIST AS SL ON UPPER(U.UNIVERSITY_KIND) = SL.DATA_ID AND SL.DATA_TYPE = 'BUILD_TYPE'
	JOIN SSYS_COMBOBOX_LIST AS SL1 ON U.UNIVERSITY_TYPE = SL1.DATA_ID AND SL1.DATA_TYPE = 'UNIVERSITY_TYPE'
	WHERE U.ACTIVE = 'Y'
	GROUP BY
	RM.YEAR, U.UNIVERSITY_ID, U.UNIVERSITY_KIND, U.UNIVERSITY_TYPE, SL.DATA_NAME, SL1.DATA_NAME, U.UNIVERSITY_NAME, S6.MIDEA,S6.ACTIVE
)A
where UTYPE not in ('air','mil')
GROUP BY
YEAR,UNIVERSITY_ID,UKIND,UTYPE,D_1_COUNT,D_2_COUNT,D_3_COUNT,ACTIVE
ORDER BY UNIVERSITY_ID, YEAR";
            base.Formtype = Type;
            base.DataBind();
        }
        public override void BeginCreateSumResult(ref DataTable dt)
        {
            switch (Formtype)
            {
                case FormType.Sum:
                    dt = (from row in base.FilterDataTable.AsEnumerable()
                          group row by
                          new
                          {
                              YEAR = row.Field<int>("YEAR")
                          } into g
                          orderby g.Key.YEAR
                          select new
                          {
                              YEAR = g.Key.YEAR.ToString(),
                              D_1_COUNT = string.Empty,
                              D_5_COUNT = g.Sum(x => double.Parse(x["D_5_COUNT"].ToString())),
                              D_6_COUNT = g.Sum(x => double.Parse(x["D_6_COUNT"].ToString())),
                              D_7_COUNT = g.Sum(x => double.Parse(x["D_7_COUNT"].ToString())),

                          }).AsDataTable();
                    break;
                case FormType.Detail:
                    dt = (from row in base.FilterDataTable.AsEnumerable()
                          group row by
                          new
                          {
                              YEAR = row.Field<int>("YEAR")
                          } into g
                          orderby g.Key.YEAR
                          select new
                          {
                              YEAR = g.Key.YEAR.ToString(),
                              D_1_COUNT = string.Empty,
                              D_6_COUNT = g.Sum(x => double.Parse(x["D_6_COUNT"].ToString())),
                              D_7_COUNT = g.Sum(x => double.Parse(x["D_7_COUNT"].ToString())),
                              D_8_COUNT = g.Sum(x => double.Parse(x["D_8_COUNT"].ToString())),

                          }).AsDataTable();
                    break;
            }

            base.BeginCreateSumResult(ref dt);
        }
        public IQueryable<Table> PagerResult()
        {
            throw new NotImplementedException();
        }
    }

    public class School7 : Statisticalform, FormField
    {
        public School7(FormType Type)
            : base()
        {
            base.Table = "School7";
            base.SumHeaderColumns = 12;
            base.DetailHeaderColumns = 31;
            base.SumSql = string.Format(@"SELECT
YEAR,UNIVERSITY_ID,UKIND,UTYPE,
D_1_COUNT,D_2_COUNT,D_3_COUNT,
SUM(ISNULL(D_4_COUNT,0)) AS D_4_COUNT,
SUM(ISNULL(D_5_COUNT,0)) AS D_5_COUNT,
SUM(ISNULL(D_6_COUNT,0)) AS D_6_COUNT,
SUM(ISNULL(D_7_COUNT,0)) AS D_7_COUNT,
SUM(ISNULL(D_8_COUNT,0)) AS D_8_COUNT,
SUM(ISNULL(D_9_COUNT,0)) AS D_9_COUNT,
SUM(ISNULL(D_10_COUNT,0)) AS D_10_COUNT,
SUM(ISNULL(D_11_COUNT,0)) AS D_11_COUNT
,ACTIVE
FROM
(
	SELECT
	YEAR, U.UNIVERSITY_ID, U.UNIVERSITY_KIND AS UKIND
	, CASE U.UNIVERSITY_TYPE WHEN 'Rel' THEN 'Reg' ELSE U.UNIVERSITY_TYPE END AS UTYPE
	, SL.DATA_NAME AS D_1_COUNT	
	, CASE SL1.DATA_NAME WHEN '宗教研修學院' THEN '一般大學' ELSE SL1.DATA_NAME END AS D_2_COUNT
	, U.UNIVERSITY_NAME AS D_3_COUNT,
	CASE WHEN CATEGORY = 'A' THEN SUM(COUNT) END AS D_4_COUNT,
	CASE WHEN CATEGORY = 'B' THEN SUM(COUNT) END AS D_5_COUNT,
	CASE WHEN CATEGORY = 'C' THEN SUM(COUNT) END AS D_6_COUNT,
	CASE WHEN CATEGORY = 'D' THEN SUM(COUNT) END AS D_7_COUNT,
	CASE WHEN CATEGORY = 'E' THEN SUM(COUNT) END AS D_8_COUNT,
	CASE WHEN CATEGORY = 'F' THEN SUM(COUNT) END AS D_9_COUNT,
	CASE WHEN CATEGORY = 'H' THEN SUM(COUNT) END AS D_10_COUNT,
	CASE WHEN CATEGORY = 'G' THEN SUM(COUNT) END AS D_11_COUNT,
	S7.ACTIVE
	FROM SYS_RPT_SCHOOL7 AS S7
	JOIN SYS_RPT_MST AS RM ON RM.RPT_MST_KEY = S7.RPT_MST_KEY
	JOIN SYS_B_UNIVERSITY U ON S7.UNIVERSITY_KEY = U.UNIVERSITY_KEY
	JOIN SSYS_COMBOBOX_LIST AS SL ON UPPER(U.UNIVERSITY_KIND) = SL.DATA_ID AND SL.DATA_TYPE = 'BUILD_TYPE'
	JOIN SSYS_COMBOBOX_LIST AS SL1 ON U.UNIVERSITY_TYPE = SL1.DATA_ID AND SL1.DATA_TYPE = 'UNIVERSITY_TYPE'
	WHERE U.ACTIVE = 'Y'
	GROUP BY
	YEAR, U.UNIVERSITY_ID, U.UNIVERSITY_KIND, U.UNIVERSITY_TYPE, 
	SL.DATA_NAME,SL1.DATA_NAME, U.UNIVERSITY_NAME,CATEGORY,S7.ACTIVE
) A
WHERE UTYPE NOT IN ('Air')
GROUP BY 
YEAR,UNIVERSITY_ID,UKIND,UTYPE,D_1_COUNT,D_2_COUNT,D_3_COUNT,ACTIVE
ORDER BY UNIVERSITY_ID,YEAR");
            base.DetailSql = @"";
            base.Formtype = Type;
            base.DataBind();
        }
        public override void BeginCreateSumResult(ref DataTable dt)
        {
            switch (Formtype)
            {
                case FormType.Sum:
                    dt = (from row in base.FilterDataTable.AsEnumerable()
                          group row by
                          new
                          {
                              YEAR = row.Field<int>("YEAR")
                          } into g
                          orderby g.Key.YEAR
                          select new
                          {
                              YEAR = g.Key.YEAR.ToString(),
                              D_1_COUNT = string.Empty,
                              D_5_COUNT = g.Sum(x => double.Parse(x["D_5_COUNT"].ToString())),
                              D_6_COUNT = g.Sum(x => double.Parse(x["D_6_COUNT"].ToString())),
                              D_7_COUNT = g.Sum(x => double.Parse(x["D_7_COUNT"].ToString())),

                          }).AsDataTable();
                    break;
                case FormType.Detail:
                    dt = (from row in base.FilterDataTable.AsEnumerable()
                          group row by
                          new
                          {
                              YEAR = row.Field<int>("YEAR")
                          } into g
                          orderby g.Key.YEAR
                          select new
                          {
                              YEAR = g.Key.YEAR.ToString(),
                              D_1_COUNT = string.Empty,
                              D_6_COUNT = g.Sum(x => double.Parse(x["D_6_COUNT"].ToString())),
                              D_7_COUNT = g.Sum(x => double.Parse(x["D_7_COUNT"].ToString())),
                              D_8_COUNT = g.Sum(x => double.Parse(x["D_8_COUNT"].ToString())),

                          }).AsDataTable();
                    break;
            }

            base.BeginCreateSumResult(ref dt);
        }
        public IQueryable<Table> PagerResult()
        {
            throw new NotImplementedException();
        }
    }

    public class School8 : Statisticalform, FormField
    {
        public School8(FormType Type)
            : base()
        {
            base.Table = "School8";
            base.SumHeaderColumns = 16;
            base.DetailHeaderColumns = 31;
            base.SumSql = string.Format(@"SELECT
YEAR,SEMESTER,UNIVERSITY_ID,UKIND,UTYPE,D_1_COUNT,D_2_COUNT,D_3_COUNT,
SUM(ISNULL(D_5_COUNT,0)) AS D_5_COUNT,SUM(ISNULL(D_6_COUNT,0)) AS D_6_COUNT,SUM(ISNULL(D_7_COUNT,0)) AS D_7_COUNT,SUM(ISNULL(D_8_COUNT,0)) AS D_8_COUNT,
SUM(ISNULL(D_9_COUNT,0)) AS D_9_COUNT,SUM(ISNULL(D_10_COUNT,0)) AS D_10_COUNT,SUM(ISNULL(D_11_COUNT,0)) AS D_11_COUNT,SUM(ISNULL(D_12_COUNT,0)) AS D_12_COUNT,
SUM(ISNULL(D_5_COUNT,0)+ISNULL(D_7_COUNT,0)+ISNULL(D_9_COUNT,0)+ISNULL(D_11_COUNT,0)) AS D_13_COUNT,
SUM(ISNULL(D_6_COUNT,0)+ISNULL(D_8_COUNT,0)+ISNULL(D_10_COUNT,0)+ISNULL(D_12_COUNT,0)) AS D_14_COUNT,
ACTIVE
FROM
(
	SELECT
	YEAR, SEMESTER, U.UNIVERSITY_ID, U.UNIVERSITY_KIND AS UKIND
	, CASE U.UNIVERSITY_TYPE WHEN 'Rel' THEN 'Reg' ELSE U.UNIVERSITY_TYPE END AS UTYPE	
	--S8.GENDER AS FILTER1,
	, SL.DATA_NAME AS D_1_COUNT	
	, CASE SL1.DATA_NAME WHEN '宗教研修學院' THEN '一般大學' ELSE SL1.DATA_NAME END AS D_2_COUNT
	, U.UNIVERSITY_NAME AS D_3_COUNT
	--S8.GENDER AS D_4_COUNT,
	,CASE WHEN S8.KIND = 'A' AND S8.TYPE = 'IN' THEN SUM(COUNT) END AS D_5_COUNT,
	CASE WHEN S8.KIND = 'A' AND S8.TYPE = 'IN' THEN SUM(DOLLAR) END AS D_6_COUNT,
	CASE WHEN S8.KIND = 'A' AND S8.TYPE = 'FULL' THEN SUM(COUNT) END AS D_7_COUNT,
	CASE WHEN S8.KIND = 'A' AND S8.TYPE = 'FULL' THEN SUM(DOLLAR) END AS D_8_COUNT,
	CASE WHEN S8.KIND = 'B' THEN SUM(COUNT) END AS D_9_COUNT,
	CASE WHEN S8.KIND = 'B' THEN SUM(DOLLAR) END AS D_10_COUNT,
	CASE WHEN S8.KIND = 'G' THEN SUM(COUNT) END AS D_11_COUNT,
	CASE WHEN S8.KIND = 'G' THEN SUM(DOLLAR) END AS D_12_COUNT,
	S8.ACTIVE
	FROM SYS_RPT_SCHOOL8 S8
	JOIN SYS_RPT_MST AS RM ON RM.RPT_MST_KEY = S8.RPT_MST_KEY
	JOIN SYS_B_UNIVERSITY U ON S8.UNIVERSITY_KEY = U.UNIVERSITY_KEY
	JOIN SSYS_COMBOBOX_LIST AS SL ON UPPER(U.UNIVERSITY_KIND) = SL.DATA_ID AND SL.DATA_TYPE = 'BUILD_TYPE'
	JOIN SSYS_COMBOBOX_LIST AS SL1 ON U.UNIVERSITY_TYPE = SL1.DATA_ID AND SL1.DATA_TYPE = 'UNIVERSITY_TYPE'
	WHERE U.UNIVERSITY_TYPE NOT IN ('AIR') AND U.ACTIVE = 'Y'
	GROUP BY
	YEAR, SEMESTER, U.UNIVERSITY_ID, U.UNIVERSITY_KIND, U.UNIVERSITY_TYPE
	--, S8.GENDER
	,SL.DATA_NAME, SL1.DATA_NAME, U.UNIVERSITY_NAME, S8.GENDER, S8.KIND, S8.TYPE,S8.ACTIVE
) A
GROUP BY YEAR,SEMESTER,UNIVERSITY_ID,UKIND,UTYPE,D_1_COUNT,D_2_COUNT,D_3_COUNT,ACTIVE
ORDER BY UNIVERSITY_ID, YEAR, SEMESTER");
            base.DetailSql = @"";
            base.Formtype = Type;
            base.DataBind();
        }
        public override void BeginCreateSumResult(ref DataTable dt)
        {
            switch (Formtype)
            {
                case FormType.Sum:
                    dt = (from row in base.FilterDataTable.AsEnumerable()
                          group row by
                          new
                          {
                              YEAR = row.Field<int>("YEAR"),
                              SEMESTER = row.Field<int>("SEMESTER")
                          } into g
                          orderby g.Key.YEAR
                          select new
                          {
                              YEAR = g.Key.YEAR.ToString(),
                              SEMESTER = g.Key.SEMESTER.ToString(),
                              D_1_COUNT = string.Empty,
                              D_5_COUNT = g.Sum(x => double.Parse(x["D_5_COUNT"].ToString())),
                              D_6_COUNT = g.Sum(x => double.Parse(x["D_6_COUNT"].ToString())),
                              D_7_COUNT = g.Sum(x => double.Parse(x["D_7_COUNT"].ToString())),

                          }).AsDataTable();
                    break;
                case FormType.Detail:
                    dt = (from row in base.FilterDataTable.AsEnumerable()
                          group row by
                          new
                          {
                              YEAR = row.Field<int>("YEAR")
                          } into g
                          orderby g.Key.YEAR
                          select new
                          {
                              YEAR = g.Key.YEAR.ToString(),
                              D_1_COUNT = string.Empty,
                              D_6_COUNT = g.Sum(x => double.Parse(x["D_6_COUNT"].ToString())),
                              D_7_COUNT = g.Sum(x => double.Parse(x["D_7_COUNT"].ToString())),
                              D_8_COUNT = g.Sum(x => double.Parse(x["D_8_COUNT"].ToString())),

                          }).AsDataTable();
                    break;
            }

            base.BeginCreateSumResult(ref dt);
        }
        public IQueryable<Table> PagerResult()
        {
            throw new NotImplementedException();
        }
    }

    public class School9 : Statisticalform, FormField
    {
        public School9(FormType Type)
            : base()
        {
            base.Table = "School9";
            base.SumHeaderColumns = 20;
            base.DetailHeaderColumns = 31;
            base.SumSql = string.Format(@"SELECT
YEAR,SEMESTER,UNIVERSITY_ID,UKIND,UTYPE,D_1_COUNT,D_2_COUNT,D_3_COUNT,
SUM(ISNULL(D_5_COUNT,0)) AS D_5_COUNT,SUM(ISNULL(D_6_COUNT,0)) AS D_6_COUNT,SUM(ISNULL(D_7_COUNT,0)) AS D_7_COUNT,SUM(ISNULL(D_8_COUNT,0)) AS D_8_COUNT,
SUM(ISNULL(D_9_COUNT,0)) AS D_9_COUNT,SUM(ISNULL(D_10_COUNT,0)) AS D_10_COUNT
,SUM(ISNULL(D_11_COUNT,0)) AS D_11_COUNT,SUM(ISNULL(D_12_COUNT,0)) AS D_12_COUNT
,SUM(ISNULL(D_13_COUNT,0)) AS D_13_COUNT,SUM(ISNULL(D_14_COUNT,0)) AS D_14_COUNT
,SUM(ISNULL(D_15_COUNT,0)) AS D_15_COUNT,SUM(ISNULL(D_16_COUNT,0)) AS D_16_COUNT
,SUM(ISNULL(D_5_COUNT,0)+ISNULL(D_7_COUNT,0)+ISNULL(D_9_COUNT,0)+ISNULL(D_11_COUNT,0)+ISNULL(D_13_COUNT,0)+ISNULL(D_15_COUNT,0)) AS D_17_COUNT,
SUM(ISNULL(D_6_COUNT,0)+ISNULL(D_8_COUNT,0)+ISNULL(D_10_COUNT,0)+ISNULL(D_12_COUNT,0)+ISNULL(D_14_COUNT,0)+ISNULL(D_16_COUNT,0)) AS D_18_COUNT
,ACTIVE
FROM
(
	SELECT
	YEAR, SEMESTER, U.UNIVERSITY_ID, U.UNIVERSITY_KIND AS UKIND	
	, CASE U.UNIVERSITY_TYPE WHEN 'Rel' THEN 'Reg' ELSE U.UNIVERSITY_TYPE END AS UTYPE	
	--S8.GENDER AS FILTER1,
	, SL.DATA_NAME AS D_1_COUNT	
	, CASE SL1.DATA_NAME WHEN '宗教研修學院' THEN '一般大學' ELSE SL1.DATA_NAME END AS D_2_COUNT
	, U.UNIVERSITY_NAME AS D_3_COUNT,
	--S8.GENDER AS D_4_COUNT,
	CASE WHEN S8.KIND = 'C' AND S8.TYPE = 'HEAVY' THEN SUM(COUNT) END AS D_5_COUNT,
	CASE WHEN S8.KIND = 'C' AND S8.TYPE = 'HEAVY' THEN SUM(DOLLAR) END AS D_6_COUNT,
	CASE WHEN S8.KIND = 'C' AND S8.TYPE = 'MIDDLE' THEN SUM(COUNT) END AS D_7_COUNT,
	CASE WHEN S8.KIND = 'C' AND S8.TYPE = 'MIDDLE' THEN SUM(DOLLAR) END AS D_8_COUNT,
	CASE WHEN S8.KIND = 'C' AND S8.TYPE = 'LIGHT' THEN SUM(COUNT) END AS D_9_COUNT,
	CASE WHEN S8.KIND = 'C' AND S8.TYPE = 'LIGHT' THEN SUM(DOLLAR) END AS D_10_COUNT,
	CASE WHEN S8.KIND = 'D' AND S8.TYPE = 'HEAVY' THEN SUM(COUNT) END AS D_11_COUNT,
	CASE WHEN S8.KIND = 'D' AND S8.TYPE = 'HEAVY' THEN SUM(DOLLAR) END AS D_12_COUNT,
	CASE WHEN S8.KIND = 'D' AND S8.TYPE = 'MIDDLE' THEN SUM(COUNT) END AS D_13_COUNT,
	CASE WHEN S8.KIND = 'D' AND S8.TYPE = 'MIDDLE' THEN SUM(DOLLAR) END AS D_14_COUNT,
	CASE WHEN S8.KIND = 'D' AND S8.TYPE = 'LIGHT' THEN SUM(COUNT) END AS D_15_COUNT,
	CASE WHEN S8.KIND = 'D' AND S8.TYPE = 'LIGHT' THEN SUM(DOLLAR) END AS D_16_COUNT,
	S8.ACTIVE
	FROM SYS_RPT_SCHOOL8 S8
	JOIN SYS_RPT_MST AS RM ON RM.RPT_MST_KEY = S8.RPT_MST_KEY
	JOIN SYS_B_UNIVERSITY U ON S8.UNIVERSITY_KEY = U.UNIVERSITY_KEY
	JOIN SSYS_COMBOBOX_LIST AS SL ON UPPER(U.UNIVERSITY_KIND) = SL.DATA_ID AND SL.DATA_TYPE = 'BUILD_TYPE'
	JOIN SSYS_COMBOBOX_LIST AS SL1 ON U.UNIVERSITY_TYPE = SL1.DATA_ID AND SL1.DATA_TYPE = 'UNIVERSITY_TYPE'
	WHERE U.UNIVERSITY_TYPE NOT IN ('AIR') AND U.ACTIVE = 'Y'
	GROUP BY
	YEAR, SEMESTER, U.UNIVERSITY_ID, U.UNIVERSITY_KIND, U.UNIVERSITY_TYPE
	--, S8.GENDER
	,SL.DATA_NAME, SL1.DATA_NAME, U.UNIVERSITY_NAME, S8.GENDER, S8.KIND, S8.TYPE,S8.ACTIVE
) A
GROUP BY YEAR,SEMESTER,UNIVERSITY_ID,UKIND,UTYPE,D_1_COUNT,D_2_COUNT,D_3_COUNT,ACTIVE
ORDER BY UNIVERSITY_ID, YEAR, SEMESTER");
            base.DetailSql = @"";
            base.Formtype = Type;
            base.DataBind();
        }
        public override void BeginCreateSumResult(ref DataTable dt)
        {
            switch (Formtype)
            {
                case FormType.Sum:
                    dt = (from row in base.FilterDataTable.AsEnumerable()
                          group row by
                          new
                          {
                              YEAR = row.Field<int>("YEAR"),
                              SEMESTER = row.Field<int>("SEMESTER")
                          } into g
                          orderby g.Key.YEAR
                          select new
                          {
                              YEAR = g.Key.YEAR.ToString(),
                              SEMESTER = g.Key.SEMESTER.ToString(),
                              D_1_COUNT = string.Empty,
                              D_5_COUNT = g.Sum(x => double.Parse(x["D_5_COUNT"].ToString())),
                              D_6_COUNT = g.Sum(x => double.Parse(x["D_6_COUNT"].ToString())),
                              D_7_COUNT = g.Sum(x => double.Parse(x["D_7_COUNT"].ToString())),

                          }).AsDataTable();
                    break;
                case FormType.Detail:
                    dt = (from row in base.FilterDataTable.AsEnumerable()
                          group row by
                          new
                          {
                              YEAR = row.Field<int>("YEAR")
                          } into g
                          orderby g.Key.YEAR
                          select new
                          {
                              YEAR = g.Key.YEAR.ToString(),
                              D_1_COUNT = string.Empty,
                              D_6_COUNT = g.Sum(x => double.Parse(x["D_6_COUNT"].ToString())),
                              D_7_COUNT = g.Sum(x => double.Parse(x["D_7_COUNT"].ToString())),
                              D_8_COUNT = g.Sum(x => double.Parse(x["D_8_COUNT"].ToString())),

                          }).AsDataTable();
                    break;
            }

            base.BeginCreateSumResult(ref dt);
        }
        public IQueryable<Table> PagerResult()
        {
            throw new NotImplementedException();
        }
    }

    public class School10 : Statisticalform, FormField
    {
        public School10(FormType Type)
            : base()
        {
            base.Table = "School10";
            base.SumHeaderColumns = 14;
            base.DetailHeaderColumns = 31;
            base.SumSql = string.Format(@"SELECT
YEAR,SEMESTER,UNIVERSITY_ID,UKIND,UTYPE,D_1_COUNT,D_2_COUNT,D_3_COUNT,
SUM(ISNULL(D_5_COUNT,0)) AS D_5_COUNT,SUM(ISNULL(D_6_COUNT,0)) AS D_6_COUNT
,SUM(ISNULL(D_7_COUNT,0)) AS D_7_COUNT,SUM(ISNULL(D_8_COUNT,0)) AS D_8_COUNT,
SUM(ISNULL(D_9_COUNT,0)) AS D_9_COUNT,SUM(ISNULL(D_10_COUNT,0)) AS D_10_COUNT
,SUM(ISNULL(D_5_COUNT,0)+ISNULL(D_7_COUNT,0)+ISNULL(D_9_COUNT,0)) AS D_11_COUNT,
SUM(ISNULL(D_6_COUNT,0)+ISNULL(D_8_COUNT,0)+ISNULL(D_10_COUNT,0)) AS D_12_COUNT,
ACTIVE
FROM
(
	SELECT
	YEAR, SEMESTER, U.UNIVERSITY_ID, U.UNIVERSITY_KIND AS UKIND
	, CASE U.UNIVERSITY_TYPE WHEN 'Rel' THEN 'Reg' ELSE U.UNIVERSITY_TYPE END AS UTYPE
	--S8.GENDER AS FILTER1,
	, SL.DATA_NAME AS D_1_COUNT
	, CASE SL1.DATA_NAME WHEN '宗教研修學院' THEN '一般大學' ELSE SL1.DATA_NAME END AS D_2_COUNT	
	, U.UNIVERSITY_NAME AS D_3_COUNT,
	--S8.GENDER AS D_4_COUNT,
	CASE WHEN S8.KIND = 'E' THEN SUM(COUNT) END AS D_5_COUNT,
	CASE WHEN S8.KIND = 'E' THEN SUM(DOLLAR) END AS D_6_COUNT,
	CASE WHEN S8.KIND = 'F' THEN SUM(COUNT) END AS D_7_COUNT,
	CASE WHEN S8.KIND = 'F' THEN SUM(DOLLAR) END AS D_8_COUNT,
	CASE WHEN S8.KIND = 'H' THEN SUM(COUNT) END AS D_9_COUNT,
	CASE WHEN S8.KIND = 'H' THEN SUM(DOLLAR) END AS D_10_COUNT,
	S8.ACTIVE
	FROM SYS_RPT_SCHOOL8 S8
	JOIN SYS_RPT_MST AS RM ON RM.RPT_MST_KEY = S8.RPT_MST_KEY
	JOIN SYS_B_UNIVERSITY U ON S8.UNIVERSITY_KEY = U.UNIVERSITY_KEY
	JOIN SSYS_COMBOBOX_LIST AS SL ON UPPER(U.UNIVERSITY_KIND) = SL.DATA_ID AND SL.DATA_TYPE = 'BUILD_TYPE'
	JOIN SSYS_COMBOBOX_LIST AS SL1 ON U.UNIVERSITY_TYPE = SL1.DATA_ID AND SL1.DATA_TYPE = 'UNIVERSITY_TYPE'
	WHERE U.UNIVERSITY_TYPE NOT IN ('AIR') AND U.ACTIVE = 'Y'
	GROUP BY
	YEAR, SEMESTER, U.UNIVERSITY_ID, U.UNIVERSITY_KIND, U.UNIVERSITY_TYPE
	--, S8.GENDER
	,SL.DATA_NAME, SL1.DATA_NAME, U.UNIVERSITY_NAME, S8.GENDER, S8.KIND, S8.TYPE,S8.ACTIVE
) A
GROUP BY YEAR,SEMESTER,UNIVERSITY_ID,UKIND,UTYPE,D_1_COUNT,D_2_COUNT,D_3_COUNT,ACTIVE
ORDER BY UNIVERSITY_ID, YEAR, SEMESTER");
            base.DetailSql = @"";
            base.Formtype = Type;
            base.DataBind();
        }
        public override void BeginCreateSumResult(ref DataTable dt)
        {
            switch (Formtype)
            {
                case FormType.Sum:
                    dt = (from row in base.FilterDataTable.AsEnumerable()
                          group row by
                          new
                          {
                              YEAR = row.Field<int>("YEAR"),
                              SEMESTER = row.Field<int>("SEMESTER")
                          } into g
                          orderby g.Key.YEAR
                          select new
                          {
                              YEAR = g.Key.YEAR.ToString(),
                              SEMESTER = g.Key.SEMESTER.ToString(),
                              D_1_COUNT = string.Empty,
                              D_5_COUNT = g.Sum(x => double.Parse(x["D_5_COUNT"].ToString())),
                              D_6_COUNT = g.Sum(x => double.Parse(x["D_6_COUNT"].ToString())),
                              D_7_COUNT = g.Sum(x => double.Parse(x["D_7_COUNT"].ToString())),

                          }).AsDataTable();
                    break;
                case FormType.Detail:
                    dt = (from row in base.FilterDataTable.AsEnumerable()
                          group row by
                          new
                          {
                              YEAR = row.Field<int>("YEAR")
                          } into g
                          orderby g.Key.YEAR
                          select new
                          {
                              YEAR = g.Key.YEAR.ToString(),
                              D_1_COUNT = string.Empty,
                              D_6_COUNT = g.Sum(x => double.Parse(x["D_6_COUNT"].ToString())),
                              D_7_COUNT = g.Sum(x => double.Parse(x["D_7_COUNT"].ToString())),
                              D_8_COUNT = g.Sum(x => double.Parse(x["D_8_COUNT"].ToString())),

                          }).AsDataTable();
                    break;
            }

            base.BeginCreateSumResult(ref dt);
        }
        public IQueryable<Table> PagerResult()
        {
            throw new NotImplementedException();
        }
    }

    public class School11 : Statisticalform, FormField
    {
        public School11(FormType Type)
            : base()
        {
            base.Table = "School11";
            base.SumHeaderColumns = 9;
            base.DetailHeaderColumns = 31;
            base.SumSql = string.Format(@"SELECT
YEAR, U.UNIVERSITY_ID, U.UNIVERSITY_KIND AS UKIND
, CASE U.UNIVERSITY_TYPE WHEN 'Rel' THEN 'Reg' ELSE U.UNIVERSITY_TYPE END AS UTYPE	
--,ISNULL(S9.GENDER,'') AS FILTER1
, SL.DATA_NAME AS D_1_COUNT
, CASE SL1.DATA_NAME WHEN '宗教研修學院' THEN '一般大學' ELSE SL1.DATA_NAME END AS D_2_COUNT
,U.UNIVERSITY_NAME AS D_3_COUNT
--,ISNULL(SL3.DATA_NAME,'該期未蒐集') AS D_4_COUNT
,SUM(COUNT) AS D_5_COUNT
,SUM(MOE_DOLLAR) AS D_6_COUNT
,SUM(SCHOOL_DOLLAR) AS D_7_COUNT
,SUM(MOE_DOLLAR + SCHOOL_DOLLAR) AS D_8_COUNT
,S9.ACTIVE
FROM SYS_RPT_SCHOOL9 AS S9
JOIN SYS_RPT_MST AS RM ON RM.RPT_MST_KEY = S9.RPT_MST_KEY
JOIN SYS_B_UNIVERSITY U ON S9.UNIVERSITY_KEY = U.UNIVERSITY_KEY
JOIN SSYS_COMBOBOX_LIST AS SL ON UPPER(U.UNIVERSITY_KIND) = SL.DATA_ID AND SL.DATA_TYPE = 'BUILD_TYPE'
JOIN SSYS_COMBOBOX_LIST AS SL1 ON U.UNIVERSITY_TYPE = SL1.DATA_ID AND SL1.DATA_TYPE = 'UNIVERSITY_TYPE'
JOIN SSYS_COMBOBOX_LIST AS SL2 ON S9.MEASURES_KIND = SL2.DATA_ID AND SL2.DATA_TYPE = 'SCHOOL9'
LEFT JOIN SSYS_COMBOBOX_LIST AS SL3 ON S9.GENDER = SL3.DATA_ID AND SL3.DATA_TYPE = 'GENDER'
WHERE U.UNIVERSITY_TYPE NOT IN ('Air') AND S9.MEASURES_KIND = 'A' AND U.ACTIVE = 'Y'
GROUP BY
YEAR, U.UNIVERSITY_ID, U.UNIVERSITY_KIND, U.UNIVERSITY_TYPE, SL.DATA_NAME, 
SL1.DATA_NAME, U.UNIVERSITY_NAME, SL2.DATA_NAME
--,SL3.DATA_NAME,S9.GENDER
,S9.MEASURES_KIND,S9.ACTIVE
ORDER BY UNIVERSITY_ID,YEAR--,S9.GENDER DESC");
            base.DetailSql = @"SELECT
YEAR, U.UNIVERSITY_ID, U.UNIVERSITY_KIND AS UKIND
, CASE U.UNIVERSITY_TYPE WHEN 'Rel' THEN 'Reg' ELSE U.UNIVERSITY_TYPE END AS UTYPE	
,ISNULL(S9.GENDER,'') AS FILTER1
, SL.DATA_NAME AS D_1_COUNT
, CASE SL1.DATA_NAME WHEN '宗教研修學院' THEN '一般大學' ELSE SL1.DATA_NAME END AS D_2_COUNT
,U.UNIVERSITY_NAME AS D_3_COUNT
,ISNULL(SL3.DATA_NAME,'該期未蒐集') AS D_4_COUNT
,SUM(COUNT) AS D_5_COUNT
,SUM(MOE_DOLLAR) AS D_6_COUNT
,SUM(SCHOOL_DOLLAR) AS D_7_COUNT
,SUM(MOE_DOLLAR + SCHOOL_DOLLAR) AS D_8_COUNT
,S9.ACTIVE
FROM SYS_RPT_SCHOOL9 AS S9
JOIN SYS_RPT_MST AS RM ON RM.RPT_MST_KEY = S9.RPT_MST_KEY
JOIN SYS_B_UNIVERSITY U ON S9.UNIVERSITY_KEY = U.UNIVERSITY_KEY
JOIN SSYS_COMBOBOX_LIST AS SL ON UPPER(U.UNIVERSITY_KIND) = SL.DATA_ID AND SL.DATA_TYPE = 'BUILD_TYPE'
JOIN SSYS_COMBOBOX_LIST AS SL1 ON U.UNIVERSITY_TYPE = SL1.DATA_ID AND SL1.DATA_TYPE = 'UNIVERSITY_TYPE'
JOIN SSYS_COMBOBOX_LIST AS SL2 ON S9.MEASURES_KIND = SL2.DATA_ID AND SL2.DATA_TYPE = 'SCHOOL9'
LEFT JOIN SSYS_COMBOBOX_LIST AS SL3 ON S9.GENDER = SL3.DATA_ID AND SL3.DATA_TYPE = 'GENDER'
WHERE U.UNIVERSITY_TYPE NOT IN ('Air') AND U.ACTIVE = 'Y' AND S9.MEASURES_KIND = 'A'
GROUP BY
YEAR, U.UNIVERSITY_ID, U.UNIVERSITY_KIND, U.UNIVERSITY_TYPE, SL.DATA_NAME, 
SL1.DATA_NAME, U.UNIVERSITY_NAME, SL2.DATA_NAME,SL3.DATA_NAME,S9.GENDER,S9.MEASURES_KIND,S9.ACTIVE
ORDER BY UNIVERSITY_ID,YEAR,S9.GENDER DESC";
            base.Formtype = Type;
            base.DataBind();
        }
        public override void BeginCreateSumResult(ref DataTable dt)
        {
            switch (Formtype)
            {
                case FormType.Sum:
                    dt = (from row in base.FilterDataTable.AsEnumerable()
                          group row by
                          new
                          {
                              YEAR = row.Field<int>("YEAR")
                          } into g
                          orderby g.Key.YEAR
                          select new
                          {
                              YEAR = g.Key.YEAR.ToString(),
                              D_1_COUNT = string.Empty,
                              D_5_COUNT = g.Sum(x => double.Parse(x["D_5_COUNT"].ToString())),
                              D_6_COUNT = g.Sum(x => double.Parse(x["D_6_COUNT"].ToString())),
                              D_7_COUNT = g.Sum(x => double.Parse(x["D_7_COUNT"].ToString())),
                              D_8_COUNT = g.Sum(x => double.Parse(x["D_8_COUNT"].ToString()))
                          }).AsDataTable();
                    break;
                case FormType.Detail:
                    break;
            }

            base.BeginCreateSumResult(ref dt);
        }
        public IQueryable<Table> PagerResult()
        {
            throw new NotImplementedException();
        }
    }
    //大專校院弱勢學生助學計畫之其他助學措施
    public class School11_1 : Statisticalform, FormField
    {
        public School11_1(FormType Type)
            : base()
        {
            base.Table = "School11_1";
            base.SumHeaderColumns = 9;
            base.DetailHeaderColumns = 31;
            base.SumSql = string.Format(@"SELECT 
YEAR, UNIVERSITY_ID, UKIND, UTYPE
,D_1_COUNT,D_2_COUNT,D_3_COUNT
,SUM(ISNULL(D_6_COUNT,0)) AS D_6_COUNT
,SUM(ISNULL(D_7_COUNT,0)) AS D_7_COUNT
,SUM(ISNULL(D_8_COUNT,0)) AS D_8_COUNT
,SUM(ISNULL(D_9_COUNT,0)) AS D_9_COUNT
,SUM(ISNULL(D_10_COUNT,0)) AS D_10_COUNT
,SUM(ISNULL(D_11_COUNT,0)) AS D_11_COUNT
,SUM(ISNULL(D_12_COUNT,0)) AS D_12_COUNT
,SUM(ISNULL(D_13_COUNT,0)) AS D_13_COUNT
,SUM(ISNULL(D_14_COUNT,0)) AS D_14_COUNT
,SUM(ISNULL(D_15_COUNT,0)) AS D_15_COUNT
,ACTIVE
FROM
(
	SELECT
	YEAR, U.UNIVERSITY_ID, U.UNIVERSITY_KIND AS UKIND, CASE U.UNIVERSITY_TYPE WHEN 'Rel' THEN 'Reg' ELSE U.UNIVERSITY_TYPE END AS UTYPE
	, SL.DATA_NAME AS D_1_COUNT
	, CASE SL1.DATA_NAME WHEN '宗教研修學院' THEN '一般大學' ELSE SL1.DATA_NAME END AS D_2_COUNT
	,U.UNIVERSITY_NAME AS D_3_COUNT
	,CASE WHEN S9.MEASURES_KIND = 'B' THEN SUM(COUNT) END AS D_6_COUNT
	,CASE WHEN S9.MEASURES_KIND = 'B' THEN SUM(MOE_DOLLAR + SCHOOL_DOLLAR) END AS D_7_COUNT
	,CASE WHEN S9.MEASURES_KIND = 'C' THEN SUM(COUNT) END AS D_8_COUNT
	,CASE WHEN S9.MEASURES_KIND = 'C' THEN SUM(MOE_DOLLAR + SCHOOL_DOLLAR) END AS D_9_COUNT
	,CASE WHEN S9.MEASURES_KIND = 'D' THEN SUM(COUNT) END AS D_10_COUNT
	,CASE WHEN S9.MEASURES_KIND = 'D' THEN SUM(MOE_DOLLAR + SCHOOL_DOLLAR) END AS D_11_COUNT
	,CASE WHEN S9.MEASURES_KIND = 'E' THEN SUM(COUNT) END AS D_12_COUNT
	,CASE WHEN S9.MEASURES_KIND = 'E' THEN SUM(MOE_DOLLAR + SCHOOL_DOLLAR) END AS D_13_COUNT
	,CASE WHEN S9.MEASURES_KIND = 'F' THEN SUM(COUNT) END AS D_14_COUNT
	,CASE WHEN S9.MEASURES_KIND = 'F' THEN SUM(MOE_DOLLAR + SCHOOL_DOLLAR) END AS D_15_COUNT
	,S9.ACTIVE
	FROM SYS_RPT_SCHOOL9 AS S9
	JOIN SYS_RPT_MST AS RM ON RM.RPT_MST_KEY = S9.RPT_MST_KEY
	JOIN SYS_B_UNIVERSITY U ON S9.UNIVERSITY_KEY = U.UNIVERSITY_KEY
	JOIN SSYS_COMBOBOX_LIST AS SL ON UPPER(U.UNIVERSITY_KIND) = SL.DATA_ID AND SL.DATA_TYPE = 'BUILD_TYPE'
	JOIN SSYS_COMBOBOX_LIST AS SL1 ON U.UNIVERSITY_TYPE = SL1.DATA_ID AND SL1.DATA_TYPE = 'UNIVERSITY_TYPE'
	JOIN SSYS_COMBOBOX_LIST AS SL2 ON S9.MEASURES_KIND = SL2.DATA_ID AND SL2.DATA_TYPE = 'SCHOOL9'
	LEFT JOIN SSYS_COMBOBOX_LIST AS SL3 ON S9.GENDER = SL3.DATA_ID AND SL3.DATA_TYPE = 'GENDER'
	WHERE U.UNIVERSITY_TYPE NOT IN ('Air') AND U.ACTIVE = 'Y' AND S9.MEASURES_KIND NOT IN ('A')
	GROUP BY
	YEAR, U.UNIVERSITY_ID, U.UNIVERSITY_KIND, U.UNIVERSITY_TYPE, S9.MEASURES_KIND, SL.DATA_NAME
	, SL1.DATA_NAME,U.UNIVERSITY_NAME,S9.ACTIVE
)A
GROUP BY
YEAR, UNIVERSITY_ID, UKIND, UTYPE,D_1_COUNT,D_2_COUNT,D_3_COUNT,ACTIVE
ORDER BY UNIVERSITY_ID,YEAR");
            base.DetailSql = @"SELECT
YEAR, U.UNIVERSITY_ID, U.UNIVERSITY_KIND AS UKIND
, CASE U.UNIVERSITY_TYPE WHEN 'Rel' THEN 'Reg' ELSE U.UNIVERSITY_TYPE END AS UTYPE	
,ISNULL(S9.GENDER,'') AS FILTER1, S9.MEASURES_KIND AS FILTER2
, SL.DATA_NAME AS D_1_COUNT
, CASE SL1.DATA_NAME WHEN '宗教研修學院' THEN '一般大學' ELSE SL1.DATA_NAME END AS D_2_COUNT
,U.UNIVERSITY_NAME AS D_3_COUNT
,ISNULL(SL3.DATA_NAME,'該期未蒐集') AS D_4_COUNT
,SL2.DATA_NAME AS D_5_COUNT
,SUM(COUNT) AS D_6_COUNT
,SUM(MOE_DOLLAR) AS D_7_COUNT
,SUM(SCHOOL_DOLLAR) AS D_8_COUNT
,SUM(MOE_DOLLAR + SCHOOL_DOLLAR) AS D_9_COUNT
,S9.ACTIVE
FROM SYS_RPT_SCHOOL9 AS S9
JOIN SYS_RPT_MST AS RM ON RM.RPT_MST_KEY = S9.RPT_MST_KEY
JOIN SYS_B_UNIVERSITY U ON S9.UNIVERSITY_KEY = U.UNIVERSITY_KEY
JOIN SSYS_COMBOBOX_LIST AS SL ON UPPER(U.UNIVERSITY_KIND) = SL.DATA_ID AND SL.DATA_TYPE = 'BUILD_TYPE'
JOIN SSYS_COMBOBOX_LIST AS SL1 ON U.UNIVERSITY_TYPE = SL1.DATA_ID AND SL1.DATA_TYPE = 'UNIVERSITY_TYPE'
JOIN SSYS_COMBOBOX_LIST AS SL2 ON S9.MEASURES_KIND = SL2.DATA_ID AND SL2.DATA_TYPE = 'SCHOOL9'
LEFT JOIN SSYS_COMBOBOX_LIST AS SL3 ON S9.GENDER = SL3.DATA_ID AND SL3.DATA_TYPE = 'GENDER'
WHERE U.UNIVERSITY_TYPE NOT IN ('Air') AND U.ACTIVE = 'Y' AND S9.MEASURES_KIND NOT IN ('A')
GROUP BY
YEAR, U.UNIVERSITY_ID, U.UNIVERSITY_KIND, U.UNIVERSITY_TYPE, SL.DATA_NAME, 
SL1.DATA_NAME, U.UNIVERSITY_NAME, SL2.DATA_NAME,SL3.DATA_NAME,S9.GENDER,S9.MEASURES_KIND,S9.ACTIVE
ORDER BY UNIVERSITY_ID,YEAR,S9.GENDER DESC";
            base.Formtype = Type;
            base.DataBind();
        }
        public override void BeginCreateSumResult(ref DataTable dt)
        {
            switch (Formtype)
            {
                case FormType.Sum:
                    dt = (from row in base.FilterDataTable.AsEnumerable()
                          group row by
                          new
                          {
                              YEAR = row.Field<int>("YEAR")
                          } into g
                          orderby g.Key.YEAR
                          select new
                          {
                              YEAR = g.Key.YEAR.ToString(),
                              D_1_COUNT = string.Empty,
                              D_5_COUNT = g.Sum(x => double.Parse(x["D_5_COUNT"].ToString())),
                              D_6_COUNT = g.Sum(x => double.Parse(x["D_6_COUNT"].ToString())),
                              D_7_COUNT = g.Sum(x => double.Parse(x["D_7_COUNT"].ToString())),
                              D_8_COUNT = g.Sum(x => double.Parse(x["D_8_COUNT"].ToString()))
                          }).AsDataTable();
                    break;
                case FormType.Detail:
                    break;
            }

            base.BeginCreateSumResult(ref dt);
        }
        public IQueryable<Table> PagerResult()
        {
            throw new NotImplementedException();
        }
    }

    //17.配合大專校院弱勢學生助學計畫之其他助學措施統計表-以「經費類別」統計
    public class 配合大專校院弱勢學生助學計畫之其他助學措施統計表_以經費類別統計 : Statisticalform, FormField
    {
        public 配合大專校院弱勢學生助學計畫之其他助學措施統計表_以經費類別統計(FormType Type)
            : base()
        {
            base.Table = "配合大專校院弱勢學生助學計畫之其他助學措施統計表_以經費類別統計";
            base.SumHeaderColumns = 20;
            base.DetailHeaderColumns = 31;
            base.SumSql = string.Format(@"SELECT 
YEAR, UNIVERSITY_ID, UKIND, UTYPE,ISNULL(GENDER,'') AS FILTER1
,D_1_COUNT,D_2_COUNT,D_3_COUNT
,ISNULL(D_5_COUNT,'該期未蒐集') AS D_5_COUNT
,SUM(ISNULL(D_6_COUNT,0)) AS D_6_COUNT
,SUM(ISNULL(D_7_COUNT,0)) AS D_7_COUNT
,SUM(ISNULL(D_8_COUNT,0)) AS D_8_COUNT
,SUM(ISNULL(D_9_COUNT,0)) AS D_9_COUNT
,SUM(ISNULL(D_10_COUNT,0)) AS D_10_COUNT
,SUM(ISNULL(D_11_COUNT,0)) AS D_11_COUNT
,SUM(ISNULL(D_12_COUNT,0)) AS D_12_COUNT
,SUM(ISNULL(D_13_COUNT,0)) AS D_13_COUNT
,SUM(ISNULL(D_14_COUNT,0)) AS D_14_COUNT
,SUM(ISNULL(D_15_COUNT,0)) AS D_15_COUNT
,SUM(ISNULL(D_16_COUNT,0)) AS D_16_COUNT
,SUM(ISNULL(D_17_COUNT,0)) AS D_17_COUNT
,SUM(ISNULL(D_18_COUNT,0)) AS D_18_COUNT
,SUM(ISNULL(D_19_COUNT,0)) AS D_19_COUNT
,SUM(ISNULL(D_20_COUNT,0)) AS D_20_COUNT
,ACTIVE
FROM
(
	SELECT
	YEAR, U.UNIVERSITY_ID, U.UNIVERSITY_KIND AS UKIND	
	, CASE U.UNIVERSITY_TYPE WHEN 'Rel' THEN 'Reg' ELSE U.UNIVERSITY_TYPE END AS UTYPE
	, S9.GENDER
	, SL.DATA_NAME AS D_1_COUNT
	, CASE SL1.DATA_NAME WHEN '宗教研修學院' THEN '一般大學' ELSE SL1.DATA_NAME END AS D_2_COUNT
	,U.UNIVERSITY_NAME AS D_3_COUNT	
	,SL3.DATA_NAME AS D_5_COUNT
	,CASE WHEN S9.MEASURES_KIND = 'B' THEN SUM(MOE_DOLLAR) END AS D_6_COUNT
	,CASE WHEN S9.MEASURES_KIND = 'B' THEN SUM(SCHOOL_DOLLAR) END AS D_7_COUNT
	,CASE WHEN S9.MEASURES_KIND = 'B' THEN SUM(COUNT) END AS D_8_COUNT
	,CASE WHEN S9.MEASURES_KIND = 'C' THEN SUM(MOE_DOLLAR) END AS D_9_COUNT
	,CASE WHEN S9.MEASURES_KIND = 'C' THEN SUM(SCHOOL_DOLLAR) END AS D_10_COUNT
	,CASE WHEN S9.MEASURES_KIND = 'C' THEN SUM(COUNT) END AS D_11_COUNT
	,CASE WHEN S9.MEASURES_KIND = 'D' THEN SUM(MOE_DOLLAR) END AS D_12_COUNT
	,CASE WHEN S9.MEASURES_KIND = 'D' THEN SUM(SCHOOL_DOLLAR) END AS D_13_COUNT
	,CASE WHEN S9.MEASURES_KIND = 'D' THEN SUM(COUNT) END AS D_14_COUNT
	,CASE WHEN S9.MEASURES_KIND = 'E' THEN SUM(MOE_DOLLAR) END AS D_15_COUNT
	,CASE WHEN S9.MEASURES_KIND = 'E' THEN SUM(SCHOOL_DOLLAR) END AS D_16_COUNT
	,CASE WHEN S9.MEASURES_KIND = 'E' THEN SUM(COUNT) END AS D_17_COUNT
	,CASE WHEN S9.MEASURES_KIND = 'F' THEN SUM(MOE_DOLLAR) END AS D_18_COUNT
	,CASE WHEN S9.MEASURES_KIND = 'F' THEN SUM(SCHOOL_DOLLAR) END AS D_19_COUNT
	,CASE WHEN S9.MEASURES_KIND = 'F' THEN SUM(COUNT) END AS D_20_COUNT
	,S9.ACTIVE
	FROM SYS_RPT_SCHOOL9 AS S9
	JOIN SYS_RPT_MST AS RM ON RM.RPT_MST_KEY = S9.RPT_MST_KEY
	JOIN SYS_B_UNIVERSITY U ON S9.UNIVERSITY_KEY = U.UNIVERSITY_KEY
	JOIN SSYS_COMBOBOX_LIST AS SL ON UPPER(U.UNIVERSITY_KIND) = SL.DATA_ID AND SL.DATA_TYPE = 'BUILD_TYPE'
	JOIN SSYS_COMBOBOX_LIST AS SL1 ON U.UNIVERSITY_TYPE = SL1.DATA_ID AND SL1.DATA_TYPE = 'UNIVERSITY_TYPE'
	JOIN SSYS_COMBOBOX_LIST AS SL2 ON S9.MEASURES_KIND = SL2.DATA_ID AND SL2.DATA_TYPE = 'SCHOOL9'
	LEFT JOIN SSYS_COMBOBOX_LIST AS SL3 ON S9.GENDER = SL3.DATA_ID AND SL3.DATA_TYPE = 'GENDER'
	WHERE U.UNIVERSITY_TYPE NOT IN ('Air') AND U.ACTIVE = 'Y' AND S9.MEASURES_KIND NOT IN ('A')
	GROUP BY
	YEAR, U.UNIVERSITY_ID, U.UNIVERSITY_KIND, U.UNIVERSITY_TYPE, S9.MEASURES_KIND, SL.DATA_NAME
	, SL1.DATA_NAME,U.UNIVERSITY_NAME,s9.GENDER,SL3.DATA_NAME,S9.ACTIVE
)A
GROUP BY
YEAR, UNIVERSITY_ID, UKIND,GENDER, UTYPE,D_1_COUNT,D_2_COUNT,D_3_COUNT,D_5_COUNT,ACTIVE
ORDER BY UNIVERSITY_ID,YEAR,GENDER DESC");
            base.DetailSql = @"";
            base.Formtype = Type;
            base.DataBind();
        }
        public override void BeginCreateSumResult(ref DataTable dt)
        {
            switch (Formtype)
            {
                case FormType.Sum:
                    dt = (from row in base.FilterDataTable.AsEnumerable()
                          group row by
                          new
                          {
                              YEAR = row.Field<int>("YEAR")
                          } into g
                          orderby g.Key.YEAR
                          select new
                          {
                              YEAR = g.Key.YEAR.ToString(),
                              D_1_COUNT = string.Empty,
                              D_6_COUNT = g.Sum(x => double.Parse(x["D_6_COUNT"].ToString())),
                              D_7_COUNT = g.Sum(x => double.Parse(x["D_7_COUNT"].ToString())),
                              D_8_COUNT = g.Sum(x => double.Parse(x["D_8_COUNT"].ToString()))
                          }).AsDataTable();
                    break;
                case FormType.Detail:
                    break;
            }

            base.BeginCreateSumResult(ref dt);
        }
        public IQueryable<Table> PagerResult()
        {
            throw new NotImplementedException();
        }
    }

    public class School12 : Statisticalform, FormField
    {
        public School12(FormType Type)
            : base()
        {
            base.Table = "School12";
            base.SumHeaderColumns = 9;
            base.DetailHeaderColumns = 31;
            base.SumSql = string.Format(@"SELECT 
YEAR,UNIVERSITY_ID,UKIND,UTYPE,D_1_COUNT,D_2_COUNT,D_3_COUNT,
SUM(ISNULL(D_4_COUNT,0)) AS D_4_COUNT,
SUM(ISNULL(D_5_COUNT,0)) AS D_5_COUNT,
SUM(ISNULL(D_6_COUNT,0)) AS D_6_COUNT,
SUM(ISNULL(D_7_COUNT,0)) AS D_7_COUNT,
SUM(ISNULL(D_8_COUNT,0)) AS D_8_COUNT,
ACTIVE
FROM
(
	SELECT
	YEAR, SEMESTER, U.UNIVERSITY_ID, U.UNIVERSITY_KIND AS UKIND
	, CASE U.UNIVERSITY_TYPE WHEN 'Rel' THEN 'Reg' ELSE U.UNIVERSITY_TYPE END AS UTYPE		
	, SL.DATA_NAME AS D_1_COUNT	
	, CASE SL1.DATA_NAME WHEN '宗教研修學院' THEN '一般大學' ELSE SL1.DATA_NAME END AS D_2_COUNT
	, U.UNIVERSITY_NAME AS D_3_COUNT,
	CASE WHEN S10.IS_CREDIT_POINT = 'Y' THEN SUM(CLASS) END AS D_4_COUNT,
	CASE WHEN S10.IS_CREDIT_POINT = 'Y' THEN SUM(CREDIT_POINT) END AS D_5_COUNT,
	CASE WHEN S10.IS_CREDIT_POINT = 'Y' THEN SUM(COUNT) END AS D_6_COUNT,
	CASE WHEN S10.IS_CREDIT_POINT = 'N' THEN SUM(CLASS) END AS D_7_COUNT,
	CASE WHEN S10.IS_CREDIT_POINT = 'N' THEN SUM(COUNT) END AS D_8_COUNT,
	S10.ACTIVE
	FROM SYS_RPT_SCHOOL10 AS S10
	JOIN SYS_RPT_MST AS RM ON RM.RPT_MST_KEY = S10.RPT_MST_KEY
	JOIN SYS_B_UNIVERSITY U ON S10.UNIVERSITY_KEY = U.UNIVERSITY_KEY
	JOIN SSYS_COMBOBOX_LIST AS SL ON UPPER(U.UNIVERSITY_KIND) = SL.DATA_ID AND SL.DATA_TYPE = 'BUILD_TYPE'
	JOIN SSYS_COMBOBOX_LIST AS SL1 ON U.UNIVERSITY_TYPE = SL1.DATA_ID AND SL1.DATA_TYPE = 'UNIVERSITY_TYPE'
	WHERE U.UNIVERSITY_TYPE NOT IN ('AIR') AND U.ACTIVE = 'Y'
	GROUP BY
	YEAR, SEMESTER, U.UNIVERSITY_ID, U.UNIVERSITY_KIND, U.UNIVERSITY_TYPE, SL.DATA_NAME, 
	SL1.DATA_NAME, U.UNIVERSITY_NAME,IS_CREDIT_POINT,S10.ACTIVE
) A
GROUP BY
YEAR,UNIVERSITY_ID,UKIND,UTYPE,D_1_COUNT,D_2_COUNT,D_3_COUNT,ACTIVE
ORDER BY UNIVERSITY_ID,YEAR");
            base.DetailSql = @"";
            base.Formtype = Type;
            base.DataBind();
        }
        public override void BeginCreateSumResult(ref DataTable dt)
        {
            switch (Formtype)
            {
                case FormType.Sum:
                    dt = (from row in base.FilterDataTable.AsEnumerable()
                          group row by
                          new
                          {
                              YEAR = row.Field<int>("YEAR")
                          } into g
                          orderby g.Key.YEAR
                          select new
                          {
                              YEAR = g.Key.YEAR.ToString(),
                              D_1_COUNT = string.Empty,
                              D_4_COUNT = g.Sum(x => double.Parse(x["D_4_COUNT"].ToString())),
                              D_5_COUNT = g.Sum(x => double.Parse(x["D_5_COUNT"].ToString())),
                              D_6_COUNT = g.Sum(x => double.Parse(x["D_6_COUNT"].ToString())),
                              D_7_COUNT = g.Sum(x => double.Parse(x["D_7_COUNT"].ToString())),
                              D_8_COUNT = g.Sum(x => double.Parse(x["D_8_COUNT"].ToString()))
                          }).AsDataTable();
                    break;
                case FormType.Detail:
                    break;
            }

            base.BeginCreateSumResult(ref dt);
        }
        public IQueryable<Table> PagerResult()
        {
            throw new NotImplementedException();
        }
    }

    public class 開設全外語授課之院_系所_學位學程 : Statisticalform, FormField
    {
        public 開設全外語授課之院_系所_學位學程(FormType Type)
            : base()
        {
            base.Table = "開設全外語授課之院_系所_學位學程";
            base.SumHeaderColumns = 15;
            base.DetailHeaderColumns = 31;
            base.SumSql = string.Format(@"SELECT
TOP11.YEAR, TOP11.UNIVERSITY_ID, TOP11.UKIND, TOP11.UTYPE
,TOP11.D_1_COUNT, TOP11.D_2_COUNT, TOP11.D_3_COUNT
,TOP11.COLLAGE_NAME AS D_4_COUNT
,TOP11.DEPARTMENT_NAME AS D_5_COUNT
,TOP11.HEIP_EDU_SYSTEM AS DEP_DET_TYPE
,TOP11.HEIP_EDU_SYSTEM_NAME AS D_6_COUNT
,TOP11.LANGUAGE_OF_TEACHING AS D_7_COUNT
,TOP11.STATE1 AS D_8_COUNT
,TOP11.STATE2 AS D_9_COUNT
,TOP11.STATE3 AS D_10_COUNT
,TOP11.STATE4 AS D_11_COUNT
,TOP22.STATE1 AS D_12_COUNT
,TOP22.STATE2 AS D_13_COUNT
,TOP22.STATE3 AS D_14_COUNT
,TOP11.ACTIVE
FROM
(	
	SELECT
	YEAR, UNIVERSITY_ID, UKIND, UTYPE
	,D_1_COUNT, D_2_COUNT, D_3_COUNT
	,COLLAGE_NAME
	,DEPARTMENT_NAME
	, HEIP_EDU_SYSTEM, HEIP_EDU_SYSTEM_NAME
	,LANGUAGE_OF_TEACHING
	,SUM(STATE1) AS STATE1
	,SUM(STATE2) AS STATE2
	,SUM(STATE3) AS STATE3
	,SUM(STATE4) AS STATE4
	,ACTIVE
	,SORTING_CODE
	FROM
	(	
		select
		RM.YEAR, UNIVERSITY_ID, U.UNIVERSITY_KIND AS UKIND		
		, CASE U.UNIVERSITY_TYPE WHEN 'Rel' THEN 'Reg' ELSE U.UNIVERSITY_TYPE END AS UTYPE
		,SL.DATA_NAME AS D_1_COUNT		
		, CASE SL1.DATA_NAME WHEN '宗教研修學院' THEN '一般大學' ELSE SL1.DATA_NAME END AS D_2_COUNT
		, UNIVERSITY_NAME AS D_3_COUNT
		,COLLAGE_NAME
		,DEPARTMENT_NAME
		,HES.HEIP_EDU_SYSTEM, HES.HEIP_EDU_SYSTEM_NAME
		,LANGUAGE_OF_TEACHING
		,CASE WHEN NATIVE = 'Native' AND GENDER = 'Male' THEN SUM(COUNT) ELSE 0 END AS STATE1
		,CASE WHEN NATIVE = 'Native' AND GENDER = 'Female' THEN SUM(COUNT) ELSE 0 END AS STATE2
		,CASE WHEN NATIVE = 'Foreign' AND GENDER = 'Male' THEN SUM(COUNT) ELSE 0 END AS STATE3
		,CASE WHEN NATIVE = 'Foreign' AND GENDER = 'Female' THEN SUM(COUNT) ELSE 0 END AS STATE4
		,SF.ACTIVE
		,HES.SORTING_CODE
		from SBR_FOREIGN_LANGUAGE_TEACHER_AND_STUDENT_STATISTIC SF
		JOIN RPT_STUDY_FOREIGN_LANGUAGE SF1 ON SF.FOREIGN_LANGUAGE_KEY = SF1.FOREIGN_LANGUAGE_TEACHING_KEY
		--JOIN RPT_FOREIGN_LANGUAGE_RESOURCE SF2 ON SF.FOREIGN_LANGUAGE_KEY = SF2.FOREIGN_LANGUAGE_TEACHING_KEY
		INNER JOIN SYS_RPT_MST AS RM ON RM.RPT_MST_KEY = SF.RPT_MST_KEY
		INNER JOIN SYS_B_UNIVERSITY AS U ON SF.UNIVERSITY_KEY = U.UNIVERSITY_KEY
		INNER JOIN SSYS_COMBOBOX_LIST AS SL ON UPPER(U.UNIVERSITY_KIND) = SL.DATA_ID AND SL.DATA_TYPE = 'BUILD_TYPE' 
		INNER JOIN SSYS_COMBOBOX_LIST AS SL1 ON U.UNIVERSITY_TYPE = SL1.DATA_ID AND SL1.DATA_TYPE = 'UNIVERSITY_TYPE'
		INNER JOIN SYS_SYSTEM_DET AS SD ON SF.DEP_DET_ID = SD.SYSTEM_DET_KEY
		INNER JOIN SYS_HEIP_EDU_SYSTEM AS HES ON SD.SCHOOL_SYSTEM = HES.BASIC_EDU_SYSTEM
		WHERE HES.BASIC_EDU_SYSTEM NOT IN ('TNB1','TNB4')
		GROUP BY
		RM.YEAR, UNIVERSITY_ID, U.UNIVERSITY_KIND, U.UNIVERSITY_TYPE
		,SL.DATA_NAME, SL1.DATA_NAME, UNIVERSITY_NAME
		,COLLAGE_NAME,DEPARTMENT_NAME
		,HES.HEIP_EDU_SYSTEM, HES.HEIP_EDU_SYSTEM_NAME
		,LANGUAGE_OF_TEACHING,NATIVE,GENDER,SF.ACTIVE
		,HES.SORTING_CODE
	)TOP1
	GROUP BY
	YEAR, UNIVERSITY_ID, UKIND, UTYPE
	,D_1_COUNT, D_2_COUNT, D_3_COUNT
	,COLLAGE_NAME,DEPARTMENT_NAME
	, HEIP_EDU_SYSTEM, HEIP_EDU_SYSTEM_NAME
	,LANGUAGE_OF_TEACHING,ACTIVE
	,TOP1.SORTING_CODE
)TOP11
JOIN
(
	SELECT
	YEAR, UNIVERSITY_ID, UKIND, UTYPE
	,D_1_COUNT, D_2_COUNT, D_3_COUNT
	,COLLAGE_NAME
	,DEPARTMENT_NAME
	, HEIP_EDU_SYSTEM, HEIP_EDU_SYSTEM_NAME
	,LANGUAGE_OF_TEACHING
	,SUM(STATE1) AS STATE1
	,SUM(STATE2) AS STATE2
	,SUM(STATE3) AS STATE3
	,ACTIVE
	FROM
	(	
		select
		RM.YEAR, UNIVERSITY_ID, U.UNIVERSITY_KIND AS UKIND
		, CASE U.UNIVERSITY_TYPE WHEN 'Rel' THEN 'Reg' ELSE U.UNIVERSITY_TYPE END AS UTYPE
		,SL.DATA_NAME AS D_1_COUNT
		, CASE SL1.DATA_NAME WHEN '宗教研修學院' THEN '一般大學' ELSE SL1.DATA_NAME END AS D_2_COUNT
		, UNIVERSITY_NAME AS D_3_COUNT
		,COLLAGE_NAME
		,DEPARTMENT_NAME
		,HES.HEIP_EDU_SYSTEM, HES.HEIP_EDU_SYSTEM_NAME
		,LANGUAGE_OF_TEACHING
		,CASE WHEN REGULAR_TYPE = 'Full' THEN SUM(COUNT) ELSE 0 END AS STATE1
		,CASE WHEN REGULAR_TYPE = 'Part' THEN SUM(COUNT) ELSE 0 END AS STATE2
		,CASE WHEN REGULAR_TYPE = 'Support' THEN SUM(COUNT) ELSE 0 END AS STATE3	
		,SF.ACTIVE
		from SBR_FOREIGN_LANGUAGE_TEACHER_AND_STUDENT_STATISTIC SF
		--JOIN RPT_STUDY_FOREIGN_LANGUAGE SF1 ON SF.FOREIGN_LANGUAGE_KEY = SF1.FOREIGN_LANGUAGE_TEACHING_KEY
		JOIN RPT_FOREIGN_LANGUAGE_RESOURCE SF2 ON SF.FOREIGN_LANGUAGE_KEY = SF2.FOREIGN_LANGUAGE_TEACHING_KEY
		INNER JOIN SYS_RPT_MST AS RM ON RM.RPT_MST_KEY = SF.RPT_MST_KEY
		INNER JOIN SYS_B_UNIVERSITY AS U ON SF.UNIVERSITY_KEY = U.UNIVERSITY_KEY
		INNER JOIN SSYS_COMBOBOX_LIST AS SL ON UPPER(U.UNIVERSITY_KIND) = SL.DATA_ID AND SL.DATA_TYPE = 'BUILD_TYPE' 
		INNER JOIN SSYS_COMBOBOX_LIST AS SL1 ON U.UNIVERSITY_TYPE = SL1.DATA_ID AND SL1.DATA_TYPE = 'UNIVERSITY_TYPE'
		INNER JOIN SYS_SYSTEM_DET AS SD ON SF.DEP_DET_ID = SD.SYSTEM_DET_KEY
		INNER JOIN SYS_HEIP_EDU_SYSTEM AS HES ON SD.SCHOOL_SYSTEM = HES.BASIC_EDU_SYSTEM
		WHERE HES.BASIC_EDU_SYSTEM NOT IN ('TNB1','TNB4')
		GROUP BY
		RM.YEAR, UNIVERSITY_ID, U.UNIVERSITY_KIND, U.UNIVERSITY_TYPE
		,SL.DATA_NAME, SL1.DATA_NAME, UNIVERSITY_NAME
		,COLLAGE_NAME,DEPARTMENT_NAME
		,HES.HEIP_EDU_SYSTEM, HES.HEIP_EDU_SYSTEM_NAME
		,LANGUAGE_OF_TEACHING,REGULAR_TYPE,SF.ACTIVE
	)TOP2
	GROUP BY
	YEAR, UNIVERSITY_ID, UKIND, UTYPE
	,D_1_COUNT, D_2_COUNT, D_3_COUNT
	,COLLAGE_NAME,DEPARTMENT_NAME
	, HEIP_EDU_SYSTEM, HEIP_EDU_SYSTEM_NAME
	,LANGUAGE_OF_TEACHING,ACTIVE
)TOP22
ON TOP11.YEAR = TOP22.YEAR AND TOP11.UNIVERSITY_ID = TOP22.UNIVERSITY_ID AND TOP11.COLLAGE_NAME = TOP22.COLLAGE_NAME
AND TOP11.DEPARTMENT_NAME = TOP22.DEPARTMENT_NAME AND TOP11.HEIP_EDU_SYSTEM = TOP22.HEIP_EDU_SYSTEM
AND TOP11.LANGUAGE_OF_TEACHING = TOP22.LANGUAGE_OF_TEACHING
order by
TOP11.YEAR, TOP11.UNIVERSITY_ID, TOP11.COLLAGE_NAME
, TOP11.DEPARTMENT_NAME, TOP11.SORTING_CODE");
            base.DetailSql = @"";
            base.Formtype = Type;
            base.DataBind();
        }
        public override void BeginCreateSumResult(ref DataTable dt)
        {
            switch (Formtype)
            {
                case FormType.Sum:
                    dt = (from row in base.FilterDataTable.AsEnumerable()
                          group row by
                          new
                          {
                              YEAR = row.Field<int>("YEAR")
                          } into g
                          orderby g.Key.YEAR
                          select new
                          {
                              YEAR = g.Key.YEAR.ToString(),
                              D_1_COUNT = string.Empty,
                              D_4_COUNT = g.Sum(x => double.Parse(x["D_4_COUNT"].ToString())),
                              D_5_COUNT = g.Sum(x => double.Parse(x["D_5_COUNT"].ToString())),
                              D_6_COUNT = g.Sum(x => double.Parse(x["D_6_COUNT"].ToString())),
                              D_7_COUNT = g.Sum(x => double.Parse(x["D_7_COUNT"].ToString())),
                              D_8_COUNT = g.Sum(x => double.Parse(x["D_8_COUNT"].ToString()))
                          }).AsDataTable();
                    break;
                case FormType.Detail:
                    break;
            }

            base.BeginCreateSumResult(ref dt);
        }
        public IQueryable<Table> PagerResult()
        {
            throw new NotImplementedException();
        }
    }

    public class 系所專業必_選修實際開設學分數 : Statisticalform, FormField
    {
        public 系所專業必_選修實際開設學分數(FormType Type)
            : base()
        {
            base.Table = "系所專業必_選修實際開設學分數";
            base.SumHeaderColumns = 11;
            base.DetailHeaderColumns = 31;
            base.SumSql = string.Format(@"select
RM.YEAR,RM.SEMESTER, UNIVERSITY_ID, U.UNIVERSITY_KIND AS UKIND
, CASE U.UNIVERSITY_TYPE WHEN 'Rel' THEN 'Reg' ELSE U.UNIVERSITY_TYPE END AS UTYPE
, SUBSTRING(ISCED_ID, 1, 4) AS CLASS_ID
,DEPARTMENT_ID AS DID, HES.HEIP_EDU_SYSTEM AS DEP_DET_TYPE
,SL.DATA_NAME AS D_1_COUNT
, CASE SL1.DATA_NAME WHEN '宗教研修學院' THEN '一般大學' ELSE SL1.DATA_NAME END AS D_2_COUNT
, UNIVERSITY_NAME AS D_3_COUNT
,COLLAGE_NAME AS D_4_COUNT
, SUBSTRING(ISCED_ID, 1, 5) AS DEPARTMENT_ID
,DEPARTMENT_NAME AS D_5_COUNT
, HES.HEIP_EDU_SYSTEM_NAME AS D_6_COUNT
, COMPULSORY_CREDITS AS D_7_COUNT
, ELECTIVE_CREDITS AS D_8_COUNT
,SF.ACTIVE
from SBR_COMPULSORY_COURSE_CREDITS SF
INNER JOIN SYS_RPT_MST AS RM ON RM.RPT_MST_KEY = SF.RPT_MST_KEY
INNER JOIN SYS_B_UNIVERSITY AS U ON SF.UNIVERSITY_KEY = U.UNIVERSITY_KEY
INNER JOIN SSYS_COMBOBOX_LIST AS SL ON UPPER(U.UNIVERSITY_KIND) = SL.DATA_ID AND SL.DATA_TYPE = 'BUILD_TYPE' 
INNER JOIN SSYS_COMBOBOX_LIST AS SL1 ON U.UNIVERSITY_TYPE = SL1.DATA_ID AND SL1.DATA_TYPE = 'UNIVERSITY_TYPE'
INNER JOIN SYS_SYSTEM_DET AS SD ON SF.DEP_DET_ID = SD.SYSTEM_DET_KEY
INNER JOIN SYS_HEIP_EDU_SYSTEM AS HES ON SD.SCHOOL_SYSTEM = HES.BASIC_EDU_SYSTEM
WHERE HES.BASIC_EDU_SYSTEM NOT IN ('TNB1','TNB4') and u.university_type not in ('AIR')
ORDER BY
YEAR, UNIVERSITY_ID, COLLAGE_NAME
, DEPARTMENT_ID, HES.SORTING_CODE");
            base.DetailSql = @"";
            base.Formtype = Type;
            base.DataBind();
        }
        public override void BeginCreateSumResult(ref DataTable dt)
        {
            switch (Formtype)
            {
                case FormType.Sum:
                    dt = (from row in base.FilterDataTable.AsEnumerable()
                          group row by
                          new
                          {
                              YEAR = row.Field<int>("YEAR")
                          } into g
                          orderby g.Key.YEAR
                          select new
                          {
                              YEAR = g.Key.YEAR.ToString(),
                              D_1_COUNT = string.Empty,                              
                              D_7_COUNT = g.Sum(x => double.Parse(x["D_7_COUNT"].ToString())),
                              D_8_COUNT = g.Sum(x => double.Parse(x["D_8_COUNT"].ToString()))
                          }).AsDataTable();
                    break;
                case FormType.Detail:
                    break;
            }

            base.BeginCreateSumResult(ref dt);
        }
        public IQueryable<Table> PagerResult()
        {
            throw new NotImplementedException();
        }
    }

    public class 畢業學分結構 : Statisticalform, FormField
    {
        public 畢業學分結構(FormType Type)
            : base()
        {
            base.Table = "畢業學分結構";
            base.SumHeaderColumns = 16;
            base.DetailHeaderColumns = 31;
            base.SumSql = string.Format(@"SELECT
YEAR, SEMESTER, UNIVERSITY_ID, UKIND, UTYPE
, CLASS_ID, DID, DEP_DET_TYPE
, D_1_COUNT, D_2_COUNT, D_3_COUNT, D_4_COUNT
,DEPARTMENT_ID
, D_5_COUNT
, D_6_COUNT
,SUM(STAT1) AS D_7_COUNT
,SUM(STAT2) AS D_8_COUNT
,SUM(STAT3) AS D_9_COUNT
,SUM(STAT4) AS D_10_COUNT
,SUM(STAT5) AS D_11_COUNT
,SUM(STAT6) AS D_12_COUNT
,SUM(STAT7) AS D_13_COUNT
,SUM(STAT8) AS D_14_COUNT
,ACTIVE
FROM
(	
	select 
	RM.YEAR,RM.SEMESTER, UNIVERSITY_ID, U.UNIVERSITY_KIND AS UKIND
	, CASE U.UNIVERSITY_TYPE WHEN 'Rel' THEN 'Reg' ELSE U.UNIVERSITY_TYPE END AS UTYPE
	, SUBSTRING(ISCED_ID, 1, 4) AS CLASS_ID
	,SUBSTRING(ISCED_ID, 1, 5) AS DID, HES.HEIP_EDU_SYSTEM AS DEP_DET_TYPE
	,SL.DATA_NAME AS D_1_COUNT
	, CASE SL1.DATA_NAME WHEN '宗教研修學院' THEN '一般大學' ELSE SL1.DATA_NAME END AS D_2_COUNT
	, UNIVERSITY_NAME AS D_3_COUNT
	,COLLAGE_NAME AS D_4_COUNT
	,SUBSTRING(ISCED_ID, 1, 5) AS DEPARTMENT_ID
	,DEPARTMENT_NAME AS D_5_COUNT
	, HES.HEIP_EDU_SYSTEM_NAME AS D_6_COUNT
	,CASE WHEN CLASS = 'Profession' AND SUBJECT_TYPE = 'Compulsory' THEN SUM(CREDITS) ELSE 0.00 END AS STAT1
	,CASE WHEN CLASS = 'Profession' AND SUBJECT_TYPE = 'Elective' THEN SUM(CREDITS) ELSE 0.00 END AS STAT2
	,CASE WHEN CLASS = 'Common' AND SUBJECT_TYPE = 'Compulsory' THEN SUM(CREDITS) ELSE 0.00 END AS STAT3
	,CASE WHEN CLASS = 'Common' AND SUBJECT_TYPE = 'Elective' THEN SUM(CREDITS) ELSE 0.00 END AS STAT4
	,CASE WHEN CLASS = 'InPractical' AND SUBJECT_TYPE = 'Compulsory' THEN SUM(CREDITS) ELSE 0.00 END AS STAT5
	,CASE WHEN CLASS = 'OutSidePractical' AND SUBJECT_TYPE = 'Compulsory' THEN SUM(CREDITS) ELSE 0.00 END AS STAT6
	,CASE WHEN CLASS = 'Other' AND SUBJECT_TYPE = 'N' THEN SUM(CREDITS) ELSE 0.00 END AS STAT7
	,CASE WHEN CLASS = 'Total' AND SUBJECT_TYPE = 'N' THEN SUM(CREDITS) ELSE 0.00 END AS STAT8
	,SF.ACTIVE
	,HES.SORTING_CODE
	from SBR_GRADUATE_CREDIT_STRUCTURE SF
	INNER JOIN SYS_RPT_MST AS RM ON RM.RPT_MST_KEY = SF.RPT_MST_KEY
	INNER JOIN SYS_B_UNIVERSITY AS U ON SF.UNIVERSITY_KEY = U.UNIVERSITY_KEY
	INNER JOIN SSYS_COMBOBOX_LIST AS SL ON UPPER(U.UNIVERSITY_KIND) = SL.DATA_ID AND SL.DATA_TYPE = 'BUILD_TYPE' 
	INNER JOIN SSYS_COMBOBOX_LIST AS SL1 ON U.UNIVERSITY_TYPE = SL1.DATA_ID AND SL1.DATA_TYPE = 'UNIVERSITY_TYPE'
	INNER JOIN SYS_SYSTEM_DET AS SD ON SF.DEP_DET_ID = SD.SYSTEM_DET_KEY
	INNER JOIN SYS_HEIP_EDU_SYSTEM AS HES ON SD.SCHOOL_SYSTEM = HES.BASIC_EDU_SYSTEM	
	WHERE U.UNIVERSITY_TYPE NOT IN ('AIR') AND HES.BASIC_EDU_SYSTEM NOT IN ('TNB1','TNB4')
	GROUP BY
	RM.YEAR,RM.SEMESTER, UNIVERSITY_ID, U.UNIVERSITY_KIND, U.UNIVERSITY_TYPE
	, HES.HEIP_EDU_SYSTEM
	,SL.DATA_NAME, SL1.DATA_NAME, UNIVERSITY_NAME
	,COLLAGE_NAME,ISCED_ID,DEPARTMENT_NAME
	, HES.HEIP_EDU_SYSTEM_NAME, CLASS, SUBJECT_TYPE,SF.ACTIVE,HES.SORTING_CODE
)TOP1
GROUP BY
YEAR, SEMESTER, UNIVERSITY_ID, UKIND, UTYPE, CLASS_ID, DID, DEP_DET_TYPE
, D_1_COUNT, D_2_COUNT, D_3_COUNT, D_4_COUNT,DEPARTMENT_ID
, D_5_COUNT, D_6_COUNT,ACTIVE, SORTING_CODE
ORDER BY
YEAR, UNIVERSITY_ID, D_4_COUNT, DEPARTMENT_ID, SORTING_CODE");
            base.DetailSql = @"";
            base.Formtype = Type;
            base.DataBind();
        }
        public override void BeginCreateSumResult(ref DataTable dt)
        {
            switch (Formtype)
            {
                case FormType.Sum:
                    dt = (from row in base.FilterDataTable.AsEnumerable()
                          group row by
                          new
                          {
                              YEAR = row.Field<int>("YEAR")
                          } into g
                          orderby g.Key.YEAR
                          select new
                          {
                              YEAR = g.Key.YEAR.ToString(),
                              D_1_COUNT = string.Empty,
                              D_7_COUNT = g.Sum(x => double.Parse(x["D_7_COUNT"].ToString())),
                              D_8_COUNT = g.Sum(x => double.Parse(x["D_8_COUNT"].ToString()))
                          }).AsDataTable();
                    break;
                case FormType.Detail:
                    break;
            }

            base.BeginCreateSumResult(ref dt);
        }
        public IQueryable<Table> PagerResult()
        {
            throw new NotImplementedException();
        }
    }

    public class 學生兼任助理人數及經費統計 : Statisticalform, FormField
    {
        public 學生兼任助理人數及經費統計(FormType Type)
            : base()
        {
            base.Table = "學生兼任助理人數及經費統計";
            base.SumHeaderColumns = 11;
            base.DetailHeaderColumns = 31;
            base.SumSql = string.Format(@"--校22.學生兼任助理人數及經費統計表(10月)
SELECT 
TOP11.YEAR,TOP11.SEMESTER, TOP11.UNIVERSITY_ID, TOP11.UKIND, TOP11.UTYPE
,TOP11.D_1_COUNT
,TOP11.D_2_COUNT
,TOP11.D_3_COUNT
,TOP11.POSITION AS FILTER1
,CASE WHEN TOP22.POSITION = 'PartTime' THEN '工讀/附服務負擔' WHEN TOP22.POSITION = 'Research' THEN '研究助理' ELSE '教學助理' END AS D_4_COUNT
,TOP11.STATE1 AS D_5_COUNT
,TOP11.STATE2 AS D_6_COUNT
,TOP11.STATE3 AS D_7_COUNT
,TOP22.STATE4 AS D_8_COUNT
,TOP22.STATE5 AS D_9_COUNT
,TOP22.STATE6 AS D_10_COUNT
,TOP11.ACTIVE
FROM
(	
	SELECT
	YEAR,SEMESTER, UNIVERSITY_ID, UKIND, UTYPE
	,D_1_COUNT
	,D_2_COUNT
	,D_3_COUNT
	,POSITION
	,SUM(ISNULL(STATE1,0)) AS STATE1
	,SUM(ISNULL(STATE2,0)) AS STATE2
	,SUM(ISNULL(STATE3,0)) AS STATE3
	,ACTIVE
	FROM
	(
		select
		RM.YEAR,RM.SEMESTER, U.UNIVERSITY_ID, U.UNIVERSITY_KIND AS UKIND, U.UNIVERSITY_TYPE AS UTYPE
		,SL.DATA_NAME AS D_1_COUNT
		,SL1.DATA_NAME AS D_2_COUNT
		,U.UNIVERSITY_NAME AS D_3_COUNT
		,POSITION
		,CASE WHEN CONTRACT = 'Study' AND IDENTITY_STATUS = 'Normal' THEN SUM(COUNT) END AS STATE1
		,CASE WHEN CONTRACT = 'Employment' AND IDENTITY_STATUS = 'Normal' THEN SUM(COUNT) END AS STATE2
		,CASE WHEN CONTRACT = 'Employment' AND IDENTITY_STATUS = 'Special' THEN SUM(COUNT) END AS STATE3
		,PTA.ACTIVE
		from SBR_PART_TIME_ASSISTANT_AND_EXPENDITURE PTA
		JOIN SYS_RPT_MST AS RM ON RM.RPT_MST_KEY = PTA.RPT_MST_KEY
		JOIN SYS_B_UNIVERSITY U ON PTA.UNIVERSITY_KEY = U.UNIVERSITY_KEY
		JOIN SSYS_COMBOBOX_LIST AS SL ON UPPER(U.UNIVERSITY_KIND) = SL.DATA_ID AND SL.DATA_TYPE = 'BUILD_TYPE'
		JOIN SSYS_COMBOBOX_LIST AS SL1 ON U.UNIVERSITY_TYPE = SL1.DATA_ID AND SL1.DATA_TYPE = 'UNIVERSITY_TYPE'		
		GROUP BY
		RM.YEAR,RM.SEMESTER, U.UNIVERSITY_ID, U.UNIVERSITY_KIND, U.UNIVERSITY_TYPE
		,SL.DATA_NAME,SL1.DATA_NAME,U.UNIVERSITY_NAME
		,POSITION
		,CONTRACT,IDENTITY_STATUS,PTA.ACTIVE
	)TOP1
	where utype not in ('mil','air')
	GROUP BY
	YEAR,SEMESTER, UNIVERSITY_ID, UKIND, UTYPE
	,D_1_COUNT,D_2_COUNT,D_3_COUNT,POSITION,ACTIVE
)TOP11
JOIN
(
	SELECT
	YEAR,SEMESTER, UNIVERSITY_ID, UKIND, UTYPE
	,D_1_COUNT
	,D_2_COUNT
	,D_3_COUNT
	,POSITION
	,SUM(ISNULL(STATE4,0)) AS STATE4
	,SUM(ISNULL(STATE5,0)) AS STATE5
	,SUM(ISNULL(STATE6,0)) AS STATE6
	,ACTIVE
	FROM
	(
		select
		RM.YEAR,RM.SEMESTER, U.UNIVERSITY_ID, U.UNIVERSITY_KIND AS UKIND		
		, CASE U.UNIVERSITY_TYPE WHEN 'Rel' THEN 'Reg' ELSE U.UNIVERSITY_TYPE END AS UTYPE
		,SL.DATA_NAME AS D_1_COUNT		
		, CASE SL1.DATA_NAME WHEN '宗教研修學院' THEN '一般大學' ELSE SL1.DATA_NAME END AS D_2_COUNT
		,U.UNIVERSITY_NAME AS D_3_COUNT
		,POSITION
		,CASE WHEN INSURANCE = 'LABOR' THEN SUM(EXPENSE) END AS STATE4
		,CASE WHEN INSURANCE = 'HEALTH' THEN SUM(EXPENSE) END AS STATE5
		,CASE WHEN INSURANCE = 'RETIRED' THEN SUM(EXPENSE) END AS STATE6
		,PTA.ACTIVE
		from SBR_PART_TIME_ASSISTANT_INSURANCE PTA
		JOIN SYS_RPT_MST AS RM ON RM.RPT_MST_KEY = PTA.RPT_MST_KEY
		JOIN SYS_B_UNIVERSITY U ON PTA.UNIVERSITY_KEY = U.UNIVERSITY_KEY
		JOIN SSYS_COMBOBOX_LIST AS SL ON UPPER(U.UNIVERSITY_KIND) = SL.DATA_ID AND SL.DATA_TYPE = 'BUILD_TYPE'
		JOIN SSYS_COMBOBOX_LIST AS SL1 ON U.UNIVERSITY_TYPE = SL1.DATA_ID AND SL1.DATA_TYPE = 'UNIVERSITY_TYPE'
		GROUP BY
		RM.YEAR,RM.SEMESTER, U.UNIVERSITY_ID, U.UNIVERSITY_KIND, U.UNIVERSITY_TYPE
		,SL.DATA_NAME,SL1.DATA_NAME,U.UNIVERSITY_NAME
		,POSITION
		,INSURANCE,PTA.ACTIVE
	)TOP1
	where utype not in ('mil','air')
	GROUP BY
	YEAR,SEMESTER, UNIVERSITY_ID, UKIND, UTYPE
	,D_1_COUNT,D_2_COUNT,D_3_COUNT,POSITION,ACTIVE
)TOP22 ON
TOP11.YEAR = TOP22.YEAR AND TOP11.SEMESTER = TOP22.SEMESTER AND TOP11.UNIVERSITY_ID = TOP22.UNIVERSITY_ID
AND TOP11.POSITION = TOP22.POSITION
ORDER BY
TOP11.YEAR, TOP11.SEMESTER, TOP11.UNIVERSITY_ID, TOP11.POSITION");
            base.DetailSql = @"";
            base.Formtype = Type;
            base.DataBind();
        }
        public override void BeginCreateSumResult(ref DataTable dt)
        {
            switch (Formtype)
            {
                case FormType.Sum:
                    dt = (from row in base.FilterDataTable.AsEnumerable()
                          group row by
                          new
                          {
                              YEAR = row.Field<int>("YEAR")
                          } into g
                          orderby g.Key.YEAR
                          select new
                          {
                              YEAR = g.Key.YEAR.ToString(),
                              D_1_COUNT = string.Empty,
                              D_7_COUNT = g.Sum(x => double.Parse(x["D_7_COUNT"].ToString())),
                              D_8_COUNT = g.Sum(x => double.Parse(x["D_8_COUNT"].ToString()))
                          }).AsDataTable();
                    break;
                case FormType.Detail:
                    break;
            }

            base.BeginCreateSumResult(ref dt);
        }
        public IQueryable<Table> PagerResult()
        {
            throw new NotImplementedException();
        }
    }

    public class 勞僱型兼任助理之雇主負擔經費來源 : Statisticalform, FormField
    {
        public 勞僱型兼任助理之雇主負擔經費來源(FormType Type)
            : base()
        {
            base.Table = "勞僱型兼任助理之雇主負擔經費來源";
            base.SumHeaderColumns = 9;
            base.DetailHeaderColumns = 31;
            base.SumSql = string.Format(@"SELECT
YEAR, SEMESTER, UNIVERSITY_ID, UKIND, UTYPE
,D_1_COUNT, D_2_COUNT, D_3_COUNT
,SUM(STATE1) AS D_5_COUNT
,SUM(STATE2) AS D_6_COUNT
,SUM(STATE3) AS D_7_COUNT
,SUM(STATE4) AS D_8_COUNT
,SUM(STATE1)+SUM(STATE2)+SUM(STATE3)+SUM(STATE4) as D_9_COUNT
,ACTIVE
FROM
(	
	select
	RM.YEAR,RM.SEMESTER, UNIVERSITY_ID, U.UNIVERSITY_KIND AS UKIND
	, CASE U.UNIVERSITY_TYPE WHEN 'Rel' THEN 'Reg' ELSE U.UNIVERSITY_TYPE END AS UTYPE
	,SL.DATA_NAME AS D_1_COUNT	
	, CASE SL1.DATA_NAME WHEN '宗教研修學院' THEN '一般大學' ELSE SL1.DATA_NAME END AS D_2_COUNT
	, UNIVERSITY_NAME AS D_3_COUNT
	,CASE WHEN SOURCE_OF_FUNDING = 'MOE' then sum(SUM) ELSE 0 END AS STATE1
	,CASE WHEN SOURCE_OF_FUNDING = 'MOST' then sum(SUM) ELSE 0 END AS STATE2
	,CASE WHEN SOURCE_OF_FUNDING = 'Self' then sum(SUM) ELSE 0 END AS STATE3
	,CASE WHEN SOURCE_OF_FUNDING = 'Other Gov' then sum(SUM) ELSE 0 END AS STATE4
	,SF.ACTIVE
	from SBR_PART_TIME_ASSISTANT_EXPENDITURE_SOURCE SF
	INNER JOIN SYS_RPT_MST AS RM ON RM.RPT_MST_KEY = SF.RPT_MST_KEY
	INNER JOIN SYS_B_UNIVERSITY AS U ON SF.UNIVERSITY_KEY = U.UNIVERSITY_KEY
	INNER JOIN SSYS_COMBOBOX_LIST AS SL ON UPPER(U.UNIVERSITY_KIND) = SL.DATA_ID AND SL.DATA_TYPE = 'BUILD_TYPE' 
	INNER JOIN SSYS_COMBOBOX_LIST AS SL1 ON U.UNIVERSITY_TYPE = SL1.DATA_ID AND SL1.DATA_TYPE = 'UNIVERSITY_TYPE'
	where u.university_type not in ('air')
	GROUP BY
	RM.YEAR,RM.SEMESTER, UNIVERSITY_ID, U.UNIVERSITY_KIND, U.UNIVERSITY_TYPE
	,SL.DATA_NAME, SL1.DATA_NAME, UNIVERSITY_NAME,SOURCE_OF_FUNDING
	,SF.ACTIVE
)TOP1
GROUP BY
YEAR, SEMESTER, UNIVERSITY_ID, UKIND, UTYPE
,D_1_COUNT, D_2_COUNT, D_3_COUNT,ACTIVE
ORDER BY
year,semester,university_id");
            base.DetailSql = @"";
            base.Formtype = Type;
            base.DataBind();
        }
        public override void BeginCreateSumResult(ref DataTable dt)
        {
            switch (Formtype)
            {
                case FormType.Sum:
                    dt = (from row in base.FilterDataTable.AsEnumerable()
                          group row by
                          new
                          {
                              YEAR = row.Field<int>("YEAR")
                          } into g
                          orderby g.Key.YEAR
                          select new
                          {
                              YEAR = g.Key.YEAR.ToString(),
                              D_1_COUNT = string.Empty,
                              D_7_COUNT = g.Sum(x => double.Parse(x["D_7_COUNT"].ToString())),
                              D_8_COUNT = g.Sum(x => double.Parse(x["D_8_COUNT"].ToString()))
                          }).AsDataTable();
                    break;
                case FormType.Detail:
                    break;
            }

            base.BeginCreateSumResult(ref dt);
        }
        public IQueryable<Table> PagerResult()
        {
            throw new NotImplementedException();
        }
    }

    public class 學校執行工讀及生活助學金情形 : Statisticalform, FormField
    {
        public 學校執行工讀及生活助學金情形(FormType Type)
            : base()
        {
            base.Table = "學校執行工讀及生活助學金情形";
            base.SumHeaderColumns = 10;
            base.DetailHeaderColumns = 31;
            base.SumSql = string.Format(@"select
RM.YEAR,RM.SEMESTER, UNIVERSITY_ID, U.UNIVERSITY_KIND AS UKIND
, CASE U.UNIVERSITY_TYPE WHEN 'Rel' THEN 'Reg' ELSE U.UNIVERSITY_TYPE END AS UTYPE
,SL.DATA_NAME AS D_1_COUNT
, CASE SL1.DATA_NAME WHEN '宗教研修學院' THEN '一般大學' ELSE SL1.DATA_NAME END AS D_2_COUNT
, UNIVERSITY_NAME AS D_3_COUNT
,SUPPORT as FILTER1
,CONTRACT as FILTER2
,case support when 'PartTimeSupport' then '工讀助學金' when 'ActivitySupport' then '生活助學金' end as D_4_COUNT
,case CONTRACT when 'Study' then '純助學型' when 'Hire' then '勞僱型' else '附服務負擔型' end as D_5_COUNT
,ATTENDANCES as D_6_COUNT
,MONEY as D_7_COUNT
,HOUR as D_8_COUNT	
,SF.ACTIVE
from SBR_STIPEND_IMPLEMENTATION_EFFECT SF
INNER JOIN SYS_RPT_MST AS RM ON RM.RPT_MST_KEY = SF.RPT_MST_KEY
INNER JOIN SYS_B_UNIVERSITY AS U ON SF.UNIVERSITY_KEY = U.UNIVERSITY_KEY
INNER JOIN SSYS_COMBOBOX_LIST AS SL ON UPPER(U.UNIVERSITY_KIND) = SL.DATA_ID AND SL.DATA_TYPE = 'BUILD_TYPE' 
INNER JOIN SSYS_COMBOBOX_LIST AS SL1 ON U.UNIVERSITY_TYPE = SL1.DATA_ID AND SL1.DATA_TYPE = 'UNIVERSITY_TYPE'
where u.university_type not in ('air')
ORDER BY
YEAR,SEMESTER,UNIVERSITY_ID,SUPPORT,CONTRACT");
            base.DetailSql = @"";
            base.Formtype = Type;
            base.DataBind();
        }
        public override void BeginCreateSumResult(ref DataTable dt)
        {
            switch (Formtype)
            {
                case FormType.Sum:
                    dt = (from row in base.FilterDataTable.AsEnumerable()
                          group row by
                          new
                          {
                              YEAR = row.Field<int>("YEAR")
                          } into g
                          orderby g.Key.YEAR
                          select new
                          {
                              YEAR = g.Key.YEAR.ToString(),
                              D_1_COUNT = string.Empty,
                              D_7_COUNT = g.Sum(x => double.Parse(x["D_7_COUNT"].ToString())),
                              D_8_COUNT = g.Sum(x => double.Parse(x["D_8_COUNT"].ToString()))
                          }).AsDataTable();
                    break;
                case FormType.Detail:
                    break;
            }

            base.BeginCreateSumResult(ref dt);
        }
        public IQueryable<Table> PagerResult()
        {
            throw new NotImplementedException();
        }
    }

    public class 兼任助理平均每月支給金額人數統計表 : Statisticalform, FormField
    {
        public 兼任助理平均每月支給金額人數統計表(FormType Type)
            : base()
        {
            base.Table = "兼任助理平均每月支給金額人數統計表";
            base.SumHeaderColumns = 17;
            base.DetailHeaderColumns = 31;
            base.SumSql = string.Format(@"SELECT
YEAR,SEMESTER, UNIVERSITY_ID, UKIND, UTYPE
,D_1_COUNT, D_2_COUNT, D_3_COUNT
,FILTER1
,D_4_COUNT
,SUM(STATE1) AS D_5_COUNT
,SUM(STATE2) AS D_6_COUNT
,SUM(STATE3) AS D_7_COUNT
,SUM(STATE4) AS D_8_COUNT
,SUM(STATE5) AS D_9_COUNT
,SUM(STATE6) AS D_10_COUNT
,SUM(STATE7) AS D_11_COUNT
,SUM(STATE8) AS D_12_COUNT
,SUM(STATE9) AS D_13_COUNT
,SUM(STATE10) AS D_14_COUNT
,SUM(STATE11) AS D_15_COUNT
,SUM(STATE12) AS D_16_COUNT
,ACTIVE
FROM
(	
	select
	RM.YEAR,RM.SEMESTER, UNIVERSITY_ID, U.UNIVERSITY_KIND AS UKIND
	, CASE U.UNIVERSITY_TYPE WHEN 'Rel' THEN 'Reg' ELSE U.UNIVERSITY_TYPE END AS UTYPE
	,SL.DATA_NAME AS D_1_COUNT
	, CASE SL1.DATA_NAME WHEN '宗教研修學院' THEN '一般大學' ELSE SL1.DATA_NAME END AS D_2_COUNT
	, UNIVERSITY_NAME AS D_3_COUNT
	,MONTH AS FILTER1
	,MONTH AS D_4_COUNT
	,case when CONTRACT = 'Learning' AND SALARY_LEVEL = '3000' then SUM(COUNT) ELSE 0 end as STATE1
	,case when CONTRACT = 'Learning' AND SALARY_LEVEL = '3001_6000' then SUM(COUNT) ELSE 0 end as STATE2
	,case when CONTRACT = 'Learning' AND SALARY_LEVEL = '6001_9000' then SUM(COUNT) ELSE 0 end as STATE3
	,case when CONTRACT = 'Learning' AND SALARY_LEVEL = '9001_11100' then SUM(COUNT) ELSE 0 end as STATE4
	,case when CONTRACT = 'Learning' AND SALARY_LEVEL = '11101_21009' then SUM(COUNT) ELSE 0 end as STATE5
	,case when CONTRACT = 'Learning' AND SALARY_LEVEL = '21010' then SUM(COUNT) ELSE 0 end as STATE6

	,case when CONTRACT = 'Employment' AND SALARY_LEVEL = '3000' then SUM(COUNT) ELSE 0 end as STATE7
	,case when CONTRACT = 'Employment' AND SALARY_LEVEL = '3001_6000' then SUM(COUNT) ELSE 0 end as STATE8
	,case when CONTRACT = 'Employment' AND SALARY_LEVEL = '6001_9000' then SUM(COUNT) ELSE 0 end as STATE9
	,case when CONTRACT = 'Employment' AND SALARY_LEVEL = '9001_11100' then SUM(COUNT) ELSE 0 end as STATE10
	,case when CONTRACT = 'Employment' AND SALARY_LEVEL = '11101_21009' then SUM(COUNT) ELSE 0 end as STATE11
	,case when CONTRACT = 'Employment' AND SALARY_LEVEL = '21010' then SUM(COUNT) ELSE 0 end as STATE12
		
	,SF.ACTIVE
	from SBR_AVG_MONTHLY_EXPENSES_OF_ASSISTANT SF
	INNER JOIN SYS_RPT_MST AS RM ON RM.RPT_MST_KEY = SF.RPT_MST_KEY
	INNER JOIN SYS_B_UNIVERSITY AS U ON SF.UNIVERSITY_KEY = U.UNIVERSITY_KEY
	INNER JOIN SSYS_COMBOBOX_LIST AS SL ON UPPER(U.UNIVERSITY_KIND) = SL.DATA_ID AND SL.DATA_TYPE = 'BUILD_TYPE' 
	INNER JOIN SSYS_COMBOBOX_LIST AS SL1 ON U.UNIVERSITY_TYPE = SL1.DATA_ID AND SL1.DATA_TYPE = 'UNIVERSITY_TYPE'
	where u.university_type not in ('air')
	GROUP BY
	SF.ACTIVE,CONTRACT,SALARY_LEVEL
	,RM.YEAR,RM.SEMESTER, UNIVERSITY_ID, U.UNIVERSITY_KIND, U.UNIVERSITY_TYPE
	,SL.DATA_NAME, SL1.DATA_NAME, UNIVERSITY_NAME,MONTH
)TOP1
GROUP BY
YEAR,SEMESTER, UNIVERSITY_ID, UKIND, UTYPE,ACTIVE
,D_1_COUNT, D_2_COUNT, D_3_COUNT,FILTER1,D_4_COUNT
ORDER BY
YEAR,SEMESTER,UNIVERSITY_ID,FILTER1");
            base.DetailSql = @"";
            base.Formtype = Type;
            base.DataBind();
        }
        public override void BeginCreateSumResult(ref DataTable dt)
        {
            switch (Formtype)
            {
                case FormType.Sum:
                    dt = (from row in base.FilterDataTable.AsEnumerable()
                          group row by
                          new
                          {
                              YEAR = row.Field<int>("YEAR")
                          } into g
                          orderby g.Key.YEAR
                          select new
                          {
                              YEAR = g.Key.YEAR.ToString(),
                              D_1_COUNT = string.Empty,
                              D_7_COUNT = g.Sum(x => double.Parse(x["D_7_COUNT"].ToString())),
                              D_8_COUNT = g.Sum(x => double.Parse(x["D_8_COUNT"].ToString()))
                          }).AsDataTable();
                    break;
                case FormType.Detail:
                    break;
            }

            base.BeginCreateSumResult(ref dt);
        }
        public IQueryable<Table> PagerResult()
        {
            throw new NotImplementedException();
        }
    }

    public class 學校每月身心障礙進用員額暨繳交代金統計 : Statisticalform, FormField
    {
        public 學校每月身心障礙進用員額暨繳交代金統計(FormType Type)
            : base()
        {
            base.Table = "學校每月身心障礙進用員額暨繳交代金統計";
            base.SumHeaderColumns = 10;
            base.DetailHeaderColumns = 31;
            base.SumSql = string.Format(@"select
RM.YEAR,RM.SEMESTER, UNIVERSITY_ID, U.UNIVERSITY_KIND AS UKIND
, CASE U.UNIVERSITY_TYPE WHEN 'Rel' THEN 'Reg' ELSE U.UNIVERSITY_TYPE END AS UTYPE
,SL.DATA_NAME AS D_1_COUNT
, CASE SL1.DATA_NAME WHEN '宗教研修學院' THEN '一般大學' ELSE SL1.DATA_NAME END AS D_2_COUNT
, UNIVERSITY_NAME AS D_3_COUNT
,MONTH AS D_4_COUNT
,SUM(SUM_OF_EMPLOYEES) AS D_5_COUNT
,SUM(SUM_OF_ASSISTANTS) AS D_6_COUNT
,SUM(SHOULD_BE_HIRED) AS D_7_COUNT
,SUM(HAS_BEEN_HIRED) AS D_8_COUNT
,SUM(FEE_PAYABLE) AS D_9_COUNT	
,SF.ACTIVE
from SBR_MONTHLY_OF_QUOTAS_FOR_SPECIAL_PERSONNEL SF
INNER JOIN SYS_RPT_MST AS RM ON RM.RPT_MST_KEY = SF.RPT_MST_KEY
INNER JOIN SYS_B_UNIVERSITY AS U ON SF.UNIVERSITY_KEY = U.UNIVERSITY_KEY
INNER JOIN SSYS_COMBOBOX_LIST AS SL ON UPPER(U.UNIVERSITY_KIND) = SL.DATA_ID AND SL.DATA_TYPE = 'BUILD_TYPE' 
INNER JOIN SSYS_COMBOBOX_LIST AS SL1 ON U.UNIVERSITY_TYPE = SL1.DATA_ID AND SL1.DATA_TYPE = 'UNIVERSITY_TYPE'
where u.university_type not in ('air')
GROUP BY
SF.ACTIVE
,RM.YEAR,RM.SEMESTER, UNIVERSITY_ID, U.UNIVERSITY_KIND, U.UNIVERSITY_TYPE
,SL.DATA_NAME, SL1.DATA_NAME, UNIVERSITY_NAME,MONTH
ORDER BY
YEAR,SEMESTER,UNIVERSITY_ID,MONTH");
            base.DetailSql = @"";
            base.Formtype = Type;
            base.DataBind();
        }
        public override void BeginCreateSumResult(ref DataTable dt)
        {
            switch (Formtype)
            {
                case FormType.Sum:
                    dt = (from row in base.FilterDataTable.AsEnumerable()
                          group row by
                          new
                          {
                              YEAR = row.Field<int>("YEAR")
                          } into g
                          orderby g.Key.YEAR
                          select new
                          {
                              YEAR = g.Key.YEAR.ToString(),
                              D_1_COUNT = string.Empty,
                              D_7_COUNT = g.Sum(x => double.Parse(x["D_7_COUNT"].ToString())),
                              D_8_COUNT = g.Sum(x => double.Parse(x["D_8_COUNT"].ToString()))
                          }).AsDataTable();
                    break;
                case FormType.Detail:
                    break;
            }

            base.BeginCreateSumResult(ref dt);
        }
        public IQueryable<Table> PagerResult()
        {
            throw new NotImplementedException();
        }
    }
    #endregion

    #region 財務類
    public class Finance1 : Statisticalform, FormField
    {
        public Finance1(FormType Type)
            : base()
        {
            base.Table = "Finance1";
            base.SumHeaderColumns = 9;
            base.DetailHeaderColumns = 10;
            base.SumSql = string.Format(@"SELECT
YEAR,UNIVERSITY_ID,UKIND,UTYPE,FILTER1,ACTIVE,
D_1_COUNT,D_2_COUNT,D_3_COUNT,D_4_COUNT,
ISNULL(SUM(D_5_COUNT),0) AS D_5_COUNT,ISNULL(SUM(D_6_COUNT),0) AS D_6_COUNT,ISNULL(SUM(D_7_COUNT),0) AS D_7_COUNT
FROM
(
	SELECT
	YEAR, U.UNIVERSITY_ID, U.UNIVERSITY_KIND AS UKIND, U.UNIVERSITY_TYPE AS UTYPE, 'A' AS FILTER1, S8.ACTIVE,
	SL.DATA_NAME AS D_1_COUNT, 
	SL1.DATA_NAME AS D_2_COUNT, 
	U.UNIVERSITY_NAME AS D_3_COUNT,
	'預算' AS D_4_COUNT,
	CASE WHEN ITEM_NAME = 'A1' THEN SUM(DOLLAR) END AS D_5_COUNT,
	CASE WHEN ITEM_NAME = 'A11' THEN SUM(DOLLAR) END AS D_6_COUNT,
	CASE WHEN ITEM_NAME = 'A19' THEN SUM(DOLLAR) END AS D_7_COUNT
	FROM SYS_RPT_FINANCIAL8 S8
	JOIN SYS_RPT_MST AS RM ON RM.RPT_MST_KEY = S8.RPT_MST_KEY
	JOIN SYS_B_UNIVERSITY U ON S8.UNIVERSITY_KEY = U.UNIVERSITY_KEY
	JOIN SSYS_COMBOBOX_LIST AS SL ON UPPER(U.UNIVERSITY_KIND) = SL.DATA_ID AND SL.DATA_TYPE = 'BUILD_TYPE'
	JOIN SSYS_COMBOBOX_LIST AS SL1 ON U.UNIVERSITY_TYPE = SL1.DATA_ID AND SL1.DATA_TYPE = 'UNIVERSITY_TYPE'
	WHERE S8.BUDGET_TYPE = 'A' AND U.ACTIVE = 'Y'
	GROUP BY
	YEAR, U.UNIVERSITY_ID, U.UNIVERSITY_KIND, U.UNIVERSITY_TYPE, SL.DATA_NAME, SL1.DATA_NAME, U.UNIVERSITY_NAME,ITEM_NAME,S8.ACTIVE
	UNION
	SELECT
	YEAR, U.UNIVERSITY_ID, U.UNIVERSITY_KIND AS UKIND, U.UNIVERSITY_TYPE AS UTYPE, 'B' AS FILTER1, S8.ACTIVE,
	SL.DATA_NAME AS D_1_COUNT, 
	SL1.DATA_NAME AS D_2_COUNT, 
	U.UNIVERSITY_NAME AS D_3_COUNT,
	'決算' AS D_4_COUNT,
	CASE WHEN ITEM_NAME = 'A1' THEN SUM(DOLLAR) END AS D_5_COUNT,
	CASE WHEN ITEM_NAME = 'A11' THEN SUM(DOLLAR) END AS D_6_COUNT,
	CASE WHEN ITEM_NAME = 'A19' THEN SUM(DOLLAR) END AS D_7_COUNT
	FROM SYS_RPT_FINANCIAL8 S8
	JOIN SYS_RPT_MST AS RM ON RM.RPT_MST_KEY = S8.RPT_MST_KEY
	JOIN SYS_B_UNIVERSITY U ON S8.UNIVERSITY_KEY = U.UNIVERSITY_KEY
	JOIN SSYS_COMBOBOX_LIST AS SL ON UPPER(U.UNIVERSITY_KIND) = SL.DATA_ID AND SL.DATA_TYPE = 'BUILD_TYPE'
	JOIN SSYS_COMBOBOX_LIST AS SL1 ON U.UNIVERSITY_TYPE = SL1.DATA_ID AND SL1.DATA_TYPE = 'UNIVERSITY_TYPE'
	WHERE S8.BUDGET_TYPE = 'B' AND U.UNIVERSITY_TYPE NOT IN ('AIR') AND U.ACTIVE = 'Y'
	GROUP BY
	YEAR, U.UNIVERSITY_ID, U.UNIVERSITY_KIND, U.UNIVERSITY_TYPE, SL.DATA_NAME, SL1.DATA_NAME, U.UNIVERSITY_NAME,ITEM_NAME,S8.ACTIVE
) A
WHERE D_5_COUNT != 0 OR D_6_COUNT != 0  OR D_7_COUNT != 0
GROUP BY
YEAR,UNIVERSITY_ID,UKIND,UTYPE,D_1_COUNT,D_2_COUNT,D_3_COUNT,D_4_COUNT,FILTER1,ACTIVE
ORDER BY UNIVERSITY_ID,YEAR,FILTER1");
            base.DetailSql = "";
            base.Formtype = Type;
            base.DataBind();
        }
        public override void BeginCreateSumResult(ref DataTable dt)
        {
            switch (Formtype)
            {
                case FormType.Sum:
                    dt = (from row in base.FilterDataTable.AsEnumerable()
                          group row by
                          new
                          {
                              YEAR = row.Field<int>("YEAR")
                          } into g
                          orderby g.Key.YEAR
                          select new
                          {
                              YEAR = g.Key.YEAR.ToString(),
                              D_1_COUNT = string.Empty,
                              D_5_COUNT = g.Sum(x => double.Parse(x["D_5_COUNT"].ToString())),
                              D_6_COUNT = g.Sum(x => double.Parse(x["D_6_COUNT"].ToString())),
                              D_7_COUNT = g.Sum(x => double.Parse(x["D_7_COUNT"].ToString())),
                              D_8_COUNT = g.Sum(x => double.Parse(x["D_8_COUNT"].ToString())),
                              D_9_COUNT = g.Sum(x => double.Parse(x["D_9_COUNT"].ToString())),
                              D_10_COUNT = g.Sum(x => double.Parse(x["D_10_COUNT"].ToString())),
                              D_11_COUNT = g.Sum(x => double.Parse(x["D_11_COUNT"].ToString()))
                          }).AsDataTable();
                    break;
            }

            base.BeginCreateSumResult(ref dt);
        }
        public IQueryable<Table> PagerResult()
        {
            throw new NotImplementedException();
        }
    }

    public class Finance1_1 : Statisticalform, FormField
    {
        public Finance1_1(FormType Type)
            : base()
        {
            base.Table = "Finance1_1";
            base.SumHeaderColumns = 7;
            base.DetailHeaderColumns = 9;
            base.SumSql = string.Format(@"select
	YEAR, U.UNIVERSITY_ID, U.UNIVERSITY_KIND AS UKIND, U.UNIVERSITY_TYPE AS UTYPE, S8.ACTIVE,
	sl.DATA_NAME as  D_1_COUNT, 
	SL1.DATA_NAME AS D_2_COUNT, 
	U.UNIVERSITY_NAME AS D_3_COUNT,
	sl2.DATA_NAME AS D_4_COUNT,
	SUM(ISNULL(DOLLAR,0)) AS D_5_COUNT	
	FROM SYS_RPT_FINANCIAL8 S8
	JOIN SYS_RPT_MST AS RM ON RM.RPT_MST_KEY = S8.RPT_MST_KEY
	JOIN SYS_B_UNIVERSITY U ON S8.UNIVERSITY_KEY = U.UNIVERSITY_KEY
	JOIN SSYS_COMBOBOX_LIST AS SL ON UPPER(U.UNIVERSITY_KIND) = SL.DATA_ID AND SL.DATA_TYPE = 'BUILD_TYPE'
	JOIN SSYS_COMBOBOX_LIST AS SL1 ON U.UNIVERSITY_TYPE = SL1.DATA_ID AND SL1.DATA_TYPE = 'UNIVERSITY_TYPE'
	JOIN SSYS_COMBOBOX_LIST AS SL2 ON s8.ITEM_NAME = SL2.DATA_ID AND SL2.DATA_TYPE = 'FINANCIAL8'
	WHERE U.UNIVERSITY_KIND = 'Public' AND U.UNIVERSITY_TYPE NOT IN ('Mil','Air') AND U.ACTIVE = 'Y' and BUDGET_TYPE = 'A'
	GROUP BY
	YEAR, U.UNIVERSITY_ID, U.UNIVERSITY_KIND, U.UNIVERSITY_TYPE, S8.ACTIVE,
	sl.DATA_NAME, SL1.DATA_NAME, U.UNIVERSITY_NAME,sl2.DATA_NAME, sl2.SORTING_CODE
	order by YEAR, u.UNIVERSITY_ID, sl2.SORTING_CODE");
            base.DetailSql = "";
            base.Formtype = Type;
            base.DataBind();
        }
        public override void BeginCreateSumResult(ref DataTable dt)
        {
            switch (Formtype)
            {
                case FormType.Sum:
                    dt = (from row in base.FilterDataTable.AsEnumerable()
                          group row by
                          new
                          {
                              YEAR = row.Field<int>("YEAR")
                          } into g
                          orderby g.Key.YEAR
                          select new
                          {
                              YEAR = g.Key.YEAR.ToString(),
                              D_1_COUNT = string.Empty,
                              D_5_COUNT = g.Sum(x => double.Parse(x["D_5_COUNT"].ToString()))
                          }).AsDataTable();
                    break;
            }

            base.BeginCreateSumResult(ref dt);
        }
        public IQueryable<Table> PagerResult()
        {
            throw new NotImplementedException();
        }
    }

    //    public class Finance1_2 : Statisticalform, FormField
    //    {
    //        public Finance1_2(FormType Type)
    //            : base()
    //        {
    //            base.Table = "Finance1_2";
    //            base.SumHeaderColumns = 9;
    //            base.DetailHeaderColumns = 9;
    //            base.SumSql = string.Format(@"SELECT
    //YEAR,UNIVERSITY_ID,UKIND,UTYPE,ACTIVE
    //--,D_1_COUNT
    //,D_2_COUNT,D_3_COUNT,
    //ISNULL(SUM(D_4_COUNT),0) AS D_4_COUNT,ISNULL(SUM(D_5_COUNT),0) AS D_5_COUNT,ISNULL(SUM(D_6_COUNT),0) AS D_6_COUNT
    //,ISNULL(SUM(D_7_COUNT),0) AS D_7_COUNT,ISNULL(SUM(D_8_COUNT),0) AS D_8_COUNT,ISNULL(SUM(D_9_COUNT),0) AS D_9_COUNT
    //FROM
    //(
    //SELECT
    //YEAR, U.UNIVERSITY_ID, U.UNIVERSITY_KIND AS UKIND, U.UNIVERSITY_TYPE AS UTYPE, S8.ACTIVE,
    //--SL.DATA_NAME AS D_1_COUNT, 
    //SL1.DATA_NAME AS D_2_COUNT, 
    //U.UNIVERSITY_NAME AS D_3_COUNT,
    //CASE WHEN S8.BUDGET_TYPE = 'A' AND ITEM_NAME = 'A1' THEN SUM(DOLLAR) END AS D_4_COUNT,
    //CASE WHEN S8.BUDGET_TYPE = 'A' AND ITEM_NAME = 'A11' THEN SUM(DOLLAR) END AS D_5_COUNT,
    //CASE WHEN S8.BUDGET_TYPE = 'A' AND ITEM_NAME = 'A19' THEN SUM(DOLLAR) END AS D_6_COUNT,
    //CASE WHEN S8.BUDGET_TYPE = 'B' AND ITEM_NAME = 'A1' THEN SUM(DOLLAR) END AS D_7_COUNT,
    //CASE WHEN S8.BUDGET_TYPE = 'B' AND ITEM_NAME = 'A11' THEN SUM(DOLLAR) END AS D_8_COUNT,
    //CASE WHEN S8.BUDGET_TYPE = 'B' AND ITEM_NAME = 'A19' THEN SUM(DOLLAR) END AS D_9_COUNT
    //FROM SYS_RPT_FINANCIAL8 S8
    //JOIN SYS_RPT_MST AS RM ON RM.RPT_MST_KEY = S8.RPT_MST_KEY
    //JOIN SYS_B_UNIVERSITY U ON S8.UNIVERSITY_KEY = U.UNIVERSITY_KEY
    //JOIN SSYS_COMBOBOX_LIST AS SL ON UPPER(U.UNIVERSITY_KIND) = SL.DATA_ID AND SL.DATA_TYPE = 'BUILD_TYPE'
    //JOIN SSYS_COMBOBOX_LIST AS SL1 ON U.UNIVERSITY_TYPE = SL1.DATA_ID AND SL1.DATA_TYPE = 'UNIVERSITY_TYPE'
    //WHERE U.UNIVERSITY_KIND = 'Private' AND U.ACTIVE = 'Y'
    //GROUP BY
    //YEAR, U.UNIVERSITY_ID, U.UNIVERSITY_KIND, U.UNIVERSITY_TYPE
    //--, SL.DATA_NAME
    //, SL1.DATA_NAME, U.UNIVERSITY_NAME,ITEM_NAME,BUDGET_TYPE,S8.ACTIVE
    //) A
    //WHERE D_4_COUNT != 0 OR D_5_COUNT != 0  OR D_6_COUNT != 0 OR D_7_COUNT != 0 OR D_8_COUNT != 0  OR D_9_COUNT != 0
    //GROUP BY
    //YEAR,UNIVERSITY_ID,UKIND,UTYPE
    //--,D_1_COUNT
    //,D_2_COUNT,D_3_COUNT
    //--,D_4_COUNT
    //,ACTIVE
    //ORDER BY UNIVERSITY_ID,YEAR");
    //            base.DetailSql = "";
    //            base.Formtype = Type;
    //            base.DataBind();
    //        }
    //        public override void BeginCreateSumResult(ref DataTable dt)
    //        {
    //            switch (Formtype)
    //            {
    //                case FormType.Sum:
    //                    dt = (from row in base.FilterDataTable.AsEnumerable()
    //                          group row by
    //                          new
    //                          {
    //                              YEAR = row.Field<int>("YEAR")
    //                          } into g
    //                          orderby g.Key.YEAR
    //                          select new
    //                          {
    //                              YEAR = g.Key.YEAR.ToString(),
    //                              D_1_COUNT = string.Empty,
    //                              D_4_COUNT = g.Sum(x => double.Parse(x["D_4_COUNT"].ToString())),
    //                              D_5_COUNT = g.Sum(x => double.Parse(x["D_5_COUNT"].ToString())),
    //                              D_6_COUNT = g.Sum(x => double.Parse(x["D_6_COUNT"].ToString())),
    //                              D_7_COUNT = g.Sum(x => double.Parse(x["D_7_COUNT"].ToString())),
    //                              D_8_COUNT = g.Sum(x => double.Parse(x["D_8_COUNT"].ToString())),
    //                              D_9_COUNT = g.Sum(x => double.Parse(x["D_9_COUNT"].ToString()))
    //                          }).AsDataTable();
    //                    break;
    //            }

    //            base.BeginCreateSumResult(ref dt);
    //        }
    //        public IQueryable<Table> PagerResult()
    //        {
    //            throw new NotImplementedException();
    //        }
    //    }

    //    public class Finance2 : Statisticalform, FormField
    //    {
    //        public Finance2(FormType Type)
    //            : base()
    //        {
    //            base.Table = "Finance2";
    //            base.SumHeaderColumns = 9;
    //            base.DetailHeaderColumns = 10;
    //            base.SumSql = string.Format(@"SELECT
    //YEAR,UNIVERSITY_ID,UKIND,UTYPE,FILTER1,
    //D_1_COUNT,D_2_COUNT,D_3_COUNT,D_4_COUNT,
    //ISNULL(SUM(D_5_COUNT),0) AS D_5_COUNT,ISNULL(SUM(D_6_COUNT),0) AS D_6_COUNT,ISNULL(SUM(D_7_COUNT),0) AS D_7_COUNT,
    //ISNULL(SUM(D_8_COUNT),0) AS D_8_COUNT,ISNULL(SUM(D_9_COUNT),0) AS D_9_COUNT,ISNULL(SUM(D_10_COUNT),0) AS D_10_COUNT,
    //ISNULL(SUM(D_11_COUNT),0) AS D_11_COUNT,ISNULL(SUM(D_12_COUNT),0) AS D_12_COUNT,ISNULL(SUM(D_13_COUNT),0) AS D_13_COUNT
    //,ISNULL(SUM(D_14_COUNT),0) AS D_14_COUNT
    //,ACTIVE
    //FROM
    //(
    //SELECT
    //YEAR, U.UNIVERSITY_ID, U.UNIVERSITY_KIND AS UKIND, U.UNIVERSITY_TYPE AS UTYPE, 'A' AS FILTER1,S8.ACTIVE,
    //SL.DATA_NAME AS D_1_COUNT, 
    //SL1.DATA_NAME AS D_2_COUNT, 
    //U.UNIVERSITY_NAME AS D_3_COUNT,
    //'預算' AS D_4_COUNT,
    //CASE WHEN ITEM_NAME = 'A2' THEN SUM(DOLLAR) END AS D_5_COUNT,
    //CASE WHEN ITEM_NAME = 'A3' THEN SUM(DOLLAR) END AS D_6_COUNT,
    //CASE WHEN ITEM_NAME = 'A4' THEN SUM(DOLLAR) END AS D_7_COUNT,
    //CASE WHEN ITEM_NAME = 'A5' THEN SUM(DOLLAR) END AS D_8_COUNT,
    //CASE WHEN ITEM_NAME = 'A6' THEN SUM(DOLLAR) END AS D_9_COUNT,
    //CASE WHEN ITEM_NAME = 'A7' THEN SUM(DOLLAR) END AS D_10_COUNT,
    //CASE WHEN ITEM_NAME = 'A8' THEN SUM(DOLLAR) END AS D_11_COUNT,
    //CASE WHEN ITEM_NAME = 'A9' THEN SUM(DOLLAR) END AS D_12_COUNT,
    //CASE WHEN ITEM_NAME = 'A10' THEN SUM(DOLLAR) END AS D_13_COUNT,
    //CASE WHEN ITEM_NAME = 'A1' THEN SUM(DOLLAR) END AS D_14_COUNT
    //FROM SYS_RPT_FINANCIAL8 S8
    //JOIN SYS_RPT_MST AS RM ON RM.RPT_MST_KEY = S8.RPT_MST_KEY
    //JOIN SYS_B_UNIVERSITY U ON S8.UNIVERSITY_KEY = U.UNIVERSITY_KEY
    //JOIN SSYS_COMBOBOX_LIST AS SL ON UPPER(U.UNIVERSITY_KIND) = SL.DATA_ID AND SL.DATA_TYPE = 'BUILD_TYPE'
    //JOIN SSYS_COMBOBOX_LIST AS SL1 ON U.UNIVERSITY_TYPE = SL1.DATA_ID AND SL1.DATA_TYPE = 'UNIVERSITY_TYPE'
    //WHERE S8.BUDGET_TYPE = 'A' AND U.UNIVERSITY_TYPE NOT IN ('Mil','Air') AND U.ACTIVE = 'Y'
    //GROUP BY
    //YEAR, U.UNIVERSITY_ID, U.UNIVERSITY_KIND, U.UNIVERSITY_TYPE, SL.DATA_NAME, SL1.DATA_NAME, U.UNIVERSITY_NAME,ITEM_NAME,S8.ACTIVE
    //UNION
    //SELECT
    //YEAR, U.UNIVERSITY_ID, U.UNIVERSITY_KIND AS UKIND, U.UNIVERSITY_TYPE AS UTYPE, 'B' AS FILTER1,S8.ACTIVE,
    //SL.DATA_NAME AS D_1_COUNT, 
    //SL1.DATA_NAME AS D_2_COUNT, 
    //U.UNIVERSITY_NAME AS D_3_COUNT,
    //'決算' AS D_4_COUNT,
    //CASE WHEN ITEM_NAME = 'A2' THEN SUM(DOLLAR) END AS D_5_COUNT,
    //CASE WHEN ITEM_NAME = 'A3' THEN SUM(DOLLAR) END AS D_6_COUNT,
    //CASE WHEN ITEM_NAME = 'A4' THEN SUM(DOLLAR) END AS D_7_COUNT,
    //CASE WHEN ITEM_NAME = 'A5' THEN SUM(DOLLAR) END AS D_8_COUNT,
    //CASE WHEN ITEM_NAME = 'A6' THEN SUM(DOLLAR) END AS D_9_COUNT,
    //CASE WHEN ITEM_NAME = 'A7' THEN SUM(DOLLAR) END AS D_10_COUNT,
    //CASE WHEN ITEM_NAME = 'A8' THEN SUM(DOLLAR) END AS D_11_COUNT,
    //CASE WHEN ITEM_NAME = 'A9' THEN SUM(DOLLAR) END AS D_12_COUNT,
    //CASE WHEN ITEM_NAME = 'A10' THEN SUM(DOLLAR) END AS D_13_COUNT,
    //CASE WHEN ITEM_NAME = 'A1' THEN SUM(DOLLAR) END AS D_14_COUNT
    //FROM SYS_RPT_FINANCIAL8 S8
    //JOIN SYS_RPT_MST AS RM ON RM.RPT_MST_KEY = S8.RPT_MST_KEY
    //JOIN SYS_B_UNIVERSITY U ON S8.UNIVERSITY_KEY = U.UNIVERSITY_KEY
    //JOIN SSYS_COMBOBOX_LIST AS SL ON UPPER(U.UNIVERSITY_KIND) = SL.DATA_ID AND SL.DATA_TYPE = 'BUILD_TYPE'
    //JOIN SSYS_COMBOBOX_LIST AS SL1 ON U.UNIVERSITY_TYPE = SL1.DATA_ID AND SL1.DATA_TYPE = 'UNIVERSITY_TYPE'
    //WHERE S8.BUDGET_TYPE = 'B' AND U.UNIVERSITY_TYPE NOT IN ('Mil','Air') AND U.ACTIVE = 'Y'
    //GROUP BY
    //YEAR, U.UNIVERSITY_ID, U.UNIVERSITY_KIND, U.UNIVERSITY_TYPE, SL.DATA_NAME, SL1.DATA_NAME, U.UNIVERSITY_NAME,ITEM_NAME,S8.ACTIVE
    //) A
    //WHERE D_5_COUNT != 0 OR D_6_COUNT != 0 OR D_7_COUNT != 0 OR D_8_COUNT != 0 OR D_9_COUNT != 0 OR D_10_COUNT != 0 OR D_11_COUNT != 0 OR D_12_COUNT != 0 OR D_13_COUNT != 0 OR D_14_COUNT != 0
    //GROUP BY
    //YEAR,UNIVERSITY_ID,UKIND,UTYPE,D_1_COUNT,D_2_COUNT,D_3_COUNT,D_4_COUNT,FILTER1,ACTIVE
    //ORDER BY UNIVERSITY_ID,YEAR,FILTER1");
    //            base.DetailSql = "";
    //            base.Formtype = Type;
    //            base.DataBind();
    //        }
    //        public override void BeginCreateSumResult(ref DataTable dt)
    //        {
    //            switch (Formtype)
    //            {
    //                case FormType.Sum:
    //                    dt = (from row in base.FilterDataTable.AsEnumerable()
    //                          group row by
    //                          new
    //                          {
    //                              YEAR = row.Field<int>("YEAR")
    //                          } into g
    //                          orderby g.Key.YEAR
    //                          select new
    //                          {
    //                              YEAR = g.Key.YEAR.ToString(),
    //                              D_1_COUNT = string.Empty,
    //                              D_5_COUNT = g.Sum(x => double.Parse(x["D_5_COUNT"].ToString())),
    //                              D_6_COUNT = g.Sum(x => double.Parse(x["D_6_COUNT"].ToString())),
    //                              D_7_COUNT = g.Sum(x => double.Parse(x["D_7_COUNT"].ToString())),
    //                              D_8_COUNT = g.Sum(x => double.Parse(x["D_8_COUNT"].ToString())),
    //                              D_9_COUNT = g.Sum(x => double.Parse(x["D_9_COUNT"].ToString())),
    //                              D_10_COUNT = g.Sum(x => double.Parse(x["D_10_COUNT"].ToString())),
    //                              D_11_COUNT = g.Sum(x => double.Parse(x["D_11_COUNT"].ToString())),
    //                              D_12_COUNT = g.Sum(x => double.Parse(x["D_12_COUNT"].ToString())),
    //                              D_13_COUNT = g.Sum(x => double.Parse(x["D_13_COUNT"].ToString())),
    //                              D_14_COUNT = g.Sum(x => double.Parse(x["D_14_COUNT"].ToString()))                              
    //                          }).AsDataTable();
    //                    break;
    //            }

    //            base.BeginCreateSumResult(ref dt);
    //        }
    //        public IQueryable<Table> PagerResult()
    //        {
    //            throw new NotImplementedException();
    //        }
    //    }

    public class Finance2_1 : Statisticalform, FormField
    {
        public Finance2_1(FormType Type)
            : base()
        {
            base.Table = "Finance2_1";
            base.SumHeaderColumns = 6;
            base.DetailHeaderColumns = 14;
            base.SumSql = string.Format(@"	select
	YEAR, U.UNIVERSITY_ID, U.UNIVERSITY_KIND AS UKIND, U.UNIVERSITY_TYPE AS UTYPE, S8.ACTIVE,
	sl.DATA_NAME as  D_1_COUNT, 
	SL1.DATA_NAME AS D_2_COUNT, 
	U.UNIVERSITY_NAME AS D_3_COUNT,
	sl2.DATA_NAME AS D_4_COUNT,
	SUM(ISNULL(DOLLAR,0)) AS D_5_COUNT	
	FROM SYS_RPT_FINANCIAL8 S8
	JOIN SYS_RPT_MST AS RM ON RM.RPT_MST_KEY = S8.RPT_MST_KEY
	JOIN SYS_B_UNIVERSITY U ON S8.UNIVERSITY_KEY = U.UNIVERSITY_KEY
	JOIN SSYS_COMBOBOX_LIST AS SL ON UPPER(U.UNIVERSITY_KIND) = SL.DATA_ID AND SL.DATA_TYPE = 'BUILD_TYPE'
	JOIN SSYS_COMBOBOX_LIST AS SL1 ON U.UNIVERSITY_TYPE = SL1.DATA_ID AND SL1.DATA_TYPE = 'UNIVERSITY_TYPE'
	JOIN SSYS_COMBOBOX_LIST AS SL2 ON s8.ITEM_NAME = SL2.DATA_ID AND SL2.DATA_TYPE = 'FINANCIAL8'
	WHERE U.UNIVERSITY_KIND = 'Public' AND U.UNIVERSITY_TYPE NOT IN ('Mil','Air') AND U.ACTIVE = 'Y' and BUDGET_TYPE = 'B'
	GROUP BY
	YEAR, U.UNIVERSITY_ID, U.UNIVERSITY_KIND, U.UNIVERSITY_TYPE, S8.ACTIVE,
	sl.DATA_NAME, SL1.DATA_NAME, U.UNIVERSITY_NAME,sl2.DATA_NAME, sl2.SORTING_CODE
	order by YEAR, u.UNIVERSITY_ID, sl2.SORTING_CODE");
            base.DetailSql = "";
            base.Formtype = Type;
            base.DataBind();
        }
        public override void BeginCreateSumResult(ref DataTable dt)
        {
            switch (Formtype)
            {
                case FormType.Sum:
                    dt = (from row in base.FilterDataTable.AsEnumerable()
                          group row by
                          new
                          {
                              YEAR = row.Field<int>("YEAR")
                          } into g
                          orderby g.Key.YEAR
                          select new
                          {
                              YEAR = g.Key.YEAR.ToString(),
                              D_1_COUNT = string.Empty,
                              D_5_COUNT = g.Sum(x => double.Parse(x["D_5_COUNT"].ToString()))
                          }).AsDataTable();
                    break;
            }

            base.BeginCreateSumResult(ref dt);
        }
        public IQueryable<Table> PagerResult()
        {
            throw new NotImplementedException();
        }
    }

    //    public class Finance2_2 : Statisticalform, FormField
    //    {
    //        public Finance2_2(FormType Type)
    //            : base()
    //        {
    //            base.Table = "Finance2_2";
    //            base.SumHeaderColumns = 14;
    //            base.DetailHeaderColumns = 14;
    //            base.SumSql = string.Format(@"SELECT
    //YEAR,UNIVERSITY_ID,UTYPE,FILTER1,
    //D_2_COUNT,D_3_COUNT,D_4_COUNT,
    //ISNULL(SUM(D_5_COUNT),0) AS D_5_COUNT,ISNULL(SUM(D_6_COUNT),0) AS D_6_COUNT,ISNULL(SUM(D_7_COUNT),0) AS D_7_COUNT,
    //ISNULL(SUM(D_8_COUNT),0) AS D_8_COUNT,ISNULL(SUM(D_9_COUNT),0) AS D_9_COUNT,ISNULL(SUM(D_10_COUNT),0) AS D_10_COUNT,
    //ISNULL(SUM(D_11_COUNT),0) AS D_11_COUNT,ISNULL(SUM(D_12_COUNT),0) AS D_12_COUNT,ISNULL(SUM(D_13_COUNT),0) AS D_13_COUNT
    //,ISNULL(SUM(D_14_COUNT),0) AS D_14_COUNT
    //,ACTIVE
    //FROM
    //(
    //SELECT
    //YEAR, U.UNIVERSITY_ID, U.UNIVERSITY_TYPE AS UTYPE, 'A' AS FILTER1,S8.ACTIVE,
    //SL1.DATA_NAME AS D_2_COUNT, 
    //U.UNIVERSITY_NAME AS D_3_COUNT,
    //'預算' AS D_4_COUNT,
    //CASE WHEN ITEM_NAME = 'A2' THEN SUM(DOLLAR) END AS D_5_COUNT,
    //CASE WHEN ITEM_NAME = 'A3' THEN SUM(DOLLAR) END AS D_6_COUNT,
    //CASE WHEN ITEM_NAME = 'A4' THEN SUM(DOLLAR) END AS D_7_COUNT,
    //CASE WHEN ITEM_NAME = 'A5' THEN SUM(DOLLAR) END AS D_8_COUNT,
    //CASE WHEN ITEM_NAME = 'A6' THEN SUM(DOLLAR) END AS D_9_COUNT,
    //CASE WHEN ITEM_NAME = 'A7' THEN SUM(DOLLAR) END AS D_10_COUNT,
    //CASE WHEN ITEM_NAME = 'A8' THEN SUM(DOLLAR) END AS D_11_COUNT,
    //CASE WHEN ITEM_NAME = 'A9' THEN SUM(DOLLAR) END AS D_12_COUNT,
    //CASE WHEN ITEM_NAME = 'A10' THEN SUM(DOLLAR) END AS D_13_COUNT,
    //CASE WHEN ITEM_NAME = 'A1' THEN SUM(DOLLAR) END AS D_14_COUNT
    //FROM SYS_RPT_FINANCIAL8 S8
    //JOIN SYS_RPT_MST AS RM ON RM.RPT_MST_KEY = S8.RPT_MST_KEY
    //JOIN SYS_B_UNIVERSITY U ON S8.UNIVERSITY_KEY = U.UNIVERSITY_KEY
    //JOIN SSYS_COMBOBOX_LIST AS SL ON UPPER(U.UNIVERSITY_KIND) = SL.DATA_ID AND SL.DATA_TYPE = 'BUILD_TYPE'
    //JOIN SSYS_COMBOBOX_LIST AS SL1 ON U.UNIVERSITY_TYPE = SL1.DATA_ID AND SL1.DATA_TYPE = 'UNIVERSITY_TYPE'
    //WHERE S8.BUDGET_TYPE = 'A' AND U.UNIVERSITY_KIND = 'Private' AND U.UNIVERSITY_TYPE NOT IN ('Mil','Air') AND U.ACTIVE = 'Y'
    //GROUP BY
    //YEAR, U.UNIVERSITY_ID, U.UNIVERSITY_TYPE, SL1.DATA_NAME, U.UNIVERSITY_NAME,ITEM_NAME,S8.ACTIVE
    //UNION
    //SELECT
    //YEAR, U.UNIVERSITY_ID, U.UNIVERSITY_TYPE AS UTYPE, 'B' AS FILTER1,S8.ACTIVE,
    //SL1.DATA_NAME AS D_2_COUNT, 
    //U.UNIVERSITY_NAME AS D_3_COUNT,
    //'決算' AS D_4_COUNT,
    //CASE WHEN ITEM_NAME = 'A2' THEN SUM(DOLLAR) END AS D_5_COUNT,
    //CASE WHEN ITEM_NAME = 'A3' THEN SUM(DOLLAR) END AS D_6_COUNT,
    //CASE WHEN ITEM_NAME = 'A4' THEN SUM(DOLLAR) END AS D_7_COUNT,
    //CASE WHEN ITEM_NAME = 'A5' THEN SUM(DOLLAR) END AS D_8_COUNT,
    //CASE WHEN ITEM_NAME = 'A6' THEN SUM(DOLLAR) END AS D_9_COUNT,
    //CASE WHEN ITEM_NAME = 'A7' THEN SUM(DOLLAR) END AS D_10_COUNT,
    //CASE WHEN ITEM_NAME = 'A8' THEN SUM(DOLLAR) END AS D_11_COUNT,
    //CASE WHEN ITEM_NAME = 'A9' THEN SUM(DOLLAR) END AS D_12_COUNT,
    //CASE WHEN ITEM_NAME = 'A10' THEN SUM(DOLLAR) END AS D_13_COUNT,
    //CASE WHEN ITEM_NAME = 'A1' THEN SUM(DOLLAR) END AS D_14_COUNT
    //FROM SYS_RPT_FINANCIAL8 S8
    //JOIN SYS_RPT_MST AS RM ON RM.RPT_MST_KEY = S8.RPT_MST_KEY
    //JOIN SYS_B_UNIVERSITY U ON S8.UNIVERSITY_KEY = U.UNIVERSITY_KEY
    //JOIN SSYS_COMBOBOX_LIST AS SL ON UPPER(U.UNIVERSITY_KIND) = SL.DATA_ID AND SL.DATA_TYPE = 'BUILD_TYPE'
    //JOIN SSYS_COMBOBOX_LIST AS SL1 ON U.UNIVERSITY_TYPE = SL1.DATA_ID AND SL1.DATA_TYPE = 'UNIVERSITY_TYPE'
    //WHERE S8.BUDGET_TYPE = 'B' AND U.UNIVERSITY_KIND = 'Private' AND U.ACTIVE = 'Y'
    //GROUP BY
    //YEAR, U.UNIVERSITY_ID, U.UNIVERSITY_TYPE, SL1.DATA_NAME, U.UNIVERSITY_NAME,ITEM_NAME,S8.ACTIVE
    //) A
    //WHERE D_5_COUNT != 0 OR D_6_COUNT != 0 OR D_7_COUNT != 0 OR D_8_COUNT != 0 OR D_9_COUNT != 0 OR D_10_COUNT != 0 OR D_11_COUNT != 0 OR D_12_COUNT != 0 OR D_13_COUNT != 0 OR D_14_COUNT != 0
    //GROUP BY
    //YEAR,UNIVERSITY_ID,UTYPE,D_2_COUNT,D_3_COUNT,D_4_COUNT,FILTER1,ACTIVE
    //ORDER BY UNIVERSITY_ID,YEAR,FILTER1");
    //            base.DetailSql = "";
    //            base.Formtype = Type;
    //            base.DataBind();
    //        }
    //        public override void BeginCreateSumResult(ref DataTable dt)
    //        {
    //            switch (Formtype)
    //            {
    //                case FormType.Sum:
    //                    dt = (from row in base.FilterDataTable.AsEnumerable()
    //                          group row by
    //                          new
    //                          {
    //                              YEAR = row.Field<int>("YEAR")
    //                          } into g
    //                          orderby g.Key.YEAR
    //                          select new
    //                          {
    //                              YEAR = g.Key.YEAR.ToString(),
    //                              D_1_COUNT = string.Empty,
    //                              D_5_COUNT = g.Sum(x => double.Parse(x["D_5_COUNT"].ToString())),
    //                              D_6_COUNT = g.Sum(x => double.Parse(x["D_6_COUNT"].ToString())),
    //                              D_7_COUNT = g.Sum(x => double.Parse(x["D_7_COUNT"].ToString())),
    //                              D_8_COUNT = g.Sum(x => double.Parse(x["D_8_COUNT"].ToString())),
    //                              D_9_COUNT = g.Sum(x => double.Parse(x["D_9_COUNT"].ToString())),
    //                              D_10_COUNT = g.Sum(x => double.Parse(x["D_10_COUNT"].ToString())),
    //                              D_11_COUNT = g.Sum(x => double.Parse(x["D_11_COUNT"].ToString())),
    //                              D_12_COUNT = g.Sum(x => double.Parse(x["D_12_COUNT"].ToString())),
    //                              D_13_COUNT = g.Sum(x => double.Parse(x["D_13_COUNT"].ToString())),
    //                              D_14_COUNT = g.Sum(x => double.Parse(x["D_14_COUNT"].ToString()))
    //                          }).AsDataTable();
    //                    break;
    //            }

    //            base.BeginCreateSumResult(ref dt);
    //        }
    //        public IQueryable<Table> PagerResult()
    //        {
    //            throw new NotImplementedException();
    //        }
    //    }

    //    public class Finance3 : Statisticalform, FormField
    //    {
    //        public Finance3(FormType Type)
    //            : base()
    //        {
    //            base.Table = "Finance3";
    //            base.SumHeaderColumns = 12;
    //            base.DetailHeaderColumns = 10;
    //            base.SumSql = string.Format(@"SELECT
    //YEAR,UNIVERSITY_ID,UKIND,UTYPE,FILTER1,ACTIVE,
    //D_1_COUNT,D_2_COUNT,D_3_COUNT,D_4_COUNT,
    //ISNULL(SUM(D_5_COUNT),0) AS D_5_COUNT,ISNULL(SUM(D_6_COUNT),0) AS D_6_COUNT,ISNULL(SUM(D_7_COUNT),0) AS D_7_COUNT,
    //ISNULL(SUM(D_8_COUNT),0) AS D_8_COUNT,ISNULL(SUM(D_9_COUNT),0) AS D_9_COUNT,ISNULL(SUM(D_10_COUNT),0) AS D_10_COUNT,
    //ISNULL(SUM(D_11_COUNT),0) AS D_11_COUNT
    //FROM
    //(
    //SELECT
    //YEAR, U.UNIVERSITY_ID, U.UNIVERSITY_KIND AS UKIND, U.UNIVERSITY_TYPE AS UTYPE, 'A' AS FILTER1,S8.ACTIVE,
    //SL.DATA_NAME AS D_1_COUNT, 
    //SL1.DATA_NAME AS D_2_COUNT, 
    //U.UNIVERSITY_NAME AS D_3_COUNT,
    //'預算' AS D_4_COUNT,
    //CASE WHEN ITEM_NAME = 'A13' THEN SUM(DOLLAR) END AS D_5_COUNT,
    //CASE WHEN ITEM_NAME = 'A14' THEN SUM(DOLLAR) END AS D_6_COUNT,
    //CASE WHEN ITEM_NAME = 'A15' THEN SUM(DOLLAR) END AS D_7_COUNT,
    //CASE WHEN ITEM_NAME = 'A12' THEN SUM(DOLLAR) END AS D_8_COUNT,
    //CASE WHEN ITEM_NAME = 'A17' THEN SUM(DOLLAR) END AS D_9_COUNT,
    //CASE WHEN ITEM_NAME = 'A18' THEN SUM(DOLLAR) END AS D_10_COUNT,
    //CASE WHEN ITEM_NAME = 'A16' THEN SUM(DOLLAR) END AS D_11_COUNT
    //FROM SYS_RPT_FINANCIAL8 S8
    //JOIN SYS_RPT_MST AS RM ON RM.RPT_MST_KEY = S8.RPT_MST_KEY
    //JOIN SYS_B_UNIVERSITY U ON S8.UNIVERSITY_KEY = U.UNIVERSITY_KEY
    //JOIN SSYS_COMBOBOX_LIST AS SL ON UPPER(U.UNIVERSITY_KIND) = SL.DATA_ID AND SL.DATA_TYPE = 'BUILD_TYPE'
    //JOIN SSYS_COMBOBOX_LIST AS SL1 ON U.UNIVERSITY_TYPE = SL1.DATA_ID AND SL1.DATA_TYPE = 'UNIVERSITY_TYPE'
    //WHERE S8.BUDGET_TYPE = 'A' AND U.UNIVERSITY_TYPE NOT IN ('Mil','Air') AND U.ACTIVE = 'Y'
    //GROUP BY
    //YEAR, U.UNIVERSITY_ID, U.UNIVERSITY_KIND, U.UNIVERSITY_TYPE, SL.DATA_NAME, SL1.DATA_NAME, U.UNIVERSITY_NAME,ITEM_NAME,S8.ACTIVE
    //UNION
    //SELECT
    //YEAR, U.UNIVERSITY_ID, U.UNIVERSITY_KIND AS UKIND, U.UNIVERSITY_TYPE AS UTYPE, 'B' AS FILTER1,S8.ACTIVE,
    //SL.DATA_NAME AS D_1_COUNT, 
    //SL1.DATA_NAME AS D_2_COUNT, 
    //U.UNIVERSITY_NAME AS D_3_COUNT,
    //'決算' AS D_4_COUNT,
    //CASE WHEN ITEM_NAME = 'B13' THEN SUM(DOLLAR) END AS D_5_COUNT,
    //CASE WHEN ITEM_NAME = 'B14' THEN SUM(DOLLAR) END AS D_6_COUNT,
    //CASE WHEN ITEM_NAME = 'B15' THEN SUM(DOLLAR) END AS D_7_COUNT,
    //CASE WHEN ITEM_NAME = 'B12' THEN SUM(DOLLAR) END AS D_8_COUNT,
    //CASE WHEN ITEM_NAME = 'B17' THEN SUM(DOLLAR) END AS D_9_COUNT,
    //CASE WHEN ITEM_NAME = 'B18' THEN SUM(DOLLAR) END AS D_10_COUNT,
    //CASE WHEN ITEM_NAME = 'B16' THEN SUM(DOLLAR) END AS D_11_COUNT
    //FROM SYS_RPT_FINANCIAL8 S8
    //JOIN SYS_RPT_MST AS RM ON RM.RPT_MST_KEY = S8.RPT_MST_KEY
    //JOIN SYS_B_UNIVERSITY U ON S8.UNIVERSITY_KEY = U.UNIVERSITY_KEY
    //JOIN SSYS_COMBOBOX_LIST AS SL ON UPPER(U.UNIVERSITY_KIND) = SL.DATA_ID AND SL.DATA_TYPE = 'BUILD_TYPE'
    //JOIN SSYS_COMBOBOX_LIST AS SL1 ON U.UNIVERSITY_TYPE = SL1.DATA_ID AND SL1.DATA_TYPE = 'UNIVERSITY_TYPE'
    //WHERE S8.BUDGET_TYPE = 'B' AND U.UNIVERSITY_TYPE NOT IN ('Mil','Air') AND U.ACTIVE = 'Y'
    //GROUP BY
    //YEAR, U.UNIVERSITY_ID, U.UNIVERSITY_KIND, U.UNIVERSITY_TYPE, SL.DATA_NAME, SL1.DATA_NAME, U.UNIVERSITY_NAME,ITEM_NAME,S8.ACTIVE
    //) A
    //WHERE D_5_COUNT != 0 OR D_6_COUNT != 0 OR D_7_COUNT != 0 OR D_8_COUNT != 0 OR D_9_COUNT != 0 OR D_10_COUNT != 0 OR D_11_COUNT != 0
    //GROUP BY
    //YEAR,UNIVERSITY_ID,UKIND,UTYPE,D_1_COUNT,D_2_COUNT,D_3_COUNT,D_4_COUNT,FILTER1,ACTIVE
    //ORDER BY UNIVERSITY_ID,YEAR, FILTER1");
    //            base.DetailSql = "";
    //            base.Formtype = Type;
    //            base.DataBind();
    //        }
    //        public override void BeginCreateSumResult(ref DataTable dt)
    //        {
    //            switch (Formtype)
    //            {
    //                case FormType.Sum:
    //                    dt = (from row in base.FilterDataTable.AsEnumerable()
    //                          group row by
    //                          new
    //                          {
    //                              YEAR = row.Field<int>("YEAR")
    //                          } into g
    //                          orderby g.Key.YEAR
    //                          select new
    //                          {
    //                              YEAR = g.Key.YEAR.ToString(),
    //                              D_1_COUNT = string.Empty,
    //                              D_5_COUNT = g.Sum(x => double.Parse(x["D_5_COUNT"].ToString())),
    //                              D_6_COUNT = g.Sum(x => double.Parse(x["D_6_COUNT"].ToString())),
    //                              D_7_COUNT = g.Sum(x => double.Parse(x["D_7_COUNT"].ToString())),
    //                              D_8_COUNT = g.Sum(x => double.Parse(x["D_8_COUNT"].ToString())),
    //                              D_9_COUNT = g.Sum(x => double.Parse(x["D_9_COUNT"].ToString())),
    //                              D_10_COUNT = g.Sum(x => double.Parse(x["D_10_COUNT"].ToString())),
    //                              D_11_COUNT = g.Sum(x => double.Parse(x["D_11_COUNT"].ToString()))                              
    //                          }).AsDataTable();
    //                    break;
    //            }

    //            base.BeginCreateSumResult(ref dt);
    //        }
    //        public IQueryable<Table> PagerResult()
    //        {
    //            throw new NotImplementedException();
    //        }
    //    }

    public class Finance3_1 : Statisticalform, FormField
    {
        public Finance3_1(FormType Type)
            : base()
        {
            base.Table = "Finance3_1";
            base.SumHeaderColumns = 6;
            base.DetailHeaderColumns = 11;
            base.SumSql = string.Format(@"select
YEAR, U.UNIVERSITY_ID, U.UNIVERSITY_KIND AS UKIND
, CASE U.UNIVERSITY_TYPE WHEN 'Rel' THEN 'Reg' ELSE U.UNIVERSITY_TYPE END AS UTYPE
, S8.ACTIVE
, sl.DATA_NAME as  D_1_COUNT
, CASE SL1.DATA_NAME WHEN '宗教研修學院' THEN '一般大學' ELSE SL1.DATA_NAME END AS D_2_COUNT
, U.UNIVERSITY_NAME AS D_3_COUNT
, sl2.DATA_NAME AS D_4_COUNT
,SUM(ISNULL(DOLLAR,0)) AS D_5_COUNT	
FROM SYS_RPT_FINANCIAL8 S8
JOIN SYS_RPT_MST AS RM ON RM.RPT_MST_KEY = S8.RPT_MST_KEY
JOIN SYS_B_UNIVERSITY U ON S8.UNIVERSITY_KEY = U.UNIVERSITY_KEY
JOIN SSYS_COMBOBOX_LIST AS SL ON UPPER(U.UNIVERSITY_KIND) = SL.DATA_ID AND SL.DATA_TYPE = 'BUILD_TYPE'
JOIN SSYS_COMBOBOX_LIST AS SL1 ON U.UNIVERSITY_TYPE = SL1.DATA_ID AND SL1.DATA_TYPE = 'UNIVERSITY_TYPE'
JOIN SSYS_COMBOBOX_LIST AS SL2 ON s8.ITEM_NAME = SL2.DATA_ID AND SL2.DATA_TYPE = 'FINANCIAL8'
WHERE U.UNIVERSITY_KIND = 'Private' AND U.UNIVERSITY_TYPE NOT IN ('Mil','Air') AND U.ACTIVE = 'Y' and BUDGET_TYPE = 'A'
GROUP BY
YEAR, U.UNIVERSITY_ID, U.UNIVERSITY_KIND, U.UNIVERSITY_TYPE, S8.ACTIVE,
sl.DATA_NAME, SL1.DATA_NAME, U.UNIVERSITY_NAME,sl2.DATA_NAME, sl2.SORTING_CODE
order by YEAR, u.UNIVERSITY_ID, sl2.SORTING_CODE");
            base.DetailSql = "";
            base.Formtype = Type;
            base.DataBind();
        }
        public override void BeginCreateSumResult(ref DataTable dt)
        {
            switch (Formtype)
            {
                case FormType.Sum:
                    dt = (from row in base.FilterDataTable.AsEnumerable()
                          group row by
                          new
                          {
                              YEAR = row.Field<int>("YEAR")
                          } into g
                          orderby g.Key.YEAR
                          select new
                          {
                              YEAR = g.Key.YEAR.ToString(),
                              D_1_COUNT = string.Empty,
                              D_5_COUNT = g.Sum(x => double.Parse(x["D_5_COUNT"].ToString()))
                          }).AsDataTable();
                    break;
            }

            base.BeginCreateSumResult(ref dt);
        }
        public IQueryable<Table> PagerResult()
        {
            throw new NotImplementedException();
        }
    }

    //    public class Finance3_2 : Statisticalform, FormField
    //    {
    //        public Finance3_2(FormType Type)
    //            : base()
    //        {
    //            base.Table = "Finance3_2";
    //            base.SumHeaderColumns = 11;
    //            base.DetailHeaderColumns = 11;
    //            base.SumSql = string.Format(@"SELECT
    //YEAR,UNIVERSITY_ID,UTYPE,FILTER1,ACTIVE,
    //D_2_COUNT,D_3_COUNT,D_4_COUNT,
    //ISNULL(SUM(D_5_COUNT),0) AS D_5_COUNT,ISNULL(SUM(D_6_COUNT),0) AS D_6_COUNT,ISNULL(SUM(D_7_COUNT),0) AS D_7_COUNT,
    //ISNULL(SUM(D_8_COUNT),0) AS D_8_COUNT,ISNULL(SUM(D_9_COUNT),0) AS D_9_COUNT,ISNULL(SUM(D_10_COUNT),0) AS D_10_COUNT,
    //ISNULL(SUM(D_11_COUNT),0) AS D_11_COUNT
    //FROM
    //(
    //SELECT
    //YEAR, U.UNIVERSITY_ID, U.UNIVERSITY_TYPE AS UTYPE, 'A' AS FILTER1,S8.ACTIVE,
    //SL1.DATA_NAME AS D_2_COUNT, 
    //U.UNIVERSITY_NAME AS D_3_COUNT,
    //'預算' AS D_4_COUNT,
    //CASE WHEN ITEM_NAME = 'A13' THEN SUM(DOLLAR) END AS D_5_COUNT,
    //CASE WHEN ITEM_NAME = 'A14' THEN SUM(DOLLAR) END AS D_6_COUNT,
    //CASE WHEN ITEM_NAME = 'A15' THEN SUM(DOLLAR) END AS D_7_COUNT,
    //CASE WHEN ITEM_NAME = 'A12' THEN SUM(DOLLAR) END AS D_8_COUNT,
    //CASE WHEN ITEM_NAME = 'A17' THEN SUM(DOLLAR) END AS D_9_COUNT,
    //CASE WHEN ITEM_NAME = 'A18' THEN SUM(DOLLAR) END AS D_10_COUNT,
    //CASE WHEN ITEM_NAME = 'A16' THEN SUM(DOLLAR) END AS D_11_COUNT
    //FROM SYS_RPT_FINANCIAL8 S8
    //JOIN SYS_RPT_MST AS RM ON RM.RPT_MST_KEY = S8.RPT_MST_KEY
    //JOIN SYS_B_UNIVERSITY U ON S8.UNIVERSITY_KEY = U.UNIVERSITY_KEY
    //JOIN SSYS_COMBOBOX_LIST AS SL ON UPPER(U.UNIVERSITY_KIND) = SL.DATA_ID AND SL.DATA_TYPE = 'BUILD_TYPE'
    //JOIN SSYS_COMBOBOX_LIST AS SL1 ON U.UNIVERSITY_TYPE = SL1.DATA_ID AND SL1.DATA_TYPE = 'UNIVERSITY_TYPE'
    //WHERE S8.BUDGET_TYPE = 'A' AND U.UNIVERSITY_KIND = 'Private' AND U.ACTIVE = 'Y'
    //GROUP BY
    //YEAR, U.UNIVERSITY_ID, U.UNIVERSITY_TYPE, SL1.DATA_NAME, U.UNIVERSITY_NAME,ITEM_NAME,S8.ACTIVE
    //UNION
    //SELECT
    //YEAR, U.UNIVERSITY_ID, U.UNIVERSITY_TYPE AS UTYPE, 'B' AS FILTER1,S8.ACTIVE,
    //SL1.DATA_NAME AS D_2_COUNT, 
    //U.UNIVERSITY_NAME AS D_3_COUNT,
    //'決算' AS D_4_COUNT,
    //CASE WHEN ITEM_NAME = 'A13' THEN SUM(DOLLAR) END AS D_5_COUNT,
    //CASE WHEN ITEM_NAME = 'A14' THEN SUM(DOLLAR) END AS D_6_COUNT,
    //CASE WHEN ITEM_NAME = 'A15' THEN SUM(DOLLAR) END AS D_7_COUNT,
    //CASE WHEN ITEM_NAME = 'A12' THEN SUM(DOLLAR) END AS D_8_COUNT,
    //CASE WHEN ITEM_NAME = 'A17' THEN SUM(DOLLAR) END AS D_9_COUNT,
    //CASE WHEN ITEM_NAME = 'A18' THEN SUM(DOLLAR) END AS D_10_COUNT,
    //CASE WHEN ITEM_NAME = 'A16' THEN SUM(DOLLAR) END AS D_11_COUNT
    //FROM SYS_RPT_FINANCIAL8 S8
    //JOIN SYS_RPT_MST AS RM ON RM.RPT_MST_KEY = S8.RPT_MST_KEY
    //JOIN SYS_B_UNIVERSITY U ON S8.UNIVERSITY_KEY = U.UNIVERSITY_KEY
    //JOIN SSYS_COMBOBOX_LIST AS SL ON UPPER(U.UNIVERSITY_KIND) = SL.DATA_ID AND SL.DATA_TYPE = 'BUILD_TYPE'
    //JOIN SSYS_COMBOBOX_LIST AS SL1 ON U.UNIVERSITY_TYPE = SL1.DATA_ID AND SL1.DATA_TYPE = 'UNIVERSITY_TYPE'
    //WHERE S8.BUDGET_TYPE = 'B' AND U.UNIVERSITY_KIND = 'Private' AND U.ACTIVE = 'Y'
    //GROUP BY
    //YEAR, U.UNIVERSITY_ID, U.UNIVERSITY_TYPE, SL1.DATA_NAME, U.UNIVERSITY_NAME,ITEM_NAME,S8.ACTIVE
    //) A
    //WHERE D_5_COUNT != 0 OR D_6_COUNT != 0 OR D_7_COUNT != 0 OR D_8_COUNT != 0 OR D_9_COUNT != 0 OR D_10_COUNT != 0 OR D_11_COUNT != 0
    //GROUP BY
    //YEAR,UNIVERSITY_ID,UTYPE,D_2_COUNT,D_3_COUNT,D_4_COUNT,FILTER1,ACTIVE
    //ORDER BY UNIVERSITY_ID,YEAR,FILTER1");
    //            base.DetailSql = "";
    //            base.Formtype = Type;
    //            base.DataBind();
    //        }
    //        public override void BeginCreateSumResult(ref DataTable dt)
    //        {
    //            switch (Formtype)
    //            {
    //                case FormType.Sum:
    //                    dt = (from row in base.FilterDataTable.AsEnumerable()
    //                          group row by
    //                          new
    //                          {
    //                              YEAR = row.Field<int>("YEAR")
    //                          } into g
    //                          orderby g.Key.YEAR
    //                          select new
    //                          {
    //                              YEAR = g.Key.YEAR.ToString(),
    //                              D_1_COUNT = string.Empty,
    //                              D_5_COUNT = g.Sum(x => double.Parse(x["D_5_COUNT"].ToString())),
    //                              D_6_COUNT = g.Sum(x => double.Parse(x["D_6_COUNT"].ToString())),
    //                              D_7_COUNT = g.Sum(x => double.Parse(x["D_7_COUNT"].ToString())),
    //                              D_8_COUNT = g.Sum(x => double.Parse(x["D_8_COUNT"].ToString())),
    //                              D_9_COUNT = g.Sum(x => double.Parse(x["D_9_COUNT"].ToString())),
    //                              D_10_COUNT = g.Sum(x => double.Parse(x["D_10_COUNT"].ToString())),
    //                              D_11_COUNT = g.Sum(x => double.Parse(x["D_11_COUNT"].ToString()))
    //                          }).AsDataTable();
    //                    break;
    //            }

    //            base.BeginCreateSumResult(ref dt);
    //        }
    //        public IQueryable<Table> PagerResult()
    //        {
    //            throw new NotImplementedException();
    //        }
    //    }

    //    public class Finance4 : Statisticalform, FormField
    //    {
    //        public Finance4(FormType Type)
    //            : base()
    //        {
    //            base.Table = "Finance4";
    //            base.SumHeaderColumns = 9;
    //            base.DetailHeaderColumns = 10;
    //            base.SumSql = string.Format(@"SELECT
    //YEAR,UNIVERSITY_ID,UKIND,UTYPE,FILTER1,ACTIVE,
    //D_1_COUNT,D_2_COUNT,D_3_COUNT,D_4_COUNT,
    //ISNULL(SUM(D_5_COUNT),0) AS D_5_COUNT
    //FROM
    //(
    //SELECT
    //YEAR, U.UNIVERSITY_ID, U.UNIVERSITY_KIND AS UKIND, U.UNIVERSITY_TYPE AS UTYPE, 'A' AS FILTER1, S8.ACTIVE,
    //SL.DATA_NAME AS D_1_COUNT, 
    //SL1.DATA_NAME AS D_2_COUNT, 
    //U.UNIVERSITY_NAME AS D_3_COUNT,
    //'預算' AS D_4_COUNT,
    //CASE WHEN ITEM_NAME = 'A19' THEN SUM(DOLLAR) END AS D_5_COUNT
    //FROM SYS_RPT_FINANCIAL8 S8
    //JOIN SYS_RPT_MST AS RM ON RM.RPT_MST_KEY = S8.RPT_MST_KEY
    //JOIN SYS_B_UNIVERSITY U ON S8.UNIVERSITY_KEY = U.UNIVERSITY_KEY
    //JOIN SSYS_COMBOBOX_LIST AS SL ON UPPER(U.UNIVERSITY_KIND) = SL.DATA_ID AND SL.DATA_TYPE = 'BUILD_TYPE'
    //JOIN SSYS_COMBOBOX_LIST AS SL1 ON U.UNIVERSITY_TYPE = SL1.DATA_ID AND SL1.DATA_TYPE = 'UNIVERSITY_TYPE'
    //WHERE S8.BUDGET_TYPE = 'A' AND U.UNIVERSITY_TYPE NOT IN ('MIL','AIR') AND U.ACTIVE = 'Y'
    //GROUP BY
    //YEAR, U.UNIVERSITY_ID, U.UNIVERSITY_KIND, U.UNIVERSITY_TYPE, SL.DATA_NAME, SL1.DATA_NAME, U.UNIVERSITY_NAME,ITEM_NAME,S8.ACTIVE
    //UNION
    //SELECT
    //YEAR, U.UNIVERSITY_ID, U.UNIVERSITY_KIND AS UKIND, U.UNIVERSITY_TYPE AS UTYPE, 'B' AS FILTER1, S8.ACTIVE,
    //SL.DATA_NAME AS D_1_COUNT, 
    //SL1.DATA_NAME AS D_2_COUNT, 
    //U.UNIVERSITY_NAME AS D_3_COUNT,
    //'決算' AS D_4_COUNT,
    //CASE WHEN ITEM_NAME = 'A19' THEN SUM(DOLLAR) END AS D_5_COUNT
    //FROM SYS_RPT_FINANCIAL8 S8
    //JOIN SYS_RPT_MST AS RM ON RM.RPT_MST_KEY = S8.RPT_MST_KEY
    //JOIN SYS_B_UNIVERSITY U ON S8.UNIVERSITY_KEY = U.UNIVERSITY_KEY
    //JOIN SSYS_COMBOBOX_LIST AS SL ON UPPER(U.UNIVERSITY_KIND) = SL.DATA_ID AND SL.DATA_TYPE = 'BUILD_TYPE'
    //JOIN SSYS_COMBOBOX_LIST AS SL1 ON U.UNIVERSITY_TYPE = SL1.DATA_ID AND SL1.DATA_TYPE = 'UNIVERSITY_TYPE'
    //WHERE S8.BUDGET_TYPE = 'B' AND U.UNIVERSITY_TYPE NOT IN ('MIL','AIR') AND U.ACTIVE = 'Y'
    //GROUP BY
    //YEAR, U.UNIVERSITY_ID, U.UNIVERSITY_KIND, U.UNIVERSITY_TYPE, SL.DATA_NAME, SL1.DATA_NAME, U.UNIVERSITY_NAME,ITEM_NAME, S8.ACTIVE
    //) A
    //WHERE D_5_COUNT != 0
    //GROUP BY
    //YEAR,UNIVERSITY_ID,UKIND,UTYPE,D_1_COUNT,D_2_COUNT,D_3_COUNT,D_4_COUNT,FILTER1, ACTIVE
    //ORDER BY UNIVERSITY_ID,YEAR,FILTER1");
    //            base.DetailSql = "";
    //            base.Formtype = Type;
    //            base.DataBind();
    //        }
    //        public override void BeginCreateSumResult(ref DataTable dt)
    //        {
    //            switch (Formtype)
    //            {
    //                case FormType.Sum:
    //                    dt = (from row in base.FilterDataTable.AsEnumerable()
    //                          group row by
    //                          new
    //                          {
    //                              YEAR = row.Field<int>("YEAR")
    //                          } into g
    //                          orderby g.Key.YEAR
    //                          select new
    //                          {
    //                              YEAR = g.Key.YEAR.ToString(),
    //                              D_1_COUNT = string.Empty,
    //                              D_5_COUNT = g.Sum(x => double.Parse(x["D_5_COUNT"].ToString()))                              
    //                          }).AsDataTable();
    //                    break;
    //            }

    //            base.BeginCreateSumResult(ref dt);
    //        }
    //        public IQueryable<Table> PagerResult()
    //        {
    //            throw new NotImplementedException();
    //        }
    //    }

    public class Finance4_1 : Statisticalform, FormField
    {
        public Finance4_1(FormType Type)
            : base()
        {
            base.Table = "Finance4_1";
            base.SumHeaderColumns = 6;
            base.DetailHeaderColumns = 5;
            base.SumSql = string.Format(@"select
YEAR, U.UNIVERSITY_ID, U.UNIVERSITY_KIND AS UKIND
, CASE U.UNIVERSITY_TYPE WHEN 'Rel' THEN 'Reg' ELSE U.UNIVERSITY_TYPE END AS UTYPE
, S8.ACTIVE,
sl.DATA_NAME as  D_1_COUNT
, CASE SL1.DATA_NAME WHEN '宗教研修學院' THEN '一般大學' ELSE SL1.DATA_NAME END AS D_2_COUNT, 
U.UNIVERSITY_NAME AS D_3_COUNT,
sl2.DATA_NAME AS D_4_COUNT,
SUM(ISNULL(DOLLAR,0)) AS D_5_COUNT	
FROM SYS_RPT_FINANCIAL8 S8
JOIN SYS_RPT_MST AS RM ON RM.RPT_MST_KEY = S8.RPT_MST_KEY
JOIN SYS_B_UNIVERSITY U ON S8.UNIVERSITY_KEY = U.UNIVERSITY_KEY
JOIN SSYS_COMBOBOX_LIST AS SL ON UPPER(U.UNIVERSITY_KIND) = SL.DATA_ID AND SL.DATA_TYPE = 'BUILD_TYPE'
JOIN SSYS_COMBOBOX_LIST AS SL1 ON U.UNIVERSITY_TYPE = SL1.DATA_ID AND SL1.DATA_TYPE = 'UNIVERSITY_TYPE'
JOIN SSYS_COMBOBOX_LIST AS SL2 ON s8.ITEM_NAME = SL2.DATA_ID AND SL2.DATA_TYPE = 'FINANCIAL8'
WHERE U.UNIVERSITY_KIND = 'Private' AND U.UNIVERSITY_TYPE NOT IN ('Mil','Air') AND U.ACTIVE = 'Y' and BUDGET_TYPE = 'B'
GROUP BY
YEAR, U.UNIVERSITY_ID, U.UNIVERSITY_KIND, U.UNIVERSITY_TYPE, S8.ACTIVE,
sl.DATA_NAME, SL1.DATA_NAME, U.UNIVERSITY_NAME,sl2.DATA_NAME, sl2.SORTING_CODE
order by YEAR, u.UNIVERSITY_ID, sl2.SORTING_CODE");
            base.DetailSql = "";
            base.Formtype = Type;
            base.DataBind();
        }
        public override void BeginCreateSumResult(ref DataTable dt)
        {
            switch (Formtype)
            {
                case FormType.Sum:
                    dt = (from row in base.FilterDataTable.AsEnumerable()
                          group row by
                          new
                          {
                              YEAR = row.Field<int>("YEAR")
                          } into g
                          orderby g.Key.YEAR
                          select new
                          {
                              YEAR = g.Key.YEAR.ToString(),
                              D_1_COUNT = string.Empty,
                              D_5_COUNT = g.Sum(x => double.Parse(x["D_5_COUNT"].ToString()))
                          }).AsDataTable();
                    break;
            }

            base.BeginCreateSumResult(ref dt);
        }
        public IQueryable<Table> PagerResult()
        {
            throw new NotImplementedException();
        }
    }

    //    public class Finance4_2 : Statisticalform, FormField
    //    {
    //        public Finance4_2(FormType Type)
    //            : base()
    //        {
    //            base.Table = "Finance4_2";
    //            base.SumHeaderColumns = 5;
    //            base.DetailHeaderColumns = 5;
    //            base.SumSql = string.Format(@"SELECT
    //YEAR,UNIVERSITY_ID,UTYPE,ACTIVE,D_2_COUNT,D_3_COUNT,
    //SUM(ISNULL(D_4_COUNT,0)) AS D_4_COUNT,
    //SUM(ISNULL(D_5_COUNT,0)) AS D_5_COUNT
    //FROM
    //(
    //SELECT
    //YEAR, U.UNIVERSITY_ID, U.UNIVERSITY_TYPE AS UTYPE, S8.ACTIVE,
    //SL1.DATA_NAME AS D_2_COUNT, 
    //U.UNIVERSITY_NAME AS D_3_COUNT,
    //CASE WHEN S8.BUDGET_TYPE = 'A' AND ITEM_NAME = 'A19' THEN SUM(DOLLAR) END AS D_4_COUNT,
    //CASE WHEN S8.BUDGET_TYPE = 'B' AND ITEM_NAME = 'A19' THEN SUM(DOLLAR) END AS D_5_COUNT
    //FROM SYS_RPT_FINANCIAL8 S8
    //JOIN SYS_RPT_MST AS RM ON RM.RPT_MST_KEY = S8.RPT_MST_KEY
    //JOIN SYS_B_UNIVERSITY U ON S8.UNIVERSITY_KEY = U.UNIVERSITY_KEY
    //JOIN SSYS_COMBOBOX_LIST AS SL ON UPPER(U.UNIVERSITY_KIND) = SL.DATA_ID AND SL.DATA_TYPE = 'BUILD_TYPE'
    //JOIN SSYS_COMBOBOX_LIST AS SL1 ON U.UNIVERSITY_TYPE = SL1.DATA_ID AND SL1.DATA_TYPE = 'UNIVERSITY_TYPE'
    //WHERE U.UNIVERSITY_KIND = 'Private' AND U.ACTIVE = 'Y'
    //GROUP BY
    //YEAR, U.UNIVERSITY_ID, U.UNIVERSITY_TYPE, SL1.DATA_NAME, U.UNIVERSITY_NAME,BUDGET_TYPE,ITEM_NAME,S8.ACTIVE
    //) A
    //WHERE D_4_COUNT != 0 OR D_5_COUNT != 0
    //GROUP BY
    //YEAR,UNIVERSITY_ID,UTYPE,D_2_COUNT,D_3_COUNT,ACTIVE
    //ORDER BY UNIVERSITY_ID,YEAR");
    //            base.DetailSql = "";
    //            base.Formtype = Type;
    //            base.DataBind();
    //        }
    //        public override void BeginCreateSumResult(ref DataTable dt)
    //        {
    //            switch (Formtype)
    //            {
    //                case FormType.Sum:
    //                    dt = (from row in base.FilterDataTable.AsEnumerable()
    //                          group row by
    //                          new
    //                          {
    //                              YEAR = row.Field<int>("YEAR")
    //                          } into g
    //                          orderby g.Key.YEAR
    //                          select new
    //                          {
    //                              YEAR = g.Key.YEAR.ToString(),
    //                              D_1_COUNT = string.Empty,
    //                              D_4_COUNT = g.Sum(x => double.Parse(x["D_4_COUNT"].ToString())),
    //                              D_5_COUNT = g.Sum(x => double.Parse(x["D_5_COUNT"].ToString()))
    //                          }).AsDataTable();
    //                    break;
    //            }

    //            base.BeginCreateSumResult(ref dt);
    //        }
    //        public IQueryable<Table> PagerResult()
    //        {
    //            throw new NotImplementedException();
    //        }
    //    }
    #endregion

    #region 綜合類

    public class Composite1 : Statisticalform, FormField
    {
        public Composite1(FormType Type)
            : base()
        {
            base.Table = "Composite1";
            base.SumHeaderColumns = 8;
            base.DetailHeaderColumns = 10;
            base.SumSql = @"SELECT YEAR,UNIVERSITY_ID,UKIND,UTYPE,DEP_DET_TYPE
,D_1_COUNT,D_2_COUNT,D_3_COUNT,D_4_COUNT,D_5_COUNT,D_6_COUNT,D_7_COUNT,ACTIVE,SORTING_CODE
 FROM COMPOSITE1_1_SUM_VIEW
 WHERE UTYPE NOT IN ('AIR')";
            base.DetailSql = "";
            base.Formtype = Type;
            base.HaveDynamicGroup = true;
            base.DataBind();
        }

        public new enum Groupby { YEAR, D_1_COUNT, D_2_COUNT, D_3_COUNT, D_4_COUNT };

        public override void BeginCreateSumResult(ref DataTable dt)
        {
            switch (Formtype)
            {
                case FormType.Sum:
                    dt = (from row in base.FilterDataTable.AsEnumerable()
                          group row by
                          new
                          {
                              YEAR = row.Field<int>("YEAR")
                          } into g
                          orderby g.Key.YEAR
                          select new
                          {
                              YEAR = g.Key.YEAR.ToString(),
                              D_1_COUNT = string.Empty,
                              D_4_COUNT = g.Sum(x => double.Parse(x["D_5_COUNT"].ToString())),
                              D_5_COUNT = g.Sum(x => double.Parse(x["D_6_COUNT"].ToString())),
                              D_6_COUNT = g.Sum(x => double.Parse(x["D_7_COUNT"].ToString()))
                          }).AsDataTable();
                    break;
            }

            base.BeginCreateSumResult(ref dt);
        }

        public IQueryable<Table> PagerResult()
        {
            throw new NotImplementedException();
        }

        public override void CreateGroupby()
        {
            base.CreateGroupby();
            DynamicGroupby.Add("YEAR");
            DynamicGroupby.Add("D_1_COUNT");
            DynamicGroupby.Add("D_2_COUNT");
            DynamicGroupby.Add("D_3_COUNT");
            DynamicGroupby.Add("D_4_COUNT");
        }

        public override void AddGroupColumns()
        {
            base.AddGroupColumns();
            foreach (string Col in ConditionList.Keys)
            {
                switch (Col)
                {
                    case "YEAR":
                        GroupColumns.Add(Groupby.YEAR.ToString());
                        break;

                    case "UKIND":
                        GroupColumns.Add(Groupby.D_1_COUNT.ToString());
                        break;

                    case "UTYPE":
                        GroupColumns.Add(Groupby.D_2_COUNT.ToString());
                        break;

                    case "UNIVERSITY_ID":
                        GroupColumns.Add(Groupby.D_3_COUNT.ToString());
                        break;

                    case "DEP_DET_TYPE":
                        GroupColumns.Add(Groupby.D_4_COUNT.ToString());
                        break;
                }
            }
        }

        public override DataTable SummarizeRows(IEnumerable<DataRow> FilterRows)
        {
            var rowset =
                from row in FilterRows
                group row by new
                {
                    YEAR = GroupColumns.Contains(Groupby.YEAR.ToString()) ? row.Field<int>("YEAR").ToString() : String.Empty,
                    D_1_COUNT = GroupColumns.Contains(Groupby.D_1_COUNT.ToString()) ? row.Field<string>("D_1_COUNT") : String.Empty,
                    D_2_COUNT = GroupColumns.Contains(Groupby.D_2_COUNT.ToString()) ? row.Field<string>("D_2_COUNT") : String.Empty,
                    D_3_COUNT = GroupColumns.Contains(Groupby.D_3_COUNT.ToString()) ? row.Field<string>("D_3_COUNT") : String.Empty,
                    D_4_COUNT = GroupColumns.Contains(Groupby.D_4_COUNT.ToString()) ? row.Field<string>("D_4_COUNT") : String.Empty,
                    UNIVERSITY_ID = GroupColumns.Contains(Groupby.D_3_COUNT.ToString()) ? row.Field<string>("UNIVERSITY_ID") : String.Empty,
                } into summary
                orderby

                    summary.Key.UNIVERSITY_ID,

                    summary.Key.D_1_COUNT,
                    summary.Key.D_2_COUNT,
                    summary.Key.D_3_COUNT,
                    summary.Key.D_4_COUNT,
                    summary.Key.YEAR
                select new
                {
                    YEAR = summary.Key.YEAR,
                    D_1_COUNT = summary.Key.D_1_COUNT,
                    D_2_COUNT = summary.Key.D_2_COUNT,
                    D_3_COUNT = summary.Key.D_3_COUNT,
                    D_4_COUNT = summary.Key.D_4_COUNT,
                    D_5_COUNT = summary.Sum(x => double.Parse(x["D_5_COUNT"].ToString())),
                    D_6_COUNT = summary.Sum(x => double.Parse(x["D_6_COUNT"].ToString())),
                    D_7_COUNT = (Math.Round(summary.Sum(x => double.Parse(x["D_6_COUNT"].ToString())) / summary.Sum(x => double.Parse(x["D_5_COUNT"].ToString())), 2) * 100).ToString() + "%"
                };
            return rowset.AsDataTable();
        }

        public override void CreateExplainList()
        {
            base.CreateExplainList();
            base.ExplainList.Add("1.", "本表「大專校院入學新生人數比率」計算公式：各校大專校院入學新生人數/各校正式學籍在學學生人數。");
            base.ExplainList.Add("2.", "本表學校類型係指【公立、市立、私立】大學校院等分類；學校體系係指【大學校院、技專校院、宗教研修學院】等；學校名稱係指【學校校名】。");
            base.ExplainList.Add("3.", "本表學制區分為學士班(日間)、學士班(進修)等分類");
            base.ExplainList.Add("4.", "本表「正式學籍在學學生總人數」係指具備正式學籍之學士在學學生總人數，例如本國學生、僑生、港澳生、外國學生(含雙聯學制學生)、大陸地區來臺就讀之學生…等，但不包括就讀學分班、選讀生、無學籍學生、休退學學生及保留入學資格之學生。");
            base.ExplainList.Add("5.", "本表「大專校院入學新生人數」係指統計當學年度大專校院學士入學新生，且具備正式學籍之學生男、女數例如本國學生、僑生、港澳生、外國學生(含雙聯學制學生)、大陸地區來臺就讀之學生…等，但不包括轉學生、選讀生、保留入學資格者、休學之復學生、休退學生、學分班學生等。");
            base.ExplainList.Add("6.", "資料統計時間：各校大專校院入學新生人數及正式學籍在學學生人數配合【大學校院校務資料庫】之「學生類22.大學一年級入學新生來源統計表」、「學4.僑生、港澳生及大陸地區來臺學生資料統計表」、「學5.外國學生資料統計表」、「學1.一般生實際在學學生人數表」及【全國技專校院校務基本資料庫】之「表2-6 大專校院入學新生來源統計表」、「表4-2-3.外國學生、僑生、港澳生、陸生資料表」、「表4-2.各年級實際在學學生人數」蒐集時間（每年10月15日）統計。");
        }
    }

    public class Composite2 : Statisticalform, FormField
    {
        public Composite2(FormType Type)
            : base()
        {
            base.Table = "Composite2";
            base.SumHeaderColumns = 12;
            base.DetailHeaderColumns = 9;
            base.SumSql = string.Format(@"SELECT
YEAR,UNIVERSITY_ID,UKIND,UTYPE,UNIVERSITY_KIND AS D_1_COUNT,UNIVERSITY_TYPE AS D_2_COUNT, UNIVERSITY_NAME AS D_3_COUNT,
Count1 AS D_4_COUNT, Count2 AS D_5_COUNT,cast(round(cast(count2 as float)/cast(count1 as float),0) as varchar(10)) as D_6_COUNT
, Count3 AS D_7_COUNT,cast(round(cast(count3 as float)/cast(count1 as float),0) as varchar(10)) as D_8_COUNT
,SUM(Count2+Count3) as D_9_COUNT,cast(round(cast(SUM(Count2+Count3) as float)/cast(count1 as float),0) as varchar(10)) as D_10_COUNT
FROM
(
SELECT
YEAR, UNIVERSITY_ID, UKIND, UTYPE,
UNIVERSITY_KIND, UNIVERSITY_TYPE, UNIVERSITY_NAME
, SUM(Count1) AS Count1, SUM(Count2) AS Count2, SUM(Count3) AS Count3
FROM
(
SELECT
RM.YEAR, U.UNIVERSITY_ID, U.UNIVERSITY_KIND AS UKIND, U.UNIVERSITY_TYPE AS UTYPE,
SL.DATA_NAME AS UNIVERSITY_KIND, SL1.DATA_NAME AS UNIVERSITY_TYPE, U.UNIVERSITY_NAME
, SUM(S1.COUNT) AS Count1,0 AS Count2,0 AS Count3
FROM dbo.SYS_RPT_STUDENT1 AS S1 INNER JOIN
dbo.SYS_RPT_MST AS RM ON RM.RPT_MST_KEY = S1.RPT_MST_KEY
INNER JOIN dbo.SYS_B_UNIVERSITY AS U ON S1.UNIVERSITY_KEY = U.UNIVERSITY_KEY
INNER JOIN dbo.SSYS_COMBOBOX_LIST AS SL ON UPPER(U.UNIVERSITY_KIND) = SL.DATA_ID AND SL.DATA_TYPE = 'BUILD_TYPE'
INNER JOIN dbo.SSYS_COMBOBOX_LIST AS SL1 ON U.UNIVERSITY_TYPE = SL1.DATA_ID AND SL1.DATA_TYPE = 'UNIVERSITY_TYPE'
WHERE rm.YEAR not in (102) and RM.SEMESTER = 2 AND (S1.STATUS = 'Normal') AND (U.UNIVERSITY_TYPE IN ('Reg', 'Rel','Tech')) AND U.ACTIVE = 'Y' --AND S1.ACTIVE = 'Y'
GROUP BY RM.YEAR, U.UNIVERSITY_ID, U.UNIVERSITY_KIND, U.UNIVERSITY_TYPE,
SL.DATA_NAME, SL1.DATA_NAME, U.UNIVERSITY_NAME
UNION
SELECT
A.YEAR, A.UNIVERSITY_ID, A.UKIND, A.UTYPE,
A.UNIVERSITY_KIND,
A.UNIVERSITY_TYPE,
A.UNIVERSITY_NAME,
0 AS Count1,
SUM(ISNULL(C1_COUNT,0)+ISNULL(C2_COUNT,0)+ISNULL(C3_COUNT,0)+ISNULL(C4_COUNT,0)+ISNULL(C5_COUNT,0)+ISNULL(C6_COUNT,0)+ISNULL(C7_COUNT,0)+ISNULL(C8_COUNT,0)+ISNULL(C9_COUNT,0)) AS Count2,
SUM(ISNULL(A.F1_COUNT,0)) AS Count3
FROM
(
SELECT
RM.YEAR, U.UNIVERSITY_ID, U.UNIVERSITY_KIND AS UKIND, U.UNIVERSITY_TYPE AS UTYPE, SL.DATA_NAME AS UNIVERSITY_KIND, SL1.DATA_NAME AS UNIVERSITY_TYPE, U.UNIVERSITY_NAME,
CASE WHEN S6.MIDEA = 'C1' THEN SUM(S6.COUNT) END AS C1_COUNT,
CASE WHEN S6.MIDEA = 'C2' THEN SUM(S6.COUNT) END AS C2_COUNT,
CASE WHEN S6.MIDEA = 'C3' THEN SUM(S6.COUNT) END AS C3_COUNT,
CASE WHEN S6.MIDEA = 'C4' THEN SUM(S6.COUNT) END AS C4_COUNT,
CASE WHEN S6.MIDEA = 'C5' THEN SUM(S6.COUNT) END AS C5_COUNT,
CASE WHEN S6.MIDEA = 'C6' THEN SUM(S6.COUNT) END AS C6_COUNT,
CASE WHEN S6.MIDEA = 'C7' THEN SUM(S6.COUNT) END AS C7_COUNT,
CASE WHEN S6.MIDEA = 'C8' THEN SUM(S6.COUNT) END AS C8_COUNT,
CASE WHEN S6.MIDEA = 'C9' THEN SUM(S6.COUNT) END AS C9_COUNT,
CASE WHEN S6.MIDEA = 'F1' THEN SUM(S6.COUNT) END AS F1_COUNT,
S6.ACTIVE
FROM SYS_RPT_SCHOOL6 AS S6
JOIN SYS_RPT_MST AS RM ON RM.RPT_MST_KEY = S6.RPT_MST_KEY
JOIN SYS_B_UNIVERSITY U ON S6.UNIVERSITY_KEY = U.UNIVERSITY_KEY
JOIN SSYS_COMBOBOX_LIST AS SL ON UPPER(U.UNIVERSITY_KIND) = SL.DATA_ID AND SL.DATA_TYPE = 'BUILD_TYPE'
JOIN SSYS_COMBOBOX_LIST AS SL1 ON U.UNIVERSITY_TYPE = SL1.DATA_ID AND SL1.DATA_TYPE = 'UNIVERSITY_TYPE'
where rm.YEAR not in (99) AND U.UNIVERSITY_TYPE NOT IN ('AIR') AND U.ACTIVE = 'Y'
GROUP BY
RM.YEAR, U.UNIVERSITY_ID, U.UNIVERSITY_KIND, U.UNIVERSITY_TYPE, SL.DATA_NAME, SL1.DATA_NAME, U.UNIVERSITY_NAME, S6.MIDEA,S6.ACTIVE
) A
GROUP BY
A.YEAR, A.UNIVERSITY_ID, A.UKIND, A.UTYPE, A.UNIVERSITY_KIND, A.UNIVERSITY_TYPE, A.UNIVERSITY_NAME,ACTIVE
)B
GROUP BY
YEAR, UNIVERSITY_ID, UKIND, UTYPE, UNIVERSITY_KIND, UNIVERSITY_TYPE, UNIVERSITY_NAME
)C
where Count1 != 0 and Count2 != 0
GROUP BY
YEAR,UNIVERSITY_ID,UKIND,UTYPE,UNIVERSITY_KIND,UNIVERSITY_TYPE, UNIVERSITY_NAME,Count1, Count2,Count3
ORDER BY UNIVERSITY_ID, YEAR");
            base.DetailSql = "";
            base.Formtype = Type;
            base.DataBind();
        }

        public override void BeginCreateSumResult(ref DataTable dt)
        {
            switch (Formtype)
            {
                case FormType.Sum:
                    dt = (from row in base.FilterDataTable.AsEnumerable()
                          group row by
                          new
                          {
                              YEAR = row.Field<int>("YEAR")
                          } into g
                          orderby g.Key.YEAR
                          select new
                          {
                              YEAR = g.Key.YEAR.ToString(),
                              D_1_COUNT = string.Empty,
                              D_4_COUNT = g.Sum(x => double.Parse(x["D_4_COUNT"].ToString())),
                              D_5_COUNT = g.Sum(x => double.Parse(x["D_5_COUNT"].ToString())),
                              D_6_COUNT = g.Sum(x => double.Parse(x["D_6_COUNT"].ToString())),
                              D_7_COUNT = g.Sum(x => double.Parse(x["D_7_COUNT"].ToString())),
                              D_8_COUNT = g.Sum(x => double.Parse(x["D_8_COUNT"].ToString())),
                              D_9_COUNT = g.Sum(x => double.Parse(x["D_9_COUNT"].ToString())),
                              D_10_COUNT = g.Sum(x => double.Parse(x["D_10_COUNT"].ToString()))
                          }).AsDataTable();
                    break;
            }

            base.BeginCreateSumResult(ref dt);
        }

        public IQueryable<Table> PagerResult()
        {
            throw new NotImplementedException();
        }

        public override void CreateExplainList()
        {
            base.CreateExplainList();
            base.ExplainList.Add("1.", "本表「平均圖書收藏冊數」計算公式：各校圖書收藏冊數/各校正式學籍在學學生人數。");
            base.ExplainList.Add("2.", "本表學校類型係指【公立、市立、私立】大學校院等分類；學校體系係指【大學校院、技專校院、宗教研修學院】等；學校名稱係指【學校校名】。");
            base.ExplainList.Add("3.", "本表「圖書收藏冊數」係指【中文圖書；外文圖書】收藏冊數，惟不包括未編目管理之圖書。地圖書籍、刊合訂本，若已視為圖書編目者，則可認列為圖書，但隨書籍附贈之光碟片屬於圖書之一部分，不另分計。");
            base.ExplainList.Add("4.", "本表「正式學籍在學學生人數」係指具備正式學籍之博士、碩士、學士及副學士在學學生總人數，例如本國學生、僑生、港澳生、外國學生(含雙聯學制學生)、大陸地區來臺就讀之學生…等，但不包括就讀學分班、選讀生、無學籍學生、休退學學生及保留入學資格之學生。");
            base.ExplainList.Add("5.", "資料統計時間：各校圖書收藏冊數及正式學籍在學學生人數配合【大學校院校務資料庫】之「校6.學校圖書收藏冊數、非書資料及現期書報統計表」、「學1.一般生實際在學學生人數表」及【全國技專校院校務基本資料庫】之「表5-1.學校各類圖書資料分布資料表」、「表4-2.各年級實際在學學生人數」蒐集時間（每年10月統計前一學年度資料）統計。");
        }
    }

    //延畢生
    public class Composite3 : Statisticalform, FormField
    {
        public Composite3(FormType Type)
            : base()
        {
            base.Table = "Composite3";
            base.SumHeaderColumns = 9;
            base.DetailHeaderColumns = 9;
            base.SumSql = string.Format(@"--綜合類語法 延畢/正式學籍
select
YEAR, SEMESTER,UNIVERSITY_ID,UKIND,UTYPE,DEP_DET_TYPE,
UNIVERSITY_KIND AS D_1_COUNT, UNIVERSITY_TYPE AS D_2_COUNT, UNIVERSITY_NAME AS D_3_COUNT
,HEIP_EDU_SYSTEM_NAME AS D_4_COUNT
,count1 AS D_5_COUNT,count2 AS D_6_COUNT
--, cast(round(cast(count2 as float)/cast(count1 as float),2)*100  as varchar(10)) +'%' as D_7_COUNT
,CASE WHEN count2 > 0 AND count1 >0 THEN cast(round(cast(count2 as float)/cast(count1 as float),2)*100  as varchar(10)) +'%' ELSE 'N' END AS D_7_COUNT
, 'Y' AS ATIVE
,SORTING_CODE
from
(
SELECT YEAR,SEMESTER,UNIVERSITY_ID,UKIND,UTYPE,DEP_DET_TYPE,UNIVERSITY_KIND,UNIVERSITY_TYPE,UNIVERSITY_NAME,HEIP_EDU_SYSTEM_NAME,sum(Count1) as count1,sum(Count2) as count2,SORTING_CODE,ACTIVE
FROM
(
--正式在籍學生人數
	SELECT
	RM.YEAR, RM.SEMESTER, U.UNIVERSITY_ID, U.UNIVERSITY_KIND AS UKIND
	, U.UNIVERSITY_TYPE AS UTYPE
	, HES.HEIP_EDU_SYSTEM AS DEP_DET_TYPE
	, SL.DATA_NAME AS UNIVERSITY_KIND
	, SL1.DATA_NAME AS UNIVERSITY_TYPE
	, U.UNIVERSITY_NAME
	, HES.HEIP_EDU_SYSTEM_NAME
	, SUM(S1.COUNT) AS Count1,0 AS Count2,HES.SORTING_CODE,s1.ACTIVE
	FROM dbo.SYS_RPT_STUDENT1 AS S1 INNER JOIN
	dbo.SYS_RPT_MST AS RM ON RM.RPT_MST_KEY = S1.RPT_MST_KEY
	INNER JOIN dbo.SYS_B_UNIVERSITY AS U ON S1.UNIVERSITY_KEY = U.UNIVERSITY_KEY
	INNER JOIN dbo.SSYS_COMBOBOX_LIST AS SL ON UPPER(U.UNIVERSITY_KIND) = SL.DATA_ID AND SL.DATA_TYPE = 'BUILD_TYPE'
	INNER JOIN dbo.SSYS_COMBOBOX_LIST AS SL1 ON U.UNIVERSITY_TYPE = SL1.DATA_ID AND SL1.DATA_TYPE = 'UNIVERSITY_TYPE'
	INNER JOIN dbo.SYS_SYSTEM_DET AS SD ON S1.DEP_DET_KEY = SD.SYSTEM_DET_KEY
    INNER JOIN dbo.SYS_HEIP_EDU_SYSTEM HES ON SD.SCHOOL_SYSTEM=HES.BASIC_EDU_SYSTEM
	WHERE (S1.STATUS = 'Normal') AND (U.UNIVERSITY_TYPE IN ('Reg', 'Rel','Tech')) AND S1.ACTIVE = 'Y' AND U.ACTIVE = 'Y'
	GROUP BY RM.YEAR, RM.SEMESTER, U.UNIVERSITY_ID, U.UNIVERSITY_KIND, U.UNIVERSITY_TYPE,
	SL.DATA_NAME, SL1.DATA_NAME, U.UNIVERSITY_NAME, HES.HEIP_EDU_SYSTEM_NAME,HES.SORTING_CODE,s1.ACTIVE,HES.HEIP_EDU_SYSTEM

	UNION

--延畢學生人數
	SELECT
	RM.YEAR, RM.SEMESTER, U.UNIVERSITY_ID, U.UNIVERSITY_KIND AS UKIND
	, U.UNIVERSITY_TYPE AS UTYPE
	, HES.HEIP_EDU_SYSTEM AS DEP_DET_TYPE
	, SL.DATA_NAME AS UNIVERSITY_KIND
	, SL1.DATA_NAME AS UNIVERSITY_TYPE
	, U.UNIVERSITY_NAME
	, HES.HEIP_EDU_SYSTEM_NAME
	,0 AS Count1, SUM(S1.COUNT) AS Count2,HES.SORTING_CODE,s1.ACTIVE
	FROM dbo.SYS_RPT_STUDENT1 AS S1 INNER JOIN
	dbo.SYS_RPT_MST AS RM ON RM.RPT_MST_KEY = S1.RPT_MST_KEY
	INNER JOIN dbo.SYS_B_UNIVERSITY AS U ON S1.UNIVERSITY_KEY = U.UNIVERSITY_KEY
	INNER JOIN dbo.SSYS_COMBOBOX_LIST AS SL ON UPPER(U.UNIVERSITY_KIND) = SL.DATA_ID AND SL.DATA_TYPE = 'BUILD_TYPE'
	INNER JOIN dbo.SSYS_COMBOBOX_LIST AS SL1 ON U.UNIVERSITY_TYPE = SL1.DATA_ID AND SL1.DATA_TYPE = 'UNIVERSITY_TYPE'
	INNER JOIN dbo.SYS_SYSTEM_DET AS SD ON S1.DEP_DET_KEY = SD.SYSTEM_DET_KEY
    INNER JOIN dbo.SYS_HEIP_EDU_SYSTEM HES ON SD.SCHOOL_SYSTEM=HES.BASIC_EDU_SYSTEM
	WHERE (S1.STATUS = 'Delay') AND (U.UNIVERSITY_TYPE IN ('Reg', 'Rel','Tech')) AND S1.ACTIVE = 'Y' AND U.ACTIVE = 'Y'
	GROUP BY RM.YEAR, RM.SEMESTER, U.UNIVERSITY_ID, U.UNIVERSITY_KIND, U.UNIVERSITY_TYPE,
	SL.DATA_NAME, SL1.DATA_NAME, U.UNIVERSITY_NAME, HES.HEIP_EDU_SYSTEM_NAME,HES.SORTING_CODE,s1.ACTIVE,HES.HEIP_EDU_SYSTEM
) A
group by
YEAR,SEMESTER,UNIVERSITY_ID,UKIND,UTYPE,DEP_DET_TYPE,UNIVERSITY_KIND,UNIVERSITY_TYPE,UNIVERSITY_NAME,HEIP_EDU_SYSTEM_NAME,SORTING_CODE,ACTIVE
)b
ORDER BY UNIVERSITY_ID, YEAR,SEMESTER,UKIND desc,UTYPE,SORTING_CODE");
            base.DetailSql = "";
            base.Formtype = Type;
            base.DataBind();
        }

        public override void BeginCreateSumResult(ref DataTable dt)
        {
            switch (Formtype)
            {
                case FormType.Sum:
                    dt = (from row in base.FilterDataTable.AsEnumerable()
                          group row by
                          new
                          {
                              YEAR = row.Field<int>("YEAR"),
                              SEMESTER = row.Field<int>("SEMESTER")
                          } into g
                          orderby g.Key.YEAR
                          select new
                          {
                              YEAR = g.Key.YEAR.ToString(),
                              SEMESTER = g.Key.SEMESTER.ToString(),
                              D_1_COUNT = string.Empty,
                              D_5_COUNT = g.Sum(x => double.Parse(x["D_5_COUNT"].ToString())),
                              D_6_COUNT = g.Sum(x => double.Parse(x["D_6_COUNT"].ToString()))
                          }).AsDataTable();
                    break;
            }

            base.BeginCreateSumResult(ref dt);
        }

        public IQueryable<Table> PagerResult()
        {
            throw new NotImplementedException();
        }

        public override void CreateExplainList()
        {
            base.CreateExplainList();
            base.ExplainList.Add("1.", "本表「延畢生人數比率」計算公式：各校延畢生人數/各校正式學籍在學學生人數。");
            base.ExplainList.Add("2.", "本表學校類型係指【公立、市立、私立】大學校院等分類；學校體系係指【大學校院、技專校院、宗教研修學院】等；學校名稱係指【學校校名】。");
            base.ExplainList.Add("3.", "本表「正式學籍在學學生總人數」係指具備正式學籍之博士、碩士、學士及副學士在學學生總人數，例如本國學生、僑生、港澳生、外國學生(含雙聯學制學生)、大陸地區來臺就讀之學生…等，但不包括就讀學分班、選讀生、無學籍學生、休退學學生及保留入學資格之學生。");
            base.ExplainList.Add("4.", "本表「延畢生」係指學士班超過各校學則所定之修業期限、碩士班(含碩士在職專班)自第3年起、博士班自第4年起應被列計為「延畢生」。");
            base.ExplainList.Add("5.", "資料統計時間：各校延畢生人數及正式學籍在學學生人數配合【大學校院校務資料庫】之「基本資料6.學校「學制」基本資料表」、「學生類1.一般生實際在學學生人數」、「學1.一般生實際在學學生人數表」及【全國技專校院校務基本資料庫】之「表4-2.各年級實際在學學生人數」蒐集時間（每年3月15日、10月15日）統計。");
        }
    }

    //延修生
    public class Composite4 : Statisticalform, FormField
    {
        public Composite4(FormType Type)
            : base()
        {
            base.Table = "Composite4";
            base.SumHeaderColumns = 9;
            base.DetailHeaderColumns = 9;
            base.SumSql = string.Format(@"--綜合類語法 延畢/正式學籍
select
YEAR, SEMESTER,UNIVERSITY_ID,UKIND,UTYPE,DEP_DET_TYPE,
UNIVERSITY_KIND AS D_1_COUNT, UNIVERSITY_TYPE AS D_2_COUNT, UNIVERSITY_NAME AS D_3_COUNT
,HEIP_EDU_SYSTEM_NAME AS D_4_COUNT
,count1 AS D_5_COUNT,count2 AS D_6_COUNT
--, cast(round(cast(count2 as float)/cast(count1 as float),2)*100  as varchar(10)) +'%' as D_7_COUNT
,CASE WHEN count2 > 0 AND count1 >0 THEN cast(round(cast(count2 as float)/cast(count1 as float),2)*100  as varchar(10)) +'%' ELSE 'N' END AS D_7_COUNT
, 'Y' AS ATIVE
,SORTING_CODE
from
(
SELECT YEAR,SEMESTER,UNIVERSITY_ID,UKIND,UTYPE,DEP_DET_TYPE,UNIVERSITY_KIND,UNIVERSITY_TYPE,UNIVERSITY_NAME,HEIP_EDU_SYSTEM_NAME,sum(Count1) as count1,sum(Count2) as count2,SORTING_CODE,ACTIVE
FROM
(
--正式在籍學生人數
	SELECT
	RM.YEAR, RM.SEMESTER, U.UNIVERSITY_ID, U.UNIVERSITY_KIND AS UKIND
	, U.UNIVERSITY_TYPE AS UTYPE
	, HES.HEIP_EDU_SYSTEM AS DEP_DET_TYPE
	, SL.DATA_NAME AS UNIVERSITY_KIND
	, SL1.DATA_NAME AS UNIVERSITY_TYPE
	, U.UNIVERSITY_NAME
	, HES.HEIP_EDU_SYSTEM_NAME
	, SUM(S1.COUNT) AS Count1,0 AS Count2,HES.SORTING_CODE,s1.ACTIVE
	FROM dbo.SYS_RPT_STUDENT1 AS S1 INNER JOIN
	dbo.SYS_RPT_MST AS RM ON RM.RPT_MST_KEY = S1.RPT_MST_KEY
	INNER JOIN dbo.SYS_B_UNIVERSITY AS U ON S1.UNIVERSITY_KEY = U.UNIVERSITY_KEY
	INNER JOIN dbo.SSYS_COMBOBOX_LIST AS SL ON UPPER(U.UNIVERSITY_KIND) = SL.DATA_ID AND SL.DATA_TYPE = 'BUILD_TYPE'
	INNER JOIN dbo.SSYS_COMBOBOX_LIST AS SL1 ON U.UNIVERSITY_TYPE = SL1.DATA_ID AND SL1.DATA_TYPE = 'UNIVERSITY_TYPE'
	INNER JOIN dbo.SYS_SYSTEM_DET AS SD ON S1.DEP_DET_KEY = SD.SYSTEM_DET_KEY
    INNER JOIN dbo.SYS_HEIP_EDU_SYSTEM HES ON SD.SCHOOL_SYSTEM=HES.BASIC_EDU_SYSTEM
	WHERE (S1.STATUS = 'Normal') AND (U.UNIVERSITY_TYPE IN ('Reg', 'Rel','Tech')) AND U.ACTIVE = 'Y' AND S1.ACTIVE = 'Y'
	GROUP BY RM.YEAR, RM.SEMESTER, U.UNIVERSITY_ID, U.UNIVERSITY_KIND, U.UNIVERSITY_TYPE,
	SL.DATA_NAME, SL1.DATA_NAME, U.UNIVERSITY_NAME, HES.HEIP_EDU_SYSTEM_NAME,HES.SORTING_CODE,s1.ACTIVE,HES.HEIP_EDU_SYSTEM

	UNION

--延修學生人數
	SELECT
	RM.YEAR, RM.SEMESTER, U.UNIVERSITY_ID, U.UNIVERSITY_KIND AS UKIND
	, U.UNIVERSITY_TYPE AS UTYPE
	, HES.HEIP_EDU_SYSTEM AS DEP_DET_TYPE
	, SL.DATA_NAME AS UNIVERSITY_KIND
	, SL1.DATA_NAME AS UNIVERSITY_TYPE
	, U.UNIVERSITY_NAME
	, HES.HEIP_EDU_SYSTEM_NAME
	,0 AS Count1, SUM(S15.COUNT) AS Count2,HES.SORTING_CODE,s15.ACTIVE
	FROM SYS_RPT_STUDENT15 S15
	INNER JOIN SYS_RPT_MST AS RM ON RM.RPT_MST_KEY = S15.RPT_MST_KEY
	INNER JOIN SYS_B_UNIVERSITY AS U ON S15.UNIVERSITY_KEY = U.UNIVERSITY_KEY
	INNER JOIN SSYS_COMBOBOX_LIST AS SL ON UPPER(U.UNIVERSITY_KIND) = SL.DATA_ID AND SL.DATA_TYPE = 'BUILD_TYPE'
	INNER JOIN SSYS_COMBOBOX_LIST AS SL1 ON U.UNIVERSITY_TYPE = SL1.DATA_ID AND SL1.DATA_TYPE = 'UNIVERSITY_TYPE'
	INNER JOIN SYS_SYSTEM_DET AS SD ON S15.DEP_DET_ID = SD.SYSTEM_DET_KEY
	INNER JOIN SYS_HEIP_EDU_SYSTEM AS HES ON SD.SCHOOL_SYSTEM = HES.BASIC_EDU_SYSTEM
	WHERE (U.UNIVERSITY_TYPE IN ('Reg', 'Rel','Tech')) AND U.ACTIVE = 'Y' AND S15.ACTIVE = 'Y'
	GROUP BY RM.YEAR, RM.SEMESTER, U.UNIVERSITY_ID, U.UNIVERSITY_KIND, U.UNIVERSITY_TYPE,
	SL.DATA_NAME, SL1.DATA_NAME, U.UNIVERSITY_NAME, HES.HEIP_EDU_SYSTEM_NAME,HES.SORTING_CODE,s15.ACTIVE,HES.HEIP_EDU_SYSTEM
) A
group by
YEAR,SEMESTER,UNIVERSITY_ID,UKIND,UTYPE,DEP_DET_TYPE,UNIVERSITY_KIND,UNIVERSITY_TYPE,UNIVERSITY_NAME,HEIP_EDU_SYSTEM_NAME,SORTING_CODE,ACTIVE
)b
ORDER BY UNIVERSITY_ID, YEAR,SEMESTER,UKIND desc,UTYPE,SORTING_CODE");
            base.DetailSql = "";
            base.Formtype = Type;
            base.DataBind();
        }

        public override void BeginCreateSumResult(ref DataTable dt)
        {
            switch (Formtype)
            {
                case FormType.Sum:
                    dt = (from row in base.FilterDataTable.AsEnumerable()
                          group row by
                          new
                          {
                              YEAR = row.Field<int>("YEAR"),
                              SEMESTER = row.Field<int>("SEMESTER")
                          } into g
                          orderby g.Key.YEAR
                          select new
                          {
                              YEAR = g.Key.YEAR.ToString(),
                              SEMESTER = g.Key.SEMESTER.ToString(),
                              D_1_COUNT = string.Empty,
                              D_5_COUNT = g.Sum(x => double.Parse(x["D_5_COUNT"].ToString())),
                              D_6_COUNT = g.Sum(x => double.Parse(x["D_6_COUNT"].ToString()))
                          }).AsDataTable();
                    break;
            }

            base.BeginCreateSumResult(ref dt);
        }

        public IQueryable<Table> PagerResult()
        {
            throw new NotImplementedException();
        }
    }

    #endregion 綜合類

    #region 測試

    public class DynamicClass
    {
        public List<string> SelectSqlColumns = new List<string>();
        public List<string> SelectSqlGroupbyColumns = new List<string>();
        public List<string> SelectSqlOrderbyColumns = new List<string>();
        public string SqlDepartment = string.Empty;
        public string SqlDepline = string.Empty;
        public string SqlDepKind = string.Empty;
        public string SqlLevel = string.Empty;
        public string SqlSystem = string.Empty;
        public Bands HeaderBands;
        public ArrayList BandsList;
        public ArrayList HeaderList;
        public ArrayList ExportHeaderList;
        public string Columnsparam = string.Empty;
        public string Groupbyparam = string.Empty;
        public string Orderbyparam = string.Empty;

        public DynamicClass(string Department, string Depline, string DepKind, string Level, string System, string Grade)
        {
            HeaderList = new ArrayList();
            BandsList = new ArrayList();
            ExportHeaderList = new ArrayList();
            ArrayList HeaderYearList = new ArrayList();
            DynamicExportHeader year = new DynamicExportHeader("YEAR", "學年度", "string", "", 80, "right", "true");
            DynamicExportHeader semester = new DynamicExportHeader("SEMESTER", "學期", "string", "", 50, "right");
            HeaderYearList.Add(year);
            HeaderYearList.Add(semester);
            ExportHeaderList.Add(year);
            ExportHeaderList.Add(semester);
            Bands HeaderYearBands = new Bands();
            HeaderYearBands.columns = HeaderYearList.ToArray();
            BandsList.Add(HeaderYearBands);

            ArrayList HeaderSchoolList = new ArrayList();

            DynamicExportHeader KINDNAME = new DynamicExportHeader("KINDNAME", "公私立", "string", "", 80, "center");
            DynamicExportHeader TYPENAME = new DynamicExportHeader("TYPENAME", "體制", "string", "", 80, "center");
            DynamicExportHeader UNIVERSITY_ID = new DynamicExportHeader("UNIVERSITY_ID", "學校代碼", "string", "", 80, "right");
            DynamicExportHeader U_NAME = new DynamicExportHeader("U_NAME", "學校名稱", "string", "", 100, "left");

            HeaderSchoolList.Add(KINDNAME);
            HeaderSchoolList.Add(TYPENAME);
            HeaderSchoolList.Add(UNIVERSITY_ID);
            HeaderSchoolList.Add(U_NAME);

            ExportHeaderList.Add(KINDNAME);
            ExportHeaderList.Add(TYPENAME);
            ExportHeaderList.Add(UNIVERSITY_ID);
            ExportHeaderList.Add(U_NAME);

            Bands HeaderUniBands = new Bands();
            HeaderUniBands.headerText = "學校";
            HeaderUniBands.columns = HeaderSchoolList.ToArray();
            BandsList.Add(HeaderUniBands);

            #region 動態條件

            if (Depline == "on")
            {
                SelectSqlColumns.Add("DISCIPLINE_ID");
                SelectSqlColumns.Add("DISCIPLINE_NAME");
                SelectSqlGroupbyColumns.Add("DISCIPLINE_ID");
                SelectSqlGroupbyColumns.Add("DISCIPLINE_NAME");
                SelectSqlOrderbyColumns.Add("DISCIPLINE_ID");
                HeaderList.Add(new DynamicExportHeader("DISCIPLINE_ID", "學門代碼", "string", "", 80, "right"));
                HeaderList.Add(new DynamicExportHeader("DISCIPLINE_NAME", "學門名稱", "string", "", 100, "left"));

                ExportHeaderList.Add(new DynamicExportHeader("DISCIPLINE_ID", "學門代碼", "string", "", 80, "right"));
                ExportHeaderList.Add(new DynamicExportHeader("DISCIPLINE_NAME", "學門名稱", "string", "", 100, "left"));
            }
            if (DepKind == "on")
            {
                SelectSqlColumns.Add("CLASS_ID");
                SelectSqlColumns.Add("CLASS_NAME");
                SelectSqlGroupbyColumns.Add("CLASS_ID");
                SelectSqlGroupbyColumns.Add("CLASS_NAME");
                SelectSqlOrderbyColumns.Add("CLASS_ID");
                HeaderList.Add(new DynamicExportHeader("CLASS_ID", "學類代碼", "string", "", 80, "right"));
                HeaderList.Add(new DynamicExportHeader("CLASS_NAME", "學類名稱", "string", "", 100, "left"));

                ExportHeaderList.Add(new DynamicExportHeader("CLASS_ID", "學類代碼", "string", "", 80, "right"));
                ExportHeaderList.Add(new DynamicExportHeader("CLASS_NAME", "學類名稱", "string", "", 100, "left"));
            }
            if (Department == "on")
            {
                SelectSqlColumns.Add("DEPARTMENT_ID");
                SelectSqlColumns.Add("DEPARTMENT_NAME");
                SelectSqlGroupbyColumns.Add("DEPARTMENT_ID");
                SelectSqlGroupbyColumns.Add("DEPARTMENT_NAME");
                SelectSqlOrderbyColumns.Add("DEPARTMENT_ID");
                SelectSqlOrderbyColumns.Add("DEPARTMENT_NAME");
                HeaderList.Add(new DynamicExportHeader("DEPARTMENT_ID", "單位代碼", "string", "", 80, "right"));
                HeaderList.Add(new DynamicExportHeader("DEPARTMENT_NAME", "單位名稱", "string", "", 100, "left"));

                ExportHeaderList.Add(new DynamicExportHeader("DEPARTMENT_ID", "單位代碼", "string", "", 80, "right"));
                ExportHeaderList.Add(new DynamicExportHeader("DEPARTMENT_NAME", "單位名稱", "string", "", 180, "left"));
            }
            if (System == "on")
            {
                SelectSqlColumns.Add("HEIP_EDU_SYSTEM_NAME");
                SelectSqlGroupbyColumns.Add("HEIP_EDU_SYSTEM_NAME");
                SelectSqlGroupbyColumns.Add("SYSTEM_NAME_SORTING_CODE");
                SelectSqlOrderbyColumns.Add("SYSTEM_NAME_SORTING_CODE");
                HeaderList.Add(new DynamicExportHeader("HEIP_EDU_SYSTEM_NAME", "學制", "string", "", 80, "left"));

                ExportHeaderList.Add(new DynamicExportHeader("HEIP_EDU_SYSTEM_NAME", "學制", "string", "", 80, "left"));
            }
            if (Level == "on")
            {
                SelectSqlColumns.Add("LEVEL");
                SelectSqlGroupbyColumns.Add("LEVEL");
                SelectSqlGroupbyColumns.Add("LEVEL_SORTING_CODE");
                SelectSqlOrderbyColumns.Add("LEVEL_SORTING_CODE");
                HeaderList.Add(new DynamicExportHeader("LEVEL", "學位", "string", "", 60, "left"));

                ExportHeaderList.Add(new DynamicExportHeader("LEVEL", "學位", "string", "", 60, "left"));
            }
            if (Grade == "on")
            {
                SelectSqlColumns.Add("GRADE");
                SelectSqlGroupbyColumns.Add("GRADE");
                SelectSqlOrderbyColumns.Add("GRADE");
                HeaderList.Add(new DynamicExportHeader("GRADE", "年級", "number", "n0", 50, "right"));

                ExportHeaderList.Add(new DynamicExportHeader("GRADE", "年級", "number", "n0", 50, "right"));
            }
            if (HeaderList.Count > 0)
            {
                Bands HeaderDynamicBands = new Bands();
                HeaderDynamicBands.columns = HeaderList.ToArray();
                BandsList.Add(HeaderDynamicBands);
            }

            #endregion 動態條件

            ArrayList HeaderCountList = new ArrayList();
            HeaderCountList.Add(new DynamicExportHeader("D_8_COUNT", "男", "number", "n0", 50, "right"));
            HeaderCountList.Add(new DynamicExportHeader("D_9_COUNT", "女", "number", "n0", 50, "right"));
            HeaderCountList.Add(new DynamicExportHeader("D_10_COUNT", "總計", "number", "n0", 80, "right"));

            ExportHeaderList.Add(new DynamicExportHeader("D_8_COUNT", "男", "number", "n0", 50, "right"));
            ExportHeaderList.Add(new DynamicExportHeader("D_9_COUNT", "女", "number", "n0", 50, "right"));
            ExportHeaderList.Add(new DynamicExportHeader("D_10_COUNT", "總計", "number", "n0", 50, "right"));

            Bands HeaderCountBands = new Bands();
            HeaderCountBands.headerText = "正式學籍在學學生人數";
            HeaderCountBands.columns = HeaderCountList.ToArray();
            BandsList.Add(HeaderCountBands);

            if (SelectSqlColumns.Count > 0)
                Columnsparam = "," + string.Join(",", SelectSqlColumns.ToArray());
            if (SelectSqlGroupbyColumns.Count > 0)
                Groupbyparam = "," + string.Join(",", SelectSqlGroupbyColumns.ToArray());
            if (SelectSqlOrderbyColumns.Count > 0)
                Orderbyparam = "," + string.Join(",", SelectSqlOrderbyColumns.ToArray());
        }

        public DataTable Bind()
        {
            string TestSql = string.Format(@"SELECT
YEAR,SEMESTER
,KINDNAME,TYPENAME,UNIVERSITY_ID,U_NAME
{0}
,SUM(D_8_COUNT)AS D_8_COUNT
,SUM(D_9_COUNT)AS D_9_COUNT
,SUM(D_10_COUNT)AS D_10_COUNT

FROM (

SELECT
YEAR,SEMESTER,UNIVERSITY_ID,UKIND,UTYPE

,D_1_COUNT AS KINDNAME,D_2_COUNT AS TYPENAME,D_3_COUNT AS U_NAME

,DC.DISCIPLINE_ID,DC.DISCIPLINE_NAME,S1.CLASS_ID,DC.CLASS_NAME
,DC.DISCIPLINE_ID+S1.CLASS_ID AS DEPARTMENT_ID,D_4_COUNT AS DEPARTMENT_NAME
,S1.HEIP_EDU_SYSTEM_NAME,SN.SORTING_CODE AS SYSTEM_NAME_SORTING_CODE
,SL1.DATA_NAME AS LEVEL,SL1.SORTING_CODE AS LEVEL_SORTING_CODE
,GRADE

,D_8_COUNT,D_9_COUNT,D_10_COUNT, S1.ACTIVE
FROM SYS_RPT_S1_SUM_VIEW S1
INNER JOIN SSYS_COMBOBOX_LIST SN ON S1.HEIP_EDU_SYSTEM = SN.DATA_ID AND SN.DATA_TYPE = 'EDU_SYSTEM'
INNER JOIN (SELECT DISTINCT HEIP_EDU_SYSTEM,LEVEL FROM SYS_HEIP_EDU_SYSTEM) HES ON S1.HEIP_EDU_SYSTEM=HES.HEIP_EDU_SYSTEM
INNER JOIN SSYS_COMBOBOX_LIST SL1 ON HES.LEVEL=SL1.DATA_ID AND SL1.DATA_TYPE='LEVEL'
INNER JOIN (SELECT DISTINCT DISCIPLINE_ID,DISCIPLINE_NAME,CLASS_ID,CLASS_NAME FROM  SYS_DEP_CODE) DC ON DC.CLASS_ID=S1.CLASS_ID AND DC.DISCIPLINE_ID=S1.DISCIPLINE_ID
WHERE S1.ACTIVE='Y'
)
A
GROUP BY YEAR,SEMESTER,UNIVERSITY_ID,UKIND,UTYPE
,KINDNAME,TYPENAME,U_NAME {1}
ORDER BY A.UNIVERSITY_ID,YEAR,SEMESTER {2}", Columnsparam, Groupbyparam, Orderbyparam);
            return Client.ActiveucClient.GetDataSet(TestSql, Columnsparam).Tables[0];
        }
    }

    #endregion 測試
}