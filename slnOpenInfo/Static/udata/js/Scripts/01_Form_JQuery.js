
//全域變數
var iChange_Exe_Times = 1;  //避免下拉選單執行2次

//選取[某一頁] (/Form/Assign_Cur_Page)(新版)
function funThisPageData(arPage) {

    var sYear = "", sUniversity_Kind = "", sUniversity_Type = "";
    var sUniversity_ID = "", sDepartment_Name = "";
    var sGrade_ID = "", sSystem_ID = "", sDiscipline_ID = "", sEdu_Type_ID = "";
    var sStu17_Reg_Type = null, sStu17_Static_DNS = null, sStu17_System_Name = null;    
    var iCur_Page = 0, iPage_Size = 0, sRpt_Name = "";
    var sArea = "", sEdu_Class = "", sEdu_Discipline = "";
    var iS_Reg_Percent = 0, iE_Reg_Percent = 0;

    //目前是那一頁
    arPage = arPage.split("&");
    iCur_Page = arPage[1];

    //一頁顯示幾筆
    iPage_Size = $("#pageSize").val();

    //報表名稱
    sRpt_Name = $("#Hide_Rpt_Name").val();

    if (sRpt_Name == "Student_19_1") {
        //取得[下拉選單]條件
        sYear = $("#ddl_Year").val();
        sGrade_ID = $('#ddl_Grade').val();
        sSystem_ID = $('#ddl_System').val();
        sDiscipline_ID = $('#ddl_Discipline').val()
        sEdu_Type_ID = $("#ddl_Edu_Type").val();

        //檢查變數
        //下拉選單都[不選取],會得到null值
        if (sYear == null || sGrade_ID == null || sSystem_ID == null || sDiscipline_ID == null) {
            //離開 function
            return false;

        }
    }
    else if (sRpt_Name == "Student_17_1") {
        sStu17_Reg_Type = "1";

        //sYear = $("#ddl_Year").val();
        ////sUniversity_Kind = $("#ddl_University_Kind").val();
        ////sUniversity_Type = $("#ddl_University_Type").val();
        //sUniversity_ID = $("#ddl_University_ID").val();
        //sDepartment_Name = $("#ddl_Department_ID").val();

        //sStu17_Static_DNS = $("#ddl_Stu17_Static_DNS").val();
        //sStu17_System_Name = $("#ddl_Stu17_System_Name").val();

        sYear = $("#Hide_Year").val().split(",");
        sUniversity_ID = $("#Hide_University").val().split(",");
        sDepartment_Name = $("#Hide_Department").val().split(",");
        sStu17_Static_DNS = $("#Hide_Stu17_Static_DNS").val().split(",");
        sStu17_System_Name = $("#Hide_Stu17_System_Name").val().split(",");
        iS_Reg_Percent = $("#iS_Reg_Percent").val();
        iE_Reg_Percent = $("#iE_Reg_Percent").val();
       // sArea = $("ddl_Area").val().split(",");
        //sArea = $("#Hide_Area").val().split(",");
        //sDiscipline = $("#Hide_Edu_Discipline").val().split(",");
        //sEdu_Class = $("#Hide_Edu_Class").val().split(",");
        
    }
    else if (sRpt_Name == "Student_17_2") {

        sStu17_Reg_Type = "2";

        //sYear = $("#ddl_Year").val();
        //sUniversity_Kind = $("#ddl_University_Kind").val();
        //sUniversity_Type = $("#ddl_University_Type").val();
        //sUniversity_ID = $("#ddl_University_ID").val();
        //sDepartment_Name = $("#ddl_Department_ID").val();


        //$("#Hide_Stu17_Static_DNS").val(sStu17_Static_DNS);
        //$("#Hide_Stu17_System_Name").val(sStu17_System_Name);

        sYear = $("#Hide_Year").val().split(",");
        sUniversity_ID = $("#Hide_University").val().split(",");
        sDepartment_Name = $("#Hide_Department").val().split(",");
        sStu17_Static_DNS = $("#Hide_Stu17_Static_DNS").val().split(",");
        sStu17_System_Name = $("#Hide_Stu17_System_Name").val().split(",");
        iS_Reg_Percent = $("#iS_Reg_Percent").val();
        iE_Reg_Percent = $("#iE_Reg_Percent").val();
    }
    else {
        sYear = $("#Hide_Year").val().split(",");
        sUniversity_ID = $("#Hide_University").val().split(",");
        sDepartment_Name = $("#Hide_Department").val().split(",");
        
    }

    $.ajax({
        url: '/Form/Assign_Cur_Page',
        data: {
            sRpt_Name: sRpt_Name,
            iCur_Page: iCur_Page,
            iPage_Size: iPage_Size,
            sYear: sYear,
            sUniversity_Kind: sUniversity_Kind,
            sUniversity_Type: sUniversity_Type,
            sUniversity_ID: sUniversity_ID,
            sDepartment_Name: sDepartment_Name,
            sGrade_ID: sGrade_ID,
            sSystem_ID: sSystem_ID,
            sDiscipline_ID: sDiscipline_ID,
            sEdu_Type_ID: sEdu_Type_ID,
            sStu17_Reg_Type: sStu17_Reg_Type,
            sStu17_Static_DNS: sStu17_Static_DNS,
            sStu17_System_Name: sStu17_System_Name,
            sArea: sArea,
            sEdu_Discipline: sEdu_Discipline,
            sEdu_Class: sEdu_Class,
            iS_Reg_Percent: iS_Reg_Percent,
            iE_Reg_Percent: iE_Reg_Percent

        },
        type: "POST",
        traditional: true,
        async: false,
        success: function (htmlVal) {//執行成功的話
            ///路徑:Form/_Grid.cshtml, <div id="gird"> 置換所有內容 </div>
            $('#grid').html(htmlVal);

            //2017/08/21 定位pagesize
            // $('.active').children('a').focus();   
           
        }               
        
    });
}

//=======================================================================
//(/Form/Assign_Page_Size)(新版)
//調整[一頁要有幾筆],ex:10, 50, 100
function funSetPageSize() {

    var sYear = "", sUniversity_Kind = "", sUniversity_Type = "";
    var sUniversity_ID = "", sDepartment_Name = "";
    var sGrade_ID = "", sSystem_ID = "", sDiscipline_ID = "", sEdu_Type_ID = "";
    var sStu17_Reg_Type = null, sStu17_Static_DNS = null, sStu17_System_Name = null;
    var sEdu_Class = null;
    var iCur_Page = 0, iPage_Size = 0, sRpt_Name = "";
    var sArea = null, sEdu_Class = null, sEdu_Discipline = null;
    var iS_Reg_Percent = 0, iE_Reg_Percent = 0;

    sRpt_Name = $("#Hide_Rpt_Name").val();


   

    //固定第一頁
    iCur_Page = 1;

    //依User選取, 顯示[一頁有多少筆數]
    iPage_Size = $("#pageSize").val();

    if (sRpt_Name == "Student_19_1") {
        //取得[下拉選單]條件
        sYear = $("#ddl_Year").val();
        sGrade_ID = $('#ddl_Grade').val();
        sSystem_ID = $('#ddl_System').val();
        sDiscipline_ID = $('#ddl_Discipline').val()
        sEdu_Type_ID = $("#ddl_Edu_Type").val();

        //檢查變數
        //下拉選單都[不選取],會得到null值
        if (sYear == null || sGrade_ID == null || sSystem_ID == null || sDiscipline_ID == null) {
            //離開 function
            return false;

        }
    }
    else if (sRpt_Name == "Student_17_1") {
        sStu17_Reg_Type = "1";

        sYear = $("#ddl_Year").val();
        sUniversity_Kind = $("#ddl_University_Kind").val();
        sUniversity_Type = $("#ddl_University_Type").val();
        sUniversity_ID = $("#ddl_University_ID").val();
        sDepartment_Name = $("#ddl_Department_ID").val();
        sStu17_Static_DNS = $("#ddl_Stu17_Static_DNS").val();
        sStu17_System_Name = $("#ddl_Stu17_System_Name").val();
        sArea = $("#ddl_Area").val();
        sEdu_Discipline = $("#ddl_Discipline").val();
        sEdu_Class = $("#ddl_Edu_Class").val();
        iS_Reg_Percent = $("#iS_Reg_Percent").val();
        iE_Reg_Percent = $("#iE_Reg_Percent").val();
    }
    else if (sRpt_Name == "Student_17_2") {

        sStu17_Reg_Type = "2";

        sYear = $("#ddl_Year").val();
        sUniversity_Kind = $("#ddl_University_Kind").val();
        sUniversity_Type = $("#ddl_University_Type").val();
        sUniversity_ID = $("#ddl_University_ID").val();
        sDepartment_Name = $("#ddl_Department_ID").val();

        sStu17_Static_DNS = $("#ddl_Stu17_Static_DNS").val();
        sStu17_System_Name = $("#ddl_Stu17_System_Name").val();
    }
    else {
        sYear = $("#Hide_Year").val().split(",");
        sUniversity_ID = $("#Hide_University").val().split(",");
        sDepartment_Name = $("#Hide_Department").val().split(",");
    }


    //==================================================
    //取得Form/_Grid.cshtml裡的ForgeryToken
    //var form = $('#Query_Result_Anti_CSRF');
    //var token = $('input[name="__RequestVerificationToken"]', form).val();

    $.ajax({
        url: '/Form/Set_Page_Size',
        data: {
            sRpt_Name: sRpt_Name,
            iPage_Size: iPage_Size,
            iCur_Page: iCur_Page,
            sYear: sYear,
            sUniversity_Kind: sUniversity_Kind,
            sUniversity_Type: sUniversity_Type,
            sUniversity_ID: sUniversity_ID,
            sDepartment_Name: sDepartment_Name,
            sGrade_ID: sGrade_ID,
            sSystem_ID: sSystem_ID,
            sDiscipline_ID: sDiscipline_ID,
            sEdu_Type_ID: sEdu_Type_ID,
            sStu17_Reg_Type: sStu17_Reg_Type,
            sStu17_Static_DNS: sStu17_Static_DNS,
            sStu17_System_Name: sStu17_System_Name,
            sArea: sArea,
            sEdu_Discipline: sEdu_Discipline,
            sEdu_Class: sEdu_Class,
            iS_Reg_Percent: iS_Reg_Percent,
            iE_Reg_Percent: iE_Reg_Percent
        },
        type: "POST",
        traditional: true,
        async: false,
        success: function (htmlVal) {//執行成功的話
            //路徑:Form/_Grid.cshtml, <div id="gird"> 置換所有內容 </div>
            $('#grid').html(htmlVal);
            
            //2017/08/21 定位pagesize
            $('#pageSize').focus();
            //$('.active').children('a').focus();

            //$('.pagination').first('li').focus();
            //alert($('.pagination').first('li').length);

        }
    });
}

