
$(function () {
    $.ajaxSetup({ cache: false });
    DisplayStatStudentCard();
    DisplayStatGraduateStudentCard();
    DisplayStatForeignStudentCard();
    DisplaySirdStudySituationMinorCard();
    DisplaySirdStudySituationDoubleMajorCard();
    DisplayStatSuspendStudentCard();
    DisplayStatDropOutStudentCard();
    DisplayStatUniversityRegistrationRateCard();
    DisplayStatDepartmentRegistrationRateCard();
    DisplayStatSystemRegistrationRateCard();
    DisplayStatRegularTeacherCard();
    DisplayStatPartTimeTeacherCard();
    DisplaySirdEmplotmentCounselorCard();
    DisplaySirdProfessionalCounselorCard();
    DisplaySirdRegularTeacherClassHourCard();
    DisplaySirdUniversityRegularTeacherClassHourCard();
    DisplaySirdIndustryCooperativeResearchProjectCard();
    DisplayStatAccommodationStatusCard();
    DisplaySirdAssistancesForStudentResourceCard();
    DisplayAccountingCashFlowsStatementCard();
    DisplayPriavteAccountingCashFlowsStatementCard();
    DisplayAccountingTuitionsFeesIncomeCard();
    DisplayAccountingBalanceSheetCard();
    //handlebutton();
});
function DisplayStatStudentCard() {
    $.ajax({
        url: '@Url.Action("TourCard", "StatStudent",new { Card = "Parameter", Parameter = Model.Parameter })',
        type: "POST",
        cache: true,
        traditional: true,
        async: true,
        success: function (htmlVal) {//執行成功的話
            //置換<div >裡的文字
            $('#replaceCardtarget').html(htmlVal);
        }
    });
}
function DisplayStatForeignStudentCard() {
    $.ajax({
        url: '@Url.Action("TourCard", "StatForeignStudent", new { Card = "Parameter", Parameter = Model.Parameter })',
        type: "POST",
        cache: true,
        traditional: true,
        async: true,
        success: function (htmlVal) {//執行成功的話
            //置換<div >裡的文字
            $('#StatForeignStudentCard').html(htmlVal);
        }
    });
}
function DisplayStatGraduateStudentCard() {
    $.ajax({
        url: '@Url.Action("TourCard", "StatGraduateStudent", new { Card = "Parameter", Parameter = Model.Parameter })',
        type: "POST",
        cache: true,
        traditional: true,
        async: true,
        success: function (htmlVal) {//執行成功的話
            //置換<div >裡的文字
            $('#StatGraduateStudentCard').html(htmlVal);
        }
    });
}

function DisplaySirdStudySituationMinorCard() {
    $.ajax({
        url: '@Url.Action("TourCard", "SirdStudySituationMinor", new { Card = "Parameter", Parameter = Model.Parameter })',
        type: "POST",
        cache: true,
        traditional: true,
        async: true,
        success: function (htmlVal) {//執行成功的話
            //置換<div >裡的文字
            $('#SirdStudySituationMinorCard').html(htmlVal);
        }
    });
}

