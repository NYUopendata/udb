//以下都是淙寫的
function SearchAjax() {

    var cbxDataIsActive = [];
    var cbxYEAR = [];
    var cbxSMEMSTER = [];
    var cbxKind = [];
    var cbxType = [];
    var cbxSchool = [];
    //var cbxdic = [];
    var cbxClass = [];
    var cbxGrade = [];
    var cbxDepDet = [];
    var cbxState = [];
    var cbxNation = [];
    var cbxRace = [];
    var cbxStaticLV = [];
    var cbxStaticDNS = [];
    var cbxFilter1 = [];
    var cbxFilter2 = [];
    var cbxFilter3 = [];
    var cbxFilter4 = [];
    var cbxFilter5 = [];
    var cbxFilter6 = [];
    var cbxGroupbyCol = [];
    var IsDetailTitle;

    var tableEngName = $('#tableEngName').text();

    $('input:checkbox:checked[name="CheckDataActive"]').each(function (i) {
        cbxDataIsActive[i] = this.value;
    });
    $('input:checkbox:checked[name="CheckFilter1"]').each(function (i) {
        cbxFilter1[i] = this.value;
    });
    $('input:checkbox:checked[name="CheckFilter2"]').each(function (i) {
        cbxFilter2[i] = this.value;
    });
    $('input:checkbox:checked[name="CheckFilter3"]').each(function (i) {
        cbxFilter3[i] = this.value;
    });
    $('input:checkbox:checked[name="CheckFilter4"]').each(function (i) {
        cbxFilter4[i] = this.value;
    });
    $('input:checkbox:checked[name="CheckFilter5"]').each(function (i) {
        cbxFilter5[i] = this.value;
    });
    $('input:checkbox:checked[name="CheckFilter6"]').each(function (i) {
        cbxFilter6[i] = this.value;
    });
    $('input:checkbox:checked[name="CheckYEAR"]').each(function (i) {
        cbxYEAR[i] = this.value;
    });
    $('input:checkbox:checked[name="CheckSEMESTER"]').each(function (i) {
        cbxSMEMSTER[i] = this.value;
    });
    $('input:checkbox:checked[name="CheckKind"]').each(function (i) {
        cbxKind[i] = this.value;
    });
    $('input:checkbox:checked[name="CheckType"]').each(function (i) {
        cbxType[i] = this.value;
    });
    $('input:checkbox:checked[name="CheckSchool"]').each(function (i) {
        cbxSchool[i] = this.value;
    });
    //    $('input:checkbox:checked[name="CheckDic"]').each(function (i) {
    //        cbxdic[i] = this.value;
    //    });
    $('input:checkbox:checked[name="CheckClassName"]').each(function (i) {
        cbxClass[i] = this.value;
    });
    $('input:checkbox:checked[name="CheckState"]').each(function (i) {
        cbxState[i] = this.value;
    });
    $('input:checkbox:checked[name="CheckNation"]').each(function (i) {
        cbxNation[i] = this.value;
    });
    $('input:checkbox:checked[name="CheckGrade"]').each(function (i) {
        cbxGrade[i] = this.value;
    });
    $('input:checkbox:checked[name="DEP_DET"]').each(function (i) {
        cbxDepDet[i] = this.value;
    });
    $('input:checkbox:checked[name="CheckRace"]').each(function (i) {
        cbxRace[i] = this.value;
    });
    $('input:checkbox:checked[name="CheckStaticLV"]').each(function (i) {
        cbxStaticLV[i] = this.value;
    });
    $('input:checkbox:checked[name="CheckStaticDNS"]').each(function (i) {
        cbxStaticDNS[i] = this.value;
    });
    $('input:checkbox[name="CheckBoxActive"]').each(function (i) {
        cbxGroupbyCol[i] = this.value;
    });


    $('#loading-pane').show();

    $.ajax({
        url: 'AjaxStatic',
        data: {
            tableEngName: tableEngName,
            CheckDataActive: cbxDataIsActive,
            CheckYEAR: cbxYEAR,
            CheckSEMESTER: cbxSMEMSTER,
            CheckKind: cbxKind,
            CheckType: cbxType,
            CheckSchool: cbxSchool,
            //Checkdic: cbxdic,
            CheckClassName: cbxClass,
            CheckGrade: cbxGrade,
            CheckDEP_DET: cbxDepDet,
            CheckState: cbxState,
            CheckNation: cbxNation,
            CheckRace: cbxRace,
            CheckStaticLV: cbxStaticLV,
            CheckStaticDNS: cbxStaticDNS,
            CheckFilter1: cbxFilter1,
            CheckFilter2: cbxFilter2,
            CheckFilter3: cbxFilter3,
            CheckFilter4: cbxFilter4,
            CheckFilter5: cbxFilter5,
            CheckFilter6: cbxFilter6,
            CheckGroupby: cbxGroupbyCol
        },
        type: "POST",
        traditional: true,
        async: true,
        success: function (htmlVal) {//執行成功的話
            //置換<div >裡的文字
            $('#ResultStatic').html(htmlVal);
            TableRowSpan();
            //$('#grid').css('display', 'none');            
            $('#loading-pane').hide();
        },
        error: function () {
            alert('資料查詢失敗…請重新整理頁面');
            $('#ResultStatic').empty();
            $('#loading-pane').hide();
        }
    });

    AllCount();
}
//合併「研究類 31.大學校院推動創新育成及技術移轉績效表(3月)」的table
function TableRowSpan() {

    $('#research31').rowspan(20, 3);
    $('#research31').rowspan(19, 3);
    $('#research31').rowspan(18, 3);
    $('#research31').rowspan(17, 3);
    $('#research31').rowspan(14, 3);
    $('#research31').rowspan(13, 3);
    $('#research31').rowspan(12, 3);
    $('#research31').rowspan(11, 3);
    $('#research31').rowspan(10, 3);
    $('#research31').rowspan(9, 3);
    $('#research31').rowspan(8, 3);
    $('#research31').rowspan(7, 3);
    $('#research31').rowspan(6, 3);
    $('#research31').rowspan(5, 3);
    $('#research31').rowspan(4, 3);
    $('#research31').rowspan(3);

    $('#research31').rowspan(0, 3);
    $('#research31').rowspan(2, 3);
    $('#research31').rowspan(1, 3);

}