//匯出Excel (/Form/Export) (新版)
function funExportFile(sFile_Type) {
    var sYear = "", sUniversity_Kind = "", sUniversity_Type = "";
    var sUniversity_ID = "", sDepartment_Name = "";
    var sGrade_Name = "", sSystem_Name = "", sDiscipline_ID = "", sEdu_Type_ID = "";
    var sStu17_Reg_Type = null, sStu17_Static_DNS = null, sStu17_System_Name = null;
    var sArea = null, sEdu_Discipline = null, sEdu_Class = null;
    var iS_Reg_Percent = 0, iE_Reg_Percent = 0;
    var sRpt_Name = "";
    var sDataExist = "";

    sDataExist = $("#DataExist").val();

    if (sDataExist == "N") {
        alert("目前無資料,所以無法匯出!");
        return false;
    }


    sRpt_Name = $("#Hide_Rpt_Name").val();

    if (sRpt_Name == "Student_19_1") {
        //不提供匯出資料

        //Year = Number($("#ddlYear").val());
        //sGrade_Name = $('#ddl_Grade option:selected').text();
        //sSystem_Name = $('#ddl_System option:selected').text();
        //sDiscipline_ID = $("#ddl_Discipline").val();

        sYear = $("#ddl_Year").val();
        sGrade_ID = $('#ddl_Grade').val();
        sSystem_ID = $('#ddl_System').val();
        sDiscipline_ID = $('#ddl_Discipline').val()
        sEdu_Type_ID = $("#ddl_Edu_Type").val();

        //博士沒有學類ddl_Edu_Type

        //系所名稱
        if (sStu17_Reg_Type == "1") {
            if (sDepartment_Name == null) {
                alert("請選擇[系所名稱]!");
                return false;
            }

        }
    }
    else if (sRpt_Name == "Student_17_1") {
        sStu17_Reg_Type = "1";

        sYear = $("#ddl_Year").val();
        sUniversity_Kind = $("#ddl_University_Kind").val();
        sUniversity_Type = $("#ddl_University_Type").val();
        sUniversity_ID = $("#ddl_University_ID").val();
        sDepartment_Name = $("#ddl_Department_ID").val();

        sStu17_Static_DNS = $("#ddl_Stu17_Static_DNS").val();
        sStu17_System_Name = $("#ddl_Stu17_System_Name").val();

        sArea = $("#ddl_Area").val();
        sEdu_Discipline = $("#ddl_Edu_Discipline").val();
        sEdu_Class = $("#ddl_Edu_Class").val();
        iS_Reg_Percent = $("#iS_Reg_Percent").val();
        iE_Reg_Percent = $("#iE_Reg_Percent").val();
    }
    else if (sRpt_Name == "Student_17_2") {

        sStu17_Reg_Type = "2";

        sYear = $("#ddl_Year").val();
        sUniversity_Kind = $("#ddl_University_Kind").val();
        sUniversity_Type = $("#ddl_University_Type").val();
        sUniversity_ID = $("#ddl_University_ID").val();
        sDepartment_Name = $("#ddl_Department_ID").val();

        sStu17_Static_DNS = $("#ddl_Stu17_Static_DNS").val();
        sStu17_System_Name = $("#ddl_Stu17_System_Name").val();

        sArea = $("#ddl_Area").val();
        sEdu_Discipline = $("#ddl_Edu_Discipline").val();
        sEdu_Class = $("#ddl_Edu_Class").val();
        iS_Reg_Percent = $("#iS_Reg_Percent").val();
        iE_Reg_Percent = $("#iE_Reg_Percent").val();
    }
    else {
        //Year = $('#Year').val();
        //university = $('#ddlschool').val();
        //department = $("#Hide_Department").val();

        sYear = $("#Hide_Year").val().split(",");
        sUniversity_ID = $("#Hide_University").val().split(",");
        sDepartment_Name = $("#Hide_Department").val().split(",");
    }

    $.ajax({
        type: "POST",
        url: '/Form/Export',
        data: {
            sRpt_Name: sRpt_Name,
            sFile_Type: sFile_Type,
            sYear: sYear,
            sUniversity_Kind: sUniversity_Kind,
            sUniversity_Type: sUniversity_Type,
            sUniversity_ID: sUniversity_ID,
            sDepartment_Name: sDepartment_Name,
            sGrade_Name: sGrade_Name,
            sSystem_Name: sSystem_Name,
            sDiscipline_ID: sDiscipline_ID,
            sEdu_Type_ID: sEdu_Type_ID,
            sStu17_Reg_Type: sStu17_Reg_Type,
            sStu17_Static_DNS: sStu17_Static_DNS,
            sStu17_System_Name: sStu17_System_Name,
            sArea: sArea,
            sEdu_Discipline:sEdu_Discipline,
            sEdu_Class: sEdu_Class,
            iS_Reg_Percent: iS_Reg_Percent,
            iE_Reg_Percent: iE_Reg_Percent
        },
        traditional: true,
        async: true,
        success: function (returnValue) {
            //returnValue:是報名名稱(Ex:RPT01.xls)
            //From/Download會呼叫Controller

            //如果回傳值,不含Error,則下載檔案
            if (returnValue.indexOf("Error") == -1) {
                //下載檔案
                window.location = '/Form/Download?file=' + returnValue;
            }
            else {
                //有錯誤發生
                alert(returnValue);
            }
        },
        error: function (xhr, ajaxOptions, thrownError) {
            //alert(xhr.status);
            //alert(xhr.responseText);
            //alert(thrownError);
        }
    });
}

//取得下拉選單所有項目
function funGet_Stu17_Option(sDropDownListName) {
    var aryTemp = [];

    var sDropDownList = $(sDropDownListName).val();

    //當使用者, 下拉都不選時, 就是全選
    if (sDropDownList == null || sDropDownList == "") {

        //讀取每一個下拉項目
        $(sDropDownListName).children('option').each(function (i, item) {
            //找不到字串,值為-1
            if ($(item).val() != null && $(item).val() != "") {
                aryTemp.push($(item).val());
            }
        });

        //取得陣列所有列目
        sDropDownList = aryTemp;
    }

    //回傳結果
    return sDropDownList;

}


