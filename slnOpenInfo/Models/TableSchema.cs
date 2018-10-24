using Microsoft.AspNet.Identity;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Web;

namespace OpenData.Models
{
    #region ==== 基本檔 ====

    //基本檔父類別
    public abstract class BaseTable
    {

        [StringLength(1, MinimumLength = 1)]
        [Display(Name = "資料狀態")]
        [RegularExpression(@"(\S)+", ErrorMessage = "White space is not allowed")]
        [ScaffoldColumn(false)]
        public string ACTIVE { get; set; }

        [StringLength(19, MinimumLength = 19)]
        [Display(Name = "最後修改日期")]
        [ScaffoldColumn(false)]
        public string TRX_DATE { get; set; }

        [StringLength(12, MinimumLength = 12)]
        [Display(Name = "最後修改人員")]
        [RegularExpression(@"(\S)+", ErrorMessage = "White space is not allowed")]
        [ScaffoldColumn(false)]
        public string TRX_USER_KEY { get; set; }

        [Display(Name = "最後修改人員次數")]
        [RegularExpression(@"(\S)+", ErrorMessage = "White space is not allowed")]
        [ScaffoldColumn(false)]
        public int TRX_USER_SERIAL_KEY { get; set; }
    }

    //[設立別]    
    public class Tbl_B_University_Kind : BaseTable
    {
        //ClassName一定要跟 DB Table名稱一致    

        [Key]
        public int Code { get; set; }

        public string University_Kind { get; set; }

        public int University_Kind_ID { get; set; }
    }

    //[學校類別]      
    public class Tbl_B_University_Type : BaseTable
    {
        [Key]
        public int Code { get; set; }

        public string University_Type { get; set; }

        public int University_Type_ID { get; set; }
    }

    //[等級和學制] (ClassName一定要跟 DB Table名稱一致  )
    public class Tbl_B_Grade_System
    {
        //繼承的父類別沒有key
        //子類別至少要有一個key並且

        [Key]
        public int CODE { get; set; }

        public int Grade_ID { get; set; }
        public string Grade_Name { get; set; }
        public int System_ID { get; set; }
        public string System_Name { get; set; }
    }

    //[新版-學校名稱]
    public class Tbl_B_University_Name
    {
        //[Display(Name = "設立別代碼")]
        //public int University_Kind_ID { get; set; }

        //[Display(Name = "學校類別代碼")]
        //public int University_Type_ID { get; set; }

        //[Display(Name = "更改校名記號")]
        //public string Chg_Sign { get; set; }

        [Key]
        [Display(Name = "代碼")]
        public int Code { get; set; }

        [Display(Name = "學年度")]
        public int Year { get; set; }

        //公立,私立
        [Display(Name = "設立別")]
        public string University_Kind { get; set; }

        //一般,技專
        [Display(Name = "學校類別")]
        public string University_Type { get; set; }

        [Display(Name = "學校代碼")]
        public string University_ID { get; set; }

        //台,清,交
        [Display(Name = "學校名稱")]
        public string University_Name { get; set; }

        [Display(Name = "新設立別名稱")]
        public string New_Uni_Kind_Name { get; set; }

        [Display(Name = "新設立別代碼")]
        public string New_Uni_Kind_ID { get; set; }

        [Display(Name = "新學校類別名稱")]
        public string New_Uni_Type_Name { get; set; }

        [Display(Name = "新學校類別代碼")]
        public string New_Uni_Type_ID { get; set; }

        [Display(Name = "新學校名稱")]
        public string New_Uni_Name { get; set; }

        [Display(Name = "新學校名稱代碼")]
        public string New_Uni_ID { get; set; }

        [Display(Name = "更改校名記號")]
        public string Chg_Sign { get; set; }

        [Display(Name = "舊設立別名稱")]
        public string Old_Uni_Kind_Name { get; set; }

        [Display(Name = "舊設立別代碼")]
        public int Old_Uni_Kind_ID { get; set; }

        [Display(Name = "舊學校類別名稱")]
        public string Old_Uni_Type_Name { get; set; }

        [Display(Name = "舊學校類別代碼")]
        public int Old_Uni_Type_ID { get; set; }

        [Display(Name = "舊學校名稱")]
        public string Old_Uni_Name { get; set; }

        [Display(Name = "舊學校名稱代碼")]
        public string Old_Uni_ID { get; set; }
    }

    //[系所]
    public class SYS_B_DEPARTMENT
    {
        [Key]
        public int CODE { get; set; }

        public string University_ID { get; set; }

        public string University_Name { get; set; }

        public string Department_ID { get; set; }

        public string Department_Name { get; set; }
    }

    //[註冊率類別]
    public class Tbl_B_Reg_Type
    {
        [Key]
        public int CODE { get; set; }

        public string Reg_Type { get; set; }

        public int Reg_Type_ID { get; set; }
    }

    //[學制]
    public class Tbl_B_SysName_Name_For_Stu17
    {
        [Key]
        public int CODE { get; set; }

        //public string Reg_Type { get; set; }

        public string University_Type { get; set; }

        public string Static_DNS { get; set; }

        public string Static_Level { get; set; }

        public string System_Name { get; set; }

        public string Static_DNS_2 { get; set; }

        public string System_Name_2 { get; set; }

        public int SEQ { get; set; }
    }

    //[領域,學門,學類]
    //public class SYS_DEP_CODE : BaseTable
    //{
    //    //繼承的父類別沒有key
    //    //子類別至少要有一個key並且

    //    [Key]
    //    public int CODE { get; set; }

    //    public int DEP_CODE_SERIAL_KEY { get; set; }
    //    public string Area_ID { get; set; }
    //    public string Area_NAME { get; set; }
    //    public string DISCIPLINE_ID { get; set; }
    //    public string DISCIPLINE_NAME { get; set; }
    //    public string CLASS_ID { get; set; }
    //    public string CLASS_NAME { get; set; }
    //    public string COMMENT { get; set; }
    //    public string KIND { get; set; }
    //}

    //public class SYS_B_UNIVERSITY : BaseTable
    //{
    //    [Key]
    //    public string UNIVERSITY_KEY { get; set; }

    //    public int UNIVERSITY_SERIAL_KEY { get; set; }

    //    public string CUSTOMIEZ_UNIVERSITY_ID { get; set; }
    //    public string University_ID { get; set; }
    //    public string University_Name { get; set; }
    //    public string SHORT_NAME { get; set; }
    //    public string English_Name { get; set; }
    //    public string University_Type { get; set; }
    //    public string UNIVERSITY_SORT { get; set; }
    //    public string University_Kind { get; set; }
    //    public string WEB_ADDRESS { get; set; }
    //    public string COMMENT { get; set; }
    //    public int Year { get; set; }
    //}

    //等級、學制
    //public class tbl_Grade_System_Basis : BaseTable
    //{
    //    //繼承的父類別沒有key
    //    //子類別至少要有一個key並且

    //    [Key]
    //    public int CODE { get; set; }

    //    public int Grade_ID { get; set; }
    //    public string Grade_Name { get; set; }
    //    public int System_ID { get; set; }
    //    public string System_Name { get; set; }        
    //}

    ////[舊版-學校名稱]
    //public class UNIVERSITY_LIST : BASE_FORM
    //{
    //    //學校名稱基本檔,直接使用父類別(BASE_FORM)欄別
    //}

    #endregion

    #region ==== 教學面、學務面、財務面 ===

    public class BASE_FORM
    {
        //Base_From
        //以下欄位,在DB也要有相同欄位(字母不分大小寫), 每一個欄位名稱都要
        //Code是key,不可以是Null Value
        //其他欄位為可以Null

        //Code定義為Key, DB的Code值就不能NULL

        [Key]
        [Display(Name = "代碼")]
        public int Code { get; set; }

        [Display(Name = "學年度")]
        public int Year { get; set; }

        //公立,私立
        [Display(Name = "設立別")]
        public string University_Kind { get; set; }

        //一般,技專
        [Display(Name = "學校類別")]
        public string University_Type { get; set; }

        [Display(Name = "學校代碼")]
        public string University_ID { get; set; }

        //台,清,交
        [Display(Name = "學校名稱")]
        public string University_Name { get; set; }
    }

    public class BASE_FORM_2
    {
        //Base_From
        //以下欄位,在DB也要有相同欄位(字母不分大小寫)
        //Code是key,不可以是Null Value
        //其他欄位為可以Null

        //Code定義為Key, DB的Code值就不能NULL

        [Key]
        [Display(Name = "代碼")]
        public int Code { get; set; }

    }

    //public class Tbl_B_University_List_2 : BASE_FORM
    //{
    //    [Display(Name = "設立別代碼")]
    //    public int Uni_Kind_ID { get; set; }

    //    [Display(Name = "學校類別代碼")]
    //    public int Uni_Type_ID { get; set; }

    //    [Display(Name = "新學校代碼")]
    //    public string New_Uni_ID { get; set; }

    //    [Display(Name = "新學校名稱")]
    //    public string New_Uni_Name { get; set; }

    //    [Display(Name = "更改校名記號")]
    //    public string Chg_Sign { get; set; }
    //}



    #region 教學面

    // 正式學籍學生人數
    public class Tbl_Student_01 : BASE_FORM
    {
        //系所代碼
        [Display(Name = "學系代碼")]
        public string Department_ID { get; set; }

        //系所名稱
        [Display(Name = "系所名稱")]
        public string Department_Name { get; set; }

        [Display(Name = "日夜別")]
        public string Static_DNS { get; set; }

        [Display(Name = "等級別")]
        public string Static_Level { get; set; }

        [Display(Name = "學制")]
        public string System_Name { get; set; }

        [Display(Name = "男")]
        public int Male { get; set; }

        [Display(Name = "女")]
        public int Female { get; set; }

        [Display(Name = "小計")]
        public int Total_Count { get; set; }

        [Display(Name = "排序")]
        public int SEQ { get; set; }


    }

    // 正式學籍學生人數
    public class Tbl_Student_01_View : BASE_FORM
    {
        //系所代碼
        [Display(Name = "學系代碼")]
        public string Department_ID { get; set; }

        //系所名稱
        [Display(Name = "系所名稱")]
        public string Department_Name { get; set; }


    }

    //2.畢業生人數
    public class Tbl_Student_02 : BASE_FORM
    {
        [Display(Name = "學系代碼")]
        public string Department_ID { get; set; }

        [Display(Name = "系所名稱")]
        public string Department_Name { get; set; }

        [Display(Name = "日夜別")]
        public string Static_DNS { get; set; }

