using System;
using System.Collections.Generic;
using System.Data;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Reflection;
using System.Text;
using System.Web.UI;
using System.Web.UI.DataVisualization.Charting;

namespace IP_Web.Models
{
    public abstract class CompositeChartClass
    {
        public string ChartName
        {
            get;
            set;
        }

        public IP_Web.Models.ChartQueryViewModels ChartViewModel
        {
            get;
            set;
        }
    }

    public class GetChartUnitForComposite
    {
        public string MethodGetChartUnitForComposite(string Name)
        {
            DataSourceFormatForComposite GetUnit = new ExeMethodCharSourceForComposite().GetDataSource(Name);
            return GetUnit.Unit;
        }

        public GetChartUnitForComposite()
        {
        }
    }

    public class GetChartTitleForComposite
    {
        public string MethodGetChartTitle(string Name, string ChartType)
        {
            DataSourceFormatForComposite GetLineTitle = new ExeMethodCharSourceForComposite().GetDataSource(Name);
            switch (ChartType)
            {
                case "Line":
                    return GetLineTitle.LineChartTitle;

                case "Combine":
                    return GetLineTitle.CombineChartTitle;

                case "Pie":
                    return GetLineTitle.PieChartTitle;

                default:
                    return GetLineTitle.BarChartTitle;
            }
        }

        public GetChartTitleForComposite()
        {
        }
    }

    public class GetChartTableTitleForComposite
    {
        public void MethodGetTitle(IP_Web.Models.ChartQueryViewModels Model)
        {
            int TitleindexSting = Model.TableChgName.IndexOf('.');
            string TitletSting = Model.TableChgName.Substring(Model.TableChgName.IndexOf('.') + 1);
            if (TitletSting.Contains("("))
            {
                int TitleEndIndexString = TitletSting.IndexOf('(');
                string TitleReplaceString = TitletSting.Substring(TitleEndIndexString);
                TitletSting = TitletSting.Replace(TitleReplaceString, "");
            }

            string TitleUnit = new GetChartUnitForComposite().MethodGetChartUnitForComposite(Model.TableEngName);

            Model.LineChartTitle = "歷年" + TitletSting + "(單位：" + TitleUnit + ")";
        }

        public GetChartTableTitleForComposite()
        {
        }
    }

    public class DataSourceFormatForComposite
    {
        public string ChartEngName { get; set; }
        public string ChartChgName { get; set; }
        public string SqlTable { get; set; }
        public string SqlString { get; set; }
        public string Unit { get; set; }
        public string LineChartTitle { get; set; }
        public string BarChartTitle { get; set; }
        public string PieChartTitle { get; set; }
        public string CombineChartTitle { get; set; }
        public bool L1BarNSeries { get; set; }
        public bool L2BarNSeries { get; set; }

        public DataSourceFormatForComposite()
        {
            L1BarNSeries = false;
            L2BarNSeries = false;
        }
    }

    public class CreateCompositeChartSource
    {
        #region 綜合類

        #region 1-1.各校大專校院學士班入學新生占正式學籍學士班在學學生人數比率

        public class Composite01_1
        {
            public DataSourceFormatForComposite Data { get; set; }

            public void GetComposite01_1()
            {
                DataSourceFormatForComposite CreateData = new DataSourceFormatForComposite();
                CreateData.ChartEngName = "CompositeChartStudent1_1";
                CreateData.ChartChgName = "1-1.各校大專校院學士班入學新生占正式學籍學士班在學學生人數比率";
                CreateData.SqlTable = "SYS_RPT_STUDENT1";
                CreateData.SqlString = @"SELECT * FROM Composite1_1_SUM_VIEW_ForChart";
                CreateData.Unit = "%";
                CreateData.LineChartTitle = "以學制分類";
                CreateData.BarChartTitle = "以類型分類";
                CreateData.CombineChartTitle = "以體系分類";

                Data = CreateData;
            }

            public Composite01_1()
            {
                GetComposite01_1();
            }

            public static Composite01_1 _DataSource;

            public static Composite01_1 Parameters
            {
                get
                {
                    if (_DataSource == null)
                    {
                        _DataSource = new Composite01_1();
                    }
                    return _DataSource;
                }
            }
        }

        #endregion 1-1.各校大專校院學士班入學新生占正式學籍學士班在學學生人數比率

        #region 1-3.各校大專校院延畢生占正式學籍在學學生人數比率

        public class Composite03_1
        {
            public DataSourceFormatForComposite Data { get; set; }

            public void GetComposite03_1()
            {
                DataSourceFormatForComposite CreateData = new DataSourceFormatForComposite();
                CreateData.ChartEngName = "CompositeChartStudent3_1";
                CreateData.ChartChgName = "1-3.各校大專校院延畢生占正式學籍在學學生人數比率";
                CreateData.SqlTable = "SYS_RPT_STUDENT1";
                CreateData.SqlString = @"SELECT YEAR,0 AS SEMESTER,UNIVERSITY_ID,UKIND,UTYPE,DEP_DET_TYPE,D_1_COUNT,D_2_COUNT,D_3_COUNT,D_4_COUNT,D_5_COUNT,D_6_COUNT,LEVEL
FROM Composite3_1_SUM_VIEW_ForChart where semester = 2";
                CreateData.Unit = "%";
                CreateData.LineChartTitle = "以學制分類";
                CreateData.BarChartTitle = "以類型分類";
                CreateData.CombineChartTitle = "以體系分類";

                Data = CreateData;
            }

            public Composite03_1()
            {
                GetComposite03_1();
            }

            public static Composite03_1 _DataSource;

            public static Composite03_1 Parameters
            {
                get
                {
                    if (_DataSource == null)
                    {
                        _DataSource = new Composite03_1();
                    }
                    return _DataSource;
                }
            }
        }

        #endregion 1-3.各校大專校院延畢生占正式學籍在學學生人數比率

        #region 1-4.各校大專校院延畢生占正式學籍在學學生人數比率

        public class Composite04_1
        {
            public DataSourceFormatForComposite Data { get; set; }