//查詢
function Query_Data() {

    var sYear = null, sUniversity_Kind = null, sUniversity_Type = null;
    var sUniversity_ID = null, sDepartment_Name = null;
    var sGrade_ID = null, sSystem_ID = null, sDiscipline_ID = null, sEdu_Type_ID = null;
    var sStu17_Reg_Type = null, sStu17_Static_DNS = null, sStu17_System_Name = null;
    var sArea = null, sEdu_Discipline = null, sEdu_Class = null;
    var iS_Reg_Percent = 0, iE_Reg_Percent = 0;
    var sRpt_Name, iPageSize;

    //page = 1;
    iPageSize = $("#pageSize").val();
    sRpt_Name = $("#Hide_Rpt_Name").val();

    if (sRpt_Name == "Student_19_1") {
        //取得[下拉選單]條件
        sYear = $("#ddl_Year").val();
        sGrade_ID = $('#ddl_Grade').val();
        sSystem_ID = $('#ddl_System').val();
        sDiscipline_ID = $('#ddl_Discipline').val()
        sEdu_Type_ID = $("#ddl_Edu_Type").val();

        ////檢查變數
        ////下拉選單都[不選取],會得到null值
        //if (sYear == null || sGrade_ID == null || sSystem_ID == null || sDiscipline_ID == null) {
        //    //離開 function
        //    return false;
        //}

        //2017/08/24 student_19_1加入檢查變數
        //檢查變數
        //下拉選單都[不選取],會得到null值
        if (sYear == null) {
            alert("請選擇[畢業年度]!");
            return false;
        }
        else if (sGrade_ID == null) {
            alert("請選擇[等級別]!");
            return false;
        }
        else if (sSystem_ID == null) {
            alert("請選擇[學制別]!");
            return false;
        }
        else if (sDiscipline_ID == null) {
            alert("請選擇[學門名稱]!");
            return false;
        }


        //不是只有一筆博士, 則含有其他等級
        if (sGrade_ID != "1") {
            //檢查學類
            if (sEdu_Type_ID == null) {
                alert("請選擇[學類名稱]!");
                //離開 function
                return false;

            }
        }



    }
    else if (sRpt_Name == "Student_17_1" || sRpt_Name == "Student_17_2") {

        //sStu17_Reg_Type = $("#ddl_Stu17_Reg_Type").val();
        //sYear = $("#ddl_Year").val(); 
        //sUniversity_Kind = funGet_Stu17_Option("#ddl_University_Kind");
        //sUniversity_Type = funGet_Stu17_Option("#ddl_University_Type");        
        //sUniversity_ID = funGet_Stu17_Option("#ddl_University_ID");

        ////系所預先載入的話,太多筆
        //sDepartment_Name = funGet_Stu17_Option("#ddl_Department_ID");
        //sStu17_Static_DNS = funGet_Stu17_Option("#ddl_Stu17_Static_DNS");
        //sStu17_System_Name = funGet_Stu17_Option("#ddl_Stu17_System_Name");

        if (sRpt_Name == "Student_17_1") {
            //系所-註冊率
            sStu17_Reg_Type = "1";                            
        }
        else if (sRpt_Name == "Student_17_2") {
            //學制-註冊率
            sStu17_Reg_Type = "2";
        }
        else if (sRpt_Name == "Student_17_3") {
            //學校-註冊率
            sStu17_Reg_Type = "2";
        }

        //sStu17_Reg_Type = $("#ddl_Stu17_Reg_Type").val();

        sYear = $("#ddl_Year").val();
        sUniversity_Kind = $("#ddl_University_Kind").val();
        sUniversity_Type = $("#ddl_University_Type").val();
        sUniversity_ID = $("#ddl_University_ID").val();
        sDepartment_Name = $("#ddl_Department_ID").val();

        sStu17_Static_DNS = $("#ddl_Stu17_Static_DNS").val();
        sStu17_System_Name = $("#ddl_Stu17_System_Name").val();

       
        sArea = $("#ddl_Area").val();                       //領域類別
        sEdu_Discipline = $("#ddl_Edu_Discipline").val();   //學門類別
        sEdu_Class = $("#ddl_Edu_Class").val();             //學科類別 

        iS_Reg_Percent = $("#iS_Reg_Percent").val();   //註冊率起
        iE_Reg_Percent = $("#iE_Reg_Percent").val();       //註冊率迄        

        //檢查變數  
        //學年度
        if (sYear == null) {
            alert("請選擇[學年度]!");
            return false;
        }

        //設立別
        if (sUniversity_Kind == null) {
            alert("請選擇[設立別]!");
            return false;
        }

        //學校類別
        if (sUniversity_Type == null) {
            alert("請選擇[學校類別]!");
            return false;
        }

        //學校名稱
        if (sUniversity_ID == null) {
            alert("請選擇[學校名稱]!");
            return false;
        }

        //系所名稱
        if (sStu17_Reg_Type == "1") {
            if (sDepartment_Name == null) {
                alert("請選擇[系所名稱]!");
                return false;
            }

        }
        else if (sStu17_Reg_Type == "2" || sStu17_Reg_Type == "3") {
            //學制和學校註冊率, 不會有系所, 所以不檢查系所
            sDepartment_Name = "";
        }

        //日間/進修
        if (sStu17_Static_DNS == null || sStu17_Static_DNS == "") {
            alert("請選擇[日間/進修]!");
            return false;
        }

        //學制別
        if (sStu17_Reg_Type == "1" || sStu17_Reg_Type == "2") {
            if (sStu17_System_Name == null || sStu17_System_Name == "") {
                alert("請選擇[學制別]!");
                return false;
            }
        }
        else if (sStu17_Reg_Type == "3") {
            //學校註冊率, 不會有學制, 所以不檢查學制
            sStu17_System_Name = "";
        }

        $("#Hide_Stu17_Static_DNS").val(sStu17_Static_DNS);
        $("#Hide_Stu17_System_Name").val(sStu17_System_Name);
    }
    else {

        if (sRpt_Name == "Finance_04_2_1" || sRpt_Name == "Finance_04_2_2") {
            //單選
            sYear = $("#ddl_Year2").val();
        }
        else {
            //複選
            sYear = $("#ddl_Year").val();
        }

        //取得[下拉選單]條件

        sUniversity_Kind = $('#ddl_University_Kind').val();
        sUniversity_Type = $('#ddl_University_Type').val();
        sUniversity_ID = $("#ddl_University_ID").val();
        sDepartment_Name = $("#ddl_Department_ID").val();


        //檢查變數
        //下拉選單都[不選取],會得到null值
        if (sYear == null) {
            alert("請選擇[學年度]!");
            return false;
        }
        else if (sUniversity_Kind == null) {
            alert("請選擇[設立別]!");
            return false;
        }
        else if (sUniversity_Type == null) {
            alert("請選擇[學校類別]!");
            return false;
        }
        else if (sUniversity_ID == null) {
            alert("請選擇[學校名稱]!");
            return false;
        }


        //ShowFilter True:表示有系所
        var sShowFilter = $("#ShowFilter").val();
        if (sShowFilter.toUpperCase() == "true".toUpperCase()) {

            if (sDepartment_Name == null) {
                //離開 function
                alert("請選擇[系所名稱]!");
                return false;
            }
        }
    }


    //儲存[查詢條件], 當選分頁時, 以此為[分頁條件]
    $("#Hide_Year").val(sYear);
    $("#Hide_University").val(sUniversity_ID);
    $("#Hide_Department").val(sDepartment_Name);

    //====================================================
    //程式開始抓DB時,將按鈕設為失效,避免User或惡意程式連續按查詢
    //50毫秒後,更新CSS Class名稱
    //setTimeout(function () {

    //    //按鈕設為失效
    //    $('#QueryData').attr('disabled', true);

    //    //按鈕-背景顏色設為灰色
    //    $("#QueryData").css("background-color", "#C0C0C0")

    //}, 50);

    //==================================================
    //取得Form/Index.cshtml裡的ForgeryToken
    var form = $('#Query_Data_Anti_CSRF');
    var token = $('input[name="__RequestVerificationToken"]', form).val();

    //失效[查詢鈕]
    $('#QueryData').attr('disabled', true);

    //按鈕-背景顏色設為灰色
    $("#QueryData").css("background-color", "#C0C0C0")       

    $.post("/Form/Query_Data",{
        "__RequestVerificationToken": token,
        "sYear": sYear,
        "sUniversity_Kind": sUniversity_Kind,
        "sUniversity_Type": sUniversity_Type,
        "sUniversity_ID": sUniversity_ID,
        "sDepartment_Name": sDepartment_Name,
        "sGrade_ID": sGrade_ID,
        "sSystem_ID": sSystem_ID,
        "sDiscipline_ID": sDiscipline_ID,
        "sEdu_Type_ID": sEdu_Type_ID,
        "sStu17_Reg_Type": sStu17_Reg_Type,
        "sStu17_Static_DNS": sStu17_Static_DNS,
        "sStu17_System_Name": sStu17_System_Name,
        "sArea": sArea,
        "sEdu_Discipline": sEdu_Discipline,
        "sEdu_Class": sEdu_Class,
        "iS_Reg_Percent": iS_Reg_Percent, //註冊率起   //在17_1以外post會收不到
        "iE_Reg_Percent": iE_Reg_Percent, //註冊率迄
        "sRpt_Name": sRpt_Name
         }
        , function (DataResult, Exec_Status) {
            //alert(DataResult);
            if (Exec_Status == "success") {
                //失效[生效鈕],寫在post才有效,寫在ajax無效
                $('#QueryData').attr('disabled', false);
                $("#QueryData").css("background-color", "#648db7")

                $('#QueryResult').html(DataResult);
                $('#downloadtag').show();
                                
                $('#QueryData').focus();
            }
            else {
                alert("Status: " + Exec_Status);
            }        
    });

   // //2017/08/24 宇傑 加入查詢進度條
   //(function () {
       
   //    //if ($progress == 0) {
   //    //    $('.progrss').hide();
   //    //} else {

   //    //獲取進度條
   //    var $progress = document.getElementById('progress');
   //    //初始進度,1%
   //    var $progress = 1;
       
   //    var random = function (min, max) {
   //        return Math.floor(Math.random() * (max - min + 1) + min);
   //    }

   //    var onprogress = function () {
   //        var timeout = random(10, 30);

   //        setTimeout(function () {
   //            if (window.loaded) {
   //                $progress.style.width = '100%';
   //                return;
   //            }
   //        });
   //    }           
   //})

    //呼叫Controller, 路徑為:/Form/Query_Data
    //$.ajax({
    //    type: "POST",
    //    url: '/Form/Query_Data',
    //    data:
    //    {
    //        __RequestVerificationToken: token,
    //        sYear: sYear,
    //        sUniversity_Kind: sUniversity_Kind,
    //        sUniversity_Type: sUniversity_Type,
    //        sUniversity_ID: sUniversity_ID,
    //        sDepartment_Name: sDepartment_Name,
    //        sGrade_ID: sGrade_ID,
    //        sSystem_ID: sSystem_ID,
    //        sDiscipline_ID: sDiscipline_ID,
    //        sEdu_Type_ID: sEdu_Type_ID,
    //        sStu17_Reg_Type: sStu17_Reg_Type,
    //        sStu17_Static_DNS: sStu17_Static_DNS,
    //        sStu17_System_Name: sStu17_System_Name,
    //        sRpt_Name: sRpt_Name
    //    },
    //    traditional: true,
    //    async: false,
    //    success: function (htmlVal) {
    //        //執行成功的話
    //        //置換<div>裡的文字
    //        $('#QueryResult').html(htmlVal);
    //        $('#downloadtag').show();
    //    },
    //    error: function (xhr, ajaxOptions, thrownError) {
    //        //alert(xhr.status);

    //        //顯示Code欄位沒加入
    //        alert(xhr.responseText);
    //        //alert(thrownError);
    //    },
    //    complete: function () {

    //        $('#QueryData').attr('disabled', false);

    //        //====================================================
    //        //抓完DB時,將按鈕設為生效,避免User或惡意程式連續按查詢
    //        //3.5秒後,更改CSS Class
    //        //setTimeout(function () {

    //        //    //按鈕設為生效
    //        //    $('#QueryData').attr('disabled', false);

    //        //    //按鈕-背景顏色設為深藍色
    //        //    $("#QueryData").css("background-color", "#648db7")

    //        //}, 2000);
    //        //======================================================
    //    }

    //});
}