        [Display(Name = "等級別")]
        public string Static_Level { get; set; }

        [Display(Name = "學制")]
        public string System_Name { get; set; }

        [Display(Name = "男")]
        public int Male { get; set; }

        [Display(Name = "女")]
        public int Female { get; set; }

        [Display(Name = "小計")]
        public int Total_Count { get; set; }

        [Display(Name = "排序")]
        public int SEQ { get; set; }
    }

    //3.延修生
    public class Tbl_Student_03 : BASE_FORM
    {
        [Display(Name = "學系代碼")]
        public string Department_ID { get; set; }

        [Display(Name = "系所名稱")]
        public string Department_Name { get; set; }

        [Display(Name = "日夜別")]
        public string Static_DNS { get; set; }

        [Display(Name = "等級別")]
        public string Static_Level { get; set; }

        [Display(Name = "學制")]
        public string System_Name { get; set; }

        [Display(Name = "男")]
        public int Male { get; set; }

        [Display(Name = "女")]
        public int Female { get; set; }

        [Display(Name = "小計")]
        public int Total_Count { get; set; }

        [Display(Name = "排序")]
        public int SEQ { get; set; }
    }

    //4.外國生人數  
    public class Tbl_Student_04 : BASE_FORM
    {
        [Display(Name = "學系代碼")]
        public string Department_ID { get; set; }

        [Display(Name = "系所名稱")]
        public string Department_Name { get; set; }

        [Display(Name = "日夜別")]
        public string Static_DNS { get; set; }

        [Display(Name = "等級別")]
        public string Static_Level { get; set; }

        [Display(Name = "學制")]
        public string System_Name { get; set; }

        [Display(Name = "男")]
        public int Male { get; set; }

        [Display(Name = "女")]
        public int Female { get; set; }

        [Display(Name = "小計")]
        public int Total_Count { get; set; }

        [Display(Name = "排序")]
        public int SEQ { get; set; }
    }

    public class Tbl_Student_05 : BASE_FORM
    {
        [Display(Name = "學系代碼")]
        public string Department_ID { get; set; }

        [Display(Name = "系所名稱")]
        public string Department_Name { get; set; }

        [Display(Name = "等級別")]
        public string Static_Level { get; set; }

        [Display(Name = "學制")]
        public string System_Name { get; set; }

        [Display(Name = "男")]
        public int Overseas_Male { get; set; }

        [Display(Name = "女")]
        public int Overseas_Female { get; set; }

        [Display(Name = "小計")]
        public int Overseas_Total_Count { get; set; }

        [Display(Name = "男")]
        public int HK_Male { get; set; }

        [Display(Name = "女")]
        public int HK_Female { get; set; }

        [Display(Name = "小計")]
        public int HK_Total_Count { get; set; }

        [Display(Name = "排序")]
        public int SEQ { get; set; }

    }

    public class Tbl_Student_06 : BASE_FORM
    {
        [Display(Name = "學系代碼")]
        public string Department_ID { get; set; }

        [Display(Name = "系所名稱")]
        public string Department_Name { get; set; }

        [Display(Name = "等級別")]
        public string Static_Level { get; set; }

        [Display(Name = "學制")]
        public string System_Name { get; set; }

        [Display(Name = "男")]
        public int China_Male { get; set; }

        [Display(Name = "女")]
        public int China_Female { get; set; }

        [Display(Name = "小計")]
        public int China_Total_Count { get; set; }

        [Display(Name = "排序")]
        public int SEQ { get; set; }
    }

    public class Tbl_Student_07 : BASE_FORM
    {
        [Display(Name = "學期")]
        public int Semester { get; set; }

        [Display(Name = "學系代碼")]
        public string Department_ID { get; set; }

        [Display(Name = "系所名稱")]
        public string Department_Name { get; set; }

        [Display(Name = "學制")]
        public string System_Name { get; set; }

        [Display(Name = "對方學校(機構)國別(地區)")]
        public string Area { get; set; }

        [Display(Name = "中文名稱")]
        public string Chinese_Name { get; set; }

        [Display(Name = "英文名稱")]
        public string English_Name { get; set; }

        //[Display(Name = "出國進修、交流期間")]
        //public string TYPE { get; set; }

        [Display(Name = "本國學生出國進修、交流人數男")]
        public int Native_Male { get; set; }

        [Display(Name = "本國學生出國進修、交流人數女")]
        public int Native_Female { get; set; }

        [Display(Name = "小計")]
        public int Total_Count { get; set; }

        [Display(Name = "排序")]
        public int SEQ { get; set; }


    }

    public class Tbl_Student_08 : BASE_FORM
    {
        [Display(Name = "學期")]
        public int Semester { get; set; }

        [Display(Name = "學系代碼")]
        public string Department_ID { get; set; }

        [Display(Name = "系所名稱")]
        public string Department_Name { get; set; }

        [Display(Name = "學制")]
        public string System_Name { get; set; }

        [Display(Name = "校際選課人次")]
        public int Count { get; set; }

        [Display(Name = "排序")]
        public int SEQ { get; set; }

    }

    public class Tbl_Student_09 : BASE_FORM
    {
        [Display(Name = "學期")]
        public int Semester { get; set; }

        [Display(Name = "學系代碼")]
        public string Department_ID { get; set; }

        [Display(Name = "系所名稱")]
        public string Department_Name { get; set; }

        [Display(Name = "學制")]
        public string System_Name { get; set; }

        [Display(Name = "輔系人次")]
        public int Count { get; set; }

        [Display(Name = "排序")]
        public int SEQ { get; set; }
    }

    public class Tbl_Student_10 : BASE_FORM
    {
        [Display(Name = "學期")]
        public int Semester { get; set; }

        [Display(Name = "學系代碼")]
        public string Department_ID { get; set; }

        [Display(Name = "系所名稱")]
        public string Department_Name { get; set; }

        [Display(Name = "學制")]
        public string System_Name { get; set; }

        [Display(Name = "雙主修人次")]
        public int Count { get; set; }

        [Display(Name = "排序")]
        public int SEQ { get; set; }
    }

    public class Tbl_Student_11 : BASE_FORM
    {
        [Display(Name = "合作國別（地區）代碼")]
        public string Area_ID { get; set; }

        [Display(Name = "合作國別（地區）")]
        public string Area { get; set; }

        [Display(Name = "建立跨國學位合作(雙聯學制)學校數")]
        public int Count { get; set; }

        [Display(Name = "排序")]
        public int SEQ { get; set; }
    }

    public class Tbl_Student_12 : BASE_FORM
    {
        [Display(Name = "總類")]
        public int Type_A { get; set; }

        [Display(Name = "哲學類")]
        public int Type_B { get; set; }

        [Display(Name = "宗教類")]
        public int Type_C { get; set; }

        [Display(Name = "科學類")]
        public int Type_D { get; set; }

        [Display(Name = "應用科學類")]
        public int Type_E { get; set; }

        [Display(Name = "社會科學類")]
        public int Type_F { get; set; }

        [Display(Name = "史地類(含世界史地類)")]
        public int Type_G { get; set; }

        [Display(Name = "語言文學類")]
        public int Type_H { get; set; }

        [Display(Name = "藝術類")]
        public int Type_I { get; set; }

        [Display(Name = "外文圖書")]
        public int Type_J { get; set; }

        [Display(Name = "期刊合訂本(未以圖書編目)(冊)")]
        public int Type_K { get; set; }

        [Display(Name = "線上資料庫(種)")]
        public int Type_L { get; set; }

        [Display(Name = "光碟及其他類型資料庫(種)")]
        public int Type_M { get; set; }

        [Display(Name = "電子期刊(種)")]
        public int Type_N { get; set; }

        [Display(Name = "電子書(種)")]
        public int Type_O { get; set; }

        [Display(Name = "視聽資料(件)")]
        public int Type_P { get; set; }

        [Display(Name = "報紙(種)")]
        public int Type_Q { get; set; }

        [Display(Name = "中日文(種)")]
        public int Type_R { get; set; }

        [Display(Name = "西文(種)")]
        public int Type_S { get; set; }

        [Display(Name = "圖書閱覽座位數")]
        public int Type_T { get; set; }

        [Display(Name = "借書(含視聽資料及其他館藏)人次")]
        public int Type_U { get; set; }

        [Display(Name = "圖書(含視聽資料及其他館藏)借閱冊數")]
        public int Type_V { get; set; }

        [Display(Name = "線上及光碟資料庫(含電子書及電子期刊)檢索人次")]
        public int Type_W { get; set; }
    }

    public class Tbl_Student_13 : BASE_FORM
    {
        [Display(Name = "縣市別")]
        public string County { get; set; }

        [Display(Name = "校舍總樓地板面積")]
        public int Area_A { get; set; }

        [Display(Name = "校地面積總計")]
        public int Area_B { get; set; }

        [Display(Name = "校舍基地")]
        public int Area_C { get; set; }

        [Display(Name = "露天運動場地")]
        public int Area_D { get; set; }

        [Display(Name = "其他校地")]
        public int Area_E { get; set; }

        [Display(Name = "小計")]
        public int Area_F { get; set; }

        [Display(Name = "無法使用校地")]
        public int Area_G { get; set; }
    }

    public class Tbl_Student_14 : BASE_FORM
    {
        [Display(Name = "日間學制學生數")]
        public int Student_Day_Count { get; set; }

        [Display(Name = "日間專任教師(含助教)")]
        public int Teacher_Day_Count { get; set; }

        [Display(Name = "生師比(日間學制學生數/日間學制專任教師(含助教)")]
        public decimal Percent { get; set; }
    }

    public class Tbl_Student_15_1 : BASE_FORM
    {
        [Display(Name = "學系代碼")]
        public string Department_ID { get; set; }

        [Display(Name = "系所名稱")]
        public string Department_Name { get; set; }

        [Display(Name = "教授男")]
        public int Professor_Male { get; set; }

        [Display(Name = "教授女")]
        public int Professor_Female { get; set; }

        [Display(Name = "副教授男")]
        public int AE_Professor_Male { get; set; }

        [Display(Name = "副教授女")]
        public int AE_Professor_Female { get; set; }

        [Display(Name = "助理教授男")]
        public int AT_Professor_Male { get; set; }

        [Display(Name = "助理教授女")]
        public int AT_Professor_Female { get; set; }

        [Display(Name = "講師男")]
        public int Instructor_Male { get; set; }

        [Display(Name = "講師女")]
        public int Instructor_Female { get; set; }

        [Display(Name = "其他教師男")]
        public int Other_Male { get; set; }