//分頁Ajax
function AjaxPaging(page) {
    page = page.split("&");
    var pageSize = $("#pageSize").val();

    $.ajax({
        url: 'StaticPager',
        data: {
            tableEngName: page[0],
            page: page[1],
            pageSize: pageSize
        },
        type: "POST",
        traditional: true,
        async: true,
        success: function (htmlVal) {//執行成功的話
            //置換<div >裡的文字
            $('#ResultStatic').html(htmlVal);
            TableRowSpan();
        }
    });
}
//顯示筆數Ajax
function AjaxPageSize() {
    var tableEngName = $('#tableEngName').text();
    var pageSize = $("#pageSize").val();
    $.ajax({
        url: 'StaticPager',
        data: {
            tableEngName: tableEngName,
            pageSize: pageSize,
            page: 1
        },
        type: "POST",
        traditional: true,
        async: true,
        success: function (htmlVal) {//執行成功的話
            //置換<div >裡的文字
            $('#ResultStatic').html(htmlVal);
            TableRowSpan();
        }
    });
}

function bbajax(Method) {

    var cbxYEAR = [];
    var cbxSMEMSTER = [];
    var cbxKind = [];
    var cbxType = [];
    var cbxSchool = [];
    var cbxdic = [];
    var cbxClass = [];
    var cbxGrade = [];
    var cbxDepDet = [];
    var cbxNation = [];
    var cbxPosition = [];
    var cbxRank = [];
    var cbxHK = [];
    var cbxStudyType = [];
    var cbxCEFB1 = [];
    var cbxRace = [];
    var cbxStudentStatus = [];
    var cbxState = [];
    var cbxDegree = [];
    var cbxDateType = [];
    var cbxTArea = [];
    var cbxProff = [];
    var cbxGender = [];
    var cbxIsRace = [];
    var cbxStaticLV = [];
    var cbxStaticDNS = [];
    var cbxAbroadKind = [];
    var cbxLicense = [];
    var cbxProjectType = [];
    var IsDetailTitle;


    $('input:checkbox:checked[name="CheckYEAR"]').each(function (i) {
        cbxYEAR[i] = this.value;
    });
    $('input:checkbox:checked[name="CheckSEMESTER"]').each(function (i) {
        cbxSMEMSTER[i] = this.value;
    });
    $('input:checkbox:checked[name="CheckKind"]').each(function (i) {
        cbxKind[i] = this.value;
    });
    $('input:checkbox:checked[name="CheckType"]').each(function (i) {
        cbxType[i] = this.value;
    });
    $('input:checkbox:checked[name="CheckSchool"]').each(function (i) {
        cbxSchool[i] = this.value;
    });
    $('input:checkbox:checked[name="CheckDic"]').each(function (i) {
        cbxdic[i] = this.value;
    });
    $('input:checkbox:checked[name="CheckClassName"]').each(function (i) {
        cbxClass[i] = this.value;
    });
    $('input:checkbox:checked[name="CheckNation"]').each(function (i) {
        cbxNation[i] = this.value;
    });
    $('input:checkbox:checked[name="CheckGrade"]').each(function (i) {
        cbxGrade[i] = this.value;
    });
    $('input:checkbox:checked[name="DEP_DET"]').each(function (i) {
        cbxDepDet[i] = this.value;
    });
    $('input:checkbox:checked[name="CheckPosition"]').each(function (i) {
        cbxPosition[i] = this.value;
    });
    $('input:checkbox:checked[name="CheckRank"]').each(function (i) {
        cbxRank[i] = this.value;
    });
    $('input:checkbox:checked[name="CheckHKNation"]').each(function (i) {
        cbxHK[i] = this.value;
    });
    $('input:checkbox:checked[name="CheckStudyType"]').each(function (i) {
        cbxStudyType[i] = this.value;
    });
    $('input:checkbox:checked[name="CheckCEFB1"]').each(function (i) {
        cbxCEFB1[i] = this.value;
    });
    $('input:checkbox:checked[name="CheckRace"]').each(function (i) {
        cbxRace[i] = this.value;
    });
    $('input:checkbox:checked[name="CheckStudentStatus"]').each(function (i) {
        cbxStudentStatus[i] = this.value;
    });
    $('input:checkbox:checked[name="CheckState"]').each(function (i) {
        cbxState[i] = this.value;
    });
    $('input:checkbox:checked[name="CheckDegree"]').each(function (i) {
        cbxDegree[i] = this.value;
    });
    $('input:checkbox:checked[name="CheckDateType"]').each(function (i) {
        cbxDateType[i] = this.value;
    });
    $('input:checkbox:checked[name="CheckTArea"]').each(function (i) {
        cbxTArea[i] = this.value;
    });
    $('input:checkbox:checked[name="CheckProof"]').each(function (i) {
        cbxProff[i] = this.value;
    });
    $('input:checkbox:checked[name="CheckGender"]').each(function (i) {
        cbxGender[i] = this.value;
    });
    $('input:checkbox:checked[name="CheckIsRace"]').each(function (i) {
        cbxIsRace[i] = this.value;
    });
    $('input:checkbox:checked[name="CheckStaticLV"]').each(function (i) {
        cbxStaticLV[i] = this.value;
    });
    $('input:checkbox:checked[name="CheckStaticDNS"]').each(function (i) {
        cbxStaticDNS[i] = this.value;
    });
    $('input:checkbox:checked[name="CheckAbroadKind"]').each(function (i) {
        cbxAbroadKind[i] = this.value;
    });
    $('input:checkbox:checked[name="CheckLicense"]').each(function (i) {
        cbxLicense[i] = this.value;
    });
    $('input:checkbox:checked[name="CheckProjectType"]').each(function (i) {
        cbxProjectType[i] = this.value;
    });


    IsDetailTitle = $('#IsDetailTitle').val();

    $('#loading-pane').show();

    $.ajax({
        url: Method,
        data: {
            CheckYEAR: cbxYEAR,
            CheckSEMESTER: cbxSMEMSTER,
            CheckKind: cbxKind,
            CheckType: cbxType,
            CheckSchool: cbxSchool,
            Checkdic: cbxdic,
            CheckClassName: cbxClass,
            CheckGrade: cbxGrade,
            CheckDEP_DET: cbxDepDet,
            CheckNation: cbxNation,
            CheckPosition: cbxPosition,
            CheckRank: cbxRank,
            IsDetailTitle: IsDetailTitle,
            CheckHKNation: cbxHK,
            CheckStudyType: cbxStudyType,
            CheckCEFB1: cbxCEFB1,
            CheckRace: cbxRace,
            CheckStudentStatus: cbxStudentStatus,
            CheckState: cbxState,
            CheckDegree: cbxDegree,
            CheckDateType: cbxDateType,
            CheckTArea: cbxTArea,
            CheckProof: cbxProff,
            CheckGender: cbxGender,
            CheckIsRace: cbxIsRace,
            CheckStaticLV: cbxStaticLV,
            CheckStaticDNS: cbxStaticDNS,
            CheckAbroadKind: cbxAbroadKind,
            CheckLicense: cbxLicense,
            CheckProject: cbxProjectType
        },
        type: "POST",
        traditional: true,
        async: true,
        success: function (htmlVal) {//執行成功的話
            //置換<div >裡的文字
            $('#ResultStudent01').html(htmlVal)
            //$('#grid').css('display', 'none');
            $('#loading-pane').hide();
        }
    });

    //    setTimeout(function () {
    //        $('#loading-pane').hide();
    //    }, 1000);   




    //$("#img_Loader").css("display", "none");
    //close_fullwindow();

    //$('div input').each(function () { $(this).attr("checked", false); });
    AllCount();
}
function Export(Method, Tempdataname, FileName) {
    $.ajax({
        url: Method,
        data: {
            Tempdataname: Tempdataname,
            FileName: FileName
        },
        type: "POST",
        traditional: true,
        async: false,
        success: function (htmlVal) {//執行成功的話
            //置換<div >裡的文字
        }
    });
}

