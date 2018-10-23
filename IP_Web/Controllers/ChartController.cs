using IP_Web.Models;
using System;
using System.Collections;
using System.Collections.Generic;
using System.Drawing;
using System.Linq;
using System.Reflection;
using System.Web.Mvc;
using System.Web.UI.DataVisualization.Charting;

namespace IP_Web.Controllers
{
    [MyRequireSsl]
    [SwitchSsl(Redirect = true, Mode = SwitchSsl.Protocol.https)]
    [CheckSessionFilterAttribute]
    public class ChartController : BaseController
    {
        // GET: /Chart/
        public ChartController()
        {
            BrowseViewModels CheckBoxList = new BrowseViewModels();
            ViewData["SiteTitle"] = SiteBase.HEIP;
            BrowseViewModels CheckBoxListModel = new BrowseViewModels();
            //CheckBoxListHelper.CreateCheckComboBoxList(ref CheckBoxListModel, "SYS_RPT_STUDENT9");

            //ViewData["Area"] = CheckBoxListModel.CheckBoxList_Area_Model;
            //ViewData["Kind"] = CheckBoxListModel.CheckBoxList_Kind_Model;
            //ViewData["Type"] = CheckBoxListModel.CheckBoxList_Type_Model;
            //ViewData["DEP_DET_NAME"] = CheckBoxListModel.CheckBoxList_DepDetName_Model;
        }

        [CreateMenu]
        public ActionResult StudentClass()
        {
            return View();
        }

        [CreateMenu]
        public ActionResult TeacherClass()
        {
            return View();
        }

        [CreateMenu]
        public ActionResult ResearchClass()
        {
            return View();
        }

        [CreateMenu]
        public ActionResult SchoolClass()
        {
            return View();
        }

        [CreateMenu]
        public ActionResult OtherClass()
        {
            return View();
        }

        [CreateMenu]
        public ActionResult ChartIndex()
        {
            return View();
        }

        [CreateMenu]
        public ActionResult NewChartIndex()
        {
            return View();
        }

        #region TabPageChart

        public ActionResult TabPageChart()
        {
            return View();
        }

        #endregion TabPageChart

        public ActionResult TableauChart()
        {
            return View();
        }

        #region 淙's Chart TabPageChart

        [CreateMenu]
        public ActionResult S1_Chart_Index(string tableName)
        {
            IP_Web.Models.ChartQueryViewModels Model = new ChartQueryViewModels();

            ChartUiModelInterface UiInterface = new ChartUiModelInterface(tableName, Model);

            TempData[tableName] = Model;
            ViewData["School"] = Model.CheckBoxList_School_Model;
            return View(Model);
        }

        private class OrignAllFilter
        {
            public List<string> year { get; set; }
            public List<string> semester { get; set; }
            public List<string> school { get; set; }

            public OrignAllFilter()
            {
            }
        }

        //建立圖表篩選清單
        private List<FilterItemClass> ClassFilter(List<FilterItemClass> AllFilter, string[] filterElement)
        {
            OrignAllFilter Ofilter = new OrignAllFilter();
            Type t = Ofilter.GetType();

            foreach (PropertyInfo p in t.GetProperties(
    BindingFlags.Public | BindingFlags.NonPublic |
    BindingFlags.Instance | BindingFlags.Static))
            {
                List<string> TEMP = new List<string>();
                for (int i = 0; i < filterElement.Length; i++)
                {
                    string[] sep = filterElement[i].Split('-');

                    if (p.Name == sep[0])
                    {
                        p.GetValue(Ofilter, null);

                        TEMP.Add(sep[1]);
                        p.SetValue(Ofilter, TEMP, null);
                    }
                }
            }

            List<FilterItemClass> AllList = new List<FilterItemClass>();

            foreach (PropertyInfo p in t.GetProperties(
    BindingFlags.Public | BindingFlags.NonPublic |
    BindingFlags.Instance | BindingFlags.Static))
            {
                FilterItemClass temp = new FilterItemClass();
                temp.ItemName = p.Name;
                temp.ItemValue = (List<string>)p.GetValue(Ofilter, null);
                AllList.Add(temp);
            }

            return AllList;
        }

        public ActionResult S1_Chart(string ChartType, string tableEngName, string[] filterElement)
        {
            IP_Web.Models.ChartQueryViewModels Model = new ChartQueryViewModels();

            if (TempData[tableEngName] != null)
            {
                Model = TempData[tableEngName] as ChartQueryViewModels; ;
            }

            //針對refection使用
            tableEngName = tableEngName.Replace("-", "_");

            List<FilterItemClass> AllFilter = new List<FilterItemClass>();
            if (filterElement != null)
            {
                if (filterElement[0] != "")
                    AllFilter = ClassFilter(AllFilter, filterElement);
                else
                    AllFilter = null;
            }
            else
                AllFilter = null;

            GetChartModelInterface ObjectChartMethod = new GetChartModelInterface(ChartType, Model, tableEngName, AllFilter);

            System.Web.UI.DataVisualization.Charting.Chart c = SelectS1_ChartFormat(Model, ChartType);

            TempData[tableEngName] = Model;

            return Content(ChartModelHelper.ReturnChartView(c));
        }