        [Display(Name = "其他教師女")]
        public int Other_Female { get; set; }

        [Display(Name = "教師總數男")]
        public int Total_Male { get; set; }

        [Display(Name = "教師總數女")]
        public int Total_Female { get; set; }

        [Display(Name = "教師總數")]
        public int Total { get; set; }

        [Display(Name = "專任助理教授以上男")]
        public int Above_AT_Male { get; set; }

        [Display(Name = "專任助理教授以上女")]
        public int Above_AT_Female { get; set; }

        [Display(Name = "專任助理教授以上總數")]
        public int Above_AT_SubTotal { get; set; }

    }

    public class Tbl_Student_15_2 : BASE_FORM
    {
        [Display(Name = "專任教師人數")]
        public string Teacher_Num { get; set; }

        [Display(Name = "專任教師數增減比率")]
        public string Change_Rate { get; set; }

    }

    public class Tbl_Student_16 : BASE_FORM
    {
        [Display(Name = "學系代碼")]
        public string Department_ID { get; set; }

        [Display(Name = "系所名稱")]
        public string Department_Name { get; set; }

        [Display(Name = "教授男")]
        public int Professor_Male { get; set; }

        [Display(Name = "教授女")]
        public int Professor_Female { get; set; }

        [Display(Name = "副教授男")]
        public int AE_Professor_Male { get; set; }

        [Display(Name = "副教授女")]
        public int AE_Professor_Female { get; set; }

        [Display(Name = "助理教授男")]
        public int AT_Professor_Male { get; set; }

        [Display(Name = "助理教授女")]
        public int AT_Professor_Female { get; set; }

        [Display(Name = "講師男")]
        public int Instructor_Male { get; set; }

        [Display(Name = "講師女")]
        public int Instructor_Female { get; set; }

        [Display(Name = "其他教師男")]
        public int Other_Male { get; set; }

        [Display(Name = "其他教師女")]
        public int Other_Female { get; set; }

        [Display(Name = "教師總數男")]
        public int Total_Male { get; set; }

        [Display(Name = "教師總數女")]
        public int Total_Female { get; set; }

        [Display(Name = "教師總數")]
        public int Total { get; set; }
    }

    public class Tbl_Student_17 : BASE_FORM
    {
        [Display(Name = "學系代碼")]
        public string Department_ID { get; set; }

        [Display(Name = "系所名稱")]
        public string Department_Name { get; set; }

        [Display(Name = "學制")]
        public string System_Name { get; set; }

        [Display(Name = "註冊率")]
        public decimal Percent { get; set; }

        [Display(Name = "排序")]
        public int SEQ { get; set; }
    }

    public class Tbl_Student_17_1 : BASE_FORM
    {
        //[Display(Name = "註冊率類別")]
        //public string Reg_Type { get; set; }

        [Display(Name = "系所代碼")]
        public string Department_ID { get; set; }

        [Display(Name = "系所名稱")]
        public string Department_Name { get; set; }

        [Display(Name = "日夜別")]
        public string Static_DNS { get; set; }

        [Display(Name = "日夜別2")]
        public string Static_DNS_2 { get; set; }

        [Display(Name = "等級別")]
        public string Static_Level { get; set; }

        [Display(Name = "學制")]
        public string System_Name { get; set; }

        [Display(Name = "學制2")]
        public string System_Name_2 { get; set; }

        [Display(Name = "核定總量招生名額")]
        public string Total_Reg_Num { get; set; }

        [Display(Name = "新生保留入學資格人數")]
        public string Reserve_Reg_Num { get; set; }

        [Display(Name = "實際註冊人數")]
        public string Actual_Reg_Num { get; set; }

        [Display(Name = "公布註冊率")]
        public string Publication { get; set; }

        [Display(Name = "系所招生特色說明")]
        public string School_Explain { get; set; }

        [Display(Name = "各校註冊率說明資訊網")]
        public string School_WebSite { get; set; }

        [Display(Name = "備註代碼")]
        public string Remark_Code { get; set; }

        [Display(Name = "備註代碼說明")]
        public string Remark_Code_Explain { get; set; }

        [Display(Name = "註冊率")]
        public decimal Reg_Percent { get; set; }

        [Display(Name = "排序")]
        public int SEQ { get; set; }
    }

    public class Tbl_Student_17_2 : BASE_FORM
    {
        //[Display(Name = "註冊率類別")]
        //public string Reg_Type { get; set; }

        //[Display(Name = "系所代碼")]
        //public string Department_ID { get; set; }

        //[Display(Name = "系所名稱")]
        //public string Department_Name { get; set; }

        [Display(Name = "日夜別")]
        public string Static_DNS { get; set; }

        [Display(Name = "日夜別")]
        public string Static_DNS_2 { get; set; }

        [Display(Name = "等級別")]
        public string Static_Level { get; set; }

        [Display(Name = "學制")]
        public string System_Name { get; set; }

        [Display(Name = "學制")]
        public string System_Name_2 { get; set; }

        //[Display(Name = "核定總量招生名額")]
        //public string Total_Reg_Num { get; set; }

        //[Display(Name = "新生保留入學資格人數")]
        //public string Reserve_Reg_Num { get; set; }

        //[Display(Name = "實際註冊人數")]
        //public string Actual_Reg_Num { get; set; }

        //[Display(Name = "公布註冊率")]
        //public string Publication { get; set; }

        [Display(Name = "系所招生特色說明")]
        public string School_Explain { get; set; }

        //[Display(Name = "各校註冊率說明資訊網")]
        //public string School_WebSite { get; set; }

        //[Display(Name = "備註代碼")]
        //public string Remark_Code { get; set; }

        //[Display(Name = "備註代碼說明")]
        //public string Remark_Code_Explain { get; set; }

        [Display(Name = "註冊率")]
        public decimal Reg_Percent { get; set; }

        [Display(Name = "排序")]
        public int SEQ { get; set; }
    }


    //Student19_1
    public class Tbl_Student_19_1 : BASE_FORM
    {
        //以下欄位,在DB也要有相同欄位名稱(字母不分大小寫)
        //相同的欄位型態(string = nvarchar, int = int)
        //欄位值,string為可以Null, int可以是0

        //[Key]
        //[Display(Name = "代碼")]
        //public int Code { get; set; }     

        //[Display(Name = "學年度")]
        //public int Year { get; set; }

        [Display(Name = "薪資年")]
        public int Salary_Year { get; set; }

        [Display(Name = "等級")]
        public string Grade { get; set; }

        [Display(Name = "學制")]
        public string System_Name { get; set; }

        [Display(Name = "學門代碼")]
        public string Discipline_ID { get; set; }

        [Display(Name = "學門名稱")]
        public string Discipline_Name { get; set; }

        [Display(Name = "學類代碼")]
        public string Edu_Type_ID { get; set; }

        [Display(Name = "學類名稱")]
        public string Edu_Type_Name { get; set; }

        [Display(Name = "有薪資所得人數")]
        public int Income_Num { get; set; }

        [Display(Name = "平均月薪")]
        public int Avg_Salary { get; set; }

        [Display(Name = "投入職場比率")]
        public Decimal Job_Rate { get; set; }

        //[Display(Name = "畢業生人數")]
        //public string Graduate_Num { get; set; }

        //[Display(Name = "不計入人口")]
        //public string No_Job_Num { get; set; }

        //[Display(Name = "可工作人數")]
        //public string Avail_Job_Num { get; set; }



        //[Display(Name = "占可工作人口比率")]
        //public string Income_Rate { get; set; }



        //下一步設定:Models\DataDb.cs
    }

    //Student19_2  
    public class Tbl_Student_19_2 : BASE_FORM
    {
        //以下欄位,在DB也要有相同欄位名稱(字母不分大小寫)
        //相同的欄位型態(string = nvarchar, int = int)
        //欄位值,string為可以Null, int可以是0

        //[Key]
        //[Display(Name = "代碼")]
        //public int Code { get; set; }

        //[Display(Name = "學年度")]
        //public int Year { get; set; }

        [Display(Name = "薪資年")]
        public int Salary_Year { get; set; }

        //公立,私立
        //[Display(Name = "設立別")]
        //public string University_Kind { get; set; }

        ////一般,技專
        //[Display(Name = "學校類別")]
        //public string University_Type { get; set; }

        //[Display(Name = "學校代碼")]
        //public string University_ID { get; set; }

        ////台,清,交
        //[Display(Name = "學校名稱")]
        //public string University_Name { get; set; }

        [Display(Name = "等級")]
        public string Grade { get; set; }

        [Display(Name = "學制")]
        public string System_Name { get; set; }

        [Display(Name = "有薪資所得人數")]
        public int Income_Num { get; set; }

        [Display(Name = "投入職場比率")]
        public Decimal Job_Rate { get; set; }

        [Display(Name = "等級ID")]
        public int Grade_ID { get; set; }

        [Display(Name = "學制ID")]
        public int System_ID { get; set; }

        //[Display(Name = "畢業生人數")]
        //public string Graduate_Num { get; set; }

        //[Display(Name = "不計入人口")]
        //public string No_Job_Num { get; set; }

        //[Display(Name = "可工作人數")]
        //public string Avail_Job_Num { get; set; }

        //[Display(Name = "有薪資所得人數")]
        //public string Income_Num { get; set; }

        //[Display(Name = "占可工作人口比率")]
        //public string Income_Rate { get; set; }

        //[Display(Name = "平均月薪")]
        //public string Avg_Salary { get; set; }


        //下一步設定:Models\DataDb.cs
    }


    //public class SYS_RPT_Student1_VIEW
    //{
    //    [Display(Name = "學年度")]
    //    public int Year { get; set; }

    //    [Display(Name = "設立別")]
    //    public string University_Kind { get; set; }

    //    [Display(Name = "學校類別")]
    //    public string University_Type { get; set; }

    //    [Display(Name = "學校名稱")]
    //    public string University_Name { get; set; }

    //    [Display(Name = "系所名稱")]
    //    public string Department_Name { get; set; }

    //    [Display(Name = "學制")]
    //    public string System_Name { get; set; }

    //    [Display(Name = "男")]
    //    public int Male { get; set; }

    //    [Display(Name = "女")]
    //    public int Female { get; set; }

    //    [Display(Name = "小計")]
    //    public int Total_Count { get; set; }

    //    [Display(Name = "排序")]
    //    public int SEQ { get; set; }
    //}

    #endregion

    #region 學務面

