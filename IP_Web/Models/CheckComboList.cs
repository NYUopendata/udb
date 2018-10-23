using System.Collections.Generic;
using System.Linq;
using System.Web.Mvc;
using System.Text;
using IP_Web.ViewModels;
using System.Reflection;
using System;


namespace IP_Web.Models
{
    public static class CheckBoxListHelper
    {
        /// <summary>
        /// Builds a CheckBoxList with selected items.
        /// </summary>cc
        /// <param name="Name">Used in to name the collection of checkboxes</param>
        /// <param name="items">List<ListItems> items you want selected</param>
        /// <returns>Html</returns>
        public static string CheckBoxList(this HtmlHelper helper, string name, IEnumerable<SelectListItem> items, string check)
        {
            return CheckBoxList(helper, name, items, null, check);
        }

        public static string CheckBoxList(this HtmlHelper helper, string name, IEnumerable<SelectListItem> items, IDictionary<string, object> checkboxHtmlAttributes, string check)
        {
            StringBuilder output = new StringBuilder();

            foreach (var item in items)
            {
                var span = new TagBuilder("span");
                var checkboxList = new TagBuilder("input");
                checkboxList.MergeAttribute("type", "checkbox");
                checkboxList.MergeAttribute("name", name);
                checkboxList.MergeAttribute("value", item.Value);
                switch (check)
                {
                    case "1":
                        checkboxList.MergeAttribute("onclick", "chkall('1')");
                        break;
                    case "2":
                        checkboxList.MergeAttribute("onclick", "chkall('2')");
                        break;                    
                    case "3":
                        checkboxList.MergeAttribute("onclick", "CountClass()");
                        break;
                    case "4":
                        checkboxList.MergeAttribute("onclick", "Countdet()");
                        break;
                    case "5":
                        checkboxList.MergeAttribute("onclick", "CountGrade()");
                        break;
                    case "CountYear":
                        checkboxList.MergeAttribute("onclick", "CountYear()");
                        break;
                    case "CountYearTab3":
                        checkboxList.MergeAttribute("onclick", "CountYearTab3()");
                        break;
                    case "CountYearTab4":
                        checkboxList.MergeAttribute("onclick", "CountYearTab4()");
                        break;
                    case "CountFilter1":
                        checkboxList.MergeAttribute("onclick", "CountFilter1()");
                        break;
                    case "CountFilter2":
                        checkboxList.MergeAttribute("onclick", "CountFilter2()");
                        break;
                    default:
                        checkboxList.MergeAttribute("onclick", "CountSchool()");
                        break;
                }

                // Check to see if it’s checked
                if (item.Selected)
                    checkboxList.MergeAttribute("checked", "checked");

                // Add any attributes
                if (checkboxHtmlAttributes != null)
                    checkboxList.MergeAttributes(checkboxHtmlAttributes);

                checkboxList.SetInnerText(item.Text);
                span.InnerHtml = checkboxList.ToString(TagRenderMode.SelfClosing) + "&nbsp&nbsp" + item.Text;

                output.Append(span);
                //output.Append(item.Text);
                //output.Append(checkboxList.ToString(TagRenderMode.SelfClosing));
                
                //output.Append("&nbsp&nbsp" + item.Text);
            }

            return output.ToString();
        }

        public static string RadioBoxList(this HtmlHelper helper, string name, IEnumerable<SelectListItem> items, string check)
        {
            return RadioBoxList(helper, name, items, null, check);
        }

        public static string RadioBoxList(this HtmlHelper helper, string name, IEnumerable<SelectListItem> items, IDictionary<string, object> checkboxHtmlAttributes, string check)
        {
            StringBuilder output = new StringBuilder();
            int i = 0;
            foreach (var item in items)
            {
                
                var span = new TagBuilder("span");
                var checkboxList = new TagBuilder("input");
                checkboxList.MergeAttribute("type", "radio");
                checkboxList.MergeAttribute("name", name);
                checkboxList.MergeAttribute("value", item.Value);
                                
                //if (item.Selected)
                    //checkboxList.MergeAttribute("checked", "checked");

                // Add any attributes
                if (checkboxHtmlAttributes != null)
                    checkboxList.MergeAttributes(checkboxHtmlAttributes);

                checkboxList.SetInnerText(item.Text);
                span.InnerHtml = checkboxList.ToString(TagRenderMode.SelfClosing) + "&nbsp&nbsp" + item.Text;

                output.Append(span);
                //output.Append(item.Text);
                //output.Append(checkboxList.ToString(TagRenderMode.SelfClosing));

                //output.Append("&nbsp&nbsp" + item.Text);
                i++;
            }

            return output.ToString();
        }

        public static string CustomCheckBox(this HtmlHelper helper, string name, SelectListItem item, string check)
        {
            return CustomCheckBox(helper, name, item, null, check);
        }

        public static string CustomCheckBox(this HtmlHelper helper, string name, SelectListItem item, IDictionary<string, object> checkboxHtmlAttributes, string check)
        {
            StringBuilder output = new StringBuilder();
            var checkboxList = new TagBuilder("input");
            checkboxList.MergeAttribute("type", "checkbox");
            checkboxList.MergeAttribute("name", name);
            checkboxList.MergeAttribute("value", item.Value);
            switch (check)
            {
                case "1":
                    //checkboxList.MergeAttribute("onchange", "chkall('1')");
                    checkboxList.MergeAttribute("onclick", "chkall('1')");
                    break;
                case "2":
                    checkboxList.MergeAttribute("onclick", "chkall('2')");
                    break;
                case "3":
                    checkboxList.MergeAttribute("onclick", "CountClass()");
                    break;
                case "4":
                    checkboxList.MergeAttribute("onclick", "Countdet()");
                    break;
                case "5":
                    checkboxList.MergeAttribute("onclick", "CountGrade()");
                    break;
                case "CountYear":
                    checkboxList.MergeAttribute("onclick", "CountYear()");
                    break;
                case "CountNation":
                    checkboxList.MergeAttribute("onclick", "CountNation()");
                    break;
                case "CountRace":
                    checkboxList.MergeAttribute("onclick", "CountRace()");
                    break;
                case "CountState":
                    checkboxList.MergeAttribute("onclick", "chkall('3')");
                    break;
                case "CountStaticLV":
                    checkboxList.MergeAttribute("onclick", "CountStaticLV()");
                    break;
                case "CountStaticDNS":
                    checkboxList.MergeAttribute("onclick", "CountStaticDNS()");
                    break;                
                case "CountAreaName":
                    checkboxList.MergeAttribute("onclick", "CountAreaName()");
                    break;                
                case "CountFilter1":
                    checkboxList.MergeAttribute("onclick", "CountFilter1()");
                    break;                                    
                case "CountFilter2":
                    checkboxList.MergeAttribute("onclick", "CountFilter2()");
                    break;
                case "CountFilter4":
                    checkboxList.MergeAttribute("onclick", "CountFilter4()");
                    break;
                case "CountFilter5":
                    checkboxList.MergeAttribute("onclick", "CountFilter5()");
                    break;
                case "CountSchoolTab2"://用於圖表分析
                    checkboxList.MergeAttribute("onclick", "CountSchoolTab2()");
                    break;
                case "CountSchoolTab3":
                    checkboxList.MergeAttribute("onclick", "CountSchoolTab3()");
                    break;
                case "CountSchoolTab4":
                    checkboxList.MergeAttribute("onclick", "CountSchoolTab4()");
                    break;
                case "CountSchoolTab5":
                    checkboxList.MergeAttribute("onclick", "CountSchoolTab5()");
                    break;
                case "CountTopSchool":
                    checkboxList.MergeAttribute("onclick", "CountTopSchool()");
                    break;
                default:
                    checkboxList.MergeAttribute("onclick", "CountSchool()");
                    break;
            }

            // Check to see if it’s checked
            if (item.Selected)
                checkboxList.MergeAttribute("checked", "checked");

            // Add any attributes
            if (checkboxHtmlAttributes != null)
                checkboxList.MergeAttributes(checkboxHtmlAttributes);

            checkboxList.SetInnerText(item.Text);
            output.Append(checkboxList.ToString(TagRenderMode.SelfClosing));
            output.Append("&nbsp&nbsp" + item.Text);
            return output.ToString();
        }
                
        public static void CreateRaceCheckComboBox(ref BrowseViewModels model)
        {
            BaseBag Race = new BaseBag(@"SELECT DATA_ID, DATA_NAME FROM SSYS_COMBOBOX_LIST C1 WHERE C1.DATA_TYPE = 'NATICE_RACE'", "", "DATA_ID", "DATA_NAME");
            Race.Bind();
            model.CheckBoxList_Race_Model = Race.FecthListItem().ToList();
        }

        //國別checkbox
        public static void CreateNationCheckComboBox(BaseBag Take, BrowseViewModels model)
        {
            Take = new BaseBag(@"SELECT dbo.Padleft( NATION_ID,'0',3) AS NATION_ID, NAME FROM SYS_NATION", "", "NATION_ID", "NAME");
            Take.Bind();
            model.CheckBoxList_Nation_Model = Take.FecthListItem().ToList();
        }

