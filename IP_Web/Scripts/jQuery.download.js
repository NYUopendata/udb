////Export Excel & Loading
function eeajax(data) {
    //開啟匯出檔案loading
    $('#loading-pane').show();
    //測試瀏覽器是否為chorme
    $.browser.chrome = /chrome/.test(navigator.userAgent.toLowerCase());

    if ($.browser.msie) {
        //啟動匯出檔案，關閉loading(For IE)

        var inputs = "";


        $.each(data.split('&'), function () {
            var pair = this.split('=');
            inputs += "<input type='hidden' name='" + pair[0] + "' value='" + pair[1] + "' />";
        });

        //var frame = document.getElementById("if4").contentWindow.document;

        var iframe = document.createElement("iframe");
        iframe.style.display = "none";
        document.body.appendChild(iframe);

        var frame = iframe.contentWindow.document;

        frame.writeln("<form id='form1' action='/StatisticClass/Export' method='post'>" + inputs + "</form>");
        frame.getElementById("form1").submit();
        $(frame).one("readystatechange", function () {
            if (document.readyState == "complete") {
                $('#loading-pane').hide();
            }
            else {
                alert('error');
                $('#loading-pane').hide();
            }
        });
    }
    else if ($.browser.mozilla || $.browser.chrome) {
        //啟動匯出檔案，關閉loading(For FireFox)

        var iframe = document.createElement("iframe");
        iframe.style.display = "none";
        iframe.src = "/StatisticClass/Export?" + data;

        document.body.appendChild(iframe);


        if (iframe.attachEvent) {
            iframe.attachEvent("onload", function () {
                $('#loading-pane').hide();
            });
        } else {
            iframe.onload = function () {
                $('#loading-pane').hide();
            };
        }
    }

}