            public void GetComposite04_1()
            {
                DataSourceFormatForComposite CreateData = new DataSourceFormatForComposite();
                CreateData.ChartEngName = "CompositeChartStudent4_1";
                CreateData.ChartChgName = "1-4.各校大專校院延修學生占正式學籍在學學生人數比率";
                CreateData.SqlTable = "SYS_RPT_STUDENT1";
                CreateData.SqlString = @"SELECT YEAR,0 AS SEMESTER,UNIVERSITY_ID,UKIND,UTYPE,DEP_DET_TYPE,D_1_COUNT,D_2_COUNT,D_3_COUNT,D_4_COUNT,D_5_COUNT,D_6_COUNT,LEVEL
FROM Composite4_1_SUM_VIEW_ForChart where semester = 2";
                CreateData.Unit = "%";
                CreateData.LineChartTitle = "以學制分類";
                CreateData.BarChartTitle = "以類型分類";
                CreateData.CombineChartTitle = "以體系分類";

                Data = CreateData;
            }

            public Composite04_1()
            {
                GetComposite04_1();
            }

            public static Composite04_1 _DataSource;

            public static Composite04_1 Parameters
            {
                get
                {
                    if (_DataSource == null)
                    {
                        _DataSource = new Composite04_1();
                    }
                    return _DataSource;
                }
            }
        }

        #endregion 1-4.各校大專校院延畢生占正式學籍在學學生人數比率

        #region Chart->TabPage-歷年正式學籍在學學生人數統計表

        public class TabPageChart
        {
            public DataSourceFormatForComposite Data { get; set; }

            public void GetTabPageChart()
            {
                DataSourceFormatForComposite CreateData = new DataSourceFormatForComposite();
                CreateData.ChartEngName = "TabPage1_1";
                CreateData.ChartChgName = "歷年正式學籍在學學生人數統計表";
                CreateData.SqlTable = "SYS_RPT_STUDENT1";
                CreateData.SqlString = @"SELECT * FROM TabPage_SUM_VIEW_ForChart";
                //                CreateData.SqlString = @"SELECT * FROM (
                //SELECT RM.YEAR,RM.SEMESTER,'Reg' AS UTYPE, U.UNIVERSITY_KIND AS UKIND,
                //CASE WHEN U.UNIVERSITY_KIND = 'Public' THEN '公立' ELSE '私立' END  + '大學校院' AS D_1_COUNT,
                //SUM(COUNT) AS D_10_COUNT
                //FROM SYS_RPT_STUDENT1 S1
                //LEFT JOIN SYS_RPT_MST RM ON S1.RPT_MST_KEY=RM.RPT_MST_KEY
                //LEFT JOIN SYS_B_UNIVERSITY U ON S1.UNIVERSITY_KEY=U.UNIVERSITY_KEY
                //INNER JOIN SYS_SYSTEM_DET AS SD ON S1.DEP_DET_KEY = SD.SYSTEM_DET_KEY
                //INNER JOIN SSYS_COMBOBOX_LIST AS SL ON SL.DATA_ID = SD.DATA_ID AND SL.DATA_TYPE = 'Level'
                //INNER JOIN SSYS_COMBOBOX_LIST AS SL2 ON SL2.DATA_ID = S1.GENDER AND SL2.DATA_TYPE = 'GENDER'
                //INNER JOIN SYS_HEIP_EDU_SYSTEM AS HES ON SD.SCHOOL_SYSTEM = HES.BASIC_EDU_SYSTEM
                //WHERE U.UNIVERSITY_TYPE IS NOT NULL AND U.UNIVERSITY_TYPE NOT IN ('Mil','Air') AND U.UNIVERSITY_TYPE IN ('Reg','Rel')
                //AND S1.STATUS = 'Normal' AND S1.ACTIVE = 'Y' AND RM.ACTIVE = 'Y' AND U.ACTIVE = 'Y' AND SD.ACTIVE = 'Y' AND SL.ACTIVE = 'Y' AND SL2.ACTIVE = 'Y' AND HES.ACTIVE = 'Y'
                //GROUP BY RM.YEAR,RM.SEMESTER,U.UNIVERSITY_KIND
                //UNION
                //SELECT RM.YEAR,RM.SEMESTER,'Tech' AS UTYPE, U.UNIVERSITY_KIND AS UKIND,
                //CASE WHEN U.UNIVERSITY_KIND = 'Public' THEN '公立' ELSE '私立' END  + '技專校院' AS D_1_COUNT,
                //SUM(COUNT) AS D_10_COUNT
                //FROM SYS_RPT_STUDENT1 S1
                //LEFT JOIN SYS_RPT_MST RM ON S1.RPT_MST_KEY=RM.RPT_MST_KEY
                //LEFT JOIN SYS_B_UNIVERSITY U ON S1.UNIVERSITY_KEY=U.UNIVERSITY_KEY
                //INNER JOIN SYS_SYSTEM_DET AS SD ON S1.DEP_DET_KEY = SD.SYSTEM_DET_KEY
                //INNER JOIN SSYS_COMBOBOX_LIST AS SL ON SL.DATA_ID = SD.DATA_ID AND SL.DATA_TYPE = 'Level'
                //INNER JOIN SSYS_COMBOBOX_LIST AS SL2 ON SL2.DATA_ID = S1.GENDER AND SL2.DATA_TYPE = 'GENDER'
                //INNER JOIN SYS_HEIP_EDU_SYSTEM AS HES ON SD.SCHOOL_SYSTEM = HES.BASIC_EDU_SYSTEM
                //WHERE U.UNIVERSITY_TYPE IS NOT NULL  AND U.UNIVERSITY_TYPE ='Tech' AND S1.STATUS = 'Normal'
                // AND S1.ACTIVE = 'Y' AND RM.ACTIVE = 'Y' AND U.ACTIVE = 'Y' AND SD.ACTIVE = 'Y' AND SL.ACTIVE = 'Y' AND SL2.ACTIVE = 'Y' AND HES.ACTIVE = 'Y'
                //GROUP BY RM.YEAR,RM.SEMESTER,U.UNIVERSITY_KIND) A
                //ORDER BY A.YEAR, A.SEMESTER, UTYPE,UKIND DESC";
                CreateData.Unit = "人數";
                CreateData.LineChartTitle = "正式學籍在學學生人數統計表";
                CreateData.BarChartTitle = "正式學籍在學學生人數";
                CreateData.PieChartTitle = "正式學籍在學學生人數";
                CreateData.CombineChartTitle = "正式學籍在學學生人數";

                Data = CreateData;
            }

