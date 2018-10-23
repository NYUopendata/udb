$(function () {

    //	        $('a.modalDlg').live("click", function (event) { loadDialog(this, event, '#customerInfo'); });
    $('a.abookModal').live("click", function (event) { loadDialog(this, event, '#Container'); });
//    $('a.abookCreate').live("click", function (event) { addItem(this, event, '#Container'); });

}); /* end document.ready() */
function displayError(message, status) {
    var $dialog = $(message);
    $dialog
                .dialog({
                    modal: true,
                    title: status + ' Error',
                    buttons: {
                        Ok: function () {
                            $(this).dialog("close");
                        }
                    }
                });
    return false;
};

function loadDialog(tag, event, target) {
    event.preventDefault();
    var $loading = $('<img src="../../Content/images/ajaxLoading.gif" alt="loading" class="ui-loading-icon">');
    var $url = $(tag).attr('href');
    var $title = $(tag).attr('title');
    var $dialog = $('<div></div>');
    $dialog.empty();
    $dialog
        
            .append($loading)
            .load($url)
              
		    .dialog({
		        autoOpen: false
			    , title: $title
			    , width: 500
                , modal: true
			    , minHeight: 200
                , show: 'fade'
                , hide: 'fade'
		    });

    $dialog.dialog("option", "buttons", {
        "Cancel": function () {
            $(this).dialog("close");
            $(this).empty();
        },
        "Submit": function () {
            var dlg = $(this);
            $.ajax({
                url: $url,
                type: 'POST',
                data: $("#target").serialize(),
                success: function (response) {
                    $(target).html(response);
                    dlg.dialog('close');
                    dlg.empty();
                    $("#ajaxResult").hide().html('Record saved').fadeIn(300, function () {
                        var e = this;
                        setTimeout(function () { $(e).fadeOut(400); }, 2500);
                    });
                },
                error: function (xhr) {
                    if (xhr.status == 400)
                        dlg.html(xhr.responseText, xhr.status);     /* display validation errors in edit dialog */
                    else
                        displayError(xhr.responseText, xhr.status); /* display other errors in separate dialog */

                }
            });
        }
    });

    $dialog.dialog('open');
};


function addItem(tag, event, target) {
    event.preventDefault();
    var $url = $(tag).attr('href');
    var $title = $(tag).attr('title');
    var $dialog = $('<div></div>');
    $dialog.empty();
    $dialog
            .load($url)
			.dialog({
			    autoOpen: true
				, title: $title
				, width: 500
				, minHeight: 200
                , show: 'fade'
                , hide: 'fade'
			});

    $dialog.dialog("option", "buttons", {
        "Cancel": function () {
            $(this).dialog("close");
            $(this).empty();
        },
        "Submit": function () {
            var dlg = $(this);
            var $frm = $("#frmData");
            $.ajax({
                url: $frm.attr('action'),
                type: 'POST',
                data: $frm.serialize(),
                success: function (data, textStatus, xhr) {
                    $('#bookInfo').html(data);
                    $("#bookResult").hide().fadeIn(300, function () {
                        var e = this;
                        setTimeout(function () { $(e).fadeOut(400); }, 2500);
                    });
                    dlg.dialog('close');
                    dlg.empty();
                },
                error: function (xhr, status) {
                    displayError(xhr.responseText);
                }
            });
        }
    });
};