    public class Tbl_School_01 : BASE_FORM
    {
        [Display(Name = "縣市別")]
        public string County { get; set; }
        [Display(Name = "宿舍類別")]
        public string KIND { get; set; }
        [Display(Name = "自有宿舍床位數(床)男")]
        public int Bunk_Male { get; set; }
        [Display(Name = "自有宿舍床位數(床)女")]
        public int Bunk_Female { get; set; }
        [Display(Name = "小計")]
        public int Bunk_Total { get; set; }
        [Display(Name = "租賃合約4年以上宿舍床位數(床)男")]
        public int Rent_Male { get; set; }
        [Display(Name = "租賃合約4年以上宿舍床位數(床)女")]
        public int Rent_Female { get; set; }
        [Display(Name = "小計")]
        public int Rent_Total { get; set; }

    }

    public class Tbl_School_02 : BASE_FORM
    {
        [Display(Name = "醫學系")]
        public string Med_Dept { get; set; }

        [Display(Name = "牙醫學系")]
        public string Den { get; set; }

        [Display(Name = "醫學院")]
        public string Med { get; set; }

        [Display(Name = "工學院")]
        public string Eng { get; set; }

        [Display(Name = "理農學院")]
        public string Sci_Agri { get; set; }

        [Display(Name = "商學院")]
        public string Biz { get; set; }

        [Display(Name = "文法學院")]
        public string Art_Law { get; set; }

        [Display(Name = "其他")]
        public string BD_Other { get; set; }

        [Display(Name = "工業類")]
        public string Eng_Class { get; set; }

        [Display(Name = "商管類")]
        public string Biz_Class { get; set; }

        [Display(Name = "醫護類")]
        public string Med_Class { get; set; }

        [Display(Name = "其他")]
        public string AD_Other { get; set; }

    }

    public class Tbl_School_03 : BASE_FORM
    {
        [Display(Name = "總計")]
        public int Total { get; set; }
        [Display(Name = "男")]
        public int Male { get; set; }
        [Display(Name = "女")]
        public int Female { get; set; }

    }

    public class Tbl_School_04 : BASE_FORM
    {
        [Display(Name = "學期")]
        public int Semester { get; set; }

        [Display(Name = "低收入戶學生")]
        public int Low_Income_Student { get; set; }

        [Display(Name = "中低收入戶學生")]
        public int Medium_Income_Student { get; set; }

        [Display(Name = "身心障礙學生及身心障礙人士子女")]
        public int Disability_Student { get; set; }

        [Display(Name = "特殊境遇家庭之子女")]
        public int Special_Student { get; set; }

        [Display(Name = "原住民學生")]
        public int Aboriginal_Student { get; set; }

        [Display(Name = "小計")]
        public int Total { get; set; }
    }

    public class Tbl_School_05 : BASE_FORM
    {
        [Display(Name = "學期")]
        public int Semester { get; set; }
        [Display(Name = "日夜別")]
        public string Static_DNS { get; set; }
        [Display(Name = "等級別")]
        public string Static_Level { get; set; }
        [Display(Name = "學制")]
        public string System_Name { get; set; }
        [Display(Name = "學生總人數")]
        public int Student_Total { get; set; }
        [Display(Name = "學期內新增辦理休學人數男")]
        public int REST_NEW_Male { get; set; }
        [Display(Name = "學期內新增辦理休學人數女")]
        public int REST_NEW_Female { get; set; }
        [Display(Name = "學期內新增辦理休學人數總計")]
        public int REST_NEW_Total { get; set; }
        [Display(Name = "新增辦理休學比率")]
        public decimal NEW_PERCENT { get; set; }
        [Display(Name = "至學期底總休學人數男")]
        public int REST_END_Male { get; set; }
        [Display(Name = "至學期底總休學人數女")]
        public int REST_END_Female { get; set; }
        [Display(Name = "至學期底總休學人數總計")]
        public int REST_END_Total { get; set; }
        [Display(Name = "至學期底總休學率")]
        public decimal END_PERCENT { get; set; }
        [Display(Name = "排序")]
        public int SEQ { get; set; }
    }

    public class Tbl_School_06 : BASE_FORM
    {
        [Display(Name = "學期")]
        public int Semester { get; set; }
        [Display(Name = "日夜別")]
        public string Static_DNS { get; set; }
        [Display(Name = "等級別")]
        public string Static_Level { get; set; }
        [Display(Name = "學制")]
        public string System_Name { get; set; }
        [Display(Name = "學生總人數")]
        public int Student_Total { get; set; }
        [Display(Name = "學生學期內退學人數男")]
        public int LEAVE_Male { get; set; }
        [Display(Name = "學生學期內退學人數女")]
        public int LEAVE_Female { get; set; }
        [Display(Name = "學生學期內退學人數總計")]
        public int LEAVE_Total { get; set; }
        [Display(Name = "退學率")]
        public decimal Percent { get; set; }
        [Display(Name = "排序")]
        public int SEQ { get; set; }
    }

    #endregion

    #region 財務面

    public class Tbl_Finance_02_1 : BASE_FORM
    {
        [Display(Name = "學雜費收入占總收入比率(註1)")]
        public string Tuition_PCT { get; set; }

        [Display(Name = "負債占資產比率(扣除代管資產及應付代管資產)")]
        public string Liabilities_PCT { get; set; }

        [Display(Name = "速動比率(註2)")]
        public string Quick_Ratio_PCT { get; set; }

        [Display(Name = "營運活動淨現金流量占流動負債比率")]
        public string Cash_Flow_PCT { get; set; }
    }

    //(舊格式,會計處說不使用)
    //public class Tbl_Finance_02_2 : BASE_FORM
    //{
    //    [Display(Name = "學雜費收入占總收入比率")]
    //    public string A { get; set; }

    //    [Display(Name = "負債占資產比率")]
    //    public string B { get; set; }

    //    [Display(Name = "流動資產占流動負債比率")]
    //    public string C { get; set; }

    //    [Display(Name = "營運活動淨現金占流動負債比率")]
    //    public string D { get; set; }

    //    [Display(Name = "私校舉債指數")]
    //    public string E { get; set; }
    //}

    public class Tbl_Finance_02_2_1 : BASE_FORM
    {
        public string Acc_Profit_Loss_Color { get; set; }
        public string Acc_Profit_Loss { get; set; }
        public string Cur_Profit_Loss_Color { get; set; }
        public string Cur_Profit_Loss { get; set; }
        public string Tuitions_Income_Color { get; set; }
        public string Tuitions_Income { get; set; }
        public string Cash_Cur_Rate_Color { get; set; }
        public string Cash_Cur_Rate { get; set; }
        public string Quick_Rate_Color { get; set; }
        public string Quick_Rate { get; set; }
        public string Debt_Chg_Rate_Color { get; set; }
        public string Debt_Chg_Rate { get; set; }
        public string Debt_Index { get; set; }
    }

    public class Tbl_Finance_02_2_2 : BASE_FORM
    {
        public string Tuition { get; set; }
        public string Tuition_PCT { get; set; }
        public string Promotion { get; set; }
        public string Promotion_PCT { get; set; }
        public string Subsidy { get; set; }
        public string Subsidy_PCT { get; set; }
        public string Donee { get; set; }
        public string Donee_PCT { get; set; }
        public string Interest { get; set; }
        public string Interest_PCT { get; set; }
        public string Invest { get; set; }
        public string Invest_PCT { get; set; }
        public string Other { get; set; }
        public string Other_PCT { get; set; }
        public string Total { get; set; }
        public string Total_PCT { get; set; }
    }

    public class Tbl_Finance_02_2_3 : BASE_FORM
    {
        public string HRfee { get; set; }
        public string HRfee_PCT { get; set; }
        public string Business { get; set; }
        public string Business_PCT { get; set; }
        public string Depreciation { get; set; }
        public string Depreciation_PCT { get; set; }
        public string Scholarship { get; set; }
        public string Scholarship_PCT { get; set; }
        public string Subsidy { get; set; }
        public string Subsidy_PCT { get; set; }
        public string Maintenance { get; set; }
        public string Maintenance_PCT { get; set; }
        public string Interest { get; set; }
        public string Interest_PCT { get; set; }
        public string Invest { get; set; }
        public string Invest_PCT { get; set; }
        public string Other { get; set; }
        public string Other_PCT { get; set; }
        public string Total { get; set; }
        public string Total_PCT { get; set; }

    }

    public class Tbl_Finance_02_2_4 : BASE_FORM
    {
        public string Equipment { get; set; }
        public string Books { get; set; }
        public string Invisible { get; set; }
        public string Lands { get; set; }
        public string Building { get; set; }
        public string Other { get; set; }
        public string Total { get; set; }
    }

    //Class Name 必須是 Table Name
    public class Tbl_Finance_04_1_1 : BASE_FORM
    {
        [Display(Name = "受查範圍")]
        public string Audit_Range_Year { get; set; }

        [Display(Name = "未發現重大異常")]
        public string No_Abnormal { get; set; }

        [Display(Name = "建議改進事項")]
        public string Improve_Item { get; set; }

        [Display(Name = "更正事項")]
        public string Correct_Item { get; set; }

        [Display(Name = "收回事項")]
        public string Receive_Item { get; set; }

        [Display(Name = "查明事項")]
        public string Inquery_Item { get; set; }

        [Display(Name = "其他事項")]
        public string Other_Item { get; set; }

        [Display(Name = "備註")]
        public string Remark { get; set; }
    }

    //Class Name 必須是 Table Name
    public class Tbl_Finance_04_1_2 : BASE_FORM
    {
        [Display(Name = "受查範圍")]
        public string Audit_Range_Year { get; set; }

        [Display(Name = "未發現重大異常")]
        public string No_Abnormal { get; set; }

        [Display(Name = "建議改進事項")]
        public string Improve_Item { get; set; }

        [Display(Name = "更正事項")]
        public string Correct_Item { get; set; }

        [Display(Name = "收回事項")]
        public string Receive_Item { get; set; }

        [Display(Name = "查明事項")]
        public string Inquery_Item { get; set; }

        [Display(Name = "其他事項")]
        public string Other_Item { get; set; }

        //每年度,會追蹤二次
        [Display(Name = "第一次追蹤狀況")]
        public string Trace_Status_1 { get; set; }

        [Display(Name = "第二次追蹤狀況")]
        public string Trace_Status_2 { get; set; }

        [Display(Name = "備註")]
        public string Remark { get; set; }
    }

    //Class Name 必須是 Table Name
    public class Tbl_Finance_04_2_1 : BASE_FORM
    {
        [Display(Name = "受查範圍")]
        public string Audit_Range_Year { get; set; }

        [Display(Name = "未發現重大異常")]
        public string No_Abnormal { get; set; }

