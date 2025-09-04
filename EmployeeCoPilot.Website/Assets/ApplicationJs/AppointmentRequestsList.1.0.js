const divPendingReviewAppointmentRequestsList = "divPendingReviewAppointmentRequestsList";
const divDelegatedAppointmentRequestsList = "divDelegatedAppointmentRequestsList";
const divPendingVisitAppointmentRequestsList = "divPendingVisitAppointmentRequestsList";
const divOnGoingAppointmentVisitRequestsList = "divOnGoingAppointmentVisitRequestsList";


function beginFormInit(data) {

    //populate the content html
    document.getElementById('mainContent').innerHTML = data.contentHTML;

    for (var componentIndex = 0; componentIndex < data.formComponentContainers.length; componentIndex++) {

        const ajaxCallMessage = new AjaxCallMessage();

        const uiRenderContainer = new UIRenderContainer();

        uiRenderContainer.applicationFormComponentId = data.formComponentContainers[componentIndex].applicationFormComponentId;
        uiRenderContainer.formEncoder = document.getElementById("hdnFormCode").value;
        uiRenderContainer.commonRequestMessage = "";
        ajaxCallMessage.data = uiRenderContainer;
        ajaxCallMessage.additionalData = "";
        ajaxCallMessage.url = `${webAPIURL}${data.formComponentContainers[componentIndex].url}`;

        if (data.formComponentContainers[componentIndex].componentUniqueID == divPendingReviewAppointmentRequestsList) {
            ajaxCallMessage.successCallBack = populatePendingReviewAppointmentRequestsList;
            ajaxCallMessage.failureCallBack = populatePendingReviewAppointmentRequestsList;
        }
        else if (data.formComponentContainers[componentIndex].componentUniqueID == divDelegatedAppointmentRequestsList) {
            ajaxCallMessage.successCallBack = populateDelegatedAppointmentRequestsList;
            ajaxCallMessage.failureCallBack = populateDelegatedAppointmentRequestsList;
        }
        else if (data.formComponentContainers[componentIndex].componentUniqueID == divPendingVisitAppointmentRequestsList) {
            ajaxCallMessage.successCallBack = populatePendingVisitAppointmentRequestsList;
            ajaxCallMessage.failureCallBack = populatePendingVisitAppointmentRequestsList;
        }
        else if (data.formComponentContainers[componentIndex].componentUniqueID == divOnGoingAppointmentVisitRequestsList) {
            ajaxCallMessage.successCallBack = populatOnGoingAppointmentVisitRequestsList;
            ajaxCallMessage.failureCallBack = populatOnGoingAppointmentVisitRequestsList;
        }

        else {
            continue;
        }
        performAjaxCall(ajaxCallMessage);
    }
}



function populatePendingReviewAppointmentRequestsList(data) {
    document.getElementById(divPendingReviewAppointmentRequestsList).innerHTML = data.html;
    var count = $("#" + divPendingReviewAppointmentRequestsList).find(".hidden-count").text();
    $("#PendingReviewTotalCount").text(count);
    adjustDataView();
}

function populateDelegatedAppointmentRequestsList(data) {
    document.getElementById(divDelegatedAppointmentRequestsList).innerHTML = data.html;
    var count = $("#" + divDelegatedAppointmentRequestsList).find(".hidden-count").text();
    $("#DelegatedTotalCount").text(count);
    adjustDataView();
}

function populatePendingVisitAppointmentRequestsList(data) {
    document.getElementById(divPendingVisitAppointmentRequestsList).innerHTML = data.html;
    var count = $("#" + divPendingVisitAppointmentRequestsList).find(".hidden-count").text();
    $("#PendingVisitTotalCount").text(count);
    adjustDataView();
}


function populatOnGoingAppointmentVisitRequestsList(data) {
    document.getElementById(divOnGoingAppointmentVisitRequestsList).innerHTML = data.html;
    var count = $("#" + divOnGoingAppointmentVisitRequestsList).find(".hidden-count").text();
    $("#OnGoingTotalCount").text(count);
    adjustDataView();

}


function loadPendingReviewAppointmentSearchParam(data) {
    return SendPaginationFilterRequest(data, "divPendingReviewAppointmentRequestsList");
}

function loadDelegatedAppointmentSearchParam(data) {
    return SendPaginationFilterRequest(data, "divDelegatedAppointmentRequestsList");
}

function loadPendingVisitAppointmentSearchParam(data) {
    return SendPaginationFilterRequest(data, "divPendingVisitAppointmentRequestsList");
}

function loadOnGoingSearchParam(data) {
    return SendPaginationFilterRequest(data, "divOnGoingAppointmentVisitRequestsList");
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
    var searchText = document.getElementById(componentDiv + "_txtSearch").value;


    PushSearchCriteria("InstanceId", request_id_value, formContent);
    PushSearchCriteria("SendFromDate", send_form_date_value, formContent);
    PushSearchCriteria("SendToDate", send_to_date_value, formContent);
    PushSearchCriteria("CustomerTypeID", customerType, formContent);
    PushSearchCriteria("CustomerName", customerName, formContent);
    PushSearchCriteria("CustomerEmail", customerEmail, formContent);
    PushSearchCriteria("VisitCategoryID", visitCategory, formContent);
    PushSearchCriteria("SearchText", searchText, formContent);


    return formContent;
}

function PushSearchCriteria(key, value, formContent) {
    if (value) { // This checks for both non-empty and not undefined/null/falsey values
        formContent.searchCriterias.push({ key: key, value: value.toString() });
    }
}

function searchPendingReviewRequests() {
    $("#divPendingReviewAppointmentRequestsList").find("#btnPendingReviewAppointmentRequestsFilter").click();
}

function searchDelegatedRequests() {
    $("#divDelegatedAppointmentRequestsList").find("#btnDelegatedAppointmentRequestsFilter").click();
}

function searchOnGoingRequests() {
    $("#divOnGoingAppointmentVisitRequestsList").find("#btnOnGoingAppointmentRequestsFilter").click();
}

function searchPendingVisitRequests() {
    $("#divPendingVisitAppointmentRequestsList").find("#btnPendingVisitAppointmentRequestsFilter").click();
}

$(document).on("click", "#advance-search-btn", function () {
    // call first page action of each tab 
    toogleAdvanceSearchBtnStyle("search");

    $("#divPendingReviewAppointmentRequestsList").find("#btnPendingReviewAppointmentRequestsFilter").click();
    $("#divDelegatedAppointmentRequestsList").find("#btnDelegatedAppointmentRequestsFilter").click();
    $("#divPendingVisitAppointmentRequestsList").find("#btnPendingVisitAppointmentRequestsFilter").click();
    $("#divOnGoingAppointmentVisitRequestsList").find("#btnOnGoingAppointmentRequestsFilter").click();

});

$(document).on("click", "#cancel-search-btn", function () {
    toogleAdvanceSearchBtnStyle("reset");

    $(':input', '#appointmentRequestsFilterForm')
        .not(':button, :submit, :reset, :hidden')
        .val('')
        .removeAttr('checked')
        .removeAttr('selected');

    $("#divPendingReviewAppointmentRequestsList").find("#btnPendingReviewAppointmentRequestsFilter").click();
    $("#divDelegatedAppointmentRequestsList").find("#btnDelegatedAppointmentRequestsFilter").click();
    $("#divPendingVisitAppointmentRequestsList").find("#btnPendingVisitAppointmentRequestsFilter").click();
    $("#divOnGoingAppointmentVisitRequestsList").find("#btnOnGoingAppointmentRequestsFilter").click();
});