//處理ComboBox的連動
function chkall(judge) {

    //$("#img_Loader").css("display", "block");
    //show_fullwindow();

    if (judge == '1') {
        var cbxKind = [];
        var cbxType = [];
        var cbxYEAR = [];
        var cbxSMEMSTER = [];
        var tableEngName = $('#tableEngName').text();

        $('input:checkbox:checked[name="CheckKind"]').each(function (i) {
            cbxKind[i] = this.value;

        });

        $('input:checkbox:checked[name="CheckType"]').each(function (i) {
            cbxType[i] = this.value;
        });
        $('input:checkbox:checked[name="CheckYEAR"]').each(function (i) {
            cbxYEAR[i] = this.value;
        });
        $('input:checkbox:checked[name="CheckSEMESTER"]').each(function (i) {
            cbxSMEMSTER[i] = this.value;
        });
        $("#PreTable").hide()
        if (cbxKind.length == 0) {
            $("#PreKind").hide()
        }
        else {
            $("#PreKind").show()
            $("#PreTable").show()
        }
        if (cbxType.length == 0) {
            $("#PreType").hide()
        }
        else {
            $("#PreType").show()
            $("#PreTable").show()
        }
        if (cbxYEAR.length == 0) {
            $("#PreYear").hide()
        }
        else {
            $("#PreYear").show()
            $("#PreTable").show()
        }


        //        if (cbxType.length == 0) {
        //            cbxType = null;
        //        }

        $.ajax({
            url: 'CheckBoxListSchool',
            data: {
                tableEngName: tableEngName,
                UNIVERSITY_KIND: cbxKind,
                UNIVERSITY_TYPE: cbxType,
                CheckYEAR: cbxYEAR,
                CheckSEMESTER: cbxSMEMSTER
            },
            type: "POST",
            traditional: true,
            async: false,
            success: function (htmlVal) {//執行成功的話
                //置換<div >裡的文字
                $('#divSchool').html(htmlVal);
                $("#img_Loader").css("display", "none");
                //close_fullwindow();
                CheckSchoolList();
            },
            error: function () {
                //$("#img_Loader").css("display", "none");
                //close_fullwindow();
            }
        });

        //        $('div input').each(function () { $(this).attr("checked", false); });
        AllCount();
    }

    if (judge == '2') {
        var cbxClass = [];

        $('input:checkbox:checked[name="CheckDic"]').each(function (i) {
            cbxClass[i] = this.value;
        });
        Countgate();

        $.ajax({
            url: 'CheckBoxListClassName',
            data: {
                dis_ID: cbxClass
            },
            type: "POST",
            traditional: true,
            async: false,
            success: function (htmlVal) {//執行成功的話
                //置換<div >裡的文字
                $('#divclass').html(htmlVal);
                $("#img_Loader").css("display", "none");
                close_fullwindow();
                CheckClassNameList();
            },
            error: function () {
                $("#img_Loader").css("display", "none");
                close_fullwindow();
            }
        });

        AllCount();
    }

    if (judge == '3') {
        var cbxState = [];        
        var tableEngName = $('#tableEngName').text();

        $('input:checkbox:checked[name="CheckState"]').each(function (i) {
            cbxState[i] = this.value;

        });
        
        $.ajax({
            url: 'CheckBoxListNation',
            data: {
                tableEngName: tableEngName,
                STATE: cbxState                
            },
            type: "POST",
            traditional: true,
            async: false,
            success: function (htmlVal) {//執行成功的話
                //置換<div >裡的文字
                $('#divNation').html(htmlVal);
                $("#img_Loader").css("display", "none");
                CheckStateList();
            },
            error: function () {                
            }
        });

        AllCount();
    }
}

