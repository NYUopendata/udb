function popupForSchool() {
    $("#popupSchool").wijpopup('show', { my: 'left top', at: 'left bottom', collision: 'none none', of: $('#ddlSchool') });
}

function popupForClass() {
    $("#popupClass").wijpopup('show', { my: 'left top', at: 'left bottom', collision: 'none none', of: $('#ddlClass') });
}
$(document).ready(function () {
    //套用wij樣式
    //$(":input[type='checkbox']").wijcheckbox();
    //$(":input[type='text']").wijtextbox();
    $(":input[type='button']").button();
    $("#popupSchool").wijpopup({
        autoHide: true,
        showEffect: 'blind',
        hideEffect: 'blind'
    });
    $("#popupClass").wijpopup({
        autoHide: true,
        showEffect: 'blind',
        hideEffect: 'blind'
    });

    //建立樹狀選單
    CreatTreeView();

    //    expandTreee();
    //chkComboSchoolClassName();

    CheckSchoolList();

    //CountSchool();
    ButtonBind();

    $('#UnivertyTypeid').change(function () {
        GetSchool()
    });
});
//建立樹狀選單
function CreatTreeView() {
    var tv = $("#tree").wijtree({
        showCheckBoxes: true,
        nodeCheckChanged: function (e, data) {
            SelTreeView();
        }
    });
}
//檢查樹狀選單勾選情形
function SelTreeView() {
    //alert('bang');
    var output;
    var i = 0;
    output = $("#tree").wijtree("getCheckedNodes");
    $.each(output, function (index, elem) {
        if ($(elem).val() != 0) {
            i++;
        }
    });

    if (i > 0) {
        $('#inputclass').html(' 你已選了' + i + '個學類 ');
    }
    else {
        $('#inputclass').html(' ---請選擇學類--- ');
    }
}

//檢查選了幾間學校
function CountSchool() {
    var falg = 0;
    $('input:checkbox:checked[name="CheckSchool"]').each(function () {
        if ($(this).prop("checked")) {
            falg += 1;
            //return false;
        }
    })
    if (falg > 0) {
        $('#inputText').html(' 你已選了' + falg + '間學校 ');
    }
    else {
        $('#inputText').html(' ---請選擇學校--- ');
    }
}
//全選、取消全選
function ButtonBind() {
    $('input:button[value="全選"]').on("click", function () {
        $(this).each(function () {
            $(this).next().next().find('input').each(function () {
                $(this).prop("checked", true);
                //勾選wijcheckbox
                //$(this).wijcheckbox("option", "checked", true);
            });
        });
        CountSchool();
    })

    $('input:button[value="取消"]').on("click", function () {
        $(this).each(function () {
            $(this).next().find('input').each(function () {
                $(this).prop("checked", false);
                //取消勾選wijcheckbox
                //$(this).wijcheckbox("option", "checked", false);
            });
        });
        CountSchool();
    })
}
//判斷學校清單的子標題是否為空
function CheckSchoolList() {
    $("#popupSchool .album-list").each(function () {
        if ($(this).find('input').length == 0) {
            $(this).parents('.box36').hide();
        }
    });
}

function chkall(judge) {
    //$('#loading-pane').show();

    if (judge == '1') {
        var cbxKind = [];
        var cbxType = [];
        $('input:checkbox:checked[name="BUILD_TYPE"]').each(function (i) {
            cbxKind[i] = this.value;
        });

        $('input:checkbox:checked[name="UNIVERSITY_TYPE"]').each(function (i) {
            cbxType[i] = this.value;
        });
        var collection = {
            BUILD_TYPE: cbxKind,
            UNIVERSITY_TYPE: cbxType,
        };
        $.ajax({
            url: 'GenerateCollection',
            contentType: "application/json; charset=utf-8",
            data: JSON.stringify(collection),
            type: "POST",
            traditional: true,
            async: false,
            success: function (htmlVal) {//執行成功的話
                //置換<div >裡的文字
                $('#popupSchool').html(htmlVal);
                CheckSchoolList();
            },
            error: function () {
                //$('#loading-pane').hide();
            }
        });

        CountSchool();
    }

    //全選按鈕綁定事件
    ButtonBind();
}

function ChangeArea()
{
    var cbxKind = [];
    var cbxType = [];
    var collection = {
        Area: $("#Area").val()
    };
    $.ajax({
        url: 'GenerateArea',
        contentType: "application/json; charset=utf-8",
        data: JSON.stringify(collection),
        type: "POST",
        traditional: true,
        async: false,
        success: function (htmlVal) {//執行成功的話
            //置換<div >裡的文字
            $('#CityList').html(htmlVal);
        },
        error: function () {
            //$('#loading-pane').hide();
        }
    });
}