            public TabPageChart()
            {
                GetTabPageChart();
            }

            public static TabPageChart _DataSource;

            public static TabPageChart Parameters
            {
                get
                {
                    if (_DataSource == null)
                    {
                        _DataSource = new TabPageChart();
                    }
                    return _DataSource;
                }
            }
        }

        #endregion Chart->TabPage-歷年正式學籍在學學生人數統計表

        #endregion 綜合類
    }

    public class ReturnChartSourceForComposite
    {
        #region 建立 綜合類 類別

        public DataSourceFormatForComposite Composite01_1()
        {
            return CreateCompositeChartSource.Composite01_1.Parameters.Data;
        }

        public DataSourceFormatForComposite Composite03_1()
        {
            return CreateCompositeChartSource.Composite03_1.Parameters.Data;
        }

        public DataSourceFormatForComposite Composite04_1()
        {
            return CreateCompositeChartSource.Composite04_1.Parameters.Data;
        }

        public DataSourceFormatForComposite TabPageChart()
        {
            return CreateCompositeChartSource.TabPageChart.Parameters.Data;
        }

        #endregion 建立 綜合類 類別
    }

    public class ExeMethodCharSourceForComposite
    {
        public DataSourceFormatForComposite GetDataSource(string Name)
        {
            ReturnChartSourceForComposite DataSource = new ReturnChartSourceForComposite();

            Type DataSourceTypeObj = DataSource.GetType();
            object classInstance = Activator.CreateInstance(DataSourceTypeObj, null);

            MethodInfo myMethodInfo = DataSourceTypeObj.GetMethod(Name);
            //object[] mParam = new object[] {  };
            var item = myMethodInfo.Invoke(classInstance, null);
            return (DataSourceFormatForComposite)item;
        }

        public ExeMethodCharSourceForComposite()
        {
        }
    }

    public class SqlActiveForComposite
    {
        public IQueryable<ChartOutputFormat> ConvertSql(string Name)
        {
            DataSourceFormatForComposite GetSqlString = new ExeMethodCharSourceForComposite().GetDataSource(Name);
            //IQueryable<Table> ReturnReslult = null;
            ConnDB objConn = new ConnDB();
            DataTable dt = Client.ActiveucClient.GetDataReader(GetSqlString.SqlString, Name);
            //將查詢結果轉換成IEnumerable格式
            IQueryable<ChartOutputFormat> ReturnReslult = QueryModelHelper<ChartOutputFormat>.GetQueryable(new ChartOutputFormat(), dt);

            return ReturnReslult;
        }

        public SqlActiveForComposite()
        {
        }
    }

    //接受Controller:Composite_Chart的呼叫
    public class GetCompositeChartModelInterfaceForTable : CompositeChartClass
    {
        public IQueryable<ChartOutputFormat> GetCompositeChartModelInterface(string ChartType, IP_Web.Models.ChartQueryViewModels Model)
        {
            switch (ChartType)
            {
                case "Line":
                    return new CompositeLineChartForTable().TableForChart(Model.OrginResult);

                case "Combine":
                    return new CompositeCombineChartForTable().TableForChart(Model.OrginResult);

                default:
                    return new CompositeBarChartForTable().TableForChart(Model.OrginResult);
            }
        }
    }

    public class CompositeLineChartForTable : GeneralCompositeChart
    {
        public IQueryable<ChartOutputFormat> TableForChart(IQueryable<ChartOutputFormat> DataSource)
        {
            var filter = DataSource;
            filter = from p in filter
                     group p by new { p.D_4_COUNT, p.YEAR, p.SEMESTER, p.LEVEL } into g
                     orderby g.Key.LEVEL
                     select new ChartOutputFormat
                     {
                         YEAR = g.Key.YEAR,
                         SEMESTER = g.Key.SEMESTER,
                         D_1_COUNT = g.Key.D_4_COUNT,
                         D_2_COUNT = g.Sum(p => double.Parse(p.D_5_COUNT)).ToString(),
                         D_3_COUNT = g.Sum(p => double.Parse(p.D_6_COUNT)).ToString(),
                         D_10_COUNT = (Math.Round(g.Sum(p => double.Parse(p.D_6_COUNT)) / g.Sum(p => double.Parse(p.D_5_COUNT)), 2) * 100).ToString()
                     };

            return filter;
        }

        public CompositeLineChartForTable()
        {
        }
    }