        [Display(Name = "建議改進事項")]
        public string Improve_Item { get; set; }

        [Display(Name = "更正事項")]
        public string Correct_Item { get; set; }

        [Display(Name = "收回事項")]
        public string Receive_Item { get; set; }

        [Display(Name = "其他事項")]
        public string Other_Item { get; set; }

        [Display(Name = "須持續追蹤改善")]
        public string Trace_Improve { get; set; }

        [Display(Name = "備註")]
        public string Remark { get; set; }
    }

    //Class Name 必須是 Table Name
    public class Tbl_Finance_04_2_2 : BASE_FORM
    {
        [Display(Name = "受查範圍")]
        public string Audit_Range_Year { get; set; }

        [Display(Name = "未發現重大異常")]
        public string No_Abnormal { get; set; }

        //================================================
        //103年,舊格式
        [Display(Name = "建議改進事項")]
        public string Improve_Item { get; set; }

        [Display(Name = "更正事項")]
        public string Correct_Item { get; set; }

        [Display(Name = "收回事項")]
        public string Receive_Item { get; set; }

        [Display(Name = "其他事項")]
        public string Other_Item { get; set; }

        //================================================
        //104年,把Improve_Item, Correct_Item, Receive_Item, Other_Item合併
        //使用Trace_Improve_Item
        [Display(Name = "須持續追蹤改善(交易循環；建議改進事項、更正事項、收回事項、其他事項；件)")]
        public string Trace_Improve_Item { get; set; }

        //================================================
        //每年度,會追蹤二次
        [Display(Name = "第一次追蹤狀況")]
        public string Trace_Status_1 { get; set; }

        [Display(Name = "第二次追蹤狀況")]
        public string Trace_Status_2 { get; set; }

        [Display(Name = "第三次追蹤狀況")]
        public string Trace_Status_3 { get; set; }

        [Display(Name = "第四次追蹤狀況")]
        public string Trace_Status_4 { get; set; }

        [Display(Name = "第五次追蹤狀況")]
        public string Trace_Status_5 { get; set; }

        [Display(Name = "第六次追蹤狀況")]
        public string Trace_Status_6 { get; set; }

        [Display(Name = "備註")]
        public string Remark { get; set; }
    }

    #endregion

    #endregion

    #region === 公告 =====

    //公告
    public class SYS_NOTICE_BOARD : BaseTable
    {
        [Key]
        [Display(Name = "識別碼")]
        public string NOTICE_KEY { get; set; }

        [Display(Name = "修改次數")]
        public int NOTICE_SERIAL_KEY { get; set; }

        [Display(Name = "公告標題")]
        public string NOTICE_TITLE { get; set; }

        [Display(Name = "主旨")]
        public string CONTENT_TITLE { get; set; }

        [Display(Name = "內容")]
        public string NOTICE_CONTENT { get; set; }

        [Display(Name = "敬祝詞")]
        public string REGARDS { get; set; }

        [Display(Name = "單位")]
        public string UNIT { get; set; }

        [Display(Name = "公告分類")]
        public string NOTICE_GROUP { get; set; }

        [Display(Name = "檔案名稱")]
        public string FILE_NAME { get; set; }

    }

    #endregion

    #region === 系統檔 =====

    //領域、學門、學類
    public class SYS_DEP_CODE : BaseTable
    {
        [Key]
        [Display(Name = "識別碼")]
        public string DEP_CODE_KEY { get; set; }

        [Display(Name = "修改次數")]
        public int DEP_CODE_SERIAL_KEY { get; set; }

        [Display(Name = "領域編號")]
        public string AREA_ID { get; set; }

        [Display(Name = "領域名稱")]
        public string AREA_NAME { get; set; }

        [Display(Name = "學門編號")]
        public string DISCIPLINE_ID { get; set; }

        [Display(Name = "學門名稱")]
        public string DISCIPLINE_NAME { get; set; }

        [Display(Name = "學類編號")]
        public string CLASS_ID { get; set; }

        [Display(Name = "學類名稱")]
        public string CLASS_NAME { get; set; }

        //[Display(Name = "檔案名稱")]
        //public string FILE_NAME { get; set; }
    }

    //學校清單
    public class SBRD_UNIVERSITY_MTL : BaseTable
    {
        [Key]
        [Display(Name = "識別碼")]
        public string UNIVERSITY_KEY { get; set; }
                
        [Display(Name = "公私立")]
        public string BUILD_TYPE { get; set; }

        [Display(Name = "體系")]
        public string UNIVERSITY_TYPE { get; set; }

        [Display(Name = "學校統計處代碼")]
        public string STAT_UNIVERSITY_ID { get; set; }

        [Display(Name = "學校中文名稱")]
        public string UNIVERSITY_CHT_NAME { get; set; }

        [Display(Name = "學校英文名稱")]
        public string UNIVERSITY_ENG_NAME { get; set; }
    }

    //學制    
    public class SYS_QUERY_EDU_SYSTEM : BaseTable
    {
        [Key]
        [Display(Name = "識別碼")]
        public string EDU_SYSTEM_KEY { get; set; }

        //[Display(Name = "學制編號")]
        //public string AREA_ID { get; set; }
        [Display(Name = "學制名稱")]
        public string QUERY_EDU_SYSTEM_NAME { get; set; }

        [Display(Name = "學位名稱")]
        public string LEVEL { get; set; }

        [Display(Name = "排序編號")]
        public int SORING_CODE { get; set; }        
    }

    //領域(前端使用)    
    public class QUERY_DEP_Area_View
    {
        //[Display(Name = "學制編號")]
        //public string AREA_ID { get; set; }
        [Display(Name = "領域名稱")]
        public string AREA_ID { get; set; }

        [Display(Name = "領域名稱")]
        public string AREA_NAME { get; set; }
        /// <summary>
        /// 說明
        /// </summary>
        [Display(Name = "說明")]
        public string COMMENT { get; set; }        
    }
    //學門(前端使用)    
    public class QUERY_DEP_Dis_View
    {
        //[Display(Name = "學制編號")]
        //public string AREA_ID { get; set; }
        [Display(Name = "學門名稱")]
        public string DIS_ID { get; set; }

        [Display(Name = "學門名稱")]
        public string DIS_NAME { get; set; }

        /// <summary>
        /// 說明
        /// </summary>
        [Display(Name = "說明")]
        public string COMMENT { get; set; }
    }
    //地區查詢目錄
    public class SSYS_COMBOBOX_LIST : BaseTable
    {
        [Key]
        [Display(Name = "識別碼")]
        public string COMBOBOX_KEY { get; set; }

        [Display(Name = "資料類別")]
        public string DATA_TYPE { get; set; }
        
        [Display(Name = "資料編號")]
        public string DATA_ID { get; set; }

        [Display(Name = "資料名稱")]
        public string DATA_NAME { get; set; }

        [Display(Name = "資料排序編號")]
        public int SORTING_CODE { get; set; }        
    }

    #endregion

    #region ==new 學生類==

    //學3-2.境外學位生數-以「校、系」統計
    public class New_Tbl_Student_03_1 : BASE_FORM
    {
        //系所代碼
        [Display(Name = "學系代碼")]
        public string Department_ID { get; set; }

        //系所名稱
        [Display(Name = "系所名稱")]
        public string Department_Name { get; set; }

        [Display(Name = "學制")]
        public string System_Name { get; set; }

        [Display(Name = "男")]
        public int Male { get; set; }

        [Display(Name = "女")]
        public int Female { get; set; }

        [Display(Name = "小計")]
        public int Total_Count { get; set; }

        [Display(Name = "日間學制境外學位生數之比例")]
        public double Proportion { get; set; }
        //public string Proportion { get; set; }
    }

    //學3-2.外國學生數及其在學比例
    public class New_Tbl_Student_03_2 : BASE_FORM
    {
        //系所代碼
        [Display(Name = "學系代碼")]
        public string Department_ID { get; set; }

        //系所名稱
        [Display(Name = "系所名稱")]
        public string Department_Name { get; set; }

        [Display(Name = "學制")]
        public string System_Name { get; set; }

        [Display(Name = "男")]
        public int Male { get; set; }

        [Display(Name = "女")]
        public int Female { get; set; }

        [Display(Name = "小計")]
        public int Total_Count { get; set; }

        [Display(Name = "日間學制境外學位生數之比例")]
        public double Proportion { get; set; }
        //public string Proportion { get; set; }
    }

    //學3-3.僑生、港澳生數及其在學比例
    public class New_Tbl_Student_03_3 : BASE_FORM
    {
        [Display(Name = "學系代碼")]
        public string Department_ID { get; set; }

        [Display(Name = "系所名稱")]
        public string Department_Name { get; set; }

        //[Display(Name = "等級別")]
        //public string Static_Level { get; set; }

        [Display(Name = "學制")]
        public string System_Name { get; set; }

        [Display(Name = "男")]
        public int Overseas_Male { get; set; }

        [Display(Name = "女")]
        public int Overseas_Female { get; set; }

        [Display(Name = "小計")]
        public int Overseas_Total_Count { get; set; }

        [Display(Name = "男")]
        public int HK_Male { get; set; }

        [Display(Name = "女")]
        public int HK_Female { get; set; }

        [Display(Name = "小計")]
        public int HK_Total_Count { get; set; }

        [Display(Name = "排序")]
        public int SEQ { get; set; }

        [Display(Name = "日間學制僑生及港澳生之比例")]
        public double Proportion { get; set; }

    }

    //學3-4.大陸學位生數及其在學比例
    public class New_Tbl_Student_03_4 : BASE_FORM
    {
        [Display(Name = "學系代碼")]
        public string Department_ID { get; set; }

        [Display(Name = "系所名稱")]
        public string Department_Name { get; set; }

        [Display(Name = "等級別")]
        public string Static_Level { get; set; }

        [Display(Name = "學制")]
        public string System_Name { get; set; }

        [Display(Name = "男")]
        public int China_Male { get; set; }

        [Display(Name = "女")]
        public int China_Female { get; set; }

        [Display(Name = "小計")]
        public int China_Total_Count { get; set; }

        [Display(Name = "排序")]
        public int SEQ { get; set; }

        [Display(Name = "大陸學位生數及其在學比例")]
        public double Proportion { get; set; }
    }

    //學4.日間學士班以下申請延長修業年限之延修生數-以「校、系」統計(每年10月)
    public class New_Tbl_Student_04 : BASE_FORM
    {
        [Display(Name = "學期")]
        public int Semester { get; set; }

