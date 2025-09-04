const divServiceAssignedPendingId = "divServiceAssignedPendingCatalogueRequestList";
const divAssignedNotStartedId = "divServiceAssignedNotStartedCatalogueRequestList";
const divInQueuPendingId = "divServiceInQueueCatalogueRequestList";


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

        if (data.formComponentContainers[componentIndex].componentUniqueID == divServiceAssignedPendingId) {
            ajaxCallMessage.successCallBack = populateAssignedPendingServiceCatalogueRequests;
            ajaxCallMessage.failureCallBack = populateAssignedPendingServiceCatalogueRequests;
        }
        else if (data.formComponentContainers[componentIndex].componentUniqueID == divAssignedNotStartedId) {
            ajaxCallMessage.successCallBack = populateAssignedNotStartedServiceCatalogueRequests;
            ajaxCallMessage.failureCallBack = populateAssignedNotStartedServiceCatalogueRequests;
        }
        else if (data.formComponentContainers[componentIndex].componentUniqueID == divInQueuPendingId) {
            ajaxCallMessage.successCallBack = populateInQueueServiceCatalogueRequests;
            ajaxCallMessage.failureCallBack = populateInQueueServiceCatalogueRequests;
        }

        else {
            continue;
        }
        performAjaxCall(ajaxCallMessage);
    }
}

// Assigned Pending Functions
function populateAssignedPendingServiceCatalogueRequests(data) {
    document.getElementById(divServiceAssignedPendingId).innerHTML = data.html;
    var count = $("#" + divServiceAssignedPendingId).find(".hidden-count").text();
    $("#AssignedPendingTotalCount").text(count);
    adjustDataView();

} function searchRequestsListPending() {
    if (document.getElementById("btnSearchRequestsListPending") != null)
        document.getElementById("btnSearchRequestsListPending").click();
}

function loadServiceRequestsPendingSearchParam(data) {

    const formContent = new FormContent();

    formContent.FormEncoder = document.getElementById("hdnFormCode").value;

    formContent.actionControlId = data.actionControlId;
    formContent.pageIndex = 0;
    formContent.pageSize = 100000;

    if (document.getElementById("txtSearchRequestsListPendingText").value != "") {
        formContent.searchCriterias.push(
            {
                key: "SearchText",
                value: document.getElementById("txtSearchRequestsListPendingText").value.toString()
            }
        );
    }

    return formContent;
}

function getAssignedPendingServiceCatalogueRequests(data) {
    return SendPaginationFilterRequest(data, divServiceAssignedPendingId);
}


// Assigned Not Started Functions

function populateAssignedNotStartedServiceCatalogueRequests(data) {
    document.getElementById(divAssignedNotStartedId).innerHTML = data.html;
    var count = $("#" + divAssignedNotStartedId).find(".hidden-count").text();
    $("#AssignedNotStartedTotalCount").text(count);
    adjustDataView();
}

function searchRequestsListNotStarted() {
    if (document.getElementById("btnSearchRequestsListNotStarted") != null)
        document.getElementById("btnSearchRequestsListNotStarted").click();
}

function loadServiceRequestsNotStartedSearchParam(data) {

    const formContent = new FormContent();

    formContent.FormEncoder = document.getElementById("hdnFormCode").value;

    formContent.actionControlId = data.actionControlId;
    formContent.pageIndex = 0;
    formContent.pageSize = 100000;

    if (document.getElementById("txtSearchRequestsListNotStartedText").value != "") {
        formContent.searchCriterias.push(
            {
                key: "SearchText",
                value: document.getElementById("txtSearchRequestsListNotStartedText").value.toString()
            }
        );
    }

    return formContent;
}

function getAssignedNotStartedServiceCatalogueRequests(data) {
    return SendPaginationFilterRequest(data, divAssignedNotStartedId);
}  



// In Queue Functions
function populateInQueueServiceCatalogueRequests(data) {

    document.getElementById(divInQueuPendingId).innerHTML = data.html;
    var count = $("#" + divInQueuPendingId).find(".hidden-count").text();
    $("#InQueueTotalCount").text(count);
    adjustDataView();

}

function getInQueueServiceCatalogueRequests(data) {
    return SendPaginationFilterRequest(data, divInQueuPendingId);

}

function searchRequestsListInQueue() {
    if (document.getElementById("btnSearchRequestsListInQueue") != null)
        document.getElementById("btnSearchRequestsListInQueue").click();
}

function loadServiceRequestsInQueueSearchParam(data) {

    const formContent = new FormContent();

    formContent.FormEncoder = document.getElementById("hdnFormCode").value;

    formContent.actionControlId = data.actionControlId;
    formContent.pageIndex = 0;
    formContent.pageSize = 100000;

    if (document.getElementById("txtSearchRequestsListInQueueText").value != "") {
        formContent.searchCriterias.push(
            {
                key: "SearchText",
                value: document.getElementById("txtSearchRequestsListInQueueText").value.toString()
            }
        );
    }

    return formContent;
}