//判斷學校清單的子標題是否為空
function CheckSchoolList() {
    $("#divSchool .album-list").each(function () {
        if ($(this).find('input').length == 0) {
            $(this).parents('.box36').hide();
        }
    });
}

//判斷國別清單-子標題(EX:亞洲)是否為空
function CheckStateList() {
    $("#divNation .album-list").each(function () {
        if ($(this).find('input').length == 0) {
            $(this).parents('.box36').hide();
        }
    });
}

//判斷學類清單的子標題是否為空
function CheckClassNameList() {
    $("#divclass .album-list").each(function () {

        if ($(this).find('input').length == 0) {
            $(this).parents('#Li1').hide();
        }
    });
}

//檢查選了幾間學校
function CountSchool() {
    var falg = 0;
    $('input:checkbox[name="CheckSchool"]').each(function () {
        if ($(this).prop("checked")) {
            falg += 1;
            //return false;
        }
    })
    if (falg > 0) {
        $('#inputSchool').html(' 你已選了' + falg + '間學校 ');

    }
    else {
        $('#inputSchool').html(' ---請選擇學校--- ');
    }
    CountPreColumns();
}

//檢查選了幾間頂尖大學
function CountTopSchool() {
    var falg = 0;
    $('input:checkbox[name="CheckSchool"]').each(function () {
        if ($(this).prop("checked")) {
            falg += 1;
            //return false;
        }
    })
    if (falg > 0) {
        $('#inputTopSchool').html(' 你已選了' + falg + '間學校 ');

    }
    else {
        $('#inputTopSchool').html(' --請選擇頂尖大學-- ');
    }
}

//檢查選了幾個學門
function Countgate() {
    var falg = 0;
    $('input:checkbox[name="CheckDic"]').each(function () {
        if ($(this).prop("checked")) {
            falg += 1;
            //return false;
            $('#inputgate').html(' 你已選了' + falg + '個學門 ');
        }
    })
    if (falg > 0) {
        $('#inputgate').html(' 你已選了' + falg + '個學門 ');
    }
    else {
        $('#inputgate').html(' ---請選擇學門--- ');
    }
}