        [Display(Name = "學系代碼")]
        public string Department_ID { get; set; }

        [Display(Name = "系所名稱")]
        public string Department_Name { get; set; }

        [Display(Name = "學制")]
        public string System_Name { get; set; }

        [Display(Name = "姓別")] //new
        public string Gender { get; set; }

        [Display(Name = "因畢業學分未修滿因素")] //new
        public int Factor1 { get; set; }

        [Display(Name = "因未通過畢業門檻(條件)因素")] //new
        public int Factor2 { get; set; }

        [Display(Name = "因修讀雙主修因素")] //new
        public int Factor3 { get; set; }

        [Display(Name = "因修讀輔系因素")] //new
        public int Factor4 { get; set; }

        [Display(Name = "因修讀跨校學位因素")] //new
        public int Factor5 { get; set; }

        [Display(Name = "因出國學習因素")] //new
        public int Factor6 { get; set; }

        [Display(Name = "其他因素(請敘明)")] //new
        public int Factor7 { get; set; }

        [Display(Name = "小計")] //new
        public int Factor_count { get; set; }

        [Display(Name = "排序")]
        public int SEQ { get; set; }

    }

    //學5.本國學生出國進修交流數-以「校、系」統計(每年3月、10月)
    public class New_Tbl_Student_05 : BASE_FORM
    {
        [Display(Name = "學期")]
        public int Semester { get; set; }

        [Display(Name = "學系代碼")]
        public string Department_ID { get; set; }

        [Display(Name = "系所名稱")]
        public string Department_Name { get; set; }

        [Display(Name = "學制")]
        public string System_Name { get; set; }

        [Display(Name = "出國進修交流期間")]
        public string Study_Exchange { get; set; }

        [Display(Name = "國家別")]
        public string Area { get; set; }

        [Display(Name = "中文名稱")]
        public string Chinese_Name { get; set; }

        [Display(Name = "英文名稱")]
        public string English_Name { get; set; }

        [Display(Name = "本國學生出國進修交流人數小計")]
        public int Total_Count { get; set; }

        [Display(Name = "男")]
        public int Male { get; set; }

        [Display(Name = "女")]
        public int Female { get; set; }      

    }

    public class New_Tbl_Student_05_View : BASE_FORM
    {
        [Display(Name = "學期")]
        public int Semester { get; set; }

        [Display(Name = "學系代碼")]
        public string Department_ID { get; set; }

        [Display(Name = "系所名稱")]
        public string Department_Name { get; set; }

        [Display(Name = "學制")]
        public string System_Name { get; set; }

        [Display(Name = "出國進修交流期間")]
        public int Study_Exchange { get; set; }

        [Display(Name = "國家別")]
        public int Area { get; set; }

        [Display(Name = "中文名稱")]
        public int Country_Name { get; set; }

        [Display(Name = "英文名稱")]
        public int Country_E_Name { get; set; }

        [Display(Name = "本國學生出國進修交流人數小計")]
        public string Total_Count { get; set; }

        [Display(Name = "男")]
        public int Male { get; set; }

        [Display(Name = "女")]
        public int Female { get; set; }

    }

    public class New_Tbl_Student_06 : BASE_FORM
    {
        [Display(Name = "學期")]
        public int Semester { get; set; }

        [Display(Name = "學系代碼")]
        public string Department_ID { get; set; }

        [Display(Name = "系所名稱")]
        public string Department_Name { get; set; }

        [Display(Name = "學制")]
        public string System_Name { get; set; }               

        [Display(Name = "國家別")]
        public string Area { get; set; }

        [Display(Name = "中文名稱")]
        public string Chinese_Name { get; set; }

        [Display(Name = "英文名稱")]
        public string English_Name { get; set; }

        [Display(Name = "本國學生出國進修交流人數小計")]
        public int Total_Count { get; set; }

        [Display(Name = "男")]
        public int Male { get; set; }

        [Display(Name = "女")]
        public int Female { get; set; }

        [Display(Name = "本國學生出國進修交流人數比例小計")]
        public double Proportion_Total_Count { get; set; }

        [Display(Name = "交流人數比例男")]
        public double Proportion_Male { get; set; }

        [Display(Name = "交流人數比例女")]
        public double Proportion_Female { get; set; }


    }



    //學8.修讀輔系人次-以「校、系」統計
    public class New_Tbl_Student_08 : BASE_FORM
    {
        [Display(Name = "學期")]
        public int Semester { get; set; }

        [Display(Name = "學系代碼")]
        public string Department_ID { get; set; }

        [Display(Name = "系所名稱")]
        public string Department_Name { get; set; }

        [Display(Name = "學制")]
        public string System_Name { get; set; }

        [Display(Name = "輔系人次小計")]
        public int Total_Count { get; set; }

        [Display(Name = "輔系人次男")] //new
        public int Male { get; set; }

        [Display(Name = "輔系人次女")] //new
        public int Female { get; set; }

        //[Display(Name = "排序")]
        //public int SEQ { get; set; }

    }

    //學9.修讀雙主修人次-以「校、系」統計
    public class New_Tbl_Student_09 : BASE_FORM
    {
        [Display(Name = "學期")]
        public int Semester { get; set; }

        [Display(Name = "學系代碼")]
        public string Department_ID { get; set; }

        [Display(Name = "系所名稱")]
        public string Department_Name { get; set; }

        [Display(Name = "學制")]
        public string System_Name { get; set; }

        [Display(Name = "修讀雙主修人次小計")]
        public int Total_Count { get; set; }

        [Display(Name = "修讀雙主修人次男")] //new
        public int Male { get; set; }

        [Display(Name = "修讀雙主修人次女")] //new
        public int Female { get; set; }

        //[Display(Name = "排序")]
        //public int SEQ { get; set; }

    }

    //學10.雙聯合作案件數-以「校、系」統計
    public class New_Tbl_Student_10 : BASE_FORM
    {
        [Display(Name = "學期")]
        public int Semester { get; set; }

        [Display(Name = "學系代碼")]
        public string Department_ID { get; set; }

        [Display(Name = "系所名稱")]
        public string Department_Name { get; set; }

        [Display(Name = "學制")]
        public string System_Name { get; set; }
               
        [Display(Name = "合作學校國別(地區)")]
        public string Country { get; set; }
              
        [Display(Name = "雙聯合作案件數")]
        public int Count { get; set; }
               
    }

    //學10.雙聯合作案件數-以「校、系」統計
    public class New_Tbl_Student_11 : BASE_FORM
    {
        [Display(Name = "學期")]
        public int Semester { get; set; }

        [Display(Name = "學系代碼")]
        public string Department_ID { get; set; }

        [Display(Name = "系所名稱")]
        public string Department_Name { get; set; }

        [Display(Name = "學制")]
        public string System_Name { get; set; }

        [Display(Name = "合作學校國別")]
        public string Area { get; set; }

        [Display(Name = "授予學位別")]
        public string Degree_Name { get; set; }
        
        [Display(Name = "本國學生小計")]
        public int L_SubTotal { get; set; }

        [Display(Name = "男")]
        public int L_Male { get; set; }

        [Display(Name = "女")]
        public int L_Female { get; set; }

        [Display(Name = "外國學生小計")]
        public int F_SubTotal { get; set; }

        [Display(Name = "男")]
        public int F_Male { get; set; }

        [Display(Name = "女")]
        public int F_Female { get; set; }

        [Display(Name = "日間學制學生小計")]
        public int SubTotal { get; set; }
        
        [Display(Name = "男")]
        public int Male { get; set; }
        
        [Display(Name = "女")]
        public int Female { get; set; }

        [Display(Name = "修讀雙聯學制之學生人數比例")]
        public double Proportion { get; set; }

    }

    #endregion

    #region ==教職類==

    //教1-1.專任教師數-以「校、系」統計(每年10月)a
    public class New_Tbl_Teacher_01_1 : BASE_FORM
    {
        [Display(Name = "學系代碼")]
        public string Department_ID { get; set; }

        [Display(Name = "系所名稱")]
        public string Department_Name { get; set; }

        [Display(Name = "教授男")]
        public int Professor_Male { get; set; }

        [Display(Name = "教授女")]
        public int Professor_Female { get; set; }

        [Display(Name = "副教授男")]
        public int AE_Professor_Male { get; set; }

        [Display(Name = "副教授女")]
        public int AE_Professor_Female { get; set; }

        [Display(Name = "助理教授男")]
        public int AT_Professor_Male { get; set; }

        [Display(Name = "助理教授女")]
        public int AT_Professor_Female { get; set; }

        [Display(Name = "講師男")]
        public int Instructor_Male { get; set; }

        [Display(Name = "講師女")]
        public int Instructor_Female { get; set; }

        [Display(Name = "其他教師男")]
        public int Other_Male { get; set; }

        [Display(Name = "其他教師女")]
        public int Other_Female { get; set; }

        [Display(Name = "教師總數男")]
        public int Total_Male { get; set; }

        [Display(Name = "教師總數女")]
        public int Total_Female { get; set; }

        [Display(Name = "教師總數")]
        public int Total { get; set; }

        [Display(Name = "專任助理教授以上男")]
        public int Above_AT_Male { get; set; }

        [Display(Name = "專任助理教授以上女")]
        public int Above_AT_Female { get; set; }

        [Display(Name = "專任助理教授以上總數")]
        public int Above_AT_SubTotal { get; set; }

        [Display(Name = "專任講師以上男")]
        public int Above_Instructor_Male { get; set; }

        [Display(Name = "專任講師以上女")]
        public int Above_Instructor_Female { get; set; }

        [Display(Name = "專任講師以上總數")]
        public int Above_Instructor_SubTotal { get; set; }


    }

    public class New_Tbl_Teacher_01_1_View : BASE_FORM
    {
        [Display(Name = "學系代碼")]
        public string Department_ID { get; set; }

        [Display(Name = "系所名稱")]
        public string Department_Name { get; set; }

        [Display(Name = "教授男")]
        public int Professor_Male { get; set; }

        [Display(Name = "教授女")]
        public int Professor_Female { get; set; }

        [Display(Name = "副教授男")]
        public int AE_Professor_Male { get; set; }

        [Display(Name = "副教授女")]
        public int AE_Professor_Female { get; set; }

        [Display(Name = "助理教授男")]
        public int AT_Professor_Male { get; set; }

        [Display(Name = "助理教授女")]
        public int AT_Professor_Female { get; set; }

        [Display(Name = "講師男")]
        public int Instructor_Male { get; set; }

        [Display(Name = "講師女")]
        public int Instructor_Female { get; set; }