function DisplaySirdStudySituationDoubleMajorCard() {
    $.ajax({
        url: '@Url.Action("TourCard", "SirdStudySituationDoubleMajor", new { Card = "Parameter", Parameter = Model.Parameter })',
        type: "POST",
        cache: true,
        traditional: true,
        async: true,
        success: function (htmlVal) {//執行成功的話
            //置換<div >裡的文字
            $('#SirdStudySituationDoubleMajorCard').html(htmlVal);
        }
    });
}
function DisplayStatSuspendStudentCard() {
    $.ajax({
        url: '@Url.Action("TourCard", "StatSuspendStudent", new { Card = "Parameter", Parameter = Model.Parameter })',
        type: "POST",
        cache: true,
        traditional: true,
        async: true,
        success: function (htmlVal) {//執行成功的話
            //置換<div >裡的文字
            $('#StatSuspendStudentCard').html(htmlVal);
        }
    });
}
function DisplayStatDropOutStudentCard() {
    $.ajax({
        url: '@Url.Action("TourCard", "StatDropOutStudent", new { Card = "Parameter", Parameter = Model.Parameter })',
        type: "POST",
        cache: true,
        traditional: true,
        async: true,
        success: function (htmlVal) {//執行成功的話
            //置換<div >裡的文字
            $('#StatDropOutStudentCard').html(htmlVal);
        }
    });
}
function DisplayStatUniversityRegistrationRateCard() {
    $.ajax({
        url: '@Url.Action("TourCard", "StatUniversityRegistrationRate", new { Card = "Parameter", Parameter = Model.Parameter })',
        type: "POST",
        cache: true,
        traditional: true,
        async: true,
        success: function (htmlVal) {//執行成功的話
            //置換<div >裡的文字
            $('#StatUniversityRegistrationRateCard').html(htmlVal);
        }
    });
}
function DisplayStatDepartmentRegistrationRateCard() {
    $.ajax({
        url: '@Url.Action("TourCard", "StatDepartmentRegistrationRate", new { Card = "Parameter", Parameter = Model.Parameter })',
        type: "POST",
        cache: true,
        traditional: true,
        async: true,
        success: function (htmlVal) {//執行成功的話
            //置換<div >裡的文字
            $('#StatDepartmentRegistrationRateCard').html(htmlVal);
        }
    });
}

function DisplayStatSystemRegistrationRateCard() {
    $.ajax({
        url: '@Url.Action("TourCard", "StatSystemRegistrationRate", new { Card = "Parameter", Parameter = Model.Parameter })',
        type: "POST",
        cache: true,
        traditional: true,
        async: true,
        success: function (htmlVal) {//執行成功的話
            //置換<div >裡的文字
            $('#StatSystemRegistrationRateCard').html(htmlVal);
        }
    });
}

function DisplayStatRegularTeacherCard() {
    $.ajax({
        url: '@Url.Action("TourCard", "StatRegularTeacher", new { Card = "Parameter", Parameter = Model.Parameter })',
        type: "POST",
        cache: true,
        traditional: true,
        async: true,
        success: function (htmlVal) {//執行成功的話
            //置換<div >裡的文字
            $('#StatRegularTeacherCard').html(htmlVal);
        }
    });
}
function DisplayStatPartTimeTeacherCard() {
    $.ajax({
        url: '@Url.Action("TourCard", "StatPartTimeTeacher", new { Card = "Parameter", Parameter = Model.Parameter })',
        type: "POST",
        cache: true,
        traditional: true,
        async: true,
        success: function (htmlVal) {//執行成功的話
            //置換<div >裡的文字
            $('#StatPartTimeTeacherCard').html(htmlVal);
        }
    });
}
function DisplaySirdEmplotmentCounselorCard() {
    $.ajax({
        url: '@Url.Action("TourCard", "SirdEmplotmentCounselor", new { Card = "Parameter", Parameter = Model.Parameter })',
        type: "POST",
        cache: true,
        traditional: true,
        async: true,
        success: function (htmlVal) {//執行成功的話
            //置換<div >裡的文字
            $('#SirdEmplotmentCounselorCard').html(htmlVal);
        }
    });
}
function DisplaySirdProfessionalCounselorCard() {
    $.ajax({
        url: '@Url.Action("TourCard", "SirdProfessionalCounselor", new { Card = "Parameter", Parameter = Model.Parameter })',
        type: "POST",
        cache: true,
        traditional: true,
        async: true,
        success: function (htmlVal) {//執行成功的話
            //置換<div >裡的文字
            $('#SirdProfessionalCounselorCard').html(htmlVal);
        }
    });
}
function DisplaySirdRegularTeacherClassHourCard() {
    $.ajax({
        url: '@Url.Action("TourCard", "SirdRegularTeacherClassHour", new { Card = "Parameter", Parameter = Model.Parameter })',
        type: "POST",
        cache: true,
        traditional: true,
        async: true,
        success: function (htmlVal) {//執行成功的話
            //置換<div >裡的文字
            $('#SirdRegularTeacherClassHourCard').html(htmlVal);
        }
    });
}