    public class CompositeBarChartForTable : GeneralCompositeChart//, IChgIQueryableForForComposite
    {
        public IQueryable<ChartOutputFormat> TableForChart(IQueryable<ChartOutputFormat> DataSource)
        {
            var filter = DataSource;

            var totalcount = from p in filter
                             group p by new { p.YEAR, p.SEMESTER } into g
                             select new ChartOutputFormat
                             {
                                 YEAR = g.Key.YEAR,
                                 SEMESTER = g.Key.SEMESTER,
                                 D_10_COUNT = g.Sum(p => double.Parse(p.D_6_COUNT)).ToString()
                             };

            filter = from p in filter
                     group p by new { p.D_1_COUNT, p.YEAR, p.SEMESTER, p.UKIND } into g
                     select new ChartOutputFormat
                     {
                         YEAR = g.Key.YEAR,
                         SEMESTER = g.Key.SEMESTER,
                         UKIND = g.Key.UKIND,
                         D_1_COUNT = g.Key.D_1_COUNT,
                         D_10_COUNT = g.Sum(p => double.Parse(p.D_6_COUNT)).ToString()
                         //D_10_COUNT = (Math.Round(g.Sum(p => double.Parse(p.D_6_COUNT)) / g.Sum(p => double.Parse(p.D_5_COUNT)), 2) * 100).ToString()
                     };

            filter = from p in filter
                     join x in totalcount on p.YEAR equals x.YEAR
                     select new ChartOutputFormat
                     {
                         YEAR = p.YEAR,
                         SEMESTER = p.SEMESTER,
                         UKIND = p.UKIND,
                         D_1_COUNT = p.D_1_COUNT,
                         D_10_COUNT = p.D_10_COUNT,
                         D_11_COUNT = x.D_10_COUNT
                     };

            filter = from p in filter
                     group p by new { p.D_1_COUNT, p.YEAR, p.SEMESTER, p.UKIND } into g
                     select new ChartOutputFormat
                     {
                         YEAR = g.Key.YEAR,
                         SEMESTER = g.Key.SEMESTER,
                         UKIND = g.Key.UKIND,
                         D_1_COUNT = g.Key.D_1_COUNT,
                         D_2_COUNT = g.Sum(p => double.Parse(p.D_10_COUNT)).ToString(),
                         D_3_COUNT = g.Sum(p => double.Parse(p.D_11_COUNT)).ToString(),
                         D_10_COUNT = (Math.Round(g.Sum(p => double.Parse(p.D_10_COUNT)) / g.Sum(p => double.Parse(p.D_11_COUNT)), 2) * 100).ToString()
                     };

            return filter;
        }

        public CompositeBarChartForTable()
        {
        }
    }

    public class CompositeCombineChartForTable : GeneralCompositeChart//, IChgIQueryableForForComposite
    {
        public IQueryable<ChartOutputFormat> TableForChart(IQueryable<ChartOutputFormat> DataSource)
        {
            var filter = DataSource;

            var tempfilter1 = from p in filter
                              group p by new { p.YEAR, p.SEMESTER, p.D_1_COUNT, p.D_2_COUNT, p.UKIND, p.UTYPE } into g
                              select new ChartOutputFormat
                              {
                                  YEAR = g.Key.YEAR,
                                  SEMESTER = g.Key.SEMESTER,
                                  D_1_COUNT = g.Key.D_1_COUNT + g.Key.D_2_COUNT,
                                  D_2_COUNT = g.Sum(p => double.Parse(p.D_6_COUNT)).ToString(),
                                  D_3_COUNT = g.Sum(p => double.Parse(p.D_5_COUNT)).ToString(),
                                  D_10_COUNT = (Math.Round(g.Sum(p => double.Parse(p.D_6_COUNT)) / g.Sum(p => double.Parse(p.D_5_COUNT)), 2) * 100).ToString()
                              };
            var tempfilter2 = from p in filter
                              group p by new { p.YEAR, p.SEMESTER } into g
                              select new ChartOutputFormat
                              {
                                  YEAR = g.Key.YEAR,
                                  SEMESTER = g.Key.SEMESTER,
                                  D_1_COUNT = "總比率",
                                  D_2_COUNT = g.Sum(p => double.Parse(p.D_6_COUNT)).ToString(),
                                  D_3_COUNT = g.Sum(p => double.Parse(p.D_5_COUNT)).ToString(),
                                  D_10_COUNT = (Math.Round(g.Sum(p => double.Parse(p.D_6_COUNT)) / g.Sum(p => double.Parse(p.D_5_COUNT)), 2) * 100).ToString()
                              };
            //合併兩個Iqueryable
            filter = tempfilter1.Union(tempfilter2);

            filter = new CheckUkindUtype().Exe_CheckUkindUtype(filter);
            return filter;
        }

        public CompositeCombineChartForTable()
        {
        }
    }

    //公立(含市立)技專的文字，轉成公立技專；私立大學校院的文字，轉成 私立大學校院(含宗教研修學院)
    internal class CheckUkindUtype
    {
        public IQueryable<ChartOutputFormat> Exe_CheckUkindUtype(IQueryable<ChartOutputFormat> filter)
        {
            List<ChartOutputFormat> Afterfilter = filter.ToList();
            foreach (var item in Afterfilter)
            {
                if (item.D_1_COUNT == "公立(含市立)技專校院")
                    item.D_1_COUNT = "公立技專校院";
                if (item.D_1_COUNT == "私立大學校院")
                    item.D_1_COUNT = "私立大學校院(含宗教研修學院)";
            }

            return Afterfilter.AsQueryable();
        }
    }

    //接受Controller:Composite_Chart的呼叫
    public class GetCompositeChartModelInterface : CompositeChartClass
    {
        //private IQueryable<Table> SqlSource { get; set; }
        private IQueryable<ChartOutputFormat> PassDataSource { get; set; }

        private string ReturnChgName()
        {
            DataSourceFormatForComposite GetChgName = new ExeMethodCharSourceForComposite().GetDataSource(this.ChartName);
            return GetChgName.ChartChgName;
        }

        public GetCompositeChartModelInterface(string ChartType, IP_Web.Models.ChartQueryViewModels Model, string tableEngName)
        {
            Model.TableEngName = tableEngName;

            this.ChartName = Model.TableEngName;
            this.ChartViewModel = Model;

            Model.TableChgName = ReturnChgName();

            if (Model.OrginResult == null)
            {
                Model.OrginResult = new SqlActiveForComposite().ConvertSql(this.ChartName);
                //Model.OrginResult = new Check_Y_ValueForComposite().Exe_Check_Y_Value(Model.OrginResult, Model.TableEngName);
            }
            PassDataSource = Model.OrginResult;

            switch (ChartType)
            {
                case "Line":
                    CompositeLineChart CLine = new CompositeLineChart(this.ChartName, PassDataSource, Model);
                    break;

                case "Combine":
                    CompositeCombineChart CCombine = new CompositeCombineChart(this.ChartName, PassDataSource, Model);
                    break;

                case "Pie":
                    CompositePieChart CPie = new CompositePieChart(this.ChartName, PassDataSource, Model);
                    break;

                default:
                    CompositeBarChart CBar = new CompositeBarChart(this.ChartName, PassDataSource, Model);
                    break;
            }
        }
    }

