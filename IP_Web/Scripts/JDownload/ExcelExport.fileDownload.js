//$(function () {

//    //setup syntax highlighter on all pages
//    SyntaxHighlighter.all();

//    $('a.toggle-source').click(function () {
//        $(this).next().toggle('slow');
//    });
//});

$(function () {
    $(document).on("click", "a.xls", function (e) {
        $('#loading-pane').show();
        $.fileDownload($(this).prop('href'))
             .done(function () { $('#loading-pane').hide(); alert('檔案下載成功！'); })
             .fail(function () { $('#loading-pane').hide(); alert('檔案下載失敗…請重新整理頁面！'); });
        //return false;
        e.preventDefault(); //this is critical to stop the click event which will trigger a normal file download!
    });
});

$(function () {
    $(document).on("click", "a.button_submit", function (e) {
        $('#loading-pane').show();

        var URL = $(this).prop('href');
        var cbxAll = CheckBoxValue();

        if (cbxAll.length != 0)
            URL = URL + '&filterElement=' + cbxAll;

        $.fileDownload(URL, {
            successCallback: function (url) {
                $('#loading-pane').hide(); alert('檔案下載成功！');
            },
            failCallback: function (responseHtml, url, failReason) {
                $('#loading-pane').hide();
                //var convert = decodeURIComponent(failReason);
                alert(failReason);
            }
        });


//        //        $.fileDownload(URL)
//        //             .done(function () { $('#loading-pane').hide(); alert('檔案下載成功！'); })
//        //             .fail(function (responseHtml, url, failReason) {
//        //                 $('#loading-pane').hide();
//        //                 alert('檔案下載失敗…請重新整理頁面！');
//        //             });
//        //return false;
        e.preventDefault(); //this is critical to stop the click event which will trigger a normal file download!
    });
});

function CheckBoxValue() {
    var cbxAll = [];

    $('input:checkbox:checked').each(function (i) {
        if (this.name == "CheckYEAR") {
            cbxAll[i] = "YEAR-" + this.value;
        }
        if (this.name == "CheckSEMESTER") {
            cbxAll[i] = "SEMESTER-" + this.value;
        }
        if (this.name == "CheckKind") {
            cbxAll[i] = "UKIND-" + this.value;
        }
        if (this.name == "CheckType") {
            cbxAll[i] = "UTYPE-" + this.value;
        }
        if (this.name == "CheckSchool") {
            cbxAll[i] = "UNIVERSITY_ID-" + this.value;
        }
        if (this.name == "CheckClassName") {
            cbxAll[i] = "CLASS_ID-" + this.value;
        }
        if (this.name == "CheckGrade") {
            cbxAll[i] = "GRADE-" + this.value;
        }
        if (this.name == "DEP_DET") {
            cbxAll[i] = "DEP_DET_TYPE-" + this.value;
        }
        if (this.name == "CheckFilter1") {
            cbxAll[i] = "FILTER1-" + this.value;
        }
        if (this.name == "CheckFilter2") {
            cbxAll[i] = "FILTER2-" + this.value;
        }
        if (this.name == "CheckFilter3") {
            cbxAll[i] = "FILTER3-" + this.value;
        }
        if (this.name == "CheckFilter4") {
            cbxAll[i] = "FILTER4-" + this.value;
        }
        if (this.name == "CheckFilter5") {
            cbxAll[i] = "FILTER5-" + this.value;
        }
        if (this.name == "CheckNation") {
            cbxAll[i] = "NATION-" + this.value;
        }
        if (this.name == "CheckStaticDNS") {
            cbxAll[i] = "STATIC_DNS-" + this.value;
        }
        if (this.name == "CheckStaticLV") {
            cbxAll[i] = "STATIC_LV-" + this.value;
        }
        if (this.name == "CheckRace") {
            cbxAll[i] = "RACE-" + this.value;
        }
        if (this.name == "CheckDataActive") {
            cbxAll[i] = "ACTIVE-" + this.value;
        }
    });

    return cbxAll;
}