//取得[學制]
function Get_System() {
    var sGrade_ID = "", sRpt_Name = "";

    //取得[下拉選單]條件   
    sGrade_ID = $('#ddl_Grade').val();
    sRpt_Name = $('#Hide_Rpt_Name').val();

    //檢查變數
    //下拉選單都[不選取],會得到null值
    if (sGrade_ID == null) {
        //離開 function
        return false;
    }

    $.ajax({
        type: "post",
        url: "/Form/Get_System",
        data:
        {
            sGrade_ID: sGrade_ID,
            sRpt_Name: $('#Hide_Rpt_Name').val()
        },
        datatype: "json",
        traditional: true,
        async: false,
        success:
            function (data) {
                //alert('have data' + data.length);              

                var strRptName = $("#Hide_Rpt_Name").val();

                //舊版               
                var ddl_Data = "";

                //id = ddl_System
                ddl_Data = "<select id='ddl_System' multiple = 'multiple'>";

                for (var i = 0; i < data.length; i++) {
                    ddl_Data = ddl_Data + "<option value = '" + data[i].Value + "'>" + data[i].Text + "</option>";
                }

                ddl_Data = ddl_Data + '</select>';

                //$('#div_System').html('');
                ////重新指定值給ddl_System
                ////Filter一定要div_System

                $('#div_System').html('');

                //div更新html資料
                $('#div_System').html(ddl_Data);

                //ddl格式化為Bootstrap下拉
                funFormat_Old_Multi_Select("#ddl_System");

                //設定寬度
                $("#div_System > button").css({ "width": "180px" });

                //div
                //$('#div_System').html(ddl_Data);

                ////設定DropdownList
                //$("#ddl_System").multiselect(
                //       {
                //           multiple: true,
                //           header: true,
                //           noneSelectedText: "--請選擇--",
                //           selectedList: 1
                //       }
                //   );

                //第二層觸動,要寫在第一層觸動裡
                //[學制]改變, 則取得Get_Discipline
                $('#ddl_System').change(
                     function () {
                         Get_Discipline()
                     }
                );

                //學校名稱下拉選單設為生效
                //document.getElementById("ddl_System").disabled = true;              
            }
    });
}

//取得[學門]
//可以停在FormContoller-->/Form/Get_Discipline確定有進入
function Get_Discipline() {
    var sYear = "", sGrade_ID = "", sSystem_ID = "", sRpt_Name = "";

    //取得[下拉選單]條件
    sYear = $("#ddl_Year").val();
    sGrade_ID = $('#ddl_Grade').val();
    sSystem_ID = $('#ddl_System').val();
    sRpt_Name = $('#Hide_Rpt_Name').val();

    //檢查變數
    //下拉選單都[不選取],會得到null值
    if (sYear == null || sGrade_ID == null || sSystem_ID == null) {
        //離開 function
        return false;
    }

    $.ajax({
        type: "post",
        url: "/Form/Get_Discipline",
        data: {
            sYear: sYear,
            sGrade_ID: sGrade_ID,
            sSystem_ID: sSystem_ID,
            sRpt_Name: sRpt_Name
        },
        datatype: "json",
        traditional: true,
        async: false,
        success:
            function (data) {
                //alert('have data' + data.length);


                var strRptName = $("#Hide_Rpt_Name").val();

                //舊版               
                var ddl_Data = "";


                ddl_Data = "<select id='ddl_Discipline' multiple = 'multiple'>";

                for (var i = 0; i < data.length; i++) {
                    ddl_Data = ddl_Data + "<option value = '" + data[i].Value + "'>" + data[i].Text + "</option>";
                }

                ddl_Data = ddl_Data + '</select>';

                //div清空
                $('#div_Discipline').html('');

                //div更新html資料
                $('#div_Discipline').html(ddl_Data);

                //ddl格式化為Bootstrap下拉
                funFormat_Old_Multi_Select("#ddl_Discipline");

                //設定寬度
                $("#div_Discipline > button").css({ "width": "180px" });

                ////重新指定值給div_Discipline
                //$('#div_Discipline').html(ddl_Data);

                ////設定DropdownList
                //$("#ddl_Discipline").multiselect(
                //       {
                //           multiple: true,
                //           header: true,
                //           noneSelectedText: "--請選擇--",
                //           selectedList: 1
                //       }
                //   );

                if ($('#ddl_Grade').val() != 1) {
                    //學類觸動
                    $('#ddl_Discipline').change(
                         function () {
                             Get_Edu_Type()
                         }
                    );
                }

                //學校名稱下拉選單設為生效
                //document.getElementById("ddl_System").disabled = true;              
            }
    });
}