    //Y軸數據超過5位時，縮成4位
    internal class Check_Y_ValueForComposite
    {
        public IQueryable<ChartOutputFormat> Exe_Check_Y_Value(IQueryable<ChartOutputFormat> filter, string tableEngName)
        {
            List<ChartOutputFormat> Afterfilter = filter.ToList();

            string checknumber = (from kc in filter
                                  orderby kc.D_10_COUNT descending
                                  select kc.D_10_COUNT).First();

            if (checknumber.Length > 5)
            {
                DataSourceFormatForComposite GetUnit = new ExeMethodCharSourceForComposite().GetDataSource(tableEngName);
                if (!GetUnit.Unit.Contains("萬"))
                    GetUnit.Unit = "萬" + GetUnit.Unit.Replace("數", "");
            }

            foreach (var item in Afterfilter)
            {
                if (item.D_10_COUNT.Length > 5)
                {
                    item.D_10_COUNT = (Math.Round(double.Parse(item.D_10_COUNT) / 10000, 2).ToString());
                }
            }
            return Afterfilter.AsQueryable();
        }
    }

    public abstract class GeneralCompositeChart : CompositeChartClass
    {
        public bool Initial { get; set; }
        public string IQuerySql { get; set; }

        public virtual IQueryable<ChartOutputFormat> DefaultChgIQueryable(IQueryable<ChartOutputFormat> DataSource)
        {
            var filter = DataSource;
            switch (this.ChartName)
            {
                case "ChartStudent10_1":
                    filter = from p in filter
                             group p by new { p.D_1_COUNT, p.YEAR, p.SEMESTER, p.FILTER1 } into g
                             select new ChartOutputFormat
                             {
                                 YEAR = g.Key.YEAR,
                                 SEMESTER = g.Key.SEMESTER,
                                 FILTER1 = g.Key.FILTER1,
                                 D_1_COUNT = g.Key.D_1_COUNT,
                                 D_10_COUNT = g.Sum(p => double.Parse(p.D_10_COUNT)).ToString()
                             };
                    break;

                case "ChartStudent11_1":
                    filter = from p in filter
                             group p by new { p.D_1_COUNT, p.YEAR, p.SEMESTER, p.FILTER1 } into g
                             select new ChartOutputFormat
                             {
                                 YEAR = g.Key.YEAR,
                                 SEMESTER = g.Key.SEMESTER,
                                 FILTER1 = g.Key.FILTER1,
                                 D_1_COUNT = g.Key.D_1_COUNT,
                                 D_10_COUNT = g.Sum(p => double.Parse(p.D_10_COUNT)).ToString()
                             };
                    break;

                case "ChartStudent22_1":
                    filter = from p in filter
                             group p by new { p.D_1_COUNT, p.YEAR, p.SEMESTER, p.FILTER1 } into g
                             select new ChartOutputFormat
                             {
                                 YEAR = g.Key.YEAR,
                                 SEMESTER = g.Key.SEMESTER,
                                 FILTER1 = g.Key.FILTER1,
                                 D_1_COUNT = g.Key.D_1_COUNT,
                                 D_10_COUNT = g.Sum(p => double.Parse(p.D_10_COUNT)).ToString()
                             };
                    break;

                case "ChartStudent16_1":
                    filter = from p in filter
                             group p by new { p.D_1_COUNT, p.YEAR, p.SEMESTER, p.FILTER1 } into g
                             select new ChartOutputFormat
                             {
                                 YEAR = g.Key.YEAR,
                                 SEMESTER = g.Key.SEMESTER,
                                 FILTER1 = g.Key.FILTER1,
                                 D_1_COUNT = g.Key.D_1_COUNT,
                                 D_10_COUNT = g.Sum(p => double.Parse(p.D_10_COUNT)).ToString()
                             };
                    break;

                default:
                    filter = from p in filter
                             group p by new { p.D_1_COUNT, p.YEAR, p.SEMESTER, p.UKIND, p.UTYPE } into g
                             select new ChartOutputFormat
                             {
                                 YEAR = g.Key.YEAR,
                                 SEMESTER = g.Key.SEMESTER,
                                 UKIND = g.Key.UKIND,
                                 UTYPE = g.Key.UTYPE,
                                 D_1_COUNT = g.Key.D_1_COUNT,
                                 D_10_COUNT = g.Sum(p => double.Parse(p.D_10_COUNT)).ToString()
                             };
                    break;
            }
            return filter;
        }
    }

    public class CompositeLineChart : GeneralCompositeChart
    {
        private IQueryable<ChartOutputFormat> ChgIQueryable(IQueryable<ChartOutputFormat> DataSource)
        {
            var filter = DataSource;
            if (this.ChartName == "TabPageChart")
            {
                filter = from p in filter
                         group p by new { p.D_1_COUNT, p.YEAR, p.SEMESTER } into g
                         orderby g.Key.YEAR, g.Key.SEMESTER
                         select new ChartOutputFormat
                         {
                             YEAR = g.Key.YEAR,
                             SEMESTER = g.Key.SEMESTER,
                             D_1_COUNT = g.Key.D_1_COUNT,
                             D_10_COUNT = g.Sum(p => double.Parse(p.D_10_COUNT)).ToString()
                         };
            }
            else
            {
                filter = from p in filter
                         group p by new { p.D_4_COUNT, p.YEAR, p.SEMESTER, p.LEVEL } into g
                         orderby g.Key.LEVEL, g.Key.YEAR, g.Key.SEMESTER
                         select new ChartOutputFormat
                         {
                             //YEAR = g.Key.YEAR,
                             //SEMESTER = g.Key.SEMESTER,
                             //D_1_COUNT = g.Key.D_4_COUNT,
                             //LEVEL = g.Key.LEVEL,
                             //D_10_COUNT = (Math.Round(g.Sum(p => double.Parse(p.D_6_COUNT)) / g.Sum(p => double.Parse(p.D_5_COUNT)),2) * 100).ToString()
                             YEAR = g.Key.YEAR,
                             SEMESTER = g.Key.SEMESTER,
                             D_1_COUNT = g.Key.D_4_COUNT,
                             D_2_COUNT = g.Sum(p => double.Parse(p.D_5_COUNT)).ToString(),
                             D_3_COUNT = g.Sum(p => double.Parse(p.D_6_COUNT)).ToString(),
                             D_10_COUNT = (Math.Round(g.Sum(p => double.Parse(p.D_6_COUNT)) / g.Sum(p => double.Parse(p.D_5_COUNT)), 2) * 100).ToString()
                         };
            }

            return filter;
        }