//檢查選了幾個學類
function CountClass() {
    var falg = 0;

    //var len = 0;

    $('input:checkbox[name="CheckClassName"]').each(function () {
        if ($(this).prop("checked")) {
            falg += 1;

            var len = $(this).parent().parent().children().length;
            var chkNO = 0;

            $(this).parent().parent().children().find('input').each(function () {

                if ($(this).prop("checked")) {
                    chkNO += 1;

                    if (len == chkNO) {
                        $(this).parents(' .collapsable').each(function () {                            
                            $(this).children('input').prop('checked', true);
                        });
                    }
                }                
            })
        }
        else {
            $(this).parents(' .collapsable').each(function () {                
                $(this).children('input').prop('checked', false);
            });            
        }
    })
    if (falg > 0) {
        $('#inputClass').html(' 你已選了' + falg + '個學類 ');
        //檢查textbox(Keyword)的值是否空白，非空白的話，開啟 And/Or 搜尋方式
        var str = $('#Keyword').val();
        str = $.trim(str);
        if (str != '') {
            $('#SelQuery').removeAttr('disabled');            
        }
        else
            $('#SelQuery').prop('disabled', 'disabled');
    }
    else {
        $('#inputClass').html(' ---請選擇學類--- ');
        //取消勾選所有學類時，關閉 And/Or 搜尋方式
        $('#SelQuery').prop('disabled', 'disabled');
    }
}

//檢查選了幾個學制
function Countdet() {
    var falg = 0;
    $('input:checkbox[name="DEP_DET"]').each(function () {
        if ($(this).prop("checked")) {
            falg += 1;
            //return false;
        }
    })
    if (falg > 0) {
        $('#inputDepDet').html(' 你已選了' + falg + '個學制 ');
    }
    else {
        $('#inputDepDet').html(' ---請選擇學制--- ');
    }
    CountPreColumns();
}

//檢查選了幾個年級
function CountGrade() {
    var falg = 0;
    $('input:checkbox[name="CheckGrade"]').each(function () {
        if ($(this).prop("checked")) {
            falg += 1;
            //return false;
        }
    })
    if (falg > 0) {
        $('#inputGrade').html(' 你已選了' + falg + '個年級 ');
    }
    else {
        $('#inputGrade').html(' ---請選擇年級--- ');
    }
}

//檢查選了幾個國家
function CountNation() {
    var falg = 0;
    $('input:checkbox[name="CheckNation"]').each(function () {
        if ($(this).prop("checked")) {
            falg += 1;
            //return false;
        }
    })
    if (falg > 0) {
        $('#inputNation').html(' 你已選了' + falg + '個');
    }
    else {
        $('#inputNation').html(' ---請選擇--- ');
    }
}

//檢查選了幾個洲
function CountState() {
    var falg = 0;
    $('input:checkbox[name="CheckState"]').each(function () {
        if ($(this).prop("checked")) {
            falg += 1;
            //return false;
        }
    })
    if (falg > 0) {
        $('#inputState').html(' 你已選了' + falg + '個洲 ');
    }
    else {
        $('#inputState').html(' ---請選擇洲別--- ');
    }
}


//檢查選了幾個族籍
function CountRace() {
    var falg = 0;
    $('input:checkbox[name="CheckRace"]').each(function () {
        if ($(this).prop("checked")) {
            falg += 1;
            //return false;
        }
    })
    if (falg > 0) {
        $('#inputRace').html(' 你已選了' + falg + '個族籍 ');
    }
    else {
        $('#inputRace').html(' ---請選擇族籍--- ');
    }
}

//檢查選了幾個 統計處等級別
function CountStaticLV() {
    var falg = 0;
    $('input:checkbox[name="CheckStaticLV"]').each(function () {
        if ($(this).prop("checked")) {
            falg += 1;
            //return false;
        }
    })
    if (falg > 0) {
        $('#inputStaticLV').html(' 你已選了' + falg + '個 ');
    }
    else {
        $('#inputStaticLV').html(' ---請選擇--- ');
    }
}

//檢查選了幾個 統計處日夜別
function CountStaticDNS() {
    var falg = 0;
    $('input:checkbox[name="CheckStaticDNS"]').each(function () {
        if ($(this).prop("checked")) {
            falg += 1;
            //return false;
        }
    })
    if (falg > 0) {
        $('#inputStaticDNS').html(' 你已選了' + falg + '個 ');
    }
    else {
        $('#inputStaticDNS').html(' ---請選擇--- ');
    }
}

//檢查選了幾個 學年
function CountYear() {
    var falg = 0;
    $('input:checkbox[name="CheckYEAR"]').each(function () {
        if ($(this).prop("checked")) {
            falg += 1;
            //return false;
        }
    })
    if (falg > 0) {
        $('#inputYear').html(' 你已選了' + falg + '個 ');
    }
    else {
        $('#inputYear').html(' ---請選擇--- ');
    }
    CountPreColumns();
}

//檢查選了幾個 校務類：校區
function CountAreaName() {
    var falg = 0;
    $('input:checkbox[name="CheckAreaName"]').each(function () {
        if ($(this).prop("checked")) {
            falg += 1;
        }
    })
    if (falg > 0) {
        $('#inputAreaName').html(' 你已選了' + falg + '個 ');
    }
    else {
        $('#inputAreaName').html(' ---請選擇--- ');
    }
}

