//分頁Ajax
function AjaxPaging(Filter) {
    //page = page.split("&");
    //var pageSize = $("#pageSize").val();
    //var Filter = $("#Collection").val();
    //var FormName = $("#FormName").val();

    $.ajax({
        url: '/Query/StaticPager',
        data: Filter,
        contentType: "application/json; charset=utf-8",
        datatype:"json",
        type: "POST",
        traditional: true,
        async: false,
        success: function (htmlVal) {//執行成功的話
            //置換<div >裡的文字
            $('#grid').html(htmlVal);
            GeneratePage(Filter);
        },

        error: function(xhr, status, error) {
            // Display a generic error for now.
        alert("AJAX Error!");
    }
    });

    //$.ajax({
    //    url: '/Query/StaticPager',
    //    data: {
    //        QueryForm:FormName,
    //        Pagesize: pageSize,
    //        Page: page[1],
    //        Filter: JSON.stringify(Filter),
    //    },
    //    type: "POST",
    //    traditional: true,
    //    async: false,
    //    success: function (htmlVal) {//執行成功的話
    //        //置換<div >裡的文字
    //        $('#grid').html(htmlVal);
    //        GeneratePage(page[1]);
    //    }
    //});
}
//顯示筆數Ajax
function AjaxPageSize() {
    var Filter = jQuery.parseJSON($("#pageFilter").val());
    Filter.Pagesize = $("#pageSize").val();
    Filter.Page = 1;
    $.ajax({
        url: '/Query/StaticPager',
        contentType: "application/json; charset=utf-8",
        datatype: "json",
        data: JSON.stringify(Filter),
        type: "POST",
        traditional: true,
        async: false,
        success: function (htmlVal) {//執行成功的話
            //置換<div >裡的文字
            $('#grid').html(htmlVal);
            GeneratePage(JSON.stringify(Filter));
        },
        error: function(xhr, status, error) {
            // Display a generic error for now.
        alert("AJAX Error!");
    }
    });

    //var pageSize = $("#pageSize").val();
    //var Filter = $("#Filter").val();
    //var FormName = $("#FormName").val();
    //$.ajax({
    //    url: '/Query/StaticPager',
    //    data: {
    //        QueryForm: FormName,
    //        PageSize: pageSize,
    //        Page: 1,
    //        Filter: Filter,
    //    },
    //    type: "POST",
    //    traditional: true,
    //    async: false,
    //    success: function (htmlVal) {//執行成功的話
    //        //置換<div >裡的文字
    //        $('#grid').html(htmlVal);
    //        GeneratePage(1);
    //    }
    //});
}
///更新分頁
function GeneratePage(Filter) {
    $.ajax({
        url: '/Query/GeneratePage',
        contentType: "application/json; charset=utf-8",
        datatype: "json",
        data: Filter,
        type: "POST",
        traditional: true,
        async: false,
        success: function (htmlVal) {//執行成功的話
            //置換<div >裡的文字
            $('.Pager').html(htmlVal);
        },
        error: function(xhr, status, error) {
            // Display a generic error for now.
        alert("AJAX Error!");
    }
    });

    //var pageSize = $("#pageSize").val();
    //var Totalcount = $("#Totalcount").val();
    //$.ajax({
    //    url: '/Query/GeneratePage',
    //    data: {
    //        PageSize: pageSize,
    //        Page: page,
    //        Totalcount: Totalcount,
    //    },
    //    type: "POST",
    //    traditional: true,
    //    async: false,
    //    success: function (htmlVal) {//執行成功的話
    //        //置換<div >裡的文字
    //        $('.Pager').html(htmlVal);
    //    }
    //});
}