        public CompositeLineChart(string Name, IQueryable<ChartOutputFormat> DataSource, IP_Web.Models.ChartQueryViewModels Model)
        {
            this.ChartName = Name;
            this.ChartViewModel = Model;
            this.ChartViewModel.TotalResult_Round1 = this.ChgIQueryable(DataSource);
        }
    }

    public class CompositeCombineChart : GeneralCompositeChart
    {
        private IQueryable<ChartOutputFormat> ChgIQueryable(IQueryable<ChartOutputFormat> DataSource)
        {
            var filter = DataSource;
            if (this.ChartName == "TabPageChart")
            {
                var tempfilter1 = from p in filter
                                  group p by new { p.YEAR, p.SEMESTER, p.D_1_COUNT, p.D_2_COUNT, p.UKIND, p.UTYPE } into g
                                  select new ChartOutputFormat
                                  {
                                      YEAR = g.Key.YEAR,
                                      SEMESTER = g.Key.SEMESTER,
                                      D_1_COUNT = g.Key.D_1_COUNT,
                                      D_10_COUNT = g.Sum(p => double.Parse(p.D_10_COUNT)).ToString()
                                  };
                var tempfilter2 = from p in filter
                                  group p by new { p.YEAR, p.SEMESTER } into g
                                  select new ChartOutputFormat
                                  {
                                      YEAR = g.Key.YEAR,
                                      SEMESTER = g.Key.SEMESTER,
                                      D_1_COUNT = "總人數",
                                      D_10_COUNT = g.Sum(p => double.Parse(p.D_10_COUNT)).ToString()
                                  };
                //合併兩個Iqueryable
                filter = tempfilter1.Union(tempfilter2);
            }
            else
            {
                var tempfilter1 = from p in filter
                                  group p by new { p.YEAR, p.SEMESTER, p.D_1_COUNT, p.D_2_COUNT, p.UKIND, p.UTYPE } into g
                                  select new ChartOutputFormat
                                  {
                                      YEAR = g.Key.YEAR,
                                      SEMESTER = g.Key.SEMESTER,
                                      D_1_COUNT = g.Key.D_1_COUNT + g.Key.D_2_COUNT,
                                      D_2_COUNT = g.Sum(p => double.Parse(p.D_6_COUNT)).ToString(),
                                      D_3_COUNT = g.Sum(p => double.Parse(p.D_5_COUNT)).ToString(),
                                      D_10_COUNT = (Math.Round(g.Sum(p => double.Parse(p.D_6_COUNT)) / g.Sum(p => double.Parse(p.D_5_COUNT)), 2) * 100).ToString()
                                  };
                var tempfilter2 = from p in filter
                                  group p by new { p.YEAR, p.SEMESTER } into g
                                  select new ChartOutputFormat
                                  {
                                      YEAR = g.Key.YEAR,
                                      SEMESTER = g.Key.SEMESTER,
                                      D_1_COUNT = "總比率",
                                      D_2_COUNT = g.Sum(p => double.Parse(p.D_6_COUNT)).ToString(),
                                      D_3_COUNT = g.Sum(p => double.Parse(p.D_5_COUNT)).ToString(),
                                      D_10_COUNT = (Math.Round(g.Sum(p => double.Parse(p.D_6_COUNT)) / g.Sum(p => double.Parse(p.D_5_COUNT)), 2) * 100).ToString()
                                  };
                //合併兩個Iqueryable
                filter = tempfilter1.Union(tempfilter2);
                //將公立(含市立)技專校院改成公立技專校院
                //filter = new CheckUkindUtype().Exe_CheckUkindUtype(filter);
            }

            return filter;
        }

        public CompositeCombineChart(string Name, IQueryable<ChartOutputFormat> DataSource, IP_Web.Models.ChartQueryViewModels Model)
        {
            this.ChartName = Name;
            this.ChartViewModel = Model;
            this.ChartViewModel.TotalResult_Round1 = this.ChgIQueryable(DataSource);
        }
    }