        //洲別checkbox
        public static void CreateStateCheckComboBox(ref BrowseViewModels model)
        {
            //BaseBag State = new BaseBag(@"SELECT SL.DATA_ID, SL.DATA_NAME FROM SSYS_COMBOBOX_LIST AS SL WHERE SL.DATA_TYPE = 'STATE'", "", "DATA_ID", "DATA_NAME");
            BaseBag State = new BaseBag(@"select DISTINCT SL.DATA_ID,SL.DATA_NAME from SYS_NATION SN
left join SSYS_COMBOBOX_LIST SL ON SN.STATE = SL.DATA_ID and SL.DATA_TYPE = 'STATE'", "", "DATA_ID", "DATA_NAME");
            State.Bind();
            model.CheckBoxList_State_Model = State.FecthListItem().ToList();
        }

        //學生在學情形HK/China checkbox
        public static void CreateStudyTypeCheckComboBox(ref BrowseViewModels model)
        {
            BaseBag StudyType = new BaseBag(@"SELECT 
SL1.DATA_ID, SL1.DATA_NAME
FROM
SSYS_COMBOBOX_LIST AS SL1 
WHERE 
SL1.DATA_TYPE = 'STUDY_SITUATION'", "", "DATA_ID", "DATA_NAME");
            StudyType.Bind();
            model.CheckBoxList_StudyType_Model = StudyType.FecthListItem().ToList();
        }

        //證照CEFB1 checkbox
        public static void CreateCEFB1CheckComboBox(ref BrowseViewModels model)
        {            
            SelectListItem a = new SelectListItem();
            a.Selected = false; a.Text = "是"; a.Value = "Y";
            SelectListItem b = new SelectListItem();
            b.Selected = false; b.Text = "否"; b.Value = "N";
            

            model.CheckBoxList_CEFB1_Model = new List<SelectListItem>();
            model.CheckBoxList_CEFB1_Model.Add(a);
            model.CheckBoxList_CEFB1_Model.Add(b);            
        }

        //學生身份類別 HK/Overseas/HK checkbox
        public static void CreateStudent_StatusCheckComboBox(ref BrowseViewModels model)
        {
            BaseBag Status = new BaseBag(@"SELECT SL.DATA_ID, SL.DATA_NAME FROM SSYS_COMBOBOX_LIST AS SL WHERE SL.DATA_TYPE = 'STUDENT_STATUS' AND SL.DATA_ID NOT IN('Foreign', 'Native', 'Total')", "", "DATA_ID", "DATA_NAME");
            Status.Bind();
            model.CheckBoxList_StudentStatus_Model = Status.FecthListItem().ToList();
        }

        //授予學位 checkbox
        public static void CreateDegreeCheckComboBox(ref BrowseViewModels model)
        {
            BaseBag Degree = new BaseBag(@"SELECT SL.DATA_ID, SL.DATA_NAME FROM SSYS_COMBOBOX_LIST SL WHERE SL.DATA_TYPE = 'LEVEL' AND DATA_ID NOT IN('5', '2', 'X', 'C')", "", "DATA_ID", "DATA_NAME");
            Degree.Bind();
            model.CheckBoxList_Degree_Model = Degree.FecthListItem().ToList();

            //副學士及學士、學士及碩士、碩士及博士、學士及碩士及博士
            SelectListItem a = new SelectListItem();
            a.Selected = false; a.Text = "副學士及學士"; a.Value = "XX1";
            SelectListItem b = new SelectListItem();
            b.Selected = false; b.Text = "學士及碩士"; b.Value = "XX2";
            SelectListItem c = new SelectListItem();
            c.Selected = false; c.Text = "碩士及博士"; c.Value = "XX3";
            SelectListItem d = new SelectListItem();
            d.Selected = false; d.Text = "學士及碩士及博士"; d.Value = "XX4";


            model.CheckBoxList_Degree_Model.Add(a);
            model.CheckBoxList_Degree_Model.Add(b);
            model.CheckBoxList_Degree_Model.Add(c);
            model.CheckBoxList_Degree_Model.Add(d);
        }

        //來臺進修、交流期間 checkbox
        public static void CreateDateTypeCheckComboBox(ref BrowseViewModels model)
        {
            BaseBag DateType = new BaseBag(@"SELECT SL2.DATA_ID, SL2.DATA_NAME FROM SSYS_COMBOBOX_LIST SL2 WHERE SL2.DATA_TYPE = 'COMMUNICATE_TIME'", "", "DATA_ID", "DATA_NAME");
            DateType.Bind();
            model.CheckBoxList_DateType_Model = DateType.FecthListItem().ToList();
        }

        //實習場所、證明文件 checkbox
        public static void CreateTrainCheckComboBox(ref BrowseViewModels model)
        {
            BaseBag TrainArea = new BaseBag(@"SELECT SL.DATA_ID, SL.DATA_NAME FROM SSYS_COMBOBOX_LIST SL WHERE SL.DATA_TYPE = 'TRAINING_AREA'", "", "DATA_ID", "DATA_NAME");
            TrainArea.Bind();
            model.CheckBoxList_TrainArea_Model = TrainArea.FecthListItem().ToList();

            BaseBag Proof = new BaseBag(@"SELECT SL.DATA_ID, CASE WHEN DATA_NAME = '其他' THEN '其他證明文件' ELSE DATA_NAME END AS DATA_NAME FROM SSYS_COMBOBOX_LIST SL WHERE SL.DATA_TYPE = 'PROOF_DATA'", "", "DATA_ID", "DATA_NAME");
            Proof.Bind();
            model.CheckBoxList_Proof_Model = Proof.FecthListItem().ToList();
        }

        //統計處-日夜別 checkbox
        public static void CreateStaticDNSComboBox(BaseBag Take, BrowseViewModels model)
        {
            Take = new BaseBag(@"SELECT DATA_ID, DATA_NAME FROM SSYS_COMBOBOX_LIST WHERE DATA_TYPE = 'STATIC_DNS'", "", "DATA_ID", "DATA_NAME");
            Take.Bind();
            model.CheckBoxList_StaticDNS_Model = Take.FecthListItem().ToList();
        }

        //統計處-等級別 checkbox
        public static void CreateStaticLevelComboBox(BaseBag Take, BrowseViewModels model)
        {
            Take = new BaseBag(@"SELECT DATA_ID, DATA_NAME FROM SSYS_COMBOBOX_LIST WHERE DATA_TYPE = 'STATIC_LEVEL'", "", "DATA_ID", "DATA_NAME");
            Take.Bind();
            model.CheckBoxList_StaticLV_Model = Take.FecthListItem().ToList();
        }               
               
        //教師專兼任、職級 checkbox
        public static void CreateTeacherCheckComboBox(ref BrowseViewModels model)
        {
            BaseBag Position = new BaseBag(@"SELECT DATA_ID, DATA_NAME FROM SSYS_COMBOBOX_LIST WHERE DATA_TYPE = 'WORK_TYPE'", "", "DATA_ID", "DATA_NAME");
            Position.Bind();
            model.CheckBoxList_Position_Model = Position.FecthListItem().ToList();

            BaseBag Rank = new BaseBag(@"SELECT DATA_ID, DATA_NAME FROM SSYS_COMBOBOX_LIST WHERE DATA_TYPE='RANK' ORDER BY SORTING_CODE", "", "DATA_ID", "DATA_NAME");
            Rank.Bind();
            model.CheckBoxList_Rank_Model = Rank.FecthListItem().ToList();
        }

        //教師專兼任checkbox
        public static List<SelectListItem> CreateTeacherPositionCheckBox(BaseBag Take, BrowseViewModels model)
        {
            Take = new BaseBag(@"SELECT DATA_ID, DATA_NAME FROM SSYS_COMBOBOX_LIST WHERE DATA_TYPE = 'WORK_TYPE'", "", "DATA_ID", "DATA_NAME");
            Take.Bind();

            return Take.FecthListItem().ToList();
        }

        //教師專兼任checkbox
        public static List<SelectListItem> CreateTeacherSECONDMENTCheckBox()
        {
            List<SelectListItem> SECONDMENT = new List<SelectListItem>();
            //編制內/編制外
            SelectListItem Item1 = new SelectListItem();
            Item1.Selected = false; Item1.Text = "編制內"; Item1.Value = "IN";
            SelectListItem Item2 = new SelectListItem();
            Item2.Selected = false; Item2.Text = "編制外"; Item2.Value = "OUT";

            SECONDMENT.Add(Item1);
            SECONDMENT.Add(Item2);
            return SECONDMENT;
        }

        //本國籍/外國籍checkbox
        public static List<SelectListItem> CreateTAIWANCheckBox()
        {
            List<SelectListItem> TAIWAN = new List<SelectListItem>();
            //編制內/編制外
            SelectListItem Item1 = new SelectListItem();
            Item1.Selected = false; Item1.Text = "本國籍"; Item1.Value = "Y";
            SelectListItem Item2 = new SelectListItem();
            Item2.Selected = false; Item2.Text = "外國籍"; Item2.Value = "N";

            TAIWAN.Add(Item1);
            TAIWAN.Add(Item2);
            return TAIWAN;
        }
        //教師聘書職級任checkbox
        public static List<SelectListItem> CreateTeacherRankCheckBox(BaseBag Take, BrowseViewModels model)
        {
            Take = new BaseBag(@"SELECT DATA_ID, DATA_NAME FROM SSYS_COMBOBOX_LIST WHERE DATA_TYPE='RANK' ORDER BY SORTING_CODE", "", "DATA_ID", "DATA_NAME");
            Take.Bind();

            return Take.FecthListItem().ToList();
        }
        //三分類
        private static void CreateThreeKindCheckBox(BaseBag Take, BrowseViewModels model)
        {
            Take = new BaseBag(@"SELECT DISTINCT KIND, COUNT(*) AS KIND_ID FROM SYS_DEP_CODE GROUP BY KIND ORDER BY KIND", "", "KIND_ID", "KIND");
            Take.Bind();
            model.CheckBoxList_ThreeKind_Model = Take.FecthListItem().ToList();
        }
        //學門
        private static void CreateDisciplineCheckBox(BaseBag Take, BrowseViewModels model)
        {            
            Take = new BaseBag(@"SELECT DISTINCT DISCIPLINE_ID, DISCIPLINE_NAME FROM SYS_DEP_CODE WHERE NOT DISCIPLINE_NAME = '其他學門' AND ACTIVE='Y' ORDER BY DISCIPLINE_ID", "", "DISCIPLINE_ID", "DISCIPLINE_NAME");
            Take.Bind();
            model.CheckBoxList_dicDiscipline_Model = Take.FecthListItem().ToList();
        }
        //學類
        private static void CreateClassNameCheckBox(BaseBag Take, BrowseViewModels model)
        {
            
            Take = new BaseBag(@"SELECT DISTINCT CLASS_NAME, CLASS_ID FROM SYS_DEP_CODE WHERE ACTIVE='Y' ORDER BY CLASS_ID", "", "CLASS_ID", "CLASS_NAME");
            Take.Bind();
            model.CheckBoxList_ClassName_Model = Take.FecthListItem().ToList();
        }

        #region 新統計處代碼checkbox
        private static void CreateIscedLevel1(BaseBag Take, BrowseViewModels model)
        {
            Take = new BaseBag(@"select Distinct ISCED_ID, CHT_NAME + '領域' as CHT_NAME FROM [HEIP].[dbo].[STAT_ISCED] where ISCED_LEVEL = 1", "", "ISCED_ID", "CHT_NAME");
            Take.Bind();
            model.CheckBoxList_IscedLevel1_Model = Take.FecthListItem().ToList();
        }        
        private static void CreateIscedLevel2(BaseBag Take, BrowseViewModels model)
        {
            Take = new BaseBag(@"select Distinct ISCED_ID, CHT_NAME + '學門' as CHT_NAME FROM [HEIP].[dbo].[STAT_ISCED] where ISCED_LEVEL = 2", "", "ISCED_ID", "CHT_NAME");
            Take.Bind();
            model.CheckBoxList_IscedLevel2_Model = Take.FecthListItem().ToList();
        }        
        private static void CreateIscedLevel3(BaseBag Take, BrowseViewModels model)
        {

            Take = new BaseBag(@"select Distinct ISCED_ID, CHT_NAME + '學類' as CHT_NAME FROM [HEIP].[dbo].[STAT_ISCED] where ISCED_LEVEL = 3", "", "ISCED_ID", "CHT_NAME");
            Take.Bind();
            model.CheckBoxList_IscedLevel3_Model = Take.FecthListItem().ToList();
        }
        private static void CreateIscedLevel4(BaseBag Take, BrowseViewModels model)
        {

            Take = new BaseBag(@"select Distinct ISCED_ID, CHT_NAME + '細學類' as CHT_NAME FROM [HEIP].[dbo].[STAT_ISCED] where ISCED_LEVEL = 4", "", "ISCED_ID", "CHT_NAME");
            Take.Bind();
            model.CheckBoxList_IscedLevel4_Model = Take.FecthListItem().ToList();
        }
        #endregion

        //年級
        private static void CreateGradeCheckBox(BrowseViewModels model)
        {   
            BaseBag Grade = new BaseBag(@"SELECT * FROM SSYS_COMBOBOX_LIST WHERE DATA_TYPE='GRADE' ORDER BY SORTING_CODE", "", "DATA_ID", "DATA_NAME");
            Grade.Bind();
            model.CheckBoxList_Grade_Model = Grade.FecthListItem().ToList();
        }

        //學制(高教、技專合併版(不含"不分學制")
        private static void CreateDepDetCheckBox(BrowseViewModels model)
        {
            BaseBag Take;

            Take = new BaseBag(@"SELECT DATA_ID,DATA_NAME FROM SSYS_COMBOBOX_LIST WHERE DATA_TYPE='EDU_SYSTEM' AND DATA_ID NOT IN ('Other') ORDER BY SORTING_CODE", "", "DATA_ID", "DATA_NAME");
            Take.Bind();
            model.CheckBoxList_DEP_DET_ID_Model = Take.FecthListItem().ToList();
        }
        //學制(高教、技專合併版(含不分學制)
        private static void CreateAllDepDetCheckBox(BrowseViewModels model)
        {
            BaseBag Take;

            Take = new BaseBag(@"SELECT DATA_ID,DATA_NAME FROM SSYS_COMBOBOX_LIST WHERE DATA_TYPE='EDU_SYSTEM' ORDER BY SORTING_CODE", "", "DATA_ID", "DATA_NAME");
            Take.Bind();
            model.CheckBoxList_DEP_DET_ID_Model = Take.FecthListItem().ToList();
        }
        //學制(高教、技專合併版(不含"不分學制"；不含進修學制)
        private static void 整合日間學制(BrowseViewModels model)
        {
            BaseBag Take;

            Take = new BaseBag(@"SELECT DATA_ID,DATA_NAME FROM SSYS_COMBOBOX_LIST WHERE DATA_TYPE='EDU_SYSTEM' AND DATA_ID NOT IN ('Other','2T','4T','MT') ORDER BY SORTING_CODE", "", "DATA_ID", "DATA_NAME");
            Take.Bind();
            model.CheckBoxList_DEP_DET_ID_Model = Take.FecthListItem().ToList();
        }
        //整合日間學制_學士_副學士
        private static void 整合日間學制_學士_副學士(BrowseViewModels model)
        {
            BaseBag Take;

            Take = new BaseBag(@"SELECT DATA_ID,DATA_NAME FROM SSYS_COMBOBOX_LIST WHERE DATA_TYPE='EDU_SYSTEM' AND DATA_ID IN ('2R','5','4R') ORDER BY SORTING_CODE", "", "DATA_ID", "DATA_NAME");
            Take.Bind();
            model.CheckBoxList_DEP_DET_ID_Model = Take.FecthListItem().ToList();
        }

        //暫時的學年
        private static void CreateTempYearCheckBox(BrowseViewModels model)
        {            
            SelectListItem a = new SelectListItem();
            a.Selected = false; a.Text = "105"; a.Value = "105";
            //SelectListItem b = new SelectListItem();
            //b.Selected = false; b.Text = "100"; b.Value = "100";

            model.CheckBoxList_YEAR_Model = new List<SelectListItem>();
            model.CheckBoxList_YEAR_Model.Add(a);
            //model.CheckBoxList_YEAR_Model.Add(b);            
        }
        
        public static void CreateStaticCheckBox(ref BrowseViewModels model, string dbTable)
        {                        
            BaseBag Take;
            //學年

            if (model.TableEngName == "Research33-1")
            {
                Take = new BaseBag(@"SELECT YEAR FROM SYS_RPT_MST WHERE RPT_MST_KEY IN(
SELECT DISTINCT RPT_MST_KEY FROM " + dbTable + ") AND YEAR not in ('100','101','102') ORDER BY YEAR", "", "YEAR", "YEAR");
            }
            else
            {
                if (model.TableEngName == "Student13-3")
                {
                    Take = new BaseBag(@"SELECT DISTINCT YEAR FROM " + dbTable + " Where YEAR <> 99 ORDER BY YEAR", "", "YEAR", "YEAR");
                }
                else if (dbTable.Contains("SUM") || dbTable.Contains("["))
                {
                    Take = new BaseBag(@"SELECT DISTINCT YEAR FROM " + dbTable + " ORDER BY YEAR", "", "YEAR", "YEAR");
                }
                else if (model.TableEngName == "CountDepartment")
                {
                    Take = new BaseBag(@"SELECT DISTINCT YEAR FROM " + dbTable + " ORDER BY YEAR", "", "YEAR", "YEAR");
                }
                
                else if (model.TableEngName == "Student22-3")
                {
                    Take = new BaseBag(@"SELECT YEAR FROM SYS_RPT_MST WHERE RPT_MST_KEY IN(
SELECT DISTINCT RPT_MST_KEY FROM " + dbTable + " WHERE G_TYPE = 'Fresh') ORDER BY YEAR", "", "YEAR", "YEAR");
                }
                else if (model.TableEngName == "Student22-1-1" || model.TableEngName == "Student22-2-1" || model.TableEngName == "Student22-1-2" || model.TableEngName == "Student22-2-2")
                {
                    Take = new BaseBag(@"SELECT YEAR FROM SYS_RPT_MST WHERE RPT_MST_KEY IN(
SELECT DISTINCT RPT_MST_KEY FROM " + dbTable + " WHERE G_TYPE = 'FullYear' )  ORDER BY YEAR", "", "YEAR", "YEAR");
                }
                else if (model.TableEngName == "Teacher05-1" || model.TableEngName == "Teacher08-1")
                {
                    Take = new BaseBag(@"SELECT DISTINCT YEAR FROM SYS_RPT_MST WHERE RPT_MST_KEY IN(
SELECT DISTINCT RPT_MST_KEY FROM " + dbTable + " WHERE SYS_RPT_MST.YEAR <> 100 )  ORDER BY YEAR", "", "YEAR", "YEAR");
                }
                else if (model.TableEngName == "Finance03-1" || model.TableEngName == "Finance04-1")
                {
                    Take = new BaseBag(@"SELECT DISTINCT YEAR FROM " + dbTable + @" S8 JOIN SYS_RPT_MST AS RM ON RM.RPT_MST_KEY = S8.RPT_MST_KEY
JOIN SYS_B_UNIVERSITY U ON S8.UNIVERSITY_KEY = U.UNIVERSITY_KEY WHERE U.UNIVERSITY_KIND = 'Private' ORDER BY YEAR", "", "YEAR", "YEAR");
                }
                else
                {
                    Take = new BaseBag(@"SELECT YEAR FROM SYS_RPT_MST WHERE RPT_MST_KEY IN(
SELECT DISTINCT RPT_MST_KEY FROM " + dbTable + ") ORDER BY YEAR", "", "YEAR", "YEAR");
                }
            }
            Take.Bind();
            model.CheckBoxList_YEAR_Model = Take.FecthListItem().ToList();

            Take = new BaseBag(@"SELECT DATA_ID, CASE DATA_NAME WHEN '上學期' THEN '上學期(第1學期)' ELSE '下學期(第2學期)' END AS DATA_NAME
FROM SSYS_COMBOBOX_LIST WHERE DATA_TYPE = 'SEMESTER' AND DATA_ID NOT IN('0')", "", "DATA_ID", "DATA_NAME");
            Take.Bind();
            model.CheckBoxList_SEMESTER_Model = Take.FecthListItem().ToList();

            Take = new BaseBag(@"SELECT 
CASE DATA_ID WHEN 'PUBLIC' THEN 'Public' ELSE 'Private' END AS DATA_ID,
DATA_NAME FROM SSYS_COMBOBOX_LIST 
WHERE DATA_TYPE = 'BUILD_TYPE' ORDER BY SORTING_CODE", "", "DATA_ID", "DATA_NAME");
            Take.Bind();
            model.CheckBoxList_Kind_Model = Take.FecthListItem().ToList();

            Take = new BaseBag(@"SELECT DATA_ID, DATA_NAME FROM SSYS_COMBOBOX_LIST WHERE DATA_TYPE = 'UNIVERSITY_TYPE' AND ACTIVE='Y' AND DATA_ID NOT IN('Air','Rel') ORDER BY SORTING_CODE", "", "DATA_ID", "DATA_NAME");
            Take.Bind();
            model.CheckBoxList_Type_Model = Take.FecthListItem().ToList();

            Take = new BaseBag(@"SELECT UNIVERSITY_NAME, UNIVERSITY_ID FROM SYS_B_UNIVERSITY WHERE ACTIVE='Y'", "", "UNIVERSITY_ID", "UNIVERSITY_NAME");
            Take.Bind();
            model.CheckBoxList_School_Model = Take.FecthListItem().ToList();
            
            Take = new BaseBag(@"SELECT DISTINCT KIND,DISCIPLINE_ID FROM SYS_DEP_CODE ORDER BY KIND", "", "DISCIPLINE_ID", "KIND");
            Take.Bind();
            model.Check_treekind_list = Take.FecthListItem().ToList();
            
            switch (model.TableEngName)
            {
                #region 學生類CheckBox
                case "Student01-1-2":
                    #region 學制
                    CreateDepDetCheckBox(model);
                    #endregion
                    break;
                case "Student01-2":
                    //三分類
                    //CreateThreeKindCheckBox(Take, model);
                    //學門
                    //CreateDisciplineCheckBox(Take, model);
                    //學類
                    //CreateClassNameCheckBox(Take, model);

                    #region 新統計處單位代碼
                    CreateIscedLevel1(Take, model);                    
                    CreateIscedLevel2(Take, model);                    
                    CreateIscedLevel3(Take, model);
                    CreateIscedLevel4(Take, model);
                    #endregion

                    #region 學制
                    CreateDepDetCheckBox(model);
                    #endregion
                    #region 年級CheckBoxList
                    CreateGradeCheckBox(model);
                    #endregion
                    break;
                case "Student01-1-3":
                    ////三分類
                    //CreateThreeKindCheckBox(Take, model);
                    ////學門
                    //CreateDisciplineCheckBox(Take, model);
                    ////學類
                    //CreateClassNameCheckBox(Take, model);
                    #region 新統計處單位代碼
                    CreateIscedLevel1(Take, model);                    
                    CreateIscedLevel2(Take, model);                    
                    CreateIscedLevel3(Take, model);
                    CreateIscedLevel4(Take, model);
                    #endregion

                    #region 學制
                    CreateDepDetCheckBox(model);
                    #endregion
                    break;
                case "Student01-1-4":
                    #region 學制
                    CreateDepDetCheckBox(model);
                    #endregion
                    break;
                case "Student02-2":
                    ////三分類
                    //CreateThreeKindCheckBox(Take, model);
                    ////學門
                    //CreateDisciplineCheckBox(Take, model);
                    ////學類
                    //CreateClassNameCheckBox(Take, model);
                    #region 新統計處單位代碼
                    CreateIscedLevel1(Take, model);                    
                    CreateIscedLevel2(Take, model);                    
                    CreateIscedLevel3(Take, model);
                    CreateIscedLevel4(Take, model);
                    #endregion

                    #region 學制
                    CreateDepDetCheckBox(model);
                    #endregion
                    //#region 年級CheckBoxList
                    //CreateGradeCheckBox(model);
                    //#endregion
                    break;
                case "Student03-2":
                    ////三分類
                    //CreateThreeKindCheckBox(Take, model);
                    ////學門
                    //CreateDisciplineCheckBox(Take, model);
                    ////學類
                    //CreateClassNameCheckBox(Take, model);
                    #region 新統計處單位代碼
                    CreateIscedLevel1(Take, model);                    
                    CreateIscedLevel2(Take, model);                    
                    CreateIscedLevel3(Take, model);
                    CreateIscedLevel4(Take, model);
                    #endregion

                    #region 學制
                    CreateDepDetCheckBox(model);
                    #endregion
                    break;
                case "Student04-2":
                    ////三分類
                    //CreateThreeKindCheckBox(Take, model);
                    ////學門
                    //CreateDisciplineCheckBox(Take, model);
                    ////學類
                    //CreateClassNameCheckBox(Take, model);
                    #region 新統計處單位代碼
                    CreateIscedLevel1(Take, model);                    
                    CreateIscedLevel2(Take, model);                    
                    CreateIscedLevel3(Take, model);
                    CreateIscedLevel4(Take, model);
                    #endregion

                    //統計處-日夜別 checkbox
                    //CreateStaticDNSComboBox(Take, model);
                    //統計處-等級別 checkbox
                    //CreateStaticLevelComboBox(Take, model);

                    #region 學制
                    CreateDepDetCheckBox(model);
                    #endregion

                    #region 年級CheckBoxList
                    CreateGradeCheckBox(model);
                    #endregion
                    //族籍別
                    Take = new BaseBag(@"SELECT DATA_ID, DATA_NAME FROM SSYS_COMBOBOX_LIST C1 WHERE C1.DATA_TYPE = 'NATICE_RACE'", "", "DATA_ID", "DATA_NAME");
                    Take.Bind();
                    model.CheckBoxList_Race_Model = Take.FecthListItem().ToList();
                    break;
                case "Student05-1":
                    Take = new BaseBag(@"SELECT SL.DATA_ID, SL.DATA_NAME FROM SSYS_COMBOBOX_LIST AS SL WHERE SL.DATA_TYPE = 'STUDENT_STATUS' AND SL.DATA_ID NOT IN('Foreign', 'Native', 'Total')", "", "DATA_ID", "DATA_NAME");
                    Take.Bind();
                    model.CheckBoxList_Filter1_Model = Take.FecthListItem().ToList();

                    //Take = new BaseBag(@"SELECT NATION_ID, NAME FROM SYS_NATION", "", "NATION_ID", "NAME");
                    //Take.Bind();
                    //model.CheckBoxList_Nation_Model = Take.FecthListItem().ToList();

                    break;
                case "Student05-2":
                    ////三分類
                    //CreateThreeKindCheckBox(Take, model);
                    ////學門
                    //CreateDisciplineCheckBox(Take, model);
                    ////學類
                    //CreateClassNameCheckBox(Take, model);
                    #region 新統計處單位代碼
                    CreateIscedLevel1(Take, model);                    
                    CreateIscedLevel2(Take, model);                    
                    CreateIscedLevel3(Take, model);
                    CreateIscedLevel4(Take, model);
                    #endregion

                    #region 學制
                    CreateDepDetCheckBox(model);
                    #endregion
                    #region 年級CheckBoxList
                    CreateGradeCheckBox(model);
                    #endregion

                    Take = new BaseBag(@"SELECT SL.DATA_ID, SL.DATA_NAME FROM SSYS_COMBOBOX_LIST AS SL WHERE SL.DATA_TYPE = 'STUDENT_STATUS' AND SL.DATA_ID NOT IN('Foreign', 'Native', 'Total')", "", "DATA_ID", "DATA_NAME");
                    Take.Bind();
                    model.CheckBoxList_Filter1_Model = Take.FecthListItem().ToList();

                    //國別
                    CreateNationCheckComboBox(Take, model);
                    break;
                case "Student06-1-1":
                    //統計處-等級別 checkbox
                    //CreateStaticLevelComboBox(Take, model);
                    #region 學制
                    CreateDepDetCheckBox(model);
                    #endregion

                    //洲別
                    CreateStateCheckComboBox(ref model);

                    //國別
                    CreateNationCheckComboBox(Take, model);
                    break;
                case "Student06-2":
                    ////三分類
                    //CreateThreeKindCheckBox(Take, model);
                    ////學門
                    //CreateDisciplineCheckBox(Take, model);
                    ////學類
                    //CreateClassNameCheckBox(Take, model);
                    #region 新統計處單位代碼
                    CreateIscedLevel1(Take, model);                    
                    CreateIscedLevel2(Take, model);                    
                    CreateIscedLevel3(Take, model);
                    CreateIscedLevel4(Take, model);
                    #endregion

                    //統計處-等級別 checkbox
                    //CreateStaticLevelComboBox(Take, model);
                    #region 學制
                    CreateDepDetCheckBox(model);
                    #endregion

                    #region 年級CheckBoxList
                    CreateGradeCheckBox(model);
                    #endregion

                    
                    //洲別
                    CreateStateCheckComboBox(ref model);

                    //國別
                    CreateNationCheckComboBox(Take, model);
                    break;
                case "Student07-1-1":
                    #region 學制
                    CreateDepDetCheckBox(model);
                    #endregion

                    //洲別
                    CreateStateCheckComboBox(ref model);

                    //國別
                    CreateNationCheckComboBox(Take, model);
                    break;
                case "Student07-2":
                    ////三分類
                    //CreateThreeKindCheckBox(Take, model);
                    ////學門
                    //CreateDisciplineCheckBox(Take, model);
                    ////學類
                    //CreateClassNameCheckBox(Take, model);
                    #region 新統計處單位代碼
                    CreateIscedLevel1(Take, model);                    
                    CreateIscedLevel2(Take, model);                    
                    CreateIscedLevel3(Take, model);
                    CreateIscedLevel4(Take, model);
                    #endregion

                    #region 學制
                    CreateDepDetCheckBox(model);
                    #endregion

                    //副學士及學士、學士及碩士、碩士及博士、學士及碩士及博士
                    Take = new BaseBag(@"SELECT DATA_ID,DATA_NAME FROM SSYS_COMBOBOX_LIST WHERE DATA_TYPE='GIVE_GEGREE'", "", "DATA_ID", "DATA_NAME");
                    Take.Bind();
                    model.CheckBoxList_Filter1_Model = Take.FecthListItem().ToList();

                    //國別
                    CreateNationCheckComboBox(Take, model);
                    break;
                case "Student08-1":                    
                    break;
                case "Student08-2":                    
                    ////三分類
                    //CreateThreeKindCheckBox(Take, model);
                    ////學門
                    //CreateDisciplineCheckBox(Take, model);
                    ////學類
                    //CreateClassNameCheckBox(Take, model);
                    #region 新統計處單位代碼
                    CreateIscedLevel1(Take, model);                    
                    CreateIscedLevel2(Take, model);                    
                    CreateIscedLevel3(Take, model);
                    CreateIscedLevel4(Take, model);
                    #endregion

                    #region 學制
                    CreateAllDepDetCheckBox(model);
                    #endregion

                    //國別
                    CreateNationCheckComboBox(Take, model);

                    Take = new BaseBag(@"SELECT SL2.DATA_ID, SL2.DATA_NAME FROM SSYS_COMBOBOX_LIST SL2 WHERE SL2.DATA_TYPE = 'COMMUNICATE_TIME'", "", "DATA_ID", "DATA_NAME");
                    Take.Bind();
                    model.CheckBoxList_Filter1_Model = Take.FecthListItem().ToList();
                    break;
                case "Student09-1":                    
                    break;
                case "Student09-1-1":
                    #region 學制
                    CreateDepDetCheckBox(model);
                    #endregion

                    //洲別
                    //CreateStateCheckComboBox(ref model);
                    //五大洲
                    Take = new BaseBag(@"SELECT SL.DATA_ID, CASE SL.DATA_NAME WHEN '北美' THEN '美洲' ELSE SL.DATA_NAME END AS DATA_NAME 
FROM SSYS_COMBOBOX_LIST AS SL WHERE SL.DATA_TYPE = 'STATE' AND SL.DATA_ID NOT IN ('5','6','2','9')", "", "DATA_ID", "DATA_NAME");
                    Take.Bind();
                    model.CheckBoxList_Filter1_Model = Take.FecthListItem().ToList();

                    //國別
                    CreateNationCheckComboBox(Take, model);
                    break;
                case "Student09-2":                    
                    ////三分類
                    //CreateThreeKindCheckBox(Take, model);
                    ////學門
                    //CreateDisciplineCheckBox(Take, model);
                    ////學類
                    //CreateClassNameCheckBox(Take, model);
                    #region 新統計處單位代碼
                    CreateIscedLevel1(Take, model);                    
                    CreateIscedLevel2(Take, model);                    
                    CreateIscedLevel3(Take, model);
                    CreateIscedLevel4(Take, model);
                    #endregion

                    #region 學制
                    CreateDepDetCheckBox(model);
                    #endregion

                    //國別
                    CreateNationCheckComboBox(Take, model);

                    Take = new BaseBag(@"SELECT SL2.DATA_ID, SL2.DATA_NAME FROM SSYS_COMBOBOX_LIST SL2 WHERE SL2.DATA_TYPE = 'COMMUNICATE_TIME'", "", "DATA_ID", "DATA_NAME");
                    Take.Bind();
                    model.CheckBoxList_Filter1_Model = Take.FecthListItem().ToList();
                    break;
                case "Student10-1":
                    //性別
                    Take = new BaseBag(@"SELECT SL.DATA_ID, SL.DATA_NAME FROM SSYS_COMBOBOX_LIST SL WHERE SL.DATA_TYPE = 'GENDER' ORDER BY DATA_ID DESC", "", "DATA_ID", "DATA_NAME");
                    Take.Bind();
                    model.CheckBoxList_Filter1_Model = Take.FecthListItem().ToList();
                    break;
                case "Student10-2":
                    ////三分類
                    //CreateThreeKindCheckBox(Take, model);
                    ////學門
                    //CreateDisciplineCheckBox(Take, model);
                    ////學類
                    //CreateClassNameCheckBox(Take, model);
                    #region 新統計處單位代碼
                    CreateIscedLevel1(Take, model);                    
                    CreateIscedLevel2(Take, model);                    
                    CreateIscedLevel3(Take, model);
                    CreateIscedLevel4(Take, model);
                    #endregion

                    #region 學制
                    CreateDepDetCheckBox(model);
                    #endregion
                    //性別
                    Take = new BaseBag(@"SELECT SL.DATA_ID, SL.DATA_NAME FROM SSYS_COMBOBOX_LIST SL WHERE SL.DATA_TYPE = 'GENDER' ORDER BY DATA_ID DESC", "", "DATA_ID", "DATA_NAME");
                    Take.Bind();
                    model.CheckBoxList_Filter1_Model = Take.FecthListItem().ToList();
                    break;
                case "Student11-1":
                    //習實場所
                    Take = new BaseBag(@"SELECT SL.DATA_ID, SL.DATA_NAME FROM SSYS_COMBOBOX_LIST SL WHERE SL.DATA_TYPE = 'TRAINING_AREA'", "", "DATA_ID", "DATA_NAME");
                    Take.Bind();
                    model.CheckBoxList_Filter1_Model = Take.FecthListItem().ToList();
                    //證明文件
                    Take = new BaseBag(@"SELECT SL.DATA_ID, CASE WHEN DATA_NAME = '其他' THEN '其他證明文件' ELSE DATA_NAME END AS DATA_NAME FROM SSYS_COMBOBOX_LIST SL WHERE SL.DATA_TYPE = 'PROOF_DATA'", "", "DATA_ID", "DATA_NAME");
                    Take.Bind();
                    model.CheckBoxList_Filter2_Model = Take.FecthListItem().ToList();
                    break;
                case "Student11-2":
                    ////三分類
                    //CreateThreeKindCheckBox(Take, model);
                    ////學門
                    //CreateDisciplineCheckBox(Take, model);
                    ////學類
                    //CreateClassNameCheckBox(Take, model);
                    #region 新統計處單位代碼
                    CreateIscedLevel1(Take, model);                    
                    CreateIscedLevel2(Take, model);                    
                    CreateIscedLevel3(Take, model);
                    CreateIscedLevel4(Take, model);
                    #endregion

                    #region 學制
                    CreateDepDetCheckBox(model);
                    #endregion
                    //習實場所
                    Take = new BaseBag(@"SELECT SL.DATA_ID, SL.DATA_NAME FROM SSYS_COMBOBOX_LIST SL WHERE SL.DATA_TYPE = 'TRAINING_AREA'", "", "DATA_ID", "DATA_NAME");
                    Take.Bind();
                    model.CheckBoxList_Filter1_Model = Take.FecthListItem().ToList();
                    //證明文件
                    Take = new BaseBag(@"SELECT SL.DATA_ID, CASE WHEN DATA_NAME = '其他' THEN '其他證明文件' ELSE DATA_NAME END AS DATA_NAME FROM SSYS_COMBOBOX_LIST SL WHERE SL.DATA_TYPE = 'PROOF_DATA'", "", "DATA_ID", "DATA_NAME");
                    Take.Bind();
                    model.CheckBoxList_Filter2_Model = Take.FecthListItem().ToList();
                    break;
                case "Student12-2":
                    ////三分類
                    //CreateThreeKindCheckBox(Take, model);
                    ////學門
                    //CreateDisciplineCheckBox(Take, model);
                    ////學類
                    //CreateClassNameCheckBox(Take, model);
                    #region 新統計處單位代碼
                    CreateIscedLevel1(Take, model);                    
                    CreateIscedLevel2(Take, model);                    
                    CreateIscedLevel3(Take, model);
                    CreateIscedLevel4(Take, model);
                    #endregion

                    #region 學制
                    CreateDepDetCheckBox(model);
                    #endregion
                    //性別
                    Take = new BaseBag(@"SELECT SL.DATA_ID, SL.DATA_NAME FROM SSYS_COMBOBOX_LIST SL WHERE SL.DATA_TYPE = 'GENDER' ORDER BY DATA_ID DESC", "", "DATA_ID", "DATA_NAME");
                    Take.Bind();
                    model.CheckBoxList_Filter1_Model = Take.FecthListItem().ToList();
                    //身份類別
                    SelectListItem ISRACE1 = new SelectListItem();
                    ISRACE1.Selected = false; ISRACE1.Text = "原住民族學生"; ISRACE1.Value = "Y";
                    SelectListItem ISRACE2 = new SelectListItem();
                    ISRACE2.Selected = false; ISRACE2.Text = "非原住民族學生"; ISRACE2.Value = "N";

                    model.CheckBoxList_Filter2_Model = new List<SelectListItem>();
                    model.CheckBoxList_Filter2_Model.Add(ISRACE1);
                    model.CheckBoxList_Filter2_Model.Add(ISRACE2);
                    break;
                case "Student13-2":
                    ////三分類
                    //CreateThreeKindCheckBox(Take, model);
                    ////學門
                    //CreateDisciplineCheckBox(Take, model);
                    ////學類
                    //CreateClassNameCheckBox(Take, model);
                    #region 新統計處單位代碼
                    CreateIscedLevel1(Take, model);                    
                    CreateIscedLevel2(Take, model);                    
                    CreateIscedLevel3(Take, model);
                    CreateIscedLevel4(Take, model);
                    #endregion

                    #region 學制
                    CreateDepDetCheckBox(model);
                    #endregion
                    //性別
                    Take = new BaseBag(@"SELECT SL.DATA_ID, SL.DATA_NAME FROM SSYS_COMBOBOX_LIST SL WHERE SL.DATA_TYPE = 'GENDER' ORDER BY DATA_ID DESC", "", "DATA_ID", "DATA_NAME");
                    Take.Bind();
                    model.CheckBoxList_Filter1_Model = Take.FecthListItem().ToList();
                    //身份類別
                    SelectListItem ISRACE12_1 = new SelectListItem();
                    ISRACE12_1.Selected = false; ISRACE12_1.Text = "原住民族學生"; ISRACE12_1.Value = "Y";
                    SelectListItem ISRACE12_2 = new SelectListItem();
                    ISRACE12_2.Selected = false; ISRACE12_2.Text = "非原住民族學生"; ISRACE12_2.Value = "N";

                    model.CheckBoxList_Filter2_Model = new List<SelectListItem>();
                    model.CheckBoxList_Filter2_Model.Add(ISRACE12_1);
                    model.CheckBoxList_Filter2_Model.Add(ISRACE12_2);
                    break;
                case "Student13-3":                    
                    #region 學制
                    CreateDepDetCheckBox(model);
                    #endregion                    
                    break;
                case "Student14-2":
                    #region 學制
                    CreateDepDetCheckBox(model);
                    #endregion
                    #region 年級CheckBoxList
                    CreateGradeCheckBox(model);
                    #endregion
                    //性別
                    Take = new BaseBag(@"SELECT SL.DATA_ID, SL.DATA_NAME FROM SSYS_COMBOBOX_LIST SL WHERE SL.DATA_TYPE = 'GENDER' ORDER BY DATA_ID DESC", "", "DATA_ID", "DATA_NAME");
                    Take.Bind();
                    model.CheckBoxList_Filter1_Model = Take.FecthListItem().ToList();
                    break;
                case "Student15-1":
                    //在學情形
                    Take = new BaseBag(@"SELECT SL1.DATA_ID, SL1.DATA_NAME FROM SSYS_COMBOBOX_LIST AS SL1 WHERE SL1.DATA_TYPE = 'STUDY_SITUATION' ORDER BY DATA_ID DESC", "", "DATA_ID", "DATA_NAME");
                    Take.Bind();
                    model.CheckBoxList_Filter1_Model = Take.FecthListItem().ToList();
                    break;
                case "Student15-2":
                    ////三分類
                    //CreateThreeKindCheckBox(Take, model);
                    ////學門
                    //CreateDisciplineCheckBox(Take, model);
                    ////學類
                    //CreateClassNameCheckBox(Take, model);
                    #region 新統計處單位代碼
                    CreateIscedLevel1(Take, model);                    
                    CreateIscedLevel2(Take, model);                    
                    CreateIscedLevel3(Take, model);
                    CreateIscedLevel4(Take, model);
                    #endregion

                    #region 學制
                    CreateDepDetCheckBox(model);
                    #endregion
                    //在學情形
                    Take = new BaseBag(@"SELECT SL1.DATA_ID, SL1.DATA_NAME FROM SSYS_COMBOBOX_LIST AS SL1 WHERE SL1.DATA_TYPE = 'STUDY_SITUATION' ORDER BY DATA_ID DESC", "", "DATA_ID", "DATA_NAME");
                    Take.Bind();
                    model.CheckBoxList_Filter1_Model = Take.FecthListItem().ToList();
                    break;
                case "Student16-1":
                    //在學情形
                    Take = new BaseBag(@"SELECT SL1.DATA_ID, SL1.DATA_NAME FROM SSYS_COMBOBOX_LIST AS SL1 WHERE SL1.DATA_TYPE = 'STUDY_SITUATION' ORDER BY DATA_ID DESC", "", "DATA_ID", "DATA_NAME");
                    Take.Bind();
                    model.CheckBoxList_Filter1_Model = Take.FecthListItem().ToList();
                    break;
                case "Student16-2":
                    ////三分類
                    //CreateThreeKindCheckBox(Take, model);
                    ////學門
                    //CreateDisciplineCheckBox(Take, model);
                    ////學類
                    //CreateClassNameCheckBox(Take, model);
                    #region 新統計處單位代碼
                    CreateIscedLevel1(Take, model);                    
                    CreateIscedLevel2(Take, model);                    
                    CreateIscedLevel3(Take, model);
                    CreateIscedLevel4(Take, model);
                    #endregion

                    #region 學制
                    CreateDepDetCheckBox(model);
                    #endregion
                    //在學情形
                    Take = new BaseBag(@"SELECT SL1.DATA_ID, SL1.DATA_NAME FROM SSYS_COMBOBOX_LIST AS SL1 WHERE SL1.DATA_TYPE = 'STUDY_SITUATION' ORDER BY DATA_ID DESC", "", "DATA_ID", "DATA_NAME");
                    Take.Bind();
                    model.CheckBoxList_Filter1_Model = Take.FecthListItem().ToList();
                    break;
                case "Student17-0-2":
                    //在學情形
                    Take = new BaseBag(@"SELECT SL1.DATA_ID, SL1.DATA_NAME FROM SSYS_COMBOBOX_LIST AS SL1 WHERE SL1.DATA_TYPE = 'STUDY_SITUATION' ORDER BY DATA_ID DESC", "", "DATA_ID", "DATA_NAME");
                    Take.Bind();
                    model.CheckBoxList_Filter1_Model = Take.FecthListItem().ToList();                    
                    break;
                case "Student17-1":
                    //在學情形
                    Take = new BaseBag(@"SELECT SL1.DATA_ID, SL1.DATA_NAME FROM SSYS_COMBOBOX_LIST AS SL1 WHERE SL1.DATA_TYPE = 'STUDY_SITUATION' ORDER BY DATA_ID DESC", "", "DATA_ID", "DATA_NAME");
                    Take.Bind();
                    model.CheckBoxList_Filter1_Model = Take.FecthListItem().ToList();
                    Take = new BaseBag(@"SELECT DATA_ID, DATA_NAME FROM SSYS_COMBOBOX_LIST WHERE DATA_TYPE = 'YN' ORDER BY DATA_ID DESC", "", "DATA_ID", "DATA_NAME");
                    Take.Bind();
                    model.CheckBoxList_Filter2_Model = Take.FecthListItem().ToList();
                    break;
                case "Student17-2":
                    ////三分類
                    //CreateThreeKindCheckBox(Take, model);
                    ////學門
                    //CreateDisciplineCheckBox(Take, model);
                    ////學類
                    //CreateClassNameCheckBox(Take, model);
                    #region 新統計處單位代碼
                    CreateIscedLevel1(Take, model);                    
                    CreateIscedLevel2(Take, model);                    
                    CreateIscedLevel3(Take, model);
                    CreateIscedLevel4(Take, model);
                    #endregion

                    #region 學制
                    CreateDepDetCheckBox(model);
                    #endregion
                    //在學情形
                    Take = new BaseBag(@"SELECT SL1.DATA_ID, SL1.DATA_NAME FROM SSYS_COMBOBOX_LIST AS SL1 WHERE SL1.DATA_TYPE = 'STUDY_SITUATION' ORDER BY DATA_ID DESC", "", "DATA_ID", "DATA_NAME");
                    Take.Bind();
                    model.CheckBoxList_Filter1_Model = Take.FecthListItem().ToList();
                    Take = new BaseBag(@"SELECT DATA_ID, DATA_NAME FROM SSYS_COMBOBOX_LIST WHERE DATA_TYPE = 'YN' ORDER BY DATA_ID DESC", "", "DATA_ID", "DATA_NAME");
                    Take.Bind();
                    model.CheckBoxList_Filter2_Model = Take.FecthListItem().ToList();
                    break;
                case "Student18-1":
                    //在學情形
                    Take = new BaseBag(@"SELECT SL1.DATA_ID, SL1.DATA_NAME FROM SSYS_COMBOBOX_LIST AS SL1 WHERE SL1.DATA_TYPE = 'STUDY_SITUATION' ORDER BY DATA_ID DESC", "", "DATA_ID", "DATA_NAME");
                    Take.Bind();
                    model.CheckBoxList_Filter1_Model = Take.FecthListItem().ToList();
                    break;
                case "Student18-2":
                    ////三分類
                    //CreateThreeKindCheckBox(Take, model);
                    ////學門
                    //CreateDisciplineCheckBox(Take, model);
                    ////學類
                    //CreateClassNameCheckBox(Take, model);
                    #region 新統計處單位代碼
                    CreateIscedLevel1(Take, model);                    
                    CreateIscedLevel2(Take, model);                    
                    CreateIscedLevel3(Take, model);
                    CreateIscedLevel4(Take, model);
                    #endregion

                    #region 學制
                    CreateDepDetCheckBox(model);
                    #endregion
                    //在學情形
                    Take = new BaseBag(@"SELECT SL1.DATA_ID, SL1.DATA_NAME FROM SSYS_COMBOBOX_LIST AS SL1 WHERE SL1.DATA_TYPE = 'STUDY_SITUATION' ORDER BY DATA_ID DESC", "", "DATA_ID", "DATA_NAME");
                    Take.Bind();
                    model.CheckBoxList_Filter1_Model = Take.FecthListItem().ToList();
                    break;
                case "StudentContest01-2":
                    ////三分類
                    //CreateThreeKindCheckBox(Take, model);
                    ////學門
                    //CreateDisciplineCheckBox(Take, model);
                    ////學類
                    //CreateClassNameCheckBox(Take, model);
                    #region 新統計處單位代碼
                    CreateIscedLevel1(Take, model);                    
                    CreateIscedLevel2(Take, model);                    
                    CreateIscedLevel3(Take, model);
                    CreateIscedLevel4(Take, model);
                    #endregion

                    #region 學制
                    CreateDepDetCheckBox(model);
                    #endregion
                    //在學情形
                    Take = new BaseBag(@"SELECT SL1.DATA_ID, SL1.DATA_NAME FROM SSYS_COMBOBOX_LIST AS SL1 WHERE SL1.DATA_TYPE = 'STUDY_SITUATION' ORDER BY DATA_ID DESC", "", "DATA_ID", "DATA_NAME");
                    Take.Bind();
                    model.CheckBoxList_Filter1_Model = Take.FecthListItem().ToList();
                    break;
                case "Student19-2-1":
                    ////三分類
                    //CreateThreeKindCheckBox(Take, model);
                    ////學門
                    //CreateDisciplineCheckBox(Take, model);
                    ////學類
                    //CreateClassNameCheckBox(Take, model);
                    #region 新統計處單位代碼
                    CreateIscedLevel1(Take, model);                    
                    CreateIscedLevel2(Take, model);                    
                    CreateIscedLevel3(Take, model);
                    CreateIscedLevel4(Take, model);
                    #endregion

                    #region 學制
                    CreateDepDetCheckBox(model);
                    #endregion
                    //統計處-日夜別 checkbox
                    //CreateStaticDNSComboBox(Take, model);
                    //統計處-等級別 checkbox
                    //CreateStaticLevelComboBox(Take, model);
                    break;
                case "Student19-2-2":
                    ////三分類
                    //CreateThreeKindCheckBox(Take, model);
                    ////學門
                    //CreateDisciplineCheckBox(Take, model);
                    ////學類
                    //CreateClassNameCheckBox(Take, model);
                    #region 新統計處單位代碼
                    CreateIscedLevel1(Take, model);                    
                    CreateIscedLevel2(Take, model);                    
                    CreateIscedLevel3(Take, model);
                    CreateIscedLevel4(Take, model);
                    #endregion

                    #region 學制
                    CreateDepDetCheckBox(model);
                    #endregion
                    break;
                case "Student19-2-3":
                    ////三分類
                    //CreateThreeKindCheckBox(Take, model);
                    ////學門
                    //CreateDisciplineCheckBox(Take, model);
                    ////學類
                    //CreateClassNameCheckBox(Take, model);
                    #region 新統計處單位代碼
                    CreateIscedLevel1(Take, model);                    
                    CreateIscedLevel2(Take, model);                    
                    CreateIscedLevel3(Take, model);
                    CreateIscedLevel4(Take, model);
                    #endregion

                    SelectListItem S18_1 = new SelectListItem();
                    S18_1.Selected = false; S18_1.Text = "依就學辦法"; S18_1.Value = "Foreign";
                    SelectListItem S18_2 = new SelectListItem();
                    S18_2.Selected = false; S18_2.Text = "境外專班"; S18_2.Value = "Aborad";
                    SelectListItem S18_3 = new SelectListItem();
                    S18_3.Selected = false; S18_3.Text = "在臺雙聯學制"; S18_3.Value = "Domestic";

                    model.CheckBoxList_Filter1_Model = new List<SelectListItem>();
                    model.CheckBoxList_Filter1_Model.Add(S18_1);
                    model.CheckBoxList_Filter1_Model.Add(S18_2);
                    model.CheckBoxList_Filter1_Model.Add(S18_3);

                    //統計處-等級別 checkbox
                    //CreateStaticLevelComboBox(Take, model);
                    #region 學制
                    CreateDepDetCheckBox(model);
                    #endregion
                    break;
                case "Student21-0":
                    整合日間學制_學士_副學士(model);

                    Take = new BaseBag(@"SELECT DATA_ID, DATA_NAME FROM SSYS_COMBOBOX_LIST WHERE DATA_TYPE = 'CITY' ORDER BY SORTING_CODE", "", "DATA_ID", "DATA_NAME");
                    Take.Bind();
                    model.CheckBoxList_Filter1_Model = Take.FecthListItem().ToList();
                    break;
                case "Student21-1":
                    整合日間學制_學士_副學士(model);

                    Take = new BaseBag(@"SELECT DATA_ID, DATA_NAME FROM SSYS_COMBOBOX_LIST WHERE DATA_TYPE = 'CITY' ORDER BY SORTING_CODE", "", "DATA_ID", "DATA_NAME");
                    Take.Bind();
                    model.CheckBoxList_Filter1_Model = Take.FecthListItem().ToList();
                    break;
                case "Student22-2-1":
                    Take = new BaseBag(@"SELECT DISTINCT DISCIPLINE_ID, DISCIPLINE_NAME FROM SYS_DEP_CODE WHERE NOT DISCIPLINE_NAME = '其他學門' AND ACTIVE='Y' ORDER BY DISCIPLINE_ID", "", "DISCIPLINE_ID", "DISCIPLINE_NAME");
                    Take.Bind();
                    model.CheckBoxList_Filter1_Model = Take.FecthListItem().ToList();
                    //Take = new BaseBag(@"SELECT * FROM SSYS_COMBOBOX_LIST WHERE DATA_TYPE='JOB_TYPE' AND DATA_ID NOT IN ('N')", "", "DATA_ID", "DATA_NAME");
                    //Take.Bind();
                    //model.CheckBoxList_Filter2_Model = Take.FecthListItem().ToList();
                    break;
                case "Student22-3":
                    Take = new BaseBag(@"SELECT DISTINCT DISCIPLINE_ID, DISCIPLINE_NAME FROM SYS_DEP_CODE WHERE NOT DISCIPLINE_NAME = '其他學門' AND ACTIVE='Y' ORDER BY DISCIPLINE_ID", "", "DISCIPLINE_ID", "DISCIPLINE_NAME");
                    Take.Bind();
                    model.CheckBoxList_Filter1_Model = Take.FecthListItem().ToList();
                    break;
                case "Student48-0":
                    ////三分類
                    //CreateThreeKindCheckBox(Take, model);
                    ////學門
                    //CreateDisciplineCheckBox(Take, model);
                    ////學類
                    //CreateClassNameCheckBox(Take, model);
                    #region 新統計處單位代碼
                    CreateIscedLevel1(Take, model);                    
                    CreateIscedLevel2(Take, model);                    
                    CreateIscedLevel3(Take, model);
                    CreateIscedLevel4(Take, model);
                    #endregion

                    #region 學制
                    CreateDepDetCheckBox(model);
                    #endregion
                    break;
                case "Student48-1-1":
                    #region 學制
                    CreateDepDetCheckBox(model);
                    #endregion
                    break;
                case "Student48-1-2":
                    ////三分類
                    //CreateThreeKindCheckBox(Take, model);
                    ////學門
                    //CreateDisciplineCheckBox(Take, model);
                    ////學類
                    //CreateClassNameCheckBox(Take, model);
                    #region 新統計處單位代碼
                    CreateIscedLevel1(Take, model);                    
                    CreateIscedLevel2(Take, model);                    
                    CreateIscedLevel3(Take, model);
                    CreateIscedLevel4(Take, model);
                    #endregion

                    #region 學制
                    CreateDepDetCheckBox(model);
                    #endregion
                    break;
                case "Student57":
                    ////三分類
                    //CreateThreeKindCheckBox(Take, model);
                    ////學門
                    //CreateDisciplineCheckBox(Take, model);
                    ////學類
                    //CreateClassNameCheckBox(Take, model);
                    #region 新統計處單位代碼
                    CreateIscedLevel1(Take, model);                    
                    CreateIscedLevel2(Take, model);                    
                    CreateIscedLevel3(Take, model);
                    CreateIscedLevel4(Take, model);
                    #endregion

                    #region 碩士、碩士進修、博士學制
                    Take = new BaseBag(@"SELECT DATA_ID,DATA_NAME FROM SSYS_COMBOBOX_LIST WHERE DATA_TYPE='EDU_SYSTEM' AND DATA_ID IN ('MR','MT','D') ORDER BY SORTING_CODE", "", "DATA_ID", "DATA_NAME");
                    Take.Bind();
                    model.CheckBoxList_DEP_DET_ID_Model = Take.FecthListItem().ToList();
                    #endregion
                    break;
                case "Student57-0":
                    ////三分類
                    //CreateThreeKindCheckBox(Take, model);
                    ////學門
                    //CreateDisciplineCheckBox(Take, model);
                    ////學類
                    //CreateClassNameCheckBox(Take, model);
                    #region 新統計處單位代碼
                    CreateIscedLevel1(Take, model);                    
                    CreateIscedLevel2(Take, model);                    
                    CreateIscedLevel3(Take, model);
                    CreateIscedLevel4(Take, model);
                    #endregion

                    #region 碩士、碩士進修、博士學制
                    Take = new BaseBag(@"SELECT DATA_ID,DATA_NAME FROM SSYS_COMBOBOX_LIST WHERE DATA_TYPE='EDU_SYSTEM' AND DATA_ID IN ('MR','MT','D') ORDER BY SORTING_CODE", "", "DATA_ID", "DATA_NAME");
                    Take.Bind();
                    model.CheckBoxList_DEP_DET_ID_Model = Take.FecthListItem().ToList();
                    #endregion
                    break;
                case "Student59":
                    ////三分類
                    //CreateThreeKindCheckBox(Take, model);
                    ////學門
                    //CreateDisciplineCheckBox(Take, model);
                    ////學類
                    //CreateClassNameCheckBox(Take, model);
                    #region 新統計處單位代碼
                    CreateIscedLevel1(Take, model);                    
                    CreateIscedLevel2(Take, model);                    
                    CreateIscedLevel3(Take, model);
                    CreateIscedLevel4(Take, model);
                    #endregion

                    #region 碩士、碩士進修、博士學制
                    Take = new BaseBag(@"SELECT DATA_ID,DATA_NAME FROM SSYS_COMBOBOX_LIST WHERE DATA_TYPE='EDU_SYSTEM' AND DATA_ID IN ('MR','MT','D') ORDER BY SORTING_CODE", "", "DATA_ID", "DATA_NAME");
                    Take.Bind();
                    model.CheckBoxList_DEP_DET_ID_Model = Take.FecthListItem().ToList();
                    #endregion
                    break;
                case "Student62":
                    ////三分類
                    //CreateThreeKindCheckBox(Take, model);
                    ////學門
                    //CreateDisciplineCheckBox(Take, model);
                    ////學類
                    //CreateClassNameCheckBox(Take, model);
                    #region 新統計處單位代碼
                    CreateIscedLevel1(Take, model);                    
                    CreateIscedLevel2(Take, model);                    
                    CreateIscedLevel3(Take, model);
                    CreateIscedLevel4(Take, model);
                    #endregion

                    整合日間學制_學士_副學士(model);
                    break;
                case "Student63":
                    ////三分類
                    //CreateThreeKindCheckBox(Take, model);
                    ////學門
                    //CreateDisciplineCheckBox(Take, model);
                    ////學類
                    //CreateClassNameCheckBox(Take, model);
                    #region 新統計處單位代碼
                    CreateIscedLevel1(Take, model);                    
                    CreateIscedLevel2(Take, model);                    
                    CreateIscedLevel3(Take, model);
                    CreateIscedLevel4(Take, model);
                    #endregion

                    整合日間學制_學士_副學士(model);
                    
                    //性別
                    Take = new BaseBag(@"SELECT SL.DATA_ID, SL.DATA_NAME FROM SSYS_COMBOBOX_LIST SL WHERE SL.DATA_TYPE = 'GENDER' ORDER BY DATA_ID DESC", "", "DATA_ID", "DATA_NAME");
                    Take.Bind();
                    model.CheckBoxList_Filter1_Model = Take.FecthListItem().ToList();
                    //身份類別
                    SelectListItem Student61ISRACE1 = new SelectListItem();
                    Student61ISRACE1.Selected = false; Student61ISRACE1.Text = "原住民族學生"; Student61ISRACE1.Value = "Y";
                    SelectListItem Student61ISRACE2 = new SelectListItem();
                    Student61ISRACE2.Selected = false; Student61ISRACE2.Text = "非原住民族學生"; Student61ISRACE2.Value = "N";

                    model.CheckBoxList_Filter2_Model = new List<SelectListItem>();
                    model.CheckBoxList_Filter2_Model.Add(Student61ISRACE1);
                    model.CheckBoxList_Filter2_Model.Add(Student61ISRACE2);
                    break;
                case "StudentSchoolEngAbility01-1":

                    //設有全校性英語能力畢業門檻
                    Take = new BaseBag(@"SELECT DATA_ID, DATA_NAME FROM SSYS_COMBOBOX_LIST WHERE DATA_TYPE = 'YN' ORDER BY DATA_ID DESC", "", "DATA_ID", "DATA_NAME");
                    Take.Bind();
                    model.CheckBoxList_Filter1_Model = Take.FecthListItem().ToList();
                    break;
                case "StudentSchoolEngAbility01-2":

                    //設有全校性英語能力畢業門檻
                    Take = new BaseBag(@"SELECT DATA_ID, DATA_NAME FROM SSYS_COMBOBOX_LIST WHERE DATA_TYPE = 'YN' ORDER BY DATA_ID DESC", "", "DATA_ID", "DATA_NAME");
                    Take.Bind();
                    model.CheckBoxList_Filter1_Model = Take.FecthListItem().ToList();

                    //是否達CEFB1等級（含以上）
                    Take = new BaseBag(@"SELECT DATA_ID, DATA_NAME FROM SSYS_COMBOBOX_LIST WHERE DATA_TYPE = 'YN' ORDER BY DATA_ID DESC", "", "DATA_ID", "DATA_NAME");
                    Take.Bind();
                    model.CheckBoxList_Filter2_Model = Take.FecthListItem().ToList();
                    break;
                case "StudentDepartmentEngAbility01-1":
                    ////三分類
                    //CreateThreeKindCheckBox(Take, model);
                    ////學門
                    //CreateDisciplineCheckBox(Take, model);
                    ////學類
                    //CreateClassNameCheckBox(Take, model);
                    #region 新統計處單位代碼
                    CreateIscedLevel1(Take, model);                    
                    CreateIscedLevel2(Take, model);                    
                    CreateIscedLevel3(Take, model);
                    CreateIscedLevel4(Take, model);
                    #endregion

                    整合日間學制_學士_副學士(model);

                    //系所類別
                    SelectListItem IS_ENGLISH_CLASS01 = new SelectListItem();
                    IS_ENGLISH_CLASS01.Selected = false; IS_ENGLISH_CLASS01.Text = "英語類"; IS_ENGLISH_CLASS01.Value = "Y";
                    SelectListItem IS_ENGLISH_CLASS02 = new SelectListItem();
                    IS_ENGLISH_CLASS02.Selected = false; IS_ENGLISH_CLASS02.Text = "非英語類"; IS_ENGLISH_CLASS02.Value = "N";

                    model.CheckBoxList_Filter1_Model = new List<SelectListItem>();
                    model.CheckBoxList_Filter1_Model.Add(IS_ENGLISH_CLASS01);
                    model.CheckBoxList_Filter1_Model.Add(IS_ENGLISH_CLASS02);

                    //設有系(學位學程)英語能力畢業門檻
                    Take = new BaseBag(@"SELECT DATA_ID, DATA_NAME FROM SSYS_COMBOBOX_LIST WHERE DATA_TYPE = 'YN' ORDER BY DATA_ID DESC", "", "DATA_ID", "DATA_NAME");
                    Take.Bind();
                    model.CheckBoxList_Filter2_Model = Take.FecthListItem().ToList();                    
                    break;
                case "StudentDepartmentEngAbility01-2":
                    ////三分類
                    //CreateThreeKindCheckBox(Take, model);
                    ////學門
                    //CreateDisciplineCheckBox(Take, model);
                    ////學類
                    //CreateClassNameCheckBox(Take, model);
                    #region 新統計處單位代碼
                    CreateIscedLevel1(Take, model);                    
                    CreateIscedLevel2(Take, model);                    
                    CreateIscedLevel3(Take, model);
                    CreateIscedLevel4(Take, model);
                    #endregion

                    整合日間學制_學士_副學士(model);

                    //系所類別
                    SelectListItem IS_ENGLISH_CLASS01_1 = new SelectListItem();
                    IS_ENGLISH_CLASS01_1.Selected = false; IS_ENGLISH_CLASS01_1.Text = "英語類"; IS_ENGLISH_CLASS01_1.Value = "Y";
                    SelectListItem IS_ENGLISH_CLASS02_2 = new SelectListItem();
                    IS_ENGLISH_CLASS02_2.Selected = false; IS_ENGLISH_CLASS02_2.Text = "非英語類"; IS_ENGLISH_CLASS02_2.Value = "N";

                    model.CheckBoxList_Filter1_Model = new List<SelectListItem>();
                    model.CheckBoxList_Filter1_Model.Add(IS_ENGLISH_CLASS01_1);
                    model.CheckBoxList_Filter1_Model.Add(IS_ENGLISH_CLASS02_2);

                    //設有系(學位學程)英語能力畢業門檻
                    Take = new BaseBag(@"SELECT DATA_ID, DATA_NAME FROM SSYS_COMBOBOX_LIST WHERE DATA_TYPE = 'YN' ORDER BY DATA_ID DESC", "", "DATA_ID", "DATA_NAME");
                    Take.Bind();
                    model.CheckBoxList_Filter2_Model = Take.FecthListItem().ToList();

                    //是否達CEFB1等級（含以上）
                    Take = new BaseBag(@"SELECT DATA_ID, DATA_NAME FROM SSYS_COMBOBOX_LIST WHERE DATA_TYPE = 'YN' ORDER BY DATA_ID DESC", "", "DATA_ID", "DATA_NAME");
                    Take.Bind();
                    model.CheckBoxList_Filter3_Model = Take.FecthListItem().ToList();
                    break;
                #endregion
                #region 教職類CheckBox
//                case "Teacher01_3-2":
//                    //三分類
//                    Take = new BaseBag(@"select distinct KIND from SYS_DEP_CODE", "", "KIND", "KIND");
//                    Take.Bind();
//                    model.CheckBoxList_Filter1_Model = Take.FecthListItem().ToList();
//                    //領域
//                    Take = new BaseBag(@"select * from
//(select distinct AREA_ID, AREA_NAME from SYS_DEP_CODE)x
//order by 
//(CASE WHEN area_name = '其他' THEN 99 END)", "", "AREA_NAME", "AREA_NAME");
//                    Take.Bind();
//                    model.CheckBoxList_Filter2_Model = Take.FecthListItem().ToList();
//                    //學門
//                    Take = new BaseBag(@"select * from
//(select distinct DISCIPLINE_ID,DISCIPLINE_NAME from SYS_DEP_CODE)x
//order by 
//(CASE WHEN DISCIPLINE_NAME = '其他' THEN 99 END)", "", "DISCIPLINE_NAME", "DISCIPLINE_NAME");
//                    Take.Bind();
//                    model.CheckBoxList_Filter3_Model = Take.FecthListItem().ToList();
//                    break;
                case "Teacher03-1":
                    //專兼任
                    model.CheckBoxList_Filter1_Model = CreateTeacherPositionCheckBox(Take, model);
                    //編制內/編制外
                    model.CheckBoxList_Filter2_Model = CreateTeacherSECONDMENTCheckBox();

                    model.CheckBoxList_Filter3_Model = CreateTAIWANCheckBox();
                    break;
                case "Teacher04-1":
                    ////三分類
                    //CreateThreeKindCheckBox(Take, model);
                    ////學門
                    //CreateDisciplineCheckBox(Take, model);
                    ////學類
                    //CreateClassNameCheckBox(Take, model);
                    #region 新統計處單位代碼
                    CreateIscedLevel1(Take, model);                    
                    CreateIscedLevel2(Take, model);                    
                    CreateIscedLevel3(Take, model);
                    CreateIscedLevel4(Take, model);
                    #endregion

                    //專兼任
                    model.CheckBoxList_Filter1_Model = CreateTeacherPositionCheckBox(Take, model);
                    //編制內/編制外
                    model.CheckBoxList_Filter2_Model = CreateTeacherSECONDMENTCheckBox();

                    model.CheckBoxList_Filter3_Model = CreateTAIWANCheckBox();
                    break;
                case "Teacher04-2":
                    //專兼任
                    model.CheckBoxList_Filter1_Model = CreateTeacherPositionCheckBox(Take, model);
                    //編制內/編制外
                    model.CheckBoxList_Filter2_Model = CreateTeacherSECONDMENTCheckBox();
                    //國籍別
                    model.CheckBoxList_Filter3_Model = CreateTAIWANCheckBox();
                    break;
                case "Teacher04-3":
                    //專兼任
                    model.CheckBoxList_Filter1_Model = CreateTeacherPositionCheckBox(Take, model);
                    //編制內/編制外
                    model.CheckBoxList_Filter2_Model = CreateTeacherSECONDMENTCheckBox();
                    //國籍別
                    model.CheckBoxList_Filter3_Model = CreateTAIWANCheckBox();
                    break;
                case "Teacher05-1":
                    //編制內/編制外
                    model.CheckBoxList_Filter1_Model = CreateTeacherSECONDMENTCheckBox();

                    model.CheckBoxList_Filter2_Model = CreateTAIWANCheckBox();
                    //是否支領彈性薪資
                    //Take = new BaseBag(@"SELECT DATA_ID, DATA_NAME FROM SSYS_COMBOBOX_LIST WHERE DATA_TYPE = 'YN' ORDER BY DATA_ID DESC", "", "DATA_ID", "DATA_NAME");
                    //Take.Bind();
                    //model.CheckBoxList_Filter2_Model = Take.FecthListItem().ToList();
                    break;
                case "TeacherPartStatus01-1":
                    //是否具本職
                    Take = new BaseBag(@"SELECT DATA_ID, DATA_NAME FROM SSYS_COMBOBOX_LIST WHERE DATA_TYPE = 'YN' ORDER BY DATA_ID DESC", "", "DATA_ID", "DATA_NAME");
                    Take.Bind();
                    model.CheckBoxList_Filter1_Model = Take.FecthListItem().ToList();
                    break;
                case "TeacherPartUnemploy01-2":
                    //兼任教師類別
                    SelectListItem TeacherPartUnemploy_1 = new SelectListItem();
                    TeacherPartUnemploy_1.Selected = false; TeacherPartUnemploy_1.Text = "具本職"; TeacherPartUnemploy_1.Value = "Y";
                    SelectListItem TeacherPartUnemploy_2 = new SelectListItem();
                    TeacherPartUnemploy_2.Selected = false; TeacherPartUnemploy_2.Text = "未具本職"; TeacherPartUnemploy_2.Value = "N";

                    model.CheckBoxList_Filter1_Model = new List<SelectListItem>();
                    model.CheckBoxList_Filter1_Model.Add(TeacherPartUnemploy_1);
                    model.CheckBoxList_Filter1_Model.Add(TeacherPartUnemploy_2);
                    break;
                case "Teacher06-1":
                    SelectListItem T06_1 = new SelectListItem();
                    T06_1.Selected = false; T06_1.Text = "學校聘僱人力"; T06_1.Value = "Hire";
                    SelectListItem T06_2 = new SelectListItem();
                    T06_2.Selected = false; T06_2.Text = "派遣人力"; T06_2.Value = "Dispatch";

                    model.CheckBoxList_Filter1_Model = new List<SelectListItem>();
                    model.CheckBoxList_Filter1_Model.Add(T06_1);
                    model.CheckBoxList_Filter1_Model.Add(T06_2);
                    break;
                case "Teacher06-2":
                    SelectListItem T06_2_1 = new SelectListItem();
                    T06_2_1.Selected = false; T06_2_1.Text = "學校聘僱人力"; T06_2_1.Value = "Hire";
                    SelectListItem T06_2_2 = new SelectListItem();
                    T06_2_2.Selected = false; T06_2_2.Text = "派遣人力"; T06_2_2.Value = "Dispatch";

                    model.CheckBoxList_Filter1_Model = new List<SelectListItem>();
                    model.CheckBoxList_Filter1_Model.Add(T06_2_1);
                    model.CheckBoxList_Filter1_Model.Add(T06_2_2);

                    //性別
                    Take = new BaseBag(@"SELECT SL.DATA_ID, SL.DATA_NAME FROM SSYS_COMBOBOX_LIST SL WHERE SL.DATA_TYPE = 'GENDER' ORDER BY DATA_ID DESC", "", "DATA_ID", "DATA_NAME");
                    Take.Bind();
                    model.CheckBoxList_Filter2_Model = Take.FecthListItem().ToList();
                    break;
                case "Teacher10-2":
                    //專兼任
                    model.CheckBoxList_Filter1_Model = CreateTeacherPositionCheckBox(Take, model);

                    //是否有專業證照
                    //Take = new BaseBag(@"SELECT DATA_ID, DATA_NAME FROM SSYS_COMBOBOX_LIST WHERE DATA_TYPE = 'YN' ORDER BY DATA_ID DESC", "", "DATA_ID", "DATA_NAME");
                    //Take.Bind();
                    //model.CheckBoxList_Filter2_Model = Take.FecthListItem().ToList();
                    break;
                case "Teacher11-1":
                    Take = new BaseBag(@"SELECT DATA_ID,DATA_NAME FROM SSYS_COMBOBOX_LIST SL3 WHERE SL3.DATA_TYPE = 'RESEARCH'", "", "DATA_ID", "DATA_NAME");
                    Take.Bind();
                    model.CheckBoxList_Filter1_Model = Take.FecthListItem().ToList();
                    //是否支領彈性薪資
                    Take = new BaseBag(@"SELECT DATA_ID, DATA_NAME FROM SSYS_COMBOBOX_LIST WHERE DATA_TYPE = 'YN' ORDER BY DATA_ID DESC", "", "DATA_ID", "DATA_NAME");
                    Take.Bind();
                    model.CheckBoxList_Filter2_Model = Take.FecthListItem().ToList();
                    break;
                case "Teacher11-2":
                    ////三分類
                    //CreateThreeKindCheckBox(Take, model);
                    ////學門
                    //CreateDisciplineCheckBox(Take, model);
                    ////學類
                    //CreateClassNameCheckBox(Take, model);
                    #region 新統計處單位代碼
                    CreateIscedLevel1(Take, model);                    
                    CreateIscedLevel2(Take, model);                    
                    CreateIscedLevel3(Take, model);
                    CreateIscedLevel4(Take, model);
                    #endregion

                    //國別
                    CreateNationCheckComboBox(Take, model);

                    Take = new BaseBag(@"SELECT DATA_ID,DATA_NAME FROM SSYS_COMBOBOX_LIST SL3 WHERE SL3.DATA_TYPE = 'RESEARCH'", "", "DATA_ID", "DATA_NAME");
                    Take.Bind();
                    model.CheckBoxList_Filter1_Model = Take.FecthListItem().ToList();
                    //是否支領彈性薪資
                    Take = new BaseBag(@"SELECT DATA_ID, DATA_NAME FROM SSYS_COMBOBOX_LIST WHERE DATA_TYPE = 'YN' ORDER BY DATA_ID DESC", "", "DATA_ID", "DATA_NAME");
                    Take.Bind();
                    model.CheckBoxList_Filter2_Model = Take.FecthListItem().ToList();
                    break;
                case "Teacher18":
                    //專兼任
                    model.CheckBoxList_Filter1_Model = CreateTeacherPositionCheckBox(Take, model);
                    #region 授課時數
                    //授課時數
                    Take = new BaseBag(@"SELECT DATA_ID, DATA_NAME FROM SSYS_COMBOBOX_LIST WHERE DATA_TYPE ='TEACH_HOUR'", "", "DATA_ID", "DATA_NAME");
                    Take.Bind();
                    model.CheckBoxList_Filter2_Model = Take.FecthListItem().ToList();
                    #endregion
                    //編制內/編制外
                    model.CheckBoxList_Filter3_Model = CreateTeacherSECONDMENTCheckBox();
                    //國籍別
                    model.CheckBoxList_Filter4_Model = CreateTAIWANCheckBox();
                    break;
                case "Teacher19":
                    //編制內/編制外
                    model.CheckBoxList_Filter1_Model = CreateTeacherSECONDMENTCheckBox();
                    //國籍別
                    model.CheckBoxList_Filter2_Model = CreateTAIWANCheckBox();
                    break;
                case "Teacher20":
                    //編制內/編制外
                    model.CheckBoxList_Filter1_Model = CreateTeacherSECONDMENTCheckBox();
                    //國籍別
                    model.CheckBoxList_Filter2_Model = CreateTAIWANCheckBox();
                    break;
                #endregion
                #region 校務類CheckBox
                case "SchoolStuff01-1":
                    Take = new BaseBag(@"SELECT DATA_ID, DATA_NAME FROM SSYS_COMBOBOX_LIST WHERE DATA_TYPE = 'CITY' ORDER BY SORTING_CODE", "", "DATA_ID", "DATA_NAME");
                    Take.Bind();
                    model.CheckBoxList_Filter1_Model = Take.FecthListItem().ToList();

                    SelectListItem s1 = new SelectListItem();
                    s1.Selected = false; s1.Text = "校本部"; s1.Value = "校本部";
                    SelectListItem s2 = new SelectListItem();
                    s2.Selected = false; s2.Text = "分部"; s2.Value = "分部";
                    SelectListItem s3 = new SelectListItem();
                    s3.Selected = false; s3.Text = "校外教學"; s3.Value = "校外教學";
                    SelectListItem s4 = new SelectListItem();
                    s4.Selected = false; s4.Text = "實習農場"; s4.Value = "實習農場";
                    SelectListItem s5 = new SelectListItem();
                    s5.Selected = false; s5.Text = "附設醫院及附設實習會館"; s5.Value = "附設醫院及附設實習會館";
                    SelectListItem s6 = new SelectListItem();
                    s6.Selected = false; s6.Text = "旅館"; s6.Value = "旅館";

                    model.CheckBoxList_Filter2_Model = new List<SelectListItem>();
                    model.CheckBoxList_Filter2_Model.Add(s1);
                    model.CheckBoxList_Filter2_Model.Add(s2);
                    model.CheckBoxList_Filter2_Model.Add(s3);
                    model.CheckBoxList_Filter2_Model.Add(s4);
                    model.CheckBoxList_Filter2_Model.Add(s5);
                    model.CheckBoxList_Filter2_Model.Add(s6);
                    break;
                case "SchoolStuff01-2":
                    Take = new BaseBag(@"SELECT DATA_ID, DATA_NAME FROM SSYS_COMBOBOX_LIST WHERE DATA_TYPE = 'CITY' ORDER BY SORTING_CODE", "", "DATA_ID", "DATA_NAME");
                    Take.Bind();
                    model.CheckBoxList_Filter1_Model = Take.FecthListItem().ToList();

                    SelectListItem a1 = new SelectListItem();
                    a1.Selected = false; a1.Text = "校本部"; a1.Value = "校本部";
                    SelectListItem b1 = new SelectListItem();
                    b1.Selected = false; b1.Text = "分部"; b1.Value = "分部";
                    SelectListItem c1 = new SelectListItem();
                    c1.Selected = false; c1.Text = "校外教學"; c1.Value = "校外教學";
                    SelectListItem d1 = new SelectListItem();
                    d1.Selected = false; d1.Text = "實習農場"; d1.Value = "實習農場";
                    SelectListItem e1 = new SelectListItem();
                    e1.Selected = false; e1.Text = "附設醫院及附設實習會館"; e1.Value = "附設醫院及附設實習會館";
                    SelectListItem f1 = new SelectListItem();
                    f1.Selected = false; f1.Text = "旅館"; f1.Value = "旅館";

                    model.CheckBoxList_Filter2_Model = new List<SelectListItem>();
                    model.CheckBoxList_Filter2_Model.Add(a1);
                    model.CheckBoxList_Filter2_Model.Add(b1);
                    model.CheckBoxList_Filter2_Model.Add(c1);
                    model.CheckBoxList_Filter2_Model.Add(d1);
                    model.CheckBoxList_Filter2_Model.Add(e1);
                    model.CheckBoxList_Filter2_Model.Add(f1);

                    SelectListItem a2 = new SelectListItem();
                    a2.Selected = false; a2.Text = "自有"; a2.Value = "自有";
                    SelectListItem b2 = new SelectListItem();
                    b2.Selected = false; b2.Text = "租賃"; b2.Value = "租賃";

                    model.CheckBoxList_Filter3_Model = new List<SelectListItem>();
                    model.CheckBoxList_Filter3_Model.Add(a2);
                    model.CheckBoxList_Filter3_Model.Add(b2);

                    Take = new BaseBag(@"SELECT DATA_ID,DATA_NAME FROM SSYS_COMBOBOX_LIST WHERE DATA_TYPE='RENT_STATUS'", "", "DATA_ID", "DATA_NAME");
                    Take.Bind();
                    model.CheckBoxList_Filter4_Model = Take.FecthListItem().ToList();

                    Take = new BaseBag(@"SELECT DATA_ID,DATA_NAME FROM SSYS_COMBOBOX_LIST WHERE DATA_TYPE='ARCHITECTRUE_TYPE' order by 
(CASE DATA_ID WHEN 'Education' THEN '0' WHEN 'Lodging' THEN '1' WHEN 'Teacher' THEN '2' WHEN 'Ancillary' THEN '3' ELSE '99' END)", "", "DATA_ID", "DATA_NAME");
                    Take.Bind();
                    model.CheckBoxList_Filter5_Model = Take.FecthListItem().ToList();
                    break;
                case "SchoolStuff02-1":
                    Take = new BaseBag(@"SELECT DATA_ID, DATA_NAME FROM SSYS_COMBOBOX_LIST WHERE DATA_TYPE = 'CITY' ORDER BY SORTING_CODE", "", "DATA_ID", "DATA_NAME");
                    Take.Bind();
                    model.CheckBoxList_Filter1_Model = Take.FecthListItem().ToList();
                    break;
                case "SchoolStuff03-1":
                    Take = new BaseBag(@"SELECT DATA_ID, DATA_NAME FROM SSYS_COMBOBOX_LIST WHERE DATA_TYPE = 'CITY' ORDER BY SORTING_CODE", "", "DATA_ID", "DATA_NAME");
                    Take.Bind();
                    model.CheckBoxList_Filter1_Model = Take.FecthListItem().ToList();
                    break;
                case "SchoolStuff03-2":
                    Take = new BaseBag(@"SELECT DATA_ID, DATA_NAME FROM SSYS_COMBOBOX_LIST WHERE DATA_TYPE = 'CITY' ORDER BY SORTING_CODE", "", "DATA_ID", "DATA_NAME");
                    Take.Bind();
                    model.CheckBoxList_Filter1_Model = Take.FecthListItem().ToList();
                    break;
                case "SchoolStuff04-1":
                    Take = new BaseBag(@"SELECT DATA_ID, DATA_NAME FROM SSYS_COMBOBOX_LIST WHERE DATA_TYPE = 'CITY' ORDER BY SORTING_CODE", "", "DATA_ID", "DATA_NAME");
                    Take.Bind();
                    model.CheckBoxList_Filter1_Model = Take.FecthListItem().ToList();

                    Take = new BaseBag(@"SELECT DATA_ID, DATA_NAME FROM SSYS_COMBOBOX_LIST AS SL3 WHERE SL3.DATA_TYPE = 'YN' ORDER BY DATA_ID DESC", "", "DATA_ID", "DATA_NAME");
                    Take.Bind();
                    model.CheckBoxList_Filter2_Model = Take.FecthListItem().ToList();
                    break;
                case "SchoolStuff05-1":
                    Take = new BaseBag(@"SELECT DATA_ID, DATA_NAME FROM SSYS_COMBOBOX_LIST WHERE DATA_TYPE = 'CITY' ORDER BY SORTING_CODE", "", "DATA_ID", "DATA_NAME");
                    Take.Bind();
                    model.CheckBoxList_Filter1_Model = Take.FecthListItem().ToList();

                    SelectListItem SchoolStuff05_1 = new SelectListItem();
                    SchoolStuff05_1.Selected = false; SchoolStuff05_1.Text = "一年級學生"; SchoolStuff05_1.Value = "Y";
                    SelectListItem SchoolStuff05_2 = new SelectListItem();
                    SchoolStuff05_2.Selected = false; SchoolStuff05_2.Text = "非一年級學生"; SchoolStuff05_2.Value = "N";
                    SelectListItem SchoolStuff05_3 = new SelectListItem();
                    SchoolStuff05_3.Selected = false; SchoolStuff05_3.Text = "其他"; SchoolStuff05_3.Value = "O";

                    model.CheckBoxList_Filter2_Model = new List<SelectListItem>();
                    model.CheckBoxList_Filter2_Model.Add(SchoolStuff05_1);
                    model.CheckBoxList_Filter2_Model.Add(SchoolStuff05_2);
                    model.CheckBoxList_Filter2_Model.Add(SchoolStuff05_3);
                    break;
                case "SchoolStuff08-1":
                    //身份類別
                    Take = new BaseBag(@"SELECT SL.DATA_ID, SL.DATA_NAME FROM SSYS_COMBOBOX_LIST SL WHERE SL.DATA_TYPE = 'SCHOOL8' AND DATA_ID IN ('A','B','C','D','E','F','H','I') ORDER BY DATA_ID DESC", "", "DATA_ID", "DATA_NAME");
                    Take.Bind();
                    model.CheckBoxList_Filter1_Model = Take.FecthListItem().ToList();
                    //減免分類
                    Take = new BaseBag(@"SELECT SL.DATA_ID, SL.DATA_NAME FROM SSYS_COMBOBOX_LIST SL WHERE SL.DATA_TYPE = 'SCHOOL8' AND DATA_ID IN ('IN',
'FULL','HEAVY','MIDDLE','LIGHT') ORDER BY (CASE DATA_ID WHEN 'LIGHT' THEN '0' WHEN 'MIDDLE' THEN '1' WHEN 'HEAVY' THEN '2' ELSE '99' END)", "", "DATA_ID", "DATA_NAME");
                    Take.Bind();
                    model.CheckBoxList_Filter2_Model = Take.FecthListItem().ToList();
                    break;
                case "SchoolStuff11-1":
                    //男女
                    Take = new BaseBag(@"select DATA_ID,DATA_NAME from SSYS_COMBOBOX_LIST where DATA_TYPE = 'GENDER' ORDER BY DATA_ID DESC", "", "DATA_ID", "DATA_NAME");
                    Take.Bind();
                    model.CheckBoxList_Filter1_Model = Take.FecthListItem().ToList();
                    break;
                case "SchoolStuff11-1-2":
                    //男女
                    Take = new BaseBag(@"select DATA_ID,DATA_NAME from SSYS_COMBOBOX_LIST where DATA_TYPE = 'GENDER' ORDER BY DATA_ID DESC", "", "DATA_ID", "DATA_NAME");
                    Take.Bind();
                    model.CheckBoxList_Filter1_Model = Take.FecthListItem().ToList();
                    break;
                case "SchoolStuff11-2":
                    //男女
                    Take = new BaseBag(@"select DATA_ID,DATA_NAME from SSYS_COMBOBOX_LIST where DATA_TYPE = 'GENDER' ORDER BY DATA_ID DESC", "", "DATA_ID", "DATA_NAME");
                    Take.Bind();
                    model.CheckBoxList_Filter1_Model = Take.FecthListItem().ToList();
                    //助學措施類別
                    Take = new BaseBag(@"select DATA_ID,DATA_NAME from SSYS_COMBOBOX_LIST where DATA_TYPE = 'SCHOOL9' AND DATA_ID NOT IN ('A')", "", "DATA_ID", "DATA_NAME");
                    Take.Bind();
                    model.CheckBoxList_Filter2_Model = Take.FecthListItem().ToList();
                    break;
                case "SchoolStuffEngCourse01-1":
                    #region 學制
                    CreateDepDetCheckBox(model);
                    #endregion
                    break;
                case "SchoolStuffCourseCredits01-1":
                    ////三分類
                    //CreateThreeKindCheckBox(Take, model);
                    ////學門
                    //CreateDisciplineCheckBox(Take, model);
                    ////學類
                    //CreateClassNameCheckBox(Take, model);
                    #region 新統計處單位代碼
                    CreateIscedLevel1(Take, model);                    
                    CreateIscedLevel2(Take, model);                    
                    CreateIscedLevel3(Take, model);
                    CreateIscedLevel4(Take, model);
                    #endregion

                    #region 學制
                    CreateDepDetCheckBox(model);
                    #endregion
                    break;
                case "SchoolStuffGraduateCreditStructure01-1":
                    ////三分類
                    //CreateThreeKindCheckBox(Take, model);
                    ////學門
                    //CreateDisciplineCheckBox(Take, model);
                    ////學類
                    //CreateClassNameCheckBox(Take, model);
                    #region 新統計處單位代碼
                    CreateIscedLevel1(Take, model);                    
                    CreateIscedLevel2(Take, model);                    
                    CreateIscedLevel3(Take, model);
                    CreateIscedLevel4(Take, model);
                    #endregion

                    #region 學制
                    CreateDepDetCheckBox(model);
                    #endregion
                    break;
                case "SchoolStuffAssistantFund01-1":
                    SelectListItem SchoolStuffAssistantFund01 = new SelectListItem();
                    SchoolStuffAssistantFund01.Selected = false; SchoolStuffAssistantFund01.Text = "工讀/附服務負擔"; SchoolStuffAssistantFund01.Value = "PartTime";
                    SelectListItem SchoolStuffAssistantFund02 = new SelectListItem();
                    SchoolStuffAssistantFund02.Selected = false; SchoolStuffAssistantFund02.Text = "研究助理"; SchoolStuffAssistantFund02.Value = "Research";
                    SelectListItem SchoolStuffAssistantFund03 = new SelectListItem();
                    SchoolStuffAssistantFund03.Selected = false; SchoolStuffAssistantFund03.Text = "教學助理"; SchoolStuffAssistantFund03.Value = "Teaching";

                    model.CheckBoxList_Filter1_Model = new List<SelectListItem>();
                    model.CheckBoxList_Filter1_Model.Add(SchoolStuffAssistantFund01);
                    model.CheckBoxList_Filter1_Model.Add(SchoolStuffAssistantFund02);
                    model.CheckBoxList_Filter1_Model.Add(SchoolStuffAssistantFund03);
                    break;
                case "SchoolStuffStipendImplementationEffect01-1":
                    SelectListItem SchoolStuffStipendImplementationEffect01_1 = new SelectListItem();
                    SchoolStuffStipendImplementationEffect01_1.Selected = false; SchoolStuffStipendImplementationEffect01_1.Text = "工讀助學金"; SchoolStuffStipendImplementationEffect01_1.Value = "PartTimeSupport";
                    SelectListItem SchoolStuffStipendImplementationEffect01_2 = new SelectListItem();
                    SchoolStuffStipendImplementationEffect01_2.Selected = false; SchoolStuffStipendImplementationEffect01_2.Text = "生活助學金"; SchoolStuffStipendImplementationEffect01_2.Value = "ActivitySupport";

                    SelectListItem SchoolStuffAssistantFund02_1 = new SelectListItem();
                    SchoolStuffAssistantFund02_1.Selected = false; SchoolStuffAssistantFund02_1.Text = "純助學型"; SchoolStuffAssistantFund02_1.Value = "Study";
                    SelectListItem SchoolStuffAssistantFund02_2 = new SelectListItem();
                    SchoolStuffAssistantFund02_2.Selected = false; SchoolStuffAssistantFund02_2.Text = "勞僱型"; SchoolStuffAssistantFund02_2.Value = "Hire";
                    SelectListItem SchoolStuffAssistantFund02_3 = new SelectListItem();
                    SchoolStuffAssistantFund02_3.Selected = false; SchoolStuffAssistantFund02_3.Text = "附服務負擔型"; SchoolStuffAssistantFund02_3.Value = "RequestService";

                    model.CheckBoxList_Filter1_Model = new List<SelectListItem>();
                    model.CheckBoxList_Filter1_Model.Add(SchoolStuffStipendImplementationEffect01_1);
                    model.CheckBoxList_Filter1_Model.Add(SchoolStuffStipendImplementationEffect01_2);
                    
                    model.CheckBoxList_Filter2_Model = new List<SelectListItem>();
                    model.CheckBoxList_Filter2_Model.Add(SchoolStuffAssistantFund02_1);
                    model.CheckBoxList_Filter2_Model.Add(SchoolStuffAssistantFund02_2);
                    model.CheckBoxList_Filter2_Model.Add(SchoolStuffAssistantFund02_3);
                    break;
                case "SchoolStuffAvgMonthlyExpensesOfAssistant01-1":
                    SelectListItem month1 = new SelectListItem();
                    month1.Selected = false; month1.Text = "1"; month1.Value = "1";                    
                    SelectListItem month2 = new SelectListItem();
                    month2.Selected = false; month2.Text = "2"; month2.Value = "2";
                    SelectListItem month3 = new SelectListItem();
                    month3.Selected = false; month3.Text = "3"; month3.Value = "3";
                    SelectListItem month4 = new SelectListItem();
                    month4.Selected = false; month4.Text = "4"; month4.Value = "4";
                    SelectListItem month5 = new SelectListItem();
                    month5.Selected = false; month5.Text = "5"; month5.Value = "5";
                    SelectListItem month6 = new SelectListItem();
                    month6.Selected = false; month6.Text = "6"; month6.Value = "6";
                    SelectListItem month7 = new SelectListItem();
                    month7.Selected = false; month7.Text = "7"; month7.Value = "7";
                    SelectListItem month8 = new SelectListItem();
                    month8.Selected = false; month8.Text = "8"; month8.Value = "8";
                    SelectListItem month9 = new SelectListItem();
                    month9.Selected = false; month9.Text = "9"; month9.Value = "9";
                    SelectListItem month10 = new SelectListItem();
                    month10.Selected = false; month10.Text = "10"; month10.Value = "10";
                    SelectListItem month11 = new SelectListItem();
                    month11.Selected = false; month11.Text = "11"; month11.Value = "11";
                    SelectListItem month12 = new SelectListItem();
                    month12.Selected = false; month12.Text = "12"; month12.Value = "12";

                    model.CheckBoxList_Filter1_Model = new List<SelectListItem>();
                    model.CheckBoxList_Filter1_Model.Add(month1);
                    model.CheckBoxList_Filter1_Model.Add(month2);
                    model.CheckBoxList_Filter1_Model.Add(month3);
                    model.CheckBoxList_Filter1_Model.Add(month4);
                    model.CheckBoxList_Filter1_Model.Add(month5);
                    model.CheckBoxList_Filter1_Model.Add(month6);
                    model.CheckBoxList_Filter1_Model.Add(month7);
                    model.CheckBoxList_Filter1_Model.Add(month8);
                    model.CheckBoxList_Filter1_Model.Add(month9);
                    model.CheckBoxList_Filter1_Model.Add(month10);
                    model.CheckBoxList_Filter1_Model.Add(month11);
                    model.CheckBoxList_Filter1_Model.Add(month12);
                    break;
                #endregion
                #region 研究類checkbox
                case "Research03-2":
                    ////三分類
                    //CreateThreeKindCheckBox(Take, model);
                    ////學門
                    //CreateDisciplineCheckBox(Take, model);
                    ////學類
                    //CreateClassNameCheckBox(Take, model);
                    #region 新統計處單位代碼
                    CreateIscedLevel1(Take, model);                    
                    CreateIscedLevel2(Take, model);                    
                    CreateIscedLevel3(Take, model);
                    CreateIscedLevel4(Take, model);
                    #endregion

                    break;
                case "Research04-1":
                    Take = new BaseBag(@"SELECT DATA_ID, DATA_NAME FROM SSYS_COMBOBOX_LIST WHERE DATA_TYPE = 'RESEARCH4'", "", "DATA_ID", "DATA_NAME");
                    Take.Bind();
                    model.CheckBoxList_Filter1_Model = Take.FecthListItem().ToList();
                    break;
                case "Research04-2":
                    Take = new BaseBag(@"SELECT DATA_ID, DATA_NAME FROM SSYS_COMBOBOX_LIST WHERE DATA_TYPE = 'RESEARCH4'", "", "DATA_ID", "DATA_NAME");
                    Take.Bind();
                    model.CheckBoxList_Filter1_Model = Take.FecthListItem().ToList();
                    break;
                case "Research05-0-2":
                    //五大洲
                    Take = new BaseBag(@"SELECT SL.DATA_ID, CASE SL.DATA_NAME WHEN '北美' THEN '美洲' ELSE SL.DATA_NAME END AS DATA_NAME 
FROM SSYS_COMBOBOX_LIST AS SL WHERE SL.DATA_TYPE = 'STATE' AND SL.DATA_ID NOT IN ('5','6','2','9')", "", "DATA_ID", "DATA_NAME");
                    Take.Bind();
                    model.CheckBoxList_Filter1_Model = Take.FecthListItem().ToList();
                    //國別
                    CreateNationCheckComboBox(Take, model);
                    break;
                case "Research05-2":
                    Take = new BaseBag(@"SELECT DATA_ID, DATA_NAME FROM SSYS_COMBOBOX_LIST WHERE DATA_TYPE = 'RESEARCH5'", "", "DATA_ID", "DATA_NAME");
                    Take.Bind();
                    model.CheckBoxList_Filter1_Model = Take.FecthListItem().ToList();
                    //國別
                    CreateNationCheckComboBox(Take, model);
                    break;
                case "Research06-0-2":
                    //五大洲
                    Take = new BaseBag(@"SELECT SL.DATA_ID, CASE SL.DATA_NAME WHEN '北美' THEN '美洲' ELSE SL.DATA_NAME END AS DATA_NAME 
FROM SSYS_COMBOBOX_LIST AS SL WHERE SL.DATA_TYPE = 'STATE' AND SL.DATA_ID NOT IN ('5','6','2','9')", "", "DATA_ID", "DATA_NAME");
                    Take.Bind();
                    model.CheckBoxList_Filter1_Model = Take.FecthListItem().ToList();

                    //國別
                    CreateNationCheckComboBox(Take, model);
                    break;
                //case "Research06-1":
                //    //國別
                //    CreateNationCheckComboBox(Take, model);
                //    break;
                //case "Research07-1":
                //    Take = new BaseBag(@"SELECT DATA_ID, DATA_NAME FROM SSYS_COMBOBOX_LIST WHERE DATA_TYPE = 'RESEARCH7' AND DATA_ID IN('G','E','O') ORDER BY SORTING_CODE", "", "DATA_ID", "DATA_NAME");
                //    Take.Bind();
                //    model.CheckBoxList_Filter1_Model = Take.FecthListItem().ToList();
                //    break;
                //case "Research08-1":
                //    Take = new BaseBag(@"SELECT DATA_ID, DATA_NAME FROM SSYS_COMBOBOX_LIST WHERE DATA_TYPE = 'RESEARCH8' AND DATA_ID IN('G','E','O') ORDER BY SORTING_CODE", "", "DATA_ID", "DATA_NAME");
                //    Take.Bind();
                //    model.CheckBoxList_Filter1_Model = Take.FecthListItem().ToList();
                //    break;
                case "Research14-1":
                    Take = new BaseBag(@"SELECT DATA_ID, DATA_NAME FROM SSYS_COMBOBOX_LIST AS SL2 WHERE SL2.DATA_TYPE = 'RESEARCH13'", "", "DATA_ID", "DATA_NAME");
                    Take.Bind();
                    model.CheckBoxList_Filter1_Model = Take.FecthListItem().ToList();
                    Take = new BaseBag(@"SELECT DATA_ID, DATA_NAME FROM SSYS_COMBOBOX_LIST AS SL3 WHERE SL3.DATA_TYPE = 'YN' ORDER BY DATA_ID DESC", "", "DATA_ID", "DATA_NAME");
                    Take.Bind();
                    model.CheckBoxList_Filter2_Model = Take.FecthListItem().ToList();
                    break;
                case "Research14-2":
                    ////三分類
                    //CreateThreeKindCheckBox(Take, model);
                    ////學門
                    //CreateDisciplineCheckBox(Take, model);
                    ////學類
                    //CreateClassNameCheckBox(Take, model);
                    #region 新統計處單位代碼
                    CreateIscedLevel1(Take, model);                    
                    CreateIscedLevel2(Take, model);                    
                    CreateIscedLevel3(Take, model);
                    CreateIscedLevel4(Take, model);
                    #endregion

                    Take = new BaseBag(@"SELECT DATA_ID, DATA_NAME FROM SSYS_COMBOBOX_LIST AS SL2 WHERE SL2.DATA_TYPE = 'RESEARCH13'", "", "DATA_ID", "DATA_NAME");
                    Take.Bind();
                    model.CheckBoxList_Filter1_Model = Take.FecthListItem().ToList();
                    Take = new BaseBag(@"SELECT DATA_ID, DATA_NAME FROM SSYS_COMBOBOX_LIST AS SL3 WHERE SL3.DATA_TYPE = 'YN' ORDER BY DATA_ID DESC", "", "DATA_ID", "DATA_NAME");
                    Take.Bind();
                    model.CheckBoxList_Filter2_Model = Take.FecthListItem().ToList();
                    //國別
                    CreateNationCheckComboBox(Take, model);
                    break;
                case "Research15-1":
                    //五大洲
                    Take = new BaseBag(@"SELECT SL.DATA_ID, CASE SL.DATA_NAME WHEN '北美' THEN '美洲' ELSE SL.DATA_NAME END AS DATA_NAME 
FROM SSYS_COMBOBOX_LIST AS SL WHERE SL.DATA_TYPE = 'STATE' AND SL.DATA_ID NOT IN ('5','6','2','9')", "", "DATA_ID", "DATA_NAME");
                    Take.Bind();
                    model.CheckBoxList_Filter2_Model = Take.FecthListItem().ToList();
                    //國別
                    CreateNationCheckComboBox(Take, model);

                    Take = new BaseBag(@"SELECT DATA_ID, DATA_NAME FROM SSYS_COMBOBOX_LIST AS SL3 WHERE SL3.DATA_TYPE = 'YN' ORDER BY DATA_ID DESC", "", "DATA_ID", "DATA_NAME");
                    Take.Bind();
                    model.CheckBoxList_Filter1_Model = Take.FecthListItem().ToList();
                    break;
                case "Research15-2":
                    Take = new BaseBag(@"SELECT DATA_ID, DATA_NAME FROM SSYS_COMBOBOX_LIST AS SL3 WHERE SL3.DATA_TYPE = 'YN' ORDER BY DATA_ID DESC", "", "DATA_ID", "DATA_NAME");
                    Take.Bind();
                    model.CheckBoxList_Filter1_Model = Take.FecthListItem().ToList();
                    //五大洲
                    Take = new BaseBag(@"SELECT SL.DATA_ID, CASE SL.DATA_NAME WHEN '北美' THEN '美洲' ELSE SL.DATA_NAME END AS DATA_NAME 
FROM SSYS_COMBOBOX_LIST AS SL WHERE SL.DATA_TYPE = 'STATE' AND SL.DATA_ID NOT IN ('5','6','2','9')", "", "DATA_ID", "DATA_NAME");
                    Take.Bind();
                    model.CheckBoxList_Filter2_Model = Take.FecthListItem().ToList();
                    //國別
                    CreateNationCheckComboBox(Take, model);
                    break;
                case "Research16-1":
                    Take = new BaseBag(@"SELECT DATA_ID, DATA_NAME FROM SSYS_COMBOBOX_LIST AS SL2 WHERE SL2.DATA_TYPE = 'RESEARCH15' AND DATA_ID IN ('A','B','O')", "", "DATA_ID", "DATA_NAME");
                    Take.Bind();
                    model.CheckBoxList_Filter1_Model = Take.FecthListItem().ToList();
                    Take = new BaseBag(@"SELECT DATA_ID, DATA_NAME FROM SSYS_COMBOBOX_LIST AS SL3 WHERE SL3.DATA_TYPE = 'RESEARCH15' AND DATA_ID NOT IN ('A','B','O')", "", "DATA_ID", "DATA_NAME");
                    Take.Bind();
                    model.CheckBoxList_Filter2_Model = Take.FecthListItem().ToList();
                    Take = new BaseBag(@"SELECT DATA_ID, DATA_NAME FROM SSYS_COMBOBOX_LIST AS SL3 WHERE SL3.DATA_TYPE = 'YN' ORDER BY DATA_ID DESC", "", "DATA_ID", "DATA_NAME");
                    Take.Bind();
                    model.CheckBoxList_Filter3_Model = Take.FecthListItem().ToList();
                    Take = new BaseBag(@"SELECT DATA_ID, DATA_NAME FROM SSYS_COMBOBOX_LIST AS SL4 WHERE SL4.DATA_TYPE = 'YN' ORDER BY DATA_ID DESC", "", "DATA_ID", "DATA_NAME");
                    Take.Bind();
                    model.CheckBoxList_Filter4_Model = Take.FecthListItem().ToList();
                    break;
                case "Research16-2":
                    ////三分類
                    //CreateThreeKindCheckBox(Take, model);
                    ////學門
                    //CreateDisciplineCheckBox(Take, model);
                    ////學類
                    //CreateClassNameCheckBox(Take, model);
                    #region 新統計處單位代碼
                    CreateIscedLevel1(Take, model);                    
                    CreateIscedLevel2(Take, model);                    
                    CreateIscedLevel3(Take, model);
                    CreateIscedLevel4(Take, model);
                    #endregion

                    Take = new BaseBag(@"SELECT DATA_ID, DATA_NAME FROM SSYS_COMBOBOX_LIST AS SL2 WHERE SL2.DATA_TYPE = 'RESEARCH15' AND DATA_ID IN ('A','B','O')", "", "DATA_ID", "DATA_NAME");
                    Take.Bind();
                    model.CheckBoxList_Filter1_Model = Take.FecthListItem().ToList();
                    Take = new BaseBag(@"SELECT DATA_ID, DATA_NAME FROM SSYS_COMBOBOX_LIST AS SL3 WHERE SL3.DATA_TYPE = 'RESEARCH15' AND DATA_ID NOT IN ('A','B','O')", "", "DATA_ID", "DATA_NAME");
                    Take.Bind();
                    model.CheckBoxList_Filter2_Model = Take.FecthListItem().ToList();
                    Take = new BaseBag(@"SELECT DATA_ID, DATA_NAME FROM SSYS_COMBOBOX_LIST AS SL3 WHERE SL3.DATA_TYPE = 'YN' ORDER BY DATA_ID DESC", "", "DATA_ID", "DATA_NAME");
                    Take.Bind();
                    model.CheckBoxList_Filter3_Model = Take.FecthListItem().ToList();
                    model.CheckBoxList_Filter4_Model = Take.FecthListItem().ToList();
                    model.CheckBoxList_Filter5_Model = Take.FecthListItem().ToList();
                    break;
                case "Research17-0-2":
                    //五大洲
                    Take = new BaseBag(@"SELECT SL.DATA_ID, CASE SL.DATA_NAME WHEN '北美' THEN '美洲' ELSE SL.DATA_NAME END AS DATA_NAME 
FROM SSYS_COMBOBOX_LIST AS SL WHERE SL.DATA_TYPE = 'STATE' AND SL.DATA_ID NOT IN ('5','6','2','9')", "", "DATA_ID", "DATA_NAME");
                    Take.Bind();
                    model.CheckBoxList_Filter1_Model = Take.FecthListItem().ToList();

                    //國別
                    CreateNationCheckComboBox(Take, model);
                    break;
                //case "Research17-1":
                //    //國別
                //    CreateNationCheckComboBox(Take, model);
                //    break;
                case "Research17-2":
                    ////三分類
                    //CreateThreeKindCheckBox(Take, model);
                    ////學門
                    //CreateDisciplineCheckBox(Take, model);
                    ////學類
                    //CreateClassNameCheckBox(Take, model);
                    #region 新統計處單位代碼
                    CreateIscedLevel1(Take, model);                    
                    CreateIscedLevel2(Take, model);                    
                    CreateIscedLevel3(Take, model);
                    CreateIscedLevel4(Take, model);
                    #endregion

                    //國別
                    CreateNationCheckComboBox(Take, model);
                    break;
                case "Research32-1":
                    SelectListItem Research32_a = new SelectListItem();
                    Research32_a.Selected = false; Research32_a.Text = "公司"; Research32_a.Value = "公司";
                    SelectListItem Research32_b = new SelectListItem();
                    Research32_b.Selected = false; Research32_b.Text = "行號"; Research32_b.Value = "行號";

                    model.CheckBoxList_Filter1_Model = new List<SelectListItem>();
                    model.CheckBoxList_Filter1_Model.Add(Research32_a);
                    model.CheckBoxList_Filter1_Model.Add(Research32_b);

                    Take = new BaseBag(@"SELECT DATA_ID, DATA_NAME FROM SSYS_COMBOBOX_LIST AS SL3 WHERE SL3.DATA_TYPE = 'YN' ORDER BY DATA_ID DESC", "", "DATA_ID", "DATA_NAME");
                    Take.Bind();
                    model.CheckBoxList_Filter2_Model = Take.FecthListItem().ToList();
                    model.CheckBoxList_Filter3_Model = Take.FecthListItem().ToList();
                    model.CheckBoxList_Filter4_Model = Take.FecthListItem().ToList();
                    model.CheckBoxList_Filter5_Model = Take.FecthListItem().ToList();
                    model.CheckBoxList_Filter6_Model = Take.FecthListItem().ToList();
                    break;
                #endregion
                #region 財務類CheckBox
                case "Finance01-1":
                    Take = new BaseBag(@"SELECT DATA_ID, DATA_NAME FROM SSYS_COMBOBOX_LIST WHERE DATA_TYPE = 'UNIVERSITY_TYPE' AND ACTIVE='Y' AND DATA_ID NOT IN('Air','Rel') ORDER BY SORTING_CODE", "", "DATA_ID", "DATA_NAME");
                    Take.Bind();
                    model.CheckBoxList_Type_Model = Take.FecthListItem().ToList();

                    Take = new BaseBag(@"SELECT UNIVERSITY_NAME, UNIVERSITY_ID FROM SYS_B_UNIVERSITY WHERE ACTIVE='Y' and UNIVERSITY_KIND = 'public'", "", "UNIVERSITY_ID", "UNIVERSITY_NAME");
                    Take.Bind();
                    model.CheckBoxList_School_Model = Take.FecthListItem().ToList();
                    break;
                case "Finance01-2":
                    Take = new BaseBag(@"SELECT UNIVERSITY_NAME, UNIVERSITY_ID FROM SYS_B_UNIVERSITY WHERE ACTIVE='Y' and UNIVERSITY_KIND = 'private'", "", "UNIVERSITY_ID", "UNIVERSITY_NAME");
                    Take.Bind();
                    model.CheckBoxList_School_Model = Take.FecthListItem().ToList();
                    break;
                case "Finance02-1":
                    Take = new BaseBag(@"SELECT DATA_ID, DATA_NAME FROM SSYS_COMBOBOX_LIST WHERE DATA_TYPE = 'UNIVERSITY_TYPE' AND ACTIVE='Y' AND DATA_ID NOT IN('Air','Rel') ORDER BY SORTING_CODE", "", "DATA_ID", "DATA_NAME");
                    Take.Bind();
                    model.CheckBoxList_Type_Model = Take.FecthListItem().ToList();

                    Take = new BaseBag(@"SELECT UNIVERSITY_NAME, UNIVERSITY_ID FROM SYS_B_UNIVERSITY WHERE ACTIVE='Y' and UNIVERSITY_KIND = 'public'", "", "UNIVERSITY_ID", "UNIVERSITY_NAME");
                    Take.Bind();
                    model.CheckBoxList_School_Model = Take.FecthListItem().ToList();

                    Take = new BaseBag(@"SELECT DATA_ID, DATA_NAME FROM SSYS_COMBOBOX_LIST where DATA_TYPE = 'FINANCIAL8' and (DATA_ID = 'A' OR DATA_ID = 'B')", "", "DATA_ID", "DATA_NAME");
                    Take.Bind();
                    model.CheckBoxList_Filter1_Model = Take.FecthListItem().ToList();
                    break;
                case "Finance02-2":
                    Take = new BaseBag(@"SELECT UNIVERSITY_NAME, UNIVERSITY_ID FROM SYS_B_UNIVERSITY WHERE ACTIVE='Y' and UNIVERSITY_KIND = 'private'", "", "UNIVERSITY_ID", "UNIVERSITY_NAME");
                    Take.Bind();
                    model.CheckBoxList_School_Model = Take.FecthListItem().ToList();

                    Take = new BaseBag(@"SELECT DATA_ID, DATA_NAME FROM SSYS_COMBOBOX_LIST where DATA_TYPE = 'FINANCIAL8' and (DATA_ID = 'A' OR DATA_ID = 'B')", "", "DATA_ID", "DATA_NAME");
                    Take.Bind();
                    model.CheckBoxList_Filter1_Model = Take.FecthListItem().ToList();
                    break;
                case "Finance03-1":
                    Take = new BaseBag(@"SELECT DATA_ID, DATA_NAME FROM SSYS_COMBOBOX_LIST WHERE DATA_TYPE = 'UNIVERSITY_TYPE' AND ACTIVE='Y' AND DATA_ID NOT IN('Rel','Air','Mil') ORDER BY SORTING_CODE", "", "DATA_ID", "DATA_NAME");
                    Take.Bind();
                    model.CheckBoxList_Type_Model = Take.FecthListItem().ToList();

                    Take = new BaseBag(@"SELECT UNIVERSITY_NAME, UNIVERSITY_ID FROM SYS_B_UNIVERSITY WHERE ACTIVE='Y' and UNIVERSITY_KIND = 'private'", "", "UNIVERSITY_ID", "UNIVERSITY_NAME");
                    Take.Bind();
                    model.CheckBoxList_School_Model = Take.FecthListItem().ToList();

                    Take = new BaseBag(@"SELECT DATA_ID, DATA_NAME FROM SSYS_COMBOBOX_LIST where DATA_TYPE = 'FINANCIAL8' and (DATA_ID = 'A' OR DATA_ID = 'B')", "", "DATA_ID", "DATA_NAME");
                    Take.Bind();
                    model.CheckBoxList_Filter1_Model = Take.FecthListItem().ToList();
                    break;
                case "Finance03-2":
                    Take = new BaseBag(@"SELECT UNIVERSITY_NAME, UNIVERSITY_ID FROM SYS_B_UNIVERSITY WHERE ACTIVE='Y' and UNIVERSITY_KIND = 'private'", "", "UNIVERSITY_ID", "UNIVERSITY_NAME");
                    Take.Bind();
                    model.CheckBoxList_School_Model = Take.FecthListItem().ToList();

                    Take = new BaseBag(@"SELECT DATA_ID, DATA_NAME FROM SSYS_COMBOBOX_LIST where DATA_TYPE = 'FINANCIAL8' and (DATA_ID = 'A' OR DATA_ID = 'B')", "", "DATA_ID", "DATA_NAME");
                    Take.Bind();
                    model.CheckBoxList_Filter1_Model = Take.FecthListItem().ToList();
                    break;
                case "Finance04-1":
                    Take = new BaseBag(@"SELECT DATA_ID, DATA_NAME FROM SSYS_COMBOBOX_LIST WHERE DATA_TYPE = 'UNIVERSITY_TYPE' AND ACTIVE='Y' AND DATA_ID NOT IN('Rel','Air','Mil') ORDER BY SORTING_CODE", "", "DATA_ID", "DATA_NAME");
                    Take.Bind();
                    model.CheckBoxList_Type_Model = Take.FecthListItem().ToList();
                                        
                    Take = new BaseBag(@"SELECT UNIVERSITY_NAME, UNIVERSITY_ID FROM SYS_B_UNIVERSITY WHERE ACTIVE='Y' and UNIVERSITY_KIND = 'private'", "", "UNIVERSITY_ID", "UNIVERSITY_NAME");
                    Take.Bind();
                    model.CheckBoxList_School_Model = Take.FecthListItem().ToList();

                    Take = new BaseBag(@"SELECT DATA_ID, DATA_NAME FROM SSYS_COMBOBOX_LIST where DATA_TYPE = 'FINANCIAL8' and (DATA_ID = 'A' OR DATA_ID = 'B')", "", "DATA_ID", "DATA_NAME");
                    Take.Bind();
                    model.CheckBoxList_Filter1_Model = Take.FecthListItem().ToList();
                    break;
                case "Finance04-2":
                    Take = new BaseBag(@"SELECT UNIVERSITY_NAME, UNIVERSITY_ID FROM SYS_B_UNIVERSITY WHERE ACTIVE='Y' and UNIVERSITY_KIND = 'private'", "", "UNIVERSITY_ID", "UNIVERSITY_NAME");
                    Take.Bind();
                    model.CheckBoxList_School_Model = Take.FecthListItem().ToList();

                    Take = new BaseBag(@"SELECT DATA_ID, DATA_NAME FROM SSYS_COMBOBOX_LIST where DATA_TYPE = 'FINANCIAL8' and (DATA_ID = 'A' OR DATA_ID = 'B')", "", "DATA_ID", "DATA_NAME");
                    Take.Bind();
                    model.CheckBoxList_Filter1_Model = Take.FecthListItem().ToList();
                    break;
                #endregion
                #region 綜合類CheckBox
                case "Composite01-1":
                    //暫時學年                    
                    SelectListItem Composite01_101 = new SelectListItem();
                    Composite01_101.Selected = false; Composite01_101.Text = "101"; Composite01_101.Value = "101";
                    SelectListItem Composite01_102 = new SelectListItem();
                    Composite01_102.Selected = false; Composite01_102.Text = "102"; Composite01_102.Value = "102";

                    model.CheckBoxList_YEAR_Model = new List<SelectListItem>();
                    model.CheckBoxList_YEAR_Model.Add(Composite01_101);
                    model.CheckBoxList_YEAR_Model.Add(Composite01_102);

                    #region 學制
                    //CreateDepDetCheckBox(model);
                    Take = new BaseBag(@"SELECT DATA_ID,DATA_NAME FROM SSYS_COMBOBOX_LIST WHERE DATA_TYPE='EDU_SYSTEM' AND DATA_ID IN ('4R','4T') ORDER BY SORTING_CODE", "", "DATA_ID", "DATA_NAME");
                    Take.Bind();
                    model.CheckBoxList_DEP_DET_ID_Model = Take.FecthListItem().ToList();

                    #endregion
                    ////暫時學校類型
                    //SelectListItem Composite01_Reg = new SelectListItem();
                    //Composite01_Reg.Selected = false; Composite01_Reg.Text = "大學校院"; Composite01_Reg.Value = "Reg";
                    //SelectListItem Composite01_Tech = new SelectListItem();
                    //Composite01_Tech.Selected = false; Composite01_Tech.Text = "技專校院"; Composite01_Tech.Value = "Tech";

                    //model.CheckBoxList_Type_Model = new List<SelectListItem>();
                    //model.CheckBoxList_Type_Model.Add(Composite01_Reg);
                    //model.CheckBoxList_Type_Model.Add(Composite01_Tech);
                    break;
                case "Composite02-1":
                    //暫時學年
                    SelectListItem Composite02_100 = new SelectListItem();
                    Composite02_100.Selected = false; Composite02_100.Text = "100"; Composite02_100.Value = "100";
                    SelectListItem Composite02_101 = new SelectListItem();
                    Composite02_101.Selected = false; Composite02_101.Text = "101"; Composite02_101.Value = "101";

                    model.CheckBoxList_YEAR_Model = new List<SelectListItem>();
                    model.CheckBoxList_YEAR_Model.Add(Composite02_100);
                    model.CheckBoxList_YEAR_Model.Add(Composite02_101);
                    break;
                case "Composite03-1":
                    #region 學制
                    CreateDepDetCheckBox(model);
                    #endregion
                    break;
                case "Composite04-1":
                    #region 學制
                    CreateDepDetCheckBox(model);
                    #endregion
                    break;
                #endregion
            }
        }

        #region CheckBox For Chart

        public class GetChartCheckBox
        {
            BaseBag Take;

            public void YEAR(ChartQueryViewModels model, string dbTable)
            {
                //學年
                if (dbTable == "SYS_RPT_STUDENT5")
                {
                    Take = new BaseBag(@"select distinct YEAR from SYS_RPT_S8_SUM_VIEW ORDER BY YEAR", "", "YEAR", "YEAR");
                    Take.Bind();
                }
                else
                {                    
                    Take = new BaseBag(@"SELECT YEAR FROM SYS_RPT_MST WHERE RPT_MST_KEY IN(
SELECT DISTINCT RPT_MST_KEY FROM " + dbTable + ") ORDER BY YEAR", "", "YEAR", "YEAR");
                    Take.Bind();
                }
                model.CheckBoxList_YEAR_Model = Take.FecthListItem().ToList();

                if (model.TableEngName.Contains("WholeYear"))
                    model.CheckBoxYearTitle = "年度：";
                else
                    model.CheckBoxYearTitle = "學年度：";
            }

            public void SEMESTER(ChartQueryViewModels model)
            {
                Take = new BaseBag(@"SELECT DATA_ID, CASE DATA_NAME WHEN '上學期' THEN '上學期(第1學期)' ELSE '下學期(第2學期)' END AS DATA_NAME
FROM SSYS_COMBOBOX_LIST WHERE DATA_TYPE = 'SEMESTER' AND DATA_ID NOT IN('0')", "", "DATA_ID", "DATA_NAME");
                Take.Bind();
                model.CheckBoxList_SEMESTER_Model = Take.FecthListItem().ToList();
            }

            public void SCHOOL(ChartQueryViewModels model)
            {
                Take = new BaseBag(@"SELECT UNIVERSITY_NAME, UNIVERSITY_ID FROM SYS_B_UNIVERSITY WHERE ACTIVE='Y'", "", "UNIVERSITY_ID", "UNIVERSITY_NAME");
                Take.Bind();
                model.CheckBoxList_School_Model = Take.FecthListItem().ToList();

                #region 建立篩選學校體系清單
                BaseBag PubRegSchool = new BaseBag(@"SELECT 
            U.UNIVERSITY_ID,
            U.UNIVERSITY_NAME
            FROM 
            SYS_B_UNIVERSITY U
            WHERE
            U.UNIVERSITY_KIND = 'PUBLIC'
            AND 
            U.UNIVERSITY_TYPE = 'REG'", "", "UNIVERSITY_ID", "UNIVERSITY_NAME");
                PubRegSchool.Bind();
                model.Check_PubReg_School = PubRegSchool.FecthListItem().ToList();

                BaseBag PriRegSchool = new BaseBag(@"SELECT 
            U.UNIVERSITY_ID,
            U.UNIVERSITY_NAME
            FROM 
            SYS_B_UNIVERSITY U
            WHERE
            U.UNIVERSITY_KIND = 'PRIVATE'
            AND 
            U.UNIVERSITY_TYPE = 'REG'", "", "UNIVERSITY_ID", "UNIVERSITY_NAME");
                PriRegSchool.Bind();
                model.Check_PriReg_School = PriRegSchool.FecthListItem().ToList();

                BaseBag PubTechSchool = new BaseBag(@"SELECT 
            U.UNIVERSITY_ID,
            U.UNIVERSITY_NAME
            FROM 
            SYS_B_UNIVERSITY U
            WHERE
            U.UNIVERSITY_KIND = 'PUBLIC'
            AND 
            U.UNIVERSITY_TYPE = 'TECH'", "", "UNIVERSITY_ID", "UNIVERSITY_NAME");
                PubTechSchool.Bind();
                model.Check_PubTech_School = PubTechSchool.FecthListItem().ToList();

                BaseBag PriTechSchool = new BaseBag(@"SELECT 
            U.UNIVERSITY_ID,
            U.UNIVERSITY_NAME
            FROM 
            SYS_B_UNIVERSITY U
            WHERE
            U.UNIVERSITY_KIND = 'PRIVATE'
            AND 
            U.UNIVERSITY_TYPE = 'TECH'", "", "UNIVERSITY_ID", "UNIVERSITY_NAME");
                PriTechSchool.Bind();
                model.Check_PriTech_School = PriTechSchool.FecthListItem().ToList();

                BaseBag RelSchool = new BaseBag(@"SELECT 
            U.UNIVERSITY_ID,
            U.UNIVERSITY_NAME
            FROM 
            SYS_B_UNIVERSITY U
            WHERE
            U.UNIVERSITY_TYPE = 'Rel'", "", "UNIVERSITY_ID", "UNIVERSITY_NAME");
                RelSchool.Bind();
                model.Check_Rel_School = RelSchool.FecthListItem().ToList();

                BaseBag AirSchool = new BaseBag(@"SELECT 
            U.UNIVERSITY_ID,
            U.UNIVERSITY_NAME
            FROM 
            SYS_B_UNIVERSITY U
            WHERE
            U.UNIVERSITY_TYPE = 'Air'", "", "UNIVERSITY_ID", "UNIVERSITY_NAME");
                AirSchool.Bind();
                model.Check_Air_School = AirSchool.FecthListItem().ToList();

                BaseBag MilSchool = new BaseBag(@"SELECT 
            U.UNIVERSITY_ID,
            U.UNIVERSITY_NAME
            FROM 
            SYS_B_UNIVERSITY U
            WHERE
            U.UNIVERSITY_TYPE = 'Mil'", "", "UNIVERSITY_ID", "UNIVERSITY_NAME");
                MilSchool.Bind();
                model.Check_Mil_School = MilSchool.FecthListItem().ToList();
                #endregion
            }
        }

        public static void CreateChartCheckBox_UsingReflection(ChartQueryViewModels model, string dbTable, List<string> ShowCheckBoxElement)
        {
            GetChartCheckBox GetCheckBoxClass = new GetChartCheckBox();

            Type GetCheckBoxTypeObj = GetCheckBoxClass.GetType();
            object classInstance = Activator.CreateInstance(GetCheckBoxTypeObj, null);

            foreach (string element in ShowCheckBoxElement)
            {
                MethodInfo myMethodInfo = GetCheckBoxTypeObj.GetMethod(element);

                object[] mParam;
                if (element == "YEAR")
                {
                    mParam = new object[] { model, dbTable };
                }
                else
                {
                    mParam = new object[] { model };
                }
                myMethodInfo.Invoke(classInstance, mParam);
            }
        }        
        #endregion
    }
}