function pickServiceCatalogueRequest(data) {
    $("#" + data.actionControlId).tooltip("hide");
    const formContent = new FormContent();
    var pickButton = document.getElementById(data.actionControlId);
    formContent.ObjectId = pickButton.attributes["data-value"].value;
    formContent.FormEncoder = document.getElementById("hdnFormCode").value;
    return formContent;
}

function startServiceCatalogueRequest(data) {
    $("#" + data.actionControlId).tooltip("hide");
    const formContent = new FormContent();
    var pickButton = document.getElementById(data.actionControlId);
    formContent.ObjectId = pickButton.attributes["data-value"].value;
    formContent.FormEncoder = document.getElementById("hdnFormCode").value;
    return formContent;
}



function filterUserFullNames(data) {

    const formContent = new FormContent();
    formContent.FormEncoder = document.getElementById("hdnFormCode").value;

    formContent.searchCriterias.push(
        {
            key: "SearchText",
            value: document.getElementById("sent-from-search-filter").value
        }
    );

    return formContent;
}

function populateUserFullNames(data) {
    if (!data.html) {
        document.getElementById("sent-from-search-filter").setAttribute("data-holder", "");
        hideControl('sent-from-dropdown-search-filter');
    }
    else {
        document.getElementById("sent-from-dropdown-search-filter").innerHTML = data.html;
        document.getElementById("sent-from-dropdown-search-filter").style.display = 'block';
        adjustUserFullNamesDropdownWidth("sent-from-dropdown-search-filter", "sent-from-search-filter");
    }
}

function adjustUserFullNamesDropdownWidth(autoCompleteControlId, inputControlId) {
    document.getElementById(autoCompleteControlId).style.width = document.getElementById(inputControlId).offsetWidth + "px"; // Set dropdown width to input field width
    var adjustedLeft = document.getElementById(inputControlId).getBoundingClientRect().left + 23;
    document.getElementById(autoCompleteControlId).style.left = adjustedLeft + "px"; // Align left position
}

function setUserFullName(value) {
    document.getElementById("sent-from-search-filter").value = document.getElementById("UserFullNameText_" + value).innerHTML;
    document.getElementById("sent-from-search-filter").setAttribute("data-holder", value);
    hideControl('sent-from-dropdown-search-filter');

}


$(document).on("click", "#advance-search-btn", function () {

    toogleAdvanceSearchBtnStyle("search");
    // call first page action of each tab
    $("#" + divServiceAssignedPendingId).find("#btnAssignedPendingFilter").click();
    $("#" + divAssignedNotStartedId).find("#btnAssignedNotStartedFilter").click();
    $("#" + divInQueuPendingId).find("#btnInQueueFilter").click();

});

$(document).on("click", "#cancel-search-btn", function () {

    toogleAdvanceSearchBtnStyle("reset");
    $(':input', '#serviceRequestsFilterForm')
        .not(':button, :submit, :reset, :hidden')
        .val('')
        .removeAttr('checked')
        .removeAttr('selected');
    $("#serviceRequestsFilterForm").find("#sent-from-search-filter").attr("data-holder", "") ;
    $("#" + divServiceAssignedPendingId).find("#btnAssignedPendingFilter").click();
    $("#" + divAssignedNotStartedId).find("#btnAssignedNotStartedFilter").click();
    $("#" + divInQueuPendingId).find("#btnInQueueFilter").click();
});





// private functions
function SendPaginationFilterRequest(data, componentDiv) {
    const formContent = new FormContent();

    formContent.FormEncoder = document.getElementById("hdnFormCode").value;
    formContent.actionControlId = data.actionControlId;

    var pageIndex = $("#" + componentDiv).find("#" + data.actionControlId).attr("data-page-index");
    formContent.pageIndex = (pageIndex) ? pageIndex : 0;
    formContent.pageSize = 10;

    var request_id_value = document.getElementById("request-id-search-filter").value;
    // this auto complete input .. get value from data-holder
    var sent_form_value = document.getElementById("sent-from-search-filter").getAttribute("data-holder");
    var send_form_date_value = document.getElementById("send-from-date-search-filter").value;
    var send_to_date_value = document.getElementById("send-to-date-search-filter").value;
    var service_name_value = document.getElementById("service-name-search-filter").value;
    var send_from_account = document.getElementById("sent-from-search-filter").value;
    var request_status_value = document.getElementById("request-status-search-filter").value;

    PushSearchCriteria("InstanceId", request_id_value, formContent);
    PushSearchCriteria("SentFrom", sent_form_value, formContent);
    PushSearchCriteria("SendFromDate", send_form_date_value, formContent);
    PushSearchCriteria("SendToDate", send_to_date_value, formContent);
    PushSearchCriteria("ServiceArabicName", service_name_value, formContent);
    PushSearchCriteria("SentFrom", send_from_account, formContent);
    PushSearchCriteria("StepCodes", request_status_value, formContent);

    return formContent;
}

function PushSearchCriteria(key, value, formContent) {
    if (value) { // This checks for both non-empty and not undefined/null/falsey values
        formContent.searchCriterias.push({ key: key, value: value.toString() });
    }
}
