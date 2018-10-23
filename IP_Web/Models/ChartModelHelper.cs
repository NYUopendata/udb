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
    public abstract class ChartClass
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

    //接受ChartController:S1_Chart_Index的呼叫
    public class ChartUiModelInterface//:ChartClass
    {
        private string ReturnChgName(string EngName)
        {
            DataSourceFormat GetChgName = new ExeMethodCharSource().GetDataSource(EngName);
            return GetChgName.ChartChgName;
        }

        public ChartUiModelInterface(string Name, IP_Web.Models.ChartQueryViewModels Model)
        {
            Model.TableEngName = Name;
            Model.TableChgName = ReturnChgName(Model.TableEngName);

            ChartTable CTable = new ChartTable(Model);
            ChartExplain CExplain = new ChartExplain(Model);
            ChartCheckBox CCheckBox = new ChartCheckBox(Name, Model);
        }
    }

    public class ChartCheckBox : ChartClass
    {
        private class ChartBoxMenuConvert
        {
            private Dictionary<string, string> CheckBoxMenu = new Dictionary<string, string>();

            private ChartBoxMenuConvert()
            {
                InitialFormName();
            }

            private void InitialFormName()
            {
                CheckBoxMenu.Add("YEAR", "CheckBoxListYear");
                CheckBoxMenu.Add("SEMESTER", "CheckBoxListUSemester");
                CheckBoxMenu.Add("SCHOOL", "CheckBoxListUSchool");
            }

            public string ReturnCheckBoxMenu(string key)
            {
                return CheckBoxMenu[key];
            }

            private static ChartBoxMenuConvert _ParameterHelper;

            public static ChartBoxMenuConvert Parameters
            {
                get
                {
                    if (_ParameterHelper == null)
                    {
                        _ParameterHelper = new ChartBoxMenuConvert();
                    }
                    return _ParameterHelper;
                }
            }
        }

        private void CreateCheckBox()
        {
            DataSourceFormat GetCheckBoxMenu = new ExeMethodCharSource().GetDataSource(this.ChartName);

            this.ChartViewModel.CheckBoxMenu = new List<string>();
            foreach (string element in GetCheckBoxMenu.ShowCheckBox)
            {
                this.ChartViewModel.CheckBoxMenu.Add(ChartBoxMenuConvert.Parameters.ReturnCheckBoxMenu(element));
            }
            CheckBoxListHelper.CreateChartCheckBox_UsingReflection(this.ChartViewModel, GetCheckBoxMenu.SqlTable, GetCheckBoxMenu.ShowCheckBox);
        }

        private void CheckRadioBox(IP_Web.Models.ChartQueryViewModels Model)
        {
            if (Model.OrginResultForChart == null)
            {
                Model.OrginResultForChart = new SqlActive().ConvertSql(this.ChartName);
                Model.OrginResultForChart = new Check_Y_Value().Exe_Check_Y_Value(Model.OrginResultForChart, Model.TableEngName);
                Model.TotalResult = Model.OrginResultForChart;
            }

            new TakeLastData().Method_setRadioBoxChecked(Model, Model.TotalResult);
        }

        public ChartCheckBox(string Name, IP_Web.Models.ChartQueryViewModels Model)
        {
            this.ChartName = Name;
            this.ChartViewModel = Model;
            CreateCheckBox();
            CheckRadioBox(Model);
        }
    }

    //圖表篩選方法(Pool)
    public class FilterChartSource
    {
        public void year(IP_Web.Models.ChartQueryViewModels Model, List<string> year)
        {
            IQueryable<ChartOutputFormat> filterItem;
            if (Model.TempFilterOrginResult == null)
                filterItem = Model.OrginResultForChart;
            else
                filterItem = Model.TempFilterOrginResult;

            if (year != null && year[0] != "null")
            {
                filterItem = (from x in filterItem where year.Contains(x.YEAR) select x);
            }
            Model.TempFilterOrginResult = filterItem;
        }

        public void semester(IP_Web.Models.ChartQueryViewModels Model, List<string> semester)
        {
            IQueryable<ChartOutputFormat> filterItem;
            if (Model.TempFilterOrginResult == null)
                filterItem = Model.OrginResultForChart;
            else
                filterItem = Model.TempFilterOrginResult;

            if (semester != null && semester[0] != "null" && semester[0] != "0")
            {
                filterItem = (from x in filterItem where semester.Contains(x.SEMESTER) select x);
            }
            Model.TempFilterOrginResult = filterItem;
        }

        public void school(IP_Web.Models.ChartQueryViewModels Model, List<string> school)
        {
            IQueryable<ChartOutputFormat> filterItem;
            if (Model.TempFilterOrginResult == null)
                filterItem = Model.OrginResultForChart;
            else
                filterItem = Model.TempFilterOrginResult;

            if (school != null && school[0] != "null" && school[0] != "0")
            {
                filterItem = (from x in filterItem where school.Contains(x.UNIVERSITY_ID) select x);
            }
            Model.TempFilterOrginResult = filterItem;
        }
    }

    //圖表篩選格式
    public class FilterItemClass
    {
        public string ItemName { get; set; }
        public List<string> ItemValue { get; set; }
    }

    //執行圖表篩選方法
    public class ReturnFilterChartSource
    {
        private void GetFilterChartSource(IP_Web.Models.ChartQueryViewModels model, List<FilterItemClass> FilterElements)
        {
            FilterChartSource FilterSource = new FilterChartSource();

            Type FilterSourceTypeObj = FilterSource.GetType();
            object classInstance = Activator.CreateInstance(FilterSourceTypeObj, null);

            foreach (FilterItemClass element in FilterElements)
            {
                MethodInfo myMethodInfo = FilterSourceTypeObj.GetMethod(element.ItemName);
                object[] mParam = new object[] { model, element.ItemValue };
                myMethodInfo.Invoke(classInstance, mParam);
            }
            model.TotalResult = model.TempFilterOrginResult;
            model.TempFilterOrginResult = null;
        }

        public ReturnFilterChartSource(IP_Web.Models.ChartQueryViewModels model, List<FilterItemClass> FilterElements)
        {
            GetFilterChartSource(model, FilterElements);
        }
    }

    public class GetChartUnit
    {
        public string MethodGetChartUnit(string Name)
        {
            DataSourceFormat GetUnit = new ExeMethodCharSource().GetDataSource(Name);
            return GetUnit.Unit;
        }

        public GetChartUnit()
        {
        }
    }

    public class GetChartTitle
    {
        public string MethodGetChartTitle(string Name, string ChartType)
        {
            DataSourceFormat GetLineTitle = new ExeMethodCharSource().GetDataSource(Name);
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

        public GetChartTitle()
        {
        }
    }

    public class GetChartTableTitle
    {
        public string MethodGetTitle(IP_Web.Models.ChartQueryViewModels Model)
        {
            //int TitleindexSting = Model.TableChgName.IndexOf('.');
            string TitletSting = Model.TableChgName.Substring(Model.TableChgName.IndexOf('.') + 1);
            //if (TitletSting.Contains("("))
            //{
            //    int TitleEndIndexString = TitletSting.IndexOf('(');
            //    string TitleReplaceString = TitletSting.Substring(TitleEndIndexString);
            //    TitletSting = TitletSting.Replace(TitleReplaceString, "");
            //}

            string TitleUnit = new GetChartUnit().MethodGetChartUnit(Model.TableEngName);

            return "歷年" + TitletSting + "(單位：" + TitleUnit + ")";
        }

        public GetChartTableTitle()
        {
        }
    }

    public class ChartTable //: ChartClass
    {
        private void CreateTableSource(IP_Web.Models.ChartQueryViewModels Model)
        {
            if (Model.OrginResult == null)
            {
                Model.OrginResult = new SqlActive().ConvertSql(Model.TableEngName);

                if (Model.TableEngName == "ChartWholeYearResearch2_1")
                {
                    Model.OrginResult = from p in Model.OrginResult
                                        select new ChartOutputFormat
                                        {
                                            YEAR = p.YEAR,
                                            SEMESTER = p.SEMESTER,
                                            UKIND = p.UKIND,
                                            UTYPE = p.UTYPE,
                                            SCHOOL = p.SCHOOL,
                                            COUNT = (Math.Round(p.COUNT / 100000000, 2))
                                        };
                }
            }

            CurrentUserMgr ChartUser = new CurrentUserMgr();
            IQueryable<ChartOutputFormat> result;
            if (ChartUser.IsHeipTeam("整合平台"))
            {
                result = Model.OrginResult;
            }
            else
            {
                //var filter = Model.TotalResult;
                result = (from x in Model.OrginResult where (x.ACTIVE == "Y") select x);
            }
            var filterItem = result;

            string target1 = string.Empty;
            string target2 = string.Empty;
            string target3 = string.Empty;
            string target4 = string.Empty;
            string target5 = string.Empty;
            string target6 = string.Empty;
            string target7 = string.Empty;

            switch (Model.TableEngName)
            {
                case "ChartStudent10_1":
                    filterItem = from p in filterItem
                                 group p by new { p.SCHOOL, p.YEAR, p.SEMESTER } into g
                                 select new ChartOutputFormat
                                 {
                                     YEAR = g.Key.YEAR,
                                     SEMESTER = g.Key.SEMESTER,
                                     SCHOOL = g.Key.SCHOOL,
                                     COUNT = g.Sum(p => p.COUNT)
                                 };

                    target1 = "美洲";
                    target2 = "非洲";
                    target3 = "歐洲";
                    target4 = "亞洲";
                    target5 = "大洋洲";

                    filterItem = from p in filterItem
                                 group p by new { p.YEAR, p.SEMESTER, p.SCHOOL } into g
                                 select new ChartOutputFormat
                                 {
                                     YEAR = g.Key.SEMESTER == "0" ? g.Key.YEAR : g.Key.YEAR + "-" + g.Key.SEMESTER,
                                     D_1_COUNT = g.Key.SCHOOL == target1 ? g.Sum(p => p.COUNT).ToString() : "0",
                                     D_2_COUNT = g.Key.SCHOOL == target2 ? g.Sum(p => p.COUNT).ToString() : "0",
                                     D_3_COUNT = g.Key.SCHOOL == target3 ? g.Sum(p => p.COUNT).ToString() : "0",
                                     D_4_COUNT = g.Key.SCHOOL == target4 ? g.Sum(p => p.COUNT).ToString() : "0",
                                     D_5_COUNT = g.Key.SCHOOL == target5 ? g.Sum(p => p.COUNT).ToString() : "0",
                                 };
                    filterItem = from p in filterItem
                                 group p by new { p.YEAR } into x
                                 select new ChartOutputFormat
                                 {
                                     YEAR = x.Key.YEAR,
                                     D_1_COUNT = x.Sum(p => int.Parse(p.D_1_COUNT)).ToString(),
                                     D_2_COUNT = x.Sum(p => int.Parse(p.D_2_COUNT)).ToString(),
                                     D_3_COUNT = x.Sum(p => int.Parse(p.D_3_COUNT)).ToString(),
                                     D_4_COUNT = x.Sum(p => int.Parse(p.D_4_COUNT)).ToString(),
                                     D_5_COUNT = x.Sum(p => int.Parse(p.D_5_COUNT)).ToString(),
                                     D_6_COUNT = x.Sum(p => double.Parse(p.D_1_COUNT) + double.Parse(p.D_2_COUNT) + double.Parse(p.D_3_COUNT) + double.Parse(p.D_4_COUNT) + double.Parse(p.D_5_COUNT)).ToString()
                                 };
                    break;

                case "ChartStudent11_1":
                    filterItem = from p in filterItem
                                 group p by new { p.SCHOOL, p.YEAR, p.SEMESTER } into g
                                 select new ChartOutputFormat
                                 {
                                     YEAR = g.Key.YEAR,
                                     SEMESTER = g.Key.SEMESTER,
                                     SCHOOL = g.Key.SCHOOL,
                                     COUNT = g.Sum(p => p.COUNT)
                                 };

                    target1 = "修讀學生";
                    target2 = "已取得學位學生";

                    filterItem = from p in filterItem
                                 group p by new { p.YEAR, p.SEMESTER, p.SCHOOL } into g
                                 select new ChartOutputFormat
                                 {
                                     YEAR = g.Key.SEMESTER == "0" ? g.Key.YEAR : g.Key.YEAR + "-" + g.Key.SEMESTER,
                                     D_1_COUNT = g.Key.SCHOOL == target1 ? g.Sum(p => p.COUNT).ToString() : "0",
                                     D_2_COUNT = g.Key.SCHOOL == target2 ? g.Sum(p => p.COUNT).ToString() : "0",
                                 };
                    filterItem = from p in filterItem
                                 group p by new { p.YEAR } into x
                                 select new ChartOutputFormat
                                 {
                                     YEAR = x.Key.YEAR,
                                     D_1_COUNT = x.Sum(p => int.Parse(p.D_1_COUNT)).ToString(),
                                     D_2_COUNT = x.Sum(p => int.Parse(p.D_2_COUNT)).ToString(),
                                     D_3_COUNT = x.Sum(p => double.Parse(p.D_1_COUNT) + double.Parse(p.D_2_COUNT)).ToString()
                                 };
                    break;

                case "ChartStudent22_1":
                    filterItem = from p in filterItem
                                 group p by new { p.SCHOOL, p.YEAR, p.SEMESTER } into g
                                 select new ChartOutputFormat
                                 {
                                     YEAR = g.Key.YEAR,
                                     SEMESTER = g.Key.SEMESTER,
                                     SCHOOL = g.Key.SCHOOL,
                                     COUNT = g.Sum(p => p.COUNT)
                                 };

                    target1 = "原住民";
                    target2 = "僑生";
                    target3 = "外國學生";

                    filterItem = from p in filterItem
                                 group p by new { p.YEAR, p.SEMESTER, p.SCHOOL } into g
                                 select new ChartOutputFormat
                                 {
                                     YEAR = g.Key.SEMESTER == "0" ? g.Key.YEAR : g.Key.YEAR + "-" + g.Key.SEMESTER,
                                     D_1_COUNT = g.Key.SCHOOL == target1 ? g.Sum(p => p.COUNT).ToString() : "0",
                                     D_2_COUNT = g.Key.SCHOOL == target2 ? g.Sum(p => p.COUNT).ToString() : "0",
                                     D_3_COUNT = g.Key.SCHOOL == target3 ? g.Sum(p => p.COUNT).ToString() : "0",
                                 };
                    filterItem = from p in filterItem
                                 group p by new { p.YEAR } into x
                                 select new ChartOutputFormat
                                 {
                                     YEAR = x.Key.YEAR,
                                     D_1_COUNT = x.Sum(p => int.Parse(p.D_1_COUNT)).ToString(),
                                     D_2_COUNT = x.Sum(p => int.Parse(p.D_2_COUNT)).ToString(),
                                     D_3_COUNT = x.Sum(p => int.Parse(p.D_3_COUNT)).ToString(),
                                 };
                    break;

                case "ChartStudent16_1":
                    filterItem = from p in filterItem
                                 group p by new { p.SCHOOL, p.YEAR, p.SEMESTER } into g
                                 select new ChartOutputFormat
                                 {
                                     YEAR = g.Key.YEAR,
                                     SEMESTER = g.Key.SEMESTER,
                                     SCHOOL = g.Key.SCHOOL,
                                     COUNT = g.Sum(p => p.COUNT)
                                 };

                    target1 = "公職";
                    target2 = "英語類";
                    target3 = "非英語類";
                    target4 = "其他";

                    filterItem = from p in filterItem
                                 group p by new { p.YEAR, p.SEMESTER, p.SCHOOL } into g
                                 select new ChartOutputFormat
                                 {
                                     YEAR = g.Key.SEMESTER == "0" ? g.Key.YEAR : g.Key.YEAR + "-" + g.Key.SEMESTER,
                                     D_1_COUNT = g.Key.SCHOOL == target1 ? g.Sum(p => p.COUNT).ToString() : "0",
                                     D_2_COUNT = g.Key.SCHOOL == target2 ? g.Sum(p => p.COUNT).ToString() : "0",
                                     D_3_COUNT = g.Key.SCHOOL == target3 ? g.Sum(p => p.COUNT).ToString() : "0",
                                     D_4_COUNT = g.Key.SCHOOL == target4 ? g.Sum(p => p.COUNT).ToString() : "0"
                                 };
                    filterItem = from p in filterItem
                                 group p by new { p.YEAR } into x
                                 select new ChartOutputFormat
                                 {
                                     YEAR = x.Key.YEAR,
                                     D_1_COUNT = x.Sum(p => int.Parse(p.D_1_COUNT)).ToString(),
                                     D_2_COUNT = x.Sum(p => int.Parse(p.D_2_COUNT)).ToString(),
                                     D_3_COUNT = x.Sum(p => int.Parse(p.D_3_COUNT)).ToString(),
                                     D_4_COUNT = x.Sum(p => int.Parse(p.D_4_COUNT)).ToString()
                                 };
                    break;

                case "ChartSchoolStaff3_1":
                    filterItem = from p in filterItem
                                 group p by new { p.SCHOOL, p.YEAR, p.SEMESTER } into g
                                 select new ChartOutputFormat
                                 {
                                     YEAR = g.Key.YEAR,
                                     SEMESTER = g.Key.SEMESTER,
                                     SCHOOL = g.Key.SCHOOL,
                                     COUNT = g.Sum(p => p.COUNT)
                                 };

                    target1 = "教授";
                    target2 = "副教授";
                    target3 = "助理教授";
                    target4 = "86年03月21日前之助教";
                    target5 = "講師";
                    target6 = "軍護教師";
                    target7 = "運動教練";

                    filterItem = from p in filterItem
                                 group p by new { p.YEAR, p.SEMESTER, p.SCHOOL } into g
                                 select new ChartOutputFormat
                                 {
                                     YEAR = g.Key.SEMESTER == "0" ? g.Key.YEAR : g.Key.YEAR + "-" + g.Key.SEMESTER,
                                     D_1_COUNT = g.Key.SCHOOL == target1 ? g.Sum(p => p.COUNT).ToString() : "0",
                                     D_2_COUNT = g.Key.SCHOOL == target2 ? g.Sum(p => p.COUNT).ToString() : "0",
                                     D_3_COUNT = g.Key.SCHOOL == target3 ? g.Sum(p => p.COUNT).ToString() : "0",
                                     D_4_COUNT = g.Key.SCHOOL == target4 ? g.Sum(p => p.COUNT).ToString() : "0",
                                     D_5_COUNT = g.Key.SCHOOL == target5 ? g.Sum(p => p.COUNT).ToString() : "0",
                                     D_6_COUNT = g.Key.SCHOOL == target6 ? g.Sum(p => p.COUNT).ToString() : "0",
                                     D_7_COUNT = g.Key.SCHOOL == target7 ? g.Sum(p => p.COUNT).ToString() : "0"
                                 };
                    filterItem = from p in filterItem
                                 group p by new { p.YEAR } into x
                                 select new ChartOutputFormat
                                 {
                                     YEAR = x.Key.YEAR,
                                     D_1_COUNT = x.Sum(p => int.Parse(p.D_1_COUNT)).ToString(),
                                     D_2_COUNT = x.Sum(p => int.Parse(p.D_2_COUNT)).ToString(),
                                     D_3_COUNT = x.Sum(p => int.Parse(p.D_3_COUNT)).ToString(),
                                     D_4_COUNT = x.Sum(p => int.Parse(p.D_4_COUNT)).ToString(),
                                     D_5_COUNT = x.Sum(p => int.Parse(p.D_5_COUNT)).ToString(),
                                     D_6_COUNT = x.Sum(p => int.Parse(p.D_6_COUNT)).ToString(),
                                     D_7_COUNT = x.Sum(p => int.Parse(p.D_7_COUNT)).ToString()
                                 };
                    break;

                case "ChartSchoolStaff4_1":
                    filterItem = from p in filterItem
                                 group p by new { p.SCHOOL, p.YEAR, p.SEMESTER } into g
                                 select new ChartOutputFormat
                                 {
                                     YEAR = g.Key.YEAR,
                                     SEMESTER = g.Key.SEMESTER,
                                     SCHOOL = g.Key.SCHOOL,
                                     COUNT = g.Sum(p => p.COUNT)
                                 };

                    target1 = "博士";
                    target2 = "碩士";
                    target3 = "學士";
                    target4 = "專科";
                    target5 = "其他";

                    filterItem = from p in filterItem
                                 group p by new { p.YEAR, p.SEMESTER, p.SCHOOL } into g
                                 select new ChartOutputFormat
                                 {
                                     YEAR = g.Key.SEMESTER == "0" ? g.Key.YEAR : g.Key.YEAR + "-" + g.Key.SEMESTER,
                                     D_1_COUNT = g.Key.SCHOOL == target1 ? g.Sum(p => p.COUNT).ToString() : "0",
                                     D_2_COUNT = g.Key.SCHOOL == target2 ? g.Sum(p => p.COUNT).ToString() : "0",
                                     D_3_COUNT = g.Key.SCHOOL == target3 ? g.Sum(p => p.COUNT).ToString() : "0",
                                     D_4_COUNT = g.Key.SCHOOL == target4 ? g.Sum(p => p.COUNT).ToString() : "0",
                                     D_5_COUNT = g.Key.SCHOOL == target5 ? g.Sum(p => p.COUNT).ToString() : "0"
                                 };
                    filterItem = from p in filterItem
                                 group p by new { p.YEAR } into x
                                 select new ChartOutputFormat
                                 {
                                     YEAR = x.Key.YEAR,
                                     D_1_COUNT = x.Sum(p => int.Parse(p.D_1_COUNT)).ToString(),
                                     D_2_COUNT = x.Sum(p => int.Parse(p.D_2_COUNT)).ToString(),
                                     D_3_COUNT = x.Sum(p => int.Parse(p.D_3_COUNT)).ToString(),
                                     D_4_COUNT = x.Sum(p => int.Parse(p.D_4_COUNT)).ToString(),
                                     D_5_COUNT = x.Sum(p => int.Parse(p.D_5_COUNT)).ToString()
                                 };
                    break;

                case "ChartSchoolStaff5_1":
                    filterItem = from p in filterItem
                                 group p by new { p.SCHOOL, p.YEAR, p.SEMESTER } into g
                                 select new ChartOutputFormat
                                 {
                                     YEAR = g.Key.YEAR,
                                     SEMESTER = g.Key.SEMESTER,
                                     SCHOOL = g.Key.SCHOOL,
                                     COUNT = g.Sum(p => p.COUNT)
                                 };

                    target1 = "專任";
                    target2 = "兼任";

                    filterItem = from p in filterItem
                                 group p by new { p.YEAR, p.SEMESTER, p.SCHOOL } into g
                                 select new ChartOutputFormat
                                 {
                                     YEAR = g.Key.SEMESTER == "0" ? g.Key.YEAR : g.Key.YEAR + "-" + g.Key.SEMESTER,
                                     D_1_COUNT = g.Key.SCHOOL == target1 ? g.Sum(p => p.COUNT).ToString() : "0",
                                     D_2_COUNT = g.Key.SCHOOL == target2 ? g.Sum(p => p.COUNT).ToString() : "0"
                                 };
                    filterItem = from p in filterItem
                                 group p by new { p.YEAR } into x
                                 select new ChartOutputFormat
                                 {
                                     YEAR = x.Key.YEAR,
                                     D_1_COUNT = x.Sum(p => int.Parse(p.D_1_COUNT)).ToString(),
                                     D_2_COUNT = x.Sum(p => int.Parse(p.D_2_COUNT)).ToString()
                                 };
                    break;

                default:
                    filterItem = from p in filterItem
                                 group p by new { p.SCHOOL, p.YEAR, p.SEMESTER, p.UKIND, p.UTYPE } into g
                                 select new ChartOutputFormat
                                 {
                                     YEAR = g.Key.YEAR,
                                     SEMESTER = g.Key.SEMESTER,
                                     UKIND = g.Key.UKIND,
                                     UTYPE = g.Key.UTYPE,
                                     SCHOOL = g.Key.SCHOOL,
                                     COUNT = g.Sum(p => p.COUNT)
                                 };

                    target1 = "公立大學校院";
                    target2 = "公立技專校院";
                    target3 = "私立大學校院";
                    target4 = "私立技專校院";

                    filterItem = from p in filterItem
                                 group p by new { p.YEAR, p.SEMESTER, p.SCHOOL, p.COUNT } into g
                                 select new ChartOutputFormat
                                 {
                                     YEAR = g.Key.SEMESTER == "0" ? g.Key.YEAR : g.Key.YEAR + "-" + g.Key.SEMESTER,
                                     D_1_COUNT = g.Key.SCHOOL == target1 ? g.Sum(p => p.COUNT).ToString() : "0",
                                     D_2_COUNT = g.Key.SCHOOL == target2 ? g.Sum(p => p.COUNT).ToString() : "0",
                                     D_3_COUNT = g.Key.SCHOOL == target3 ? g.Sum(p => p.COUNT).ToString() : "0",
                                     D_4_COUNT = g.Key.SCHOOL == target4 ? g.Sum(p => p.COUNT).ToString() : "0",
                                 };
                    filterItem = from p in filterItem
                                 group p by new { p.YEAR } into x
                                 //group p by p.D_1_COUNT into g
                                 select new ChartOutputFormat
                                 {
                                     YEAR = x.Key.YEAR,
                                     D_1_COUNT = x.Sum(p => double.Parse(p.D_1_COUNT)).ToString(),
                                     D_2_COUNT = x.Sum(p => double.Parse(p.D_2_COUNT)).ToString(),
                                     D_3_COUNT = x.Sum(p => double.Parse(p.D_3_COUNT)).ToString(),
                                     D_4_COUNT = x.Sum(p => double.Parse(p.D_4_COUNT)).ToString()
                                 };
                    filterItem = from p in filterItem
                                 group p by new { p.YEAR } into x
                                 //group p by p.D_1_COUNT into g
                                 select new ChartOutputFormat
                                 {
                                     YEAR = x.Key.YEAR,
                                     D_1_COUNT = x.Sum(p => double.Parse(p.D_1_COUNT)).ToString(),
                                     D_2_COUNT = x.Sum(p => double.Parse(p.D_2_COUNT)).ToString(),
                                     D_3_COUNT = x.Sum(p => double.Parse(p.D_3_COUNT)).ToString(),
                                     D_4_COUNT = x.Sum(p => double.Parse(p.D_4_COUNT)).ToString(),
                                     D_5_COUNT = x.Sum(p => double.Parse(p.D_4_COUNT) + double.Parse(p.D_3_COUNT) + double.Parse(p.D_2_COUNT) + double.Parse(p.D_1_COUNT)).ToString()
                                 };

                    double a_count = filterItem.Select(o => double.Parse(o.D_1_COUNT)).Sum();
                    double b_count = filterItem.Select(o => double.Parse(o.D_3_COUNT)).Sum();
                    Model.Sum1 = (a_count + b_count).ToString();

                    double a1_count = filterItem.Select(o => double.Parse(o.D_2_COUNT)).Sum();
                    double b1_count = filterItem.Select(o => double.Parse(o.D_4_COUNT)).Sum();
                    Model.Sum2 = (a1_count + b1_count).ToString();
                    Model.Sum3 = (a_count + b_count + a1_count + b1_count).ToString();
                    break;
            }

            foreach (var YearSemester in filterItem)
            {
                if (YearSemester.YEAR.ToString().Contains("-"))
                {
                    Model.YearSemester = "學年度-學期";
                }
                //else if (this.ChartName.Contains("WholeYear"))
                //{
                //    Model.YearSemester = "年度";
                //}
                else
                {
                    if (Model.TableEngName.Contains("WholeYear"))
                        Model.YearSemester = "年度";
                    else
                        Model.YearSemester = "學年度";
                }
                break;
            }
            Model.PagerResult = filterItem;
        }

        public ChartTable(IP_Web.Models.ChartQueryViewModels Model)
        {
            this.CreateTableSource(Model);
            Model.LineChartTitle = new GetChartTableTitle().MethodGetTitle(Model);
        }
    }

    public class ChartExplain //: ChartClass
    {
        //private List<string> Explain_context = new List<string>();
        private void GetExplain(IP_Web.Models.ChartQueryViewModels Model)
        {
            List<string> Explain_context = new List<string>();
            DataSourceFormat GetExplain = new ExeMethodCharSource().GetDataSource(Model.TableEngName);
            foreach (string element in GetExplain.ExplainContext)
            {
                Explain_context.Add(element);
            }
            Model.TableDefine = Explain_context;

            Explain_context = new List<string>();
            foreach (string element in GetExplain.ExplainContextForLineChart)
            {
                Explain_context.Add(element);
            }
            Model.TableDefineForLineChart = Explain_context;

            Explain_context = new List<string>();
            foreach (string element in GetExplain.ExplainContextForBarChart)
            {
                Explain_context.Add(element);
            }
            Model.TableDefineForBarChart = Explain_context;

            Explain_context = new List<string>();
            foreach (string element in GetExplain.ExplainContextForPieChart)
            {
                Explain_context.Add(element);
            }
            Model.TableDefineForPieChart = Explain_context;

            Explain_context = new List<string>();
            foreach (string element in GetExplain.ExplainContextForCombineChart)
            {
                Explain_context.Add(element);
            }
            Model.TableDefineForCombineChart = Explain_context;
            //return Explain_context;
        }

        public ChartExplain(IP_Web.Models.ChartQueryViewModels Model)
        {
            this.GetExplain(Model);
            //Model.TableDefine = this.GetExplain(Model.TableEngName);
        }
    }

    public class DataSourceFormat
    {
        public string ChartEngName { get; set; }
        public string ChartChgName { get; set; }

        public List<string> ExplainContext { get; set; }
        public List<string> ExplainContextForLineChart { get; set; }
        public List<string> ExplainContextForBarChart { get; set; }
        public List<string> ExplainContextForPieChart { get; set; }
        public List<string> ExplainContextForCombineChart { get; set; }

        public string SqlTable { get; set; }
        public string SqlString { get; set; }
        public List<string> ShowCheckBox { get; set; }
        public string Unit { get; set; }
        public string LineChartTitle { get; set; }
        public string BarChartTitle { get; set; }
        public string PieChartTitle { get; set; }
        public string CombineChartTitle { get; set; }

        public string L2BarChartTitle { get; set; }
        public string L2PieChartTitle { get; set; }
        public bool L1BarNSeries { get; set; }
        public bool L2BarNSeries { get; set; }

        public DataSourceFormat()
        {
            ExplainContext = new List<string>();
            ExplainContextForLineChart = new List<string>();
            ExplainContextForBarChart = new List<string>();
            ExplainContextForPieChart = new List<string>();
            ExplainContextForCombineChart = new List<string>();

            ShowCheckBox = new List<string>();
            L1BarNSeries = false;
            L2BarNSeries = false;
        }
    }

    public class CreateChartSource
    {
        #region 學生類

        #region 圖1.正式學籍在學學生人數統計表(選校版)

        public class ChartStudent1_1_SchoolName
        {
            public DataSourceFormat Data { get; set; }

            public void GetChartStudent1_1_SchoolName()
            {
                DataSourceFormat CreateData = new DataSourceFormat();
                CreateData.ChartEngName = "ChartStudent1_1";
                CreateData.ChartChgName = "學生類-圖1.正式學籍在學學生人數統計表(含本國學生、僑生、港澳生、陸生、外國學生)";
                CreateData.ExplainContext.Add("1.本表資料來源：「大學校院校務資料庫」及「技專校院校務基本資料庫」，並以每年3月15日、10月15日為資料統計基準日。");
                CreateData.ExplainContext.Add("2.本表公立大學包括臺北市立大學(臺北市立教育大學及臺北市立體育學院自102學年度起合併為臺北市立大學)；私立大學校院包括一般校院及宗教研修學院。另本表不包括國立空中大學及市立高雄市立空中大學。");

                CreateData.ExplainContextForLineChart.Add("1.本表資料來源：「大學校院校務資料庫」及「技專校院校務基本資料庫」，並以每年3月15日、10月15日為資料統計基準日。");
                CreateData.ExplainContextForLineChart.Add("2.本表公立大學包括臺北市立大學(臺北市立教育大學及臺北市立體育學院自102學年度起合併為臺北市立大學)；私立大學校院包括一般校院及宗教研修學院。另本表不包括國立空中大學及市立高雄市立空中大學。");
                CreateData.ExplainContextForLineChart.Add("3.X軸代表時間；Y軸代表人數。");
                CreateData.ExplainContextForLineChart.Add("4.數據經四捨五入取小數點第二位。");

                CreateData.ExplainContextForBarChart.Add("1.本表資料來源：「大學校院校務資料庫」及「技專校院校務基本資料庫」，並以每年3月15日、10月15日為資料統計基準日。");
                CreateData.ExplainContextForBarChart.Add("2.本表公立大學包括臺北市立大學(臺北市立教育大學及臺北市立體育學院自102學年度起合併為臺北市立大學)；私立大學校院包括一般校院及宗教研修學院。另本表不包括國立空中大學及市立高雄市立空中大學。");
                CreateData.ExplainContextForBarChart.Add("3.X軸代表學校體系；Y軸代表人數。");
                CreateData.ExplainContextForBarChart.Add("4.數據經四捨五入取小數點第二位。");
                CreateData.ExplainContextForBarChart.Add("5.百分比代表該體系佔全體系之百分比。");

                CreateData.ExplainContextForPieChart.Add("1.本表資料來源：「大學校院校務資料庫」及「技專校院校務基本資料庫」，並以每年3月15日、10月15日為資料統計基準日。");
                CreateData.ExplainContextForPieChart.Add("2.本表公立大學包括臺北市立大學(臺北市立教育大學及臺北市立體育學院自102學年度起合併為臺北市立大學)；私立大學校院包括一般校院及宗教研修學院。另本表不包括國立空中大學及市立高雄市立空中大學。");
                CreateData.ExplainContextForPieChart.Add("3.數據經四捨五入取小數點第二位。");
                CreateData.ExplainContextForPieChart.Add("4.百分比代表該體系佔全體系之百分比。");

                CreateData.ExplainContextForCombineChart.Add("1.本表資料來源：「大學校院校務資料庫」及「技專校院校務基本資料庫」，並以每年3月15日、10月15日為資料統計基準日。");
                CreateData.ExplainContextForCombineChart.Add("2.本表公立大學包括臺北市立大學(臺北市立教育大學及臺北市立體育學院自102學年度起合併為臺北市立大學)；私立大學校院包括一般校院及宗教研修學院。另本表不包括國立空中大學及市立高雄市立空中大學。");
                CreateData.ExplainContextForCombineChart.Add("3.X軸代表時間；Y軸代表人數。");
                CreateData.ExplainContextForCombineChart.Add("4.折線圖中的數據等於，其正下方長條圖數值之總和。");

                CreateData.SqlTable = "SYS_RPT_STUDENT1";
                CreateData.SqlString = @"SELECT * FROM (
SELECT RM.YEAR,RM.SEMESTER,'Reg' AS UTYPE, U.UNIVERSITY_KIND AS UKIND,
UNIVERSITY_ID
,CASE WHEN U.UNIVERSITY_KIND = 'Public' THEN '公立' ELSE '私立' END  + '大學校院' AS SCHOOL,
UNIVERSITY_NAME AS SCHOOL_NAME
,SUM(COUNT) AS COUNT
,S1.ACTIVE
FROM SYS_RPT_STUDENT1 S1
JOIN SYS_RPT_MST RM ON S1.RPT_MST_KEY=RM.RPT_MST_KEY
JOIN SYS_B_UNIVERSITY U ON S1.UNIVERSITY_KEY=U.UNIVERSITY_KEY
JOIN SYS_SYSTEM_DET AS SD ON S1.DEP_DET_KEY = SD.SYSTEM_DET_KEY
JOIN SYS_HEIP_EDU_SYSTEM AS HES ON SD.SCHOOL_SYSTEM = HES.BASIC_EDU_SYSTEM
WHERE U.UNIVERSITY_TYPE IS NOT NULL AND U.UNIVERSITY_TYPE NOT IN ('Mil','Air') AND U.UNIVERSITY_TYPE IN ('Reg','Rel')
AND S1.STATUS = 'Normal' AND RM.ACTIVE = 'Y' AND U.ACTIVE = 'Y' and sd.SCHOOL_SYSTEM not in ('TNB1', 'TNB4')
GROUP BY RM.YEAR,RM.SEMESTER,U.UNIVERSITY_KIND,U.UNIVERSITY_NAME,UNIVERSITY_ID,S1.ACTIVE
UNION
SELECT RM.YEAR,RM.SEMESTER,'Tech' AS UTYPE, U.UNIVERSITY_KIND AS UKIND,UNIVERSITY_ID,
CASE WHEN U.UNIVERSITY_KIND = 'Public' THEN '公立' ELSE '私立' END  + '技專校院' AS SCHOOL,
UNIVERSITY_NAME AS SCHOOL_NAME
,SUM(COUNT) AS COUNT
,S1.ACTIVE
FROM SYS_RPT_STUDENT1 S1
JOIN SYS_RPT_MST RM ON S1.RPT_MST_KEY=RM.RPT_MST_KEY
JOIN SYS_B_UNIVERSITY U ON S1.UNIVERSITY_KEY=U.UNIVERSITY_KEY
JOIN SYS_SYSTEM_DET AS SD ON S1.DEP_DET_KEY = SD.SYSTEM_DET_KEY
JOIN SYS_HEIP_EDU_SYSTEM AS HES ON SD.SCHOOL_SYSTEM = HES.BASIC_EDU_SYSTEM
WHERE U.UNIVERSITY_TYPE IS NOT NULL  AND U.UNIVERSITY_TYPE ='Tech' AND S1.STATUS = 'Normal'
 AND RM.ACTIVE = 'Y' AND U.ACTIVE = 'Y' and sd.SCHOOL_SYSTEM not in ('TNB1', 'TNB4')
GROUP BY RM.YEAR,RM.SEMESTER,U.UNIVERSITY_KIND,U.UNIVERSITY_NAME,UNIVERSITY_ID,S1.ACTIVE
) A
ORDER BY A.YEAR, A.SEMESTER, UKIND DESC, UTYPE";
                CreateData.ShowCheckBox.Add("YEAR");
                CreateData.ShowCheckBox.Add("SEMESTER");
                CreateData.ShowCheckBox.Add("SCHOOL");
                CreateData.Unit = "人數";
                CreateData.LineChartTitle = "正式學籍在學學生人數統計表(含本國學生、僑生、港澳生、陸生、外國學生)\n";
                CreateData.BarChartTitle = "正式學籍在學學生人數統計表(含本國學生、僑生、港澳生、陸生、外國學生)\n";
                CreateData.PieChartTitle = "正式學籍在學學生人數統計表(含本國學生、僑生、港澳生、陸生、外國學生)\n";
                CreateData.CombineChartTitle = "正式學籍在學學生人數統計表(含本國學生、僑生、港澳生、陸生、外國學生)\n";

                Data = CreateData;
                //return CreateData;
                //AllDataSource.Add(CreateData);
            }

            public ChartStudent1_1_SchoolName()
            {
                GetChartStudent1_1_SchoolName();
            }

            public static ChartStudent1_1_SchoolName _DataSource;

            public static ChartStudent1_1_SchoolName Parameters
            {
                get
                {
                    if (_DataSource == null)
                    {
                        _DataSource = new ChartStudent1_1_SchoolName();
                    }
                    return _DataSource;
                }
            }
        }

        #endregion 圖1.正式學籍在學學生人數統計表(選校版)

        #region 圖1.正式學籍在學學生人數統計表

        public class ChartStudent1_1
        {
            public DataSourceFormat Data { get; set; }

            public void GetChartStudent1_1()
            {
                DataSourceFormat CreateData = new DataSourceFormat();
                CreateData.ChartEngName = "ChartStudent1_1";
                CreateData.ChartChgName = "學生類 - 圖1.正式學籍在學學生人數統計表(含本國學生、僑生、港澳生、陸生、外國學生)";
                CreateData.ExplainContext.Add("1.本表資料來源：「大學校院校務資料庫」及「技專校院校務基本資料庫」，並以每年3月15日、10月15日為資料統計基準日。");
                CreateData.ExplainContext.Add("2.本表公立大學包括臺北市立大學(臺北市立教育大學及臺北市立體育學院自102學年度起合併為臺北市立大學)；私立大學校院包括一般校院及宗教研修學院。另本表不包括國立空中大學及市立高雄市立空中大學。");

                CreateData.ExplainContextForLineChart.Add("1.本表資料來源：「大學校院校務資料庫」及「技專校院校務基本資料庫」，並以每年3月15日、10月15日為資料統計基準日。");
                CreateData.ExplainContextForLineChart.Add("2.本表公立大學包括臺北市立大學(臺北市立教育大學及臺北市立體育學院自102學年度起合併為臺北市立大學)；私立大學校院包括一般校院及宗教研修學院。另本表不包括國立空中大學及市立高雄市立空中大學。");
                CreateData.ExplainContextForLineChart.Add("3.X軸代表時間；Y軸代表人數。");
                CreateData.ExplainContextForLineChart.Add("4.數據經四捨五入取小數點第二位。");

                CreateData.ExplainContextForBarChart.Add("1.本表資料來源：「大學校院校務資料庫」及「技專校院校務基本資料庫」，並以每年3月15日、10月15日為資料統計基準日。");
                CreateData.ExplainContextForBarChart.Add("2.本表公立大學包括臺北市立大學(臺北市立教育大學及臺北市立體育學院自102學年度起合併為臺北市立大學)；私立大學校院包括一般校院及宗教研修學院。另本表不包括國立空中大學及市立高雄市立空中大學。");
                CreateData.ExplainContextForBarChart.Add("3.X軸代表學校體系；Y軸代表人數。");
                CreateData.ExplainContextForBarChart.Add("4.數據經四捨五入取小數點第二位。");
                CreateData.ExplainContextForBarChart.Add("5.百分比代表該體系佔全體系之百分比。");

                CreateData.ExplainContextForPieChart.Add("1.本表資料來源：「大學校院校務資料庫」及「技專校院校務基本資料庫」，並以每年3月15日、10月15日為資料統計基準日。");
                CreateData.ExplainContextForPieChart.Add("2.本表公立大學包括臺北市立大學(臺北市立教育大學及臺北市立體育學院自102學年度起合併為臺北市立大學)；私立大學校院包括一般校院及宗教研修學院。另本表不包括國立空中大學及市立高雄市立空中大學。");
                CreateData.ExplainContextForPieChart.Add("3.數據經四捨五入取小數點第二位。");
                CreateData.ExplainContextForPieChart.Add("4.百分比代表該體系佔全體系之百分比。");

                CreateData.ExplainContextForCombineChart.Add("1.本表資料來源：「大學校院校務資料庫」及「技專校院校務基本資料庫」，並以每年3月15日、10月15日為資料統計基準日。");
                CreateData.ExplainContextForCombineChart.Add("2.本表公立大學包括臺北市立大學(臺北市立教育大學及臺北市立體育學院自102學年度起合併為臺北市立大學)；私立大學校院包括一般校院及宗教研修學院。另本表不包括國立空中大學及市立高雄市立空中大學。");
                CreateData.ExplainContextForCombineChart.Add("3.X軸代表時間；Y軸代表人數。");
                CreateData.ExplainContextForCombineChart.Add("4.折線圖中的數據等於，其正下方長條圖數值之總和。");

                CreateData.SqlTable = "SYS_RPT_STUDENT1";
                CreateData.SqlString = @"SELECT * FROM (
SELECT RM.YEAR,RM.SEMESTER,'Reg' AS UTYPE, U.UNIVERSITY_KIND AS UKIND,
CASE WHEN U.UNIVERSITY_KIND = 'Public' THEN '公立' ELSE '私立' END  + '大學校院' AS SCHOOL,
SUM(COUNT) AS COUNT
,S1.ACTIVE
FROM SYS_RPT_STUDENT1 S1
JOIN SYS_RPT_MST RM ON S1.RPT_MST_KEY=RM.RPT_MST_KEY
JOIN SYS_B_UNIVERSITY U ON S1.UNIVERSITY_KEY=U.UNIVERSITY_KEY
JOIN SYS_SYSTEM_DET AS SD ON S1.DEP_DET_KEY = SD.SYSTEM_DET_KEY
JOIN SYS_HEIP_EDU_SYSTEM AS HES ON SD.SCHOOL_SYSTEM = HES.BASIC_EDU_SYSTEM
WHERE U.UNIVERSITY_TYPE IS NOT NULL AND U.UNIVERSITY_TYPE NOT IN ('Mil','Air') AND U.UNIVERSITY_TYPE IN ('Reg','Rel')
AND S1.STATUS = 'Normal' AND RM.ACTIVE = 'Y' AND U.ACTIVE = 'Y' and sd.SCHOOL_SYSTEM not in ('TNB1', 'TNB4')
GROUP BY RM.YEAR,RM.SEMESTER,U.UNIVERSITY_KIND,S1.ACTIVE
UNION
SELECT RM.YEAR,RM.SEMESTER,'Tech' AS UTYPE, U.UNIVERSITY_KIND AS UKIND,
CASE WHEN U.UNIVERSITY_KIND = 'Public' THEN '公立' ELSE '私立' END  + '技專校院' AS SCHOOL,
SUM(COUNT) AS COUNT
,S1.ACTIVE
FROM SYS_RPT_STUDENT1 S1
JOIN SYS_RPT_MST RM ON S1.RPT_MST_KEY=RM.RPT_MST_KEY
JOIN SYS_B_UNIVERSITY U ON S1.UNIVERSITY_KEY=U.UNIVERSITY_KEY
JOIN SYS_SYSTEM_DET AS SD ON S1.DEP_DET_KEY = SD.SYSTEM_DET_KEY
JOIN SYS_HEIP_EDU_SYSTEM AS HES ON SD.SCHOOL_SYSTEM = HES.BASIC_EDU_SYSTEM
WHERE U.UNIVERSITY_TYPE IS NOT NULL  AND U.UNIVERSITY_TYPE ='Tech' AND S1.STATUS = 'Normal'
 AND RM.ACTIVE = 'Y' AND U.ACTIVE = 'Y' and sd.SCHOOL_SYSTEM not in ('TNB1', 'TNB4')
GROUP BY RM.YEAR,RM.SEMESTER,U.UNIVERSITY_KIND,S1.ACTIVE) A
ORDER BY A.YEAR, A.SEMESTER, UKIND DESC, UTYPE";
                CreateData.ShowCheckBox.Add("YEAR");
                CreateData.ShowCheckBox.Add("SEMESTER");
                CreateData.Unit = "人數";
                CreateData.LineChartTitle = "正式學籍在學學生人數統計表(含本國學生、僑生、港澳生、陸生、外國學生)\n";
                CreateData.BarChartTitle = "正式學籍在學學生人數統計表(含本國學生、僑生、港澳生、陸生、外國學生)\n";
                CreateData.PieChartTitle = "正式學籍在學學生人數統計表(含本國學生、僑生、港澳生、陸生、外國學生)\n";
                CreateData.CombineChartTitle = "正式學籍在學學生人數統計表(含本國學生、僑生、港澳生、陸生、外國學生)\n";

                Data = CreateData;
                //return CreateData;
                //AllDataSource.Add(CreateData);
            }

            public ChartStudent1_1()
            {
                GetChartStudent1_1();
            }

            public static ChartStudent1_1 _DataSource;

            public static ChartStudent1_1 Parameters
            {
                get
                {
                    if (_DataSource == null)
                    {
                        _DataSource = new ChartStudent1_1();
                    }
                    return _DataSource;
                }
            }
        }

        #endregion 圖1.正式學籍在學學生人數統計表

        #region 圖2.原住民學生人數統計表

        public class ChartStudent2_1
        {
            public DataSourceFormat Data { get; set; }

            public void GetChartStudent2_1()
            {
                DataSourceFormat CreateData = new DataSourceFormat();
                CreateData.ChartEngName = "ChartStudent2_1";
                CreateData.ChartChgName = "學生類 - 圖2.原住民學生人數統計表";
                CreateData.ExplainContext.Add("1.本表資料來源：由「教育部統計處」提供匯入，並以每年10月15日為資料統計基準日。");
                CreateData.ExplainContext.Add("2.本表公立大學包括臺北市立大學(臺北市立教育大學及臺北市立體育學院自102學年度起合併為臺北市立大學)；私立大學校院包括一般校院及宗教研修學院。另本表不包括國立空中大學及市立高雄市立空中大學。");

                CreateData.ExplainContextForLineChart.Add("1.本表資料來源：由「教育部統計處」提供匯入，並以每年10月15日為資料統計基準日。");
                CreateData.ExplainContextForLineChart.Add("2.本表公立大學包括臺北市立大學(臺北市立教育大學及臺北市立體育學院自102學年度起合併為臺北市立大學)；私立大學校院包括一般校院及宗教研修學院。另本表不包括國立空中大學及市立高雄市立空中大學。");
                CreateData.ExplainContextForLineChart.Add("3.X軸代表時間；Y軸代表人數。");
                CreateData.ExplainContextForLineChart.Add("4.數據經四捨五入取小數點第二位。");

                CreateData.ExplainContextForBarChart.Add("1.本表資料來源：由「教育部統計處」提供匯入，並以每年10月15日為資料統計基準日。");
                CreateData.ExplainContextForBarChart.Add("2.本表公立大學包括臺北市立大學(臺北市立教育大學及臺北市立體育學院自102學年度起合併為臺北市立大學)；私立大學校院包括一般校院及宗教研修學院。另本表不包括國立空中大學及市立高雄市立空中大學。");
                CreateData.ExplainContextForBarChart.Add("3.X軸代表學校體系；Y軸代表人數。");
                CreateData.ExplainContextForBarChart.Add("4.數據經四捨五入取小數點第二位。");
                CreateData.ExplainContextForBarChart.Add("5.百分比代表該體系佔全體系之百分比。");

                CreateData.ExplainContextForPieChart.Add("1.本表資料來源：由「教育部統計處」提供匯入，並以每年10月15日為資料統計基準日。");
                CreateData.ExplainContextForPieChart.Add("2.本表公立大學包括臺北市立大學(臺北市立教育大學及臺北市立體育學院自102學年度起合併為臺北市立大學)；私立大學校院包括一般校院及宗教研修學院。另本表不包括國立空中大學及市立高雄市立空中大學。");
                CreateData.ExplainContextForPieChart.Add("3.數據經四捨五入取小數點第二位。");
                CreateData.ExplainContextForPieChart.Add("4.百分比代表該體系佔全體系之百分比。");

                CreateData.ExplainContextForCombineChart.Add("1.本表資料來源：由「教育部統計處」提供匯入，並以每年10月15日為資料統計基準日。");
                CreateData.ExplainContextForCombineChart.Add("2.本表公立大學包括臺北市立大學(臺北市立教育大學及臺北市立體育學院自102學年度起合併為臺北市立大學)；私立大學校院包括一般校院及宗教研修學院。另本表不包括國立空中大學及市立高雄市立空中大學。");
                CreateData.ExplainContextForCombineChart.Add("3.X軸代表時間；Y軸代表人數。");
                CreateData.ExplainContextForCombineChart.Add("4.折線圖中的數據等於，其正下方長條圖數值之總和。");

                CreateData.SqlTable = "SYS_RPT_STUDENT2";
                CreateData.SqlString = @"SELECT * FROM (
SELECT RM.YEAR,RM.SEMESTER,U.UNIVERSITY_KIND AS UKIND,'Reg' AS UTYPE,
CASE WHEN U.UNIVERSITY_KIND = 'Public' THEN '公立' ELSE '私立' END  + '大學校院' AS SCHOOL,
SUM(COUNT) AS COUNT
, S2.ACTIVE
FROM SYS_RPT_STUDENT2 S2
INNER JOIN SYS_RPT_MST RM ON S2.RPT_MST_KEY=RM.RPT_MST_KEY
INNER JOIN SYS_B_UNIVERSITY U ON S2.UNIVERSITY_KEY=U.UNIVERSITY_KEY
WHERE U.UNIVERSITY_TYPE IS NOT NULL AND U.UNIVERSITY_TYPE NOT IN ('Mil','Air') AND U.UNIVERSITY_TYPE IN ('Reg','Rel')
AND RM.ACTIVE = 'Y' AND U.ACTIVE = 'Y'
GROUP BY RM.YEAR,RM.SEMESTER,U.UNIVERSITY_KIND, S2.ACTIVE
UNION
SELECT RM.YEAR,RM.SEMESTER,U.UNIVERSITY_KIND AS UKIND,'Tech' AS UTYPE,
CASE WHEN U.UNIVERSITY_KIND = 'Public' THEN '公立' ELSE '私立' END  + '技專校院' AS SCHOOL,
SUM(COUNT) AS D_10_COUNT
, S2.ACTIVE
FROM SYS_RPT_STUDENT2 S2
INNER JOIN SYS_RPT_MST RM ON S2.RPT_MST_KEY=RM.RPT_MST_KEY
INNER JOIN SYS_B_UNIVERSITY U ON S2.UNIVERSITY_KEY=U.UNIVERSITY_KEY
WHERE U.UNIVERSITY_TYPE IS NOT NULL  AND U.UNIVERSITY_TYPE ='Tech'
 AND RM.ACTIVE = 'Y' AND U.ACTIVE = 'Y'
GROUP BY RM.YEAR,RM.SEMESTER,U.UNIVERSITY_KIND, S2.ACTIVE) A
ORDER BY A.YEAR,A.SEMESTER, UKIND DESC, UTYPE";
                CreateData.ShowCheckBox.Add("YEAR");
                CreateData.Unit = "人數";
                CreateData.LineChartTitle = "原住民學生人數統計表";
                CreateData.BarChartTitle = "原住民學生人數統計表";
                CreateData.PieChartTitle = "原住民學生人數統計表";
                CreateData.CombineChartTitle = "原住民學生人數統計表";
                CreateData.L2BarChartTitle = "以學位統計";
                CreateData.L2PieChartTitle = "以性別統計";

                Data = CreateData;
                //return CreateData;
            }

            public ChartStudent2_1()
            {
                GetChartStudent2_1();
            }

            private static ChartStudent2_1 _DataSource;

            public static ChartStudent2_1 Parameters
            {
                get
                {
                    if (_DataSource == null)
                    {
                        _DataSource = new ChartStudent2_1();
                    }
                    return _DataSource;
                }
            }
        }

        #endregion 圖2.原住民學生人數統計表

        #region 圖3.僑生人數統計表

        public class ChartStudent3_1
        {
            public DataSourceFormat Data { get; set; }

            public void GetChartStudent3_1()
            {
                DataSourceFormat CreateData = new DataSourceFormat();
                CreateData.ChartEngName = "ChartStudent3_1";
                CreateData.ChartChgName = "學生類 - 圖3.僑生人數統計表";
                CreateData.ExplainContext.Add("1.本表資料來源：「大學校院校務資料庫」及「技專校院校務基本資料庫」，並以每年3月15日、10月15日為資料統計基準日。");
                CreateData.ExplainContext.Add("2.本表公立大學包括臺北市立大學(臺北市立教育大學及臺北市立體育學院自102學年度起合併為臺北市立大學)；私立大學校院包括一般校院及宗教研修學院。另本表不包括國立空中大學及市立高雄市立空中大學。");

                CreateData.ExplainContextForLineChart.Add("1.本表資料來源：「大學校院校務資料庫」及「技專校院校務基本資料庫」，並以每年3月15日、10月15日為資料統計基準日。");
                CreateData.ExplainContextForLineChart.Add("2.本表公立大學包括臺北市立大學(臺北市立教育大學及臺北市立體育學院自102學年度起合併為臺北市立大學)；私立大學校院包括一般校院及宗教研修學院。另本表不包括國立空中大學及市立高雄市立空中大學。");
                CreateData.ExplainContextForLineChart.Add("3.X軸代表時間；Y軸代表人數。");

                CreateData.ExplainContextForBarChart.Add("1.本表資料來源：「大學校院校務資料庫」及「技專校院校務基本資料庫」，並以每年3月15日、10月15日為資料統計基準日。");
                CreateData.ExplainContextForBarChart.Add("2.本表公立大學包括臺北市立大學(臺北市立教育大學及臺北市立體育學院自102學年度起合併為臺北市立大學)；私立大學校院包括一般校院及宗教研修學院。另本表不包括國立空中大學及市立高雄市立空中大學。");
                CreateData.ExplainContextForBarChart.Add("3.X軸代表學校體系；Y軸代表人數。");
                CreateData.ExplainContextForBarChart.Add("4.百分比代表該體系佔全體系之百分比。");

                CreateData.ExplainContextForPieChart.Add("1.本表資料來源：「大學校院校務資料庫」及「技專校院校務基本資料庫」，並以每年3月15日、10月15日為資料統計基準日。");
                CreateData.ExplainContextForPieChart.Add("2.本表公立大學包括臺北市立大學(臺北市立教育大學及臺北市立體育學院自102學年度起合併為臺北市立大學)；私立大學校院包括一般校院及宗教研修學院。另本表不包括國立空中大學及市立高雄市立空中大學。");
                CreateData.ExplainContextForPieChart.Add("3.百分比代表該體系佔全體系之百分比。");

                CreateData.ExplainContextForCombineChart.Add("1.本表資料來源：「大學校院校務資料庫」及「技專校院校務基本資料庫」，並以每年3月15日、10月15日為資料統計基準日。");
                CreateData.ExplainContextForCombineChart.Add("2.本表公立大學包括臺北市立大學(臺北市立教育大學及臺北市立體育學院自102學年度起合併為臺北市立大學)；私立大學校院包括一般校院及宗教研修學院。另本表不包括國立空中大學及市立高雄市立空中大學。");
                CreateData.ExplainContextForCombineChart.Add("3.X軸代表時間；Y軸代表人數。");
                CreateData.ExplainContextForCombineChart.Add("4.折線圖中的數據等於，其正下方長條圖數值之總和。");

                CreateData.SqlTable = "SYS_RPT_STUDENT3";
                //                CreateData.SqlString = @"SELECT * FROM (
                //SELECT RM.YEAR,RM.SEMESTER,'Reg' AS UTYPE, U.UNIVERSITY_KIND AS UKIND
                //,CASE WHEN U.UNIVERSITY_KIND = 'Public' THEN '公立' ELSE '私立' END  + '大學校院' AS SCHOOL
                //,SUM(COUNT) AS COUNT
                //,S3.ACTIVE
                //FROM SYS_RPT_STUDENT3 S3
                //INNER JOIN SYS_RPT_MST RM ON S3.RPT_MST_KEY=RM.RPT_MST_KEY
                //INNER JOIN SYS_B_UNIVERSITY U ON S3.UNIVERSITY_KEY=U.UNIVERSITY_KEY
                //JOIN SYS_SYSTEM_DET AS SD ON S3.DEP_DET_ID = SD.SYSTEM_DET_KEY
                //WHERE U.UNIVERSITY_TYPE IS NOT NULL AND U.UNIVERSITY_TYPE NOT IN ('Mil','Air') AND U.UNIVERSITY_TYPE IN ('Reg','Rel') AND S3.STATUS = 'Overseas'
                //AND RM.ACTIVE = 'Y' AND U.ACTIVE = 'Y' and sd.SCHOOL_SYSTEM not in ('TNB1', 'TNB4')
                //GROUP BY RM.YEAR,RM.SEMESTER,U.UNIVERSITY_KIND,S3.ACTIVE
                //UNION
                //SELECT RM.YEAR,RM.SEMESTER,'Tech' AS UTYPE, U.UNIVERSITY_KIND AS UKIND
                //,CASE WHEN U.UNIVERSITY_KIND = 'Public' THEN '公立' ELSE '私立' END  + '技專校院' AS SCHOOL
                //,SUM(COUNT) AS COUNT
                //,S3.ACTIVE
                //FROM SYS_RPT_STUDENT3 S3
                //INNER JOIN SYS_RPT_MST RM ON S3.RPT_MST_KEY=RM.RPT_MST_KEY
                //INNER JOIN SYS_B_UNIVERSITY U ON S3.UNIVERSITY_KEY=U.UNIVERSITY_KEY
                //JOIN SYS_SYSTEM_DET AS SD ON S3.DEP_DET_ID = SD.SYSTEM_DET_KEY
                //WHERE U.UNIVERSITY_TYPE IS NOT NULL  AND U.UNIVERSITY_TYPE ='Tech' AND S3.STATUS = 'Overseas'
                //AND RM.ACTIVE = 'Y' AND U.ACTIVE = 'Y' and sd.SCHOOL_SYSTEM not in ('TNB1', 'TNB4')
                //GROUP BY RM.YEAR,RM.SEMESTER,U.UNIVERSITY_KIND,S3.ACTIVE) A
                //ORDER BY A.YEAR, A.SEMESTER, UKIND DESC, UTYPE";
                CreateData.SqlString = @"SELECT * FROM (
SELECT YEAR, SEMESTER,'Reg' AS UTYPE, UKIND
,CASE WHEN UKIND = 'Public' THEN '公立' ELSE '私立' END  + '大學校院' AS SCHOOL
,SUM(D_16_COUNT) AS COUNT
,S3.ACTIVE
FROM SYS_RPT_S4_SUM_VIEW S3
WHERE UTYPE NOT IN ('Mil','Air') AND UTYPE IN ('Reg','Rel') AND S3.STATUS = 'Overseas'
and DEP_DET_TYPE not in ('TNB1', 'TNB4')
GROUP BY YEAR, SEMESTER, UKIND, S3.ACTIVE
UNION
SELECT YEAR, SEMESTER,'Tech' AS UTYPE, UKIND
,CASE WHEN UKIND = 'Public' THEN '公立' ELSE '私立' END  + '技專校院' AS SCHOOL
,SUM(D_16_COUNT) AS COUNT
,S3.ACTIVE
FROM SYS_RPT_S4_SUM_VIEW S3
WHERE UTYPE ='Tech' AND S3.STATUS = 'Overseas'
AND DEP_DET_TYPE not in ('TNB1', 'TNB4')
GROUP BY YEAR, SEMESTER, UKIND,S3.ACTIVE) A
ORDER BY A.YEAR, A.SEMESTER, UKIND DESC, UTYPE";
                CreateData.ShowCheckBox.Add("YEAR");
                CreateData.ShowCheckBox.Add("SEMESTER");
                CreateData.Unit = "人數";
                CreateData.LineChartTitle = "僑生人數統計表";
                CreateData.BarChartTitle = "僑生人數統計表";
                CreateData.PieChartTitle = "僑生人數統計表";
                CreateData.CombineChartTitle = "僑生人數統計表";
                CreateData.L2BarChartTitle = "以學位統計";
                CreateData.L2PieChartTitle = "以性別統計";

                Data = CreateData;
                //return CreateData;
            }

            public ChartStudent3_1()
            {
                GetChartStudent3_1();
            }

            private static ChartStudent3_1 _DataSource;

            public static ChartStudent3_1 Parameters
            {
                get
                {
                    if (_DataSource == null)
                    {
                        _DataSource = new ChartStudent3_1();
                    }
                    return _DataSource;
                }
            }
        }

        #endregion 圖3.僑生人數統計表

        #region 圖4.港澳生人數統計表

        public class ChartStudent4_1
        {
            public DataSourceFormat Data { get; set; }

            public void GetChartStudent4_1()
            {
                DataSourceFormat CreateData = new DataSourceFormat();
                CreateData.ChartEngName = "ChartStudent4_1";
                CreateData.ChartChgName = "學生類 - 圖4.港澳生人數統計表";
                CreateData.ExplainContext.Add("1.本表資料來源：「大學校院校務資料庫」及「技專校院校務基本資料庫」，並以每年3月15日、10月15日為資料統計基準日。");
                CreateData.ExplainContext.Add("2.本表公立大學包括臺北市立大學(臺北市立教育大學及臺北市立體育學院自102學年度起合併為臺北市立大學)；私立大學校院包括一般校院及宗教研修學院。另本表不包括國立空中大學及市立高雄市立空中大學。");

                CreateData.ExplainContextForLineChart.Add("1.本表資料來源：「大學校院校務資料庫」及「技專校院校務基本資料庫」，並以每年3月15日、10月15日為資料統計基準日。");
                CreateData.ExplainContextForLineChart.Add("2.本表公立大學包括臺北市立大學(臺北市立教育大學及臺北市立體育學院自102學年度起合併為臺北市立大學)；私立大學校院包括一般校院及宗教研修學院。另本表不包括國立空中大學及市立高雄市立空中大學。");
                CreateData.ExplainContextForLineChart.Add("3.X軸代表時間；Y軸代表人數。");

                CreateData.ExplainContextForBarChart.Add("1.本表資料來源：「大學校院校務資料庫」及「技專校院校務基本資料庫」，並以每年3月15日、10月15日為資料統計基準日。");
                CreateData.ExplainContextForBarChart.Add("2.本表公立大學包括臺北市立大學(臺北市立教育大學及臺北市立體育學院自102學年度起合併為臺北市立大學)；私立大學校院包括一般校院及宗教研修學院。另本表不包括國立空中大學及市立高雄市立空中大學。");
                CreateData.ExplainContextForBarChart.Add("3.X軸代表學校體系；Y軸代表人數。");
                CreateData.ExplainContextForBarChart.Add("4.百分比代表該體系佔全體系之百分比。");

                CreateData.ExplainContextForPieChart.Add("1.本表資料來源：「大學校院校務資料庫」及「技專校院校務基本資料庫」，並以每年3月15日、10月15日為資料統計基準日。");
                CreateData.ExplainContextForPieChart.Add("2.本表公立大學包括臺北市立大學(臺北市立教育大學及臺北市立體育學院自102學年度起合併為臺北市立大學)；私立大學校院包括一般校院及宗教研修學院。另本表不包括國立空中大學及市立高雄市立空中大學。");
                CreateData.ExplainContextForPieChart.Add("3.百分比代表該體系佔全體系之百分比。");

                CreateData.ExplainContextForCombineChart.Add("1.本表資料來源：「大學校院校務資料庫」及「技專校院校務基本資料庫」，並以每年3月15日、10月15日為資料統計基準日。");
                CreateData.ExplainContextForCombineChart.Add("2.本表公立大學包括臺北市立大學(臺北市立教育大學及臺北市立體育學院自102學年度起合併為臺北市立大學)；私立大學校院包括一般校院及宗教研修學院。另本表不包括國立空中大學及市立高雄市立空中大學。");
                CreateData.ExplainContextForCombineChart.Add("3.X軸代表時間；Y軸代表人數。");
                CreateData.ExplainContextForCombineChart.Add("4.折線圖中的數據等於，其正下方長條圖數值之總和。");

                CreateData.SqlTable = "SYS_RPT_STUDENT3";
                //                CreateData.SqlString = @"SELECT * FROM (
                //SELECT RM.YEAR,RM.SEMESTER,'Reg' AS UTYPE, U.UNIVERSITY_KIND AS UKIND,
                //CASE WHEN U.UNIVERSITY_KIND = 'Public' THEN '公立' ELSE '私立' END  + '大學校院' AS SCHOOL,
                //SUM(COUNT) AS COUNT
                //,S3.ACTIVE
                //FROM SYS_RPT_STUDENT3 S3
                //INNER JOIN SYS_RPT_MST RM ON S3.RPT_MST_KEY=RM.RPT_MST_KEY
                //INNER JOIN SYS_B_UNIVERSITY U ON S3.UNIVERSITY_KEY=U.UNIVERSITY_KEY
                //JOIN SYS_SYSTEM_DET AS SD ON S3.DEP_DET_ID = SD.SYSTEM_DET_KEY
                //WHERE U.UNIVERSITY_TYPE IS NOT NULL AND U.UNIVERSITY_TYPE NOT IN ('Mil','Air') AND U.UNIVERSITY_TYPE IN ('Reg','Rel') AND S3.STATUS = 'HK'
                //AND RM.ACTIVE = 'Y' AND U.ACTIVE = 'Y' and sd.SCHOOL_SYSTEM not in ('TNB1', 'TNB4')
                //GROUP BY RM.YEAR,RM.SEMESTER,U.UNIVERSITY_KIND,S3.ACTIVE
                //UNION
                //SELECT RM.YEAR,RM.SEMESTER,'Tech' AS UTYPE, U.UNIVERSITY_KIND AS UKIND,
                //CASE WHEN U.UNIVERSITY_KIND = 'Public' THEN '公立' ELSE '私立' END  + '技專校院' AS D_1_COUNT,
                //SUM(COUNT) AS COUNT
                //,S3.ACTIVE
                //FROM SYS_RPT_STUDENT3 S3
                //INNER JOIN SYS_RPT_MST RM ON S3.RPT_MST_KEY=RM.RPT_MST_KEY
                //INNER JOIN SYS_B_UNIVERSITY U ON S3.UNIVERSITY_KEY=U.UNIVERSITY_KEY
                //JOIN SYS_SYSTEM_DET AS SD ON S3.DEP_DET_ID = SD.SYSTEM_DET_KEY
                //WHERE U.UNIVERSITY_TYPE IS NOT NULL  AND U.UNIVERSITY_TYPE ='Tech' AND S3.STATUS = 'HK'
                //AND RM.ACTIVE = 'Y' AND U.ACTIVE = 'Y' and sd.SCHOOL_SYSTEM not in ('TNB1', 'TNB4')
                //GROUP BY RM.YEAR,RM.SEMESTER,U.UNIVERSITY_KIND,S3.ACTIVE) A
                //ORDER BY A.YEAR, A.SEMESTER, UKIND DESC, UTYPE";
                CreateData.SqlString = @"SELECT * FROM (
SELECT YEAR, SEMESTER, 'Reg' AS UTYPE, UKIND,
CASE WHEN UKIND = 'Public' THEN '公立' ELSE '私立' END  + '大學校院' AS SCHOOL,
SUM(D_16_COUNT) AS COUNT
,S3.ACTIVE
FROM SYS_RPT_S4_SUM_VIEW S3
WHERE UTYPE NOT IN ('Mil','Air') AND UTYPE IN ('Reg','Rel') AND S3.STATUS = 'HK'
and DEP_DET_TYPE not in ('TNB1', 'TNB4')
GROUP BY YEAR, SEMESTER, UKIND,S3.ACTIVE
UNION
SELECT YEAR, SEMESTER, 'Tech' AS UTYPE, UKIND,
CASE WHEN UKIND = 'Public' THEN '公立' ELSE '私立' END  + '技專校院' AS D_1_COUNT,
SUM(D_16_COUNT) AS COUNT
,S3.ACTIVE
FROM SYS_RPT_S4_SUM_VIEW S3
WHERE UTYPE ='Tech' AND S3.STATUS = 'HK'
and DEP_DET_TYPE not in ('TNB1', 'TNB4')
GROUP BY YEAR,SEMESTER,UKIND,S3.ACTIVE) A
ORDER BY A.YEAR, A.SEMESTER, UKIND DESC, UTYPE";
                CreateData.ShowCheckBox.Add("YEAR");
                CreateData.ShowCheckBox.Add("SEMESTER");
                CreateData.Unit = "人數";
                CreateData.LineChartTitle = "港澳生人數統計表";
                CreateData.BarChartTitle = "港澳生人數統計表";
                CreateData.PieChartTitle = "港澳生人數統計表";
                CreateData.CombineChartTitle = "港澳生人數統計表";
                CreateData.L2BarChartTitle = "以學位統計";
                CreateData.L2PieChartTitle = "以性別統計";

                Data = CreateData;
                //return CreateData;
            }

            public ChartStudent4_1()
            {
                GetChartStudent4_1();
            }

            private static ChartStudent4_1 _DataSource;

            public static ChartStudent4_1 Parameters
            {
                get
                {
                    if (_DataSource == null)
                    {
                        _DataSource = new ChartStudent4_1();
                    }
                    return _DataSource;
                }
            }
        }

        #endregion 圖4.港澳生人數統計表

        #region 圖5.陸生人數統計表

        public class ChartStudent5_1
        {
            public DataSourceFormat Data { get; set; }

            public void GetChartStudent5_1()
            {
                DataSourceFormat CreateData = new DataSourceFormat();
                CreateData.ChartEngName = "ChartStudent5_1";
                CreateData.ChartChgName = "學生類 - 圖5.陸生人數統計表";
                CreateData.ExplainContext.Add("1.本表資料來源：「大學校院校務資料庫」及「技專校院校務基本資料庫」，並以每年3月15日、10月15日為資料統計基準日。");
                CreateData.ExplainContext.Add("2.本表公立大學包括臺北市立大學(臺北市立教育大學及臺北市立體育學院自102學年度起合併為臺北市立大學)；私立大學校院包括一般校院及宗教研修學院。另本表不包括國立空中大學及市立高雄市立空中大學。");

                CreateData.ExplainContextForLineChart.Add("1.本表資料來源：「大學校院校務資料庫」及「技專校院校務基本資料庫」，並以每年3月15日、10月15日為資料統計基準日。");
                CreateData.ExplainContextForLineChart.Add("2.本表公立大學包括臺北市立大學(臺北市立教育大學及臺北市立體育學院自102學年度起合併為臺北市立大學)；私立大學校院包括一般校院及宗教研修學院。另本表不包括國立空中大學及市立高雄市立空中大學。");
                CreateData.ExplainContextForLineChart.Add("3.X軸代表時間；Y軸代表人數。");

                CreateData.ExplainContextForBarChart.Add("1.本表資料來源：「大學校院校務資料庫」及「技專校院校務基本資料庫」，並以每年3月15日、10月15日為資料統計基準日。");
                CreateData.ExplainContextForBarChart.Add("2.本表公立大學包括臺北市立大學(臺北市立教育大學及臺北市立體育學院自102學年度起合併為臺北市立大學)；私立大學校院包括一般校院及宗教研修學院。另本表不包括國立空中大學及市立高雄市立空中大學。");
                CreateData.ExplainContextForBarChart.Add("3.X軸代表學校體系；Y軸代表人數。");
                CreateData.ExplainContextForBarChart.Add("4.百分比代表該體系佔全體系之百分比。");

                CreateData.ExplainContextForPieChart.Add("1.本表資料來源：「大學校院校務資料庫」及「技專校院校務基本資料庫」，並以每年3月15日、10月15日為資料統計基準日。");
                CreateData.ExplainContextForPieChart.Add("2.本表公立大學包括臺北市立大學(臺北市立教育大學及臺北市立體育學院自102學年度起合併為臺北市立大學)；私立大學校院包括一般校院及宗教研修學院。另本表不包括國立空中大學及市立高雄市立空中大學。");
                CreateData.ExplainContextForPieChart.Add("3.百分比代表該體系佔全體系之百分比。");

                CreateData.ExplainContextForCombineChart.Add("1.本表資料來源：「大學校院校務資料庫」及「技專校院校務基本資料庫」，並以每年3月15日、10月15日為資料統計基準日。");
                CreateData.ExplainContextForCombineChart.Add("2.本表公立大學包括臺北市立大學(臺北市立教育大學及臺北市立體育學院自102學年度起合併為臺北市立大學)；私立大學校院包括一般校院及宗教研修學院。另本表不包括國立空中大學及市立高雄市立空中大學。");
                CreateData.ExplainContextForCombineChart.Add("3.X軸代表時間；Y軸代表人數。");
                CreateData.ExplainContextForCombineChart.Add("4.折線圖中的數據等於，其正下方長條圖數值之總和。");

                CreateData.SqlTable = "SYS_RPT_STUDENT3";
                //                CreateData.SqlString = @"SELECT * FROM (
                //SELECT RM.YEAR,RM.SEMESTER,'Reg' AS UTYPE, U.UNIVERSITY_KIND AS UKIND,
                //CASE WHEN U.UNIVERSITY_KIND = 'Public' THEN '公立' ELSE '私立' END  + '大學校院' AS SCHOOL,
                //SUM(COUNT) AS COUNT
                //, S3.ACTIVE
                //FROM SYS_RPT_STUDENT3 S3
                //INNER JOIN SYS_RPT_MST RM ON S3.RPT_MST_KEY=RM.RPT_MST_KEY
                //INNER JOIN SYS_B_UNIVERSITY U ON S3.UNIVERSITY_KEY=U.UNIVERSITY_KEY
                //JOIN SYS_SYSTEM_DET AS SD ON S3.DEP_DET_ID = SD.SYSTEM_DET_KEY
                //WHERE U.UNIVERSITY_TYPE IS NOT NULL AND U.UNIVERSITY_TYPE NOT IN ('Mil','Air') AND U.UNIVERSITY_TYPE IN ('Reg','Rel') AND S3.STATUS = 'China'
                //AND RM.ACTIVE = 'Y' AND U.ACTIVE = 'Y' and sd.SCHOOL_SYSTEM not in ('TNB1', 'TNB4')
                //GROUP BY RM.YEAR,RM.SEMESTER,U.UNIVERSITY_KIND, S3.ACTIVE
                //UNION
                //SELECT RM.YEAR,RM.SEMESTER,'Tech' AS UTYPE, U.UNIVERSITY_KIND AS UKIND,
                //CASE WHEN U.UNIVERSITY_KIND = 'Public' THEN '公立' ELSE '私立' END  + '技專校院' AS SCHOOL,
                //SUM(COUNT) AS COUNT
                //, S3.ACTIVE
                //FROM SYS_RPT_STUDENT3 S3
                //INNER JOIN SYS_RPT_MST RM ON S3.RPT_MST_KEY=RM.RPT_MST_KEY
                //INNER JOIN SYS_B_UNIVERSITY U ON S3.UNIVERSITY_KEY=U.UNIVERSITY_KEY
                //JOIN SYS_SYSTEM_DET AS SD ON S3.DEP_DET_ID = SD.SYSTEM_DET_KEY
                //WHERE U.UNIVERSITY_TYPE IS NOT NULL  AND U.UNIVERSITY_TYPE ='Tech' AND S3.STATUS = 'China'
                //AND RM.ACTIVE = 'Y' AND U.ACTIVE = 'Y' and sd.SCHOOL_SYSTEM not in ('TNB1', 'TNB4')
                //GROUP BY RM.YEAR,RM.SEMESTER,U.UNIVERSITY_KIND, S3.ACTIVE) A
                //ORDER BY A.YEAR, A.SEMESTER, UKIND DESC, UTYPE";
                CreateData.SqlString = @"SELECT * FROM (
SELECT YEAR, SEMESTER, 'Reg' AS UTYPE, UKIND,
CASE WHEN UKIND = 'Public' THEN '公立' ELSE '私立' END  + '大學校院' AS SCHOOL,
SUM(D_16_COUNT) AS COUNT
, S3.ACTIVE
FROM SYS_RPT_S4_SUM_VIEW S3
WHERE UTYPE NOT IN ('Mil','Air') AND UTYPE IN ('Reg','Rel') AND S3.STATUS = 'China'
and DEP_DET_TYPE not in ('TNB1', 'TNB4')
GROUP BY YEAR, SEMESTER, UKIND, S3.ACTIVE
UNION
SELECT YEAR, SEMESTER, 'Tech' AS UTYPE, UKIND,
CASE WHEN UKIND = 'Public' THEN '公立' ELSE '私立' END  + '技專校院' AS SCHOOL,
SUM(D_16_COUNT) AS COUNT
, S3.ACTIVE
FROM SYS_RPT_S4_SUM_VIEW S3
WHERE UTYPE ='Tech' AND S3.STATUS = 'China'
and DEP_DET_TYPE not in ('TNB1', 'TNB4')
GROUP BY YEAR, SEMESTER, UKIND, S3.ACTIVE) A
ORDER BY A.YEAR, A.SEMESTER, UKIND DESC, UTYPE";
                CreateData.ShowCheckBox.Add("YEAR");
                CreateData.ShowCheckBox.Add("SEMESTER");
                CreateData.Unit = "人數";
                CreateData.LineChartTitle = "陸生人數統計表";
                CreateData.BarChartTitle = "陸生人數統計表";
                CreateData.PieChartTitle = "陸生人數統計表";
                CreateData.CombineChartTitle = "陸生人數統計表";
                CreateData.L2BarChartTitle = "以學位統計";
                CreateData.L2PieChartTitle = "以性別統計";

                Data = CreateData;
                //return CreateData;
            }

            public ChartStudent5_1()
            {
                GetChartStudent5_1();
            }

            private static ChartStudent5_1 _DataSource;

            public static ChartStudent5_1 Parameters
            {
                get
                {
                    if (_DataSource == null)
                    {
                        _DataSource = new ChartStudent5_1();
                    }
                    return _DataSource;
                }
            }
        }

        #endregion 圖5.陸生人數統計表

        #region 圖6.外國學生人數統計表

        public class ChartStudent6_1
        {
            public DataSourceFormat Data { get; set; }

            public void GetChartStudent6_1()
            {
                DataSourceFormat CreateData = new DataSourceFormat();
                CreateData.ChartEngName = "ChartStudent6_1";
                CreateData.ChartChgName = "學生類 - 圖6.外國學生人數統計表";
                CreateData.ExplainContext.Add("1.資料來源為「國際及兩岸教育司」且統計時間為「3月15日及10月15日」。");
                CreateData.ExplainContext.Add("2.本表公立大學包括臺北市立大學(臺北市立教育大學及臺北市立體育學院自102學年度起合併為臺北市立大學)；私立大學校院包括一般校院及宗教研修學院。另本表不包括國立空中大學及市立高雄市立空中大學。");

                CreateData.ExplainContextForLineChart.Add("1.資料來源為「國際及兩岸教育司」且統計時間為「3月15日及10月15日」");
                CreateData.ExplainContextForLineChart.Add("2.本表公立大學包括臺北市立大學(臺北市立教育大學及臺北市立體育學院自102學年度起合併為臺北市立大學)；私立大學校院包括一般校院及宗教研修學院。另本表不包括國立空中大學及市立高雄市立空中大學。");
                CreateData.ExplainContextForLineChart.Add("3.X軸代表時間；Y軸代表人數。");
                CreateData.ExplainContextForLineChart.Add("4.數據經四捨五入取小數點第二位。");

                CreateData.ExplainContextForBarChart.Add("1.資料來源為「國際及兩岸教育司」且統計時間為「3月15日及10月15日」。");
                CreateData.ExplainContextForBarChart.Add("2.本表公立大學包括臺北市立大學(臺北市立教育大學及臺北市立體育學院自102學年度起合併為臺北市立大學)；私立大學校院包括一般校院及宗教研修學院。另本表不包括國立空中大學及市立高雄市立空中大學。");
                CreateData.ExplainContextForBarChart.Add("3.X軸代表學校體系；Y軸代表人數。");
                CreateData.ExplainContextForBarChart.Add("4.百分比代表該體系佔全體系之百分比。");

                CreateData.ExplainContextForPieChart.Add("1.資料來源為「國際及兩岸教育司」且統計時間為「3月15日及10月15日」。");
                CreateData.ExplainContextForPieChart.Add("2.本表公立大學包括臺北市立大學(臺北市立教育大學及臺北市立體育學院自102學年度起合併為臺北市立大學)；私立大學校院包括一般校院及宗教研修學院。另本表不包括國立空中大學及市立高雄市立空中大學。");
                CreateData.ExplainContextForPieChart.Add("3.百分比代表該體系佔全體系之百分比。");

                CreateData.ExplainContextForCombineChart.Add("1.資料來源為「國際及兩岸教育司」且統計時間為「3月15日及10月15日」。");
                CreateData.ExplainContextForCombineChart.Add("2.本表公立大學包括臺北市立大學(臺北市立教育大學及臺北市立體育學院自102學年度起合併為臺北市立大學)；私立大學校院包括一般校院及宗教研修學院。另本表不包括國立空中大學及市立高雄市立空中大學。");
                CreateData.ExplainContextForCombineChart.Add("3.X軸代表時間；Y軸代表人數。");
                CreateData.ExplainContextForCombineChart.Add("4.折線圖中的數據等於，其正下方長條圖數值之總和。");

                CreateData.SqlTable = "SYS_RPT_STUDENT4";
                CreateData.SqlString = @"SELECT * FROM (
SELECT RM.YEAR,RM.SEMESTER,U.UNIVERSITY_KIND AS UKIND,'Reg' AS UTYPE,
CASE WHEN U.UNIVERSITY_KIND = 'Public' THEN '公立' ELSE '私立' END  + '大學校院' AS SCHOOL,
SUM(COUNT) AS COUNT
,S4.ACTIVE
FROM SYS_RPT_STUDENT4 S4
INNER JOIN SYS_RPT_MST RM ON S4.RPT_MST_KEY=RM.RPT_MST_KEY
INNER JOIN SYS_B_UNIVERSITY U ON S4.UNIVERSITY_KEY=U.UNIVERSITY_KEY
WHERE U.UNIVERSITY_TYPE IS NOT NULL AND U.UNIVERSITY_TYPE NOT IN ('Mil','Air') AND U.UNIVERSITY_TYPE IN ('Reg','Rel') AND S4.GRADE NOT IN ('G')
AND RM.ACTIVE = 'Y' AND U.ACTIVE = 'Y'
GROUP BY RM.YEAR,RM.SEMESTER,U.UNIVERSITY_KIND,S4.ACTIVE
UNION
SELECT RM.YEAR,RM.SEMESTER,U.UNIVERSITY_KIND AS UKIND,'Tech' AS UTYPE,
CASE WHEN U.UNIVERSITY_KIND = 'Public' THEN '公立' ELSE '私立' END  + '技專校院' AS SCHOOL,
SUM(COUNT) AS COUNT
,S4.ACTIVE
FROM SYS_RPT_STUDENT4 S4
INNER JOIN SYS_RPT_MST RM ON S4.RPT_MST_KEY=RM.RPT_MST_KEY
INNER JOIN SYS_B_UNIVERSITY U ON S4.UNIVERSITY_KEY=U.UNIVERSITY_KEY
WHERE U.UNIVERSITY_TYPE IS NOT NULL  AND U.UNIVERSITY_TYPE ='Tech' AND S4.GRADE NOT IN ('G')
AND RM.ACTIVE = 'Y' AND U.ACTIVE = 'Y'
GROUP BY RM.YEAR,RM.SEMESTER,U.UNIVERSITY_KIND,S4.ACTIVE) A
ORDER BY A.YEAR,A.SEMESTER, UKIND DESC, UTYPE";
                CreateData.ShowCheckBox.Add("YEAR");
                CreateData.Unit = "人數";
                CreateData.LineChartTitle = "外國學生人數統計表";
                CreateData.BarChartTitle = "外國學生人數統計表";
                CreateData.PieChartTitle = "外國學生人數統計表";
                CreateData.CombineChartTitle = "外國學生人數統計表";
                CreateData.L2BarChartTitle = "以學位統計";
                CreateData.L2PieChartTitle = "以性別統計";

                Data = CreateData;
                //return CreateData;
            }

            public ChartStudent6_1()
            {
                GetChartStudent6_1();
            }

            private static ChartStudent6_1 _DataSource;

            public static ChartStudent6_1 Parameters
            {
                get
                {
                    if (_DataSource == null)
                    {
                        _DataSource = new ChartStudent6_1();
                    }
                    return _DataSource;
                }
            }
        }

        #endregion 圖6.外國學生人數統計表

        #region 圖7.延修生學生人數統計表

        public class ChartStudent7_1
        {
            public DataSourceFormat Data { get; set; }

            public void GetChartStudent7_1()
            {
                DataSourceFormat CreateData = new DataSourceFormat();
                CreateData.ChartEngName = "ChartStudent7_1";
                CreateData.ChartChgName = "學生類 - 圖7.延修生學生人數統計表";
                CreateData.ExplainContext.Add("1.本表資料來源：「大學校院校務資料庫」及「技專校院校務基本資料庫」，並以每年3月15日、10月15日為資料統計基準日。");
                CreateData.ExplainContext.Add("2.本表公立大學包括臺北市立大學(臺北市立教育大學及臺北市立體育學院自102學年度起合併為臺北市立大學)；私立大學校院包括一般校院及宗教研修學院。另本表不包括國立空中大學及市立高雄市立空中大學。");

                CreateData.ExplainContextForLineChart.Add("1.本表資料來源：「大學校院校務資料庫」及「技專校院校務基本資料庫」，並以每年3月15日、10月15日為資料統計基準日。");
                CreateData.ExplainContextForLineChart.Add("2.本表公立大學包括臺北市立大學(臺北市立教育大學及臺北市立體育學院自102學年度起合併為臺北市立大學)；私立大學校院包括一般校院及宗教研修學院。另本表不包括國立空中大學及市立高雄市立空中大學。");
                CreateData.ExplainContextForLineChart.Add("3.X軸代表時間；Y軸代表人數。");
                CreateData.ExplainContextForLineChart.Add("4.數據經四捨五入取小數點第二位。");

                CreateData.ExplainContextForBarChart.Add("1.本表資料來源：「大學校院校務資料庫」及「技專校院校務基本資料庫」，並以每年3月15日、10月15日為資料統計基準日。");
                CreateData.ExplainContextForBarChart.Add("2.本表公立大學包括臺北市立大學(臺北市立教育大學及臺北市立體育學院自102學年度起合併為臺北市立大學)；私立大學校院包括一般校院及宗教研修學院。另本表不包括國立空中大學及市立高雄市立空中大學。");
                CreateData.ExplainContextForBarChart.Add("3.X軸代表學校體系；Y軸代表人數。");
                CreateData.ExplainContextForBarChart.Add("4.數據經四捨五入取小數點第二位。");
                CreateData.ExplainContextForBarChart.Add("5.百分比代表該體系佔全體系之百分比。");

                CreateData.ExplainContextForPieChart.Add("1.本表資料來源：「大學校院校務資料庫」及「技專校院校務基本資料庫」，並以每年3月15日、10月15日為資料統計基準日。");
                CreateData.ExplainContextForPieChart.Add("2.本表公立大學包括臺北市立大學(臺北市立教育大學及臺北市立體育學院自102學年度起合併為臺北市立大學)；私立大學校院包括一般校院及宗教研修學院。另本表不包括國立空中大學及市立高雄市立空中大學。");
                CreateData.ExplainContextForPieChart.Add("3.數據經四捨五入取小數點第二位。");
                CreateData.ExplainContextForPieChart.Add("4.百分比代表該體系佔全體系之百分比。");

                CreateData.ExplainContextForCombineChart.Add("1.本表資料來源：「大學校院校務資料庫」及「技專校院校務基本資料庫」，並以每年3月15日、10月15日為資料統計基準日。");
                CreateData.ExplainContextForCombineChart.Add("2.本表公立大學包括臺北市立大學(臺北市立教育大學及臺北市立體育學院自102學年度起合併為臺北市立大學)；私立大學校院包括一般校院及宗教研修學院。另本表不包括國立空中大學及市立高雄市立空中大學。");
                CreateData.ExplainContextForCombineChart.Add("3.X軸代表時間；Y軸代表人數。");
                CreateData.ExplainContextForCombineChart.Add("4.折線圖中的數據等於，其正下方長條圖數值之總和。");

                CreateData.SqlTable = "SYS_RPT_STUDENT15";
                CreateData.SqlString = @"SELECT * FROM (
SELECT RM.YEAR,RM.SEMESTER,'Reg' AS UTYPE, U.UNIVERSITY_KIND AS UKIND,
CASE WHEN U.UNIVERSITY_KIND = 'Public' THEN '公立' ELSE '私立' END  + '大學校院' AS SCHOOL,
SUM(COUNT) AS COUNT
, S15.ACTIVE
FROM SYS_RPT_STUDENT15 S15
JOIN SYS_RPT_MST RM ON S15.RPT_MST_KEY=RM.RPT_MST_KEY
JOIN SYS_B_UNIVERSITY U ON S15.UNIVERSITY_KEY=U.UNIVERSITY_KEY
JOIN SYS_SYSTEM_DET AS SD ON S15.DEP_DET_ID = SD.SYSTEM_DET_KEY
JOIN SYS_HEIP_EDU_SYSTEM AS HES ON SD.SCHOOL_SYSTEM = HES.BASIC_EDU_SYSTEM
WHERE U.UNIVERSITY_TYPE IS NOT NULL AND U.UNIVERSITY_TYPE NOT IN ('Mil','Air') AND U.UNIVERSITY_TYPE IN ('Reg','Rel')
AND RM.ACTIVE = 'Y' AND U.ACTIVE = 'Y' and sd.SCHOOL_SYSTEM not in ('TNB1', 'TNB4')
GROUP BY RM.YEAR,RM.SEMESTER,U.UNIVERSITY_KIND, S15.ACTIVE
UNION
SELECT RM.YEAR,RM.SEMESTER,'Tech' AS UTYPE, U.UNIVERSITY_KIND AS UKIND,
CASE WHEN U.UNIVERSITY_KIND = 'Public' THEN '公立' ELSE '私立' END  + '技專校院' AS SCHOOL,
SUM(COUNT) AS COUNT
, S15.ACTIVE
FROM SYS_RPT_STUDENT15 S15
JOIN SYS_RPT_MST RM ON S15.RPT_MST_KEY=RM.RPT_MST_KEY
JOIN SYS_B_UNIVERSITY U ON S15.UNIVERSITY_KEY=U.UNIVERSITY_KEY
JOIN SYS_SYSTEM_DET AS SD ON S15.DEP_DET_ID = SD.SYSTEM_DET_KEY
JOIN SYS_HEIP_EDU_SYSTEM AS HES ON SD.SCHOOL_SYSTEM = HES.BASIC_EDU_SYSTEM
WHERE U.UNIVERSITY_TYPE IS NOT NULL  AND U.UNIVERSITY_TYPE ='Tech'
AND RM.ACTIVE = 'Y' AND U.ACTIVE = 'Y' and sd.SCHOOL_SYSTEM not in ('TNB1', 'TNB4')
GROUP BY RM.YEAR,RM.SEMESTER,U.UNIVERSITY_KIND, S15.ACTIVE) A
ORDER BY A.YEAR, A.SEMESTER,UKIND DESC, UTYPE";
                CreateData.ShowCheckBox.Add("YEAR");
                CreateData.ShowCheckBox.Add("SEMESTER");
                CreateData.Unit = "人數";
                CreateData.LineChartTitle = "延修生學生人數統計表";
                CreateData.BarChartTitle = "延修生學生人數統計表";
                CreateData.PieChartTitle = "延修生學生人數統計表";
                CreateData.CombineChartTitle = "延修生學生人數統計表";
                CreateData.L2BarChartTitle = "以學位統計";
                CreateData.L2PieChartTitle = "以性別統計";

                Data = CreateData;
                //return CreateData;
            }

            public ChartStudent7_1()
            {
                GetChartStudent7_1();
            }

            private static ChartStudent7_1 _DataSource;

            public static ChartStudent7_1 Parameters
            {
                get
                {
                    if (_DataSource == null)
                    {
                        _DataSource = new ChartStudent7_1();
                    }
                    return _DataSource;
                }
            }
        }

        #endregion 圖7.延修生學生人數統計表

        #region 圖8.修讀雙聯學制學生人數統計表(本國學生)

        public class ChartStudent8_1
        {
            public DataSourceFormat Data { get; set; }

            public void GetChartStudent8_1()
            {
                DataSourceFormat CreateData = new DataSourceFormat();
                CreateData.ChartEngName = "ChartStudent8_1";
                CreateData.ChartChgName = "學生類 - 圖8.修讀雙聯學制學生人數統計表(本國學生)";
                CreateData.ExplainContext.Add("1.本表資料來源：「大學校院校務資料庫」及「技專校院校務基本資料庫」，並以每年3月、10月統計前一學期資料。");
                CreateData.ExplainContext.Add("2.本表公立大學包括臺北市立大學(臺北市立教育大學及臺北市立體育學院自102學年度起合併為臺北市立大學)；私立大學校院包括一般校院及宗教研修學院。另本表不包括國立空中大學及市立高雄市立空中大學。");

                CreateData.ExplainContextForLineChart.Add("1.本表資料來源：「大學校院校務資料庫」及「技專校院校務基本資料庫」，並以每年3月、10月統計前一學期資料。");
                CreateData.ExplainContextForLineChart.Add("2.本表公立大學包括臺北市立大學(臺北市立教育大學及臺北市立體育學院自102學年度起合併為臺北市立大學)；私立大學校院包括一般校院及宗教研修學院。另本表不包括國立空中大學及市立高雄市立空中大學。");
                CreateData.ExplainContextForLineChart.Add("3.X軸代表時間；Y軸代表人數。");

                CreateData.ExplainContextForBarChart.Add("1.本表資料來源：「大學校院校務資料庫」及「技專校院校務基本資料庫」，並以每年3月、10月統計前一學期資料。");
                CreateData.ExplainContextForBarChart.Add("2.本表公立大學包括臺北市立大學(臺北市立教育大學及臺北市立體育學院自102學年度起合併為臺北市立大學)；私立大學校院包括一般校院及宗教研修學院。另本表不包括國立空中大學及市立高雄市立空中大學。");
                CreateData.ExplainContextForBarChart.Add("3.X軸代表學校體系；Y軸代表人數。");
                CreateData.ExplainContextForBarChart.Add("4.百分比代表該體系佔全體系之百分比。");

                CreateData.ExplainContextForPieChart.Add("1.本表資料來源：「大學校院校務資料庫」及「技專校院校務基本資料庫」，並以每年3月、10月統計前一學期資料。");
                CreateData.ExplainContextForPieChart.Add("2.本表公立大學包括臺北市立大學(臺北市立教育大學及臺北市立體育學院自102學年度起合併為臺北市立大學)；私立大學校院包括一般校院及宗教研修學院。另本表不包括國立空中大學及市立高雄市立空中大學。");
                CreateData.ExplainContextForPieChart.Add("3.百分比代表該體系佔全體系之百分比。");

                CreateData.ExplainContextForCombineChart.Add("1.本表資料來源：「大學校院校務資料庫」及「技專校院校務基本資料庫」，並以每年3月、10月統計前一學期資料。");
                CreateData.ExplainContextForCombineChart.Add("2.本表公立大學包括臺北市立大學(臺北市立教育大學及臺北市立體育學院自102學年度起合併為臺北市立大學)；私立大學校院包括一般校院及宗教研修學院。另本表不包括國立空中大學及市立高雄市立空中大學。");
                CreateData.ExplainContextForCombineChart.Add("3.X軸代表時間；Y軸代表人數。");
                CreateData.ExplainContextForCombineChart.Add("4.折線圖中的數據等於，其正下方長條圖數值之總和。");

                CreateData.SqlTable = "SYS_RPT_STUDENT5";
                //                CreateData.SqlString = @"SELECT * FROM (
                //SELECT RM.YEAR,RM.SEMESTER,'Reg' AS UTYPE, U.UNIVERSITY_KIND AS UKIND,
                //CASE WHEN U.UNIVERSITY_KIND = 'Public' THEN '公立' ELSE '私立' END  + '大學校院' AS SCHOOL,
                //SUM(S5.NATIVE_COUNT) AS COUNT
                //, S5.ACTIVE
                //FROM SYS_RPT_STUDENT5 S5
                //INNER JOIN SYS_RPT_MST RM ON S5.RPT_MST_KEY=RM.RPT_MST_KEY
                //INNER JOIN SYS_B_UNIVERSITY U ON S5.UNIVERSITY_KEY=U.UNIVERSITY_KEY
                //JOIN SYS_SYSTEM_DET AS SD ON S5.DEP_DET_ID = SD.SYSTEM_DET_KEY
                //WHERE U.UNIVERSITY_TYPE IS NOT NULL AND U.UNIVERSITY_TYPE NOT IN ('Mil','Air') AND U.UNIVERSITY_TYPE IN ('Reg','Rel')
                // AND RM.ACTIVE = 'Y' AND U.ACTIVE = 'Y' and sd.SCHOOL_SYSTEM not in ('TNB1', 'TNB4')
                //GROUP BY RM.YEAR,RM.SEMESTER,U.UNIVERSITY_KIND, S5.ACTIVE
                //UNION
                //SELECT RM.YEAR,RM.SEMESTER,'Tech' AS UTYPE, U.UNIVERSITY_KIND AS UKIND,
                //CASE WHEN U.UNIVERSITY_KIND = 'Public' THEN '公立' ELSE '私立' END  + '技專校院' AS SCHOOL,
                //SUM(S5.NATIVE_COUNT) AS COUNT
                //, S5.ACTIVE
                //FROM SYS_RPT_STUDENT5 S5
                //INNER JOIN SYS_RPT_MST RM ON S5.RPT_MST_KEY=RM.RPT_MST_KEY
                //INNER JOIN SYS_B_UNIVERSITY U ON S5.UNIVERSITY_KEY=U.UNIVERSITY_KEY
                //JOIN SYS_SYSTEM_DET AS SD ON S5.DEP_DET_ID = SD.SYSTEM_DET_KEY
                //WHERE U.UNIVERSITY_TYPE IS NOT NULL  AND U.UNIVERSITY_TYPE ='Tech'
                // AND RM.ACTIVE = 'Y' AND U.ACTIVE = 'Y' and sd.SCHOOL_SYSTEM not in ('TNB1', 'TNB4')
                //GROUP BY RM.YEAR,RM.SEMESTER,U.UNIVERSITY_KIND, S5.ACTIVE) A
                //ORDER BY A.YEAR, A.SEMESTER, UKIND DESC, UTYPE";
                CreateData.SqlString = @"SELECT * FROM (
SELECT YEAR, SEMESTER,'Reg' AS UTYPE, UKIND,
CASE WHEN UKIND = 'Public' THEN '公立' ELSE '私立' END  + '大學校院' AS SCHOOL,
SUM(S5.D_13_COUNT) AS COUNT
, S5.ACTIVE
FROM SYS_RPT_S8_SUM_VIEW S5
WHERE UTYPE NOT IN ('Mil','Air') AND UTYPE IN ('Reg','Rel')
and DEP_DET_TYPE not in ('TNB1', 'TNB4')
GROUP BY YEAR, SEMESTER, UKIND, S5.ACTIVE
UNION
SELECT YEAR, SEMESTER, 'Tech' AS UTYPE, UKIND,
CASE WHEN UKIND = 'Public' THEN '公立' ELSE '私立' END  + '技專校院' AS SCHOOL,
SUM(S5.D_13_COUNT) AS COUNT
, S5.ACTIVE
FROM SYS_RPT_S8_SUM_VIEW S5
WHERE UTYPE ='Tech'
 AND DEP_DET_TYPE not in ('TNB1', 'TNB4')
GROUP BY YEAR, SEMESTER, UKIND, S5.ACTIVE) A
ORDER BY A.YEAR, A.SEMESTER, UKIND DESC, UTYPE";
                CreateData.ShowCheckBox.Add("YEAR");
                CreateData.ShowCheckBox.Add("SEMESTER");
                CreateData.Unit = "人數";
                CreateData.LineChartTitle = "修讀雙聯學制學生人數統計表(本國學生)";
                CreateData.BarChartTitle = "修讀雙聯學制學生人數統計表(本國學生)";
                CreateData.PieChartTitle = "修讀雙聯學制學生人數統計表(本國學生)";
                CreateData.CombineChartTitle = "修讀雙聯學制學生人數統計表(本國學生)";
                CreateData.L2BarChartTitle = "以學位統計";
                CreateData.L2PieChartTitle = "以性別統計";

                Data = CreateData;
            }

            public ChartStudent8_1()
            {
                GetChartStudent8_1();
            }

            private static ChartStudent8_1 _DataSource;

            public static ChartStudent8_1 Parameters
            {
                get
                {
                    if (_DataSource == null)
                    {
                        _DataSource = new ChartStudent8_1();
                    }
                    return _DataSource;
                }
            }
        }

        #endregion 圖8.修讀雙聯學制學生人數統計表(本國學生)

        #region 圖9.修讀雙聯學制學生人數統計表(對方學校學生)

        public class ChartStudent9_1
        {
            public DataSourceFormat Data { get; set; }

            public void GetChartStudent9_1()
            {
                DataSourceFormat CreateData = new DataSourceFormat();
                CreateData.ChartEngName = "ChartStudent9_1";
                CreateData.ChartChgName = "學生類 - 圖9.修讀雙聯學制學生人數統計表(對方學校學生)";
                CreateData.ExplainContext.Add("1.本表資料來源：「大學校院校務資料庫」及「技專校院校務基本資料庫」，並以每年3月、10月統計前一學期資料。");
                CreateData.ExplainContext.Add("2.本表公立大學包括臺北市立大學(臺北市立教育大學及臺北市立體育學院自102學年度起合併為臺北市立大學)；私立大學校院包括一般校院及宗教研修學院。另本表不包括國立空中大學及市立高雄市立空中大學。");

                CreateData.ExplainContextForLineChart.Add("1.本表資料來源：「大學校院校務資料庫」及「技專校院校務基本資料庫」，並以每年3月、10月統計前一學期資料。");
                CreateData.ExplainContextForLineChart.Add("2.本表公立大學包括臺北市立大學(臺北市立教育大學及臺北市立體育學院自102學年度起合併為臺北市立大學)；私立大學校院包括一般校院及宗教研修學院。另本表不包括國立空中大學及市立高雄市立空中大學。");
                CreateData.ExplainContextForLineChart.Add("3.X軸代表時間；Y軸代表人數。");

                CreateData.ExplainContextForBarChart.Add("1.本表資料來源：「大學校院校務資料庫」及「技專校院校務基本資料庫」，並以每年3月、10月統計前一學期資料。");
                CreateData.ExplainContextForBarChart.Add("2.本表公立大學包括臺北市立大學(臺北市立教育大學及臺北市立體育學院自102學年度起合併為臺北市立大學)；私立大學校院包括一般校院及宗教研修學院。另本表不包括國立空中大學及市立高雄市立空中大學。");
                CreateData.ExplainContextForBarChart.Add("3.X軸代表學校體系；Y軸代表人數。");
                CreateData.ExplainContextForBarChart.Add("4.百分比代表該體系佔全體系之百分比。");

                CreateData.ExplainContextForPieChart.Add("1.本表資料來源：「大學校院校務資料庫」及「技專校院校務基本資料庫」，並以每年3月、10月統計前一學期資料。");
                CreateData.ExplainContextForPieChart.Add("2.本表公立大學包括臺北市立大學(臺北市立教育大學及臺北市立體育學院自102學年度起合併為臺北市立大學)；私立大學校院包括一般校院及宗教研修學院。另本表不包括國立空中大學及市立高雄市立空中大學。");
                CreateData.ExplainContextForPieChart.Add("3.百分比代表該體系佔全體系之百分比。");

                CreateData.ExplainContextForCombineChart.Add("1.本表資料來源：「大學校院校務資料庫」及「技專校院校務基本資料庫」，並以每年3月、10月統計前一學期資料。");
                CreateData.ExplainContextForCombineChart.Add("2.本表公立大學包括臺北市立大學(臺北市立教育大學及臺北市立體育學院自102學年度起合併為臺北市立大學)；私立大學校院包括一般校院及宗教研修學院。另本表不包括國立空中大學及市立高雄市立空中大學。");
                CreateData.ExplainContextForCombineChart.Add("3.X軸代表時間；Y軸代表人數。");
                CreateData.ExplainContextForCombineChart.Add("4.折線圖中的數據等於，其正下方長條圖數值之總和。");

                CreateData.SqlTable = "SYS_RPT_STUDENT5";
                //                CreateData.SqlString = @"SELECT * FROM (
                //SELECT RM.YEAR,RM.SEMESTER,'Reg' AS UTYPE, U.UNIVERSITY_KIND AS UKIND,
                //CASE WHEN U.UNIVERSITY_KIND = 'Public' THEN '公立' ELSE '私立' END  + '大學校院' AS SCHOOL,
                //SUM(S5.OPPOSITE_COUNT) AS COUNT
                //, S5.ACTIVE
                //FROM SYS_RPT_STUDENT5 S5
                //INNER JOIN SYS_RPT_MST RM ON S5.RPT_MST_KEY=RM.RPT_MST_KEY
                //INNER JOIN SYS_B_UNIVERSITY U ON S5.UNIVERSITY_KEY=U.UNIVERSITY_KEY
                //JOIN SYS_SYSTEM_DET AS SD ON S5.DEP_DET_ID = SD.SYSTEM_DET_KEY
                //WHERE U.UNIVERSITY_TYPE IS NOT NULL AND U.UNIVERSITY_TYPE NOT IN ('Mil','Air') AND U.UNIVERSITY_TYPE IN ('Reg','Rel')
                //AND RM.ACTIVE = 'Y' AND U.ACTIVE = 'Y' and sd.SCHOOL_SYSTEM not in ('TNB1', 'TNB4')
                //GROUP BY RM.YEAR,RM.SEMESTER,U.UNIVERSITY_KIND, S5.ACTIVE
                //UNION
                //SELECT RM.YEAR,RM.SEMESTER,'Tech' AS UTYPE, U.UNIVERSITY_KIND AS UKIND,
                //CASE WHEN U.UNIVERSITY_KIND = 'Public' THEN '公立' ELSE '私立' END  + '技專校院' AS SCHOOL,
                //SUM(S5.OPPOSITE_COUNT) AS COUNT
                //, S5.ACTIVE
                //FROM SYS_RPT_STUDENT5 S5
                //INNER JOIN SYS_RPT_MST RM ON S5.RPT_MST_KEY=RM.RPT_MST_KEY
                //INNER JOIN SYS_B_UNIVERSITY U ON S5.UNIVERSITY_KEY=U.UNIVERSITY_KEY
                //JOIN SYS_SYSTEM_DET AS SD ON S5.DEP_DET_ID = SD.SYSTEM_DET_KEY
                //WHERE U.UNIVERSITY_TYPE IS NOT NULL  AND U.UNIVERSITY_TYPE ='Tech'
                //AND RM.ACTIVE = 'Y' AND U.ACTIVE = 'Y' and sd.SCHOOL_SYSTEM not in ('TNB1', 'TNB4')
                //GROUP BY RM.YEAR,RM.SEMESTER,U.UNIVERSITY_KIND, S5.ACTIVE) A
                //ORDER BY A.YEAR, A.SEMESTER, UKIND DESC, UTYPE";
                CreateData.SqlString = @"SELECT * FROM (
SELECT YEAR, SEMESTER,'Reg' AS UTYPE, UKIND AS UKIND,
CASE WHEN UKIND = 'Public' THEN '公立' ELSE '私立' END  + '大學校院' AS SCHOOL,
SUM(S5.D_16_COUNT) AS COUNT
, S5.ACTIVE
FROM SYS_RPT_S8_SUM_VIEW S5
WHERE UTYPE NOT IN ('Mil','Air') AND UTYPE IN ('Reg','Rel')
and DEP_DET_TYPE not in ('TNB1', 'TNB4')
GROUP BY YEAR, SEMESTER, UKIND, S5.ACTIVE
UNION
SELECT YEAR, SEMESTER, 'Tech' AS UTYPE, UKIND,
CASE WHEN UKIND = 'Public' THEN '公立' ELSE '私立' END  + '技專校院' AS SCHOOL,
SUM(S5.D_16_COUNT) AS COUNT
, S5.ACTIVE
FROM SYS_RPT_S8_SUM_VIEW S5
WHERE UTYPE ='Tech'
AND DEP_DET_TYPE not in ('TNB1', 'TNB4')
GROUP BY YEAR, SEMESTER, UKIND, S5.ACTIVE) A
ORDER BY A.YEAR, A.SEMESTER, UKIND DESC, UTYPE";
                CreateData.ShowCheckBox.Add("YEAR");
                CreateData.ShowCheckBox.Add("SEMESTER");
                CreateData.Unit = "人數";
                CreateData.LineChartTitle = "修讀雙聯學制學生人數統計表(對方學校學生)";
                CreateData.BarChartTitle = "修讀雙聯學制學生人數統計表(對方學校學生)";
                CreateData.PieChartTitle = "修讀雙聯學制學生人數統計表(對方學校學生)";
                CreateData.CombineChartTitle = "修讀雙聯學制學生人數統計表(對方學校學生)";
                CreateData.L2BarChartTitle = "以學位統計";
                CreateData.L2PieChartTitle = "以性別統計";

                Data = CreateData;
            }

            public ChartStudent9_1()
            {
                GetChartStudent9_1();
            }

            private static ChartStudent9_1 _DataSource;

            public static ChartStudent9_1 Parameters
            {
                get
                {
                    if (_DataSource == null)
                    {
                        _DataSource = new ChartStudent9_1();
                    }
                    return _DataSource;
                }
            }
        }

        #endregion 圖9.修讀雙聯學制學生人數統計表(對方學校學生)

        #region 圖10.本國學生修讀雙聯學制學生人數統計表(以五大洲為統計)

        public class ChartStudent10_1
        {
            public DataSourceFormat Data { get; set; }

            public void GetChartStudent10_1()
            {
                DataSourceFormat CreateData = new DataSourceFormat();
                CreateData.ChartEngName = "ChartStudent10_1";
                CreateData.ChartChgName = "學生類 - 圖10.本國學生修讀雙聯學制學生人數統計表(以五大洲為統計)";
                CreateData.ExplainContext.Add("1.本表資料來源：「大學校院校務資料庫」及「技專校院校務基本資料庫」，並以每年3月、10月統計前一學期資料。");
                CreateData.ExplainContext.Add("2.本表公立大學包括臺北市立大學(臺北市立教育大學及臺北市立體育學院自102學年度起合併為臺北市立大學)；私立大學校院包括一般校院及宗教研修學院。另本表不包括國立空中大學及市立高雄市立空中大學。");

                CreateData.ExplainContextForLineChart.Add("1.本表資料來源：「大學校院校務資料庫」及「技專校院校務基本資料庫」，並以每年3月、10月統計前一學期資料。");
                CreateData.ExplainContextForLineChart.Add("2.本表公立大學包括臺北市立大學(臺北市立教育大學及臺北市立體育學院自102學年度起合併為臺北市立大學)；私立大學校院包括一般校院及宗教研修學院。另本表不包括國立空中大學及市立高雄市立空中大學。");
                CreateData.ExplainContextForLineChart.Add("3.X軸代表時間；Y軸代表人數。");

                CreateData.ExplainContextForBarChart.Add("1.本表資料來源：「大學校院校務資料庫」及「技專校院校務基本資料庫」，並以每年3月、10月統計前一學期資料。");
                CreateData.ExplainContextForBarChart.Add("2.本表公立大學包括臺北市立大學(臺北市立教育大學及臺北市立體育學院自102學年度起合併為臺北市立大學)；私立大學校院包括一般校院及宗教研修學院。另本表不包括國立空中大學及市立高雄市立空中大學。");
                CreateData.ExplainContextForBarChart.Add("3.X軸代表五大洲；Y軸代表人數。");
                CreateData.ExplainContextForBarChart.Add("4.百分比代表該體系佔全體系之百分比。");

                CreateData.ExplainContextForPieChart.Add("1.本表資料來源：「大學校院校務資料庫」及「技專校院校務基本資料庫」，並以每年3月、10月統計前一學期資料。");
                CreateData.ExplainContextForPieChart.Add("2.本表公立大學包括臺北市立大學(臺北市立教育大學及臺北市立體育學院自102學年度起合併為臺北市立大學)；私立大學校院包括一般校院及宗教研修學院。另本表不包括國立空中大學及市立高雄市立空中大學。");
                CreateData.ExplainContextForPieChart.Add("3.百分比代表該體系佔全體系之百分比。");

                CreateData.ExplainContextForCombineChart.Add("1.本表資料來源：「大學校院校務資料庫」及「技專校院校務基本資料庫」，並以每年3月、10月統計前一學期資料。");
                CreateData.ExplainContextForCombineChart.Add("2.本表公立大學包括臺北市立大學(臺北市立教育大學及臺北市立體育學院自102學年度起合併為臺北市立大學)；私立大學校院包括一般校院及宗教研修學院。另本表不包括國立空中大學及市立高雄市立空中大學。");
                CreateData.ExplainContextForCombineChart.Add("3.X軸代表時間；Y軸代表人數。");
                CreateData.ExplainContextForCombineChart.Add("4.折線圖中的數據等於，其正下方長條圖數值之總和。");

                CreateData.SqlTable = "SYS_RPT_STUDENT5";
                //                CreateData.SqlString = @"SELECT * FROM (
                //SELECT RM.YEAR,RM.SEMESTER,STATE5.NEW_DATA_ID AS FILTER1
                //,STATE5.NEW_DATA_NAME AS SCHOOL,
                //SUM(S5.NATIVE_COUNT) AS COUNT
                //, S5.ACTIVE
                //FROM SYS_RPT_STUDENT5 S5
                //INNER JOIN SYS_RPT_MST RM ON S5.RPT_MST_KEY=RM.RPT_MST_KEY
                //INNER JOIN SYS_B_UNIVERSITY U ON S5.UNIVERSITY_KEY=U.UNIVERSITY_KEY
                //INNER JOIN SYS_NATION AS SN ON S5.AREA = SN.NATION_ID
                //INNER JOIN SSYS_COMBOBOX_LIST AS SL3 ON SL3.DATA_ID = SN.STATE AND SL3.DATA_TYPE = 'State'
                //INNER JOIN FIVE_STATE_ForChart AS STATE5 ON SL3.DATA_ID = STATE5.DATA_ID
                //JOIN SYS_SYSTEM_DET AS SD ON S5.DEP_DET_ID = SD.SYSTEM_DET_KEY
                //WHERE U.UNIVERSITY_TYPE IS NOT NULL AND U.UNIVERSITY_TYPE NOT IN ('Mil','Air')
                //AND RM.ACTIVE = 'Y' AND U.ACTIVE = 'Y' AND SN.ACTIVE = 'Y' AND SL3.ACTIVE = 'Y'
                // and sd.SCHOOL_SYSTEM not in ('TNB1', 'TNB4')
                //GROUP BY RM.YEAR,RM.SEMESTER,STATE5.NEW_DATA_NAME,STATE5.NEW_DATA_ID, S5.ACTIVE
                //) A
                //WHERE COUNT != 0
                //ORDER BY A.YEAR, A.SEMESTER, FILTER1";
                CreateData.SqlString = @"select distinct * from
(
	SELECT * FROM (
	SELECT RM.YEAR,RM.SEMESTER,STATE5.NEW_DATA_ID AS FILTER1
	,STATE5.NEW_DATA_NAME AS SCHOOL,
	SUM(S5.NATIVE_COUNT) AS COUNT
	, S5.ACTIVE
	FROM SYS_RPT_STUDENT5 S5
	INNER JOIN SYS_RPT_MST RM ON S5.RPT_MST_KEY=RM.RPT_MST_KEY
	INNER JOIN SYS_B_UNIVERSITY U ON S5.UNIVERSITY_KEY=U.UNIVERSITY_KEY
	INNER JOIN SYS_NATION AS SN ON dbo.PadLeft(S5.AREA, N'0', 3) = dbo.PadLeft(SN.NATION_ID, N'0', 3)
	INNER JOIN SSYS_COMBOBOX_LIST AS SL3 ON SL3.DATA_ID = SN.STATE AND SL3.DATA_TYPE = 'State'
	INNER JOIN FIVE_STATE_ForChart AS STATE5 ON SL3.DATA_ID = STATE5.DATA_ID
	JOIN SYS_SYSTEM_DET AS SD ON S5.DEP_DET_ID = SD.SYSTEM_DET_KEY
	JOIN SYS_HEIP_EDU_SYSTEM AS HES ON SD.SCHOOL_SYSTEM = HES.BASIC_EDU_SYSTEM
	WHERE U.UNIVERSITY_TYPE IS NOT NULL AND U.UNIVERSITY_TYPE NOT IN ('Mil','Air')
	AND RM.ACTIVE = 'Y' AND U.ACTIVE = 'Y' AND SN.ACTIVE = 'Y' AND SL3.ACTIVE = 'Y'
	 and sd.SCHOOL_SYSTEM not in ('TNB1', 'TNB4')
	GROUP BY RM.YEAR,RM.SEMESTER,STATE5.NEW_DATA_NAME,STATE5.NEW_DATA_ID, S5.ACTIVE
	) A
	WHERE COUNT != 0
	--ORDER BY A.YEAR, A.SEMESTER, FILTER1
	union all
	SELECT * FROM (
	SELECT RM.YEAR,RM.SEMESTER,STATE5.NEW_DATA_ID AS FILTER1
	,STATE5.NEW_DATA_NAME AS SCHOOL,
	SUM(S5.NATIVE_COUNT) AS COUNT
	, S5.ACTIVE
	FROM SYS_RPT_STUDENT5_1 S5
	INNER JOIN SYS_RPT_MST RM ON S5.RPT_MST_KEY=RM.RPT_MST_KEY
	INNER JOIN SYS_B_UNIVERSITY U ON S5.UNIVERSITY_KEY=U.UNIVERSITY_KEY	
	INNER JOIN SYS_NATION AS SN ON dbo.PadLeft(S5.AREA, N'0', 3) = dbo.PadLeft(SN.NATION_ID, N'0', 3)
	INNER JOIN SSYS_COMBOBOX_LIST AS SL3 ON SL3.DATA_ID = SN.STATE AND SL3.DATA_TYPE = 'State'
	INNER JOIN FIVE_STATE_ForChart AS STATE5 ON SL3.DATA_ID = STATE5.DATA_ID	
	JOIN SYS_SYSTEM_DET AS SD ON S5.DEP_DET_ID = SD.SYSTEM_DET_KEY
	JOIN SYS_HEIP_EDU_SYSTEM AS HES ON SD.SCHOOL_SYSTEM = HES.BASIC_EDU_SYSTEM
	WHERE U.UNIVERSITY_TYPE IS NOT NULL AND U.UNIVERSITY_TYPE NOT IN ('Mil','Air')
	AND RM.ACTIVE = 'Y' AND U.ACTIVE = 'Y' AND SN.ACTIVE = 'Y' AND SL3.ACTIVE = 'Y'
	 and sd.SCHOOL_SYSTEM not in ('TNB1', 'TNB4')
	GROUP BY RM.YEAR,RM.SEMESTER,STATE5.NEW_DATA_NAME,STATE5.NEW_DATA_ID, S5.ACTIVE
	) b
	WHERE COUNT != 0
	--ORDER BY A.YEAR, A.SEMESTER, FILTER1
) top1
ORDER BY YEAR, SEMESTER, FILTER1";
                CreateData.ShowCheckBox.Add("YEAR");
                CreateData.ShowCheckBox.Add("SEMESTER");
                CreateData.Unit = "人數";
                CreateData.LineChartTitle = "本國學生修讀雙聯學制學生人數統計表(以五大洲為統計)";
                CreateData.BarChartTitle = "本國學生修讀雙聯學制學生人數統計表(以五大洲為統計)";
                CreateData.PieChartTitle = "本國學生修讀雙聯學制學生人數統計表(以五大洲為統計)";
                CreateData.CombineChartTitle = "本國學生修讀雙聯學制學生人數統計表(以五大洲為統計)";
                CreateData.L2BarChartTitle = "以學位統計";
                CreateData.L2PieChartTitle = "以性別統計";
                CreateData.L1BarNSeries = true;

                Data = CreateData;
            }

            public ChartStudent10_1()
            {
                GetChartStudent10_1();
            }

            private static ChartStudent10_1 _DataSource;

            public static ChartStudent10_1 Parameters
            {
                get
                {
                    if (_DataSource == null)
                    {
                        _DataSource = new ChartStudent10_1();
                    }
                    return _DataSource;
                }
            }
        }

        #endregion 圖10.本國學生修讀雙聯學制學生人數統計表(以五大洲為統計)

        #region 圖11.本國學生之雙聯學制學生人數統計表

        public class ChartStudent11_1
        {
            public DataSourceFormat Data { get; set; }

            public void GetChartStudent11_1()
            {
                DataSourceFormat CreateData = new DataSourceFormat();
                CreateData.ChartEngName = "ChartStudent11_1";
                CreateData.ChartChgName = "學生類 - 圖11.本國學生之雙聯學制學生人數統計表";
                CreateData.ExplainContext.Add("1.本表資料來源：「大學校院校務資料庫」及「技專校院校務基本資料庫」，並以每年3月、10月統計前一學期資料。");
                CreateData.ExplainContext.Add("2.本表公立大學包括臺北市立大學(臺北市立教育大學及臺北市立體育學院自102學年度起合併為臺北市立大學)；私立大學校院包括一般校院及宗教研修學院。另本表不包括國立空中大學及市立高雄市立空中大學。");

                CreateData.ExplainContextForLineChart.Add("1.本表資料來源：「大學校院校務資料庫」及「技專校院校務基本資料庫」，並以每年3月、10月統計前一學期資料。");
                CreateData.ExplainContextForLineChart.Add("2.本表公立大學包括臺北市立大學(臺北市立教育大學及臺北市立體育學院自102學年度起合併為臺北市立大學)；私立大學校院包括一般校院及宗教研修學院。另本表不包括國立空中大學及市立高雄市立空中大學。");
                CreateData.ExplainContextForLineChart.Add("3.X軸代表時間；Y軸代表人數。");

                CreateData.ExplainContextForBarChart.Add("1.本表資料來源：「大學校院校務資料庫」及「技專校院校務基本資料庫」，並以每年3月、10月統計前一學期資料。");
                CreateData.ExplainContextForBarChart.Add("2.本表公立大學包括臺北市立大學(臺北市立教育大學及臺北市立體育學院自102學年度起合併為臺北市立大學)；私立大學校院包括一般校院及宗教研修學院。另本表不包括國立空中大學及市立高雄市立空中大學。");
                CreateData.ExplainContextForBarChart.Add("3.X軸代表學校體系；Y軸代表人數。");
                CreateData.ExplainContextForBarChart.Add("4.百分比代表該體系佔全體系之百分比。");

                CreateData.ExplainContextForPieChart.Add("1.本表資料來源：「大學校院校務資料庫」及「技專校院校務基本資料庫」，並以每年3月、10月統計前一學期資料。");
                CreateData.ExplainContextForPieChart.Add("2.本表公立大學包括臺北市立大學(臺北市立教育大學及臺北市立體育學院自102學年度起合併為臺北市立大學)；私立大學校院包括一般校院及宗教研修學院。另本表不包括國立空中大學及市立高雄市立空中大學。");
                CreateData.ExplainContextForPieChart.Add("3.百分比代表該體系佔全體系之百分比。");

                CreateData.ExplainContextForCombineChart.Add("1.本表資料來源：「大學校院校務資料庫」及「技專校院校務基本資料庫」，並以每年3月、10月統計前一學期資料。");
                CreateData.ExplainContextForCombineChart.Add("2.本表公立大學包括臺北市立大學(臺北市立教育大學及臺北市立體育學院自102學年度起合併為臺北市立大學)；私立大學校院包括一般校院及宗教研修學院。另本表不包括國立空中大學及市立高雄市立空中大學。");
                CreateData.ExplainContextForCombineChart.Add("3.X軸代表時間；Y軸代表人數。");
                CreateData.ExplainContextForCombineChart.Add("4.折線圖中的數據等於，其正下方長條圖數值之總和。");

                CreateData.SqlTable = "SYS_RPT_STUDENT5";
                CreateData.SqlString = @"SELECT * FROM (
SELECT YEAR,SEMESTER,
D_9_COUNT AS SCHOOL,
SUM(D_10_COUNT) AS COUNT
,s5.ACTIVE
FROM SYS_RPT_STUDENT5_ForChart11 S5
WHERE UTYPE IS NOT NULL AND UTYPE NOT IN ('Mil','Air') AND UTYPE IN ('Reg','Rel','Tech')
GROUP BY YEAR,SEMESTER,D_9_COUNT,s5.ACTIVE
) A
ORDER BY A.YEAR, A.SEMESTER, SCHOOL DESC";
                CreateData.ShowCheckBox.Add("YEAR");
                CreateData.ShowCheckBox.Add("SEMESTER");
                CreateData.Unit = "人數";
                CreateData.LineChartTitle = "本國學生之雙聯學制學生人數統計表";
                CreateData.BarChartTitle = "本國學生之雙聯學制學生人數統計表";
                CreateData.PieChartTitle = "本國學生之雙聯學制學生人數統計表";
                CreateData.CombineChartTitle = "本國學生之雙聯學制學生人數統計表";
                CreateData.L2BarChartTitle = "以學位統計";
                CreateData.L2PieChartTitle = "以性別統計";
                CreateData.L1BarNSeries = true;

                Data = CreateData;
            }

            public ChartStudent11_1()
            {
                GetChartStudent11_1();
            }

            private static ChartStudent11_1 _DataSource;

            public static ChartStudent11_1 Parameters
            {
                get
                {
                    if (_DataSource == null)
                    {
                        _DataSource = new ChartStudent11_1();
                    }
                    return _DataSource;
                }
            }
        }

        #endregion 圖11.本國學生之雙聯學制學生人數統計表

        #region 新表-圖12.本國學生修讀雙聯學制學生人數統計表(以五大高國別為統計)

        public class ChartStudent10_2
        {
            public DataSourceFormat Data { get; set; }

            public void GetChartStudent10_2()
            {
                DataSourceFormat CreateData = new DataSourceFormat();
                CreateData.ChartEngName = "ChartStudent10_2";
                CreateData.ChartChgName = "圖12.本國學生修讀雙聯學制學生人數統計表(以五大高國別為統計)";
                CreateData.ExplainContext.Add("1.本表資料來源：「大學校院校務資料庫」及「技專校院校務基本資料庫」，並以每年3月、10月統計前一學期資料。");
                CreateData.ExplainContext.Add("2.本表公立大學包括臺北市立大學(臺北市立教育大學及臺北市立體育學院自102學年度起合併為臺北市立大學)；私立大學校院包括一般校院及宗教研修學院。另本表不包括國立空中大學及市立高雄市立空中大學。");
                CreateData.SqlTable = "SYS_RPT_STUDENT5";
                CreateData.SqlString = @"SELECT * FROM (
SELECT RM.YEAR,RM.SEMESTER,'Reg' AS UTYPE, U.UNIVERSITY_KIND AS UKIND, SL.SORTING_CODE, SN.NATION_ID AS FILTER1,
CASE WHEN U.UNIVERSITY_KIND = 'Public' THEN '公立' ELSE '私立' END  + '大學校院' AS D_9_COUNT,
SL2.DATA_NAME AS D_6_COUNT,
SL.DATA_NAME AS D_7_COUNT,
SN.NAME AS D_8_COUNT,
SN.NAME AS D_1_COUNT,
SUM(S5.NATIVE_COUNT) AS D_10_COUNT
FROM SYS_RPT_STUDENT5 S5
INNER JOIN SYS_RPT_MST RM ON S5.RPT_MST_KEY=RM.RPT_MST_KEY
INNER JOIN SYS_B_UNIVERSITY U ON S5.UNIVERSITY_KEY=U.UNIVERSITY_KEY
INNER JOIN SYS_SYSTEM_DET AS SD ON S5.DEP_DET_ID = SD.SYSTEM_DET_KEY
INNER JOIN SSYS_COMBOBOX_LIST AS SL ON SL.DATA_ID = SD.DATA_ID AND SL.DATA_TYPE = 'Level'
INNER JOIN SSYS_COMBOBOX_LIST AS SL2 ON SL2.DATA_ID = S5.GENDER AND SL2.DATA_TYPE = 'GENDER'
INNER JOIN SYS_HEIP_EDU_SYSTEM AS HES ON SD.SCHOOL_SYSTEM = HES.BASIC_EDU_SYSTEM
INNER JOIN SYS_NATION AS SN ON S5.AREA = SN.NATION_ID
WHERE U.UNIVERSITY_TYPE IS NOT NULL AND U.UNIVERSITY_TYPE NOT IN ('Mil','Air') AND U.UNIVERSITY_TYPE IN ('Reg','Rel')
AND S5.ACTIVE = 'Y' AND RM.ACTIVE = 'Y' AND U.ACTIVE = 'Y' AND SD.ACTIVE = 'Y' AND SL.ACTIVE = 'Y' AND SL2.ACTIVE = 'Y' AND HES.ACTIVE = 'Y' AND SN.ACTIVE = 'Y' AND SN.ACTIVE = 'Y'
and sd.SCHOOL_SYSTEM not in ('TNB1', 'TNB4')
GROUP BY RM.YEAR,RM.SEMESTER,U.UNIVERSITY_KIND,SL.DATA_NAME,SL2.DATA_NAME, SL.SORTING_CODE,SN.NATION_ID,SN.NAME
UNION
SELECT RM.YEAR,RM.SEMESTER,'Tech' AS UTYPE, U.UNIVERSITY_KIND AS UKIND, SL.SORTING_CODE,SN.NATION_ID AS FILTER1,
CASE WHEN U.UNIVERSITY_KIND = 'Public' THEN '公立' ELSE '私立' END  + '技專校院' AS D_9_COUNT,
SL2.DATA_NAME AS D_6_COUNT,
SL.DATA_NAME AS D_7_COUNT,
SN.NAME AS D_8_COUNT,
SN.NAME AS D_1_COUNT,
SUM(S5.NATIVE_COUNT) AS D_10_COUNT
FROM SYS_RPT_STUDENT5 S5
INNER JOIN SYS_RPT_MST RM ON S5.RPT_MST_KEY=RM.RPT_MST_KEY
INNER JOIN SYS_B_UNIVERSITY U ON S5.UNIVERSITY_KEY=U.UNIVERSITY_KEY
INNER JOIN SYS_SYSTEM_DET AS SD ON S5.DEP_DET_ID = SD.SYSTEM_DET_KEY
INNER JOIN SSYS_COMBOBOX_LIST AS SL ON SL.DATA_ID = SD.DATA_ID AND SL.DATA_TYPE = 'Level'
INNER JOIN SSYS_COMBOBOX_LIST AS SL2 ON SL2.DATA_ID = S5.GENDER AND SL2.DATA_TYPE = 'GENDER'
INNER JOIN SYS_HEIP_EDU_SYSTEM AS HES ON SD.SCHOOL_SYSTEM = HES.BASIC_EDU_SYSTEM
INNER JOIN SYS_NATION AS SN ON S5.AREA = SN.NATION_ID
WHERE U.UNIVERSITY_TYPE IS NOT NULL  AND U.UNIVERSITY_TYPE ='Tech'
AND S5.ACTIVE = 'Y' AND RM.ACTIVE = 'Y' AND U.ACTIVE = 'Y' AND SD.ACTIVE = 'Y' AND SL.ACTIVE = 'Y' AND SL2.ACTIVE = 'Y' AND HES.ACTIVE = 'Y' AND SN.ACTIVE = 'Y' AND SN.ACTIVE = 'Y'
and sd.SCHOOL_SYSTEM not in ('TNB1', 'TNB4')
GROUP BY RM.YEAR,RM.SEMESTER,U.UNIVERSITY_KIND,SL.DATA_NAME,SL2.DATA_NAME, SL.SORTING_CODE,SN.NATION_ID,SN.NAME
) A
WHERE D_10_COUNT != 0
ORDER BY A.YEAR, A.SEMESTER, UTYPE, UKIND DESC, FILTER1,SORTING_CODE,D_6_COUNT DESC";
                CreateData.ShowCheckBox.Add("YEAR");
                CreateData.ShowCheckBox.Add("SEMESTER");
                CreateData.Unit = "人數";
                CreateData.L2BarChartTitle = "以學位統計";
                CreateData.L2PieChartTitle = "以性別統計";
                CreateData.L1BarNSeries = true;

                Data = CreateData;
            }

            public ChartStudent10_2()
            {
                GetChartStudent10_2();
            }

            private static ChartStudent10_2 _DataSource;

            public static ChartStudent10_2 Parameters
            {
                get
                {
                    if (_DataSource == null)
                    {
                        _DataSource = new ChartStudent10_2();
                    }
                    return _DataSource;
                }
            }
        }

        #endregion 新表-圖12.本國學生修讀雙聯學制學生人數統計表(以五大高國別為統計)

        #region 圖12.學生實習人數統計表

        public class ChartStudent12_1
        {
            public DataSourceFormat Data { get; set; }

            public void GetChartStudent12_1()
            {
                DataSourceFormat CreateData = new DataSourceFormat();
                CreateData.ChartEngName = "ChartStudent12_1";
                CreateData.ChartChgName = "學生類 - 圖12.學生實習人數統計表";
                CreateData.ExplainContext.Add("1.本表資料來源：「大學校院校務資料庫」及「技專校院校務基本資料庫」，並以每年10月統計前一學年度資料。");
                CreateData.ExplainContext.Add("2.本表公立大學包括臺北市立大學(臺北市立教育大學及臺北市立體育學院自102學年度起合併為臺北市立大學)；私立大學校院包括一般校院及宗教研修學院。另本表不包括國立空中大學及市立高雄市立空中大學。");

                CreateData.ExplainContextForLineChart.Add("1.本表資料來源：「大學校院校務資料庫」及「技專校院校務基本資料庫」，並以每年10月統計前一學年度資料。");
                CreateData.ExplainContextForLineChart.Add("2.本表公立大學包括臺北市立大學(臺北市立教育大學及臺北市立體育學院自102學年度起合併為臺北市立大學)；私立大學校院包括一般校院及宗教研修學院。另本表不包括國立空中大學及市立高雄市立空中大學。");
                CreateData.ExplainContextForLineChart.Add("3.X軸代表時間；Y軸代表人數。");
                CreateData.ExplainContextForLineChart.Add("4.數據經四捨五入取小數點第二位。");

                CreateData.ExplainContextForBarChart.Add("1.本表資料來源：「大學校院校務資料庫」及「技專校院校務基本資料庫」，並以每年10月統計前一學年度資料。");
                CreateData.ExplainContextForBarChart.Add("2.本表公立大學包括臺北市立大學(臺北市立教育大學及臺北市立體育學院自102學年度起合併為臺北市立大學)；私立大學校院包括一般校院及宗教研修學院。另本表不包括國立空中大學及市立高雄市立空中大學。");
                CreateData.ExplainContextForBarChart.Add("3.X軸代表學校體系；Y軸代表人數。");
                CreateData.ExplainContextForBarChart.Add("4.數據經四捨五入取小數點第二位。");
                CreateData.ExplainContextForBarChart.Add("5.百分比代表該體系佔全體系之百分比。");

                CreateData.ExplainContextForPieChart.Add("1.本表資料來源：「大學校院校務資料庫」及「技專校院校務基本資料庫」，並以每年10月統計前一學年度資料。");
                CreateData.ExplainContextForPieChart.Add("2.本表公立大學包括臺北市立大學(臺北市立教育大學及臺北市立體育學院自102學年度起合併為臺北市立大學)；私立大學校院包括一般校院及宗教研修學院。另本表不包括國立空中大學及市立高雄市立空中大學。");
                CreateData.ExplainContextForPieChart.Add("3.數據經四捨五入取小數點第二位。");
                CreateData.ExplainContextForPieChart.Add("4.百分比代表該體系佔全體系之百分比。");

                CreateData.ExplainContextForCombineChart.Add("1.本表資料來源：「大學校院校務資料庫」及「技專校院校務基本資料庫」，並以每年10月統計前一學年度資料。");
                CreateData.ExplainContextForCombineChart.Add("2.本表公立大學包括臺北市立大學(臺北市立教育大學及臺北市立體育學院自102學年度起合併為臺北市立大學)；私立大學校院包括一般校院及宗教研修學院。另本表不包括國立空中大學及市立高雄市立空中大學。");
                CreateData.ExplainContextForCombineChart.Add("3.X軸代表時間；Y軸代表人數。");
                CreateData.ExplainContextForCombineChart.Add("4.折線圖中的數據等於，其正下方長條圖數值之總和。");

                CreateData.SqlTable = "SYS_RPT_STUDENT8";
                CreateData.SqlString = @"SELECT * FROM (
SELECT RM.YEAR,RM.SEMESTER,'Reg' AS UTYPE, U.UNIVERSITY_KIND AS UKIND,
CASE WHEN U.UNIVERSITY_KIND = 'Public' THEN '公立' ELSE '私立' END  + '大學校院' AS SCHOOL,
SUM(FULL_COUNT+PART_COUNT) AS COUNT
, S8.ACTIVE
FROM SYS_RPT_STUDENT8 S8
JOIN SYS_RPT_MST RM ON S8.RPT_MST_KEY=RM.RPT_MST_KEY
JOIN SYS_B_UNIVERSITY U ON S8.UNIVERSITY_KEY=U.UNIVERSITY_KEY
JOIN SYS_SYSTEM_DET AS SD ON S8.DEP_DET_ID = SD.SYSTEM_DET_KEY
JOIN SYS_HEIP_EDU_SYSTEM AS HES ON SD.SCHOOL_SYSTEM = HES.BASIC_EDU_SYSTEM
WHERE U.UNIVERSITY_TYPE IS NOT NULL AND U.UNIVERSITY_TYPE NOT IN ('Mil','Air') AND U.UNIVERSITY_TYPE IN ('Reg','Rel')
AND RM.ACTIVE = 'Y' AND U.ACTIVE = 'Y'and sd.SCHOOL_SYSTEM not in ('TNB1', 'TNB4')
GROUP BY RM.YEAR,RM.SEMESTER,U.UNIVERSITY_KIND, S8.ACTIVE
UNION
SELECT RM.YEAR,RM.SEMESTER,'Tech' AS UTYPE, U.UNIVERSITY_KIND AS UKIND,
CASE WHEN U.UNIVERSITY_KIND = 'Public' THEN '公立' ELSE '私立' END  + '技專校院' AS SCHOOL,
SUM(FULL_COUNT+PART_COUNT) AS COUNT
, S8.ACTIVE
FROM SYS_RPT_STUDENT8 S8
JOIN SYS_RPT_MST RM ON S8.RPT_MST_KEY=RM.RPT_MST_KEY
JOIN SYS_B_UNIVERSITY U ON S8.UNIVERSITY_KEY=U.UNIVERSITY_KEY
JOIN SYS_SYSTEM_DET AS SD ON S8.DEP_DET_ID = SD.SYSTEM_DET_KEY
JOIN SYS_HEIP_EDU_SYSTEM AS HES ON SD.SCHOOL_SYSTEM = HES.BASIC_EDU_SYSTEM
WHERE U.UNIVERSITY_TYPE IS NOT NULL  AND U.UNIVERSITY_TYPE ='Tech'
AND RM.ACTIVE = 'Y' AND U.ACTIVE = 'Y'and sd.SCHOOL_SYSTEM not in ('TNB1', 'TNB4')
GROUP BY RM.YEAR,RM.SEMESTER,U.UNIVERSITY_KIND, S8.ACTIVE) A
ORDER BY A.YEAR, A.SEMESTER, UTYPE, UKIND DESC";
                CreateData.ShowCheckBox.Add("YEAR");
                //CreateData.ShowCheckBox.Add("SEMESTER");
                CreateData.Unit = "人數";
                CreateData.LineChartTitle = "學生實習人數統計表";
                CreateData.BarChartTitle = "學生實習人數統計表";
                CreateData.PieChartTitle = "學生實習人數統計表";
                CreateData.CombineChartTitle = "學生實習人數統計表";
                CreateData.L2BarChartTitle = "以學位統計";
                CreateData.L2PieChartTitle = "以性別統計";

                Data = CreateData;
            }

            public ChartStudent12_1()
            {
                GetChartStudent12_1();
            }

            private static ChartStudent12_1 _DataSource;

            public static ChartStudent12_1 Parameters
            {
                get
                {
                    if (_DataSource == null)
                    {
                        _DataSource = new ChartStudent12_1();
                    }
                    return _DataSource;
                }
            }
        }

        #endregion 圖12.學生實習人數統計表

        #region 圖13.學生休學人數統計表(至學期底)

        public class ChartStudent13_1
        {
            public DataSourceFormat Data { get; set; }

            public void GetChartStudent13_1()
            {
                DataSourceFormat CreateData = new DataSourceFormat();
                CreateData.ChartEngName = "ChartStudent13_1";
                CreateData.ChartChgName = "學生類 - 圖13.學生休學人數統計表(至學期底)";
                CreateData.ExplainContext.Add("1.本表資料來源：「大學校院校務資料庫」及「技專校院校務基本資料庫」，並以每年3月、10月統計前一學期資料。");
                CreateData.ExplainContext.Add("2.本表公立大學包括臺北市立大學(臺北市立教育大學及臺北市立體育學院自102學年度起合併為臺北市立大學)；私立大學校院包括一般校院及宗教研修學院。另本表不包括國立空中大學及市立高雄市立空中大學。");

                CreateData.ExplainContextForLineChart.Add("1.本表資料來源：「大學校院校務資料庫」及「技專校院校務基本資料庫」，並以每年3月、10月統計前一學期資料。");
                CreateData.ExplainContextForLineChart.Add("2.本表公立大學包括臺北市立大學(臺北市立教育大學及臺北市立體育學院自102學年度起合併為臺北市立大學)；私立大學校院包括一般校院及宗教研修學院。另本表不包括國立空中大學及市立高雄市立空中大學。");
                CreateData.ExplainContextForLineChart.Add("3.X軸代表時間；Y軸代表人數。");
                CreateData.ExplainContextForLineChart.Add("4.數據經四捨五入取小數點第二位。");

                CreateData.ExplainContextForBarChart.Add("1.本表資料來源：「大學校院校務資料庫」及「技專校院校務基本資料庫」，並以每年3月、10月統計前一學期資料。");
                CreateData.ExplainContextForBarChart.Add("2.本表公立大學包括臺北市立大學(臺北市立教育大學及臺北市立體育學院自102學年度起合併為臺北市立大學)；私立大學校院包括一般校院及宗教研修學院。另本表不包括國立空中大學及市立高雄市立空中大學。");
                CreateData.ExplainContextForBarChart.Add("3.X軸代表學校體系；Y軸代表人數。");
                CreateData.ExplainContextForBarChart.Add("4.數據經四捨五入取小數點第二位。");
                CreateData.ExplainContextForBarChart.Add("5.百分比代表該體系佔全體系之百分比。");

                CreateData.ExplainContextForPieChart.Add("1.本表資料來源：「大學校院校務資料庫」及「技專校院校務基本資料庫」，並以每年3月、10月統計前一學期資料。");
                CreateData.ExplainContextForPieChart.Add("2.本表公立大學包括臺北市立大學(臺北市立教育大學及臺北市立體育學院自102學年度起合併為臺北市立大學)；私立大學校院包括一般校院及宗教研修學院。另本表不包括國立空中大學及市立高雄市立空中大學。");
                CreateData.ExplainContextForPieChart.Add("3.數據經四捨五入取小數點第二位。");
                CreateData.ExplainContextForPieChart.Add("4.百分比代表該體系佔全體系之百分比。");

                CreateData.ExplainContextForCombineChart.Add("1.本表資料來源：「大學校院校務資料庫」及「技專校院校務基本資料庫」，並以每年3月、10月統計前一學期資料。");
                CreateData.ExplainContextForCombineChart.Add("2.本表公立大學包括臺北市立大學(臺北市立教育大學及臺北市立體育學院自102學年度起合併為臺北市立大學)；私立大學校院包括一般校院及宗教研修學院。另本表不包括國立空中大學及市立高雄市立空中大學。");
                CreateData.ExplainContextForCombineChart.Add("3.X軸代表時間；Y軸代表人數。");
                CreateData.ExplainContextForCombineChart.Add("4.折線圖中的數據等於，其正下方長條圖數值之總和。");

                CreateData.SqlTable = "SYS_RPT_STUDENT9";
                CreateData.SqlString = @"SELECT
*
FROM (
SELECT RM.YEAR,RM.SEMESTER,'Reg' AS UTYPE, U.UNIVERSITY_KIND AS UKIND,
CASE WHEN U.UNIVERSITY_KIND = 'Public' THEN '公立' ELSE '私立' END  + '大學校院' AS SCHOOL,
SUM(S9.COUNT) AS COUNT
,S9.ACTIVE
FROM SYS_RPT_STUDENT9 S9
INNER JOIN SYS_RPT_MST AS RM ON RM.RPT_MST_KEY = S9.RPT_MST_KEY
INNER JOIN SYS_B_UNIVERSITY U ON S9.UNIVERSITY_KEY=U.UNIVERSITY_KEY
INNER JOIN SYS_SYSTEM_DET AS SD ON S9.DEP_DET_ID = SD.SYSTEM_DET_KEY
JOIN SYS_HEIP_EDU_SYSTEM AS HES ON SD.SCHOOL_SYSTEM = HES.BASIC_EDU_SYSTEM
WHERE U.UNIVERSITY_TYPE IS NOT NULL AND U.UNIVERSITY_TYPE NOT IN ('Mil','Air') AND U.UNIVERSITY_TYPE IN ('Reg','Rel') AND S9.TERM = 'Total'
AND RM.ACTIVE = 'Y' AND U.ACTIVE = 'Y' and sd.SCHOOL_SYSTEM not in ('TNB1', 'TNB4')
GROUP BY RM.YEAR,RM.SEMESTER,U.UNIVERSITY_KIND,S9.ACTIVE
UNION
SELECT RM.YEAR,RM.SEMESTER,'Tech' AS UTYPE, U.UNIVERSITY_KIND AS UKIND,
CASE WHEN U.UNIVERSITY_KIND = 'Public' THEN '公立' ELSE '私立' END  + '技專校院' AS SCHOOL,
SUM(S9.COUNT) AS COUNT
,S9.ACTIVE
FROM SYS_RPT_STUDENT9 S9
INNER JOIN SYS_RPT_MST AS RM ON RM.RPT_MST_KEY = S9.RPT_MST_KEY
INNER JOIN SYS_B_UNIVERSITY U ON S9.UNIVERSITY_KEY=U.UNIVERSITY_KEY
INNER JOIN SYS_SYSTEM_DET AS SD ON S9.DEP_DET_ID = SD.SYSTEM_DET_KEY
JOIN SYS_HEIP_EDU_SYSTEM AS HES ON SD.SCHOOL_SYSTEM = HES.BASIC_EDU_SYSTEM
WHERE U.UNIVERSITY_TYPE IS NOT NULL  AND U.UNIVERSITY_TYPE ='Tech' AND S9.TERM = 'Total'
AND RM.ACTIVE = 'Y' AND U.ACTIVE = 'Y' and sd.SCHOOL_SYSTEM not in ('TNB1', 'TNB4')
GROUP BY RM.YEAR,RM.SEMESTER,U.UNIVERSITY_KIND,S9.ACTIVE
) A
ORDER BY A.YEAR, A.SEMESTER, UKIND DESC, UTYPE";
                CreateData.ShowCheckBox.Add("YEAR");
                CreateData.ShowCheckBox.Add("SEMESTER");
                CreateData.Unit = "人數";
                CreateData.LineChartTitle = "學生休學人數統計表(至學期底)";
                CreateData.BarChartTitle = "學生休學人數統計表(至學期底)";
                CreateData.PieChartTitle = "學生休學人數統計表(至學期底)";
                CreateData.CombineChartTitle = "學生休學人數統計表(至學期底)";
                CreateData.L2BarChartTitle = "以因素統計";
                CreateData.L2PieChartTitle = "以性別統計";

                Data = CreateData;
            }

            public ChartStudent13_1()
            {
                GetChartStudent13_1();
            }

            private static ChartStudent13_1 _DataSource;

            public static ChartStudent13_1 Parameters
            {
                get
                {
                    if (_DataSource == null)
                    {
                        _DataSource = new ChartStudent13_1();
                    }
                    return _DataSource;
                }
            }
        }

        #endregion 圖13.學生休學人數統計表(至學期底)

        #region 圖14.學生退學人數統計表

        public class ChartStudent14_1
        {
            public DataSourceFormat Data { get; set; }

            public void GetChartStudent14_1()
            {
                DataSourceFormat CreateData = new DataSourceFormat();
                CreateData.ChartEngName = "ChartStudent14_1";
                CreateData.ChartChgName = "學生類 - 圖14.學生退學人數統計表";
                CreateData.ExplainContext.Add("1.本表資料來源：「大學校院校務資料庫」及「技專校院校務基本資料庫」，並以每年3月、10月統計前一學期資料。");
                CreateData.ExplainContext.Add("2.本表公立大學包括臺北市立大學(臺北市立教育大學及臺北市立體育學院自102學年度起合併為臺北市立大學)；私立大學校院包括一般校院及宗教研修學院。另本表不包括國立空中大學及市立高雄市立空中大學。");

                CreateData.ExplainContextForLineChart.Add("1.本表資料來源：「大學校院校務資料庫」及「技專校院校務基本資料庫」，並以每年3月、10月統計前一學期資料。");
                CreateData.ExplainContextForLineChart.Add("2.本表公立大學包括臺北市立大學(臺北市立教育大學及臺北市立體育學院自102學年度起合併為臺北市立大學)；私立大學校院包括一般校院及宗教研修學院。另本表不包括國立空中大學及市立高雄市立空中大學。");
                CreateData.ExplainContextForLineChart.Add("3.X軸代表時間；Y軸代表人數。");
                CreateData.ExplainContextForLineChart.Add("4.數據經四捨五入取小數點第二位。");

                CreateData.ExplainContextForBarChart.Add("1.本表資料來源：「大學校院校務資料庫」及「技專校院校務基本資料庫」，並以每年3月、10月統計前一學期資料。");
                CreateData.ExplainContextForBarChart.Add("2.本表公立大學包括臺北市立大學(臺北市立教育大學及臺北市立體育學院自102學年度起合併為臺北市立大學)；私立大學校院包括一般校院及宗教研修學院。另本表不包括國立空中大學及市立高雄市立空中大學。");
                CreateData.ExplainContextForBarChart.Add("3.X軸代表學校體系；Y軸代表人數。");
                CreateData.ExplainContextForBarChart.Add("4.數據經四捨五入取小數點第二位。");
                CreateData.ExplainContextForBarChart.Add("5.百分比代表該體系佔全體系之百分比。");

                CreateData.ExplainContextForPieChart.Add("1.本表資料來源：「大學校院校務資料庫」及「技專校院校務基本資料庫」，並以每年3月、10月統計前一學期資料。");
                CreateData.ExplainContextForPieChart.Add("2.本表公立大學包括臺北市立大學(臺北市立教育大學及臺北市立體育學院自102學年度起合併為臺北市立大學)；私立大學校院包括一般校院及宗教研修學院。另本表不包括國立空中大學及市立高雄市立空中大學。");
                CreateData.ExplainContextForPieChart.Add("3.數據經四捨五入取小數點第二位。");
                CreateData.ExplainContextForPieChart.Add("4.百分比代表該體系佔全體系之百分比。");

                CreateData.ExplainContextForCombineChart.Add("1.本表資料來源：「大學校院校務資料庫」及「技專校院校務基本資料庫」，並以每年3月、10月統計前一學期資料。");
                CreateData.ExplainContextForCombineChart.Add("2.本表公立大學包括臺北市立大學(臺北市立教育大學及臺北市立體育學院自102學年度起合併為臺北市立大學)；私立大學校院包括一般校院及宗教研修學院。另本表不包括國立空中大學及市立高雄市立空中大學。");
                CreateData.ExplainContextForCombineChart.Add("3.X軸代表時間；Y軸代表人數。");
                CreateData.ExplainContextForCombineChart.Add("4.折線圖中的數據等於，其正下方長條圖數值之總和。");

                CreateData.SqlTable = "SYS_RPT_STUDENT10";
                CreateData.SqlString = @"SELECT
*
FROM (
SELECT RM.YEAR,RM.SEMESTER,'Reg' AS UTYPE, U.UNIVERSITY_KIND AS UKIND,
CASE WHEN U.UNIVERSITY_KIND = 'Public' THEN '公立' ELSE '私立' END  + '大學校院' AS SCHOOL,
SUM(S10.COUNT) AS COUNT
, S10.ACTIVE
FROM SYS_RPT_STUDENT10 S10
INNER JOIN SYS_RPT_MST AS RM ON RM.RPT_MST_KEY = S10.RPT_MST_KEY
INNER JOIN SYS_B_UNIVERSITY U ON S10.UNIVERSITY_KEY=U.UNIVERSITY_KEY
INNER JOIN SYS_SYSTEM_DET AS SD ON S10.DEP_DET_ID = SD.SYSTEM_DET_KEY
JOIN SYS_HEIP_EDU_SYSTEM AS HES ON SD.SCHOOL_SYSTEM = HES.BASIC_EDU_SYSTEM
WHERE U.UNIVERSITY_TYPE IS NOT NULL AND U.UNIVERSITY_TYPE NOT IN ('Mil','Air') AND U.UNIVERSITY_TYPE IN ('Reg','Rel')
AND RM.ACTIVE = 'Y' AND U.ACTIVE = 'Y' and sd.SCHOOL_SYSTEM not in ('TNB1', 'TNB4')
GROUP BY RM.YEAR,RM.SEMESTER,U.UNIVERSITY_KIND, S10.ACTIVE
UNION
SELECT RM.YEAR,RM.SEMESTER,'Tech' AS UTYPE, U.UNIVERSITY_KIND AS UKIND,
CASE WHEN U.UNIVERSITY_KIND = 'Public' THEN '公立' ELSE '私立' END  + '技專校院' AS SCHOOL,
SUM(S10.COUNT) AS COUNT
, S10.ACTIVE
FROM SYS_RPT_STUDENT10 S10
INNER JOIN SYS_RPT_MST AS RM ON RM.RPT_MST_KEY = S10.RPT_MST_KEY
INNER JOIN SYS_B_UNIVERSITY U ON S10.UNIVERSITY_KEY=U.UNIVERSITY_KEY
INNER JOIN SYS_SYSTEM_DET AS SD ON S10.DEP_DET_ID = SD.SYSTEM_DET_KEY
JOIN SYS_HEIP_EDU_SYSTEM AS HES ON SD.SCHOOL_SYSTEM = HES.BASIC_EDU_SYSTEM
WHERE U.UNIVERSITY_TYPE IS NOT NULL  AND U.UNIVERSITY_TYPE ='Tech'
AND RM.ACTIVE = 'Y' AND U.ACTIVE = 'Y' and sd.SCHOOL_SYSTEM not in ('TNB1', 'TNB4')
GROUP BY RM.YEAR,RM.SEMESTER,U.UNIVERSITY_KIND, S10.ACTIVE
) A
ORDER BY A.YEAR, A.SEMESTER, UKIND DESC, UTYPE";
                CreateData.ShowCheckBox.Add("YEAR");
                CreateData.ShowCheckBox.Add("SEMESTER");
                CreateData.Unit = "人數";
                CreateData.LineChartTitle = "學生退學人數統計表";
                CreateData.BarChartTitle = "學生退學人數統計表";
                CreateData.PieChartTitle = "學生退學人數統計表";
                CreateData.CombineChartTitle = "學生退學人數統計表";
                CreateData.L2BarChartTitle = "以因素統計";
                CreateData.L2PieChartTitle = "以性別統計";

                Data = CreateData;
            }

            public ChartStudent14_1()
            {
                GetChartStudent14_1();
            }

            private static ChartStudent14_1 _DataSource;

            public static ChartStudent14_1 Parameters
            {
                get
                {
                    if (_DataSource == null)
                    {
                        _DataSource = new ChartStudent14_1();
                    }
                    return _DataSource;
                }
            }
        }

        #endregion 圖14.學生退學人數統計表

        #region 圖15.學生通過證照情形統計表(體系)

        public class ChartStudent15_1
        {
            public DataSourceFormat Data { get; set; }

            public void GetChartStudent15_1()
            {
                DataSourceFormat CreateData = new DataSourceFormat();
                CreateData.ChartEngName = "ChartStudent15_1";
                CreateData.ChartChgName = "學生類 - 圖15.學生通過證照情形統計表(體系)";
                CreateData.ExplainContext.Add("1.本表資料來源：「大學校院校務資料庫」及「技專校院校務基本資料庫」，並以每年10月統計前一學年度資料。");
                CreateData.ExplainContext.Add("2.本表公立大學包括臺北市立大學(臺北市立教育大學及臺北市立體育學院自102學年度起合併為臺北市立大學)；私立大學校院包括一般校院及宗教研修學院。另本表不包括國立空中大學及市立高雄市立空中大學。");

                CreateData.ExplainContextForLineChart.Add("1.本表資料來源：「大學校院校務資料庫」及「技專校院校務基本資料庫」，並以每年10月統計前一學年度資料。");
                CreateData.ExplainContextForLineChart.Add("2.本表公立大學包括臺北市立大學(臺北市立教育大學及臺北市立體育學院自102學年度起合併為臺北市立大學)；私立大學校院包括一般校院及宗教研修學院。另本表不包括國立空中大學及市立高雄市立空中大學。");
                CreateData.ExplainContextForLineChart.Add("3.X軸代表時間；Y軸代表人數。");
                CreateData.ExplainContextForLineChart.Add("4.數據經四捨五入取小數點第二位。");

                CreateData.ExplainContextForBarChart.Add("1.本表資料來源：「大學校院校務資料庫」及「技專校院校務基本資料庫」，並以每年10月統計前一學年度資料。");
                CreateData.ExplainContextForBarChart.Add("2.本表公立大學包括臺北市立大學(臺北市立教育大學及臺北市立體育學院自102學年度起合併為臺北市立大學)；私立大學校院包括一般校院及宗教研修學院。另本表不包括國立空中大學及市立高雄市立空中大學。");
                CreateData.ExplainContextForBarChart.Add("3.X軸代表學校體系；Y軸代表人數。");
                CreateData.ExplainContextForBarChart.Add("4.數據經四捨五入取小數點第二位。");
                CreateData.ExplainContextForBarChart.Add("5.百分比代表該體系佔全體系之百分比。");

                CreateData.ExplainContextForPieChart.Add("1.本表資料來源：「大學校院校務資料庫」及「技專校院校務基本資料庫」，並以每年10月統計前一學年度資料。");
                CreateData.ExplainContextForPieChart.Add("2.本表公立大學包括臺北市立大學(臺北市立教育大學及臺北市立體育學院自102學年度起合併為臺北市立大學)；私立大學校院包括一般校院及宗教研修學院。另本表不包括國立空中大學及市立高雄市立空中大學。");
                CreateData.ExplainContextForPieChart.Add("3.數據經四捨五入取小數點第二位。");
                CreateData.ExplainContextForPieChart.Add("4.百分比代表該體系佔全體系之百分比。");

                CreateData.ExplainContextForCombineChart.Add("1.本表資料來源：「大學校院校務資料庫」及「技專校院校務基本資料庫」，並以每年10月統計前一學年度資料。");
                CreateData.ExplainContextForCombineChart.Add("2.本表公立大學包括臺北市立大學(臺北市立教育大學及臺北市立體育學院自102學年度起合併為臺北市立大學)；私立大學校院包括一般校院及宗教研修學院。另本表不包括國立空中大學及市立高雄市立空中大學。");
                CreateData.ExplainContextForCombineChart.Add("3.X軸代表時間；Y軸代表人數。");
                CreateData.ExplainContextForCombineChart.Add("4.折線圖中的數據等於，其正下方長條圖數值之總和。");

                CreateData.SqlTable = "SYS_RPT_STUDENT13";
                CreateData.SqlString = @"SELECT * FROM (
SELECT RM.YEAR,RM.SEMESTER,U.UNIVERSITY_KIND AS UKIND,'Reg' AS UTYPE
,CASE WHEN U.UNIVERSITY_KIND = 'Public' THEN '公立' ELSE '私立' END  + '大學校院' AS SCHOOL
,SUM(COUNT) AS COUNT
, S13.ACTIVE
FROM SYS_RPT_STUDENT13 S13
INNER JOIN SYS_RPT_MST RM ON S13.RPT_MST_KEY=RM.RPT_MST_KEY
INNER JOIN SYS_B_UNIVERSITY U ON S13.UNIVERSITY_KEY=U.UNIVERSITY_KEY
INNER JOIN SYS_SYSTEM_DET AS SD ON S13.DEP_DET_ID = SD.SYSTEM_DET_KEY
JOIN SYS_HEIP_EDU_SYSTEM AS HES ON SD.SCHOOL_SYSTEM = HES.BASIC_EDU_SYSTEM
WHERE U.UNIVERSITY_TYPE IS NOT NULL AND U.UNIVERSITY_TYPE NOT IN ('Mil','Air') AND U.UNIVERSITY_TYPE IN ('Reg','Rel')
AND RM.ACTIVE = 'Y' AND U.ACTIVE = 'Y' and sd.SCHOOL_SYSTEM not in ('TNB1', 'TNB4') and S13.EXAM_TYPE in ('Taiwan','China','Other')
GROUP BY RM.YEAR,RM.SEMESTER,U.UNIVERSITY_KIND, S13.ACTIVE
UNION
SELECT RM.YEAR,RM.SEMESTER,U.UNIVERSITY_KIND AS UKIND,'Tech' AS UTYPE
,CASE WHEN U.UNIVERSITY_KIND = 'Public' THEN '公立' ELSE '私立' END  + '技專校院' AS SCHOOL,
SUM(COUNT) AS COUNT
, S13.ACTIVE
FROM SYS_RPT_STUDENT13 S13
INNER JOIN SYS_RPT_MST RM ON S13.RPT_MST_KEY=RM.RPT_MST_KEY
INNER JOIN SYS_B_UNIVERSITY U ON S13.UNIVERSITY_KEY=U.UNIVERSITY_KEY
INNER JOIN SYS_SYSTEM_DET AS SD ON S13.DEP_DET_ID = SD.SYSTEM_DET_KEY
JOIN SYS_HEIP_EDU_SYSTEM AS HES ON SD.SCHOOL_SYSTEM = HES.BASIC_EDU_SYSTEM
WHERE U.UNIVERSITY_TYPE IS NOT NULL  AND U.UNIVERSITY_TYPE ='Tech'
AND RM.ACTIVE = 'Y' AND U.ACTIVE = 'Y' and sd.SCHOOL_SYSTEM not in ('TNB1', 'TNB4') and S13.EXAM_TYPE in ('Taiwan','China','Other')
GROUP BY RM.YEAR,RM.SEMESTER,U.UNIVERSITY_KIND, S13.ACTIVE) A
ORDER BY A.YEAR,A.SEMESTER, UKIND DESC, UTYPE";
                CreateData.ShowCheckBox.Add("YEAR");
                CreateData.Unit = "人數";
                CreateData.LineChartTitle = "學生通過證照情形統計表(體系)";
                CreateData.BarChartTitle = "學生通過證照情形統計表(體系)";
                CreateData.PieChartTitle = "學生通過證照情形統計表(體系)";
                CreateData.CombineChartTitle = "學生通過證照情形統計表(體系)";
                CreateData.L2BarChartTitle = "以學位統計";
                CreateData.L2PieChartTitle = "以在學情形統計";

                Data = CreateData;
            }

            public ChartStudent15_1()
            {
                GetChartStudent15_1();
            }

            private static ChartStudent15_1 _DataSource;

            public static ChartStudent15_1 Parameters
            {
                get
                {
                    if (_DataSource == null)
                    {
                        _DataSource = new ChartStudent15_1();
                    }
                    return _DataSource;
                }
            }
        }

        #endregion 圖15.學生通過證照情形統計表(體系)

        #region 圖16.學生考取證照統計表(證照類別)

        public class ChartStudent16_1
        {
            public DataSourceFormat Data { get; set; }

            public void GetChartStudent16_1()
            {
                DataSourceFormat CreateData = new DataSourceFormat();
                CreateData.ChartEngName = "ChartStudent16_1";
                CreateData.ChartChgName = "學生類 - 圖16.學生考取證照統計表(證照類別)";
                CreateData.ExplainContext.Add("1.本表資料來源：「大學校院校務資料庫」及「技專校院校務基本資料庫」，並以每年10月統計前一學年度資料。");
                CreateData.ExplainContext.Add("2.本表公立大學包括臺北市立大學(臺北市立教育大學及臺北市立體育學院自102學年度起合併為臺北市立大學)；私立大學校院包括一般校院及宗教研修學院。另本表不包括國立空中大學及市立高雄市立空中大學。");

                CreateData.ExplainContextForLineChart.Add("1.本表資料來源：「大學校院校務資料庫」及「技專校院校務基本資料庫」，並以每年10月統計前一學年度資料。");
                CreateData.ExplainContextForLineChart.Add("2.本表公立大學包括臺北市立大學(臺北市立教育大學及臺北市立體育學院自102學年度起合併為臺北市立大學)；私立大學校院包括一般校院及宗教研修學院。另本表不包括國立空中大學及市立高雄市立空中大學。");
                CreateData.ExplainContextForLineChart.Add("3.X軸代表時間；Y軸代表人數。");
                CreateData.ExplainContextForLineChart.Add("4.數據經四捨五入取小數點第二位。");

                CreateData.ExplainContextForBarChart.Add("1.本表資料來源：「大學校院校務資料庫」及「技專校院校務基本資料庫」，並以每年10月統計前一學年度資料。");
                CreateData.ExplainContextForBarChart.Add("2.本表公立大學包括臺北市立大學(臺北市立教育大學及臺北市立體育學院自102學年度起合併為臺北市立大學)；私立大學校院包括一般校院及宗教研修學院。另本表不包括國立空中大學及市立高雄市立空中大學。");
                CreateData.ExplainContextForBarChart.Add("3.X軸代表證照類別；Y軸代表人次。");
                CreateData.ExplainContextForBarChart.Add("4.數據經四捨五入取小數點第二位。");
                CreateData.ExplainContextForBarChart.Add("5.百分比代表該體系佔全體系之百分比。");

                CreateData.ExplainContextForPieChart.Add("1.本表資料來源：「大學校院校務資料庫」及「技專校院校務基本資料庫」，並以每年10月統計前一學年度資料。");
                CreateData.ExplainContextForPieChart.Add("2.本表公立大學包括臺北市立大學(臺北市立教育大學及臺北市立體育學院自102學年度起合併為臺北市立大學)；私立大學校院包括一般校院及宗教研修學院。另本表不包括國立空中大學及市立高雄市立空中大學。");
                CreateData.ExplainContextForPieChart.Add("3.數據經四捨五入取小數點第二位。");
                CreateData.ExplainContextForPieChart.Add("4.百分比代表該證照佔全證照之百分比。");

                CreateData.ExplainContextForCombineChart.Add("1.本表資料來源：「大學校院校務資料庫」及「技專校院校務基本資料庫」，並以每年10月統計前一學年度資料。");
                CreateData.ExplainContextForCombineChart.Add("2.本表公立大學包括臺北市立大學(臺北市立教育大學及臺北市立體育學院自102學年度起合併為臺北市立大學)；私立大學校院包括一般校院及宗教研修學院。另本表不包括國立空中大學及市立高雄市立空中大學。");
                CreateData.ExplainContextForCombineChart.Add("3.X軸代表證照類別；Y軸代表人次。");
                CreateData.ExplainContextForCombineChart.Add("4.折線圖中的數據等於，其正下方長條圖數值之總和。");

                CreateData.SqlTable = "SYS_RPT_STUDENT13";
                CreateData.SqlString = @"SELECT * FROM (
SELECT YEAR,SEMESTER,
D_1_COUNT AS SCHOOL,
SUM(D_10_COUNT) AS COUNT,
CASE EXAM_TYPE WHEN 'Public' THEN '1' WHEN 'Other' THEN '4' WHEN 'English' THEN '2' WHEN 'NonEnglish' THEN '3' END AS SORTING_CODE
,E3.ACTIVE
FROM EXAM_ForChart3_2 E3
WHERE UTYPE IS NOT NULL AND UTYPE NOT IN ('Mil','Air') AND UTYPE IN ('Reg','Rel','Tech')
GROUP BY YEAR,SEMESTER,D_1_COUNT,EXAM_TYPE,E3.ACTIVE
) A
ORDER BY A.YEAR,A.SEMESTER, SORTING_CODE";
                CreateData.ShowCheckBox.Add("YEAR");
                CreateData.Unit = "人次";
                CreateData.LineChartTitle = "學生考取證照統計表(證照類別)";
                CreateData.BarChartTitle = "學生考取證照統計表(證照類別)";
                CreateData.PieChartTitle = "學生考取證照統計表(證照類別)";
                CreateData.CombineChartTitle = "學生考取證照統計表(證照類別)";
                CreateData.L2BarChartTitle = "以體系統計";
                CreateData.L2PieChartTitle = "以在學情形統計";

                Data = CreateData;
            }

            public ChartStudent16_1()
            {
                GetChartStudent16_1();
            }

            private static ChartStudent16_1 _DataSource;

            public static ChartStudent16_1 Parameters
            {
                get
                {
                    if (_DataSource == null)
                    {
                        _DataSource = new ChartStudent16_1();
                    }
                    return _DataSource;
                }
            }
        }

        #endregion 圖16.學生考取證照統計表(證照類別)

        #region 圖17.學生考取公職證照統計表

        public class ChartStudent17_1
        {
            public DataSourceFormat Data { get; set; }

            public void GetChartStudent17_1()
            {
                DataSourceFormat CreateData = new DataSourceFormat();
                CreateData.ChartEngName = "ChartStudent17_1";
                CreateData.ChartChgName = "學生類 - 圖17.學生考取公職證照統計表";
                CreateData.ExplainContext.Add("1.本表資料來源：「大學校院校務資料庫」及「技專校院校務基本資料庫」，並以每年10月統計前一學年度資料。");
                CreateData.ExplainContext.Add("2.本表公立大學包括臺北市立大學(臺北市立教育大學及臺北市立體育學院自102學年度起合併為臺北市立大學)；私立大學校院包括一般校院及宗教研修學院。另本表不包括國立空中大學及市立高雄市立空中大學。");

                CreateData.ExplainContextForLineChart.Add("1.本表資料來源：「大學校院校務資料庫」及「技專校院校務基本資料庫」，並以每年10月統計前一學年度資料。");
                CreateData.ExplainContextForLineChart.Add("2.本表公立大學包括臺北市立大學(臺北市立教育大學及臺北市立體育學院自102學年度起合併為臺北市立大學)；私立大學校院包括一般校院及宗教研修學院。另本表不包括國立空中大學及市立高雄市立空中大學。");
                CreateData.ExplainContextForLineChart.Add("3.X軸代表時間；Y軸代表人次。");
                CreateData.ExplainContextForLineChart.Add("4.數據經四捨五入取小數點第二位。");

                CreateData.ExplainContextForBarChart.Add("1.本表資料來源：「大學校院校務資料庫」及「技專校院校務基本資料庫」，並以每年10月統計前一學年度資料。");
                CreateData.ExplainContextForBarChart.Add("2.本表公立大學包括臺北市立大學(臺北市立教育大學及臺北市立體育學院自102學年度起合併為臺北市立大學)；私立大學校院包括一般校院及宗教研修學院。另本表不包括國立空中大學及市立高雄市立空中大學。");
                CreateData.ExplainContextForBarChart.Add("3.X軸代表學校體系；Y軸代表人次。");
                CreateData.ExplainContextForBarChart.Add("4.數據經四捨五入取小數點第二位。");
                CreateData.ExplainContextForBarChart.Add("5.百分比代表該體系佔全體系之百分比。");

                CreateData.ExplainContextForPieChart.Add("1.本表資料來源：「大學校院校務資料庫」及「技專校院校務基本資料庫」，並以每年10月統計前一學年度資料。");
                CreateData.ExplainContextForPieChart.Add("2.本表公立大學包括臺北市立大學(臺北市立教育大學及臺北市立體育學院自102學年度起合併為臺北市立大學)；私立大學校院包括一般校院及宗教研修學院。另本表不包括國立空中大學及市立高雄市立空中大學。");
                CreateData.ExplainContextForPieChart.Add("3.數據經四捨五入取小數點第二位。");
                CreateData.ExplainContextForPieChart.Add("4.百分比代表該體系佔全體系之百分比。");

                CreateData.ExplainContextForCombineChart.Add("1.本表資料來源：「大學校院校務資料庫」及「技專校院校務基本資料庫」，並以每年10月統計前一學年度資料。");
                CreateData.ExplainContextForCombineChart.Add("2.本表公立大學包括臺北市立大學(臺北市立教育大學及臺北市立體育學院自102學年度起合併為臺北市立大學)；私立大學校院包括一般校院及宗教研修學院。另本表不包括國立空中大學及市立高雄市立空中大學。");
                CreateData.ExplainContextForCombineChart.Add("3.X軸代表學校體系；Y軸代表人次。");
                CreateData.ExplainContextForCombineChart.Add("4.折線圖中的數據等於，其正下方長條圖數值之總和。");

                CreateData.SqlTable = "SYS_RPT_STUDENT13";
                CreateData.SqlString = @"SELECT * FROM (
SELECT RM.YEAR,RM.SEMESTER,U.UNIVERSITY_KIND AS UKIND,'Reg' AS UTYPE,
CASE WHEN U.UNIVERSITY_KIND = 'Public' THEN '公立' ELSE '私立' END  + '大學校院' AS SCHOOL,
SUM(COUNT) AS COUNT
, S13.ACTIVE
FROM SYS_RPT_STUDENT13 S13
INNER JOIN SYS_RPT_MST RM ON S13.RPT_MST_KEY=RM.RPT_MST_KEY
INNER JOIN SYS_B_UNIVERSITY U ON S13.UNIVERSITY_KEY=U.UNIVERSITY_KEY
INNER JOIN SYS_SYSTEM_DET AS SD ON S13.DEP_DET_ID = SD.SYSTEM_DET_KEY
JOIN SYS_HEIP_EDU_SYSTEM AS HES ON SD.SCHOOL_SYSTEM = HES.BASIC_EDU_SYSTEM
WHERE U.UNIVERSITY_TYPE IS NOT NULL AND U.UNIVERSITY_TYPE NOT IN ('Mil','Air') AND U.UNIVERSITY_TYPE IN ('Reg','Rel') AND S13.EXAM_TYPE = 'Public'
AND RM.ACTIVE = 'Y' AND U.ACTIVE = 'Y' and sd.SCHOOL_SYSTEM not in ('TNB1', 'TNB4')
GROUP BY RM.YEAR,RM.SEMESTER,U.UNIVERSITY_KIND, S13.ACTIVE
UNION
SELECT RM.YEAR,RM.SEMESTER,U.UNIVERSITY_KIND AS UKIND,'Tech' AS UTYPE,
CASE WHEN U.UNIVERSITY_KIND = 'Public' THEN '公立' ELSE '私立' END  + '技專校院' AS SCHOOL,
SUM(COUNT) AS COUNT
, S13.ACTIVE
FROM SYS_RPT_STUDENT13 S13
INNER JOIN SYS_RPT_MST RM ON S13.RPT_MST_KEY=RM.RPT_MST_KEY
INNER JOIN SYS_B_UNIVERSITY U ON S13.UNIVERSITY_KEY=U.UNIVERSITY_KEY
INNER JOIN SYS_SYSTEM_DET AS SD ON S13.DEP_DET_ID = SD.SYSTEM_DET_KEY
JOIN SYS_HEIP_EDU_SYSTEM AS HES ON SD.SCHOOL_SYSTEM = HES.BASIC_EDU_SYSTEM
WHERE U.UNIVERSITY_TYPE IS NOT NULL  AND U.UNIVERSITY_TYPE ='Tech' AND S13.EXAM_TYPE = 'Public'
AND RM.ACTIVE = 'Y' AND U.ACTIVE = 'Y' and sd.SCHOOL_SYSTEM not in ('TNB1', 'TNB4')
GROUP BY RM.YEAR,RM.SEMESTER,U.UNIVERSITY_KIND, S13.ACTIVE) A
ORDER BY A.YEAR,A.SEMESTER, UKIND DESC, UTYPE";
                CreateData.ShowCheckBox.Add("YEAR");
                CreateData.Unit = "人次";
                CreateData.LineChartTitle = "學生考取公職證照統計表";
                CreateData.BarChartTitle = "學生考取公職證照統計表";
                CreateData.PieChartTitle = "學生考取公職證照統計表";
                CreateData.CombineChartTitle = "學生考取公職證照統計表";
                CreateData.L2BarChartTitle = "以學位統計";
                CreateData.L2PieChartTitle = "以在學情形統計";

                Data = CreateData;
            }

            public ChartStudent17_1()
            {
                GetChartStudent17_1();
            }

            private static ChartStudent17_1 _DataSource;

            public static ChartStudent17_1 Parameters
            {
                get
                {
                    if (_DataSource == null)
                    {
                        _DataSource = new ChartStudent17_1();
                    }
                    return _DataSource;
                }
            }
        }

        #endregion 圖17.學生考取公職證照統計表

        #region 圖18.學生考取其他證照統計表

        public class ChartStudent18_1
        {
            public DataSourceFormat Data { get; set; }

            public void GetChartStudent18_1()
            {
                DataSourceFormat CreateData = new DataSourceFormat();
                CreateData.ChartEngName = "ChartStudent18_1";
                CreateData.ChartChgName = "學生類 - 圖18.學生考取其他證照統計表";
                CreateData.ExplainContext.Add("1.本表資料來源：「大學校院校務資料庫」及「技專校院校務基本資料庫」，並以每年10月統計前一學年度資料。");
                CreateData.ExplainContext.Add("2.本表公立大學包括臺北市立大學(臺北市立教育大學及臺北市立體育學院自102學年度起合併為臺北市立大學)；私立大學校院包括一般校院及宗教研修學院。另本表不包括國立空中大學及市立高雄市立空中大學。");

                CreateData.ExplainContextForLineChart.Add("1.本表資料來源：「大學校院校務資料庫」及「技專校院校務基本資料庫」，並以每年10月統計前一學年度資料。");
                CreateData.ExplainContextForLineChart.Add("2.本表公立大學包括臺北市立大學(臺北市立教育大學及臺北市立體育學院自102學年度起合併為臺北市立大學)；私立大學校院包括一般校院及宗教研修學院。另本表不包括國立空中大學及市立高雄市立空中大學。");
                CreateData.ExplainContextForLineChart.Add("3.X軸代表時間；Y軸代表人次。");
                CreateData.ExplainContextForLineChart.Add("4.數據經四捨五入取小數點第二位。");

                CreateData.ExplainContextForBarChart.Add("1.本表資料來源：「大學校院校務資料庫」及「技專校院校務基本資料庫」，並以每年10月統計前一學年度資料。");
                CreateData.ExplainContextForBarChart.Add("2.本表公立大學包括臺北市立大學(臺北市立教育大學及臺北市立體育學院自102學年度起合併為臺北市立大學)；私立大學校院包括一般校院及宗教研修學院。另本表不包括國立空中大學及市立高雄市立空中大學。");
                CreateData.ExplainContextForBarChart.Add("3.X軸代表學校體系；Y軸代表人次。");
                CreateData.ExplainContextForBarChart.Add("4.數據經四捨五入取小數點第二位。");
                CreateData.ExplainContextForBarChart.Add("5.百分比代表該體系佔全體系之百分比。");

                CreateData.ExplainContextForPieChart.Add("1.本表資料來源：「大學校院校務資料庫」及「技專校院校務基本資料庫」，並以每年10月統計前一學年度資料。");
                CreateData.ExplainContextForPieChart.Add("2.本表公立大學包括臺北市立大學(臺北市立教育大學及臺北市立體育學院自102學年度起合併為臺北市立大學)；私立大學校院包括一般校院及宗教研修學院。另本表不包括國立空中大學及市立高雄市立空中大學。");
                CreateData.ExplainContextForPieChart.Add("3.數據經四捨五入取小數點第二位。");
                CreateData.ExplainContextForPieChart.Add("4.百分比代表該體系佔全體系之百分比。");

                CreateData.ExplainContextForCombineChart.Add("1.本表資料來源：「大學校院校務資料庫」及「技專校院校務基本資料庫」，並以每年10月統計前一學年度資料。");
                CreateData.ExplainContextForCombineChart.Add("2.本表公立大學包括臺北市立大學(臺北市立教育大學及臺北市立體育學院自102學年度起合併為臺北市立大學)；私立大學校院包括一般校院及宗教研修學院。另本表不包括國立空中大學及市立高雄市立空中大學。");
                CreateData.ExplainContextForCombineChart.Add("3.X軸代表學校體系；Y軸代表人次。");
                CreateData.ExplainContextForCombineChart.Add("4.折線圖中的數據等於，其正下方長條圖數值之總和。");

                CreateData.SqlTable = "SYS_RPT_STUDENT13";
                CreateData.SqlString = @"SELECT * FROM (
SELECT RM.YEAR,RM.SEMESTER,U.UNIVERSITY_KIND AS UKIND,'Reg' AS UTYPE,
CASE WHEN U.UNIVERSITY_KIND = 'Public' THEN '公立' ELSE '私立' END  + '大學校院' AS SCHOOL,
SUM(COUNT) AS COUNT
, S13.ACTIVE
FROM SYS_RPT_STUDENT13 S13
INNER JOIN SYS_RPT_MST RM ON S13.RPT_MST_KEY=RM.RPT_MST_KEY
INNER JOIN SYS_B_UNIVERSITY U ON S13.UNIVERSITY_KEY=U.UNIVERSITY_KEY
INNER JOIN SYS_SYSTEM_DET AS SD ON S13.DEP_DET_ID = SD.SYSTEM_DET_KEY
JOIN SYS_HEIP_EDU_SYSTEM AS HES ON SD.SCHOOL_SYSTEM = HES.BASIC_EDU_SYSTEM
WHERE U.UNIVERSITY_TYPE IS NOT NULL AND U.UNIVERSITY_TYPE NOT IN ('Mil','Air') AND U.UNIVERSITY_TYPE IN ('Reg','Rel') AND S13.EXAM_TYPE IN ('Taiwan','China','Other')
AND RM.ACTIVE = 'Y' AND U.ACTIVE = 'Y' and sd.SCHOOL_SYSTEM not in ('TNB1', 'TNB4')
GROUP BY RM.YEAR,RM.SEMESTER,U.UNIVERSITY_KIND, S13.ACTIVE
UNION
SELECT RM.YEAR,RM.SEMESTER,U.UNIVERSITY_KIND AS UKIND,'Tech' AS UTYPE,
CASE WHEN U.UNIVERSITY_KIND = 'Public' THEN '公立' ELSE '私立' END  + '技專校院' AS SCHOOL,
SUM(COUNT) AS COUNT
, S13.ACTIVE
FROM SYS_RPT_STUDENT13 S13
INNER JOIN SYS_RPT_MST RM ON S13.RPT_MST_KEY=RM.RPT_MST_KEY
INNER JOIN SYS_B_UNIVERSITY U ON S13.UNIVERSITY_KEY=U.UNIVERSITY_KEY
INNER JOIN SYS_SYSTEM_DET AS SD ON S13.DEP_DET_ID = SD.SYSTEM_DET_KEY
JOIN SYS_HEIP_EDU_SYSTEM AS HES ON SD.SCHOOL_SYSTEM = HES.BASIC_EDU_SYSTEM
WHERE U.UNIVERSITY_TYPE IS NOT NULL  AND U.UNIVERSITY_TYPE ='Tech' AND S13.EXAM_TYPE IN ('Taiwan','China','Other')
AND RM.ACTIVE = 'Y' AND U.ACTIVE = 'Y' and sd.SCHOOL_SYSTEM not in ('TNB1', 'TNB4')
GROUP BY RM.YEAR,RM.SEMESTER,U.UNIVERSITY_KIND, S13.ACTIVE) A
ORDER BY A.YEAR,A.SEMESTER, UKIND DESC, UTYPE";
                CreateData.ShowCheckBox.Add("YEAR");
                CreateData.Unit = "人次";
                CreateData.LineChartTitle = "學生考取其他證照統計表";
                CreateData.BarChartTitle = "學生考取其他證照統計表";
                CreateData.PieChartTitle = "學生考取其他證照統計表";
                CreateData.CombineChartTitle = "學生考取其他證照統計表";
                CreateData.L2BarChartTitle = "以學位統計";
                CreateData.L2PieChartTitle = "以在學情形統計";

                Data = CreateData;
            }

            public ChartStudent18_1()
            {
                GetChartStudent18_1();
            }

            private static ChartStudent18_1 _DataSource;

            public static ChartStudent18_1 Parameters
            {
                get
                {
                    if (_DataSource == null)
                    {
                        _DataSource = new ChartStudent18_1();
                    }
                    return _DataSource;
                }
            }
        }

        #endregion 圖18.學生考取其他證照統計表

        #region 圖19.學生考取英語類證照統計表

        public class ChartStudent19_1
        {
            public DataSourceFormat Data { get; set; }

            public void GetChartStudent19_1()
            {
                DataSourceFormat CreateData = new DataSourceFormat();
                CreateData.ChartEngName = "ChartStudent19_1";
                CreateData.ChartChgName = "學生類 - 圖19.學生考取英語類證照統計表";
                CreateData.ExplainContext.Add("1.本表資料來源：「大學校院校務資料庫」及「技專校院校務基本資料庫」，並以每年10月統計前一學年度資料。");
                CreateData.ExplainContext.Add("2.本表公立大學包括臺北市立大學(臺北市立教育大學及臺北市立體育學院自102學年度起合併為臺北市立大學)；私立大學校院包括一般校院及宗教研修學院。另本表不包括國立空中大學及市立高雄市立空中大學。");

                CreateData.ExplainContextForLineChart.Add("1.本表資料來源：「大學校院校務資料庫」及「技專校院校務基本資料庫」，並以每年10月統計前一學年度資料。");
                CreateData.ExplainContextForLineChart.Add("2.本表公立大學包括臺北市立大學(臺北市立教育大學及臺北市立體育學院自102學年度起合併為臺北市立大學)；私立大學校院包括一般校院及宗教研修學院。另本表不包括國立空中大學及市立高雄市立空中大學。");
                CreateData.ExplainContextForLineChart.Add("3.X軸代表時間；Y軸代表人次。");
                CreateData.ExplainContextForLineChart.Add("4.數據經四捨五入取小數點第二位。");

                CreateData.ExplainContextForBarChart.Add("1.本表資料來源：「大學校院校務資料庫」及「技專校院校務基本資料庫」，並以每年10月統計前一學年度資料。");
                CreateData.ExplainContextForBarChart.Add("2.本表公立大學包括臺北市立大學(臺北市立教育大學及臺北市立體育學院自102學年度起合併為臺北市立大學)；私立大學校院包括一般校院及宗教研修學院。另本表不包括國立空中大學及市立高雄市立空中大學。");
                CreateData.ExplainContextForBarChart.Add("3.X軸代表學校體系；Y軸代表人次。");
                CreateData.ExplainContextForBarChart.Add("4.數據經四捨五入取小數點第二位。");
                CreateData.ExplainContextForBarChart.Add("5.百分比代表該體系佔全體系之百分比。");

                CreateData.ExplainContextForPieChart.Add("1.本表資料來源：「大學校院校務資料庫」及「技專校院校務基本資料庫」，並以每年10月統計前一學年度資料。");
                CreateData.ExplainContextForPieChart.Add("2.本表公立大學包括臺北市立大學(臺北市立教育大學及臺北市立體育學院自102學年度起合併為臺北市立大學)；私立大學校院包括一般校院及宗教研修學院。另本表不包括國立空中大學及市立高雄市立空中大學。");
                CreateData.ExplainContextForPieChart.Add("3.數據經四捨五入取小數點第二位。");
                CreateData.ExplainContextForPieChart.Add("4.百分比代表該體系佔全體系之百分比。");

                CreateData.ExplainContextForCombineChart.Add("1.本表資料來源：「大學校院校務資料庫」及「技專校院校務基本資料庫」，並以每年10月統計前一學年度資料。");
                CreateData.ExplainContextForCombineChart.Add("2.本表公立大學包括臺北市立大學(臺北市立教育大學及臺北市立體育學院自102學年度起合併為臺北市立大學)；私立大學校院包括一般校院及宗教研修學院。另本表不包括國立空中大學及市立高雄市立空中大學。");
                CreateData.ExplainContextForCombineChart.Add("3.X軸代表學校體系；Y軸代表人次。");
                CreateData.ExplainContextForCombineChart.Add("4.折線圖中的數據等於，其正下方長條圖數值之總和。");

                CreateData.SqlTable = "SYS_RPT_STUDENT13";
                CreateData.SqlString = @"SELECT * FROM (
SELECT RM.YEAR,RM.SEMESTER,U.UNIVERSITY_KIND AS UKIND,'Reg' AS UTYPE,
CASE WHEN U.UNIVERSITY_KIND = 'Public' THEN '公立' ELSE '私立' END  + '大學校院' AS SCHOOL,
SUM(COUNT) AS COUNT
, S13.ACTIVE
FROM SYS_RPT_STUDENT13 S13
INNER JOIN SYS_RPT_MST RM ON S13.RPT_MST_KEY=RM.RPT_MST_KEY
INNER JOIN SYS_B_UNIVERSITY U ON S13.UNIVERSITY_KEY=U.UNIVERSITY_KEY
INNER JOIN SYS_SYSTEM_DET AS SD ON S13.DEP_DET_ID = SD.SYSTEM_DET_KEY
JOIN SYS_HEIP_EDU_SYSTEM AS HES ON SD.SCHOOL_SYSTEM = HES.BASIC_EDU_SYSTEM
WHERE U.UNIVERSITY_TYPE IS NOT NULL AND U.UNIVERSITY_TYPE NOT IN ('Mil','Air') AND U.UNIVERSITY_TYPE IN ('Reg','Rel') AND S13.EXAM_TYPE IN ('English')
AND RM.ACTIVE = 'Y' AND U.ACTIVE = 'Y' and sd.SCHOOL_SYSTEM not in ('TNB1', 'TNB4')
GROUP BY RM.YEAR,RM.SEMESTER,U.UNIVERSITY_KIND, S13.ACTIVE
UNION
SELECT RM.YEAR,RM.SEMESTER,U.UNIVERSITY_KIND AS UKIND,'Tech' AS UTYPE,
CASE WHEN U.UNIVERSITY_KIND = 'Public' THEN '公立' ELSE '私立' END  + '技專校院' AS SCHOOL,
SUM(COUNT) AS COUNT
, S13.ACTIVE
FROM SYS_RPT_STUDENT13 S13
INNER JOIN SYS_RPT_MST RM ON S13.RPT_MST_KEY=RM.RPT_MST_KEY
INNER JOIN SYS_B_UNIVERSITY U ON S13.UNIVERSITY_KEY=U.UNIVERSITY_KEY
INNER JOIN SYS_SYSTEM_DET AS SD ON S13.DEP_DET_ID = SD.SYSTEM_DET_KEY
JOIN SYS_HEIP_EDU_SYSTEM AS HES ON SD.SCHOOL_SYSTEM = HES.BASIC_EDU_SYSTEM
WHERE U.UNIVERSITY_TYPE IS NOT NULL  AND U.UNIVERSITY_TYPE ='Tech' AND S13.EXAM_TYPE IN ('English')
AND RM.ACTIVE = 'Y' AND U.ACTIVE = 'Y' and sd.SCHOOL_SYSTEM not in ('TNB1', 'TNB4')
GROUP BY RM.YEAR,RM.SEMESTER,U.UNIVERSITY_KIND, S13.ACTIVE) A
ORDER BY A.YEAR,A.SEMESTER, UKIND DESC, UTYPE";
                CreateData.ShowCheckBox.Add("YEAR");
                CreateData.Unit = "人次";
                CreateData.LineChartTitle = "學生考取英語類證照統計表";
                CreateData.BarChartTitle = "學生考取英語類證照統計表";
                CreateData.PieChartTitle = "學生考取英語類證照統計表";
                CreateData.CombineChartTitle = "學生考取英語類證照統計表";
                CreateData.L2BarChartTitle = "以學位統計";
                CreateData.L2PieChartTitle = "以在學情形統計";

                Data = CreateData;
            }

            public ChartStudent19_1()
            {
                GetChartStudent19_1();
            }

            private static ChartStudent19_1 _DataSource;

            public static ChartStudent19_1 Parameters
            {
                get
                {
                    if (_DataSource == null)
                    {
                        _DataSource = new ChartStudent19_1();
                    }
                    return _DataSource;
                }
            }
        }

        #endregion 圖19.學生考取英語類證照統計表

        #region 圖20.學生考取非英語類證照統計表

        public class ChartStudent20_1
        {
            public DataSourceFormat Data { get; set; }

            public void GetChartStudent20_1()
            {
                DataSourceFormat CreateData = new DataSourceFormat();
                CreateData.ChartEngName = "ChartStudent20_1";
                CreateData.ChartChgName = "學生類 - 圖20.學生考取非英語類證照統計表";
                CreateData.ExplainContext.Add("1.本表資料來源：「大學校院校務資料庫」及「技專校院校務基本資料庫」，並以每年10月統計前一學年度資料。");
                CreateData.ExplainContext.Add("2.本表公立大學包括臺北市立大學(臺北市立教育大學及臺北市立體育學院自102學年度起合併為臺北市立大學)；私立大學校院包括一般校院及宗教研修學院。另本表不包括國立空中大學及市立高雄市立空中大學。");

                CreateData.ExplainContextForLineChart.Add("1.本表資料來源：「大學校院校務資料庫」及「技專校院校務基本資料庫」，並以每年10月統計前一學年度資料。");
                CreateData.ExplainContextForLineChart.Add("2.本表公立大學包括臺北市立大學(臺北市立教育大學及臺北市立體育學院自102學年度起合併為臺北市立大學)；私立大學校院包括一般校院及宗教研修學院。另本表不包括國立空中大學及市立高雄市立空中大學。");
                CreateData.ExplainContextForLineChart.Add("3.X軸代表時間；Y軸代表人次。");

                CreateData.ExplainContextForBarChart.Add("1.本表資料來源：「大學校院校務資料庫」及「技專校院校務基本資料庫」，並以每年10月統計前一學年度資料。");
                CreateData.ExplainContextForBarChart.Add("2.本表公立大學包括臺北市立大學(臺北市立教育大學及臺北市立體育學院自102學年度起合併為臺北市立大學)；私立大學校院包括一般校院及宗教研修學院。另本表不包括國立空中大學及市立高雄市立空中大學。");
                CreateData.ExplainContextForBarChart.Add("3.X軸代表學校體系；Y軸代表人次。");
                CreateData.ExplainContextForBarChart.Add("4.百分比代表該體系佔全體系之百分比。");

                CreateData.ExplainContextForPieChart.Add("1.本表資料來源：「大學校院校務資料庫」及「技專校院校務基本資料庫」，並以每年10月統計前一學年度資料。");
                CreateData.ExplainContextForPieChart.Add("2.本表公立大學包括臺北市立大學(臺北市立教育大學及臺北市立體育學院自102學年度起合併為臺北市立大學)；私立大學校院包括一般校院及宗教研修學院。另本表不包括國立空中大學及市立高雄市立空中大學。");
                CreateData.ExplainContextForPieChart.Add("3.百分比代表該體系佔全體系之百分比。");

                CreateData.ExplainContextForCombineChart.Add("1.本表資料來源：「大學校院校務資料庫」及「技專校院校務基本資料庫」，並以每年10月統計前一學年度資料。");
                CreateData.ExplainContextForCombineChart.Add("2.本表公立大學包括臺北市立大學(臺北市立教育大學及臺北市立體育學院自102學年度起合併為臺北市立大學)；私立大學校院包括一般校院及宗教研修學院。另本表不包括國立空中大學及市立高雄市立空中大學。");
                CreateData.ExplainContextForCombineChart.Add("3.X軸代表學校體系；Y軸代表人次。");
                CreateData.ExplainContextForCombineChart.Add("4.折線圖中的數據等於，其正下方長條圖數值之總和。");

                CreateData.SqlTable = "SYS_RPT_STUDENT13";
                CreateData.SqlString = @"SELECT * FROM (
SELECT RM.YEAR,RM.SEMESTER,U.UNIVERSITY_KIND AS UKIND,'Reg' AS UTYPE,
CASE WHEN U.UNIVERSITY_KIND = 'Public' THEN '公立' ELSE '私立' END  + '大學校院' AS SCHOOL,
SUM(COUNT) AS COUNT
, S13.ACTIVE
FROM SYS_RPT_STUDENT13 S13
INNER JOIN SYS_RPT_MST RM ON S13.RPT_MST_KEY=RM.RPT_MST_KEY
INNER JOIN SYS_B_UNIVERSITY U ON S13.UNIVERSITY_KEY=U.UNIVERSITY_KEY
INNER JOIN SYS_SYSTEM_DET AS SD ON S13.DEP_DET_ID = SD.SYSTEM_DET_KEY
JOIN SYS_HEIP_EDU_SYSTEM AS HES ON SD.SCHOOL_SYSTEM = HES.BASIC_EDU_SYSTEM
WHERE U.UNIVERSITY_TYPE IS NOT NULL AND U.UNIVERSITY_TYPE NOT IN ('Mil','Air') AND U.UNIVERSITY_TYPE IN ('Reg','Rel') AND S13.EXAM_TYPE IN ('NonEnglish')
AND RM.ACTIVE = 'Y' AND U.ACTIVE = 'Y' and sd.SCHOOL_SYSTEM not in ('TNB1', 'TNB4')
GROUP BY RM.YEAR,RM.SEMESTER,U.UNIVERSITY_KIND, S13.ACTIVE
UNION
SELECT RM.YEAR,RM.SEMESTER,U.UNIVERSITY_KIND AS UKIND,'Tech' AS UTYPE,
CASE WHEN U.UNIVERSITY_KIND = 'Public' THEN '公立' ELSE '私立' END  + '技專校院' AS SCHOOL,
SUM(COUNT) AS COUNT
, S13.ACTIVE
FROM SYS_RPT_STUDENT13 S13
INNER JOIN SYS_RPT_MST RM ON S13.RPT_MST_KEY=RM.RPT_MST_KEY
INNER JOIN SYS_B_UNIVERSITY U ON S13.UNIVERSITY_KEY=U.UNIVERSITY_KEY
INNER JOIN SYS_SYSTEM_DET AS SD ON S13.DEP_DET_ID = SD.SYSTEM_DET_KEY
JOIN SYS_HEIP_EDU_SYSTEM AS HES ON SD.SCHOOL_SYSTEM = HES.BASIC_EDU_SYSTEM
WHERE U.UNIVERSITY_TYPE IS NOT NULL  AND U.UNIVERSITY_TYPE ='Tech' AND S13.EXAM_TYPE IN ('NonEnglish')
AND RM.ACTIVE = 'Y' AND U.ACTIVE = 'Y' and sd.SCHOOL_SYSTEM not in ('TNB1', 'TNB4')
GROUP BY RM.YEAR,RM.SEMESTER,U.UNIVERSITY_KIND, S13.ACTIVE) A
ORDER BY A.YEAR,A.SEMESTER, UKIND DESC, UTYPE";
                CreateData.ShowCheckBox.Add("YEAR");
                CreateData.Unit = "人次";
                CreateData.LineChartTitle = "學生考取非英語類證照統計表";
                CreateData.BarChartTitle = "學生考取非英語類證照統計表";
                CreateData.PieChartTitle = "學生考取非英語類證照統計表";
                CreateData.CombineChartTitle = "學生考取非英語類證照統計表";
                CreateData.L2BarChartTitle = "以學位統計";
                CreateData.L2PieChartTitle = "以在學情形統計";

                Data = CreateData;
            }

            public ChartStudent20_1()
            {
                GetChartStudent20_1();
            }

            private static ChartStudent20_1 _DataSource;

            public static ChartStudent20_1 Parameters
            {
                get
                {
                    if (_DataSource == null)
                    {
                        _DataSource = new ChartStudent20_1();
                    }
                    return _DataSource;
                }
            }
        }

        #endregion 圖20.學生考取非英語類證照統計表

        #region 圖21.畢業生人數統計表

        public class ChartStudent21_1
        {
            public DataSourceFormat Data { get; set; }

            public void GetChartStudent21_1()
            {
                DataSourceFormat CreateData = new DataSourceFormat();
                CreateData.ChartEngName = "ChartStudent21_1";
                CreateData.ChartChgName = "學生類 - 圖21.畢業生人數統計表";
                CreateData.ExplainContext.Add("1.本表資料來源：由「教育部統計處」提供匯入，並以每年10月統計前一學年度資料。");
                CreateData.ExplainContext.Add("2.本表公立大學包括臺北市立大學(臺北市立教育大學及臺北市立體育學院自102學年度起合併為臺北市立大學)；私立大學校院包括一般校院及宗教研修學院。另本表不包括國立空中大學及市立高雄市立空中大學。");

                CreateData.ExplainContextForLineChart.Add("1.本表資料來源：由「教育部統計處」提供匯入，並以每年10月統計前一學年度資料。");
                CreateData.ExplainContextForLineChart.Add("2.本表公立大學包括臺北市立大學(臺北市立教育大學及臺北市立體育學院自102學年度起合併為臺北市立大學)；私立大學校院包括一般校院及宗教研修學院。另本表不包括國立空中大學及市立高雄市立空中大學。");
                CreateData.ExplainContextForLineChart.Add("3.X軸代表時間；Y軸代表人數。");
                CreateData.ExplainContextForLineChart.Add("4.數據經四捨五入取小數點第二位。");

                CreateData.ExplainContextForBarChart.Add("1.本表資料來源：由「教育部統計處」提供匯入，並以每年10月統計前一學年度資料。");
                CreateData.ExplainContextForBarChart.Add("2.本表公立大學包括臺北市立大學(臺北市立教育大學及臺北市立體育學院自102學年度起合併為臺北市立大學)；私立大學校院包括一般校院及宗教研修學院。另本表不包括國立空中大學及市立高雄市立空中大學。");
                CreateData.ExplainContextForBarChart.Add("3.X軸代表學校體系；Y軸代表人數。");
                CreateData.ExplainContextForBarChart.Add("4.數據經四捨五入取小數點第二位。");
                CreateData.ExplainContextForBarChart.Add("5.百分比代表該體系佔全體系之百分比。");

                CreateData.ExplainContextForPieChart.Add("1.本表資料來源：由「教育部統計處」提供匯入，並以每年10月統計前一學年度資料。");
                CreateData.ExplainContextForPieChart.Add("2.本表公立大學包括臺北市立大學(臺北市立教育大學及臺北市立體育學院自102學年度起合併為臺北市立大學)；私立大學校院包括一般校院及宗教研修學院。另本表不包括國立空中大學及市立高雄市立空中大學。");
                CreateData.ExplainContextForPieChart.Add("3.數據經四捨五入取小數點第二位。");
                CreateData.ExplainContextForPieChart.Add("4.百分比代表該體系佔全體系之百分比。");

                CreateData.ExplainContextForCombineChart.Add("1.本表資料來源：由「教育部統計處」提供匯入，並以每年10月統計前一學年度資料。");
                CreateData.ExplainContextForCombineChart.Add("2.本表公立大學包括臺北市立大學(臺北市立教育大學及臺北市立體育學院自102學年度起合併為臺北市立大學)；私立大學校院包括一般校院及宗教研修學院。另本表不包括國立空中大學及市立高雄市立空中大學。");
                CreateData.ExplainContextForCombineChart.Add("3.X軸代表學校體系；Y軸代表人數。");
                CreateData.ExplainContextForCombineChart.Add("4.折線圖中的數據等於，其正下方長條圖數值之總和。");

                CreateData.SqlTable = "SYS_RPT_STUDENT14";
                CreateData.SqlString = @"SELECT YEAR,SEMESTER,UKIND,UTYPE,SCHOOL,SUM(COUNT) AS COUNT,ACTIVE
FROM
(
SELECT RM.YEAR,RM.SEMESTER,U.UNIVERSITY_KIND AS UKIND,'Reg' AS UTYPE
,CASE WHEN U.UNIVERSITY_KIND = 'Public' THEN '公立' ELSE '私立' END  + '大學校院' AS SCHOOL
,CASE WHEN STATUS='Total' THEN SUM(COUNT) END AS COUNT
, S14.ACTIVE
FROM SYS_RPT_STUDENT14 S14
INNER JOIN SYS_RPT_MST RM ON S14.RPT_MST_KEY=RM.RPT_MST_KEY
INNER JOIN SYS_B_UNIVERSITY U ON S14.UNIVERSITY_KEY=U.UNIVERSITY_KEY
WHERE U.UNIVERSITY_TYPE IS NOT NULL AND U.UNIVERSITY_TYPE NOT IN ('Mil','Air') AND U.UNIVERSITY_TYPE IN ('Reg','Rel')
AND RM.ACTIVE = 'Y' AND U.ACTIVE = 'Y'
GROUP BY STATUS,RM.YEAR,RM.SEMESTER,U.UNIVERSITY_KIND,U.UNIVERSITY_TYPE, S14.ACTIVE
UNION
SELECT RM.YEAR,RM.SEMESTER,U.UNIVERSITY_KIND AS UKIND,'Tech' AS UTYPE,
CASE WHEN U.UNIVERSITY_KIND = 'Public' THEN '公立' ELSE '私立' END  + '技專校院' AS SCHOOL,
CASE WHEN STATUS='Total' THEN SUM(COUNT) END AS COUNT
, S14.ACTIVE
FROM SYS_RPT_STUDENT14 S14
INNER JOIN SYS_RPT_MST RM ON S14.RPT_MST_KEY=RM.RPT_MST_KEY
INNER JOIN SYS_B_UNIVERSITY U ON S14.UNIVERSITY_KEY=U.UNIVERSITY_KEY
WHERE U.UNIVERSITY_TYPE IS NOT NULL  AND U.UNIVERSITY_TYPE ='Tech'
AND RM.ACTIVE = 'Y' AND U.ACTIVE = 'Y'
GROUP BY STATUS,RM.YEAR,RM.SEMESTER,U.UNIVERSITY_KIND,U.UNIVERSITY_TYPE, S14.ACTIVE
)A
GROUP BY YEAR,SEMESTER,UKIND,UTYPE,SCHOOL,ACTIVE
ORDER BY YEAR,SEMESTER, UKIND DESC, UTYPE";
                CreateData.ShowCheckBox.Add("YEAR");
                CreateData.Unit = "人數";
                CreateData.LineChartTitle = "畢業生人數統計表";
                CreateData.BarChartTitle = "畢業生人數統計表";
                CreateData.PieChartTitle = "畢業生人數統計表";
                CreateData.CombineChartTitle = "畢業生人數統計表";
                CreateData.L2BarChartTitle = "以學位統計";
                CreateData.L2PieChartTitle = "以性別統計";

                Data = CreateData;
            }

            public ChartStudent21_1()
            {
                GetChartStudent21_1();
            }

            private static ChartStudent21_1 _DataSource;

            public static ChartStudent21_1 Parameters
            {
                get
                {
                    if (_DataSource == null)
                    {
                        _DataSource = new ChartStudent21_1();
                    }
                    return _DataSource;
                }
            }
        }

        #endregion 圖21.畢業生人數統計表

        #region 圖22.畢業生人數統計表(身分類別)

        public class ChartStudent22_1
        {
            public DataSourceFormat Data { get; set; }

            public void GetChartStudent22_1()
            {
                DataSourceFormat CreateData = new DataSourceFormat();
                CreateData.ChartEngName = "ChartStudent22_1";
                CreateData.ChartChgName = "學生類 - 圖22.畢業生人數統計表(身分類別)";
                CreateData.ExplainContext.Add("1.本表資料來源：由「教育部統計處」提供匯入，並以每年10月統計前一學年度資料。");
                CreateData.ExplainContext.Add("2.本表公立大學包括臺北市立大學(臺北市立教育大學及臺北市立體育學院自102學年度起合併為臺北市立大學)；私立大學校院包括一般校院及宗教研修學院。另本表不包括國立空中大學及市立高雄市立空中大學。");

                CreateData.ExplainContextForLineChart.Add("1.本表資料來源：由「教育部統計處」提供匯入，並以每年10月統計前一學年度資料。");
                CreateData.ExplainContextForLineChart.Add("2.本表公立大學包括臺北市立大學(臺北市立教育大學及臺北市立體育學院自102學年度起合併為臺北市立大學)；私立大學校院包括一般校院及宗教研修學院。另本表不包括國立空中大學及市立高雄市立空中大學。");
                CreateData.ExplainContextForLineChart.Add("3.X軸代表時間；Y軸代表人數。");

                CreateData.ExplainContextForBarChart.Add("1.本表資料來源：由「教育部統計處」提供匯入，並以每年10月統計前一學年度資料。");
                CreateData.ExplainContextForBarChart.Add("2.本表公立大學包括臺北市立大學(臺北市立教育大學及臺北市立體育學院自102學年度起合併為臺北市立大學)；私立大學校院包括一般校院及宗教研修學院。另本表不包括國立空中大學及市立高雄市立空中大學。");
                CreateData.ExplainContextForBarChart.Add("3.X軸代表身分類別；Y軸代表人數。");
                CreateData.ExplainContextForBarChart.Add("4.百分比代表該體系佔全體系之百分比。");

                CreateData.ExplainContextForPieChart.Add("1.本表資料來源：由「教育部統計處」提供匯入，並以每年10月統計前一學年度資料。");
                CreateData.ExplainContextForPieChart.Add("2.本表公立大學包括臺北市立大學(臺北市立教育大學及臺北市立體育學院自102學年度起合併為臺北市立大學)；私立大學校院包括一般校院及宗教研修學院。另本表不包括國立空中大學及市立高雄市立空中大學。");
                CreateData.ExplainContextForPieChart.Add("3.百分比代表該體系佔全體系之百分比。");

                CreateData.ExplainContextForCombineChart.Add("1.本表資料來源：由「教育部統計處」提供匯入，並以每年10月統計前一學年度資料。");
                CreateData.ExplainContextForCombineChart.Add("2.本表公立大學包括臺北市立大學(臺北市立教育大學及臺北市立體育學院自102學年度起合併為臺北市立大學)；私立大學校院包括一般校院及宗教研修學院。另本表不包括國立空中大學及市立高雄市立空中大學。");
                CreateData.ExplainContextForCombineChart.Add("3.X軸代表身分類別；Y軸代表人數。");
                CreateData.ExplainContextForCombineChart.Add("4.折線圖中的數據等於，其正下方長條圖數值之總和。");

                CreateData.SqlTable = "SYS_RPT_STUDENT14";
                CreateData.SqlString = @"SELECT * FROM (
SELECT RM.YEAR,RM.SEMESTER,
SL.DATA_NAME AS SCHOOL,
SUM(COUNT) AS COUNT
, S14.ACTIVE
FROM SYS_RPT_STUDENT14 S14
JOIN SYS_RPT_MST AS RM ON RM.RPT_MST_KEY = S14.RPT_MST_KEY JOIN
SYS_B_UNIVERSITY U ON S14.UNIVERSITY_KEY = U.UNIVERSITY_KEY JOIN
SSYS_COMBOBOX_LIST SL4 ON UPPER(U.UNIVERSITY_KIND) = SL4.DATA_ID AND SL4.DATA_TYPE = 'BUILD_TYPE' JOIN
SSYS_COMBOBOX_LIST SL1 ON U.UNIVERSITY_TYPE = SL1.DATA_ID AND SL1.DATA_TYPE = 'UNIVERSITY_TYPE' LEFT JOIN
SSYS_COMBOBOX_LIST SL2 ON S14.DNS = SL2.DATA_ID AND SL2.DATA_TYPE = 'STATIC_DNS' LEFT JOIN
SSYS_COMBOBOX_LIST SL3 ON S14. LEVEL = SL3.DATA_ID AND SL3.DATA_TYPE = 'STATIC_LEVEL'
INNER JOIN SSYS_COMBOBOX_LIST SL ON S14.STATUS = SL.DATA_ID AND SL.DATA_TYPE = 'STUDENT_STATUS'
WHERE U.UNIVERSITY_TYPE NOT IN ('Mil','Air') AND S14.STATUS IN ('Foreign','Native','Overseas') 
and U.ACTIVE = 'Y' AND SL.ACTIVE = 'Y' AND SL1.ACTIVE = 'Y' AND SL3.ACTIVE = 'Y'
GROUP BY RM.YEAR,RM.SEMESTER,SL.DATA_NAME, S14.ACTIVE
) A
ORDER BY A.YEAR,A.SEMESTER,CASE school WHEN '原住民' THEN '1' WHEN '僑生' THEN '2' ELSE '3' END";
                CreateData.ShowCheckBox.Add("YEAR");
                CreateData.Unit = "人數";
                CreateData.LineChartTitle = "畢業生人數統計表(身分類別)";
                CreateData.BarChartTitle = "畢業生人數統計表(身分類別)";
                CreateData.PieChartTitle = "畢業生人數統計表(身分類別)";
                CreateData.CombineChartTitle = "畢業生人數統計表(身分類別)";
                CreateData.L2BarChartTitle = "以體系統計";
                CreateData.L2PieChartTitle = "以性別統計";

                Data = CreateData;
            }

            public ChartStudent22_1()
            {
                GetChartStudent22_1();
            }

            private static ChartStudent22_1 _DataSource;

            public static ChartStudent22_1 Parameters
            {
                get
                {
                    if (_DataSource == null)
                    {
                        _DataSource = new ChartStudent22_1();
                    }
                    return _DataSource;
                }
            }
        }

        #endregion 圖22.畢業生人數統計表(身分類別)

        #region 圖23.畢業僑生人數統計表

        public class ChartStudent23_1
        {
            public DataSourceFormat Data { get; set; }

            public void GetChartStudent23_1()
            {
                DataSourceFormat CreateData = new DataSourceFormat();
                CreateData.ChartEngName = "ChartStudent23_1";
                CreateData.ChartChgName = "學生類 - 圖23.畢業僑生人數統計表";
                CreateData.ExplainContext.Add("1.本表資料來源：由「教育部統計處」提供匯入，並以每年10月統計前一學年度資料。");
                CreateData.ExplainContext.Add("2.本表公立大學包括臺北市立大學(臺北市立教育大學及臺北市立體育學院自102學年度起合併為臺北市立大學)；私立大學校院包括一般校院及宗教研修學院。另本表不包括國立空中大學及市立高雄市立空中大學。");

                CreateData.ExplainContextForLineChart.Add("1.本表資料來源：由「教育部統計處」提供匯入，並以每年10月統計前一學年度資料。");
                CreateData.ExplainContextForLineChart.Add("2.本表公立大學包括臺北市立大學(臺北市立教育大學及臺北市立體育學院自102學年度起合併為臺北市立大學)；私立大學校院包括一般校院及宗教研修學院。另本表不包括國立空中大學及市立高雄市立空中大學。");
                CreateData.ExplainContextForLineChart.Add("3.X軸代表時間；Y軸代表人數。");

                CreateData.ExplainContextForBarChart.Add("1.本表資料來源：由「教育部統計處」提供匯入，並以每年10月統計前一學年度資料。");
                CreateData.ExplainContextForBarChart.Add("2.本表公立大學包括臺北市立大學(臺北市立教育大學及臺北市立體育學院自102學年度起合併為臺北市立大學)；私立大學校院包括一般校院及宗教研修學院。另本表不包括國立空中大學及市立高雄市立空中大學。");
                CreateData.ExplainContextForBarChart.Add("3.X軸代表學校體系；Y軸代表人數。");
                CreateData.ExplainContextForBarChart.Add("4.百分比代表該體系佔全體系之百分比。");

                CreateData.ExplainContextForPieChart.Add("1.本表資料來源：由「教育部統計處」提供匯入，並以每年10月統計前一學年度資料。");
                CreateData.ExplainContextForPieChart.Add("2.本表公立大學包括臺北市立大學(臺北市立教育大學及臺北市立體育學院自102學年度起合併為臺北市立大學)；私立大學校院包括一般校院及宗教研修學院。另本表不包括國立空中大學及市立高雄市立空中大學。");
                CreateData.ExplainContextForPieChart.Add("3.百分比代表該體系佔全體系之百分比。");

                CreateData.ExplainContextForCombineChart.Add("1.本表資料來源：由「教育部統計處」提供匯入，並以每年10月統計前一學年度資料。");
                CreateData.ExplainContextForCombineChart.Add("2.本表公立大學包括臺北市立大學(臺北市立教育大學及臺北市立體育學院自102學年度起合併為臺北市立大學)；私立大學校院包括一般校院及宗教研修學院。另本表不包括國立空中大學及市立高雄市立空中大學。");
                CreateData.ExplainContextForCombineChart.Add("3.X軸代表學校體系；Y軸代表人數。");
                CreateData.ExplainContextForCombineChart.Add("4.折線圖中的數據等於，其正下方長條圖數值之總和。");

                CreateData.SqlTable = "SYS_RPT_STUDENT14";
                CreateData.SqlString = @"SELECT * FROM (
SELECT RM.YEAR,RM.SEMESTER,U.UNIVERSITY_KIND AS UKIND,'Reg' AS UTYPE,
CASE WHEN U.UNIVERSITY_KIND = 'Public' THEN '公立' ELSE '私立' END  + '大學校院' AS SCHOOL,
SUM(COUNT) AS COUNT
, S14.ACTIVE
FROM SYS_RPT_STUDENT14 S14
INNER JOIN SYS_RPT_MST RM ON S14.RPT_MST_KEY=RM.RPT_MST_KEY
INNER JOIN SYS_B_UNIVERSITY U ON S14.UNIVERSITY_KEY=U.UNIVERSITY_KEY
WHERE U.UNIVERSITY_TYPE IS NOT NULL AND U.UNIVERSITY_TYPE NOT IN ('Mil','Air') AND U.UNIVERSITY_TYPE IN ('Reg','Rel') AND S14.STATUS IN ('Overseas')
AND RM.ACTIVE = 'Y' AND U.ACTIVE = 'Y'
GROUP BY RM.YEAR,RM.SEMESTER,U.UNIVERSITY_KIND, S14.ACTIVE
UNION
SELECT RM.YEAR,RM.SEMESTER,U.UNIVERSITY_KIND AS UKIND,'Tech' AS UTYPE,
CASE WHEN U.UNIVERSITY_KIND = 'Public' THEN '公立' ELSE '私立' END  + '技專校院' AS SCHOOL,
SUM(COUNT) AS COUNT
, S14.ACTIVE
FROM SYS_RPT_STUDENT14 S14
INNER JOIN SYS_RPT_MST RM ON S14.RPT_MST_KEY=RM.RPT_MST_KEY
INNER JOIN SYS_B_UNIVERSITY U ON S14.UNIVERSITY_KEY=U.UNIVERSITY_KEY
WHERE U.UNIVERSITY_TYPE IS NOT NULL  AND U.UNIVERSITY_TYPE ='Tech' AND S14.STATUS IN ('Overseas')
AND RM.ACTIVE = 'Y' AND U.ACTIVE = 'Y'
GROUP BY RM.YEAR,RM.SEMESTER,U.UNIVERSITY_KIND, S14.ACTIVE) A
ORDER BY A.YEAR,A.SEMESTER, UKIND DESC, UTYPE";
                CreateData.ShowCheckBox.Add("YEAR");
                CreateData.Unit = "人數";
                CreateData.LineChartTitle = "畢業僑生人數統計表";
                CreateData.BarChartTitle = "畢業僑生人數統計表";
                CreateData.PieChartTitle = "畢業僑生人數統計表";
                CreateData.CombineChartTitle = "畢業僑生人數統計表";
                CreateData.L2BarChartTitle = "以學位統計";
                CreateData.L2PieChartTitle = "以性別統計";

                Data = CreateData;
            }

            public ChartStudent23_1()
            {
                GetChartStudent23_1();
            }

            private static ChartStudent23_1 _DataSource;

            public static ChartStudent23_1 Parameters
            {
                get
                {
                    if (_DataSource == null)
                    {
                        _DataSource = new ChartStudent23_1();
                    }
                    return _DataSource;
                }
            }
        }

        #endregion 圖23.畢業僑生人數統計表

        #region 圖24.畢業原住民人數統計表

        public class ChartStudent24_1
        {
            public DataSourceFormat Data { get; set; }

            public void GetChartStudent24_1()
            {
                DataSourceFormat CreateData = new DataSourceFormat();
                CreateData.ChartEngName = "ChartStudent24_1";
                CreateData.ChartChgName = "學生類 - 圖24.畢業原住民人數統計表";
                CreateData.ExplainContext.Add("1.本表資料來源：由「教育部統計處」提供匯入，並以每年10月統計前一學年度資料。");
                CreateData.ExplainContext.Add("2.本表公立大學包括臺北市立大學(臺北市立教育大學及臺北市立體育學院自102學年度起合併為臺北市立大學)；私立大學校院包括一般校院及宗教研修學院。另本表不包括國立空中大學及市立高雄市立空中大學。");

                CreateData.ExplainContextForLineChart.Add("1.本表資料來源：由「教育部統計處」提供匯入，並以每年10月統計前一學年度資料。");
                CreateData.ExplainContextForLineChart.Add("2.本表公立大學包括臺北市立大學(臺北市立教育大學及臺北市立體育學院自102學年度起合併為臺北市立大學)；私立大學校院包括一般校院及宗教研修學院。另本表不包括國立空中大學及市立高雄市立空中大學。");
                CreateData.ExplainContextForLineChart.Add("3.X軸代表時間；Y軸代表人數。");

                CreateData.ExplainContextForBarChart.Add("1.本表資料來源：由「教育部統計處」提供匯入，並以每年10月統計前一學年度資料。");
                CreateData.ExplainContextForBarChart.Add("2.本表公立大學包括臺北市立大學(臺北市立教育大學及臺北市立體育學院自102學年度起合併為臺北市立大學)；私立大學校院包括一般校院及宗教研修學院。另本表不包括國立空中大學及市立高雄市立空中大學。");
                CreateData.ExplainContextForBarChart.Add("3.X軸代表學校體系；Y軸代表人數。");
                CreateData.ExplainContextForBarChart.Add("3.百分比代表該體系佔全體系之百分比。");

                CreateData.ExplainContextForPieChart.Add("1.本表資料來源：由「教育部統計處」提供匯入，並以每年10月統計前一學年度資料。");
                CreateData.ExplainContextForPieChart.Add("2.本表公立大學包括臺北市立大學(臺北市立教育大學及臺北市立體育學院自102學年度起合併為臺北市立大學)；私立大學校院包括一般校院及宗教研修學院。另本表不包括國立空中大學及市立高雄市立空中大學。");
                CreateData.ExplainContextForPieChart.Add("3.百分比代表該體系佔全體系之百分比。");

                CreateData.ExplainContextForCombineChart.Add("1.本表資料來源：由「教育部統計處」提供匯入，並以每年10月統計前一學年度資料。");
                CreateData.ExplainContextForCombineChart.Add("2.本表公立大學包括臺北市立大學(臺北市立教育大學及臺北市立體育學院自102學年度起合併為臺北市立大學)；私立大學校院包括一般校院及宗教研修學院。另本表不包括國立空中大學及市立高雄市立空中大學。");
                CreateData.ExplainContextForCombineChart.Add("3.X軸代表學校體系；Y軸代表人數。");
                CreateData.ExplainContextForCombineChart.Add("4.折線圖中的數據等於，其正下方長條圖數值之總和。");

                CreateData.SqlTable = "SYS_RPT_STUDENT14";
                CreateData.SqlString = @"SELECT * FROM (
SELECT RM.YEAR,RM.SEMESTER,U.UNIVERSITY_KIND AS UKIND,'Reg' AS UTYPE,
CASE WHEN U.UNIVERSITY_KIND = 'Public' THEN '公立' ELSE '私立' END  + '大學校院' AS SCHOOL,
SUM(COUNT) AS COUNT
,S14.ACTIVE
FROM SYS_RPT_STUDENT14 S14
INNER JOIN SYS_RPT_MST RM ON S14.RPT_MST_KEY=RM.RPT_MST_KEY
INNER JOIN SYS_B_UNIVERSITY U ON S14.UNIVERSITY_KEY=U.UNIVERSITY_KEY
WHERE U.UNIVERSITY_TYPE IS NOT NULL AND U.UNIVERSITY_TYPE NOT IN ('Mil','Air') AND U.UNIVERSITY_TYPE IN ('Reg','Rel') AND S14.STATUS IN ('Native')
AND RM.ACTIVE = 'Y' AND U.ACTIVE = 'Y'
GROUP BY RM.YEAR,RM.SEMESTER,U.UNIVERSITY_KIND,S14.ACTIVE
UNION
SELECT RM.YEAR,RM.SEMESTER,U.UNIVERSITY_KIND AS UKIND,'Tech' AS UTYPE,
CASE WHEN U.UNIVERSITY_KIND = 'Public' THEN '公立' ELSE '私立' END  + '技專校院' AS D_1_COUNT,
SUM(COUNT) AS COUNT
,S14.ACTIVE
FROM SYS_RPT_STUDENT14 S14
INNER JOIN SYS_RPT_MST RM ON S14.RPT_MST_KEY=RM.RPT_MST_KEY
INNER JOIN SYS_B_UNIVERSITY U ON S14.UNIVERSITY_KEY=U.UNIVERSITY_KEY
WHERE U.UNIVERSITY_TYPE IS NOT NULL  AND U.UNIVERSITY_TYPE ='Tech' AND S14.STATUS IN ('Native')
AND RM.ACTIVE = 'Y' AND U.ACTIVE = 'Y'
GROUP BY RM.YEAR,RM.SEMESTER,U.UNIVERSITY_KIND,S14.ACTIVE) A
ORDER BY A.YEAR,A.SEMESTER, UKIND DESC, UTYPE";
                CreateData.ShowCheckBox.Add("YEAR");
                CreateData.Unit = "人數";
                CreateData.LineChartTitle = "畢業原住民人數統計表";
                CreateData.BarChartTitle = "畢業原住民人數統計表";
                CreateData.PieChartTitle = "畢業原住民人數統計表";
                CreateData.CombineChartTitle = "畢業原住民人數統計表";
                CreateData.L2BarChartTitle = "以學位統計";
                CreateData.L2PieChartTitle = "以性別統計";

                Data = CreateData;
            }

            public ChartStudent24_1()
            {
                GetChartStudent24_1();
            }

            private static ChartStudent24_1 _DataSource;

            public static ChartStudent24_1 Parameters
            {
                get
                {
                    if (_DataSource == null)
                    {
                        _DataSource = new ChartStudent24_1();
                    }
                    return _DataSource;
                }
            }
        }

        #endregion 圖24.畢業原住民人數統計表

        #region 圖25.畢業外國學生人數統計表

        public class ChartStudent25_1
        {
            public DataSourceFormat Data { get; set; }

            public void GetChartStudent25_1()
            {
                DataSourceFormat CreateData = new DataSourceFormat();
                CreateData.ChartEngName = "ChartStudent25_1";
                CreateData.ChartChgName = "學生類 - 圖25.畢業外國學生人數統計表";
                CreateData.ExplainContext.Add("1.本表資料來源：由「教育部統計處」提供匯入，並以每年10月統計前一學年度資料。");
                CreateData.ExplainContext.Add("2.本表公立大學包括臺北市立大學(臺北市立教育大學及臺北市立體育學院自102學年度起合併為臺北市立大學)；私立大學校院包括一般校院及宗教研修學院。另本表不包括國立空中大學及市立高雄市立空中大學。");

                CreateData.ExplainContextForLineChart.Add("1.本表資料來源：由「教育部統計處」提供匯入，並以每年10月統計前一學年度資料。");
                CreateData.ExplainContextForLineChart.Add("2.本表公立大學包括臺北市立大學(臺北市立教育大學及臺北市立體育學院自102學年度起合併為臺北市立大學)；私立大學校院包括一般校院及宗教研修學院。另本表不包括國立空中大學及市立高雄市立空中大學。");
                CreateData.ExplainContextForLineChart.Add("3.X軸代表時間；Y軸代表人數。");

                CreateData.ExplainContextForBarChart.Add("1.本表資料來源：由「教育部統計處」提供匯入，並以每年10月統計前一學年度資料。");
                CreateData.ExplainContextForBarChart.Add("2.本表公立大學包括臺北市立大學(臺北市立教育大學及臺北市立體育學院自102學年度起合併為臺北市立大學)；私立大學校院包括一般校院及宗教研修學院。另本表不包括國立空中大學及市立高雄市立空中大學。");
                CreateData.ExplainContextForBarChart.Add("3.X軸代表學校體系；Y軸代表人數。");
                CreateData.ExplainContextForBarChart.Add("4.百分比代表該體系佔全體系之百分比。");

                CreateData.ExplainContextForPieChart.Add("1.本表資料來源：由「教育部統計處」提供匯入，並以每年10月統計前一學年度資料。");
                CreateData.ExplainContextForPieChart.Add("2.本表公立大學包括臺北市立大學(臺北市立教育大學及臺北市立體育學院自102學年度起合併為臺北市立大學)；私立大學校院包括一般校院及宗教研修學院。另本表不包括國立空中大學及市立高雄市立空中大學。");
                CreateData.ExplainContextForPieChart.Add("3.百分比代表該體系佔全體系之百分比。");

                CreateData.ExplainContextForCombineChart.Add("1.本表資料來源：由「教育部統計處」提供匯入，並以每年10月統計前一學年度資料。");
                CreateData.ExplainContextForCombineChart.Add("2.本表公立大學包括臺北市立大學(臺北市立教育大學及臺北市立體育學院自102學年度起合併為臺北市立大學)；私立大學校院包括一般校院及宗教研修學院。另本表不包括國立空中大學及市立高雄市立空中大學。");
                CreateData.ExplainContextForCombineChart.Add("3.X軸代表學校體系；Y軸代表人數。");
                CreateData.ExplainContextForCombineChart.Add("4.折線圖中的數據等於，其正下方長條圖數值之總和。");

                CreateData.SqlTable = "SYS_RPT_STUDENT14";
                CreateData.SqlString = @"SELECT * FROM (
SELECT RM.YEAR,RM.SEMESTER,U.UNIVERSITY_KIND AS UKIND,'Reg' AS UTYPE,
CASE WHEN U.UNIVERSITY_KIND = 'Public' THEN '公立' ELSE '私立' END  + '大學校院' AS SCHOOL,
SUM(COUNT) AS COUNT
,S14.ACTIVE
FROM SYS_RPT_STUDENT14 S14
INNER JOIN SYS_RPT_MST RM ON S14.RPT_MST_KEY=RM.RPT_MST_KEY
INNER JOIN SYS_B_UNIVERSITY U ON S14.UNIVERSITY_KEY=U.UNIVERSITY_KEY
WHERE U.UNIVERSITY_TYPE IS NOT NULL AND U.UNIVERSITY_TYPE NOT IN ('Mil','Air') AND U.UNIVERSITY_TYPE IN ('Reg','Rel') AND S14.STATUS IN ('Foreign')
AND RM.ACTIVE = 'Y' AND U.ACTIVE = 'Y'
GROUP BY RM.YEAR,RM.SEMESTER,U.UNIVERSITY_KIND,S14.ACTIVE
UNION
SELECT RM.YEAR,RM.SEMESTER,U.UNIVERSITY_KIND AS UKIND,'Tech' AS UTYPE,
CASE WHEN U.UNIVERSITY_KIND = 'Public' THEN '公立' ELSE '私立' END  + '技專校院' AS SCHOOL,
SUM(COUNT) AS COUNT
,S14.ACTIVE
FROM SYS_RPT_STUDENT14 S14
INNER JOIN SYS_RPT_MST RM ON S14.RPT_MST_KEY=RM.RPT_MST_KEY
INNER JOIN SYS_B_UNIVERSITY U ON S14.UNIVERSITY_KEY=U.UNIVERSITY_KEY
WHERE U.UNIVERSITY_TYPE IS NOT NULL  AND U.UNIVERSITY_TYPE ='Tech' AND S14.STATUS IN ('Foreign')
AND RM.ACTIVE = 'Y' AND U.ACTIVE = 'Y'
GROUP BY RM.YEAR,RM.SEMESTER,U.UNIVERSITY_KIND,S14.ACTIVE) A
ORDER BY A.YEAR,A.SEMESTER, UKIND DESC, UTYPE";
                CreateData.ShowCheckBox.Add("YEAR");
                CreateData.Unit = "人數";
                CreateData.LineChartTitle = "畢業外國學生人數統計表";
                CreateData.BarChartTitle = "畢業外國學生人數統計表";
                CreateData.PieChartTitle = "畢業外國學生人數統計表";
                CreateData.CombineChartTitle = "畢業外國學生人數統計表";
                CreateData.L2BarChartTitle = "以學位統計";
                CreateData.L2PieChartTitle = "以性別統計";

                Data = CreateData;
            }

            public ChartStudent25_1()
            {
                GetChartStudent25_1();
            }

            private static ChartStudent25_1 _DataSource;

            public static ChartStudent25_1 Parameters
            {
                get
                {
                    if (_DataSource == null)
                    {
                        _DataSource = new ChartStudent25_1();
                    }
                    return _DataSource;
                }
            }
        }

        #endregion 圖25.畢業外國學生人數統計表

        #endregion 學生類

        #region 教職類

        #region 圖1.專任教師情形統計表

        public class ChartSchoolStaff1_1
        {
            public DataSourceFormat Data { get; set; }

            public void GetChartSchoolStaff1_1()
            {
                DataSourceFormat CreateData = new DataSourceFormat();
                CreateData.ChartEngName = "ChartSchoolStaff1_1";
                CreateData.ChartChgName = "教職類 - 圖1.專任教師情形統計表";
                CreateData.ExplainContext.Add("1.本表資料來源：「大學校院校務資料庫」及「技專校院校務基本資料庫」，並以每年3月15日、10月15日為資料統計基準日。");
                CreateData.ExplainContext.Add("2.本表公立大學包括臺北市立大學(臺北市立教育大學及臺北市立體育學院自102學年度起合併為臺北市立大學)；私立大學校院包括一般校院及宗教研修學院。另本表不包括國立空中大學及市立高雄市立空中大學。");

                CreateData.ExplainContextForLineChart.Add("1.本表資料來源：「大學校院校務資料庫」及「技專校院校務基本資料庫」，並以每年3月15日、10月15日為資料統計基準日。");
                CreateData.ExplainContextForLineChart.Add("2.本表公立大學包括臺北市立大學(臺北市立教育大學及臺北市立體育學院自102學年度起合併為臺北市立大學)；私立大學校院包括一般校院及宗教研修學院。另本表不包括國立空中大學及市立高雄市立空中大學。");
                CreateData.ExplainContextForLineChart.Add("3.X軸代表時間；Y軸代表人數。");
                CreateData.ExplainContextForLineChart.Add("4.數據經四捨五入取小數點第二位。");

                CreateData.ExplainContextForBarChart.Add("1.本表資料來源：「大學校院校務資料庫」及「技專校院校務基本資料庫」，並以每年3月15日、10月15日為資料統計基準日。");
                CreateData.ExplainContextForBarChart.Add("2.本表公立大學包括臺北市立大學(臺北市立教育大學及臺北市立體育學院自102學年度起合併為臺北市立大學)；私立大學校院包括一般校院及宗教研修學院。另本表不包括國立空中大學及市立高雄市立空中大學。");
                CreateData.ExplainContextForBarChart.Add("3.X軸代表學校體系；Y軸代表人數。");
                CreateData.ExplainContextForBarChart.Add("4.數據經四捨五入取小數點第二位。");
                CreateData.ExplainContextForBarChart.Add("5.百分比代表該體系佔全體系之百分比。");

                CreateData.ExplainContextForPieChart.Add("1.本表資料來源：「大學校院校務資料庫」及「技專校院校務基本資料庫」，並以每年3月15日、10月15日為資料統計基準日。");
                CreateData.ExplainContextForPieChart.Add("2.本表公立大學包括臺北市立大學(臺北市立教育大學及臺北市立體育學院自102學年度起合併為臺北市立大學)；私立大學校院包括一般校院及宗教研修學院。另本表不包括國立空中大學及市立高雄市立空中大學。");
                CreateData.ExplainContextForPieChart.Add("3.數據經四捨五入取小數點第二位。");
                CreateData.ExplainContextForPieChart.Add("4.百分比代表該體系佔全體系之百分比。");

                CreateData.ExplainContextForCombineChart.Add("1.本表資料來源：「大學校院校務資料庫」及「技專校院校務基本資料庫」，並以每年3月15日、10月15日為資料統計基準日。");
                CreateData.ExplainContextForCombineChart.Add("2.本表公立大學包括臺北市立大學(臺北市立教育大學及臺北市立體育學院自102學年度起合併為臺北市立大學)；私立大學校院包括一般校院及宗教研修學院。另本表不包括國立空中大學及市立高雄市立空中大學。");
                CreateData.ExplainContextForCombineChart.Add("3.X軸代表學校體系；Y軸代表人數。");
                CreateData.ExplainContextForCombineChart.Add("4.折線圖中的數據等於，其正下方長條圖數值之總和。");

                CreateData.SqlTable = "SYS_RPT_TEACHER1";
                CreateData.SqlString = @"SELECT * FROM (
SELECT RM.YEAR,RM.SEMESTER,'Reg' AS UTYPE, U.UNIVERSITY_KIND AS UKIND,
CASE WHEN U.UNIVERSITY_KIND = 'Public' THEN '公立' ELSE '私立' END  + '大學校院' AS SCHOOL,
COUNT(T1.NAME) AS COUNT
,T1.ACTIVE
FROM SYS_RPT_TEACHER1 T1
INNER JOIN SYS_RPT_MST AS RM ON RM.RPT_MST_KEY = T1.RPT_MST_KEY
INNER JOIN SYS_B_UNIVERSITY U  ON T1.UNIVERSITY_KEY = U.UNIVERSITY_KEY
WHERE U.UNIVERSITY_TYPE IS NOT NULL AND U.UNIVERSITY_TYPE NOT IN ('Mil','Air') AND U.UNIVERSITY_TYPE IN ('Reg','Rel') AND T1.POSITION = 'Full'
AND RM.ACTIVE = 'Y' AND U.ACTIVE = 'Y'
GROUP BY RM.YEAR,RM.SEMESTER,U.UNIVERSITY_KIND,T1.ACTIVE
UNION
SELECT RM.YEAR,RM.SEMESTER,'Tech' AS UTYPE, U.UNIVERSITY_KIND AS UKIND,
CASE WHEN U.UNIVERSITY_KIND = 'Public' THEN '公立' ELSE '私立' END  + '技專校院' AS SCHOOL,
COUNT(T1.NAME) AS COUNT
,T1.ACTIVE
FROM SYS_RPT_TEACHER1 T1
INNER JOIN SYS_RPT_MST AS RM ON RM.RPT_MST_KEY = T1.RPT_MST_KEY
INNER JOIN SYS_B_UNIVERSITY U  ON T1.UNIVERSITY_KEY = U.UNIVERSITY_KEY
WHERE U.UNIVERSITY_TYPE IS NOT NULL  AND U.UNIVERSITY_TYPE ='Tech' AND T1.POSITION = 'Full'
AND RM.ACTIVE = 'Y' AND U.ACTIVE = 'Y'
GROUP BY RM.YEAR,RM.SEMESTER,U.UNIVERSITY_KIND,T1.ACTIVE) A
ORDER BY A.YEAR, A.SEMESTER, UKIND DESC, UTYPE";
                CreateData.ShowCheckBox.Add("YEAR");
                CreateData.ShowCheckBox.Add("SEMESTER");
                CreateData.Unit = "人數";
                CreateData.LineChartTitle = "專任教師情形統計表";
                CreateData.BarChartTitle = "專任教師情形統計表";
                CreateData.PieChartTitle = "專任教師情形統計表";
                CreateData.CombineChartTitle = "專任教師情形統計表";
                CreateData.L2BarChartTitle = "以聘書職級統計";
                CreateData.L2PieChartTitle = "以性別統計";

                Data = CreateData;
            }

            public ChartSchoolStaff1_1()
            {
                GetChartSchoolStaff1_1();
            }

            public static ChartSchoolStaff1_1 _DataSource;

            public static ChartSchoolStaff1_1 Parameters
            {
                get
                {
                    if (_DataSource == null)
                    {
                        _DataSource = new ChartSchoolStaff1_1();
                    }
                    return _DataSource;
                }
            }
        }

        #endregion 圖1.專任教師情形統計表

        #region 圖2.專任助理教授以上情形統計表

        public class ChartSchoolStaff2_1
        {
            public DataSourceFormat Data { get; set; }

            public void GetChartSchoolStaff2_1()
            {
                DataSourceFormat CreateData = new DataSourceFormat();
                CreateData.ChartEngName = "ChartSchoolStaff2_1";
                CreateData.ChartChgName = "教職類 - 圖2.專任助理教授以上情形統計表";
                CreateData.ExplainContext.Add("1.本表資料來源：「大學校院校務資料庫」及「技專校院校務基本資料庫」，並以每年3月15日、10月15日為資料統計基準日。");
                CreateData.ExplainContext.Add("2.本表公立大學包括臺北市立大學(臺北市立教育大學及臺北市立體育學院自102學年度起合併為臺北市立大學)；私立大學校院包括一般校院及宗教研修學院。另本表不包括國立空中大學及市立高雄市立空中大學。");

                CreateData.ExplainContextForLineChart.Add("1.本表資料來源：「大學校院校務資料庫」及「技專校院校務基本資料庫」，並以每年3月15日、10月15日為資料統計基準日。");
                CreateData.ExplainContextForLineChart.Add("2.本表公立大學包括臺北市立大學(臺北市立教育大學及臺北市立體育學院自102學年度起合併為臺北市立大學)；私立大學校院包括一般校院及宗教研修學院。另本表不包括國立空中大學及市立高雄市立空中大學。");
                CreateData.ExplainContextForLineChart.Add("3.X軸代表時間；Y軸代表人數。");
                CreateData.ExplainContextForLineChart.Add("4.數據經四捨五入取小數點第二位。");

                CreateData.ExplainContextForBarChart.Add("1.本表資料來源：「大學校院校務資料庫」及「技專校院校務基本資料庫」，並以每年3月15日、10月15日為資料統計基準日。");
                CreateData.ExplainContextForBarChart.Add("2.本表公立大學包括臺北市立大學(臺北市立教育大學及臺北市立體育學院自102學年度起合併為臺北市立大學)；私立大學校院包括一般校院及宗教研修學院。另本表不包括國立空中大學及市立高雄市立空中大學。");
                CreateData.ExplainContextForBarChart.Add("3.X軸代表學校體系；Y軸代表人數。");
                CreateData.ExplainContextForBarChart.Add("4.數據經四捨五入取小數點第二位。");
                CreateData.ExplainContextForBarChart.Add("5.百分比代表該體系佔全體系之百分比。");

                CreateData.ExplainContextForPieChart.Add("1.本表資料來源：「大學校院校務資料庫」及「技專校院校務基本資料庫」，並以每年3月15日、10月15日為資料統計基準日。");
                CreateData.ExplainContextForPieChart.Add("2.本表公立大學包括臺北市立大學(臺北市立教育大學及臺北市立體育學院自102學年度起合併為臺北市立大學)；私立大學校院包括一般校院及宗教研修學院。另本表不包括國立空中大學及市立高雄市立空中大學。");
                CreateData.ExplainContextForPieChart.Add("3.數據經四捨五入取小數點第二位。");
                CreateData.ExplainContextForPieChart.Add("4.百分比代表該體系佔全體系之百分比。");

                CreateData.ExplainContextForCombineChart.Add("1.本表資料來源：「大學校院校務資料庫」及「技專校院校務基本資料庫」，並以每年3月15日、10月15日為資料統計基準日。");
                CreateData.ExplainContextForCombineChart.Add("2.本表公立大學包括臺北市立大學(臺北市立教育大學及臺北市立體育學院自102學年度起合併為臺北市立大學)；私立大學校院包括一般校院及宗教研修學院。另本表不包括國立空中大學及市立高雄市立空中大學。");
                CreateData.ExplainContextForCombineChart.Add("3.X軸代表學校體系；Y軸代表人數。");
                CreateData.ExplainContextForCombineChart.Add("4.折線圖中的數據等於，其正下方長條圖數值之總和。");

                CreateData.SqlTable = "SYS_RPT_TEACHER1";
                CreateData.SqlString = @"SELECT * FROM (
SELECT RM.YEAR,RM.SEMESTER,'Reg' AS UTYPE, U.UNIVERSITY_KIND AS UKIND,
CASE WHEN U.UNIVERSITY_KIND = 'Public' THEN '公立' ELSE '私立' END  + '大學校院' AS SCHOOL,
COUNT(T1.NAME) AS COUNT
,T1.ACTIVE
FROM SYS_RPT_TEACHER1 T1
INNER JOIN SYS_RPT_MST AS RM ON RM.RPT_MST_KEY = T1.RPT_MST_KEY
INNER JOIN SYS_B_UNIVERSITY U  ON T1.UNIVERSITY_KEY = U.UNIVERSITY_KEY
WHERE U.UNIVERSITY_TYPE IS NOT NULL AND U.UNIVERSITY_TYPE NOT IN ('Mil','Air') AND U.UNIVERSITY_TYPE IN ('Reg','Rel') AND T1.POSITION = 'Full' AND T1.CONTRACT_RANK IN ('教授', '副教授', '助理教授')
AND RM.ACTIVE = 'Y' AND U.ACTIVE = 'Y'
GROUP BY RM.YEAR,RM.SEMESTER,U.UNIVERSITY_KIND,T1.ACTIVE
UNION
SELECT RM.YEAR,RM.SEMESTER,'Tech' AS UTYPE, U.UNIVERSITY_KIND AS UKIND,
CASE WHEN U.UNIVERSITY_KIND = 'Public' THEN '公立' ELSE '私立' END  + '技專校院' AS SCHOOL,
COUNT(T1.NAME) AS COUNT
,T1.ACTIVE
FROM SYS_RPT_TEACHER1 T1
INNER JOIN SYS_RPT_MST AS RM ON RM.RPT_MST_KEY = T1.RPT_MST_KEY
INNER JOIN SYS_B_UNIVERSITY U  ON T1.UNIVERSITY_KEY = U.UNIVERSITY_KEY
WHERE U.UNIVERSITY_TYPE IS NOT NULL  AND U.UNIVERSITY_TYPE ='Tech' AND T1.POSITION = 'Full' AND T1.CONTRACT_RANK IN ('教授', '副教授', '助理教授')
AND RM.ACTIVE = 'Y' AND U.ACTIVE = 'Y'
GROUP BY RM.YEAR,RM.SEMESTER,U.UNIVERSITY_KIND,T1.ACTIVE) A
ORDER BY A.YEAR, A.SEMESTER, UKIND DESC, UTYPE";
                CreateData.ShowCheckBox.Add("YEAR");
                CreateData.ShowCheckBox.Add("SEMESTER");
                CreateData.Unit = "人數";
                CreateData.LineChartTitle = "專任助理教授以上情形統計表";
                CreateData.BarChartTitle = "專任助理教授以上情形統計表";
                CreateData.PieChartTitle = "專任助理教授以上情形統計表";
                CreateData.CombineChartTitle = "專任助理教授以上情形統計表";
                CreateData.L2BarChartTitle = "以最高學位統計";
                CreateData.L2PieChartTitle = "以性別統計";

                Data = CreateData;
            }

            public ChartSchoolStaff2_1()
            {
                GetChartSchoolStaff2_1();
            }

            public static ChartSchoolStaff2_1 _DataSource;

            public static ChartSchoolStaff2_1 Parameters
            {
                get
                {
                    if (_DataSource == null)
                    {
                        _DataSource = new ChartSchoolStaff2_1();
                    }
                    return _DataSource;
                }
            }
        }

        #endregion 圖2.專任助理教授以上情形統計表

        #region 圖3.全國大專校院教師統計表(以聘書職級統計)

        public class ChartSchoolStaff3_1
        {
            public DataSourceFormat Data { get; set; }

            public void GetChartSchoolStaff3_1()
            {
                DataSourceFormat CreateData = new DataSourceFormat();
                CreateData.ChartEngName = "ChartSchoolStaff3_1";
                CreateData.ChartChgName = "教職類 - 圖3.全國大專校院教師統計表(以聘書職級統計)";
                CreateData.ExplainContext.Add("1.本表資料來源：「大學校院校務資料庫」及「技專校院校務基本資料庫」，並以每年3月15日、10月15日為資料統計基準日。");
                CreateData.ExplainContext.Add("2.本表公立大學包括臺北市立大學(臺北市立教育大學及臺北市立體育學院自102學年度起合併為臺北市立大學)；私立大學校院包括一般校院及宗教研修學院。另本表不包括國立空中大學及市立高雄市立空中大學。");

                CreateData.ExplainContextForLineChart.Add("1.本表資料來源：「大學校院校務資料庫」及「技專校院校務基本資料庫」，並以每年3月15日、10月15日為資料統計基準日。");
                CreateData.ExplainContextForLineChart.Add("2.本表公立大學包括臺北市立大學(臺北市立教育大學及臺北市立體育學院自102學年度起合併為臺北市立大學)；私立大學校院包括一般校院及宗教研修學院。另本表不包括國立空中大學及市立高雄市立空中大學。");
                CreateData.ExplainContextForLineChart.Add("3.X軸代表時間；Y軸代表人數。");
                CreateData.ExplainContextForLineChart.Add("4.數據經四捨五入取小數點第二位。");

                CreateData.ExplainContextForBarChart.Add("1.本表資料來源：「大學校院校務資料庫」及「技專校院校務基本資料庫」，並以每年3月15日、10月15日為資料統計基準日。");
                CreateData.ExplainContextForBarChart.Add("2.本表公立大學包括臺北市立大學(臺北市立教育大學及臺北市立體育學院自102學年度起合併為臺北市立大學)；私立大學校院包括一般校院及宗教研修學院。另本表不包括國立空中大學及市立高雄市立空中大學。");
                CreateData.ExplainContextForBarChart.Add("3.X軸代表聘書職級；Y軸代表人數。");
                CreateData.ExplainContextForBarChart.Add("4.數據經四捨五入取小數點第二位。");
                CreateData.ExplainContextForBarChart.Add("5.百分比代表該體系佔全體系之百分比。");

                CreateData.ExplainContextForPieChart.Add("1.本表資料來源：「大學校院校務資料庫」及「技專校院校務基本資料庫」，並以每年3月15日、10月15日為資料統計基準日。");
                CreateData.ExplainContextForPieChart.Add("2.本表公立大學包括臺北市立大學(臺北市立教育大學及臺北市立體育學院自102學年度起合併為臺北市立大學)；私立大學校院包括一般校院及宗教研修學院。另本表不包括國立空中大學及市立高雄市立空中大學。");
                CreateData.ExplainContextForPieChart.Add("3.數據經四捨五入取小數點第二位。");
                CreateData.ExplainContextForPieChart.Add("4.百分比代表該體系佔全體系之百分比。");

                CreateData.ExplainContextForCombineChart.Add("1.本表資料來源：「大學校院校務資料庫」及「技專校院校務基本資料庫」，並以每年3月15日、10月15日為資料統計基準日。");
                CreateData.ExplainContextForCombineChart.Add("2.本表公立大學包括臺北市立大學(臺北市立教育大學及臺北市立體育學院自102學年度起合併為臺北市立大學)；私立大學校院包括一般校院及宗教研修學院。另本表不包括國立空中大學及市立高雄市立空中大學。");
                CreateData.ExplainContextForCombineChart.Add("3.X軸代表聘書職級；Y軸代表人數。");
                CreateData.ExplainContextForCombineChart.Add("4.折線圖中的數據等於，其正下方長條圖數值之總和。");

                CreateData.SqlTable = "SYS_RPT_TEACHER1";
                CreateData.SqlString = @"SELECT * FROM (
SELECT RM.YEAR,RM.SEMESTER,
S2.DATA_NAME AS SCHOOL,
COUNT(T1.NAME) AS COUNT
,T1.ACTIVE
FROM SYS_RPT_TEACHER1 T1
INNER JOIN SYS_RPT_MST AS RM ON RM.RPT_MST_KEY = T1.RPT_MST_KEY
INNER JOIN SYS_B_UNIVERSITY U  ON T1.UNIVERSITY_KEY = U.UNIVERSITY_KEY
INNER JOIN SSYS_COMBOBOX_LIST S2 ON T1.CONTRACT_RANK = S2.DATA_NAME AND S2.DATA_TYPE = 'RANK'
WHERE U.UNIVERSITY_TYPE IS NOT NULL AND U.UNIVERSITY_TYPE NOT IN ('Mil','Air') AND U.UNIVERSITY_TYPE IN ('Reg','Rel','Tech')
AND RM.ACTIVE = 'Y' AND U.ACTIVE = 'Y' AND S2.ACTIVE = 'Y'
GROUP BY RM.YEAR,RM.SEMESTER,S2.DATA_NAME,T1.ACTIVE
) A
ORDER BY A.YEAR, A.SEMESTER,
(CASE SCHOOL
WHEN '教授' THEN '01'
WHEN '副教授' THEN '02'
WHEN '助理教授' THEN '03'
WHEN '講師' THEN '04'
WHEN '86年03月21日前之助教' THEN '04'
ELSE '99'
END)";
                CreateData.ShowCheckBox.Add("YEAR");
                CreateData.ShowCheckBox.Add("SEMESTER");
                CreateData.Unit = "人數";
                CreateData.LineChartTitle = "全國大專校院教師統計表(以聘書職級統計)";
                CreateData.BarChartTitle = "全國大專校院教師統計表(以聘書職級統計)";
                CreateData.PieChartTitle = "全國大專校院教師統計表(以聘書職級統計)";
                CreateData.CombineChartTitle = "全國大專校院教師統計表(以聘書職級統計)";
                CreateData.L2BarChartTitle = "以最高學位統計";
                CreateData.L2PieChartTitle = "以性別統計";
                CreateData.L1BarNSeries = true;

                Data = CreateData;
            }

            public ChartSchoolStaff3_1()
            {
                GetChartSchoolStaff3_1();
            }

            public static ChartSchoolStaff3_1 _DataSource;

            public static ChartSchoolStaff3_1 Parameters
            {
                get
                {
                    if (_DataSource == null)
                    {
                        _DataSource = new ChartSchoolStaff3_1();
                    }
                    return _DataSource;
                }
            }
        }

        #endregion 圖3.全國大專校院教師統計表(以聘書職級統計)

        #region 圖4.全國大專校院教師統計表(以學位統計)

        public class ChartSchoolStaff4_1
        {
            public DataSourceFormat Data { get; set; }

            public void GetChartSchoolStaff4_1()
            {
                DataSourceFormat CreateData = new DataSourceFormat();
                CreateData.ChartEngName = "ChartSchoolStaff4_1";
                CreateData.ChartChgName = "教職類 - 圖4.全國大專校院教師統計表(以學位統計)";
                CreateData.ExplainContext.Add("1.本表資料來源：「大學校院校務資料庫」及「技專校院校務基本資料庫」，並以每年3月15日、10月15日為資料統計基準日。");
                CreateData.ExplainContext.Add("2.本表公立大學包括臺北市立大學(臺北市立教育大學及臺北市立體育學院自102學年度起合併為臺北市立大學)；私立大學校院包括一般校院及宗教研修學院。另本表不包括國立空中大學及市立高雄市立空中大學。");

                CreateData.ExplainContextForLineChart.Add("1.本表資料來源：「大學校院校務資料庫」及「技專校院校務基本資料庫」，並以每年3月15日、10月15日為資料統計基準日。");
                CreateData.ExplainContextForLineChart.Add("2.本表公立大學包括臺北市立大學(臺北市立教育大學及臺北市立體育學院自102學年度起合併為臺北市立大學)；私立大學校院包括一般校院及宗教研修學院。另本表不包括國立空中大學及市立高雄市立空中大學。");
                CreateData.ExplainContextForLineChart.Add("3.X軸代表時間；Y軸代表人數。");
                CreateData.ExplainContextForLineChart.Add("4.數據經四捨五入取小數點第二位。");

                CreateData.ExplainContextForBarChart.Add("1.本表資料來源：「大學校院校務資料庫」及「技專校院校務基本資料庫」，並以每年3月15日、10月15日為資料統計基準日。");
                CreateData.ExplainContextForBarChart.Add("2.本表公立大學包括臺北市立大學(臺北市立教育大學及臺北市立體育學院自102學年度起合併為臺北市立大學)；私立大學校院包括一般校院及宗教研修學院。另本表不包括國立空中大學及市立高雄市立空中大學。");
                CreateData.ExplainContextForBarChart.Add("3.X軸代表學位；Y軸代表人數。");
                CreateData.ExplainContextForBarChart.Add("4.數據經四捨五入取小數點第二位。");
                CreateData.ExplainContextForBarChart.Add("5.百分比代表該體系佔全體系之百分比。");

                CreateData.ExplainContextForPieChart.Add("1.本表資料來源：「大學校院校務資料庫」及「技專校院校務基本資料庫」，並以每年3月15日、10月15日為資料統計基準日。");
                CreateData.ExplainContextForPieChart.Add("2.本表公立大學包括臺北市立大學(臺北市立教育大學及臺北市立體育學院自102學年度起合併為臺北市立大學)；私立大學校院包括一般校院及宗教研修學院。另本表不包括國立空中大學及市立高雄市立空中大學。");
                CreateData.ExplainContextForPieChart.Add("3.數據經四捨五入取小數點第二位。");
                CreateData.ExplainContextForPieChart.Add("4.百分比代表該體系佔全體系之百分比。");

                CreateData.ExplainContextForCombineChart.Add("1.本表資料來源：「大學校院校務資料庫」及「技專校院校務基本資料庫」，並以每年3月15日、10月15日為資料統計基準日。");
                CreateData.ExplainContextForCombineChart.Add("2.本表公立大學包括臺北市立大學(臺北市立教育大學及臺北市立體育學院自102學年度起合併為臺北市立大學)；私立大學校院包括一般校院及宗教研修學院。另本表不包括國立空中大學及市立高雄市立空中大學。");
                CreateData.ExplainContextForCombineChart.Add("3.X軸代表學位；Y軸代表人數。");
                CreateData.ExplainContextForCombineChart.Add("4.折線圖中的數據等於，其正下方長條圖數值之總和。");

                CreateData.SqlTable = "SYS_RPT_TEACHER1";
                CreateData.SqlString = @"SELECT YEAR,SEMESTER,SCHOOL,SUM(COUNT)AS COUNT, ACTIVE FROM (
SELECT RM.YEAR,RM.SEMESTER,
CASE T1.HIGHEST_DEGREE WHEN '其他(非前述中之學歷者，請一律填寫其他)' THEN '其他' ELSE T1.HIGHEST_DEGREE END AS SCHOOL,
COUNT(T1.NAME) AS COUNT
, T1.ACTIVE
FROM SYS_RPT_TEACHER1 T1
INNER JOIN SYS_RPT_MST AS RM ON RM.RPT_MST_KEY = T1.RPT_MST_KEY
INNER JOIN SYS_B_UNIVERSITY U  ON T1.UNIVERSITY_KEY = U.UNIVERSITY_KEY
WHERE U.UNIVERSITY_TYPE IS NOT NULL AND U.UNIVERSITY_TYPE NOT IN ('Mil','Air') AND U.UNIVERSITY_TYPE IN ('Reg','Rel','Tech')
AND RM.ACTIVE = 'Y' AND U.ACTIVE = 'Y'
GROUP BY RM.YEAR,RM.SEMESTER,T1.HIGHEST_DEGREE, T1.ACTIVE
) A
GROUP BY YEAR,SEMESTER,SCHOOL,ACTIVE
ORDER BY A.YEAR, A.SEMESTER,
(CASE SCHOOL
WHEN '博士' THEN '01'
WHEN '碩士' THEN '02'
WHEN '學士' THEN '03'
WHEN '專科' THEN '04'
ELSE '99'
END)";
                CreateData.ShowCheckBox.Add("YEAR");
                CreateData.ShowCheckBox.Add("SEMESTER");
                CreateData.Unit = "人數";
                CreateData.LineChartTitle = "全國大專校院教師統計表(以學位統計)";
                CreateData.BarChartTitle = "全國大專校院教師統計表(以學位統計)";
                CreateData.PieChartTitle = "全國大專校院教師統計表(以學位統計)";
                CreateData.CombineChartTitle = "全國大專校院教師統計表(以學位統計)";
                CreateData.L2BarChartTitle = "以聘書職級統計";
                CreateData.L2PieChartTitle = "以性別統計";
                CreateData.L1BarNSeries = true;

                Data = CreateData;
            }

            public ChartSchoolStaff4_1()
            {
                GetChartSchoolStaff4_1();
            }

            public static ChartSchoolStaff4_1 _DataSource;

            public static ChartSchoolStaff4_1 Parameters
            {
                get
                {
                    if (_DataSource == null)
                    {
                        _DataSource = new ChartSchoolStaff4_1();
                    }
                    return _DataSource;
                }
            }
        }

        #endregion 圖4.全國大專校院教師統計表(以學位統計)

        #region 圖5.全國大專校院教師統計表(以專兼任統計)

        public class ChartSchoolStaff5_1
        {
            public DataSourceFormat Data { get; set; }

            public void GetChartSchoolStaff5_1()
            {
                DataSourceFormat CreateData = new DataSourceFormat();
                CreateData.ChartEngName = "ChartSchoolStaff5_1";
                CreateData.ChartChgName = "教職類 - 圖5.全國大專校院教師統計表(以專兼任統計)";
                CreateData.ExplainContext.Add("1.本表資料來源：「大學校院校務資料庫」及「技專校院校務基本資料庫」，並以每年3月15日、10月15日為資料統計基準日。");
                CreateData.ExplainContext.Add("2.本表公立大學包括臺北市立大學(臺北市立教育大學及臺北市立體育學院自102學年度起合併為臺北市立大學)；私立大學校院包括一般校院及宗教研修學院。另本表不包括國立空中大學及市立高雄市立空中大學。");

                CreateData.ExplainContextForLineChart.Add("1.本表資料來源：「大學校院校務資料庫」及「技專校院校務基本資料庫」，並以每年3月15日、10月15日為資料統計基準日。");
                CreateData.ExplainContextForLineChart.Add("2.本表公立大學包括臺北市立大學(臺北市立教育大學及臺北市立體育學院自102學年度起合併為臺北市立大學)；私立大學校院包括一般校院及宗教研修學院。另本表不包括國立空中大學及市立高雄市立空中大學。");
                CreateData.ExplainContextForLineChart.Add("3.X軸代表時間；Y軸代表人數。");
                CreateData.ExplainContextForLineChart.Add("4.數據經四捨五入取小數點第二位。");

                CreateData.ExplainContextForBarChart.Add("1.本表資料來源：「大學校院校務資料庫」及「技專校院校務基本資料庫」，並以每年3月15日、10月15日為資料統計基準日。");
                CreateData.ExplainContextForBarChart.Add("2.本表公立大學包括臺北市立大學(臺北市立教育大學及臺北市立體育學院自102學年度起合併為臺北市立大學)；私立大學校院包括一般校院及宗教研修學院。另本表不包括國立空中大學及市立高雄市立空中大學。");
                CreateData.ExplainContextForBarChart.Add("3.X軸代表專兼任；Y軸代表人數。");
                CreateData.ExplainContextForBarChart.Add("4.數據經四捨五入取小數點第二位。");
                CreateData.ExplainContextForBarChart.Add("5.百分比代表該體系佔全體系之百分比。");

                CreateData.ExplainContextForPieChart.Add("1.本表資料來源：「大學校院校務資料庫」及「技專校院校務基本資料庫」，並以每年3月15日、10月15日為資料統計基準日。");
                CreateData.ExplainContextForPieChart.Add("2.本表公立大學包括臺北市立大學(臺北市立教育大學及臺北市立體育學院自102學年度起合併為臺北市立大學)；私立大學校院包括一般校院及宗教研修學院。另本表不包括國立空中大學及市立高雄市立空中大學。");
                CreateData.ExplainContextForPieChart.Add("3.數據經四捨五入取小數點第二位。");
                CreateData.ExplainContextForPieChart.Add("4.百分比代表該體系佔全體系之百分比。");

                CreateData.ExplainContextForCombineChart.Add("1.本表資料來源：「大學校院校務資料庫」及「技專校院校務基本資料庫」，並以每年3月15日、10月15日為資料統計基準日。");
                CreateData.ExplainContextForCombineChart.Add("2.本表公立大學包括臺北市立大學(臺北市立教育大學及臺北市立體育學院自102學年度起合併為臺北市立大學)；私立大學校院包括一般校院及宗教研修學院。另本表不包括國立空中大學及市立高雄市立空中大學。");
                CreateData.ExplainContextForCombineChart.Add("3.X軸代表專兼任；Y軸代表人數。");
                CreateData.ExplainContextForCombineChart.Add("4.折線圖中的數據等於，其正下方長條圖數值之總和。");

                CreateData.SqlTable = "SYS_RPT_TEACHER1";
                CreateData.SqlString = @"SELECT * FROM (
SELECT RM.YEAR,RM.SEMESTER,SL3.DATA_NAME AS SCHOOL,COUNT(T1.NAME) AS COUNT, T1.ACTIVE
FROM SYS_RPT_TEACHER1 T1
INNER JOIN SYS_RPT_MST AS RM ON RM.RPT_MST_KEY = T1.RPT_MST_KEY
INNER JOIN SYS_B_UNIVERSITY U  ON T1.UNIVERSITY_KEY = U.UNIVERSITY_KEY
INNER JOIN SSYS_COMBOBOX_LIST AS SL3 ON SL3.DATA_ID = T1.POSITION AND SL3.DATA_TYPE = 'WORK_TYPE'
WHERE U.UNIVERSITY_TYPE IS NOT NULL AND U.UNIVERSITY_TYPE NOT IN ('Mil','Air') AND U.UNIVERSITY_TYPE IN ('Reg','Rel','Tech')
AND RM.ACTIVE = 'Y' AND U.ACTIVE = 'Y' AND SL3.ACTIVE = 'Y'
GROUP BY RM.YEAR,RM.SEMESTER,SL3.DATA_NAME,T1.ACTIVE
) A
ORDER BY A.YEAR, A.SEMESTER,SCHOOL desc";
                CreateData.ShowCheckBox.Add("YEAR");
                CreateData.ShowCheckBox.Add("SEMESTER");
                CreateData.Unit = "人數";
                CreateData.LineChartTitle = "全國大專校院教師統計表(以專兼任統計)";
                CreateData.BarChartTitle = "全國大專校院教師統計表(以專兼任統計)";
                CreateData.PieChartTitle = "全國大專校院教師統計表(以專兼任統計)";
                CreateData.CombineChartTitle = "全國大專校院教師統計表(以專兼任統計)";
                CreateData.L2BarChartTitle = "以最高學位統計";
                CreateData.L2PieChartTitle = "以性別統計";
                CreateData.L1BarNSeries = true;

                Data = CreateData;
            }

            public ChartSchoolStaff5_1()
            {
                GetChartSchoolStaff5_1();
            }

            public static ChartSchoolStaff5_1 _DataSource;

            public static ChartSchoolStaff5_1 Parameters
            {
                get
                {
                    if (_DataSource == null)
                    {
                        _DataSource = new ChartSchoolStaff5_1();
                    }
                    return _DataSource;
                }
            }
        }

        #endregion 圖5.全國大專校院教師統計表(以專兼任統計)

        #region 圖6.職技人員統計表

        public class ChartSchoolStaff7_1
        {
            public DataSourceFormat Data { get; set; }

            public void GetChartSchoolStaff7_1()
            {
                DataSourceFormat CreateData = new DataSourceFormat();
                CreateData.ChartEngName = "ChartSchoolStaff7_1";
                CreateData.ChartChgName = "教職類 - 圖6.職技人員統計表";
                CreateData.ExplainContext.Add("1.資料統計時間：配合【大學校院校務資料庫】之「職1.職技人員表」及【教育部統計處】之「表2-1.職員、警衛、工友人數統計」蒐集時間（每年10月15日）統計。");
                CreateData.ExplainContext.Add("2.本表公立大學包括臺北市立大學(臺北市立教育大學及臺北市立體育學院自102學年度起合併為臺北市立大學)；私立大學校院包括一般校院及宗教研修學院。另本表不包括國立空中大學及市立高雄市立空中大學。");

                CreateData.ExplainContextForLineChart.Add("1.資料統計時間：配合【大學校院校務資料庫】之「職1.職技人員表」及【教育部統計處】之「表2-1.職員、警衛、工友人數統計」蒐集時間（每年10月15日）統計。");
                CreateData.ExplainContextForLineChart.Add("2.本表公立大學包括臺北市立大學(臺北市立教育大學及臺北市立體育學院自102學年度起合併為臺北市立大學)；私立大學校院包括一般校院及宗教研修學院。另本表不包括國立空中大學及市立高雄市立空中大學。");
                CreateData.ExplainContextForLineChart.Add("3.X軸代表時間；Y軸代表人數。");
                CreateData.ExplainContextForLineChart.Add("4.數據經四捨五入取小數點第二位。");

                CreateData.ExplainContextForBarChart.Add("1.資料統計時間：配合【大學校院校務資料庫】之「職1.職技人員表」及【教育部統計處】之「表2-1.職員、警衛、工友人數統計」蒐集時間（每年10月15日）統計。");
                CreateData.ExplainContextForBarChart.Add("2.本表公立大學包括臺北市立大學(臺北市立教育大學及臺北市立體育學院自102學年度起合併為臺北市立大學)；私立大學校院包括一般校院及宗教研修學院。另本表不包括國立空中大學及市立高雄市立空中大學。");
                CreateData.ExplainContextForBarChart.Add("3.X軸代表專兼任；Y軸代表人數。");
                CreateData.ExplainContextForBarChart.Add("4.數據經四捨五入取小數點第二位。");
                CreateData.ExplainContextForBarChart.Add("5.百分比代表該體系佔全體系之百分比。");

                CreateData.ExplainContextForPieChart.Add("1.資料統計時間：配合【大學校院校務資料庫】之「職1.職技人員表」及【教育部統計處】之「表2-1.職員、警衛、工友人數統計」蒐集時間（每年10月15日）統計。");
                CreateData.ExplainContextForPieChart.Add("2.本表公立大學包括臺北市立大學(臺北市立教育大學及臺北市立體育學院自102學年度起合併為臺北市立大學)；私立大學校院包括一般校院及宗教研修學院。另本表不包括國立空中大學及市立高雄市立空中大學。");
                CreateData.ExplainContextForPieChart.Add("3.數據經四捨五入取小數點第二位。");
                CreateData.ExplainContextForPieChart.Add("4.百分比代表該體系佔全體系之百分比。");

                CreateData.ExplainContextForCombineChart.Add("1.資料統計時間：配合【大學校院校務資料庫】之「職1.職技人員表」及【教育部統計處】之「表2-1.職員、警衛、工友人數統計」蒐集時間（每年10月15日）統計。");
                CreateData.ExplainContextForCombineChart.Add("2.本表公立大學包括臺北市立大學(臺北市立教育大學及臺北市立體育學院自102學年度起合併為臺北市立大學)；私立大學校院包括一般校院及宗教研修學院。另本表不包括國立空中大學及市立高雄市立空中大學。");
                CreateData.ExplainContextForCombineChart.Add("3.X軸代表專兼任；Y軸代表人數。");
                CreateData.ExplainContextForCombineChart.Add("4.折線圖中的數據等於，其正下方長條圖數值之總和。");

                CreateData.SqlTable = "SYS_RPT_JOB1";
                CreateData.SqlString = @"SELECT
*
FROM (
SELECT RM.YEAR,RM.SEMESTER,'Reg' AS UTYPE, U.UNIVERSITY_KIND AS UKIND,
CASE WHEN U.UNIVERSITY_KIND = 'Public' THEN '公立' ELSE '私立' END  + '大學校院' AS SCHOOL,
SUM(J1.COUNT) AS COUNT
,J1.ACTIVE
FROM SYS_RPT_JOB1 J1
INNER JOIN SYS_RPT_MST AS RM ON RM.RPT_MST_KEY = J1.RPT_MST_KEY
INNER JOIN SYS_B_UNIVERSITY U  ON J1.UNIVERSITY_KEY = U.UNIVERSITY_KEY
WHERE U.UNIVERSITY_TYPE IS NOT NULL AND U.UNIVERSITY_TYPE NOT IN ('Mil','Air') AND U.UNIVERSITY_TYPE IN ('Reg','Rel') and j1.JOB_TYPE <> '職員'
AND RM.ACTIVE = 'Y' AND U.ACTIVE = 'Y'
GROUP BY RM.YEAR,RM.SEMESTER,U.UNIVERSITY_KIND,J1.ACTIVE
UNION
SELECT RM.YEAR,RM.SEMESTER,'Tech' AS UTYPE, U.UNIVERSITY_KIND AS UKIND,
CASE WHEN U.UNIVERSITY_KIND = 'Public' THEN '公立' ELSE '私立' END  + '技專校院' AS SCHOOL,
SUM(J1.COUNT) AS COUNT
,J1.ACTIVE
FROM SYS_RPT_JOB1 J1
INNER JOIN SYS_RPT_MST AS RM ON RM.RPT_MST_KEY = J1.RPT_MST_KEY
INNER JOIN SYS_B_UNIVERSITY U  ON J1.UNIVERSITY_KEY = U.UNIVERSITY_KEY
WHERE U.UNIVERSITY_TYPE IS NOT NULL  AND U.UNIVERSITY_TYPE ='Tech' and j1.JOB_TYPE <> '職員'
AND RM.ACTIVE = 'Y' AND U.ACTIVE = 'Y'
GROUP BY RM.YEAR,RM.SEMESTER,U.UNIVERSITY_KIND,J1.ACTIVE) A
ORDER BY A.YEAR, A.SEMESTER, UKIND DESC, UTYPE";
                CreateData.ShowCheckBox.Add("YEAR");
                CreateData.Unit = "人數";
                CreateData.LineChartTitle = "職技人員統計表";
                CreateData.BarChartTitle = "職技人員統計表";
                CreateData.PieChartTitle = "職技人員統計表";
                CreateData.CombineChartTitle = "職技人員統計表";
                CreateData.L2BarChartTitle = "以類別統計";
                CreateData.L2PieChartTitle = "以性別統計";

                Data = CreateData;
            }

            public ChartSchoolStaff7_1()
            {
                GetChartSchoolStaff7_1();
            }

            public static ChartSchoolStaff7_1 _DataSource;

            public static ChartSchoolStaff7_1 Parameters
            {
                get
                {
                    if (_DataSource == null)
                    {
                        _DataSource = new ChartSchoolStaff7_1();
                    }
                    return _DataSource;
                }
            }
        }

        #endregion 圖6.職技人員統計表

        #region 圖7.輔導人員統計表

        public class ChartSchoolStaff8_1
        {
            public DataSourceFormat Data { get; set; }

            public void GetChartSchoolStaff8_1()
            {
                DataSourceFormat CreateData = new DataSourceFormat();
                CreateData.ChartEngName = "ChartSchoolStaff8_1";
                CreateData.ChartChgName = "教職類 - 圖7.輔導人員統計表";
                CreateData.ExplainContext.Add("1.本表資料來源：「大學校院校務資料庫」及「技專校院校務基本資料庫」，並以每年3月、10月統計前一學期資料。");
                CreateData.ExplainContext.Add("2.本表公立大學包括臺北市立大學(臺北市立教育大學及臺北市立體育學院自102學年度起合併為臺北市立大學)；私立大學校院包括一般校院及宗教研修學院。另本表不包括國立空中大學及市立高雄市立空中大學。");

                CreateData.ExplainContextForLineChart.Add("1.本表資料來源：「大學校院校務資料庫」及「技專校院校務基本資料庫」，並以每年3月、10月統計前一學期資料。");
                CreateData.ExplainContextForLineChart.Add("2.本表公立大學包括臺北市立大學(臺北市立教育大學及臺北市立體育學院自102學年度起合併為臺北市立大學)；私立大學校院包括一般校院及宗教研修學院。另本表不包括國立空中大學及市立高雄市立空中大學。");
                CreateData.ExplainContextForLineChart.Add("3.X軸代表時間；Y軸代表人數。");

                CreateData.ExplainContextForBarChart.Add("1.本表資料來源：「大學校院校務資料庫」及「技專校院校務基本資料庫」，並以每年3月、10月統計前一學期資料。");
                CreateData.ExplainContextForBarChart.Add("2.本表公立大學包括臺北市立大學(臺北市立教育大學及臺北市立體育學院自102學年度起合併為臺北市立大學)；私立大學校院包括一般校院及宗教研修學院。另本表不包括國立空中大學及市立高雄市立空中大學。");
                CreateData.ExplainContextForBarChart.Add("3.X軸代表專兼任；Y軸代表人數。");
                CreateData.ExplainContextForBarChart.Add("4.百分比代表該體系佔全體系之百分比。");

                CreateData.ExplainContextForPieChart.Add("1.本表資料來源：「大學校院校務資料庫」及「技專校院校務基本資料庫」，並以每年3月、10月統計前一學期資料。");
                CreateData.ExplainContextForPieChart.Add("2.本表公立大學包括臺北市立大學(臺北市立教育大學及臺北市立體育學院自102學年度起合併為臺北市立大學)；私立大學校院包括一般校院及宗教研修學院。另本表不包括國立空中大學及市立高雄市立空中大學。");
                CreateData.ExplainContextForPieChart.Add("3.百分比代表該體系佔全體系之百分比。");

                CreateData.ExplainContextForCombineChart.Add("1.本表資料來源：「大學校院校務資料庫」及「技專校院校務基本資料庫」，並以每年3月、10月統計前一學期資料。");
                CreateData.ExplainContextForCombineChart.Add("2.本表公立大學包括臺北市立大學(臺北市立教育大學及臺北市立體育學院自102學年度起合併為臺北市立大學)；私立大學校院包括一般校院及宗教研修學院。另本表不包括國立空中大學及市立高雄市立空中大學。");
                CreateData.ExplainContextForCombineChart.Add("3.X軸代表專兼任；Y軸代表人數。");
                CreateData.ExplainContextForCombineChart.Add("4.折線圖中的數據等於，其正下方長條圖數值之總和。");

                CreateData.SqlTable = "SYS_RPT_EMPLOYMENT_COUNSELOR";
                CreateData.SqlString = @"SELECT
YEAR,SEMESTER, UKIND, UTYPE
,D_1_COUNT+D_2_COUNT AS SCHOOL
,SUM(ISNULL(COUNSELOR,0))+SUM(ISNULL(EMPLOYMENT_COUNSELOR,0)) AS COUNT
,ACTIVE
FROM
(		
	select
	RM.YEAR,RM.SEMESTER, U.UNIVERSITY_KIND AS UKIND, CASE WHEN U.UNIVERSITY_TYPE = 'Rel' then 'Reg' else U.UNIVERSITY_TYPE end AS UTYPE
	,case when SL3.DATA_NAME = '公立(含市立)' then '公立' else SL3.DATA_NAME END AS D_1_COUNT
	,case when SL4.DATA_NAME = '宗教研修學院' then '大學校院' else SL4.DATA_NAME end AS D_2_COUNT
	,SUM(COUNSELOR) AS COUNSELOR
	,SUM(EMPLOYMENT_COUNSELOR) AS EMPLOYMENT_COUNSELOR	
	,J4.ACTIVE
	from SYS_RPT_EMPLOYMENT_COUNSELOR J4
	JOIN SYS_B_UNIVERSITY U ON U.UNIVERSITY_KEY=J4.UNIVERSITY_KEY
	JOIN SYS_RPT_MST AS RM ON RM.RPT_MST_KEY = J4.RPT_MST_KEY
	JOIN SSYS_COMBOBOX_LIST SL3 ON UPPER(U.UNIVERSITY_KIND) = SL3.DATA_ID AND SL3.DATA_TYPE = 'BUILD_TYPE'
	JOIN SSYS_COMBOBOX_LIST SL4 ON U.UNIVERSITY_TYPE = SL4.DATA_ID AND SL4.DATA_TYPE = 'UNIVERSITY_TYPE'
	JOIN SSYS_COMBOBOX_LIST SL5 ON j4.SERVICE_KIND= SL5.DATA_ID AND SL5.DATA_TYPE = 'WORK_TYPE'
	WHERE U.UNIVERSITY_TYPE NOT IN ('Mil','Air')
	group by
	RM.YEAR,RM.SEMESTER, U.UNIVERSITY_KIND, U.UNIVERSITY_TYPE,J4.ACTIVE,SL3.DATA_NAME
	,SL4.DATA_NAME	
)A1
GROUP BY
YEAR,SEMESTER, UKIND, UTYPE
,D_1_COUNT,D_2_COUNT,ACTIVE
ORDER BY YEAR,SEMESTER,UKIND DESC,UTYPE";
                CreateData.ShowCheckBox.Add("YEAR");
                CreateData.ShowCheckBox.Add("SEMESTER");
                CreateData.Unit = "人數";
                CreateData.LineChartTitle = "輔導人員統計表";
                CreateData.BarChartTitle = "輔導人員統計表";
                CreateData.PieChartTitle = "輔導人員統計表";
                CreateData.CombineChartTitle = "輔導人員統計表";
                CreateData.L2BarChartTitle = "以專兼任統計";
                CreateData.L2PieChartTitle = "以是否有專業證照統計";

                Data = CreateData;
            }

            public ChartSchoolStaff8_1()
            {
                GetChartSchoolStaff8_1();
            }

            public static ChartSchoolStaff8_1 _DataSource;

            public static ChartSchoolStaff8_1 Parameters
            {
                get
                {
                    if (_DataSource == null)
                    {
                        _DataSource = new ChartSchoolStaff8_1();
                    }
                    return _DataSource;
                }
            }
        }

        #endregion 圖7.輔導人員統計表

        #region 圖8.專任研究人員及博士後研究人員統計表

        public class ChartSchoolStaff9_1
        {
            public DataSourceFormat Data { get; set; }

            public void GetChartSchoolStaff9_1()
            {
                DataSourceFormat CreateData = new DataSourceFormat();
                CreateData.ChartEngName = "ChartSchoolStaff9_1";
                CreateData.ChartChgName = "教職類 - 圖8.專任研究人員及博士後研究人員統計表";
                CreateData.ExplainContext.Add("1.本表資料來源：「大學校院校務資料庫」及「技專校院校務基本資料庫」，並以每年3月15日、10月15日為資料統計基準日。");
                CreateData.ExplainContext.Add("2.本表公立大學包括臺北市立大學(臺北市立教育大學及臺北市立體育學院自102學年度起合併為臺北市立大學)；私立大學校院包括一般校院及宗教研修學院。另本表不包括國立空中大學及市立高雄市立空中大學。");

                CreateData.ExplainContextForLineChart.Add("1.本表資料來源：「大學校院校務資料庫」及「技專校院校務基本資料庫」，並以每年3月15日、10月15日為資料統計基準日。");
                CreateData.ExplainContextForLineChart.Add("2.本表公立大學包括臺北市立大學(臺北市立教育大學及臺北市立體育學院自102學年度起合併為臺北市立大學)；私立大學校院包括一般校院及宗教研修學院。另本表不包括國立空中大學及市立高雄市立空中大學。");
                CreateData.ExplainContextForLineChart.Add("3.X軸代表時間；Y軸代表人數。");

                CreateData.ExplainContextForBarChart.Add("1.本表資料來源：「大學校院校務資料庫」及「技專校院校務基本資料庫」，並以每年3月15日、10月15日為資料統計基準日。");
                CreateData.ExplainContextForBarChart.Add("2.本表公立大學包括臺北市立大學(臺北市立教育大學及臺北市立體育學院自102學年度起合併為臺北市立大學)；私立大學校院包括一般校院及宗教研修學院。另本表不包括國立空中大學及市立高雄市立空中大學。");
                CreateData.ExplainContextForBarChart.Add("3.X軸代表專兼任；Y軸代表人數。");
                CreateData.ExplainContextForBarChart.Add("4.百分比代表該體系佔全體系之百分比。");

                CreateData.ExplainContextForPieChart.Add("1.本表資料來源：「大學校院校務資料庫」及「技專校院校務基本資料庫」，並以每年3月15日、10月15日為資料統計基準日。");
                CreateData.ExplainContextForPieChart.Add("2.本表公立大學包括臺北市立大學(臺北市立教育大學及臺北市立體育學院自102學年度起合併為臺北市立大學)；私立大學校院包括一般校院及宗教研修學院。另本表不包括國立空中大學及市立高雄市立空中大學。");
                CreateData.ExplainContextForPieChart.Add("3.百分比代表該體系佔全體系之百分比。");

                CreateData.ExplainContextForCombineChart.Add("1.本表資料來源：「大學校院校務資料庫」及「技專校院校務基本資料庫」，並以每年3月15日、10月15日為資料統計基準日。");
                CreateData.ExplainContextForCombineChart.Add("2.本表公立大學包括臺北市立大學(臺北市立教育大學及臺北市立體育學院自102學年度起合併為臺北市立大學)；私立大學校院包括一般校院及宗教研修學院。另本表不包括國立空中大學及市立高雄市立空中大學。");
                CreateData.ExplainContextForCombineChart.Add("3.X軸代表專兼任；Y軸代表人數。");
                CreateData.ExplainContextForCombineChart.Add("4.折線圖中的數據等於，其正下方長條圖數值之總和。");

                CreateData.SqlTable = "SYS_RPT_JOB2";
                CreateData.SqlString = @"SELECT
YEAR,SEMESTER,UTYPE,UKIND
,SCHOOL + D_2_COUNT as SCHOOL
,SUM(ISNULL(D_6_COUNT,0) + ISNULL(D_7_COUNT,0)) AS COUNT
,ACTIVE
FROM
(
SELECT
RM.YEAR,RM.SEMESTER,UNIVERSITY_ID
, UNIVERSITY_KIND AS UKIND
, case when UNIVERSITY_TYPE = 'rel' then 'reg' else UNIVERSITY_TYPE end AS UTYPE 
, CASE WHEN U.UNIVERSITY_KIND = 'Public' THEN '公立' ELSE '私立' END  AS SCHOOL
, RESEARCH_LEVEL AS FILTER1,ISNULL(J2.IS_PAY,'') AS FILTER2
,SL.DATA_NAME AS D_1_COUNT
, case when SL2.DATA_NAME = '宗教研修學院' then '大學校院' else SL2.DATA_NAME END AS D_2_COUNT
, U.UNIVERSITY_NAME AS D_3_COUNT,
SL3.DATA_NAME AS D_4_COUNT,
CASE WHEN J2.IS_PAY = 'N' THEN '否' WHEN J2.IS_PAY = 'Y' THEN '是' ELSE '該期不蒐集' END AS D_5_COUNT,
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
YEAR,SEMESTER,UKIND,UTYPE,
SCHOOL,D_2_COUNT,ACTIVE
ORDER BY A.YEAR, A.SEMESTER, UKIND DESC, UTYPE";
                CreateData.ShowCheckBox.Add("YEAR");
                CreateData.ShowCheckBox.Add("SEMESTER");
                CreateData.Unit = "人數";
                CreateData.LineChartTitle = "專任研究人員及博士後研究人員統計表";
                CreateData.BarChartTitle = "專任研究人員及博士後研究人員統計表";
                CreateData.PieChartTitle = "專任研究人員及博士後研究人員統計表";
                CreateData.CombineChartTitle = "專任研究人員及博士後研究人員統計表";
                CreateData.L2BarChartTitle = "以等級統計";
                CreateData.L2PieChartTitle = "以性別統計";

                Data = CreateData;
            }

            public ChartSchoolStaff9_1()
            {
                GetChartSchoolStaff9_1();
            }

            public static ChartSchoolStaff9_1 _DataSource;

            public static ChartSchoolStaff9_1 Parameters
            {
                get
                {
                    if (_DataSource == null)
                    {
                        _DataSource = new ChartSchoolStaff9_1();
                    }
                    return _DataSource;
                }
            }
        }

        #endregion 圖8.專任研究人員及博士後研究人員統計表

        #endregion 教職類

        #region 研究類

        #region 圖1.專任教師獲頒榮譽獎項統計表

        public class ChartWholeYearResearch1_1
        {
            public DataSourceFormat Data { get; set; }

            public void GetChartWholeYearResearch1_1()
            {
                DataSourceFormat CreateData = new DataSourceFormat();
                CreateData.ChartEngName = "ChartWholeYearResearch1_1";
                CreateData.ChartChgName = "研究類 - 圖1.專任教師獲頒榮譽獎項統計表";
                CreateData.ExplainContext.Add("1.本表資料來源：「大學校院校務資料庫」及「技專校院校務基本資料庫」，並以每年3月統計前一年度資料。");
                CreateData.ExplainContext.Add("2.本表公立大學包括臺北市立大學(臺北市立教育大學及臺北市立體育學院自102學年度起合併為臺北市立大學)；私立大學校院包括一般校院及宗教研修學院。另本表不包括國立空中大學及市立高雄市立空中大學。");

                CreateData.ExplainContextForLineChart.Add("1.本表資料來源：「大學校院校務資料庫」及「技專校院校務基本資料庫」，並以每年3月統計前一年度資料。");
                CreateData.ExplainContextForLineChart.Add("2.本表公立大學包括臺北市立大學(臺北市立教育大學及臺北市立體育學院自102學年度起合併為臺北市立大學)；私立大學校院包括一般校院及宗教研修學院。另本表不包括國立空中大學及市立高雄市立空中大學。");
                CreateData.ExplainContextForLineChart.Add("3.X軸代表時間；Y軸代表人次。");

                CreateData.ExplainContextForBarChart.Add("1.本表資料來源：「大學校院校務資料庫」及「技專校院校務基本資料庫」，並以每年3月統計前一年度資料。");
                CreateData.ExplainContextForBarChart.Add("2.本表公立大學包括臺北市立大學(臺北市立教育大學及臺北市立體育學院自102學年度起合併為臺北市立大學)；私立大學校院包括一般校院及宗教研修學院。另本表不包括國立空中大學及市立高雄市立空中大學。");
                CreateData.ExplainContextForBarChart.Add("3.X軸代表學校體系；Y軸代表人次。");
                CreateData.ExplainContextForBarChart.Add("4.百分比代表該體系佔全體系之百分比。");

                CreateData.ExplainContextForPieChart.Add("1.本表資料來源：「大學校院校務資料庫」及「技專校院校務基本資料庫」，並以每年3月統計前一年度資料。");
                CreateData.ExplainContextForPieChart.Add("2.本表公立大學包括臺北市立大學(臺北市立教育大學及臺北市立體育學院自102學年度起合併為臺北市立大學)；私立大學校院包括一般校院及宗教研修學院。另本表不包括國立空中大學及市立高雄市立空中大學。");
                CreateData.ExplainContextForPieChart.Add("3.百分比代表該體系佔全體系之百分比。");

                CreateData.ExplainContextForCombineChart.Add("1.本表資料來源：「大學校院校務資料庫」及「技專校院校務基本資料庫」，並以每年3月統計前一年度資料。");
                CreateData.ExplainContextForCombineChart.Add("2.本表公立大學包括臺北市立大學(臺北市立教育大學及臺北市立體育學院自102學年度起合併為臺北市立大學)；私立大學校院包括一般校院及宗教研修學院。另本表不包括國立空中大學及市立高雄市立空中大學。");
                CreateData.ExplainContextForCombineChart.Add("3.X軸代表學校體系；Y軸代表人次。");
                CreateData.ExplainContextForCombineChart.Add("4.折線圖中的數據等於，其正下方長條圖數值之總和。");

                CreateData.SqlTable = "SYS_RPT_RESEARCH2";
                CreateData.SqlString = @"SELECT *
FROM
(
SELECT YEAR,SEMESTER,UKIND,'Reg' AS UTYPE,
CASE WHEN UKIND = 'Public' THEN '公立' ELSE '私立' END  + '大學校院' AS SCHOOL,
SUM(D_10_COUNT) AS COUNT
, R1.ACTIVE
FROM ResearchType_ForChartResearch1 R1
WHERE UTYPE IS NOT NULL AND UTYPE NOT IN ('Mil','Air') AND UTYPE IN ('Reg','Rel')
GROUP BY
YEAR,SEMESTER,UKIND, R1.ACTIVE
UNION
SELECT YEAR,SEMESTER,UKIND,'Tech' AS UTYPE,
CASE WHEN UKIND = 'Public' THEN '公立' ELSE '私立' END  + '技專校院' AS SCHOOL,
SUM(D_10_COUNT) AS COUNT
, R1.ACTIVE
FROM ResearchType_ForChartResearch1 R1
WHERE UTYPE IS NOT NULL AND UTYPE ='Tech'
GROUP BY
YEAR,SEMESTER,UKIND, R1.ACTIVE
) A
ORDER BY YEAR,SEMESTER, UKIND DESC, UTYPE";
                CreateData.ShowCheckBox.Add("YEAR");
                CreateData.Unit = "人次";
                CreateData.LineChartTitle = "專任教師獲頒榮譽獎項統計表";
                CreateData.BarChartTitle = "專任教師獲頒榮譽獎項統計表";
                CreateData.PieChartTitle = "專任教師獲頒榮譽獎項統計表";
                CreateData.CombineChartTitle = "專任教師獲頒榮譽獎項統計表";
                CreateData.L2BarChartTitle = "以獲獎類別統計";
                CreateData.L2PieChartTitle = "以地區性統計";

                Data = CreateData;
            }

            public ChartWholeYearResearch1_1()
            {
                GetChartWholeYearResearch1_1();
            }

            public static ChartWholeYearResearch1_1 _DataSource;

            public static ChartWholeYearResearch1_1 Parameters
            {
                get
                {
                    if (_DataSource == null)
                    {
                        _DataSource = new ChartWholeYearResearch1_1();
                    }
                    return _DataSource;
                }
            }
        }

        #endregion 圖1.專任教師獲頒榮譽獎項統計表

        #region 圖2.專任教師承接學術研究計畫經費統計表

        public class ChartWholeYearResearch2_1
        {
            public DataSourceFormat Data { get; set; }

            public void GetChartWholeYearResearch2_1()
            {
                DataSourceFormat CreateData = new DataSourceFormat();
                CreateData.ChartEngName = "ChartWholeYearResearch2_1";
                CreateData.ChartChgName = "研究類 - 圖2.專任教師承接學術研究計畫經費統計表";
                CreateData.ExplainContext.Add("1.本表資料來源：「大學校院校務資料庫」及「技專校院校務基本資料庫」，並以每年3月統計前一年度資料。");
                CreateData.ExplainContext.Add("2.本表公立大學包括臺北市立大學(臺北市立教育大學及臺北市立體育學院自102學年度起合併為臺北市立大學)；私立大學校院包括一般校院及宗教研修學院。另本表不包括國立空中大學及市立高雄市立空中大學。");
                //CreateData.ExplainContext.Add("3.本表各圖數據皆經四捨五入運算，與實際金額略有誤差");

                CreateData.ExplainContextForLineChart.Add("1.本表資料來源：「大學校院校務資料庫」及「技專校院校務基本資料庫」，並以每年3月統計前一年度資料。");
                CreateData.ExplainContextForLineChart.Add("2.本表公立大學包括臺北市立大學(臺北市立教育大學及臺北市立體育學院自102學年度起合併為臺北市立大學)；私立大學校院包括一般校院及宗教研修學院。另本表不包括國立空中大學及市立高雄市立空中大學。");
                CreateData.ExplainContextForLineChart.Add("3.X軸代表時間；Y軸代表金額。");
                CreateData.ExplainContextForLineChart.Add("4.數據經四捨五入取小數點第二位。");

                CreateData.ExplainContextForBarChart.Add("1.本表資料來源：「大學校院校務資料庫」及「技專校院校務基本資料庫」，並以每年3月統計前一年度資料。");
                CreateData.ExplainContextForBarChart.Add("2.本表公立大學包括臺北市立大學(臺北市立教育大學及臺北市立體育學院自102學年度起合併為臺北市立大學)；私立大學校院包括一般校院及宗教研修學院。另本表不包括國立空中大學及市立高雄市立空中大學。");
                CreateData.ExplainContextForBarChart.Add("3.X軸代表學校體系；Y軸代表金額。");
                CreateData.ExplainContextForBarChart.Add("4.數據經四捨五入取小數點第二位。");
                CreateData.ExplainContextForBarChart.Add("5.百分比代表該體系佔全體系之百分比。");

                CreateData.ExplainContextForPieChart.Add("1.本表資料來源：「大學校院校務資料庫」及「技專校院校務基本資料庫」，並以每年3月統計前一年度資料。");
                CreateData.ExplainContextForPieChart.Add("2.本表公立大學包括臺北市立大學(臺北市立教育大學及臺北市立體育學院自102學年度起合併為臺北市立大學)；私立大學校院包括一般校院及宗教研修學院。另本表不包括國立空中大學及市立高雄市立空中大學。");
                CreateData.ExplainContextForPieChart.Add("3.數據經四捨五入取小數點第二位。");
                CreateData.ExplainContextForPieChart.Add("4.百分比代表該體系佔全體系之百分比。");

                CreateData.ExplainContextForCombineChart.Add("1.本表資料來源：「大學校院校務資料庫」及「技專校院校務基本資料庫」，並以每年3月統計前一年度資料。");
                CreateData.ExplainContextForCombineChart.Add("2.本表公立大學包括臺北市立大學(臺北市立教育大學及臺北市立體育學院自102學年度起合併為臺北市立大學)；私立大學校院包括一般校院及宗教研修學院。另本表不包括國立空中大學及市立高雄市立空中大學。");
                CreateData.ExplainContextForCombineChart.Add("3.X軸代表學校體系；Y軸代表金額。");
                CreateData.ExplainContextForCombineChart.Add("4.折線圖中的數據等於，其正下方長條圖數值之總和。");

                CreateData.SqlTable = "SYS_RPT_TEACHER_RESEARCH_SPONSOR";
                CreateData.SqlString = @"select
YEAR, 0 AS SEMESTER, UKIND
,CASE WHEN UTYPE = 'Rel' THEN 'Reg' ELSE UTYPE END  AS UTYPE
,CASE WHEN D_1_COUNT = '公立(含市立)' THEN '公立' ELSE D_1_COUNT END+CASE WHEN D_2_COUNT = '宗教研修學院' THEN '大學校院' ELSE D_2_COUNT END AS SCHOOL
, SUM(isnull(DOLLAR,0)) AS COUNT
,ACTIVE
from
(	
	select
	RM.YEAR, U.UNIVERSITY_ID, U.UNIVERSITY_KIND AS UKIND, U.UNIVERSITY_TYPE AS UTYPE, DIRECTOR_TYPE AS FILTER1,
	SL.DATA_NAME AS D_1_COUNT, 
	SL1.DATA_NAME AS D_2_COUNT, 
	U.UNIVERSITY_NAME AS D_3_COUNT,
	SL2.DATA_NAME AS D_5_COUNT,	
	SUM(CONVERT(bigint, DOLLAR)) AS DOLLAR,
	RE4.ACTIVE
	from SYS_RPT_TEACHER_RESEARCH_SPONSOR RE4
	JOIN SYS_RPT_MST AS RM ON RM.RPT_MST_KEY = RE4.RPT_MST_KEY
	JOIN SYS_B_UNIVERSITY U ON RE4.UNIVERSITY_KEY = U.UNIVERSITY_KEY
	JOIN SSYS_COMBOBOX_LIST AS SL ON UPPER(U.UNIVERSITY_KIND) = SL.DATA_ID AND SL.DATA_TYPE = 'BUILD_TYPE'
	JOIN SSYS_COMBOBOX_LIST AS SL1 ON U.UNIVERSITY_TYPE = SL1.DATA_ID AND SL1.DATA_TYPE = 'UNIVERSITY_TYPE'
	JOIN SSYS_COMBOBOX_LIST AS SL2 ON RE4.DIRECTOR_TYPE = SL2.DATA_ID AND SL2.DATA_TYPE = 'RESEARCH4'
	WHERE U.UNIVERSITY_TYPE IN ('Reg','Rel','Tech') AND U.ACTIVE = 'Y' and DIRECTOR_TYPE = 'A'
	GROUP BY
	RM.YEAR, U.UNIVERSITY_ID, U.UNIVERSITY_KIND, U.UNIVERSITY_TYPE, DIRECTOR_TYPE,
	SL.DATA_NAME, SL1.DATA_NAME, 	U.UNIVERSITY_NAME,	SL2.DATA_NAME, RE4.ACTIVE
)top1
group by
YEAR, UKIND, UTYPE, D_1_COUNT, D_2_COUNT,ACTIVE
ORDER BY YEAR,UKIND DESC,UTYPE";
//                CreateData.SqlString = @"SELECT *
//FROM
//(
//SELECT YEAR,SEMESTER,UKIND,'Reg' AS UTYPE,
//CASE WHEN UKIND = 'Public' THEN '公立' ELSE '私立' END  + '大學校院' AS SCHOOL,
//SUM(D_10_COUNT) AS COUNT
//, R2.ACTIVE
//FROM ResearchType_ForChartResearch2 R2
//WHERE UTYPE IS NOT NULL AND UTYPE NOT IN ('Mil','Air') AND UTYPE IN ('Reg','Rel')
//GROUP BY
//YEAR,SEMESTER,UKIND, R2.ACTIVE
//UNION
//SELECT YEAR,SEMESTER,UKIND,'Tech' AS UTYPE,
//CASE WHEN UKIND = 'Public' THEN '公立' ELSE '私立' END  + '技專校院' AS SCHOOL,
//SUM(D_10_COUNT) AS COUNT
//, R2.ACTIVE
//FROM ResearchType_ForChartResearch2 R2
//WHERE UTYPE IS NOT NULL  AND UTYPE ='Tech'
//GROUP BY
//YEAR,SEMESTER,UKIND, R2.ACTIVE
//) A
//ORDER BY YEAR,SEMESTER, UKIND DESC, UTYPE";                
                CreateData.ShowCheckBox.Add("YEAR");
                CreateData.Unit = "億元";
                CreateData.LineChartTitle = "專任教師承接學術研究計畫經費統計表";
                CreateData.BarChartTitle = "專任教師承接學術研究計畫經費統計表";
                CreateData.PieChartTitle = "專任教師承接學術研究計畫經費統計表";
                CreateData.CombineChartTitle = "專任教師承接學術研究計畫經費統計表";
                CreateData.L2BarChartTitle = "以計畫主持人類別統計";
                CreateData.L2PieChartTitle = "以經費來源類別統計";

                Data = CreateData;
            }

            public ChartWholeYearResearch2_1()
            {
                GetChartWholeYearResearch2_1();
            }

            public static ChartWholeYearResearch2_1 _DataSource;

            public static ChartWholeYearResearch2_1 Parameters
            {
                get
                {
                    if (_DataSource == null)
                    {
                        _DataSource = new ChartWholeYearResearch2_1();
                    }
                    return _DataSource;
                }
            }
        }

        #endregion 圖2.專任教師承接學術研究計畫經費統計表

        #region 圖3.專任教師承接學術研究計畫件數統計表

        public class ChartWholeYearResearch3_1
        {
            public DataSourceFormat Data { get; set; }

            public void GetChartWholeYearResearch3_1()
            {
                DataSourceFormat CreateData = new DataSourceFormat();
                CreateData.ChartEngName = "ChartWholeYearResearch3_1";
                CreateData.ChartChgName = "研究類 - 圖3.專任教師承接學術研究計畫件數統計表";
                CreateData.ExplainContext.Add("1.本表資料來源：「大學校院校務資料庫」及「技專校院校務基本資料庫」，並以每年3月統計前一年度資料。");
                CreateData.ExplainContext.Add("2.本表公立大學包括臺北市立大學(臺北市立教育大學及臺北市立體育學院自102學年度起合併為臺北市立大學)；私立大學校院包括一般校院及宗教研修學院。另本表不包括國立空中大學及市立高雄市立空中大學。");

                CreateData.ExplainContextForLineChart.Add("1.本表資料來源：「大學校院校務資料庫」及「技專校院校務基本資料庫」，並以每年3月統計前一年度資料。");
                CreateData.ExplainContextForLineChart.Add("2.本表公立大學包括臺北市立大學(臺北市立教育大學及臺北市立體育學院自102學年度起合併為臺北市立大學)；私立大學校院包括一般校院及宗教研修學院。另本表不包括國立空中大學及市立高雄市立空中大學。");
                CreateData.ExplainContextForLineChart.Add("3.X軸代表時間；Y軸代表件數。");
                CreateData.ExplainContextForLineChart.Add("4.數據經四捨五入取小數點第二位。");

                CreateData.ExplainContextForBarChart.Add("1.本表資料來源：「大學校院校務資料庫」及「技專校院校務基本資料庫」，並以每年3月統計前一年度資料。");
                CreateData.ExplainContextForBarChart.Add("2.本表公立大學包括臺北市立大學(臺北市立教育大學及臺北市立體育學院自102學年度起合併為臺北市立大學)；私立大學校院包括一般校院及宗教研修學院。另本表不包括國立空中大學及市立高雄市立空中大學。");
                CreateData.ExplainContextForBarChart.Add("3.X軸代表學校體系；Y軸代表件數。");
                CreateData.ExplainContextForBarChart.Add("4.數據經四捨五入取小數點第二位。");
                CreateData.ExplainContextForBarChart.Add("5.百分比代表該體系佔全體系之百分比。");

                CreateData.ExplainContextForPieChart.Add("1.本表資料來源：「大學校院校務資料庫」及「技專校院校務基本資料庫」，並以每年3月統計前一年度資料。");
                CreateData.ExplainContextForPieChart.Add("2.本表公立大學包括臺北市立大學(臺北市立教育大學及臺北市立體育學院自102學年度起合併為臺北市立大學)；私立大學校院包括一般校院及宗教研修學院。另本表不包括國立空中大學及市立高雄市立空中大學。");
                CreateData.ExplainContextForPieChart.Add("3.數據經四捨五入取小數點第二位。");
                CreateData.ExplainContextForPieChart.Add("4.百分比代表該體系佔全體系之百分比。");

                CreateData.ExplainContextForCombineChart.Add("1.本表資料來源：「大學校院校務資料庫」及「技專校院校務基本資料庫」，並以每年3月統計前一年度資料。");
                CreateData.ExplainContextForCombineChart.Add("2.本表公立大學包括臺北市立大學(臺北市立教育大學及臺北市立體育學院自102學年度起合併為臺北市立大學)；私立大學校院包括一般校院及宗教研修學院。另本表不包括國立空中大學及市立高雄市立空中大學。");
                CreateData.ExplainContextForCombineChart.Add("3.X軸代表學校體系；Y軸代表件數。");
                CreateData.ExplainContextForCombineChart.Add("4.折線圖中的數據等於，其正下方長條圖數值之總和。");

                CreateData.SqlTable = "SYS_RPT_TEACHER_RESEARCH_SPONSOR";
                CreateData.SqlString = @"select
YEAR,SEMESTER, UKIND, UTYPE
,D_1_COUNT+D_2_COUNT AS SCHOOL
,COUNT(project_name) AS COUNT
,ACTIVE
from
(
	select distinct
	RM.YEAR,RM.SEMESTER, U.UNIVERSITY_ID, U.UNIVERSITY_KIND AS UKIND
	,CASE WHEN U.UNIVERSITY_TYPE = 'Rel' THEN 'Reg' ELSE U.UNIVERSITY_TYPE END  AS UTYPE	
	,CASE WHEN SL.DATA_NAME = '公立(含市立)' THEN '公立' ELSE SL.DATA_NAME END AS D_1_COUNT
	,CASE WHEN SL1.DATA_NAME = '宗教研修學院' THEN '大學校院' ELSE SL1.DATA_NAME END AS D_2_COUNT	
	, U.UNIVERSITY_NAME AS D_3_COUNT
	--,SL2.DATA_NAME AS D_5_COUNT	
	,project_name
	,RE4.ACTIVE
	from SYS_RPT_TEACHER_RESEARCH_SPONSOR RE4
	JOIN SYS_RPT_MST AS RM ON RM.RPT_MST_KEY = RE4.RPT_MST_KEY
	JOIN SYS_B_UNIVERSITY U ON RE4.UNIVERSITY_KEY = U.UNIVERSITY_KEY
	JOIN SSYS_COMBOBOX_LIST AS SL ON UPPER(U.UNIVERSITY_KIND) = SL.DATA_ID AND SL.DATA_TYPE = 'BUILD_TYPE'
	JOIN SSYS_COMBOBOX_LIST AS SL1 ON U.UNIVERSITY_TYPE = SL1.DATA_ID AND SL1.DATA_TYPE = 'UNIVERSITY_TYPE'
	JOIN SSYS_COMBOBOX_LIST AS SL2 ON RE4.DIRECTOR_TYPE = SL2.DATA_ID AND SL2.DATA_TYPE = 'RESEARCH4'
	WHERE U.UNIVERSITY_TYPE IN ('Reg','Rel','Tech') AND U.ACTIVE = 'Y' and DIRECTOR_TYPE = 'A'
)TOP1
GROUP BY
YEAR,SEMESTER, UKIND, UTYPE, D_1_COUNT, D_2_COUNT,ACTIVE
ORDER BY YEAR, UKIND DESC, UTYPE";
                CreateData.ShowCheckBox.Add("YEAR");
                CreateData.Unit = "件數";
                CreateData.LineChartTitle = "專任教師承接學術研究計畫件數統計表";
                CreateData.BarChartTitle = "專任教師承接學術研究計畫件數統計表";
                CreateData.PieChartTitle = "專任教師承接學術研究計畫件數統計表";
                CreateData.CombineChartTitle = "專任教師承接學術研究計畫件數統計表";
                CreateData.L2BarChartTitle = "以計畫主持人類別統計";
                CreateData.L2PieChartTitle = "以計畫主持人類別統計";

                Data = CreateData;
            }

            public ChartWholeYearResearch3_1()
            {
                GetChartWholeYearResearch3_1();
            }

            public static ChartWholeYearResearch3_1 _DataSource;

            public static ChartWholeYearResearch3_1 Parameters
            {
                get
                {
                    if (_DataSource == null)
                    {
                        _DataSource = new ChartWholeYearResearch3_1();
                    }
                    return _DataSource;
                }
            }
        }

        #endregion 圖3.專任教師承接學術研究計畫件數統計表

        #region 圖4.學校承接產學計畫案件數表

        public class ChartWholeYearResearch4_1
        {
            public DataSourceFormat Data { get; set; }

            public void GetChartWholeYearResearch4_1()
            {
                DataSourceFormat CreateData = new DataSourceFormat();
                CreateData.ChartEngName = "ChartWholeYearResearch4_1";
                CreateData.ChartChgName = "研究類 - 圖4.學校承接產學計畫案件數表";
                CreateData.ExplainContext.Add("1.本表資料來源：「大學校院校務資料庫」及「技專校院校務基本資料庫」，並以每年3月統計前一年度資料。");
                CreateData.ExplainContext.Add("2.本表公立大學包括臺北市立大學(臺北市立教育大學及臺北市立體育學院自102學年度起合併為臺北市立大學)；私立大學校院包括一般校院及宗教研修學院。另本表不包括國立空中大學及市立高雄市立空中大學。");

                CreateData.ExplainContextForLineChart.Add("1.本表資料來源：「大學校院校務資料庫」及「技專校院校務基本資料庫」，並以每年3月統計前一年度資料。");
                CreateData.ExplainContextForLineChart.Add("2.本表公立大學包括臺北市立大學(臺北市立教育大學及臺北市立體育學院自102學年度起合併為臺北市立大學)；私立大學校院包括一般校院及宗教研修學院。另本表不包括國立空中大學及市立高雄市立空中大學。");
                CreateData.ExplainContextForLineChart.Add("3.X軸代表時間；Y軸代表件數。");
                CreateData.ExplainContextForLineChart.Add("4.數據經四捨五入取小數點第二位。");

                CreateData.ExplainContextForBarChart.Add("1.本表資料來源：「大學校院校務資料庫」及「技專校院校務基本資料庫」，並以每年3月統計前一年度資料。");
                CreateData.ExplainContextForBarChart.Add("2.本表公立大學包括臺北市立大學(臺北市立教育大學及臺北市立體育學院自102學年度起合併為臺北市立大學)；私立大學校院包括一般校院及宗教研修學院。另本表不包括國立空中大學及市立高雄市立空中大學。");
                CreateData.ExplainContextForBarChart.Add("3.X軸代表學校體系；Y軸代表件數。");
                CreateData.ExplainContextForBarChart.Add("4.數據經四捨五入取小數點第二位。");
                CreateData.ExplainContextForBarChart.Add("5.百分比代表該體系佔全體系之百分比。");

                CreateData.ExplainContextForPieChart.Add("1.本表資料來源：「大學校院校務資料庫」及「技專校院校務基本資料庫」，並以每年3月統計前一年度資料。");
                CreateData.ExplainContextForPieChart.Add("2.本表公立大學包括臺北市立大學(臺北市立教育大學及臺北市立體育學院自102學年度起合併為臺北市立大學)；私立大學校院包括一般校院及宗教研修學院。另本表不包括國立空中大學及市立高雄市立空中大學。");
                CreateData.ExplainContextForPieChart.Add("3.數據經四捨五入取小數點第二位。");
                CreateData.ExplainContextForPieChart.Add("4.百分比代表該體系佔全體系之百分比。");

                CreateData.ExplainContextForCombineChart.Add("1.本表資料來源：「大學校院校務資料庫」及「技專校院校務基本資料庫」，並以每年3月統計前一年度資料。");
                CreateData.ExplainContextForCombineChart.Add("2.本表公立大學包括臺北市立大學(臺北市立教育大學及臺北市立體育學院自102學年度起合併為臺北市立大學)；私立大學校院包括一般校院及宗教研修學院。另本表不包括國立空中大學及市立高雄市立空中大學。");
                CreateData.ExplainContextForCombineChart.Add("3.X軸代表學校體系；Y軸代表件數。");
                CreateData.ExplainContextForCombineChart.Add("4.折線圖中的數據等於，其正下方長條圖數值之總和。");

                CreateData.SqlTable = "SYS_RPT_RESEARCH8";
                CreateData.SqlString = @"SELECT *
FROM
(
SELECT YEAR,SEMESTER,UKIND,'Reg' AS UTYPE,
CASE WHEN UKIND = 'Public' THEN '公立' ELSE '私立' END  + '大學校院' AS SCHOOL,
SUM(COUNT) AS COUNT
,R4.ACTIVE
FROM
ResearchType_ForChartResearch4 R4
WHERE UTYPE IS NOT NULL AND UTYPE NOT IN ('Mil','Air') AND UTYPE IN ('Reg','Rel')
GROUP BY
YEAR,SEMESTER,UKIND,R4.ACTIVE
UNION
SELECT YEAR,SEMESTER,UKIND,'Tech' AS UTYPE,
CASE WHEN UKIND = 'Public' THEN '公立' ELSE '私立' END  + '技專校院' AS SCHOOL,
SUM(COUNT) AS COUNT
,R4.ACTIVE
FROM
ResearchType_ForChartResearch4 R4
WHERE UTYPE IS NOT NULL  AND UTYPE ='Tech'
GROUP BY
YEAR,SEMESTER,UKIND,R4.ACTIVE
)A
ORDER BY YEAR,SEMESTER,UKIND DESC,UTYPE";
                CreateData.ShowCheckBox.Add("YEAR");
                CreateData.Unit = "件數";
                CreateData.LineChartTitle = "學校承接產學計畫案件數表";
                CreateData.BarChartTitle = "學校承接產學計畫案件數表";
                CreateData.PieChartTitle = "學校承接產學計畫案件數表";
                CreateData.CombineChartTitle = "學校承接產學計畫案件數表";
                CreateData.L2BarChartTitle = "以承接來源和體系統計";
                CreateData.L2PieChartTitle = "以承接來源和體系統計";
                CreateData.L2BarNSeries = true;

                Data = CreateData;
            }

            public ChartWholeYearResearch4_1()
            {
                GetChartWholeYearResearch4_1();
            }

            public static ChartWholeYearResearch4_1 _DataSource;

            public static ChartWholeYearResearch4_1 Parameters
            {
                get
                {
                    if (_DataSource == null)
                    {
                        _DataSource = new ChartWholeYearResearch4_1();
                    }
                    return _DataSource;
                }
            }
        }

        #endregion 圖4.學校承接產學計畫案件數表

        #region 圖5.專利、新品種、授權件數表

        public class ChartWholeYearResearch5_1
        {
            public DataSourceFormat Data { get; set; }

            public void GetChartWholeYearResearch5_1()
            {
                DataSourceFormat CreateData = new DataSourceFormat();
                CreateData.ChartEngName = "ChartWholeYearResearch5_1";
                CreateData.ChartChgName = "研究類 - 圖5.專利、新品種、授權件數表";
                CreateData.ExplainContext.Add("1.本表資料來源：「大學校院校務資料庫」及「技專校院校務基本資料庫」，並以每年3月統計前一年度資料。");
                CreateData.ExplainContext.Add("2.本表公立大學包括臺北市立大學(臺北市立教育大學及臺北市立體育學院自102學年度起合併為臺北市立大學)；私立大學校院包括一般校院及宗教研修學院。另本表不包括國立空中大學及市立高雄市立空中大學。");

                CreateData.ExplainContextForLineChart.Add("1.本表資料來源：「大學校院校務資料庫」及「技專校院校務基本資料庫」，並以每年3月統計前一年度資料。");
                CreateData.ExplainContextForLineChart.Add("2.本表公立大學包括臺北市立大學(臺北市立教育大學及臺北市立體育學院自102學年度起合併為臺北市立大學)；私立大學校院包括一般校院及宗教研修學院。另本表不包括國立空中大學及市立高雄市立空中大學。");
                CreateData.ExplainContextForLineChart.Add("3.X軸代表時間；Y軸代表件數。");

                CreateData.ExplainContextForBarChart.Add("1.本表資料來源：「大學校院校務資料庫」及「技專校院校務基本資料庫」，並以每年3月統計前一年度資料。");
                CreateData.ExplainContextForBarChart.Add("2.本表公立大學包括臺北市立大學(臺北市立教育大學及臺北市立體育學院自102學年度起合併為臺北市立大學)；私立大學校院包括一般校院及宗教研修學院。另本表不包括國立空中大學及市立高雄市立空中大學。");
                CreateData.ExplainContextForBarChart.Add("3.X軸代表學校體系；Y軸代表件數。");
                CreateData.ExplainContextForBarChart.Add("4.百分比代表該體系佔全體系之百分比。");

                CreateData.ExplainContextForPieChart.Add("1.本表資料來源：「大學校院校務資料庫」及「技專校院校務基本資料庫」，並以每年3月統計前一年度資料。");
                CreateData.ExplainContextForPieChart.Add("2.本表公立大學包括臺北市立大學(臺北市立教育大學及臺北市立體育學院自102學年度起合併為臺北市立大學)；私立大學校院包括一般校院及宗教研修學院。另本表不包括國立空中大學及市立高雄市立空中大學。");
                CreateData.ExplainContextForPieChart.Add("3.百分比代表該體系佔全體系之百分比。");

                CreateData.ExplainContextForCombineChart.Add("1.本表資料來源：「大學校院校務資料庫」及「技專校院校務基本資料庫」，並以每年3月統計前一年度資料。");
                CreateData.ExplainContextForCombineChart.Add("2.本表公立大學包括臺北市立大學(臺北市立教育大學及臺北市立體育學院自102學年度起合併為臺北市立大學)；私立大學校院包括一般校院及宗教研修學院。另本表不包括國立空中大學及市立高雄市立空中大學。");
                CreateData.ExplainContextForCombineChart.Add("3.X軸代表學校體系；Y軸代表件數。");
                CreateData.ExplainContextForCombineChart.Add("4.折線圖中的數據等於，其正下方長條圖數值之總和。");

                CreateData.SqlTable = "SYS_RPT_RESEARCH_AUTHORIZATION";
                CreateData.SqlString = @"SELECT
YEAR, 0 AS SEMESTER,UKIND
,CASE WHEN UTYPE = 'Rel' THEN 'Reg' ELSE UTYPE END  AS UTYPE
,CASE WHEN D_1_COUNT = '公立(含市立)' THEN '公立' ELSE D_1_COUNT END+CASE WHEN D_2_COUNT = '宗教研修學院' THEN '大學校院' ELSE D_2_COUNT END AS SCHOOL
,SUM(D_4_COUNT)+SUM(D_5_COUNT)+SUM(D_6_COUNT)+SUM(D_7_COUNT) AS COUNT
,ACTIVE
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
		RM.YEAR, U.UNIVERSITY_ID, U.UNIVERSITY_KIND AS UKIND, U.UNIVERSITY_TYPE AS UTYPE, 
		SL.DATA_NAME AS D_1_COUNT, 
		SL1.DATA_NAME AS D_2_COUNT, 
		U.UNIVERSITY_NAME AS D_3_COUNT,		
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
		RM.YEAR, U.UNIVERSITY_ID, U.UNIVERSITY_KIND AS UKIND, U.UNIVERSITY_TYPE AS UTYPE, 
		SL.DATA_NAME AS D_1_COUNT, 
		SL1.DATA_NAME AS D_2_COUNT, 
		U.UNIVERSITY_NAME AS D_3_COUNT,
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
		RM.YEAR, U.UNIVERSITY_ID, U.UNIVERSITY_KIND AS UKIND, U.UNIVERSITY_TYPE AS UTYPE, 
		SL.DATA_NAME AS D_1_COUNT, 
		SL1.DATA_NAME AS D_2_COUNT, 
		U.UNIVERSITY_NAME AS D_3_COUNT,		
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
GROUP BY
YEAR,UKIND,UTYPE,D_1_COUNT,D_2_COUNT,ACTIVE
ORDER BY YEAR,UKIND DESC,UTYPE";
                CreateData.ShowCheckBox.Add("YEAR");
                CreateData.Unit = "件數";
                CreateData.LineChartTitle = "專利、新品種、授權件數表";
                CreateData.BarChartTitle = "專利、新品種、授權件數表";
                CreateData.PieChartTitle = "專利、新品種、授權件數表";
                CreateData.CombineChartTitle = "專利、新品種、授權件數表";
                CreateData.L2BarChartTitle = "以國家類別統計";
                CreateData.L2PieChartTitle = "以國家類別統計";

                Data = CreateData;
            }

            public ChartWholeYearResearch5_1()
            {
                GetChartWholeYearResearch5_1();
            }

            public static ChartWholeYearResearch5_1 _DataSource;

            public static ChartWholeYearResearch5_1 Parameters
            {
                get
                {
                    if (_DataSource == null)
                    {
                        _DataSource = new ChartWholeYearResearch5_1();
                    }
                    return _DataSource;
                }
            }
        }

        #endregion 圖5.專利、新品種、授權件數表

        #region 圖6.專任教師發表論文、期刊、專書資料統計表

        public class ChartWholeYearResearch6_1
        {
            public DataSourceFormat Data { get; set; }

            public void GetChartWholeYearResearch6_1()
            {
                DataSourceFormat CreateData = new DataSourceFormat();
                CreateData.ChartEngName = "ChartWholeYearResearch6_1";
                CreateData.ChartChgName = "研究類 - 圖6.專任教師發表論文、期刊、專書資料統計表";
                CreateData.ExplainContext.Add("1.本表資料來源：「大學校院校務資料庫」及「技專校院校務基本資料庫」，並以每年3月統計前一年度資料。");
                CreateData.ExplainContext.Add("2.本表公立大學包括臺北市立大學(臺北市立教育大學及臺北市立體育學院自102學年度起合併為臺北市立大學)；私立大學校院包括一般校院及宗教研修學院。另本表不包括國立空中大學及市立高雄市立空中大學。");

                CreateData.ExplainContextForLineChart.Add("1.本表資料來源：「大學校院校務資料庫」及「技專校院校務基本資料庫」，並以每年3月統計前一年度資料。");
                CreateData.ExplainContextForLineChart.Add("2.本表公立大學包括臺北市立大學(臺北市立教育大學及臺北市立體育學院自102學年度起合併為臺北市立大學)；私立大學校院包括一般校院及宗教研修學院。另本表不包括國立空中大學及市立高雄市立空中大學。");
                CreateData.ExplainContextForLineChart.Add("3.X軸代表時間；Y軸代表冊數。");
                CreateData.ExplainContextForLineChart.Add("4.數據經四捨五入取小數點第二位。");

                CreateData.ExplainContextForBarChart.Add("1.本表資料來源：「大學校院校務資料庫」及「技專校院校務基本資料庫」，並以每年3月統計前一年度資料。");
                CreateData.ExplainContextForBarChart.Add("2.本表公立大學包括臺北市立大學(臺北市立教育大學及臺北市立體育學院自102學年度起合併為臺北市立大學)；私立大學校院包括一般校院及宗教研修學院。另本表不包括國立空中大學及市立高雄市立空中大學。");
                CreateData.ExplainContextForBarChart.Add("3.X軸代表學校體系；Y軸代表冊數。");
                CreateData.ExplainContextForBarChart.Add("4.數據經四捨五入取小數點第二位。");
                CreateData.ExplainContextForBarChart.Add("5.百分比代表該體系佔全體系之百分比。");

                CreateData.ExplainContextForPieChart.Add("1.本表資料來源：「大學校院校務資料庫」及「技專校院校務基本資料庫」，並以每年3月統計前一年度資料。");
                CreateData.ExplainContextForPieChart.Add("2.本表公立大學包括臺北市立大學(臺北市立教育大學及臺北市立體育學院自102學年度起合併為臺北市立大學)；私立大學校院包括一般校院及宗教研修學院。另本表不包括國立空中大學及市立高雄市立空中大學。");
                CreateData.ExplainContextForPieChart.Add("3.數據經四捨五入取小數點第二位。");
                CreateData.ExplainContextForPieChart.Add("4.百分比代表該體系佔全體系之百分比。");

                CreateData.ExplainContextForCombineChart.Add("1.本表資料來源：「大學校院校務資料庫」及「技專校院校務基本資料庫」，並以每年3月統計前一年度資料。");
                CreateData.ExplainContextForCombineChart.Add("2.本表公立大學包括臺北市立大學(臺北市立教育大學及臺北市立體育學院自102學年度起合併為臺北市立大學)；私立大學校院包括一般校院及宗教研修學院。另本表不包括國立空中大學及市立高雄市立空中大學。");
                CreateData.ExplainContextForCombineChart.Add("3.X軸代表學校體系；Y軸代表冊數。");
                CreateData.ExplainContextForCombineChart.Add("4.折線圖中的數據等於，其正下方長條圖數值之總和。");

                CreateData.SqlTable = "SYS_RPT_RESEARCH13";
                CreateData.SqlString = @"SELECT *
FROM
(
SELECT YEAR,SEMESTER,UKIND,'Reg' AS UTYPE,
CASE WHEN UKIND = 'Public' THEN '公立' ELSE '私立' END  + '大學校院' AS SCHOOL,
SUM(D_10_COUNT) AS COUNT
,RE6.ACTIVE
FROM ResearchType_ForChartResearch6 RE6
WHERE UTYPE IS NOT NULL AND UTYPE NOT IN ('Mil','Air') AND UTYPE IN ('Reg','Rel')
GROUP BY
YEAR,SEMESTER,UKIND,RE6.ACTIVE
UNION
SELECT YEAR,SEMESTER,UKIND,'Tech' AS UTYPE,
CASE WHEN UKIND = 'Public' THEN '公立' ELSE '私立' END  + '技專校院' AS SCHOOL,
SUM(D_10_COUNT) AS COUNT
,RE6.ACTIVE
FROM ResearchType_ForChartResearch6 RE6
WHERE UTYPE IS NOT NULL  AND UTYPE ='Tech'
GROUP BY
YEAR,SEMESTER,UKIND,RE6.ACTIVE
)A
ORDER BY YEAR,SEMESTER, UKIND DESC, UTYPE";
                CreateData.ShowCheckBox.Add("YEAR");
                CreateData.Unit = "冊";
                CreateData.LineChartTitle = "專任教師發表論文、期刊、專書資料統計表";
                CreateData.BarChartTitle = "專任教師發表論文、期刊、專書資料統計表";
                CreateData.PieChartTitle = "專任教師發表論文、期刊、專書資料統計表";
                CreateData.CombineChartTitle = "專任教師發表論文、期刊、專書資料統計表";
                CreateData.L2BarChartTitle = "以類別統計";
                CreateData.L2PieChartTitle = "以是否有審稿制度統計";

                Data = CreateData;
            }

            public ChartWholeYearResearch6_1()
            {
                GetChartWholeYearResearch6_1();
            }

            public static ChartWholeYearResearch6_1 _DataSource;

            public static ChartWholeYearResearch6_1 Parameters
            {
                get
                {
                    if (_DataSource == null)
                    {
                        _DataSource = new ChartWholeYearResearch6_1();
                    }
                    return _DataSource;
                }
            }
        }

        #endregion 圖6.專任教師發表論文、期刊、專書資料統計表

        #endregion 研究類
    }

    public class ReturnChartSource
    {
        #region 建立 學生類 類別

        public DataSourceFormat ChartStudent1_1_SchoolName()
        {
            return CreateChartSource.ChartStudent1_1_SchoolName.Parameters.Data;
        }

        public DataSourceFormat ChartStudent1_1()
        {
            return CreateChartSource.ChartStudent1_1.Parameters.Data;
        }

        public DataSourceFormat ChartStudent2_1()
        {
            return CreateChartSource.ChartStudent2_1.Parameters.Data;
        }

        public DataSourceFormat ChartStudent3_1()
        {
            return CreateChartSource.ChartStudent3_1.Parameters.Data;
        }

        public DataSourceFormat ChartStudent4_1()
        {
            return CreateChartSource.ChartStudent4_1.Parameters.Data;
        }

        public DataSourceFormat ChartStudent5_1()
        {
            return CreateChartSource.ChartStudent5_1.Parameters.Data;
        }

        public DataSourceFormat ChartStudent6_1()
        {
            return CreateChartSource.ChartStudent6_1.Parameters.Data;
        }

        public DataSourceFormat ChartStudent7_1()
        {
            return CreateChartSource.ChartStudent7_1.Parameters.Data;
        }

        public DataSourceFormat ChartStudent8_1()
        {
            return CreateChartSource.ChartStudent8_1.Parameters.Data;
        }

        public DataSourceFormat ChartStudent9_1()
        {
            return CreateChartSource.ChartStudent9_1.Parameters.Data;
        }

        public DataSourceFormat ChartStudent10_1()
        {
            return CreateChartSource.ChartStudent10_1.Parameters.Data;
        }

        public DataSourceFormat ChartStudent11_1()
        {
            return CreateChartSource.ChartStudent11_1.Parameters.Data;
        }

        public DataSourceFormat ChartStudent12_1()
        {
            return CreateChartSource.ChartStudent12_1.Parameters.Data;
        }

        public DataSourceFormat ChartStudent13_1()
        {
            return CreateChartSource.ChartStudent13_1.Parameters.Data;
        }

        public DataSourceFormat ChartStudent14_1()
        {
            return CreateChartSource.ChartStudent14_1.Parameters.Data;
        }

        public DataSourceFormat ChartStudent15_1()
        {
            return CreateChartSource.ChartStudent15_1.Parameters.Data;
        }

        public DataSourceFormat ChartStudent16_1()
        {
            return CreateChartSource.ChartStudent16_1.Parameters.Data;
        }

        public DataSourceFormat ChartStudent17_1()
        {
            return CreateChartSource.ChartStudent17_1.Parameters.Data;
        }

        public DataSourceFormat ChartStudent18_1()
        {
            return CreateChartSource.ChartStudent18_1.Parameters.Data;
        }

        public DataSourceFormat ChartStudent19_1()
        {
            return CreateChartSource.ChartStudent19_1.Parameters.Data;
        }

        public DataSourceFormat ChartStudent20_1()
        {
            return CreateChartSource.ChartStudent20_1.Parameters.Data;
        }

        public DataSourceFormat ChartStudent21_1()
        {
            return CreateChartSource.ChartStudent21_1.Parameters.Data;
        }

        public DataSourceFormat ChartStudent22_1()
        {
            return CreateChartSource.ChartStudent22_1.Parameters.Data;
        }

        public DataSourceFormat ChartStudent23_1()
        {
            return CreateChartSource.ChartStudent23_1.Parameters.Data;
        }

        public DataSourceFormat ChartStudent24_1()
        {
            return CreateChartSource.ChartStudent24_1.Parameters.Data;
        }

        public DataSourceFormat ChartStudent25_1()
        {
            return CreateChartSource.ChartStudent25_1.Parameters.Data;
        }

        #endregion 建立 學生類 類別

        #region 建立 教職類 類別

        public DataSourceFormat ChartSchoolStaff1_1()
        {
            return CreateChartSource.ChartSchoolStaff1_1.Parameters.Data;
        }

        public DataSourceFormat ChartSchoolStaff2_1()
        {
            return CreateChartSource.ChartSchoolStaff2_1.Parameters.Data;
        }

        public DataSourceFormat ChartSchoolStaff3_1()
        {
            return CreateChartSource.ChartSchoolStaff3_1.Parameters.Data;
        }

        public DataSourceFormat ChartSchoolStaff4_1()
        {
            return CreateChartSource.ChartSchoolStaff4_1.Parameters.Data;
        }

        public DataSourceFormat ChartSchoolStaff5_1()
        {
            return CreateChartSource.ChartSchoolStaff5_1.Parameters.Data;
        }

        public DataSourceFormat ChartSchoolStaff7_1()
        {
            return CreateChartSource.ChartSchoolStaff7_1.Parameters.Data;
        }

        public DataSourceFormat ChartSchoolStaff8_1()
        {
            return CreateChartSource.ChartSchoolStaff8_1.Parameters.Data;
        }

        public DataSourceFormat ChartSchoolStaff9_1()
        {
            return CreateChartSource.ChartSchoolStaff9_1.Parameters.Data;
        }

        #endregion 建立 教職類 類別

        #region 建立 研究類 類別

        public DataSourceFormat ChartWholeYearResearch1_1()
        {
            return CreateChartSource.ChartWholeYearResearch1_1.Parameters.Data;
        }

        public DataSourceFormat ChartWholeYearResearch2_1()
        {
            return CreateChartSource.ChartWholeYearResearch2_1.Parameters.Data;
        }

        public DataSourceFormat ChartWholeYearResearch3_1()
        {
            return CreateChartSource.ChartWholeYearResearch3_1.Parameters.Data;
        }

        public DataSourceFormat ChartWholeYearResearch4_1()
        {
            return CreateChartSource.ChartWholeYearResearch4_1.Parameters.Data;
        }

        public DataSourceFormat ChartWholeYearResearch5_1()
        {
            return CreateChartSource.ChartWholeYearResearch5_1.Parameters.Data;
        }

        public DataSourceFormat ChartWholeYearResearch6_1()
        {
            return CreateChartSource.ChartWholeYearResearch6_1.Parameters.Data;
        }

        #endregion 建立 研究類 類別
    }

    public class ExeMethodCharSource
    {
        public DataSourceFormat GetDataSource(string Name)
        {
            ReturnChartSource DataSource = new ReturnChartSource();

            Type DataSourceTypeObj = DataSource.GetType();
            object classInstance = Activator.CreateInstance(DataSourceTypeObj, null);

            MethodInfo myMethodInfo = DataSourceTypeObj.GetMethod(Name);
            //object[] mParam = new object[] {  };
            var item = myMethodInfo.Invoke(classInstance, null);
            return (DataSourceFormat)item;
        }

        public ExeMethodCharSource()
        {
        }
    }

    public class SqlActive
    {
        public IQueryable<ChartOutputFormat> ConvertSql(string Name)
        {
            DataSourceFormat GetSqlString = new ExeMethodCharSource().GetDataSource(Name);
            //IQueryable<Table> ReturnReslult = null;
            ConnDB objConn = new ConnDB();
            DataTable dt = Client.ActiveucClient.GetDataReader(GetSqlString.SqlString, Name);
            //將查詢結果轉換成IEnumerable格式
            IQueryable<ChartOutputFormat> ReturnReslult = QueryModelHelper<ChartOutputFormat>.GetQueryable(new ChartOutputFormat(), dt);

            return ReturnReslult;
        }

        public SqlActive()
        {
        }
    }

    //接受ChartController:S1_Chart的呼叫
    public class GetChartModelInterface : ChartClass
    {
        //private IQueryable<ChartOutputFormat> PassDataSource { get; set; }

        private string ReturnChgName()
        {
            DataSourceFormat GetChgName = new ExeMethodCharSource().GetDataSource(this.ChartName);
            return GetChgName.ChartChgName;
        }

        public GetChartModelInterface(string ChartType, IP_Web.Models.ChartQueryViewModels Model, string tableEngName, List<FilterItemClass> AllFilter)
        {
            Model.TableEngName = tableEngName;

            this.ChartName = Model.TableEngName;
            this.ChartViewModel = Model;

            Model.TableChgName = ReturnChgName();

            if (Model.OrginResultForChart == null)
            {
                Model.OrginResultForChart = new SqlActive().ConvertSql(this.ChartName);
                Model.OrginResultForChart = new Check_Y_Value().Exe_Check_Y_Value(Model.OrginResultForChart, Model.TableEngName);
                Model.TotalResult = Model.OrginResultForChart;
            }

            if (AllFilter != null)
            {
                ReturnFilterChartSource AfterFilterSource = new ReturnFilterChartSource(Model, AllFilter);
                //查無資料時
                if (Model.TotalResult.Count() == 0)
                {
                    Model.TotalResult = Model.OrginResultForChart;
                    Model.SeriesIsEmpty = true;
                }
            }
            else
                Model.TotalResult = Model.OrginResultForChart;

            switch (ChartType)
            {
                case "Line":
                    LineChart CLine = new LineChart(Model, AllFilter);
                    break;

                case "Combine":
                    CompositeChart CCombine = new CompositeChart(Model, AllFilter);
                    break;

                case "Pie":
                    PieChart CPie = new PieChart(Model, AllFilter);
                    break;

                default:
                    BarChart CBar = new BarChart(Model, AllFilter);
                    break;
            }
        }
    }

    public abstract class GeneralChart//:ChartClass
    {
        //public bool Initial { get; set; }
        public string FilterItem { get; set; }

        //public string IQuerySql { get; set; }
        public virtual IQueryable<ChartOutputFormat> DefaultChgIQueryable(string ChartName, IQueryable<ChartOutputFormat> DataSource)
        {
            var filter = DataSource;
            switch (ChartName)
            {
                case "ChartStudent10_1":
                    filter = from p in filter
                             group p by new { p.YEAR, p.SEMESTER } into g
                             select new ChartOutputFormat
                             {
                                 YEAR = g.Key.YEAR,
                                 SEMESTER = g.Key.SEMESTER,
                                 COUNT = g.Sum(p => p.COUNT)
                             };
                    break;

                case "ChartStudent11_1":
                    filter = from p in filter
                             group p by new { p.YEAR, p.SEMESTER } into g
                             select new ChartOutputFormat
                             {
                                 YEAR = g.Key.YEAR,
                                 SEMESTER = g.Key.SEMESTER,
                                 COUNT = g.Sum(p => p.COUNT)
                             };
                    break;

                case "ChartStudent22_1":
                    filter = from p in filter
                             group p by new { p.YEAR, p.SEMESTER } into g
                             select new ChartOutputFormat
                             {
                                 YEAR = g.Key.YEAR,
                                 SEMESTER = g.Key.SEMESTER,
                                 COUNT = g.Sum(p => p.COUNT)
                             };
                    break;

                case "ChartStudent16_1":
                    filter = from p in filter
                             group p by new { p.YEAR, p.SEMESTER } into g
                             select new ChartOutputFormat
                             {
                                 YEAR = g.Key.YEAR,
                                 SEMESTER = g.Key.SEMESTER,
                                 COUNT = g.Sum(p => p.COUNT)
                             };
                    break;

                default:
                    var tempfilter1 = from p in filter
                                      group p by new { p.YEAR, p.SEMESTER, p.SCHOOL, p.UKIND, p.UTYPE } into g
                                      select new ChartOutputFormat
                                      {
                                          YEAR = g.Key.YEAR + "." + g.Key.SEMESTER,
                                          SCHOOL = g.Key.SCHOOL,
                                          COUNT = g.Sum(p => p.COUNT)
                                      };
                    var tempfilter2 = from p in filter
                                      group p by new { p.YEAR, p.SEMESTER } into g
                                      select new ChartOutputFormat
                                      {
                                          YEAR = g.Key.YEAR + "." + g.Key.SEMESTER,
                                          SCHOOL = "人數",
                                          COUNT = g.Sum(p => p.COUNT)
                                      };
                    //合併兩個Iqueryable
                    filter = tempfilter1.Union(tempfilter2);
                    break;
            }
            return filter;
        }
    }

    public class LineChart : GeneralChart//, IChgIQueryableForChart
    {
        public IQueryable<ChartOutputFormat> ChgIQueryable(IP_Web.Models.ChartQueryViewModels Model, List<FilterItemClass> AllFilter)
        {
            var filter = Model.TotalResult;

            if (AllFilter == null)
            {
                filter = from p in filter
                         group p by new { p.SCHOOL, p.YEAR, p.SEMESTER, p.ACTIVE } into g
                         //orderby g.Key.YEAR, g.Key.SEMESTER
                         select new ChartOutputFormat
                         {
                             YEAR = g.Key.YEAR,
                             SEMESTER = g.Key.SEMESTER,
                             SCHOOL = g.Key.SCHOOL,
                             COUNT = g.Sum(p => p.COUNT),
                             ACTIVE = g.Key.ACTIVE
                         };
            }
            else
            {
                if (AllFilter[2].ItemValue != null)
                {
                    filter = from p in filter
                             group p by new { p.SCHOOL_NAME, p.YEAR, p.SEMESTER, p.ACTIVE } into g
                             //orderby g.Key.YEAR, g.Key.SEMESTER
                             select new ChartOutputFormat
                             {
                                 YEAR = g.Key.YEAR,
                                 SEMESTER = g.Key.SEMESTER,
                                 SCHOOL = g.Key.SCHOOL_NAME,
                                 COUNT = g.Sum(p => p.COUNT),
                                 ACTIVE = g.Key.ACTIVE
                             };
                }
                else
                {
                    filter = from p in filter
                             group p by new { p.SCHOOL, p.YEAR, p.SEMESTER, p.ACTIVE } into g
                             //orderby g.Key.YEAR, g.Key.SEMESTER
                             select new ChartOutputFormat
                             {
                                 YEAR = g.Key.YEAR,
                                 SEMESTER = g.Key.SEMESTER,
                                 SCHOOL = g.Key.SCHOOL,
                                 COUNT = g.Sum(p => p.COUNT),
                                 ACTIVE = g.Key.ACTIVE
                             };
                }
            }

            return filter;
        }

        public LineChart(IP_Web.Models.ChartQueryViewModels Model, List<FilterItemClass> AllFilter)
        {
            Model.TotalResult = this.ChgIQueryable(Model, AllFilter);
        }
    }

    public class BarChart : GeneralChart//, IChgIQueryableForChart
    {
        private string[] FilterChartNameList = { "ChartSchoolStaff3_1", "ChartSchoolStaff4_1", "ChartSchoolStaff5_1", "ChartSchoolStaff6_1", "ChartStudent10_1", "ChartStudent11_1" };

        public IQueryable<ChartOutputFormat> ChgIQueryable(IP_Web.Models.ChartQueryViewModels Model, List<FilterItemClass> AllFilter)
        {
            var filter = Model.TotalResult;
            if (AllFilter == null)
            {
                filter = from p in filter
                         group p by new { p.YEAR, p.SEMESTER, p.SCHOOL, p.UKIND, p.UTYPE, p.ACTIVE } into g
                         select new ChartOutputFormat
                         {
                             YEAR = g.Key.YEAR,
                             SEMESTER = g.Key.SEMESTER,
                             SCHOOL = g.Key.SCHOOL,
                             COUNT = g.Sum(p => p.COUNT),
                             ACTIVE = g.Key.ACTIVE
                         };
            }
            else
            {
                if (AllFilter[2].ItemValue != null)
                {
                    filter = from p in filter
                             group p by new { p.YEAR, p.SEMESTER, p.SCHOOL_NAME, p.UKIND, p.UTYPE, p.ACTIVE } into g
                             select new ChartOutputFormat
                             {
                                 YEAR = g.Key.YEAR,
                                 SEMESTER = g.Key.SEMESTER,
                                 SCHOOL = g.Key.SCHOOL_NAME,
                                 COUNT = g.Sum(p => p.COUNT),
                                 ACTIVE = g.Key.ACTIVE
                             };
                }
                else
                {
                    filter = from p in filter
                             group p by new { p.YEAR, p.SEMESTER, p.SCHOOL, p.UKIND, p.UTYPE, p.ACTIVE } into g
                             select new ChartOutputFormat
                             {
                                 YEAR = g.Key.YEAR,
                                 SEMESTER = g.Key.SEMESTER,
                                 SCHOOL = g.Key.SCHOOL,
                                 COUNT = g.Sum(p => p.COUNT),
                                 ACTIVE = g.Key.ACTIVE
                             };
                }
            }

            filter = new TakeLastData().Method_TakeLastData(filter);

            if (!filter.Any())
                Model.SeriesIsEmpty = true;

            return filter;
        }

        public BarChart(IP_Web.Models.ChartQueryViewModels Model, List<FilterItemClass> AllFilter)
        {
            Model.TotalResult = this.ChgIQueryable(Model, AllFilter);
        }
    }

    public class PieChart : GeneralChart//, IChgIQueryableForForComposite
    {
        private IQueryable<ChartOutputFormat> ChgIQueryable(IP_Web.Models.ChartQueryViewModels Model, List<FilterItemClass> AllFilter)
        {
            var filter = Model.TotalResult;

            if (AllFilter == null)
            {
                filter = from p in filter
                         group p by new { p.SCHOOL, p.YEAR, p.SEMESTER, p.ACTIVE } into g
                         orderby g.Key.YEAR, g.Key.SEMESTER
                         select new ChartOutputFormat
                         {
                             YEAR = g.Key.YEAR,
                             SEMESTER = g.Key.SEMESTER,
                             SCHOOL = g.Key.SCHOOL,
                             COUNT = g.Sum(p => p.COUNT),
                             ACTIVE = g.Key.ACTIVE
                         };
            }
            else
            {
                if (AllFilter[2].ItemValue != null)
                {
                    filter = from p in filter
                             group p by new { p.SCHOOL_NAME, p.YEAR, p.SEMESTER, p.ACTIVE } into g
                             orderby g.Key.YEAR, g.Key.SEMESTER
                             select new ChartOutputFormat
                             {
                                 YEAR = g.Key.YEAR,
                                 SEMESTER = g.Key.SEMESTER,
                                 SCHOOL = g.Key.SCHOOL_NAME,
                                 COUNT = g.Sum(p => p.COUNT),
                                 ACTIVE = g.Key.ACTIVE
                             };
                }
                else
                {
                    filter = from p in filter
                             group p by new { p.SCHOOL, p.YEAR, p.SEMESTER, p.ACTIVE } into g
                             orderby g.Key.YEAR, g.Key.SEMESTER
                             select new ChartOutputFormat
                             {
                                 YEAR = g.Key.YEAR,
                                 SEMESTER = g.Key.SEMESTER,
                                 SCHOOL = g.Key.SCHOOL,
                                 COUNT = g.Sum(p => p.COUNT),
                                 ACTIVE = g.Key.ACTIVE
                             };
                }
            }

            return filter;
        }

        public PieChart(IP_Web.Models.ChartQueryViewModels Model, List<FilterItemClass> AllFilter)
        {
            Model.TotalResult = new TakeLastData().Method_TakeLastData(this.ChgIQueryable(Model, AllFilter));
            if (!Model.TotalResult.Any())
                Model.SeriesIsEmpty = true;
        }
    }

    public class CompositeChart : GeneralChart//, IChgIQueryableForChart
    {
        public IQueryable<ChartOutputFormat> ChgIQueryable(IP_Web.Models.ChartQueryViewModels Model, List<FilterItemClass> AllFilter)
        {
            var filter = Model.TotalResult;

            if (AllFilter == null)
            {
                var tempfilter1 = from p in filter
                                  group p by new { p.YEAR, p.SEMESTER, p.SCHOOL, p.UKIND, p.UTYPE, p.ACTIVE } into g
                                  select new ChartOutputFormat
                                  {
                                      YEAR = g.Key.YEAR,
                                      SEMESTER = g.Key.SEMESTER,
                                      SCHOOL = g.Key.SCHOOL,
                                      COUNT = g.Sum(p => p.COUNT),
                                      ACTIVE = g.Key.ACTIVE
                                  };
                var tempfilter2 = from p in filter
                                  group p by new { p.YEAR, p.SEMESTER, p.ACTIVE } into g
                                  select new ChartOutputFormat
                                  {
                                      YEAR = g.Key.YEAR,
                                      SEMESTER = g.Key.SEMESTER,
                                      SCHOOL = "總人數",
                                      COUNT = g.Sum(p => p.COUNT),
                                      ACTIVE = g.Key.ACTIVE
                                  };
                //合併兩個Iqueryable
                filter = tempfilter1.Union(tempfilter2);
                //合併兩個Iqueryable
                filter = tempfilter1.Union(tempfilter2);
            }
            else
            {
                if (AllFilter[2].ItemValue != null)
                {
                    var tempfilter1 = from p in filter
                                      group p by new { p.YEAR, p.SEMESTER, p.SCHOOL_NAME, p.UKIND, p.UTYPE, p.ACTIVE } into g
                                      select new ChartOutputFormat
                                      {
                                          YEAR = g.Key.YEAR,
                                          SEMESTER = g.Key.SEMESTER,
                                          SCHOOL = g.Key.SCHOOL_NAME,
                                          COUNT = g.Sum(p => p.COUNT),
                                          ACTIVE = g.Key.ACTIVE
                                      };
                    var tempfilter2 = from p in filter
                                      group p by new { p.YEAR, p.SEMESTER, p.ACTIVE } into g
                                      select new ChartOutputFormat
                                      {
                                          YEAR = g.Key.YEAR,
                                          SEMESTER = g.Key.SEMESTER,
                                          SCHOOL = "總人數",
                                          COUNT = g.Sum(p => p.COUNT),
                                          ACTIVE = g.Key.ACTIVE
                                      };
                    //合併兩個Iqueryable
                    filter = tempfilter1.Union(tempfilter2);
                    //合併兩個Iqueryable
                    filter = tempfilter1.Union(tempfilter2);
                }
                else
                {
                    var tempfilter1 = from p in filter
                                      group p by new { p.YEAR, p.SEMESTER, p.SCHOOL, p.UKIND, p.UTYPE, p.ACTIVE } into g
                                      select new ChartOutputFormat
                                      {
                                          YEAR = g.Key.YEAR,
                                          SEMESTER = g.Key.SEMESTER,
                                          SCHOOL = g.Key.SCHOOL,
                                          COUNT = g.Sum(p => p.COUNT),
                                          ACTIVE = g.Key.ACTIVE
                                      };
                    var tempfilter2 = from p in filter
                                      group p by new { p.YEAR, p.SEMESTER, p.ACTIVE } into g
                                      select new ChartOutputFormat
                                      {
                                          YEAR = g.Key.YEAR,
                                          SEMESTER = g.Key.SEMESTER,
                                          SCHOOL = "總人數",
                                          COUNT = g.Sum(p => p.COUNT),
                                          ACTIVE = g.Key.ACTIVE
                                      };

                    //合併兩個Iqueryable
                    filter = tempfilter1.Union(tempfilter2);
                    //合併兩個Iqueryable
                    filter = tempfilter1.Union(tempfilter2);
                }
            }

            return filter;
            //this.ChartViewModel.TotalResult = new TakeLastData().Method_TakeLastData(filter);
        }

        public CompositeChart(IP_Web.Models.ChartQueryViewModels Model, List<FilterItemClass> AllFilter)
        {
            Model.TotalResult = this.ChgIQueryable(Model, AllFilter);
        }
    }

    //擷取最新一期的資料(用於BarChart,Pie)
    internal class TakeLastData
    {
        public IQueryable<ChartOutputFormat> Method_TakeLastData(IQueryable<ChartOutputFormat> filter)
        {
            CurrentUserMgr ChartUser = new CurrentUserMgr();
            if (!ChartUser.IsHeipTeam("整合平台"))
            {
                filter = (from x in filter where (x.ACTIVE == "Y") select x);
            }

            filter = (from x in filter orderby int.Parse(x.YEAR) descending, int.Parse(x.SEMESTER) descending select x);

            string targetYear = string.Empty;
            string targetSemester = string.Empty;

            foreach (var selectTarget in filter)
            {
                targetYear = selectTarget.YEAR.ToString();
                targetSemester = selectTarget.SEMESTER.ToString();
                break;
            }

            filter = (from x in filter where (targetYear.Contains(x.YEAR)) && (targetSemester.Contains(x.SEMESTER)) select x);

            return filter;
        }

        public void Method_setRadioBoxChecked(IP_Web.Models.ChartQueryViewModels Model, IQueryable<ChartOutputFormat> filter)
        {
            CurrentUserMgr ChartUser = new CurrentUserMgr();
            if (!ChartUser.IsHeipTeam("整合平台"))
            {
                filter = (from x in filter where (x.ACTIVE == "Y") select x);
            }

            filter = (from x in filter orderby int.Parse(x.YEAR) descending, int.Parse(x.SEMESTER) descending select x);

            string targetYear = string.Empty;
            string targetSemester = string.Empty;

            foreach (var selectTarget in filter)
            {
                targetYear = selectTarget.YEAR.ToString();
                targetSemester = selectTarget.SEMESTER.ToString();
                break;
            }
            //記錄最新一期的年度/學期，給radiobox使用
            if (Model.RadioYear == null)
            {
                Model.RadioYear = targetYear;
            }
            if (Model.RadioSemester == null)
            {
                Model.RadioSemester = targetSemester;
            }
        }
    }

    //Y軸數據超過5位時，縮成4位
    internal class Check_Y_Value
    {
        public IQueryable<ChartOutputFormat> Exe_Check_Y_Value(IQueryable<ChartOutputFormat> filter, string tableEngName)
        {
            List<ChartOutputFormat> Afterfilter = filter.ToList();

            //if (tableEngName != "ChartWholeYearResearch3_1")
            //{ 
                string checknumber = (from kc in filter
                                      orderby kc.COUNT descending
                                      select kc.COUNT).First().ToString();

                if (tableEngName == "ChartWholeYearResearch2_1")
                {
                    foreach (var item in Afterfilter)
                    {
                        item.COUNT = (Math.Round(item.COUNT / 100000000, 2));
                    }
                }
                else
                {
                    if (checknumber.Length > 4)
                    {
                        DataSourceFormat GetUnit = new ExeMethodCharSource().GetDataSource(tableEngName);
                        if (!GetUnit.Unit.Contains("萬"))
                            GetUnit.Unit = "萬" + GetUnit.Unit.Replace("數", "");

                        foreach (var item in Afterfilter)
                        {
                            //if (item.COUNT.ToString().Length > 4)
                            //{
                            item.COUNT = (Math.Round(item.COUNT / 10000, 2));
                            //}
                        }
                    }
                }
            //}

            return Afterfilter.AsQueryable();
        }
    }

    internal interface IChgIQueryableForChart
    {
        IQueryable<ChartOutputFormat> ChgIQueryable(IP_Web.Models.ChartQueryViewModels DataSource);
    }

    public class ChartModelHelper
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
            MarkerStyle[] markers = new MarkerStyle[] { MarkerStyle.Circle, MarkerStyle.Star4, MarkerStyle.Cross, MarkerStyle.Diamond, MarkerStyle.Star6, MarkerStyle.Square, MarkerStyle.Triangle, MarkerStyle.Star10, MarkerStyle.Circle, MarkerStyle.Star4, MarkerStyle.Cross, MarkerStyle.Diamond, MarkerStyle.Star6
            };

            return markers[i];
        }

        public static Color WhichColor(int i)
        {
            Color[] colors = new Color[] { Color.FromArgb(125, 0, 0, 255), Color.FromArgb(125, 255, 140, 0),  Color.FromArgb(125, 255, 0, 0), Color.FromArgb(125, 102, 205, 0),
                Color.FromArgb(125,128,0,128), Color.FromArgb(125,0,227,227), Color.FromArgb(125,108,108,108), Color.FromArgb(125,255, 105, 180), Color.FromArgb(125,173,216,230), Color.FromArgb(125,0,100,0), Color.FromArgb(125, 0, 0, 255), Color.FromArgb(125, 255, 140, 0),  Color.FromArgb(125, 255, 0, 0) };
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
            ColorList.Add("公立技專校院", colors[2]);
            ColorList.Add("私立技專校院", colors[3]);

            ColorList.Add("美洲", colors[0]);
            ColorList.Add("歐洲", colors[1]);
            ColorList.Add("亞洲", colors[2]);
            ColorList.Add("大洋洲", colors[3]);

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

            ColorList.Add("公職", colors[0]);
            ColorList.Add("英語類", colors[1]);
            ColorList.Add("非英語類", colors[2]);
            //ColorList.Add("其他", colors[3]);

            ColorList.Add("修讀學生", colors[0]);
            ColorList.Add("已取得學位學生", colors[1]);

            ColorList.Add("原住民", colors[0]);
            ColorList.Add("僑生", colors[1]);
            ColorList.Add("外國學生", colors[2]);

            ColorList.Add("教授", colors[0]);
            ColorList.Add("副教授", colors[1]);
            ColorList.Add("助理教授", colors[2]);
            ColorList.Add("86年03月21日前之助教", colors[3]);
            ColorList.Add("講師", colors[4]);
            ColorList.Add("軍護教師", colors[5]);

            ColorList.Add("博士", colors[0]);
            ColorList.Add("碩士", colors[1]);
            ColorList.Add("學士", colors[2]);
            ColorList.Add("專科", colors[3]);
            ColorList.Add("其他", colors[4]);

            ColorList.Add("專任", colors[0]);
            ColorList.Add("兼任", colors[1]);

            ColorList.Add("總比率", colors[4]);
            ColorList.Add("總人數", colors[4]);
            return ColorList[Name];
        }

        public static Color ReturnColorForNumber(string Name)
        {
            Color[] colors = new Color[] { Color.FromArgb(225, 0, 0, 255), Color.FromArgb(225, 255, 140, 0),  Color.FromArgb(225, 255, 0, 0), Color.FromArgb(225, 102, 205, 0),
                Color.FromArgb(225,128,0,128), Color.FromArgb(225,0,227,227), Color.FromArgb(225,108,108,108), Color.FromArgb(225,255, 105, 180), Color.FromArgb(225,173,216,230), Color.FromArgb(225,0,100,0) };

            Dictionary<string, Color> ColorList = new Dictionary<string, Color>();
            ColorList.Add("公立大學校院", colors[0]);
            ColorList.Add("私立大學校院", colors[1]);
            ColorList.Add("公立技專校院", colors[2]);
            ColorList.Add("私立技專校院", colors[3]);

            ColorList.Add("美洲", colors[0]);
            ColorList.Add("歐洲", colors[1]);
            ColorList.Add("亞洲", colors[2]);
            ColorList.Add("大洋洲", colors[3]);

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

            ColorList.Add("公職", colors[0]);
            ColorList.Add("英語類", colors[1]);
            ColorList.Add("非英語類", colors[2]);
            //ColorList.Add("其他", colors[3]);

            ColorList.Add("修讀學生", colors[0]);
            ColorList.Add("已取得學位學生", colors[1]);

            ColorList.Add("原住民", colors[0]);
            ColorList.Add("僑生", colors[1]);
            ColorList.Add("外國學生", colors[2]);

            ColorList.Add("教授", colors[0]);
            ColorList.Add("副教授", colors[1]);
            ColorList.Add("助理教授", colors[2]);
            ColorList.Add("86年03月21日前之助教", colors[3]);
            ColorList.Add("講師", colors[4]);
            ColorList.Add("軍護教師", colors[5]);

            ColorList.Add("博士", colors[0]);
            ColorList.Add("碩士", colors[1]);
            ColorList.Add("學士", colors[2]);
            ColorList.Add("專科", colors[3]);
            ColorList.Add("其他", colors[4]);

            ColorList.Add("專任", colors[0]);
            ColorList.Add("兼任", colors[1]);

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
            chart.Width = 900;
            chart.Height = 700;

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