//檢查選了幾個 CheckBoxListG1_1.ascx 下的類別
function CountFilter1() {
    var falg = 0;
    $('input:checkbox[name="CheckFilter1"]').each(function () {
        if ($(this).prop("checked")) {
            falg += 1;
        }
    })
    if (falg > 0) {
        $('#inputCheckBoxG1').html(' 你已選了' + falg + '個 ');
    }
    else {
        $('#inputCheckBoxG1').html(' ---請選擇--- ');
    }
}

function CountFilter2() {
    var falg = 0;
    $('input:checkbox[name="CheckFilter2"]').each(function () {
        if ($(this).prop("checked")) {
            falg += 1;
        }
    })
    if (falg > 0) {
        $('#inputCheckBoxG2').html(' 你已選了' + falg + '個 ');
    }
    else {
        $('#inputCheckBoxG2').html(' ---請選擇--- ');
    }
}

function CountFilter3() {
    var falg = 0;
    $('input:checkbox[name="CheckFilter3"]').each(function () {
        if ($(this).prop("checked")) {
            falg += 1;
        }
    })
    if (falg > 0) {
        $('#inputCheckBoxG3').html(' 你已選了' + falg + '個 ');
    }
    else {
        $('#inputCheckBoxG3').html(' ---請選擇--- ');
    }
}

function CountFilter4() {
    var falg = 0;
    $('input:checkbox[name="CheckFilter4"]').each(function () {
        if ($(this).prop("checked")) {
            falg += 1;
        }
    })
    if (falg > 0) {
        $('#inputCheckBoxG4').html(' 你已選了' + falg + '個 ');
    }
    else {
        $('#inputCheckBoxG4').html(' ---請選擇--- ');
    }
}

function CountFilter5() {
    var falg = 0;
    $('input:checkbox[name="CheckFilter5"]').each(function () {
        if ($(this).prop("checked")) {
            falg += 1;
        }
    })
    if (falg > 0) {
        $('#inputCheckBoxG5').html(' 你已選了' + falg + '個 ');
    }
    else {
        $('#inputCheckBoxG5').html(' ---請選擇--- ');
    }
}

//檢查各大項CheckBox 選了幾個
function AllCount() {
    CountYear();
    CountSchool();
    CountTopSchool();
    Countgate();
    CountClass();
    CountGrade();
    Countdet();
    CountNation();
    CountRace();
    CountState();
    CountStaticLV();
    CountStaticDNS();
    CountAreaName();
    CountFilter1();
    CountFilter2();
    CountFilter3();
    CountFilter4();
    CountFilter5();
    CountPreColumns();
}

function CountPreColumns() {
    var Yearfalg = 0;
    var Kindfalg = 0;
    var Typefalg = 0;
    var Schoolfalg = 0;
    var DepFalg = 0;
    $('input:checkbox:checked[name="CheckYEAR"]').each(function () {
        if ($(this).prop("checked")) {
            Yearfalg += 1;
        }
    })
    if (Yearfalg > 0) {
        $("#PreTable").show()
        $("#PreYear").show()
    }
    else {
        $("#PreYear").hide()
    }

    $('input:checkbox:checked[name="CheckKind"]').each(function (i) {
        if ($(this).prop("checked")) {
            Kindfalg += 1;
        }
    });
    if (Kindfalg > 0) {
        $("#PreTable").show()
        $("#PreKind").show()
    }
    else {
        $("#PreKind").hide()
    }
    $('input:checkbox:checked[name="CheckType"]').each(function (i) {
        if ($(this).prop("checked")) {
            Typefalg += 1;
        }
    });
    if (Typefalg > 0) {
        $("#PreTable").show()
        $("#PreType").show()
    }
    else {
        $("#PreType").hide()
    }
    $('input:checkbox:checked[name="CheckSchool"]').each(function () {
        if ($(this).prop("checked")) {
            Schoolfalg += 1;
        }
    })
    if (Schoolfalg > 0) {
        $("#PreTable").show()
        $("#PreName").show()
    }
    else {
        $("#PreName").hide()
    }
    $('input:checkbox:checked[name="DEP_DET"]').each(function () {
        if ($(this).prop("checked")) {
            DepFalg += 1;
        }
    })
    if (DepFalg > 0) {
        $("#PreTable").show()
        $("#PreDep").show()
    }
    else {
        $("#PreDep").hide()
    }
    if (Yearfalg == 0 & Kindfalg == 0 & Typefalg == 0 & Schoolfalg == 0 & DepFalg == 0) {
        $("#PreTable").hide()
        $("#PreYear").show()
        $("#PreKind").show()
        $("#PreType").show()
        $("#PreName").show()
        $("#PreDep").show()
    }
}