function DisplaySirdUniversityRegularTeacherClassHourCard() {
    $.ajax({
        url: '@Url.Action("TourCard", "SirdUniversityRegularTeacherClassHour", new { Card = "Parameter", Parameter = Model.Parameter })',
        type: "POST",
        cache: true,
        traditional: true,
        async: true,
        success: function (htmlVal) {//執行成功的話
            //置換<div >裡的文字
            $('#SirdUniversityRegularTeacherClassHourCard').html(htmlVal);
        }
    });
}
function DisplaySirdIndustryCooperativeResearchProjectCard() {
    $.ajax({
        url: '@Url.Action("TourCard", "SirdIndustryCooperativeResearchProject", new { Card = "Parameter", Parameter = Model.Parameter })',
        type: "POST",
        cache: true,
        traditional: true,
        async: true,
        success: function (htmlVal) {//執行成功的話
            //置換<div >裡的文字
            $('#SirdIndustryCooperativeResearchProjectCard').html(htmlVal);
        }
    });
}

function DisplayStatAccommodationStatusCard() {
    $.ajax({
        url: '@Url.Action("TourCard", "StatAccommodationStatus", new { Card = "Parameter", Parameter = Model.Parameter })',
        type: "POST",
        cache: true,
        traditional: true,
        async: true,
        success: function (htmlVal) {//執行成功的話
            //置換<div >裡的文字
            $('#StatAccommodationStatusCard').html(htmlVal);
        }
    });
}

function DisplaySirdAssistancesForStudentResourceCard() {
    $.ajax({
        url: '@Url.Action("TourCard", "SirdAssistancesForStudentResource", new { Card = "Parameter", Parameter = Model.Parameter })',
        type: "POST",
        cache: true,
        traditional: true,
        async: true,
        success: function (htmlVal) {//執行成功的話
            //置換<div >裡的文字
            $('#SirdAssistancesForStudentResourceCard').html(htmlVal);
        }
    });
}

function DisplayAccountingCashFlowsStatementCard() {
    $.ajax({
        url: '@Url.Action("TourCard", "AccountingCashFlowsStatement", new { Card = "Parameter", Parameter = Model.Parameter })',
        type: "POST",
        cache: true,
        traditional: true,
        async: true,
        success: function (htmlVal) {//執行成功的話
            //置換<div >裡的文字
            $('#AccountingCashFlowsStatementCard').html(htmlVal);
        }
    });
}
function DisplayPriavteAccountingCashFlowsStatementCard() {
    $.ajax({
        url: '@Url.Action("TourCard", "PriavteAccountingCashFlowsStatement", new { Card = "Parameter", Parameter = Model.Parameter })',
        type: "POST",
        cache: true,
        traditional: true,
        async: true,
        success: function (htmlVal) {//執行成功的話
            //置換<div >裡的文字
            $('#PriavteAccountingCashFlowsStatementCard').html(htmlVal);
        }
    });
}

function DisplayAccountingTuitionsFeesIncomeCard() {
    $.ajax({
        url: '@Url.Action("TourCard", "AccountingTuitionsFeesIncome", new { Card = "Parameter", Parameter = Model.Parameter })',
        type: "POST",
        cache: true,
        traditional: true,
        async: true,
        success: function (htmlVal) {//執行成功的話
            //置換<div >裡的文字
            $('#AccountingTuitionsFeesIncomeCard').html(htmlVal);
        }
    });
}

function DisplayAccountingBalanceSheetCard() {
    $.ajax({
        url: '@Url.Action("TourCard", "AccountingBalanceSheet", new { Card = "Parameter", Parameter = Model.Parameter })',
        type: "POST",
        cache: true,
        traditional: true,
        async: true,
        success: function (htmlVal) {//執行成功的話
            //置換<div >裡的文字
            $('#AccountingBalanceSheetCard').html(htmlVal);
        }
    });
}