//取得[學類]
function Get_Edu_Type() {
    var sYear = "", sGrade_ID = "", sSystem_ID = "", sDiscipline_ID = "";
    var sRpt_Name = "";

    //取得[下拉選單]條件
    sYear = $("#ddl_Year").val();
    sGrade_ID = $('#ddl_Grade').val();
    sSystem_ID = $('#ddl_System').val();
    sDiscipline_ID = $('#ddl_Discipline').val(),

    sRpt_Name = $('#Hide_Rpt_Name').val();

    //檢查變數
    //下拉選單都[不選取],會得到null值
    if (sYear == null || sGrade_ID == null || sSystem_ID == null || sDiscipline_ID == null) {
        //離開 function
        return false;
    }

    $.ajax({
        type: "post",
        url: "/Form/Get_Edu_Type",
        data: {
            sYear: sYear,
            sGrade_ID: sGrade_ID,
            sSystem_ID: sSystem_ID,
            sDiscipline_ID: sDiscipline_ID,
            sRpt_Name: sRpt_Name
        },
        datatype: "json",
        traditional: true,
        async: false,
        success:
            function (data) {
                //alert('have data' + data.length);


                var strRptName = $("#Hide_Rpt_Name").val();

                //舊版               
                var ddl_Data = "";


                ddl_Data = "<select id='ddl_Edu_Type' multiple = 'multiple'>";

                for (var i = 0; i < data.length; i++) {
                    ddl_Data = ddl_Data + "<option value = '" + data[i].Value + "'>" + data[i].Text + "</option>";
                }

                ddl_Data = ddl_Data + '</select>';

                //div清空
                $('#div_Edu_Type').html('');

                //div更新html資料
                $('#div_Edu_Type').html(ddl_Data);

                //ddl格式化為Bootstrap下拉
                funFormat_Old_Multi_Select("#ddl_Edu_Type");

                //設定寬度
                $("#div_Edu_Type > button").css({ "width": "180px" });

                //重新指定值給div_Discipline
                //$('#div_Edu_Type').html(ddl_Data);

                ////設定DropdownList
                //$("#ddl_Edu_Type").multiselect(
                //       {
                //           multiple: true,
                //           header: true,
                //           noneSelectedText: "--請選擇--",
                //           selectedList: 1
                //       }
                //   );

                //學校名稱下拉選單設為生效
                //document.getElementById("ddl_System").disabled = true;              
            }
    });
}



//取得[學校名稱]
function Get_University_ID() {

    var sYear = "", sUniversity_Kind = "", sUniversity_Type = "", sRpt_Name = "";

    sRpt_Name = $('#Hide_Rpt_Name').val();

    if (sRpt_Name == "Finance_04_2_1" || sRpt_Name == "Finance_04_2_2") {
        //單選
        sYear = $('#ddl_Year2').val();
    }
    else {
        //複選
        sYear = $('#ddl_Year').val();
    }

    sUniversity_Kind = $('#ddl_University_Kind').val();
    sUniversity_Type = $('#ddl_University_Type').val();

    //檢查變數
    //下拉選單都[不選取],會得到null值
    if (sYear == null || sUniversity_Kind == null || sUniversity_Type == null) {
        //離開 function
        return false;
    }

    $.post("/Form/Get_University_ID", {
        "sYear": sYear,
        "sUniversity_Kind": sUniversity_Kind,
        "sUniversity_Type": sUniversity_Type,
        "sRpt_Name": sRpt_Name
      }
        , function (DataResult, Exec_Status) {

            if (Exec_Status == "success") {

                //如果系所有資料
                var ddl_Data = "<select id='ddl_University_ID' multiple = 'multiple'>";

                //將資料匯給ComboBox
                for (var i = 0; i < DataResult.length; i++) {
                    ddl_Data = ddl_Data + "<option value = '" + DataResult[i].Value + "'>" + DataResult[i].Text + "</option>";
                }

                ddl_Data = ddl_Data + '</select>';

                //清空
                //$('#ddl_University_ID').empty();

                //$('#ddl_University_ID').append("<select id='ddl_University_ID' class='form-control' multiple = 'multiple'>");

                //$.each(DataResult, function (i, item) {
                //    $('#ddl_University_ID').append($('<option></option>').val(item.Value).text(item.Text));
                //});

                //$('#ddl_University_ID').append("</select>");



                //ddl_Data = ddl_Data + ' <a href="/Home/Explain_University" id="openDialog" style="color:blue;">*：學校名稱異動一覽表</a>';

                //div清空
                $("#div_University_ID").html('');

                //div更新html資料
                $('#div_University_ID').html(ddl_Data);

                //ddl格式化為Bootstrap下拉
                funFormat_Old_Multi_Select("#ddl_University_ID");

                //ShowFilter true:表示有[系所]下拉選單
                if ($('#ShowFilter').val().toUpperCase() == "TRUE") {                  

                    $('#ddl_University_ID').change(function () {
                        //取得[系所名稱]                      
                        Get_Department_ID()
                    }
                    );     
                  
                }
               
            }
            else {
                alert("Status: " + Exec_Status);
            }
        });

    

    //呼叫Controller, 路徑為:/Form/Get_University_ID
    //$.ajax({
    //    type: "post",
    //    url: "/Form/Get_University_ID",
    //    data: {
    //        sYear: sYear,
    //        sUniversity_Kind: sUniversity_Kind,
    //        sUniversity_Type: sUniversity_Type,
    //        sRpt_Name: sRpt_Name
    //    },
    //    datatype: "json",
    //    traditional: true,
    //    async: false,
    //    success:
    //        function (data) {

    //            //如果系所有資料
    //            var ddl_Data = "<select id='ddl_University_ID' class='form-control' multiple = 'multiple'>";

    //            //將資料匯給ComboBox
    //            for (var i = 0; i < data.length; i++) {
    //                ddl_Data = ddl_Data + "<option value = '" + data[i].Value + "'>" + data[i].Text + "</option>";
    //            }

    //            ddl_Data = ddl_Data + '</select>';

    //            //ddl_Data = ddl_Data + ' <a href="/Home/Explain_University" id="openDialog" style="color:blue;">*：學校名稱異動一覽表</a>';

    //            //div清空
    //            $("#div_University_ID").html('');

    //            //div更新html資料
    //            $('#div_University_ID').html(ddl_Data);

    //            //ddl格式化為Bootstrap下拉
    //            funFormat_Old_Multi_Select("#ddl_University_ID");

    //            //div填新的內容
    //            //$('#div_University_ID').html(ddl_Data);

    //            //$("#ddl_University_ID").multiselect({
    //            //    header: true,
    //            //    selectAll: true,
    //            //    includeSelectAllOption: true
    //            //});

    //            //在[學校類別], 觸動[學校名稱]一次, 只要下拉選單勾選[學校名稱],就會在此觸動
    //            //下拉選單勾選[學校名稱], 上面Code不會再執行

    //            //ShowFilter true:表示有[系所]下拉選單
    //            if ($('#ShowFilter').val().toUpperCase() == "TRUE") {
    //                $('#ddl_University_ID').change(function () {
    //                    //取得[系所名稱]
    //                    Get_Department_ID()
    //                }
    //                );
    //            }

    //        }
    //});
}