// 顯示覆蓋整頁視窗
function show_fullwindow() {
    var fullobj, tableobj;

    fullobj = document.getElementById("fullwindow");
    if (fullobj != null) {
        fullobj.style.top = "0px";
        fullobj.style.left = "0px";
        fullobj.style.width = document.body.clientWidth + "px";
        fullobj.style.height = document.body.clientHeight + "px";
        fullobj.style.display = "";
    }

    tableobj = document.getElementById("fulltable");
    if (tableobj != null) {
        //tableobj.style.width = document.body.clientWidth + "px";
        tableobj.style.width = "100%";
        tableobj.style.height = document.body.clientHeight + "px";
        tableobj.style.display = "";
    }
}

// 關閉覆蓋整頁的視窗
function close_fullwindow() {
    var fullobj;

    fullobj = document.getElementById("fullwindow");
    if (fullobj != null)
        fullobj.style.display = "none";
}
//全選、取消全選
$(document).on("click", "input:button[value='全選'], input:button[value='全選所有學校']", function () {
    $(this).each(function () {
        $(this).next().next().find('input').each(function () {
            $(this).prop("checked", true);
        });

    });
    AllCount();
})

$(document).on("click", "input:button[value='取消'], input:button[value='取消全選學校']", function () {
    $(this).each(function () {
        $(this).next().find('input').each(function () {
            $(this).prop("checked", false);

            //  if ($(this).parents('input:button[id="GateCan"]')) { chkall('2'); }

        });

    });
    AllCount();
})

//取消所有checkbox
function resetALL() {

    //$('input:button[value="重設篩選條件"]').live("click", function () {
    $('input:checkbox').each(function (i) {
        $(this).prop("checked", false);
    });
    
    chkComboSchoolClassName();
    showTopSchool();
    AllCount();    

}


function selectAll() {
    $('#GateAll').next().next().find('input').each(function () { $(this).prop("checked", true); });

    chkall('2');
    AllCount();
}

function cnacelAll() {
    $('#GateCan').next().find('input').each(function () { $(this).prop("checked", false); });

    chkall('2');
    AllCount();
}

//TreeMenu-學門 全選/取消全選
$(document).on("click", "input:checkbox[name='CheckThreeKind']", function () {
    $(this).each(function () {        
            if (this.checked == true) {
            $(this).next().find('input').each(function () {
                $(this).prop("checked", true);
            });
        }
        else {
            $(this).next().find('input').each(function () {
                $(this).prop("checked", false);
            });
        }
    });
    AllCount();
})

//TreeMenu-學門 全選/取消全選
$(document).on("click", "input:checkbox[name='CheckDic']", function () {
    $(this).each(function () {
        if (this.checked == true) {
            $(this).next().find('input').each(function () {
                $(this).prop("checked", true);
            });
        }
        else {
            $(this).next().find('input').each(function () {
                $(this).prop("checked", false);
            });
        }


    });
    AllCount();
})
//學門/學類TreeMenu的全選
function TreeMenuSelect() {
    $('input:checkbox[name="CheckThreeKind"]').each(function () {
        $(this).prop("checked", true);
    });
    $('input:checkbox[name="CheckDic"]').each(function () {
        $(this).prop("checked", true);
    });
    $('input:checkbox[name="CheckClassName"]').each(function () {
        $(this).prop("checked", true);
    });

    AllCount();
}
function TreeMenuCancel() {
    $('input:checkbox[name="CheckThreeKind"]').each(function () {
        $(this).prop("checked", false);
    });
    $('input:checkbox[name="CheckDic"]').each(function () {
        $(this).prop("checked", false);
    });
    $('input:checkbox[name="CheckClassName"]').each(function () {
        $(this).prop("checked", false);
    });

    AllCount();
}


function toggle(div_id) {
    var el = document.getElementById(div_id);
    if (el.style.display == 'none') { el.style.display = 'block'; }
    else { el.style.display = 'none'; }
}
function blanket_size(popUpDivVar) {
    var popUpDiv = document.getElementById(popUpDivVar);
    popUpDiv.style.top = '0' + 'px'
}
function window_pos(popUpDivVar) {
    var popUpDiv = document.getElementById(popUpDivVar);
    popUpDiv.style.left = '0' + 'px'
}
function popup(windowname, targetname, targetpostioin) {
    blanket_size(targetpostioin);
    window_pos(targetpostioin);
    var el = document.getElementById(targetname);
    if (el.style.display == 'none') { el.style.display = 'block'; }
    //else { el.style.display = 'none'; }
    el = document.getElementById(windowname);
    if (el.style.display == 'none') { el.style.display = 'block'; }
    //else { el.style.display = 'none'; }
}

function popupClose(windowname, targetname) {

    var el = document.getElementById(targetname);
    if (el != null) {
        el.style.display = 'none';
    }
    el = document.getElementById(windowname);
    if (el != null) {
        el.style.display = 'none';
    }
}

