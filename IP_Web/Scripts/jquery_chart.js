$(document).ready(function () {
    $('#loading-pane').show();
    loadChart('/Chart/S1_Chart', 'Line', '');
    loadChart('/Chart/S1_Chart', 'Bar', '');
    loadChart('/Chart/S1_Chart', 'Pie', '');
    loadChart('/Chart/S1_Chart', 'Combine', '');

    $('#loading-pane').hide();

    //For TabPageChart
    ShowHidenWin('#SchoolpopupTab2', 'inputSchoolTab2', 'blanketSchoolTab2', 'ddlSchoolTab2');
    ShowHidenWin('#SchoolpopupTab3', 'inputSchoolTab3', 'blanketSchoolTab3', 'ddlSchoolTab3');
    ShowHidenWin('#SchoolpopupTab4', 'inputSchoolTab4', 'blanketSchoolTab4', 'ddlSchoolTab4');
    ShowHidenWin('#SchoolpopupTab5', 'inputSchoolTab5', 'blanketSchoolTab5', 'ddlSchoolTab5');

    CountSchoolTab2();
    CountSchoolTab3();
    CountSchoolTab4();
    CountSchoolTab5();
})

var schoolCount = 0;
function searchLineChart() {
    var cbxAllForLineChart = [];
    var cbxSchool = [];

    schoolCount = 0;
    $('input:checked').each(function (i) {
        if (this.name == "CheckYearForTab2") {
            cbxAllForLineChart[i] = "year-" + this.value;
        }
        if (this.name == "CheckSemesterForTab2") {
            cbxAllForLineChart[i] = "semester-" + this.value;
        }
        if (this.name == "CheckSchoolForTab2") {
            cbxAllForLineChart[i] = "school-" + this.value;
            schoolCount++;
        }
    });

    if (schoolCount > 12) {
        alert('校數不得超過12間');
        return false;
    }
    loadChart('/Chart/S1_Chart', 'Line', cbxAllForLineChart);
}

function searchBarChart() {
    var cbxAllForBarChart = [];
    var cbxSchool = [];

    schoolCount = 0;
    $('input:checked').each(function (i) {
        if (this.name == "CheckYearForTab3") {
            cbxAllForBarChart[i] = "year-" + this.value;
        }
        if (this.name == "CheckSemesterForTab3") {
            cbxAllForBarChart[i] = "semester-" + this.value;
        }
        if (this.name == "CheckSchoolForTab3") {
            cbxAllForBarChart[i] = "school-" + this.value;
        }
    });

    if (cbxAllForBarChart.length == 0) {
        alert('請選擇查詢條件');
        return false;
    }

    if (schoolCount > 12) {
        alert('校數不得超過12間');
        return false;
    }
    loadChart('/Chart/S1_Chart', 'Bar', cbxAllForBarChart);
}

function searchPieChart() {
    var cbxAllForPieChart = [];

    schoolCount = 0;    
        $('#tab4 input:radio:checked').each(function (i) {
        if (this.name == "CheckYearForTab4") {
            cbxAllForPieChart[i] = "year-" + this.value;
        }
        if (this.name == "CheckSemesterForTab4") {
            cbxAllForPieChart[i] = "semester-" + this.value;
        }
        if (this.name == "CheckSchoolForTab4") {
            cbxAllForPieChart[i] = "school-" + this.value;
        }
    });

    if (cbxAllForPieChart.length == 0) {
        alert('請選擇查詢條件');
        return false;
    }

    if (schoolCount > 12) {
        alert('校數不得超過12間');
        return false;
    }
    loadChart('/Chart/S1_Chart', 'Pie', cbxAllForPieChart);
}

function searchCombineChart() {
    var cbxAllForCombineChart = [];

    schoolCount = 0;
    $('input:checked').each(function (i) {
        if (this.name == "CheckYearForTab5") {
            cbxAllForCombineChart[i] = "year-" + this.value;
        }
        if (this.name == "CheckSemesterForTab5") {
            cbxAllForCombineChart[i] = "semester-" + this.value;
        }
        if (this.name == "CheckSchoolForTab5") {
            cbxAllForCombineChart[i] = "school-" + this.value;
        }
    });

    if (schoolCount > 12) {
        alert('校數不得超過12間');
        return false;
    }
    loadChart('/Chart/S1_Chart', 'Combine', cbxAllForCombineChart);
}