//取得[系所]
function Get_Department_ID() {

    var sYear = "", sUniversity_Kind = "", sUniversity_Type = "", sRpt_Name = "";
    var sUniversity_ID = "";

    sYear = $('#ddl_Year').val();
    sUniversity_Kind = $('#ddl_University_Kind').val();
    sUniversity_Type = $('#ddl_University_Type').val();
    sUniversity_ID = $('#ddl_University_ID').val();
    sRpt_Name = $('#Hide_Rpt_Name').val();

    //檢查變數
    //下拉選單都[不選取],會得到null值
    if (sYear == null || sUniversity_Kind == null
        || sUniversity_Type == null || sUniversity_ID == null) {
        //離開 function
        return false;
    }

    //$.post("/Form/Get_Department_ID2", {
    //    "sYear": $('#ddl_Year').val(),
    //    "sUniversity_ID": $('#ddl_University_ID').val(),
    //    "sRpt_Name": $("#Hide_Rpt_Name").val()
    //}
    //, function (data, Exec_Status) {

    //    var strRptName = $("#Hide_Rpt_Name").val();

    //    //無[系所]資料
    //    if (data.length == 0) {

    //        var ShowFilter = $("#ShowFilter").val();

    //        var ddl_Data = "<select id='ddl_Department_ID' class='form-control'>";

    //        ddl_Data = ddl_Data + '</select>';

    //        //div-清空
    //        $("#div_Department_ID").html('');

    //        //div更新html資料
    //        $('#div_Department_ID').html(ddl_Data);

    //        //ddl格式化為Bootstrap下拉
    //        funFormat_Old_Multi_Select("#ddl_Department_ID");

    //        ////div-填入新資料
    //        //$('#div_Department_ID').html(ddl_Data);

    //        ////ddl-設為單選
    //        //$("#ddl_Department_ID").multiselect({
    //        //    multiple: false,
    //        //    header: false,
    //        //    noneSelectedText: "--請選擇--",
    //        //    selectedList: 1
    //        //});

    //        var Message = $("#Message").val();

    //        if (ShowFilter == 'True') {
    //            //alert('1');
    //            alert(Message);
    //        }
    //    }
    //    else {

    //        //$('#div_Department_ID').empty();
    //        //$.each(data, function (i, item) {
    //        //    $('#div_Department_ID').append($("<select id='ddl_Department_ID' multiple = 'multiple'></select>").val(item.Value).text(item.Text));
    //        //});

    //        //iCount++;
    //        //$("#testval").html(iCount);

    //        //var ddl_Data = "";
    //        //d

    //        //$('#div_Department_ID').appendTo
    //        //$('#div_Department_ID').append("<select id='ddl_Department_ID' class='form-control' multiple = 'multiple'>");
    //        //$('#div_Department_ID').append(data);

    //        //$('#div_Department_ID').html('');
    //        //$('#div_Department_ID').html(data);


    //        $('#div_Department_ID').empty();
    //        $('#div_Department_ID').append(data);

    //        //ddl格式化為Bootstrap下拉(在IE超過3000筆速度會變慢,屬放元件問題)
    //        funFormat_Old_Multi_Select("#ddl_Department_ID");

    //        //ddl-設為複選
    //        $("#ddl_Department_ID").multiselect({
    //            header: true,
    //            selectAll: true,
    //            includeSelectAllOption: true,
    //            noneSelectedText: "--請選擇--",
    //        });

    //        //$('#ddl_Department_ID').append(data);
    //        //$('#ddl_Department_ID').html(data);
    //        //$('#div_Department_ID').appendTo("</select>");

    //        //如果系所有資料
    //        //var ddl_Data = "<select id='ddl_Department_ID' class='form-control' multiple = 'multiple'>";

    //        //ddl_Data = ddl_Data + data + '</select>';
    //        //將資料匯給ComboBox
    //        //for (var i = 0; i < data.length; i++) {
    //        //    //value一定要用單引號包住,否則一些值會抓不到(ex:系所名稱後,還有括號文字會抓不到)
    //        //    ddl_Data = ddl_Data + "<option value = '" + data[i].Value + "'>" + data[i].Text + "</option>";
    //        //}

    //        //ddl_Data = ddl_Data + '</select>';


         

    //        //$('#div_Department_ID').replaceWith(ddl_Data);

    //        //div-清空
    //        //$("#div_Department_ID").html('');

    //        ////div更新html資料
    //        //$('#div_Department_ID').html(ddl_Data);

    //        //$('#div_Department_ID').empty();
    //        //$('#div_Department_ID').append(ddl_Data);

    //        ////ddl格式化為Bootstrap下拉
    //        //funFormat_Old_Multi_Select("#ddl_Department_ID");

    //        ////div-填入新內容
    //        //$('#div_Department_ID').html(ddl_Data);

    //        ////ddl-設為複選
    //        //$("#ddl_Department_ID").multiselect({
    //        //    header: true,
    //        //    selectAll: true,
    //        //    includeSelectAllOption: true,
    //        //    noneSelectedText: "--請選擇--",
    //        //});
    //    }
            
    //});

 

    //呼叫Controller, 路徑為:/Form/Get_Department_ID
    $.ajax({
        type: "post",
        url: "/Form/Get_Department_ID",
        data: {
            sYear: $('#ddl_Year').val(),
            sUniversity_ID: $('#ddl_University_ID').val(),
            sRpt_Name: $("#Hide_Rpt_Name").val()
        },
        datatype: "json",
        traditional: true,
        async: false,
        success:
            function (data) {
                var strRptName = $("#Hide_Rpt_Name").val();

                //無[系所]資料
                if (data.length == 0) {

                    var ShowFilter = $("#ShowFilter").val();

                    var ddl_Data = "<select id='ddl_Department_ID'>";

                    ddl_Data = ddl_Data + '</select>';

                    //div-清空
                    $("#div_Department_ID").html('');

                    //div更新html資料
                    $('#div_Department_ID').html(ddl_Data);

                    //ddl格式化為Bootstrap下拉
                    funFormat_Old_Multi_Select("#ddl_Department_ID");

                    ////div-填入新資料
                    //$('#div_Department_ID').html(ddl_Data);

                    ////ddl-設為單選
                    //$("#ddl_Department_ID").multiselect({
                    //    multiple: false,
                    //    header: false,
                    //    noneSelectedText: "--請選擇--",
                    //    selectedList: 1
                    //});

                    var Message = $("#Message").val();

                    if (ShowFilter == 'True') {
                        //alert('1');
                        alert(Message);
                    }
                }
                else {

                   
                    //如果系所有資料
                    var ddl_Data = "<select id='ddl_Department_ID' multiple = 'multiple'>";

                    //將資料匯給ComboBox
                    for (var i = 0; i < data.length; i++) {
                        //value一定要用單引號包住,否則一些值會抓不到(ex:系所名稱後,還有括號文字會抓不到)
                        ddl_Data = ddl_Data + "<option value = '" + data[i].Value + "'>" + data[i].Text + "</option>";
                    }

                    ddl_Data = ddl_Data + '</select>';

                    //div-清空
                    $("#div_Department_ID").html('');

                    //div更新html資料
                    $('#div_Department_ID').html(ddl_Data);

                    //ddl格式化為Bootstrap下拉
                    funFormat_Old_Multi_Select("#ddl_Department_ID");                   

                    //設定寬度
                    $("#div_Department_ID > button").css({ "width": "180px" }, { "height": "45px" }, { "overflow": "hidden" }, { "background-image": "none" });
          
                }
            },
        error:
            function (error) {
                alert('error; ' + eval(error));
            }
    });
}

//取得[註冊率-學制]
function Get_Stu17_Static_DNS() {
    var sYear = "", sRpt_Name = "";

    sYear = $('#ddl_Year').val();
    sRpt_Name = $('#Hide_Rpt_Name').val();

    //檢查變數   
    if (sYear == null) {
        //離開 function
        return false;
    }

    //呼叫Controller, 路徑為:/Form/Get_University_ID
    $.ajax({
        type: "post",
        url: "/Form/Get_Stu17_Static_DNS",
        data: {
            sYear: sYear,
            sRpt_Name: sRpt_Name
        },
        datatype: "json",
        traditional: true,
        async: false,
        success:
            function (data) {

                //如果系所有資料
                var ddl_Data = "<select id='ddl_Stu17_Static_DNS' multiple = 'multiple'>";

                //將資料匯給ComboBox
                for (var i = 0; i < data.length; i++) {
                    ddl_Data = ddl_Data + "<option value = '" + data[i].Value + "'>" + data[i].Text + "</option>";
                }

                ddl_Data = ddl_Data + '</select>';

                //div清空
                $('#div_Stu17_Static_DNS').html('');

                //div更新html資料
                $('#div_Stu17_Static_DNS').html(ddl_Data);

                //ddl格式化為Bootstrap下拉
                funFormat_Old_Multi_Select("#ddl_Stu17_Static_DNS");

                //設定寬度
                $("#div_Stu17_Static_DNS_Row > button").css({ "width": "180px" });

                //div填新的內容
                //$('#div_Stu17_Static_DNS').html(ddl_Data);

                //$("#ddl_Stu17_Static_DNS").multiselect({
                //    header: true,
                //    selectAll: true,
                //    includeSelectAllOption: true
                //});
            }
    });
}