        [Display(Name = "其他教師男")]
        public int Other_Male { get; set; }

        [Display(Name = "其他教師女")]
        public int Other_Female { get; set; }

        [Display(Name = "教師總數男")]
        public int Total_Male { get; set; }

        [Display(Name = "教師總數女")]
        public int Total_Female { get; set; }

        [Display(Name = "教師總數")]
        public String Total { get; set; }

        [Display(Name = "專任助理教授以上男")]
        public int Above_AT_Male { get; set; }

        [Display(Name = "專任助理教授以上女")]
        public int Above_AT_Female { get; set; }

        [Display(Name = "專任助理教授以上總數")]
        public int Above_AT_SubTotal { get; set; }

        [Display(Name = "專任講師以上男")]
        public int Above_Instructor_Male { get; set; }

        [Display(Name = "專任講師以上女")]
        public int Above_Instructor_Female { get; set; }

        [Display(Name = "專任講師以上總數")]
        public int Above_Instructor_SubTotal { get; set; }


    }

    //教1-2.專任教師數-以「校、系」統計(每年10月)
    public class New_Tbl_Teacher_01_2 : BASE_FORM
    {
        //[Display(Name = "學系代碼")]
        //public string Department_ID { get; set; }

        //[Display(Name = "系所名稱")]
        //public string Department_Name { get; set; }

        [Display(Name = "教授男")]
        public int Professor_Male { get; set; }

        [Display(Name = "教授女")]
        public int Professor_Female { get; set; }

        [Display(Name = "副教授男")]
        public int AE_Professor_Male { get; set; }

        [Display(Name = "副教授女")]
        public int AE_Professor_Female { get; set; }

        [Display(Name = "助理教授男")]
        public int AT_Professor_Male { get; set; }

        [Display(Name = "助理教授女")]
        public int AT_Professor_Female { get; set; }

        [Display(Name = "講師男")]
        public int Instructor_Male { get; set; }

        [Display(Name = "講師女")]
        public int Instructor_Female { get; set; }

        [Display(Name = "其他教師男")]
        public int Other_Male { get; set; }

        [Display(Name = "其他教師女")]
        public int Other_Female { get; set; }

        [Display(Name = "教師總數男")]
        public int Total_Male { get; set; }

        [Display(Name = "教師總數女")]
        public int Total_Female { get; set; }

        [Display(Name = "教師總數")]
        public int Total { get; set; }

        [Display(Name = "專任助理教授以上男")]
        public int Above_AT_Male { get; set; }

        [Display(Name = "專任助理教授以上女")]
        public int Above_AT_Female { get; set; }

        [Display(Name = "專任助理教授以上總數")]
        public int Above_AT_SubTotal { get; set; }

        [Display(Name = "專任講師以上男")]
        public int Above_Instructor_Male { get; set; }

        [Display(Name = "專任講師以上女")]
        public int Above_Instructor_Female { get; set; }

        [Display(Name = "專任講師以上總數")]
        public int Above_Instructor_SubTotal { get; set; }

    }


    //教2-1.兼任教師數-以「校、系」統計(每年10月)
    public class New_Tbl_Teacher_02_1 : BASE_FORM
    {
        [Display(Name = "學系代碼")]
        public string Department_ID { get; set; }

        [Display(Name = "系所名稱")]
        public string Department_Name { get; set; }

        [Display(Name = "教授男")]
        public int Professor_Male { get; set; }

        [Display(Name = "教授女")]
        public int Professor_Female { get; set; }

        [Display(Name = "副教授男")]
        public int AE_Professor_Male { get; set; }

        [Display(Name = "副教授女")]
        public int AE_Professor_Female { get; set; }

        [Display(Name = "助理教授男")]
        public int AT_Professor_Male { get; set; }

        [Display(Name = "助理教授女")]
        public int AT_Professor_Female { get; set; }

        [Display(Name = "講師男")]
        public int Instructor_Male { get; set; }

        [Display(Name = "講師女")]
        public int Instructor_Female { get; set; }

        [Display(Name = "其他教師男")]
        public int Other_Male { get; set; }

        [Display(Name = "其他教師女")]
        public int Other_Female { get; set; }

        [Display(Name = "教師總數男")]
        public int Total_Male { get; set; }

        [Display(Name = "教師總數女")]
        public int Total_Female { get; set; }

        [Display(Name = "教師總數")]
        public int Total { get; set; }

        [Display(Name = "專任助理教授以上男")]
        public int Above_AT_Male { get; set; }

        [Display(Name = "專任助理教授以上女")]
        public int Above_AT_Female { get; set; }

        [Display(Name = "專任助理教授以上總數")]
        public int Above_AT_SubTotal { get; set; }

        [Display(Name = "專任講師以上男")]
        public int Above_Instructor_Male { get; set; }

        [Display(Name = "專任講師以上女")]
        public int Above_Instructor_Female { get; set; }

        [Display(Name = "專任講師以上總數")]
        public int Above_Instructor_SubTotal { get; set; }

    }
    
    //教2-2.兼任教師數-以「校」統計(每年10月)
    public class New_Tbl_Teacher_02_2 : BASE_FORM
    {
        //[Display(Name = "學系代碼")]
        //public string Department_ID { get; set; }

        //[Display(Name = "系所名稱")] //傳空值
        //public string Department_Name { get; set; }

        [Display(Name = "教授男")]
        public int Professor_Male { get; set; }

        [Display(Name = "教授女")]
        public int Professor_Female { get; set; }

        [Display(Name = "副教授男")]
        public int AE_Professor_Male { get; set; }

        [Display(Name = "副教授女")]
        public int AE_Professor_Female { get; set; }

        [Display(Name = "助理教授男")]
        public int AT_Professor_Male { get; set; }

        [Display(Name = "助理教授女")]
        public int AT_Professor_Female { get; set; }

        [Display(Name = "講師男")]
        public int Instructor_Male { get; set; }

        [Display(Name = "講師女")]
        public int Instructor_Female { get; set; }

        [Display(Name = "其他教師男")]
        public int Other_Male { get; set; }

        [Display(Name = "其他教師女")]
        public int Other_Female { get; set; }

        [Display(Name = "教師總數男")]
        public int Total_Male { get; set; }

        [Display(Name = "教師總數女")]
        public int Total_Female { get; set; }

        [Display(Name = "教師總數")]
        public int Total { get; set; }

        [Display(Name = "兼任助理教授以上男")]
        public int Above_AT_Male { get; set; }

        [Display(Name = "兼任助理教授以上女")]
        public int Above_AT_Female { get; set; }

        [Display(Name = "兼任助理教授以上總數")]
        public int Above_AT_SubTotal { get; set; }

        [Display(Name = "兼任講師以上男")]
        public int Above_Instructor_Male { get; set; }

        [Display(Name = "兼任講師以上女")]
        public int Above_Instructor_Female { get; set; }

        [Display(Name = "兼任講師以上總數")]
        public int Above_Instructor_SubTotal { get; set; }

    }

    //教4-1.專任教師每週授課時數-以「校、系」統計(每年10月)
    public class New_Tbl_Teacher_04_1: BASE_FORM
    {
        [Display(Name = "學系代碼")]
        public string Department_ID { get; set; }

        [Display(Name = "系所名稱")] 
        public string Department_Name { get; set; }

        [Display(Name = "教授時數")]
        public double Prof_Hour { get; set; }

        [Display(Name = "教授人數")]
        public int Prof_Num { get; set; }

        [Display(Name = "教授平均")]
        public double Prof_Avg { get; set; }

        [Display(Name = "副教授時數")]
        public double AE_Prof_Hour { get; set; }

        [Display(Name = "副教授人數")]
        public int AE_Prof_Num { get; set; }

        [Display(Name = "副教授平均")]
        public double AE_Prof_Avg { get; set; }

        [Display(Name = "助理教授時數")]
        public double AT_Prof_Hour { get; set; }

        [Display(Name = "助理教授人數")]
        public int AT_Prof_Num { get; set; }

        [Display(Name = "助理教授平均")]
        public double AT_Prof_Avg { get; set; }

        [Display(Name = "講師時數")]
        public double Instr_Hour { get; set; }

        [Display(Name = "講師人數")]
        public int Instr_Num { get; set; }

        [Display(Name = "講師平均")]
        public double Instr_Avg { get; set; }

        [Display(Name = "其他教師時數")]
        public double Other_Hour { get; set; }

        [Display(Name = "其他教師人數")]
        public int Other_Num { get; set; }

        [Display(Name = "其他教師平均")]
        public double Other_Avg { get; set; }
       

    }

    //教4-2.專任教師每週授課時數-以「校」統計(每年10月)
    public class New_Tbl_Teacher_04_2 : BASE_FORM
    {
        //[Display(Name = "學系代碼")]
        //public string Department_ID { get; set; }

        //[Display(Name = "系所名稱")]
        //public string Department_Name { get; set; }

        [Display(Name = "教授時數")]
        public double Prof_Hour { get; set; }

        [Display(Name = "教授人數")]
        public int Prof_Num { get; set; }

        [Display(Name = "教授平均")]
        public double Prof_Avg { get; set; }

        [Display(Name = "副教授時數")]
        public double AE_Prof_Hour { get; set; }

        [Display(Name = "副教授人數")]
        public int AE_Prof_Num { get; set; }

        [Display(Name = "副教授平均")]
        public double AE_Prof_Avg { get; set; }

        [Display(Name = "助理教授時數")]
        public double AT_Prof_Hour { get; set; }

        [Display(Name = "助理教授人數")]
        public int AT_Prof_Num { get; set; }

        [Display(Name = "助理教授平均")]
        public double AT_Prof_Avg { get; set; }

        [Display(Name = "講師時數")]
        public double Instr_Hour { get; set; }

        [Display(Name = "講師人數")]
        public int Instr_Num { get; set; }

        [Display(Name = "講師平均")]
        public double Instr_Avg { get; set; }

        [Display(Name = "其他教師時數")]
        public double Other_Hour { get; set; }

        [Display(Name = "其他教師人數")]
        public int Other_Num { get; set; }

        [Display(Name = "其他教師平均")]
        public double Other_Avg { get; set; }


    }

    #endregion

    #region ==校務類==

    //校10.獲弱勢學生助學計畫補助之受惠學生人數及其比例-以「校」統計
    public class New_Tbl_School_09 : BASE_FORM
    {
        [Display(Name = "縣市別")]
        public int City { get; set; }

        [Display(Name = "一年級學生申請學校宿舍人數(A)")]
        public int Grade_Count { get; set; }

