const divCompletedAppointmentVisitRequestsList = "divCompletedAppointmentVisitRequestsList";
const divCancelledAppointmentVisitRequestsList = "divCancelledAppointmentVisitRequestsList";


function beginFormInit(data) {

    //populate the content html
    document.getElementById('mainContent').innerHTML = data.contentHTML;

    //for (var componentIndex = 0; componentIndex < data.formComponentContainers.length; componentIndex++) {

    //    const ajaxCallMessage = new AjaxCallMessage();

    //    const uiRenderContainer = new UIRenderContainer();

    //    uiRenderContainer.applicationFormComponentId = data.formComponentContainers[componentIndex].applicationFormComponentId;
    //    uiRenderContainer.formEncoder = document.getElementById("hdnFormCode").value;
    //    uiRenderContainer.commonRequestMessage = "";
    //    ajaxCallMessage.data = uiRenderContainer;
    //    ajaxCallMessage.additionalData = "";
    //    ajaxCallMessage.url = `${webAPIURL}${data.formComponentContainers[componentIndex].url}`;

    //    if (data.formComponentContainers[componentIndex].componentUniqueID == divCompletedAppointmentVisitRequestsList) {
    //        ajaxCallMessage.successCallBack = populatCompletedAppointmentVisitList;
    //        ajaxCallMessage.failureCallBack = populatCompletedAppointmentVisitList;
    //    }
    //    else if (data.formComponentContainers[componentIndex].componentUniqueID == divCancelledAppointmentVisitRequestsList) {
    //        ajaxCallMessage.successCallBack = populatCancelledAppointmentVisitList;
    //        ajaxCallMessage.failureCallBack = populatCancelledAppointmentVisitList;
    //    }
        

    //    else {
    //        ajaxCallMessage.url = `${webAPIURL}/TestReport/GetTestReport`;

    //        continue;
    //    }
    //    performAjaxCall(ajaxCallMessage);
    //}

    const ajaxCallMessage = new AjaxCallMessage();

    const uiRenderContainer = new UIRenderContainer();

    uiRenderContainer.formEncoder = document.getElementById("hdnFormCode").value;
    uiRenderContainer.commonRequestMessage = "";
    ajaxCallMessage.data = uiRenderContainer;
    ajaxCallMessage.additionalData = "";
    ajaxCallMessage.url = `${webAPIURL}TestReport/GetTestReport`;
    ajaxCallMessage.successCallBack = populateTestReport;
    ajaxCallMessage.failureCallBack = populateTestReport;
    performAjaxCall(ajaxCallMessage);


}

function populateTestReport(data) {
    document.getElementById(divCompletedAppointmentVisitRequestsList).innerHTML = data.html;
}


function populatCompletedAppointmentVisitList(data) {
    document.getElementById(divCompletedAppointmentVisitRequestsList).innerHTML = data.html;
    var count = $("#" + divCompletedAppointmentVisitRequestsList).find(".hidden-count").text();
    $("#CompletedTotalCount").text(count);
    adjustDataView();
}

function populatCancelledAppointmentVisitList(data) {
    document.getElementById(divCancelledAppointmentVisitRequestsList).innerHTML = data.html;
    var count = $("#" + divCancelledAppointmentVisitRequestsList).find(".hidden-count").text();
    $("#CancelledTotalCount").text(count);
    adjustDataView();
}

function loadCompletedAppointmentSearchParam(data) {
    return SendPaginationFilterRequest(data, "divCompletedAppointmentVisitRequestsList");
}

function loadCancelledAppointmentSearchParam(data) {
    return SendPaginationFilterRequest(data, "divCancelledAppointmentVisitRequestsList");
}



function SendPaginationFilterRequest(data, componentDiv) {
    const formContent = new FormContent();

    formContent.FormEncoder = document.getElementById("hdnFormCode").value;
    formContent.actionControlId = data.actionControlId;


    var pageIndex = $("#" + componentDiv).find("#" + data.actionControlId).attr("data-page-index");
    formContent.pageIndex = (pageIndex) ? pageIndex : 0;
    formContent.pageSize = 10;

    var request_id_value = document.getElementById("request-id-search-filter").value;
    // this auto complete input .. get value from data-holder
    var send_form_date_value = document.getElementById("send-from-date-search-filter").value;
    var send_to_date_value = document.getElementById("send-to-date-search-filter").value;
    var customerType = document.getElementById("drpCustomerTypes").value;
    var customerName = document.getElementById("txtCustomerName").value;
    var customerEmail = document.getElementById("txtCustomerEmail").value;
    var visitCategory = document.getElementById("drpVisitCategory").value;
    var visitOutcome = document.getElementById("drpVisitOutcomes").value;
    var searchText = document.getElementById(componentDiv + "_txtSearch").value;


    PushSearchCriteria("InstanceId", request_id_value, formContent);
    PushSearchCriteria("SendFromDate", send_form_date_value, formContent);
    PushSearchCriteria("SendToDate", send_to_date_value, formContent);
    PushSearchCriteria("CustomerTypeID", customerType, formContent);
    PushSearchCriteria("CustomerName", customerName, formContent);
    PushSearchCriteria("CustomerEmail", customerEmail, formContent);
    PushSearchCriteria("VisitCategoryID", visitCategory, formContent);
    PushSearchCriteria("VisitOutcomeID", visitOutcome, formContent);
    PushSearchCriteria("SearchText", searchText, formContent);

    return formContent;
}

function PushSearchCriteria(key, value, formContent) {
    if (value) { // This checks for both non-empty and not undefined/null/falsey values
        formContent.searchCriterias.push({ key: key, value: value.toString() });
    }
}

function searchCompletedRequests() {
    $("#divCompletedAppointmentVisitRequestsList").find("#btnCompletedAppointmentVisitsFilter").click();
}

function searchCancelledRequests() {
    $("#divCancelledAppointmentVisitRequestsList").find("#btnCancelledAppointmentRequestsFilter").click();
}


$(document).on("click", "#advance-search-btn", function () {
    // call first page action of each tab 
    toogleAdvanceSearchBtnStyle("search");
    $("#divCompletedAppointmentVisitRequestsList").find("#btnCompletedAppointmentVisitsFilter").click();
    $("#divCancelledAppointmentVisitRequestsList").find("#btnCancelledAppointmentRequestsFilter").click();
});

$(document).on("click", "#cancel-search-btn", function () {
    toogleAdvanceSearchBtnStyle("reset");
    $(':input', '#appointmentRequestsFilterForm')
        .not(':button, :submit, :reset, :hidden')
        .val('')
        .removeAttr('checked')
        .removeAttr('selected');
    $("#divCompletedAppointmentVisitRequestsList").find("#btnCompletedAppointmentVisitsFilter").click();
    $("#divCancelledAppointmentVisitRequestsList").find("#btnCancelledAppointmentRequestsFilter").click();
});