//取得[註冊率-領域]
function Get_Area() {
    var sArea = "", sYear = "", sUniversity_Kind = "", sUniversity_Type = "", sRpt_Name = "";
    var sUniversity_ID = "";

    sArea = $('#ddl_Area').val();
    sYear = $('#ddl_Year').val();
    sRpt_Name = $('#Hide_Rpt_Name').val();

    //檢查變數   
    if (sYear == null) {
        //離開 function
        return false;
    }

    //呼叫Controller, 路徑為:/Form/Get_Area
    $.ajax({
        type: "post",
        url: "/Form/Get_Area",
        data: {
            sArea: sArea,
            sRpt_Name: sRpt_Name
        },
        datatype: "json",
        traditional: true,
        async: false,
        success:
            function (data) {

                //如果系所有資料
                var ddl_Data = "<select id='ddl_Area' multiple = 'multiple'>";

                //將資料匯給ComboBox
                for (var i = 0; i < data.length; i++) {
                    ddl_Data = ddl_Data + "<option value = '" + data[i].Value + "'>" + data[i].Text + "</option>";
                }

                ddl_Data = ddl_Data + '</select>';

                //div清空
                $('#ddl_Area').html('');

                //div更新html資料
                $('#ddl_Area').html(ddl_Data);

                //ddl格式化為Bootstrap下拉
                funFormat_Old_Multi_Select("#ddl_Area");

                //設定寬度
                $("#div_Area_Row > button").css({ "width": "180px" });

                //div填新的內容
                //$('#div_Stu17_Static_DNS').html(ddl_Data);

                //$("#ddl_Stu17_Static_DNS").multiselect({
                //    header: true,
                //    selectAll: true,
                //    includeSelectAllOption: true
                //});
            }
    });
}

//取得[註冊率-學門學科]
function Get_Edu_Discipline() {
    var sArea = "",sYear = "", sUniversity_Kind = "", sUniversity_Type = "", sRpt_Name = "";
    var sUniversity_ID = "";

    sArea = $('#ddl_Area').val();
    sYear = $('#ddl_Year').val();    
    sRpt_Name = $('#Hide_Rpt_Name').val();

    //檢查變數   
    if (sYear == null) {
        //離開 function
        return false;
    }

    //呼叫Controller, 路徑為:/Form/Get_Area
    $.ajax({
        type: "post",
        url: "/Form/Get_Area",
        data: {           
            sArea:sArea,
            sRpt_Name: sRpt_Name
        },
        datatype: "json",
        traditional: true,
        async: false,
        success:
            function (data) {

                //如果系所有資料
                var ddl_Data = "<select id='ddl_Area' multiple = 'multiple'>";

                //將資料匯給ComboBox
                for (var i = 0; i < data.length; i++) {
                    ddl_Data = ddl_Data + "<option value = '" + data[i].Value + "'>" + data[i].Text + "</option>";
                }

                ddl_Data = ddl_Data + '</select>';

                //div清空
                $('#ddl_Area').html('');

                //div更新html資料
                $('#ddl_Area').html(ddl_Data);

                //ddl格式化為Bootstrap下拉
                funFormat_Old_Multi_Select("#ddl_Area");

                //設定寬度
                $("#div_Area_Row > button").css({ "width": "180px" });

                //div填新的內容
                //$('#div_Stu17_Static_DNS').html(ddl_Data);

                //$("#ddl_Stu17_Static_DNS").multiselect({
                //    header: true,
                //    selectAll: true,
                //    includeSelectAllOption: true
                //});
            }
    });
}

//取得[註冊率-學科類別]
function Get_Edu_Class() {
    var sArea = "", sYear = "", sUniversity_Kind = "", sUniversity_Type = "", sRpt_Name = "";
    var sUniversity_ID = "";

    sArea = $('#ddl_Area').val();
    sYear = $('#ddl_Year').val();
    sRpt_Name = $('#Hide_Rpt_Name').val();

    //檢查變數   
    if (sYear == null) {
        //離開 function
        return false;
    }

    //呼叫Controller, 路徑為:/Form/Get_Area
    $.ajax({
        type: "post",
        url: "/Form/Get_Area",
        data: {
            sArea: sArea,
            sRpt_Name: sRpt_Name
        },
        datatype: "json",
        traditional: true,
        async: false,
        success:
            function (data) {

                //如果系所有資料
                var ddl_Data = "<select id='ddl_Area' multiple = 'multiple'>";

                //將資料匯給ComboBox
                for (var i = 0; i < data.length; i++) {
                    ddl_Data = ddl_Data + "<option value = '" + data[i].Value + "'>" + data[i].Text + "</option>";
                }

                ddl_Data = ddl_Data + '</select>';

                //div清空
                $('#ddl_Area').html('');

                //div更新html資料
                $('#ddl_Area').html(ddl_Data);

                //ddl格式化為Bootstrap下拉
                funFormat_Old_Multi_Select("#ddl_Area");

                //設定寬度
                $("#div_Area_Row > button").css({ "width": "180px" });

                //div填新的內容
                //$('#div_Stu17_Static_DNS').html(ddl_Data);

                //$("#ddl_Stu17_Static_DNS").multiselect({
                //    header: true,
                //    selectAll: true,
                //    includeSelectAllOption: true
                //});
            }
    });
}

//避免下拉選單,重複執行2次
function funAvoid_Exec_Twice() {
    //第一次執行
    if (iChange_Exe_Times == 1) {
        iChange_Exe_Times = 2;
        return false;
    }
    else if (iChange_Exe_Times == 2) {
        //第二次執行
        iChange_Exe_Times = 1;
        return true;
    }
}

//[新版-下拉選單]bootstrap MulitSelect, 有過濾功能, 過濾快
//ddl格式化為Bootstrap下拉(在IE超過3000筆速度會變慢,屬於元件問題)
function funFormat_New_Multi_Select(sObjectID) {

    $(sObjectID).multiselect({
        includeSelectAllOption: true,          //顯示[全選項目]
        selectAllText: '全選',                 //全選顯示的文字
        allSelectedText: '已全選',
        maxHeight: 200,                        //下拉選單-高度
        buttonWidth: 180,                      //下拉選單-寬度
        enableFiltering: true,                 //顯示過濾資料列
        enableCaseInsensitiveFiltering: true, //過濾時,不分大小寫字母            
        numberDisplayed: 1,                   //顯示的項目個數 
        nonSelectedText: '-- 請選擇 --',
        
        //inheritClass:true,
        //buttonClass: '',        //下拉選單格式
        buttonText: function (options, select) {

            if (options.length === 0) {
                //0選項
                //return includeSelectAllOption;
                return '-- 請選擇 --';
            }
            else if (options.length > 1) {
                return options.length + ' 個已選擇';
            }
            else {
                //宣告陣列
                var aryLabels = [];

                //對面一個選項做處理
                options.each(function () {
                    //this = option
                    if ($(this).attr('label') !== undefined) {
                        //labels.push($(this).attr('label'));
                    }
                    else {
                        //$(this).html() = 被選取的項目名稱

                        //push:增加元素功能
                        //項目名稱加到labels Array
                        aryLabels.push($(this).html());

                        //alert($(this).html());
                        //labels.push($(this).html());
                    }
                });

                //aryLabels 每個元素,用逗號分隔並輸出
                return aryLabels.join(', ') + '';
            }
        }
    })
}

//[舊版-下拉選單] 多選 (速度快,但無過濾功能)
function funFormat_Old_Multi_Select(sObjectID) {

    $(sObjectID).multiselect({
            multiple: true,
            header: true,
            noneSelectedText: '--請選擇--',        
            selectedList: 1,
            minWidth: 180,
    })

    //alert($("#div_Department_ID").parent().find("Button").length);

    //重新設定[下拉選單寬度]
    var arObjectID = sObjectID.split(",");
    var strElementID;

    $.each(arObjectID, function (index, value) {

        strElementID = value;
        $(strElementID).parent().find("Button").css({ "width": "180px" }, { "height": "45px" }, { "overflow": "hidden" }, { "background-image": "none" });
    })

}

//[舊版-下拉選單] 單選 (速度快,但無過濾功能)
function funFormat_Old_Single_Select(sObjectID) {

    $(sObjectID).multiselect({
        multiple: false,
        header: false,
        noneSelectedText: '--請選擇--',
        selectedList: 1,
    })
}

//國權,2017/09/04
//無障礙2.0,點擊Label,設定焦點在
function funForcusDropDownList(sDDL_ID) {

    sDDL_ID = "#" + sDDL_ID;
    $(sDDL_ID).parent().find('button').focus();
    


}