function radioboxcheck() {
    //$('#tab3 input:radio:[name="CheckYearForTab3"]:last').attr("checked", true);
    //$('#tab3 input:radio:[name="CheckSemesterForTab3"]:last').attr("checked", true);

    //$('#tab4 input:radio:[name="CheckYearForTab4"]:last').attr("checked", true);
    //$('#tab4 input:radio:[name="CheckSemesterForTab4"]:last').attr("checked", true);
}

//設定radiobox的checked
function setRadioYear(LastYear) {
    $('#tab3 input:radio[name="CheckYearForTab3"][value=' + LastYear + ']').prop("checked", true);
    $('#tab4 input:radio[name="CheckYearForTab4"][value=' + LastYear + ']').prop("checked", true);
}
function setRadioSemester(LastSemester) {
    $('#tab3 input:radio[name="CheckSemesterForTab3"][value=' + LastSemester + ']').prop("checked", true);
    $('#tab4 input:radio[name="CheckSemesterForTab4"][value=' + LastSemester + ']').prop("checked", true);
}

//用於圖表分析-數校數
function CountSchoolTab2() {
    var falg = 0;
    $('input:checkbox[name="CheckSchoolForTab2"]').each(function () {
        if ($(this).prop("checked")) {
            falg += 1;
            //return false;
        }
    })
    if (falg > 0) {
        $('#inputSchoolTab2').html(' 你已選了' + falg + '間學校 ');

    }
    else {
        $('#inputSchoolTab2').html(' ---請選擇學校--- ');
    }
}
function CountSchoolTab3() {
    var falg = 0;
    $('input:checkbox[name="CheckSchoolForTab3"]').each(function () {
        if ($(this).prop("checked")) {
            falg += 1;
            //return false;
        }
    })
    if (falg > 0) {
        $('#inputSchoolTab3').html(' 你已選了' + falg + '間學校 ');

    }
    else {
        $('#inputSchoolTab3').html(' ---請選擇學校--- ');
    }
}
function CountSchoolTab4() {
    var falg = 0;
    $('input:checkbox[name="CheckSchoolForTab4"]').each(function () {
        if ($(this).prop("checked")) {
            falg += 1;
            //return false;
        }
    })
    if (falg > 0) {
        $('#inputSchoolTab4').html(' 你已選了' + falg + '間學校 ');

    }
    else {
        $('#inputSchoolTab4').html(' ---請選擇學校--- ');
    }
}
function CountSchoolTab5() {
    var falg = 0;
    $('input:checkbox[name="CheckSchoolForTab5"]').each(function () {
        if ($(this).prop("checked")) {
            falg += 1;
            //return false;
        }
    })
    if (falg > 0) {
        $('#inputSchoolTab5').html(' 你已選了' + falg + '間學校 ');

    }
    else {
        $('#inputSchoolTab5').html(' ---請選擇學校--- ');
    }
}

function cancelSchoolTab2() {
    $('input:button[value="取消勾選學校"]').live("click", function () {
        $(this).each(function () {
            $(this).next().find('input').each(function () {
                $(this).prop("checked", false);
            });

        });
        CountSchoolTab2();
    })
}
function cancelSchoolTab3() {
    $('input:button[value="取消勾選學校"]').live("click", function () {
        $(this).each(function () {
            $(this).next().find('input').each(function () {
                $(this).prop("checked", false);
            });

        });
        CountSchoolTab3();
    })
}
function cancelSchoolTab4() {
    $('input:button[value="取消勾選學校"]').live("click", function () {
        $(this).each(function () {
            $(this).next().find('input').each(function () {
                $(this).prop("checked", false);
            });

        });
        CountSchoolTab4();
    })
}
function cancelSchoolTab5() {
    $('input:button[value="取消勾選學校"]').live("click", function () {
        $(this).each(function () {
            $(this).next().find('input').each(function () {
                $(this).prop("checked", false);
            });

        });
        CountSchoolTab5();
    })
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