        [Display(Name = "小計(B)")]
        public int Total_Count { get; set; }

        [Display(Name = "男")]
        public int Male { get; set; }

        [Display(Name = "女")]
        public int Female { get; set; }

        [Display(Name = "小計(C)")]
        public int Rent_Total_Count { get; set; }

        [Display(Name = "男")]
        public int Rent_Male { get; set; }

        [Display(Name = "女")]
        public int Rent_Female { get; set; }

        //(B+C)/A
        [Display(Name = "學校提供一年級學生住宿之比例")]
        public double Proportion { get; set; }

    }


    //校10.獲弱勢學生助學計畫補助之受惠學生人數及其比例-以「校」統計
    public class New_Tbl_School_10 : BASE_FORM
    {  
        [Display(Name = "男")]
        public int Male { get; set; }

        [Display(Name = "女")]
        public int Female { get; set; }

        [Display(Name = "小計")]
        public int Total_Count { get; set; }

        [Display(Name = "男")]
        public int Week_Male { get; set; }

        [Display(Name = "女")]
        public int Week_Female { get; set; }

        [Display(Name = "小計")]
        public int Week_Total_Count { get; set; }

        [Display(Name = "比例")]
        public double Proportion { get; set; }
        
    }

    //校11.學校以「自籌經費」提供學生之助學金額-以「校」統計
    public class New_Tbl_School_11 : BASE_FORM
    {
        [Display(Name = "生活助學金")]
        public decimal Stipend_01 { get; set; }

        [Display(Name = "緊急紓困助學金")]
        public decimal Stipend_02 { get; set; }

        [Display(Name = "住宿優惠")]
        public decimal Stipend_03 { get; set; }

        [Display(Name = "工讀助學金")]
        public decimal Stipend_04 { get; set; }

        [Display(Name = "研究生獎助學金")]
        public decimal Stipend_05 { get; set; }

    }

    #endregion

    #region ==研究類==
    public class New_Tbl_Survey_01 : BASE_FORM
    {
        [Display(Name = "專任教師數")]
        public int Teacher_Count { get; set; }

        [Display(Name = "全校總經費")]
        public decimal Uni_Total { get; set; }

        [Display(Name = "小計")]
        public decimal Detials_Total { get; set; }

        [Display(Name = "政府部門資助")]
        public decimal Gov_Total { get; set; }

        [Display(Name = "企業部門資助")]
        public decimal Ent_Total { get; set; }

        [Display(Name = "其他單位資助")]
        public decimal Other_Total { get; set; }

        [Display(Name = "承接計畫總經費佔全校總經費比例")]
        public decimal A_Percent { get; set; }

        [Display(Name = "每師平均承接計畫總經費比例")]
        public decimal B_Percent { get; set; }
       
    }

    public class New_Tbl_Survey_02 : BASE_FORM
    {
        [Display(Name = "專任教師數")]
        public int Teacher_Count { get; set; }       

        [Display(Name = "小計")]
        public decimal Detials_Total { get; set; }

        [Display(Name = "政府部門資助")]
        public decimal Gov_Total { get; set; }

        [Display(Name = "企業部門資助")]
        public decimal Ent_Total { get; set; }

        [Display(Name = "其他單位資助")]
        public decimal Other_Total { get; set; }

        [Display(Name = "每師平均承接計畫總經費比例")]
        public decimal B_Percent { get; set; }

    }

    public class New_Tbl_Survey_03 : BASE_FORM
    {
        [Display(Name = "專任教師數")]
        public int Teacher_Count { get; set; }

        [Display(Name = "專利公告數")]
        public int Roc_Total { get; set; }

        [Display(Name = "新品種數")]
        public int Roc_New_Item { get; set; }

        [Display(Name = "美國專利公告數")]
        public int Us_Total { get; set; }

        [Display(Name = "專利公告數")]
        public int Other_Total { get; set; }

        [Display(Name = "新品種數")]
        public int Other_New_Item { get; set; }

        [Display(Name = "專利公告數")]
        public int Authorised_Total { get; set; }

        [Display(Name = "新品種數")]
        public int Authorised_New_Item { get; set; }
      
    }

    public class New_Tbl_Survey_04 : BASE_FORM
    {
        [Display(Name = "專任教師數")]
        public int Teacher_Count { get; set; }

        [Display(Name = "科技部")]
        public int Tech_Dollar { get; set; }

        [Display(Name = "經濟部")]
        public int Economic_Dollar { get; set; }

        [Display(Name = "中研院")]
        public int Research_Total { get; set; }

        [Display(Name = "其他部會")]
        public int Other_Total { get; set; }

        [Display(Name = "不須繳交科發基金之金額")]
        public int Non_Total { get; set; }

        [Display(Name = "每師智慧財產權衍生金額之比例")]
        public int Proportion { get; set; }

    }

    public class New_Tbl_Survey_05 : BASE_FORM
    {
        [Display(Name = "專任教師數")]
        public int Teacher_Count { get; set; }

        [Display(Name = "小計")]
        public decimal Detials_Total { get; set; }

        [Display(Name = "政府部門資助")]
        public decimal Gov_Total { get; set; }

        [Display(Name = "企業部門資助")]
        public decimal Ent_Total { get; set; }

        [Display(Name = "其他單位資助")]
        public decimal Other_Total { get; set; }

        [Display(Name = "學校自籌經費")]
        public decimal Sch_Dollar { get; set; }

        [Display(Name = "承接政府、企業及其他部門資助學術研究計畫經費之比例")]
        public decimal Geo_Each_Teacher { get; set; }

        [Display(Name = "承接學校自籌補助學術研究計畫經費之比例")]
        public decimal S_Each_Teacher { get; set; }

    }
    #endregion

    #region "不使用"

    //public class SYS_RPT_USER : BaseTable
    //{
    //    [Key]
    //    [Display(Name = "識別碼")]
    //    public string USER_KEY { get; set; }

    //    [Display(Name = "修改次數")]
    //    public int USER_SERIAL_KEY { get; set; }

    //    [Display(Name = "帳號")]
    //    [Required]
    //    public string USER_ID { get; set; }

    //    [Display(Name = "遊戲名稱")]
    //    [Required]
    //    [StringLength(255, MinimumLength = 3)]
    //    public string USER_NAME { get; set; }

    //    [Display(Name = "Line id")]
    //    [Required]
    //    [StringLength(255, MinimumLength = 3)]
    //    public string LINE_ID { get; set; }

    //    [Display(Name = "密碼")]
    //    [StringLength(255, MinimumLength = 3)]
    //    public string PASSWORD { get; set; }


    //}


    //public class SYS_RPT_USER_GROUP:BaseTable
    //{
    //    [Key]
    //    [Display(Name = "識別碼")]
    //    public string USER_GROUP_KEY { get; set; }

    //    [Display(Name = "修改次數")]
    //    public int USER_GROUP_SERIAL_KEY { get; set; }

    //    [Display(Name = "群組代碼")]
    //    public string USER_GROUP_ID { get; set; }

    //    [Display(Name = "群組名稱")]
    //    public string USER_GROUP_NAME { get; set; }

    //    [Display(Name = "群組描述")]
    //    public string USER_GROUP_DESC { get; set; }
    //}

    //public class SSYS_RPT_LIST:BaseTable
    //{
    //    [Key]
    //    [Display(Name = "識別碼")]
    //    public string RPT_LIST_KEY { get; set; }

    //    [Display(Name = "修改次數")]
    //    public int RPT_LIST_SERIAL_KEY { get; set; }

    //    [Display(Name = "表冊分類")]
    //    public string RPT_TYPE { get; set; }

    //    [Display(Name = "表冊代碼")]
    //    public string RPT_ID { get; set; }

    //    [Display(Name = "表冊名稱")]
    //    public string RPT_NAME { get; set; }

    //    [Display(Name = "表冊排序")]
    //    public int RPT_SEQ { get; set; }
    //}



    //public class SYS_SEQ
    //{
    //   [Key]
    //   public string ID{get;set;}
    //   public string DESCRIPTION {get;set;}
    //   public long NOW_VALUE{get;set;}
    //   public int START_VAL{get;set;}
    //   public long MAX_VAL { get; set; }
    //   public int ID_LEN { get; set; }

    //}

    //public class SSYS_COMBOBOX_LIST_TYPE
    //{
    //    [Key]
    //    [Required]
    //    [Display(Name = "選單分類代碼")]
    //    [RegularExpression(@"(\S)+", ErrorMessage = "不可空白")]
    //    public string DATA_TYPE { get; set; }

    //    [Required]
    //    [Display(Name = "選單分類名稱")]
    //    [RegularExpression(@"(\S)+", ErrorMessage = "不可空白")]
    //    public string DATA_Type_NAME{set;get;}

    //    [Required]
    //    [Display(Name = "是否可顯示於選單中")]
    //    [RegularExpression(@"(\S)+", ErrorMessage = "不可空白")]
    //    public string DATA_Type_DISPLAN { get; set; }

    //    [Required]
    //    [Display(Name = "碼長")]
    //    public int DATA_LENGTH { get; set; }

    //    [Display(Name = "預留欄位")]
    //    public string RESERVE { get; set; }

    //    [Display(Name = "清單項目")]
    //    public virtual ICollection<SSYS_COMBOBOX_LIST> ComboBoxlist { get; set; }
    //}

    //public class SSYS_COMBOBOX_LIST : BaseTable
    //{
    //    [Key]
    //    [Display(Name = "識別碼")]
    //    [RegularExpression(@"(\S)+", ErrorMessage = "不可空白")]
    //    public string COMBOBOX_KEY { get; set; }

    //    [Display(Name = "修改次數")]
    //    public int COMBOBOX_SERIAL_KEY { get; set; }

    //    [Required]
    //    [Display(Name = "清單分類項目代碼")]
    //    [RegularExpression(@"(\S)+", ErrorMessage = "不可空白")]
    //    public string DATA_TYPE { get; set; }

    //    [Required]
    //    [Display(Name = "清單項目代碼")]
    //    public string DATA_ID { get; set; }

    //    [Required]
    //    [Display(Name = "清單項目名稱")]
    //    public string DATA_NAME { get; set; }

    //    [Required]
    //    [Display(Name = "排列順序")]
    //    public int SORTING_CODE { get; set; }

    //    [Display(Name = "預設值")]
    //    public string DEFAULT_VALUE { get; set; }

    //    [Display(Name = "保留欄位")]
    //    [RegularExpression(@"(\S)+", ErrorMessage = "不可空白")]
    //    public string RESERVE { get; set; }
    //}

    #endregion
}