function funFilter_Item_Width(sObjectID) {    

    //找元素
    //alert($("#div_Department_ID").parent().find("Button").length);

    //重新設定[下拉選單寬度]
    var arObjectID = sObjectID.split(",");
    //var strElementID;

    $.each(arObjectID, function (index, strElementID) {

        //strElementID = value;
        $(strElementID).parent().find("Button").css({ "width": "180px" }, { "height": "45px" }, { "overflow": "hidden" }, { "background-image": "none" });
    })

}

//[下拉選單]初始化和觸動 
$(document).ready(function () {    
    
    //設定[下拉選單的屬性]
    funFormat_Old_Multi_Select("#ddl_Year,#ddl_University_Kind,#ddl_University_Type,#ddl_University_ID,#ddl_Department_ID,#ddl_Stu17_Static_DNS,#ddl_Stu17_System_Name,#ddl_Grade,#ddl_System,#ddl_Discipline,#ddl_Edu_Type,#ddl_Area,#ddl_Edu_Discipline,#ddl_Edu_Class");

    //設定查詢條件寬度
    funFilter_Item_Width("#ddl_Year,#ddl_University_Kind,#ddl_University_Type,#ddl_University_ID,#ddl_Department_ID,#ddl_Stu17_Static_DNS,#ddl_Stu17_System_Name,#ddl_Grade,#ddl_System,#ddl_Discipline,#ddl_Edu_Type,#ddl_Area,#ddl_Edu_Discipline,#ddl_Edu_Class");
        

    //年度2(單選)
    $("#ddl_Year2").multiselect({
        multiple: false,
        header: false,
        noneSelectedText: '--請選擇--',
        selectedList: 1,
    });

    ////設立別
    //$("#ddl_University_Kind").multiselect({
    //    multiple: true,
    //    header: true,
    //    noneSelectedText: "--請選擇--",
    //    selectedList: 1
    //});

    ////學校類別
    //$("#ddl_University_Type").multiselect({
    //    multiple: true,
    //    header: true,
    //    noneSelectedText: "--請選擇--",
    //    selectedList: 1
    //});

    ////學校名稱
    //$("#ddl_University_ID").multiselect({
    //    multiple: true,
    //    header: true,
    //    noneSelectedText: "--請選擇--",
    //    selectedList: 1
    //});

    ////系所名稱
    //$("#ddl_Department_ID").multiselect({
    //    multiple: true,
    //    header: true,
    //    noneSelectedText: "--請選擇--",
    //    selectedList: 1
    //});

    ////[等級]
    //$("#ddl_Grade").multiselect({
    //    multiple: true,
    //    header: true,
    //    noneSelectedText: "--請選擇--",
    //    selectedList: 1
    //});

    ////[學制]
    //$("#ddl_System").multiselect({
    //    multiple: true,
    //    header: true,
    //    noneSelectedText: "--請選擇--",
    //    selectedList: 1
    //});

    ////[學門]
    //$("#ddl_Discipline").multiselect({
    //    multiple: true,
    //    header: true,
    //    noneSelectedText: "--請選擇--",
    //    selectedList: 1
    //});

    ////[學類]
    //$("#ddl_Edu_Type").multiselect({
    //    multiple: true,
    //    header: true,
    //    noneSelectedText: "--請選擇--",
    //    selectedList: 1
    //});


    //下拉選單 Change 事件 =========================
    //[年度]觸動
    $('#ddl_Year').change(
       function () {

           Get_University_ID();

           sRpt_Name = $('#Hide_Rpt_Name').val();

           if (sRpt_Name == "Student_17_1") {
               //取得[註冊率學制]
               Get_Stu17_Static_DNS()
               //Get_Area()
           }

           //if (funAvoid_Exec_Twice() === true)
           //{              
           //}

           // if (iChange_Exe_Times == 1) {
           //    iChange_Exe_Times = 2;
           //}
           //else if (iChange_Exe_Times == 2) {               

           //    //設回1,避免執行2次
           //    iChange_Exe_Times = 1;
           //}


           //可以隱藏查詢鈕
           //document.getElementById("Query_Data").style.display = "none";

           //可以失效按鈕. 但按鈕受CSS影響
           //document.getElementById("Query_Data").disabled = true;

           //[年度]選取後,開放[設立別]
           //document.getElementById("div_University_Kind").disabled = true;
           //document.getElementById("ddl_University_Kind").isDisabled = true;
           //$("#ddl_University_Kind").prop("disabled", true);
           //$('#ddl_University_Kind').attr('disabled', true);
           //$("#ddl_University_Kind").removeAttr("disabled");

       }
   );

    //[年度]觸動
    $('#ddl_Year2').change(
       function () {

           Get_University_ID()
       }
   );

    //[設立別]觸動
    $('#ddl_University_Kind').change(
        function () {
            //取得[學校名稱]
            Get_University_ID()
        }
    );

    //[學校類別]
    $('#ddl_University_Type').change(
       function () {
           //取得[學校名稱]
           Get_University_ID()
       }
    );
   
    
    //等級
    $('#ddl_Grade').change(
      function () {

          if ($('#ddl_Grade').val() == 1) {
              //[學類]隐藏, 因為博士沒有[學類]
              document.getElementById("div_Edu_Type_Row").style.display = "none";
          }
          else {
              //其他,顯示[學類]
              document.getElementById("div_Edu_Type_Row").style.display = "";
          }

          //學制
          Get_System()
      }
   );

    //[領域類別]
    $('#ddl_Area').change(
       function () {
           //取得[學門學科]
           Get_Edu_Discipline();
       }
    );

    //[學門學科]
    $('#ddl_Edu_Discipline').change(
       function () {
           //取得[學科類別]
           Get_Edu_Class();         
       }
    );

  

    //視窗大小改變時,body加入文字
    //$(window).resize(function () {
    //    $("body").prepend("<div>" + $(window).width() + "</div>");
    //});

    //Student 17 專用====================================

    //$("#ddl_Stu17_Reg_Type").multiselect({
    //    multiple: false,
    //    header: false,
    //    noneSelectedText: '--請選擇--',
    //    selectedList: 0,
    //});

    //$("#ddl_Stu17_Static_DNS").multiselect({
    //    multiple: true,
    //    header: true,
    //    noneSelectedText: '--請選擇--',
    //    selectedList: 1,
    //    height: 70,
    //});

    //$("#ddl_Stu17_System_Name").multiselect({
    //    multiple: true,
    //    header: true,
    //    noneSelectedText: '--請選擇--',
    //    selectedList: 1,
    //    height: 110,
    //});

    //$("#ddl_Stu17_Year").multiselect({
    //    multiple: true,
    //    header: true,
    //    noneSelectedText: '--請選擇--',
    //    selectedList: 1,
    //});

    // $('#ddl_Stu17_Reg_Type').change(
    //   function () {

    //       if ($('#ddl_Stu17_Reg_Type option:selected').text() == "系所")
    //       {              
    //           $("#div_Stu17_System_Name_Row").show();
    //           $("#div_Department_Row").show();
    //       }
    //       else if ($('#ddl_Stu17_Reg_Type option:selected').text() == "學制")
    //       {              
    //           $("#div_Department_Row").hide();
    //       }
    //       else if ($('#ddl_Stu17_Reg_Type option:selected').text() == "學校")
    //       {             
    //           $("#div_Stu17_System_Name_Row").hide();
    //           $("#div_Department_Row").hide();
    //       }      
    //   }
    //);


    //學校名稱異動一覽表
    //$("#UniNameChgList").on("click", function (e) {
    //    e.preventDefault();
    //    $("<div></div>")
    //    .prop("title", "學校名稱異動一覽表")             //Title Name
    //            .appendTo("body")
    //            .wijdialog({
    //                autoOpen: true,
    //                width: 550,                         //Window width
    //                height: 500,                        //Window height                        
    //                position: [(window.screen.width - 550) / 2, (window.screen.height - 500) / 2],
    //                //height: 500,                        //Window height
    //                //width: 800,                         //Window width
    //                //position: [1010, 335],              //X,Y
    //                captionButtons:
    //                {
    //                    pin: { visible: false },       //圖釘鈕
    //                    toggle: { visible: false },    //折疊鈕
    //                    refresh: { visible: false },   //更新鈕
    //                    minimize: { visible: true },   //最小化鈕
    //                    maximize: { visible: true }    //最大化鈕
    //                },
    //                close: function () {
    //                    $(this).remove()
    //                }
    //            })
    //            .load(this.href);
    //});


});