//避免點分頁後，連動選單恢復成未連動狀態
function chkComboSchoolClassName() {
    var SecondcbxSchool = [];
    var SecondcbxClass = [];

    $('input:checkbox:checked[name="CheckSchool"]').each(function (i) {
        SecondcbxSchool[i] = this.value;
    });
    //    $('input:checkbox:checked[name="CheckClassName"]').each(function (i) {
    //        SecondcbxClass[i] = this.value;
    //    });

    chkall('1');
    //    chkall('2');

    $('input:checkbox[name="CheckSchool"]').each(function (i) {
        for (x = 0; x < SecondcbxSchool.length; x++) {
            if (this.value == SecondcbxSchool[x]) {
                $(this).prop("checked", true);
            }
        }
    });

}

//隱藏/顯示 彈跳視窗
function ShowHidenWin(element1, element2, element3, element4) {
    var element1_1 = element1.substring(1);

    var $div = $(element1);
    $('body').click(function (e) {
        if ($(e.target).attr('id') == element2) {
            popup(element1_1, element3, element4);
            $(element1).focus();
        }
        else if ($(e.target).parents(element1).length < 1 && $(e.target).attr('id') != element1_1) {
            popupClose(element1_1, element3)
        }
    });
}

$(document).ready(function () {

    chkComboSchoolClassName();

    AllCount();

    ShowHidenWin('#Schoolpopup', 'inputSchool', 'blanketSchool', 'ddlSchool');
    ShowHidenWin('#TopSchoolpopup', 'inputTopSchool', 'blanketTopSchool', 'ddlTopSchool');

    ShowHidenWin('#Classpopup', 'inputClass', 'blanketClass', 'ddlClass');

    ShowHidenWin('#Gradepopup', 'inputGrade', 'blanketGrade', 'ddlGrade');

    ShowHidenWin('#DepDetpopup', 'inputDepDet', 'blanketDepDet', 'ddlDepDet');

    ShowHidenWin('#Nationpopup', 'inputNation', 'blanketNation', 'ddlNation');

    ShowHidenWin('#Racepopup', 'inputRace', 'blanketRace', 'ddlRace');

    ShowHidenWin('#Statepopup', 'inputState', 'blanketState', 'ddlState');

    ShowHidenWin('#StaticLVpopup', 'inputStaticLV', 'blanketStaticLV', 'ddlStaticLV');

    ShowHidenWin('#StaticDNSpopup', 'inputStaticDNS', 'blanketStaticDNS', 'ddlStaticDNS');

    ShowHidenWin('#Yearpopup', 'inputYear', 'blanketYear', 'ddlYear');

    ShowHidenWin('#AreaNamepopup', 'inputAreaName', 'blanketAreaName', 'ddlAreaName');

    ShowHidenWin('#CheckBoxG1popup', 'inputCheckBoxG1', 'blanketCheckBoxG1', 'ddlCheckBoxG1');

    ShowHidenWin('#CheckBoxG2popup', 'inputCheckBoxG2', 'blanketCheckBoxG2', 'ddlCheckBoxG2');

    ShowHidenWin('#CheckBoxG3popup', 'inputCheckBoxG3', 'blanketCheckBoxG3', 'ddlCheckBoxG3');

    ShowHidenWin('#CheckBoxG4popup', 'inputCheckBoxG4', 'blanketCheckBoxG4', 'ddlCheckBoxG4');

    ShowHidenWin('#CheckBoxG5popup', 'inputCheckBoxG5', 'blanketCheckBoxG5', 'ddlCheckBoxG5');
});

//建立樹狀選單
function CreatTreeView() {
    $("#tree").treeview({
        collapsed: true,
        animated: "medium",
        control: "#sidetreecontrol",
        persist: "location"
    });
}

//展開樹狀之父節點(避免網頁重整時，使用者找不到已勾選的子節點)
function expandTreee() {
    $('input:checkbox[name="CheckDic"]:not(:checked)').each(function () {
        $(this).next().find('input:checkbox:checked[name="CheckClassName"]').each(function () {
            $(this).parents(' .expandable').each(function () {
                $(this).attr('class', 'collapsable');
                $(this).children('div').attr('class', 'hitarea collapsable-hitarea');
                $(this).children('ul').show();
            });

            //            $(this).parents('ul .album-list').each(function () {
            //                $(this).css('display', 'block');
            //            });
        })
    })
}
//呈現頂尖大學的清單
function showTopSchool() {
    $('input:checkbox:not([name="CheckTopSchool"],[name="CheckYEAR"],[name="CheckSEMESTER"])').each(function (i) {
        $(this).prop("checked", false);
    });

    $('input:checkbox[name="CheckTopSchool"]').each(function () {
        if ($(this).prop("checked")) {
            $('#ddlSchool').hide();
            $('#ddlTopSchool').show();
            $('input:checkbox[name="CheckKind"]').prop("disabled", "disabled");
            $('input:checkbox[name="CheckType"]').prop("disabled", "disabled");

            $('#TopSchoolSelectAll').each(function () {
                $(this).next().next().find('input').each(function () {
                    $(this).prop("checked", true);
                });
            });

        } else {
            $('#ddlSchool').show();
            $('#ddlTopSchool').hide();
            $('input:checkbox[name="CheckKind"]').removeAttr("disabled");
            $('input:checkbox[name="CheckType"]').removeAttr("disabled");
        }
    })
    AllCount();
}