    public class CompositeBarChart : GeneralCompositeChart//, IChgIQueryableForForComposite
    {
        private IQueryable<ChartOutputFormat> ChgIQueryable(IQueryable<ChartOutputFormat> DataSource)
        {
            var filter = DataSource;

            if (this.ChartName == "TabPageChart")
            {
                filter = from p in filter
                         group p by new { p.D_1_COUNT, p.YEAR, p.SEMESTER } into g
                         orderby g.Key.YEAR, g.Key.SEMESTER
                         select new ChartOutputFormat
                         {
                             YEAR = g.Key.YEAR,
                             SEMESTER = g.Key.SEMESTER,
                             D_1_COUNT = g.Key.D_1_COUNT,
                             D_10_COUNT = g.Sum(p => double.Parse(p.D_10_COUNT)).ToString()
                         };
            }
            else
            {
                var totalcount = from p in filter
                                 group p by new { p.YEAR, p.SEMESTER } into g
                                 select new ChartOutputFormat
                                 {
                                     YEAR = g.Key.YEAR,
                                     SEMESTER = g.Key.SEMESTER,
                                     D_10_COUNT = g.Sum(p => double.Parse(p.D_6_COUNT)).ToString()
                                 };

                filter = from p in filter
                         group p by new { p.D_1_COUNT, p.YEAR, p.SEMESTER, p.UKIND } into g
                         select new ChartOutputFormat
                         {
                             YEAR = g.Key.YEAR,
                             SEMESTER = g.Key.SEMESTER,
                             UKIND = g.Key.UKIND,
                             D_1_COUNT = g.Key.D_1_COUNT,
                             D_10_COUNT = g.Sum(p => double.Parse(p.D_6_COUNT)).ToString()
                             //D_10_COUNT = (Math.Round(g.Sum(p => double.Parse(p.D_6_COUNT)) / g.Sum(p => double.Parse(p.D_5_COUNT)), 2) * 100).ToString()
                         };

                filter = from p in filter
                         join x in totalcount on new { p.YEAR, p.SEMESTER } equals new { x.YEAR, x.SEMESTER }
                         select new ChartOutputFormat
                         {
                             YEAR = p.YEAR,
                             SEMESTER = p.SEMESTER,
                             UKIND = p.UKIND,
                             D_1_COUNT = p.D_1_COUNT,
                             D_10_COUNT = p.D_10_COUNT,
                             D_11_COUNT = x.D_10_COUNT
                         };

                filter = from p in filter
                         group p by new { p.D_1_COUNT, p.YEAR, p.SEMESTER, p.UKIND } into g
                         select new ChartOutputFormat
                         {
                             //YEAR = g.Key.YEAR,
                             //SEMESTER = g.Key.SEMESTER,
                             //UKIND = g.Key.UKIND,
                             //D_1_COUNT = g.Key.D_1_COUNT,
                             //D_10_COUNT = (Math.Round(g.Sum(p => double.Parse(p.D_10_COUNT)) / g.Sum(p => double.Parse(p.D_11_COUNT)), 2) * 100).ToString()
                             YEAR = g.Key.YEAR,
                             SEMESTER = g.Key.SEMESTER,
                             UKIND = g.Key.UKIND,
                             D_1_COUNT = g.Key.D_1_COUNT,
                             D_2_COUNT = g.Sum(p => double.Parse(p.D_10_COUNT)).ToString(),
                             D_3_COUNT = g.Sum(p => double.Parse(p.D_11_COUNT)).ToString(),
                             D_10_COUNT = (Math.Round(g.Sum(p => double.Parse(p.D_10_COUNT)) / g.Sum(p => double.Parse(p.D_11_COUNT)), 2) * 100).ToString()
                         };
            }

            return filter;
        }

        public CompositeBarChart(string Name, IQueryable<ChartOutputFormat> DataSource, IP_Web.Models.ChartQueryViewModels Model)
        {
            this.ChartName = Name;
            this.ChartViewModel = Model;
            this.ChartViewModel.TotalResult_Round1 = this.ChgIQueryable(DataSource);
            //this.ChartViewModel.TotalResult_Round1 = new TakeLastData().Method_TakeLastData(this.ChgIQueryable(DataSource));
        }
    }

    public class CompositePieChart : GeneralCompositeChart//, IChgIQueryableForForComposite
    {
        private IQueryable<ChartOutputFormat> ChgIQueryable(IQueryable<ChartOutputFormat> DataSource)
        {
            var filter = DataSource;

            if (this.ChartName == "TabPageChart")
            {
                filter = from p in filter
                         group p by new { p.D_1_COUNT, p.YEAR, p.SEMESTER } into g
                         orderby g.Key.YEAR, g.Key.SEMESTER
                         select new ChartOutputFormat
                         {
                             YEAR = g.Key.YEAR,
                             SEMESTER = g.Key.SEMESTER,
                             D_1_COUNT = g.Key.D_1_COUNT,
                             D_10_COUNT = g.Sum(p => double.Parse(p.D_10_COUNT)).ToString()
                         };
            }
            return filter;
        }

        public CompositePieChart(string Name, IQueryable<ChartOutputFormat> DataSource, IP_Web.Models.ChartQueryViewModels Model)
        {
            this.ChartName = Name;
            this.ChartViewModel = Model;
            this.ChartViewModel.TotalResult_Round1 = new TakeLastData().Method_TakeLastData(this.ChgIQueryable(DataSource));
        }
    }

    internal interface IChgIQueryableForForComposite
    {
        void ChgIQueryable(IQueryable<ChartOutputFormat> DataSource);
    }

    public class ChartModelHelperForComposite
    {
        public static string ReturnChartView(Chart chart)
        {
            chart.ImageLocation = Path.GetTempPath();
            chart.ImageStorageMode = ImageStorageMode.UseHttpHandler;

            StringBuilder sb = new StringBuilder();
            StringWriter sw = new StringWriter(sb);
            HtmlTextWriter htw = new HtmlTextWriter(sw);

            chart.RenderControl(htw);

            return sb.ToString();
        }

        public static MarkerStyle WhichMarker(int i)
        {
            MarkerStyle[] markers = new MarkerStyle[] { MarkerStyle.Circle, MarkerStyle.Star4, MarkerStyle.Cross, MarkerStyle.Diamond, MarkerStyle.Star6, MarkerStyle.Square, MarkerStyle.Triangle, MarkerStyle.Star10
            };

            return markers[i];
        }

        public static Color WhichColor(int i)
        {
            Color[] colors = new Color[] { Color.FromArgb(125, 255, 140, 0), Color.FromArgb(125, 0, 0, 255), Color.FromArgb(125, 255, 0, 0), Color.FromArgb(125, 0, 128, 0),
                Color.FromArgb(125,128,0,128), Color.FromArgb(125,210,105,30), Color.FromArgb(125,255,182,193), Color.FromArgb(125,255,165,0), Color.FromArgb(125,173,216,230), Color.FromArgb(125,0,100,0) };
            return colors[i];
        }

