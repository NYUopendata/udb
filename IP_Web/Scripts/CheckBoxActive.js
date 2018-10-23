$(document).ready(function () {
    $("input:checkbox").attr("disabled", true);        
    $('input:button[value="全選"]').attr("disabled", true);
    $('input:button[value="取消"]').attr("disabled", true);
    $('input:checkbox[name="CheckBoxActive"]').attr("disabled", false);
    $('input:checkbox[name="CheckYEAR"]').attr("disabled", false);    
});

function ActiveCheckBox() {
    $('input:checkbox[name="CheckBoxActive"]').each(function () {
        if (this.checked == false) {
            $(this).val("0");
            $(this).parent().next().next().find('input').each(function () {
                $(this).attr("checked", false);
                $(this).attr("disabled", true);                
            });
            //            $(this).parent().next().next().find('input').each(function () {
            //                $(this).attr("checked", false);
            //                $(this).attr("disabled", true);
            //            });
        } else {
            $(this).val("1");
            $(this).parent().next().next().find('input').each(function () {
                $(this).attr("checked", false);
                $(this).attr("disabled", false);
                //$(this).closest("td").css("background-color", "white");                
            });
        }

    });
    //呼叫jquery_checkbox的方法(計算勾了選個checkbox)
    AllCount();
}