        private System.Web.UI.DataVisualization.Charting.Chart SelectS1_ChartFormat(ChartQueryViewModels Model, string ChartType)
        {
            string ChartTitle = string.Empty;
            System.Web.UI.DataVisualization.Charting.Chart chart = ChartModelHelper.BuildSeriesChart(ChartType, ChartTitle);

            CurrentUserMgr ChartUser = new CurrentUserMgr();

            switch (ChartType)
            {
                case "Line":

                    #region 畫折線圖

                    IQueryable<ChartOutputFormat> result;
                    if (ChartUser.IsHeipTeam("整合平台"))
                    {
                        result = Model.TotalResult;
                    }
                    else
                    {
                        //var filter = Model.TotalResult;
                        result = (from x in Model.TotalResult where (x.ACTIVE == "Y") select x);
                    }

                    var filter = (from x in result select x.SCHOOL).Distinct();
                    foreach (var seriesName in filter)
                    {
                        Series AddNew = new Series(seriesName.ToString());
                        //隱藏預設的Legend Item
                        AddNew.IsVisibleInLegend = false;
                        chart.Series.Add(AddNew);
                    }

                    #region 自訂圖例

                    chart.Legends["圖例"].Docking = Docking.Bottom;
                    //chart.Legends["圖例"].Alignment = StringAlignment.Center;
                    chart.Legends["圖例"].LegendStyle = LegendStyle.Table;
                    //chart.Legends["圖例"].IsEquallySpacedItems = true;
                    // Disable auto-fitting of the legend text
                    //chart.Legends["圖例"].IsTextAutoFit = false;
                    //// Set new legend text font
                    chart.Legends["圖例"].Font = new Font("Trebuchet MS", 14);

                    int markerstyleIndexForLegends = 0;
                    foreach (var seriesName in chart.Series)
                    {
                        LegendItem l_customItem = new LegendItem { Name = seriesName.Name };

                        l_customItem.Cells.Add(new LegendCell() { CellType = LegendCellType.SeriesSymbol });
                        l_customItem.Cells.Add(new LegendCell() { CellType = LegendCellType.Text, Text = seriesName.Name, Alignment = ContentAlignment.TopLeft });

                        //l_customItem.Color = ChartModelHelper.ReturnColor(seriesName.Name);
                        l_customItem.Color = ChartModelHelper.WhichColor(markerstyleIndexForLegends);

                        l_customItem.ImageStyle = LegendImageStyle.Line;
                        //l_customItem.MarkerStyle = MarkerStyle.Circle;
                        //設定數列上的marker
                        l_customItem.MarkerStyle = ChartModelHelper.WhichMarker(markerstyleIndexForLegends);
                        l_customItem.MarkerSize = 14;

                        //l_customItem.MarkerColor = ChartModelHelper.ReturnColor(seriesName.Name);
                        l_customItem.MarkerColor = ChartModelHelper.WhichColor(markerstyleIndexForLegends);
                        chart.Legends["圖例"].CustomItems.Add(l_customItem);

                        markerstyleIndexForLegends++;
                    }

                    #endregion 自訂圖例

                    //針對每個Series塞值
                    foreach (var seriesName in chart.Series)
                    {
                        chart.Series[seriesName.Name].YValuesPerPoint = 3;

                        //設定數列的數據皆顯示在數列下方
                        chart.Series[seriesName.Name]["LabelStyle"] = "Bottom";

                        foreach (var item in result)
                        {
                            string ukindutype = item.SCHOOL;

                            //依據SeriesName填入相對應的值
                            if (seriesName.Name == ukindutype)
                            {
                                ArrayList a = new ArrayList();
                                if (item.SEMESTER == "0")
                                {
                                    a.Add(item.COUNT);
                                    a.Add(item.YEAR);
                                    a.Add(item.SEMESTER);
                                    chart.Series[ukindutype].Points.AddXY(item.YEAR, a.ToArray());
                                }
                                else
                                {
                                    a.Add(item.COUNT);
                                    a.Add(item.YEAR);
                                    a.Add(item.SEMESTER);
                                    chart.Series[ukindutype].Points.AddXY(item.SEMESTER, a.ToArray());
                                }
                                chart.Series[ukindutype].LabelFormat = "{0:#,##0.#####}";
                                //顯示圖的數據
                                chart.Series[ukindutype].IsValueShownAsLabel = true;
                                chart.Series[ukindutype].ChartType = SeriesChartType.Line;
                                //chart.Series[ukindutype].MarkerStyle = MarkerStyle.Circle;

                                //設定圖數據樣式
                                chart.Series[ukindutype].Font = new Font("Trebuchet MS", 12);
                            }
                        }
                    }

                    int markerstyleIndexForSeries = 0;
                    foreach (var seriesName in chart.Series)
                    {
                        //設定數列上的marker
                        chart.Series[seriesName.Name].MarkerStyle = ChartModelHelper.WhichMarker(markerstyleIndexForSeries);
                        chart.Series[seriesName.Name].MarkerSize = 15;
                        //設定折線圖的粗細
                        chart.Series[seriesName.Name].BorderWidth = 4;
                        markerstyleIndexForSeries++;
                    }

                    //string uniteForLine = "-" + new GetChartUnit().MethodGetChartUnit(Model.TableEngName) + "：";
                    foreach (var seriesName in chart.Series)
                    {
                        foreach (var item in result)
                        {
                            string ukindutype = item.SCHOOL;

                            //依據SeriesName設定相對應的ToolTip
                            if (seriesName.Name == ukindutype)
                            {
                                var points = seriesName.Points;
                                foreach (var p in points)
                                {
                                    switch (p.AxisLabel)
                                    {
                                        case "1":
                                            p.AxisLabel = p.YValues[1] + "-" + p.YValues[2];
                                            break;

                                        case "2":
                                            p.AxisLabel = p.YValues[1] + "-" + p.YValues[2];
                                            break;
                                    }
                                    p.ToolTip = p.AxisLabel + item.SCHOOL + item.D_1_COUNT + "：#VALY{#,##0.#####}";
                                }
                            }
                        }
                        chart.Series[seriesName.Name].SmartLabelStyle.Enabled = true;
                        chart.Series[seriesName.Name].SmartLabelStyle.AllowOutsidePlotArea = LabelOutsidePlotAreaStyle.No;
                        chart.Series[seriesName.Name].SmartLabelStyle.MovingDirection = LabelAlignmentStyles.TopLeft;
                    }

                    #region 設定X,Y軸、Line Chart的標題

                    string tSting = new GetChartTitle().MethodGetChartTitle(Model.TableEngName, "Line");

                    string unitForLineTitle = new GetChartUnit().MethodGetChartUnit(Model.TableEngName);
                    chart.ChartAreas[0].AxisY.Title = "單位：" + unitForLineTitle;
                    chart.Titles[0].Text = "歷年" + tSting + "(單位：" + unitForLineTitle + ")"; ;
                    Model.LineChartTitle = chart.Titles[0].Text;

                    chart.ChartAreas[0].AxisY.TextOrientation = System.Web.UI.DataVisualization.Charting.TextOrientation.Stacked;
                    if (chart.Series[0].Points[0].AxisLabel.ToString().Contains("-"))
                    {
                        chart.ChartAreas[0].AxisX.Title = "單位：學年度-學期";
                    }
                    else
                    {
                        chart.ChartAreas[0].AxisX.Title = "單位：學年度";
                    }
                    chart.ChartAreas[0].AxisX.TitleFont = new Font("Trebuchet MS", 12);
                    chart.ChartAreas[0].AxisY.TitleFont = new Font("Trebuchet MS", 12);

                    chart.ChartAreas[0].AxisX.TextOrientation = System.Web.UI.DataVisualization.Charting.TextOrientation.Horizontal;
                    chart.ChartAreas[0].AxisX.LabelStyle.Font = new Font("Trebuchet MS", 12);
                    chart.ChartAreas[0].AxisY.LabelStyle.Font = new Font("Trebuchet MS", 12);

                    if (Model.LineChartTitle.ToString().Contains("萬"))
                    { chart.ChartAreas[0].AxisY.LabelStyle.Format = "F2"; }
                    //if (Model.TableEngName == "ChartStudent2_1")
                        //chart.ChartAreas[0].AxisY.LabelStyle.Format = "F2";

                    #endregion 設定X,Y軸、Line Chart的標題

                    #region 自訂PointColor

                    int iLine = 0;
                    foreach (var seriesName in chart.Series)
                    {
                        //chart.Series[seriesName.Name].LabelForeColor = ChartModelHelper.ReturnColorForNumber(seriesName.Name);
                        chart.Series[seriesName.Name].LabelForeColor = ChartModelHelper.WhichColor(iLine);
                        foreach (var p in seriesName.Points)
                        {
                            //p.Color = ChartModelHelper.ReturnColor(seriesName.Name);
                            p.Color = ChartModelHelper.WhichColor(iLine);
                        }
                        iLine++;
                    }

                    #endregion 自訂PointColor

                    #endregion 畫折線圖

                    break;

                case "Pie":

                    #region 圓餅圖

                    //當查無資料時，執行以下內容
                    if (Model.SeriesIsEmpty == true)
                    {
                        ShowEmptyChart(chart);
                        Model.SeriesIsEmpty = false;
                        return chart;
                    }
                    chart.Series.Add("類別");
                    chart.Series["類別"].IsVisibleInLegend = false;
                    chart.Series["類別"].LegendText = "#VALX:[ #PERCENT{P2} ]"; //X軸 + 百分比
                    chart.Series["類別"].Label = "#VALX\n#VALY(#PERCENT{P2})"; //X軸 + 百分比

                    IQueryable<ChartOutputFormat> result_Pie;
                    if (ChartUser.IsHeipTeam("整合平台"))
                    {
                        result_Pie = Model.TotalResult;
                    }
                    else
                    {
                        //var filter = Model.TotalResult;
                        result_Pie = (from x in Model.TotalResult where (x.ACTIVE == "Y") select x);
                    }
                    //var result_Pie = Model.TotalResult;

                    //針對每個Series塞值
                    foreach (var item in result_Pie)
                    {
                        chart.Series["類別"].YValuesPerPoint = 1;
                        chart.Series["類別"].Points.AddXY(item.SCHOOL, item.COUNT);

                        //chart.Series["類別"].Label = "#VALY{#,##0.#####}\n(#VALY2{0.00}%)";
                        //chart.Series["類別"].LabelBackColor = Color.White;
                        //chart.Series["類別"].SmartLabelStyle.Enabled = true;
                        //chart.Series["類別"].SmartLabelStyle.AllowOutsidePlotArea = LabelOutsidePlotAreaStyle.No;
                        //chart.Series["類別"].SmartLabelStyle.IsMarkerOverlappingAllowed = false;
                        //chart.Series["類別"].SmartLabelStyle.MovingDirection = LabelAlignmentStyles.Center;
                        //chart.Series["類別"].SmartLabelStyle.MaxMovingDistance = 50;
                        //chart.Series["類別"].SmartLabelStyle.MinMovingDistance = 10;

                        chart.ChartAreas[0].Area3DStyle.Enable3D = false;
                        chart.ChartAreas[0].Area3DStyle.Inclination = 0;
                        chart.ChartAreas[0].Area3DStyle.LightStyle = LightStyle.None;

                        //顯示圖的數據
                        chart.Series["類別"].IsValueShownAsLabel = true;
                        chart.Series["類別"].ChartType = SeriesChartType.Pie;
                        //圖的數據顯示於圓餅圖外
                        chart.Series["類別"]["PieLabelStyle"] = "Inside";

                        //var points = chart.Series["類別"].Points;
                        //string UnitForPie = "-" + new GetChartUnit().MethodGetChartUnit(Model.TableEngName) + "：";
                        //foreach (var p in points)
                        //{
                        //    p.ToolTip = p.AxisLabel + UnitForPie + "比例:#PERCENT{P1}";
                        //    //if (p.AxisLabel == item.D_1_COUNT)
                        //    //{
                        //    p.Label = p.AxisLabel + "：#PERCENT{P1}";
                        //    //chart.Series["類別"].Label = item.D_1_COUNT + "：#VALY{#,##0.#####}\n(#VALY2{0.00}%)";
                        //    //}
                        //}
                    }
                    //設定圖數據樣式
                    chart.Series["類別"].Font = new Font("Times New Roman", 10);
                    chart.Series["類別"].BorderColor = Color.Gray;
                    chart.Series["類別"].BackSecondaryColor = Color.White;

                    Legend l11 = new Legend();
                    var Tpoints1 = chart.Series["類別"].Points;
                    int i1 = 0;

                    foreach (var p in Tpoints1)
                    {
                        //p.ToolTip = p.AxisLabel + unitForPie + "#VALY{#,##0.#####}";

                        LegendItem l1 = new LegendItem();

                        l1.Name = p.AxisLabel;

                        //l1.Color = ChartModelHelper.ReturnColor(p.AxisLabel);
                        l1.Color = ChartModelHelper.WhichColor(i1);
                        chart.Legends["圖例"].CustomItems.Add(l1);

                        //p.Color = ChartModelHelper.ReturnColor(p.AxisLabel);
                        p.Color = ChartModelHelper.WhichColor(i1);
                        i1++;
                    }
                    chart.Legends["圖例"].IsEquallySpacedItems = true;
                    chart.Legends["圖例"].Enabled = false;

                    #region 設定X, Y軸、Pie的標題

                    //Title Yt;

                    //string UnitForPieTitle = new GetChartUnit().MethodGetChartUnit(Model.TableEngName);
                    string ForPieTitle = new GetChartTitle().MethodGetChartTitle(Model.TableEngName, "Pie");
                    //Yt = new Title("單位：" + UnitForPieTitle, Docking.Bottom, new System.Drawing.Font("Trebuchet MS", 8, System.Drawing.FontStyle.Regular), System.Drawing.Color.FromArgb(00, 00, 00));

                    //chart.Titles.Add(Yt);
                    //chart.Titles[1].Position.Auto = false;
                    //chart.Titles[1].Position.X = 85;
                    //chart.Titles[1].Position.Y = 75;
                    //chart.Titles[1].Position.Width = 0;
                    //chart.Titles[1].Position.Height = 0;

                    //if (Initial == false)
                    //{
                    //    int wordIndex = Model.BarPieChartTitle.IndexOf('-');
                    //    string L2PieChartTitle = new ExeMethodCharSource().GetDataSource(Model.TableEngName).L2PieChartTitle;
                    //    chart.Titles[0].Text = L2PieChartTitle + Model.BarPieChartTitle.Substring(wordIndex + 1) + "(" + Model.Which + ")";
                    //}
                    //else
                    //{
                    string unitForPie = new GetChartUnit().MethodGetChartUnit(Model.TableEngName);
                    string yearForPie = (from x in result_Pie select x.YEAR).Distinct().First();
                    string semesterForPie = (from x in result_Pie select x.SEMESTER).Distinct().First();
                    //string unitForPie = new GetChartUnit().MethodGetChartUnit(Model.TableEngName);

                    //ChartTitle
                    if (semesterForPie == "0")
                    {
                        if (Model.TableEngName.Contains("WholeYear"))
                            chart.Titles[0].Text = yearForPie + "年度 " + ForPieTitle + "(單位：" + unitForPie + ")";
                        else
                            chart.Titles[0].Text = yearForPie + "學年度 " + ForPieTitle + "(單位：" + unitForPie + ")";
                    }
                    else
                        //chart.Titles[0].Text = yearForPie + "學年度-第" + semesterForPie + "學期" + ForPieTitle + "(單位：" + UnitForPieTitle + ")";
                        chart.Titles[0].Text = yearForPie + "學年度-第" + semesterForPie + "學期 " + ForPieTitle + "(單位：" + unitForPie + ")";

                    Model.BarPieChartTitle = chart.Titles[0].Text;
                    chart.Titles[0].Text = Model.BarPieChartTitle;

                    #endregion 設定X, Y軸、Pie的標題

                    #endregion 圓餅圖

                    break;

                case "Combine":

                    #region 畫折線&長條圖

                    IQueryable<ChartOutputFormat> Combine;
                    if (ChartUser.IsHeipTeam("整合平台"))
                    {
                        Combine = Model.TotalResult;
                    }
                    else
                    {
                        //var filter = Model.TotalResult;
                        Combine = (from x in Model.TotalResult where (x.ACTIVE == "Y") select x);
                    }
                    //var Combine = Model.TotalResult;

                    var filterCombine = (from x in Combine select x.SCHOOL).Distinct();
                    foreach (var seriesName in filterCombine)
                    {
                        Series AddNew = new Series(seriesName.ToString());
                        //隱藏預設的Legend Item
                        AddNew.IsVisibleInLegend = false;
                        chart.Series.Add(AddNew);
                    }

                    #region 自訂圖例

                    chart.Legends["圖例"].Docking = Docking.Bottom;
                    chart.Legends["圖例"].LegendStyle = LegendStyle.Table;
                    //chart.Legends["圖例"].Alignment = StringAlignment.Center;
                    //chart.Legends["圖例"].IsEquallySpacedItems = true;
                    // Disable auto-fitting of the legend text
                    //chart.Legends["圖例"].IsTextAutoFit = false;
                    //// Set new legend text font
                    chart.Legends["圖例"].Font = new Font("Trebuchet MS", 10);

                    int CombineLegendItems = 0;
                    foreach (var seriesName in chart.Series)
                    {
                        LegendItem l_customItem = new LegendItem { Name = seriesName.Name };

                        l_customItem.Cells.Add(new LegendCell() { CellType = LegendCellType.SeriesSymbol });
                        l_customItem.Cells.Add(new LegendCell() { CellType = LegendCellType.Text, Text = seriesName.Name, Alignment = ContentAlignment.TopLeft });

                        if (seriesName.Name == "總比率" || seriesName.Name == "總人數")
                        {
                            l_customItem.ImageStyle = LegendImageStyle.Line;
                            l_customItem.Color = ChartModelHelper.ReturnColor(seriesName.Name);

                            l_customItem.MarkerStyle = MarkerStyle.Circle;
                            l_customItem.MarkerSize = 10;
                            //l_customItem.MarkerColor = ChartModelHelper.ReturnColor(seriesName.Name);
                            l_customItem.MarkerColor = ChartModelHelper.WhichColor(CombineLegendItems);
                        }
                        else
                        {
                            l_customItem.ImageStyle = LegendImageStyle.Rectangle;
                            l_customItem.Color = ChartModelHelper.WhichColor(CombineLegendItems);
                        }

                        //l_customItem.Color = ChartModelHelper.ReturnColor(seriesName.Name);
                        //l_customItem.Color = ChartModelHelper.WhichColor(CombineLegendItems);

                        chart.Legends["圖例"].CustomItems.Add(l_customItem);

                        CombineLegendItems++;
                    }

                    #endregion 自訂圖例

                    //針對每個Series塞值
                    foreach (var seriesName in chart.Series)
                    {
                        chart.Series[seriesName.Name].YValuesPerPoint = 3;
                        foreach (var item in Combine)
                        {
                            string ukindutype = item.SCHOOL;

                            //依據SeriesName填入相對應的值
                            if (seriesName.Name == ukindutype)
                            {
                                ArrayList a = new ArrayList();
                                if (item.SEMESTER == "0")
                                {
                                    a.Add(item.COUNT);
                                    a.Add(item.YEAR);
                                    a.Add(item.SEMESTER);
                                    chart.Series[ukindutype].Points.AddXY(item.YEAR, a.ToArray());
                                }
                                else
                                {
                                    a.Add(item.COUNT);
                                    a.Add(item.YEAR);
                                    a.Add(item.SEMESTER);

                                    chart.Series[ukindutype].Points.AddXY(item.SEMESTER, a.ToArray());
                                }
                                chart.Series[ukindutype].LabelFormat = "{0:#,##0.#####}";
                                //顯示圖的數據
                                chart.Series[ukindutype].IsValueShownAsLabel = true;
                                if (ukindutype == "總比率" || ukindutype == "總人數")
                                {
                                    chart.Series[ukindutype].ChartType = SeriesChartType.Line;
                                    chart.Series[ukindutype].MarkerStyle = MarkerStyle.Circle;
                                    chart.Series[ukindutype].MarkerSize = 15;

                                    chart.Series[ukindutype].LabelForeColor = Color.Purple;
                                    //設定折線圖的粗細
                                    chart.Series[ukindutype].BorderWidth = 4;
                                }
                                else
                                {
                                    chart.Series[ukindutype].ChartType = SeriesChartType.Column;
                                }
                                //設定圖數據樣式
                                chart.Series[ukindutype].Font = new Font("Trebuchet MS", 12);
                            }
                        }
                    }

                    //string uniteForLine = "-" + new GetChartUnit().MethodGetChartUnit(Model.TableEngName) + "：";
                    foreach (var seriesName in chart.Series)
                    {
                        //設定數列名稱(含總字樣)的數據皆顯示在數列下方
                        if (seriesName.Name.Contains("總"))
                        {
                            chart.Series[seriesName.Name]["LabelStyle"] = "Bottom";
                            chart.Series[seriesName.Name].SmartLabelStyle.Enabled = true;
                            chart.Series[seriesName.Name].SmartLabelStyle.MovingDirection = LabelAlignmentStyles.TopLeft;
                        }
                        else
                        {
                            if (Model.TableEngName == "ChartStudent1_1")
                                chart.Series[seriesName.Name].SmartLabelStyle.Enabled = false;
                            else
                            {
                                chart.Series[seriesName.Name].SmartLabelStyle.Enabled = true;
                                chart.Series[seriesName.Name].SmartLabelStyle.MovingDirection = LabelAlignmentStyles.Top;
                            }
                        }
                        chart.Series[seriesName.Name].SmartLabelStyle.IsOverlappedHidden = false;
                        chart.Series[seriesName.Name].SmartLabelStyle.AllowOutsidePlotArea = LabelOutsidePlotAreaStyle.No;

                        foreach (var item in Combine)
                        {
                            string ukindutype = item.SCHOOL;

                            //依據SeriesName設定相對應的ToolTip
                            if (seriesName.Name == ukindutype)
                            {
                                var points = seriesName.Points;

                                foreach (var p in points)
                                {
                                    //設定數據底色
                                    //if (!seriesName.Name.Contains("總"))
                                    //p.LabelBackColor = Color.White;
                                    switch (p.AxisLabel)
                                    {
                                        case "1":
                                            p.AxisLabel = p.YValues[1] + "-" + p.YValues[2];
                                            break;

                                        case "2":
                                            p.AxisLabel = p.YValues[1] + "-" + p.YValues[2];
                                            break;
                                    }
                                    p.ToolTip = p.AxisLabel + item.SCHOOL + "：#VALY{#,##0.#####}";
                                    //設定數據僅呈現在數列的上方
                                    //p["LabelStyle"] = "Top";
                                }
                            }
                        }
                    }

                    //if(Model.TableEngName == "ChartStudent1_1")
                    //chart.Series[seriesName.Name].SmartLabelStyle.Enabled = true;

                    #region 設定X,Y軸、Chart的標題

                    string tStingForCombine = new GetChartTitle().MethodGetChartTitle(Model.TableEngName, "Combine");

                    string unitForCombineTitle = new GetChartUnit().MethodGetChartUnit(Model.TableEngName);
                    chart.ChartAreas[0].AxisY.Title = "單位：" + unitForCombineTitle;
                    chart.Titles[0].Text = "歷年" + tStingForCombine + "(單位：" + unitForCombineTitle + ")"; ;
                    Model.LineChartTitle = chart.Titles[0].Text;

                    chart.ChartAreas[0].AxisY.TextOrientation = System.Web.UI.DataVisualization.Charting.TextOrientation.Stacked;

                    if (chart.Series[0].Points[0].AxisLabel.ToString().Contains("-"))
                    {
                        chart.ChartAreas[0].AxisX.Title = "單位：學年度-學期";
                    }
                    else
                    {
                        chart.ChartAreas[0].AxisX.Title = "單位：學年度";
                    }
                    chart.ChartAreas[0].AxisX.TitleFont = new Font("Trebuchet MS", 12);
                    chart.ChartAreas[0].AxisY.TitleFont = new Font("Trebuchet MS", 12);

                    chart.ChartAreas[0].AxisX.TextOrientation = System.Web.UI.DataVisualization.Charting.TextOrientation.Horizontal;
                    chart.ChartAreas[0].AxisX.LabelStyle.Font = new Font("Trebuchet MS", 12);
                    chart.ChartAreas[0].AxisY.LabelStyle.Font = new Font("Trebuchet MS", 12);

                    if (Model.LineChartTitle.ToString().Contains("萬"))
                    { chart.ChartAreas[0].AxisY.LabelStyle.Format = "F2"; }
                    //if (Model.TableEngName == "ChartStudent2_1")
                        //chart.ChartAreas[0].AxisY.LabelStyle.Format = "F2";

                    #endregion 設定X,Y軸、Chart的標題

                    #region 自訂PointColor

                    int iCombine = 0;
                    foreach (var seriesName in chart.Series)
                    {
                        if (seriesName.Name == "總比率" || seriesName.Name == "總人數")
                        {
                            foreach (var p in seriesName.Points)
                            {
                                p.Color = ChartModelHelper.ReturnColor(seriesName.Name);
                                //p.Color = ChartModelHelper.WhichColor(iCombine);
                            }
                            iCombine++;
                        }
                        else
                        {
                            foreach (var p in seriesName.Points)
                            {
                                //p.Color = ChartModelHelper.ReturnColor(seriesName.Name);
                                p.Color = ChartModelHelper.WhichColor(iCombine);
                            }
                            iCombine++;
                        }
                    }

                    #endregion 自訂PointColor

                    #endregion 畫折線&長條圖

                    break;

                default:

                    #region 畫長條圖

                    //當查無資料時，執行以下內容
                    if (Model.SeriesIsEmpty == true)
                    {
                        ShowEmptyChart(chart);
                        Model.SeriesIsEmpty = false;
                        return chart;
                    }

                    chart.ChartAreas[0].Area3DStyle.Enable3D = false;
                    chart.ChartAreas[0].Area3DStyle.Inclination = 0;
                    // Set rotational angles
                    chart.ChartAreas[0].Area3DStyle.Rotation = 0;

                    chart.ChartAreas[0].Area3DStyle.LightStyle = LightStyle.None;

                    // Show chart with right-angled axes
                    chart.ChartAreas[0].Area3DStyle.IsRightAngleAxes = true;

                    IQueryable<ChartOutputFormat> result_Bar;
                    if (ChartUser.IsHeipTeam("整合平台"))
                    {
                        result_Bar = Model.TotalResult;
                    }
                    else
                    {
                        //var filter = Model.TotalResult;
                        result_Bar = (from x in Model.TotalResult where (x.ACTIVE == "Y") select x);
                    }
                    //result_Bar = Model.TotalResult;

                    #region BAR存在多個數列

                    //var Barfilter = (from x in result_Bar select x.D_1_COUNT).Distinct();
                    ////建立多個數列
                    //foreach (var seriesName in Barfilter)
                    //{
                    //    Series AddNew = new Series(seriesName.ToString());
                    //    //隱藏預設的Legend Item
                    //    AddNew.IsVisibleInLegend = false;
                    //    chart.Series.Add(AddNew);
                    //}
                    ////針對多個Series塞值
                    //foreach (var seriesName in chart.Series)
                    //{
                    //    chart.Series[seriesName.Name].YValuesPerPoint = 3;

                    //    foreach (var item in result_Bar)
                    //    {
                    //        string SeriesKind = item.D_1_COUNT;
                    //        //依據SeriesName填入相對應的值
                    //        if (seriesName.Name == SeriesKind)
                    //        {
                    //            ArrayList a = new ArrayList();
                    //            if (item.SEMESTER == "0")
                    //            {
                    //                a.Add(item.D_10_COUNT);
                    //                a.Add(item.YEAR);
                    //                a.Add(item.SEMESTER);
                    //                chart.Series[seriesName.Name].Points.AddXY(item.YEAR, a.ToArray());
                    //            }
                    //            else
                    //            {
                    //                a.Add(item.D_10_COUNT);
                    //                a.Add(item.YEAR);
                    //                a.Add(item.SEMESTER);

                    //                chart.Series[seriesName.Name].Points.AddXY(item.SEMESTER, a.ToArray());
                    //            }

                    //            //chart.Series[seriesName.Name].Points.AddXY(item.YEAR, item.D_10_COUNT);

                    //            chart.Series[seriesName.Name].Label = "#VALY{#,##0.#####}";
                    //            //chart.Series[seriesName.Name].SmartLabelStyle.Enabled = true;
                    //            //chart.Series[seriesName.Name].SmartLabelStyle.AllowOutsidePlotArea = LabelOutsidePlotAreaStyle.No;
                    //            //chart.Series[seriesName.Name].SmartLabelStyle.MovingDirection = LabelAlignmentStyles.Top;

                    //            //顯示圖的數據
                    //            chart.Series[seriesName.Name].IsValueShownAsLabel = true;
                    //            chart.Series[seriesName.Name].ChartType = SeriesChartType.Column;
                    //            //設定bar的寬度
                    //            //chart.Series[seriesName.Name]["PointWidth"] = "0.4";

                    //            //設定圖數據樣式
                    //            //chart.Series[seriesName.Name].Font = new Font("Times New Roman", 20);
                    //        }

                    //    }
                    //}

                    ////string UnitForBarNSeries = "-" + new GetChartUnit().MethodGetChartUnit(Model.TableEngName) + "：";
                    ////設定多個Series之ToolTip
                    ////string uniteForLine = "-" + new GetChartUnit().MethodGetChartUnit(Model.TableEngName) + "：";
                    //foreach (var seriesName in chart.Series)
                    //{
                    //    foreach (var item in result_Bar)
                    //    {
                    //        string ukindutype = item.D_1_COUNT;

                    //        //依據SeriesName設定相對應的ToolTip
                    //        if (seriesName.Name == ukindutype)
                    //        {
                    //            var points = seriesName.Points;
                    //            foreach (var p in points)
                    //            {
                    //                switch (p.AxisLabel)
                    //                {
                    //                    case "1":
                    //                        p.AxisLabel = p.YValues[1] + "." + p.YValues[2];
                    //                        break;
                    //                    case "2":
                    //                        p.AxisLabel = p.YValues[1] + "." + p.YValues[2];
                    //                        break;
                    //                }
                    //                p.ToolTip = p.AxisLabel + item.D_1_COUNT + "：#VALY{#,##0.#####}";
                    //            }
                    //        }
                    //    }
                    //    //chart.Series[seriesName.Name].SmartLabelStyle.Enabled = true;
                    //    //chart.Series[seriesName.Name].SmartLabelStyle.AllowOutsidePlotArea = LabelOutsidePlotAreaStyle.No;
                    //    //chart.Series[seriesName.Name].SmartLabelStyle.MovingDirection = LabelAlignmentStyles.Left;
                    //}

                    ////foreach (var seriesName in chart.Series)
                    ////{
                    ////    var Tpoints = chart.Series[seriesName.Name].Points;

                    ////    foreach (var p in Tpoints)
                    ////    {
                    ////        p.ToolTip = seriesName.Name + "：#VALY{#,##0.#####}";
                    ////    }
                    ////}

                    //#region 自訂Bar(多數列)PointColor
                    //foreach (var seriesName in chart.Series)
                    //{
                    //    foreach (var p in seriesName.Points)
                    //    {
                    //        p.Color = ChartModelHelper.ReturnColor(seriesName.Name);
                    //    }
                    //    chart.Series[seriesName.Name].BackSecondaryColor = Color.White;
                    //    //漸層
                    //    //chart.Series[seriesName.Name].BackGradientStyle = GradientStyle.DiagonalLeft;
                    //}
                    //#endregion

                    //#region 自訂Bar(多數列)圖例
                    //chart.Legends["圖例"].Docking = Docking.Right;
                    //chart.Legends["圖例"].Alignment = StringAlignment.Center;
                    //chart.Legends["圖例"].IsEquallySpacedItems = true;
                    //// Disable auto-fitting of the legend text
                    //chart.Legends["圖例"].IsTextAutoFit = false;
                    ////// Set new legend text font
                    //chart.Legends["圖例"].Font = new Font("Trebuchet MS", 9);

                    //foreach (var seriesName in chart.Series)
                    //{
                    //    LegendItem l_customItem = new LegendItem { Name = seriesName.Name };

                    //    l_customItem.Cells.Add(new LegendCell() { CellType = LegendCellType.SeriesSymbol });
                    //    l_customItem.Cells.Add(new LegendCell() { CellType = LegendCellType.Text, Text = seriesName.Name, Alignment = ContentAlignment.TopLeft });

                    //    l_customItem.Color = ChartModelHelper.ReturnColor(seriesName.Name);

                    //    //l_customItem.ImageStyle = LegendImageStyle.Marker;
                    //    //l_customItem.MarkerStyle = MarkerStyle.Square;
                    //    l_customItem.MarkerSize = 9;
                    //    l_customItem.MarkerColor = ChartModelHelper.ReturnColor(seriesName.Name);
                    //    //l_customItem.BackGradientStyle = GradientStyle.DiagonalLeft;
                    //    //l_customItem.BackSecondaryColor = Color.White;
                    //    chart.Legends["圖例"].CustomItems.Add(l_customItem);
                    //}
                    //chart.Legends["圖例"].Enabled = true;

                    //#endregion

                    #endregion BAR存在多個數列

                    #region BAR單一數列

                    string SeriesTitleName = "BarOneSeries";
                    chart.Series.Add(SeriesTitleName);
                    chart.Series[SeriesTitleName].IsVisibleInLegend = false;
                    chart.Series[SeriesTitleName]["PointWidth"] = "0.4";

                    //針對一個Series塞值
                    foreach (var item in result_Bar)
                    {
                        chart.Series[SeriesTitleName].YValuesPerPoint = 2;

                        if (item.SEMESTER == "0")
                        {
                            chart.Series[SeriesTitleName].Points.AddXY(item.SCHOOL, item.COUNT);
                        }
                        else
                        {
                            chart.Series[SeriesTitleName].Points.AddXY(item.SCHOOL, item.COUNT);
                        }

                        chart.Series[SeriesTitleName].Label = "#VALY{#,##0.#####} (#PERCENT{P2})";
                        chart.Series[SeriesTitleName].SmartLabelStyle.Enabled = true;
                        chart.Series[SeriesTitleName].SmartLabelStyle.AllowOutsidePlotArea = LabelOutsidePlotAreaStyle.No;
                        chart.Series[SeriesTitleName].SmartLabelStyle.MovingDirection = LabelAlignmentStyles.BottomLeft;

                        //chart.Series[SeriesTitleName].Points.AddXY(item.D_1_COUNT, item.D_10_COUNT);

                        //顯示圖的數據
                        chart.Series[SeriesTitleName].IsValueShownAsLabel = true;
                        chart.Series[SeriesTitleName].ChartType = SeriesChartType.Column;
                        //設定圖數據樣式
                        chart.Series[SeriesTitleName].Font = new Font("Trebuchet MS", 12);
                    }

                    //設定單一Series之ToolTip與圖例
                    Legend l = new Legend();
                    var Tpoints = chart.Series[SeriesTitleName].Points;

                    int i = 0;

                    //string UnitForBarOnSeries = new GetChartUnit().MethodGetChartUnit(Model.TableEngName);
                    foreach (var p in Tpoints)
                    {
                        p.ToolTip = p.AxisLabel + "：#VALY{#,##0.#####}";

                        LegendItem l1 = new LegendItem();
                        l1.Name = p.AxisLabel;

                        //l1.Color = ChartModelHelper.ReturnColor(p.AxisLabel);
                        l1.Color = ChartModelHelper.WhichColor(i);
                        //l1.BackGradientStyle = GradientStyle.DiagonalLeft;
                        //l1.BackSecondaryColor = Color.White;
                        chart.Legends["圖例"].CustomItems.Add(l1);

                        //p.Color = ChartModelHelper.ReturnColor(p.AxisLabel);
                        p.Color = ChartModelHelper.WhichColor(i);
                        //p.BackSecondaryColor = Color.White;
                        //p.BackGradientStyle = GradientStyle.DiagonalLeft;

                        i++;
                    }
                    chart.Legends["圖例"].IsEquallySpacedItems = true;
                    //關閉Legend
                    chart.Legends["圖例"].Enabled = false;
                    chart.Series[SeriesTitleName].BackSecondaryColor = Color.White;

                    #endregion BAR單一數列

                    #region 設定X,Y軸的標題

                    string unitForBar = new GetChartUnit().MethodGetChartUnit(Model.TableEngName);
                    string ForBarTitle = new GetChartTitle().MethodGetChartTitle(Model.TableEngName, "Bar");

                    chart.ChartAreas[0].AxisY.Title = "單位：" + unitForBar;
                    //}
                    chart.ChartAreas[0].AxisY.TextOrientation = System.Web.UI.DataVisualization.Charting.TextOrientation.Stacked;

                    //chart.ChartAreas[0].AxisX.Title = "單位：學年度";
                    //chart.ChartAreas[0].AxisX.TextOrientation = System.Web.UI.DataVisualization.Charting.TextOrientation.Horizontal;

                    string year = (from x in result_Bar select x.YEAR).Distinct().First();
                    string semester = (from x in result_Bar select x.SEMESTER).Distinct().First();

                    //ChartTitle
                    if (semester == "0")
                    {
                        if (Model.TableEngName.Contains("WholeYear"))
                            chart.Titles[0].Text = year + "年度 " + ForBarTitle + "(單位：" + unitForBar + ")";
                        else
                            chart.Titles[0].Text = year + "學年度 " + ForBarTitle + "(單位：" + unitForBar + ")";
                    }
                    else
                        chart.Titles[0].Text = year + "學年度-第" + semester + "學期 " + ForBarTitle + "(單位：" + unitForBar + ")";
                    Model.BarPieChartTitle = chart.Titles[0].Text;

                    chart.ChartAreas[0].AxisX.TitleFont = new Font("Trebuchet MS", 12);
                    //假如長條圖的bar超過4個，則轉X軸的標題
                    if (Tpoints.Count > 4)
                    {
                        chart.ChartAreas[0].AxisX.LabelStyle.Angle = 90;
                        chart.ChartAreas[0].AxisX.IntervalAutoMode = IntervalAutoMode.VariableCount;
                    }
                    chart.ChartAreas[0].AxisY.TitleFont = new Font("Trebuchet MS", 12);
                    chart.ChartAreas[0].AxisX.LabelStyle.Font = new Font("Trebuchet MS", 12);
                    chart.ChartAreas[0].AxisY.LabelStyle.Font = new Font("Trebuchet MS", 12);

                    if (Model.LineChartTitle.ToString().Contains("萬"))
                    { chart.ChartAreas[0].AxisY.LabelStyle.Format = "F2"; }
                    //if (Model.TableEngName == "ChartStudent2_1")
                        //chart.ChartAreas[0].AxisY.LabelStyle.Format = "F2";

                    #endregion 設定X,Y軸的標題

                    #endregion 畫長條圖

                    break;
            }
            if (Model.TableEngName == "ChartStudent1_1_SchoolName")
            {
                chart.ChartAreas[0].AxisY.LabelStyle.Format = "F2";
            }
            return chart;
        }

        //Show無資料的圖樣
        private void ShowEmptyChart(System.Web.UI.DataVisualization.Charting.Chart chart)
        {
            TextAnnotation annotation = new TextAnnotation();

            annotation.X = 33;
            annotation.Y = 47;
            annotation.Width = 40;
            annotation.Height = 20;
            annotation.Font = new System.Drawing.Font("Trebuchet MS", 12);
            //Title t = new Title(Title, Docking.Top, new System.Drawing.Font("Trebuchet MS", 12, System.Drawing.FontStyle.Bold), System.Drawing.Color.FromArgb(26, 59, 105));
            annotation.Text = "查無資料";
            chart.Annotations.Add(annotation);
        }

        #endregion 淙's Chart TabPageChart
    }
}