        public static Color ReturnColor(string Name)
        {
            Color[] colors = new Color[] { Color.FromArgb(125, 0, 0, 255), Color.FromArgb(125, 255, 140, 0),  Color.FromArgb(125, 255, 0, 0), Color.FromArgb(125, 102, 205, 0),
                Color.FromArgb(125,128,0,128), Color.FromArgb(125,0,227,227), Color.FromArgb(125,108,108,108), Color.FromArgb(125,255, 105, 180), Color.FromArgb(125,173,216,230), Color.FromArgb(125,0,100,0) };
            //Color[] colors = new Color[] { Color.FromArgb(125, 255, 140, 0), Color.FromArgb(125, 0, 0, 255), Color.FromArgb(125, 255, 0, 0), Color.FromArgb(125, 0, 128, 0),
            //    Color.FromArgb(125,128,0,128), Color.FromArgb(125,0,227,227), Color.FromArgb(125,108,108,108), Color.FromArgb(125,255, 105, 180), Color.FromArgb(125,173,216,230), Color.FromArgb(125,0,100,0) };

            Dictionary<string, Color> ColorList = new Dictionary<string, Color>();
            ColorList.Add("公立大學校院", colors[0]);
            ColorList.Add("私立大學校院", colors[1]);
            ColorList.Add("私立大學校院(含宗教研修學院)", colors[1]);
            ColorList.Add("公立(含市立)技專校院", colors[2]);
            ColorList.Add("公立技專校院", colors[2]);
            ColorList.Add("私立技專校院", colors[3]);

            ColorList.Add("二專(日間)", colors[0]);
            ColorList.Add("二專(進修)", colors[1]);
            ColorList.Add("五專", colors[2]);
            ColorList.Add("學士班(日間)", colors[3]);
            ColorList.Add("學士班(進修)", colors[4]);
            ColorList.Add("碩士班(日間)", colors[5]);
            ColorList.Add("碩士在職專班", colors[6]);
            ColorList.Add("博士班", colors[7]);
            ColorList.Add("不分學制", colors[8]);

            ColorList.Add("公立", colors[0]);
            ColorList.Add("私立", colors[1]);

            ColorList.Add("總比率", colors[4]);
            ColorList.Add("總人數", colors[4]);
            return ColorList[Name];
        }

        #region Chart(一頁多圖)

        public static Chart BuildSeriesChart(string chartID, string Title)
        {
            Chart chart = new Chart();
            chart.ID = chartID;
            chart.BorderSkin.SkinStyle = BorderSkinStyle.Emboss;
            // Set Background Primary Color
            chart.BorderSkin.BackColor = Color.White;
            // Set Background Secondary Color
            chart.BorderSkin.BackSecondaryColor = Color.Blue;
            // Set Hatch Style
            chart.BorderSkin.BackHatchStyle = ChartHatchStyle.DarkVertical;
            // Set Gradient Type
            chart.BorderSkin.BackGradientStyle = GradientStyle.DiagonalRight;
            // Set Border Color
            chart.BorderSkin.BorderColor = Color.Yellow;
            // Set Border Style
            chart.BorderSkin.BorderDashStyle = ChartDashStyle.Solid;
            // Set Border Width
            chart.BorderSkin.BorderWidth = 2;
            chart.BackColor = Color.White;
            chart.Width = 800;
            chart.Height = 600;

            //建立一個ChartAreas，並對ChartAreas設定格式
            chart.ChartAreas.Add(chartID);
            chart.ChartAreas[chartID].BorderColor = System.Drawing.Color.FromArgb(64, 64, 64, 64);
            chart.ChartAreas[chartID].BorderDashStyle = ChartDashStyle.Solid;
            chart.ChartAreas[chartID].BackSecondaryColor = System.Drawing.Color.White;
            chart.ChartAreas[chartID].BackColor = System.Drawing.Color.FromArgb(64, 165, 191, 228);
            chart.ChartAreas[chartID].ShadowColor = System.Drawing.Color.Transparent;
            chart.ChartAreas[chartID].BackGradientStyle = GradientStyle.TopBottom;
            chart.ChartAreas[chartID].Area3DStyle.Rotation = 10;
            chart.ChartAreas[chartID].Area3DStyle.Perspective = 10;
            chart.ChartAreas[chartID].Area3DStyle.Inclination = 15;
            chart.ChartAreas[chartID].Area3DStyle.IsRightAngleAxes = false;
            chart.ChartAreas[chartID].Area3DStyle.WallWidth = 0;
            chart.ChartAreas[chartID].Area3DStyle.IsClustered = false;
            chart.ChartAreas[chartID].AxisY.LineColor = System.Drawing.Color.FromArgb(64, 64, 64, 64);
            chart.ChartAreas[chartID].AxisY.LabelStyle.Font = new System.Drawing.Font("Trebuchet MS", 8.25f, System.Drawing.FontStyle.Bold);
            chart.ChartAreas[chartID].AxisY.MajorGrid.LineColor = System.Drawing.Color.FromArgb(64, 64, 64, 64);
            chart.ChartAreas[chartID].AxisX.LineColor = System.Drawing.Color.FromArgb(64, 64, 64, 64);
            chart.ChartAreas[chartID].AxisX.LabelStyle.Font = new System.Drawing.Font("Trebuchet MS", 8.25f, System.Drawing.FontStyle.Bold);
            chart.ChartAreas[chartID].AxisX.MajorGrid.LineColor = System.Drawing.Color.FromArgb(64, 64, 64, 64);
            chart.ChartAreas[chartID].AxisY.LabelStyle.Format = "N0";

            Title t = new Title(Title, Docking.Top, new System.Drawing.Font("Trebuchet MS", 12, System.Drawing.FontStyle.Bold), System.Drawing.Color.FromArgb(26, 59, 105));
            chart.Titles.Add(t);

            chart.Legends.Add("圖例");
            chart.Legends["圖例"].Docking = Docking.Bottom;
            chart.Legends["圖例"].Alignment = System.Drawing.StringAlignment.Center;

            System.IO.MemoryStream ms = new System.IO.MemoryStream();
            chart.SaveImage(ms, ChartImageFormat.Png);
            ms.Seek(0, System.IO.SeekOrigin.Begin);

            return chart;
        }

        #endregion Chart(一頁多圖)
    }
}