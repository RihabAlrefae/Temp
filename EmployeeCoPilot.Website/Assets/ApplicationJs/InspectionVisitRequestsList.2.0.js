const divSchedludInspectionVisitRequestsId = "divScheduledInspectionVisitRequestsList";
const divOnGoingInspectionVisitRequestsId = "divOnGoingInspectionVisitRequestsList";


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

        if (data.formComponentContainers[componentIndex].componentUniqueID == divSchedludInspectionVisitRequestsId) {
            ajaxCallMessage.successCallBack = populateSchedludInspectionVisitRequests;
            ajaxCallMessage.failureCallBack = populateSchedludInspectionVisitRequests;
        }
        else if (data.formComponentContainers[componentIndex].componentUniqueID == divOnGoingInspectionVisitRequestsId) {
            ajaxCallMessage.successCallBack = populateOnGoingInspectionVisitRequests;
            ajaxCallMessage.failureCallBack = populateOnGoingInspectionVisitRequests;
        }

        else {
            continue;
        }
        performAjaxCall(ajaxCallMessage);
    }
}

// SchedludInspectionVisit  Functions
function populateSchedludInspectionVisitRequests(data) {
    document.getElementById(divSchedludInspectionVisitRequestsId).innerHTML = data.html;
    var count = $("#" + divSchedludInspectionVisitRequestsId).find(".hidden-count").text();
    $("#ScheduledTotalCount").text(count);
    adjustDataView();
}

function getSchedludInspectionVisitRequests(data) {
    return SendPaginationFilterRequest(data, divSchedludInspectionVisitRequestsId);
}


// OnGoingInspectionVisit Functions

function populateOnGoingInspectionVisitRequests(data) {
    document.getElementById(divOnGoingInspectionVisitRequestsId).innerHTML = data.html;
    var count = $("#" + divOnGoingInspectionVisitRequestsId).find(".hidden-count").text();
    $("#OnGoingTotalCount").text(count);
    adjustDataView();
}


function getOnGoingInspectionVisitRequests(data) {
    return SendPaginationFilterRequest(data, divOnGoingInspectionVisitRequestsId);
}


function startInspctionVisitRequest(data) {
    $("#" + data.actionControlId).tooltip("hide");
    const formContent = new FormContent();
    var startButton = document.getElementById(data.actionControlId);
    formContent.ObjectId = startButton.attributes["data-value"].value;
    formContent.FormEncoder = document.getElementById("hdnFormCode").value;
    return formContent;
}

// Advance Search Events

function filterInspectionSiteTypes(data) {
    hideControl('inspectionSiteAutocompleteDropdown');
    hideControl('inspectionTypeAutocompleteDropdown');
    hideControl('inspectorAutocompleteDropdown');

    const formContent = new FormContent();

    formContent.FormEncoder = document.getElementById("hdnFormCode").value;

    var searchText = document.getElementById("inspectionSiteType").value;
    if (searchText) {
        formContent.searchCriterias.push(
            {
                key: "SearchText",
                value: searchText
            }
        );
    }
    return formContent;
}

function filterInspectionSites(data) {
    hideControl('inspectionSiteTypeAutocompleteDropdown');
    hideControl('inspectionTypeAutocompleteDropdown');
    hideControl('inspectorAutocompleteDropdown');

    const formContent = new FormContent();

    formContent.FormEncoder = document.getElementById("hdnFormCode").value;

    var inspectionSiteTypeID = document.getElementById("inspectionSiteType").attributes["data-holder"].value;
    if (inspectionSiteTypeID) {
        formContent.searchCriterias.push(
            {
                key: "InspectionSiteTypeID",
                value: inspectionSiteTypeID
            });
    }

    var newSiteChecked = document.getElementById("checkInspectionSite").checked;

    formContent.searchCriterias.push(
        {
            key: "NewSiteChecked",
            value: newSiteChecked.toString()
        });

    var searchText = document.getElementById("inspectionSite").value;
    if (searchText) {
        formContent.searchCriterias.push(
            {
                key: "SearchText",
                value: searchText
            }
        );
    }

    return formContent;
}

function filterInspectionTypes(data) {
    hideControl('inspectionSiteTypeAutocompleteDropdown');
    hideControl('inspectionSiteAutocompleteDropdown');
    hideControl('inspectorAutocompleteDropdown');
    const formContent = new FormContent();

    formContent.FormEncoder = document.getElementById("hdnFormCode").value;

    var inspectionSiteTypeID = document.getElementById("inspectionSiteType").attributes["data-holder"].value;
    if (inspectionSiteTypeID) {
        formContent.searchCriterias.push(
            {
                key: "InspectionSiteTypeID",
                value: inspectionSiteTypeID
            });
    }

    var newSiteChecked = document.getElementById("checkInspectionSite").checked;

    formContent.searchCriterias.push(
        {
            key: "NewSiteChecked",
            value: newSiteChecked.toString()
        });

    var searchText = document.getElementById("inspectionType").value
    if (searchText) {
        formContent.searchCriterias.push(
            {
                key: "SearchText",
                value: searchText
            }
        );
    }

    return formContent;
}

function filterUserFullNames(data) {
    hideControl('inspectionSiteTypeAutocompleteDropdown');
    hideControl('inspectionSiteAutocompleteDropdown');
    hideControl('inspectionTypeAutocompleteDropdown');
    const formContent = new FormContent();
    formContent.FormEncoder = document.getElementById("hdnFormCode").value;

    var inspectionSiteTypeID = document.getElementById("inspectionSiteType").attributes["data-holder"].value;
    if (inspectionSiteTypeID) {
        formContent.searchCriterias.push(
            {
                key: "InspectionSiteTypeID",
                value: inspectionSiteTypeID
            });
    }

    var searchText = document.getElementById("inspector").value
    if (searchText) {
        formContent.searchCriterias.push(
            {
                key: "SearchText",
                value: searchText
            }
        );
    }
    return formContent;
}

function CheckforClear(element) {
    if (!element.value) {
        element.attributes["data-holder"].value = "";
    }
    else {
        if (!element.value.trim()) {
            element.attributes["data-holder"].value = "";
            element.value = ""
        }
    }

}

function populateInspectionSiteTypes(data) {
    document.getElementById("inspectionSiteTypeAutocompleteDropdown").innerHTML = data.html;
    document.getElementById("inspectionSiteTypeAutocompleteDropdown").style.display = 'block';    
    adjustAutocompleteDropdownWidth("inspectionSiteTypeAutocompleteDropdown", "inspectionSiteType");
}

function populateInspectionSites(data) {
    document.getElementById("inspectionSiteAutocompleteDropdown").innerHTML = data.html;
    document.getElementById("inspectionSiteAutocompleteDropdown").style.display = 'block';
    adjustAutocompleteDropdownWidth("inspectionSiteAutocompleteDropdown", "inspectionSite");
}

function populateInspectionTypes(data) {
    document.getElementById("inspectionTypeAutocompleteDropdown").innerHTML = data.html;
    document.getElementById("inspectionTypeAutocompleteDropdown").style.display = 'block';
    adjustAutocompleteDropdownWidth("inspectionTypeAutocompleteDropdown", "inspectionType");
}

function populateUserFullNames(data) {
    document.getElementById("inspectorAutocompleteDropdown").innerHTML = data.html;
    document.getElementById("inspectorAutocompleteDropdown").style.display = 'block';
    adjustAutocompleteDropdownWidth("inspectorAutocompleteDropdown", "inspector");
}


function setInspectionSiteType(value) {
    document.getElementById("inspectionSiteType").value = document.getElementById("InspectionSiteTypeText_" + value).innerHTML;

    var oldValue = "";

    oldValue = document.getElementById("inspectionSiteType").attributes["data-holder"].value;

    document.getElementById("inspectionSiteType").setAttribute("data-holder", value);

    hideControl('inspectionSiteTypeAutocompleteDropdown');

    var inspectionSiteEle = document.getElementById("inspectionSite");
    var inspectionTypeEle = document.getElementById("inspectionType");
    var inspectorEle = document.getElementById("inspector");

    if (value) {

        inspectionSiteEle.removeAttribute("disabled");
        inspectionTypeEle.removeAttribute("disabled");
        inspectorEle.removeAttribute("disabled");
    }
    else {
        inspectionSiteEle.attributes["disabled"] = true;
        inspectionTypeEle.attributes["disabled"] = true;
        inspectorEle.attributes["disabled"] = true;
    }

    if (value != oldValue) {
        inspectionSiteEle.setAttribute("data-holder", "");
        inspectionSiteEle.value = "";

        inspectionTypeEle.setAttribute("data-holder", "");
        inspectionTypeEle.value = "";

        inspectorEle.setAttribute("data-holder", "");
        inspectorEle.value = "";
    }

}

function toggleInspectionSiteInputs() {
    document.getElementById("inspectionSite").setAttribute("data-holder", "");
    document.getElementById("inspectionSite").value = "";
    hideControl('inspectionSiteAutocompleteDropdown');
    document.getElementById("inspectionType").setAttribute("data-holder", "");
    document.getElementById("inspectionType").value = "";
    hideControl('inspectionTypeAutocompleteDropdown');
}


function setInspectionSite(value) {
    document.getElementById("inspectionSite").value = document.getElementById("InspectionSiteText_" + value).innerHTML;
    document.getElementById("inspectionSite").setAttribute("data-holder", value);
    hideControl('inspectionSiteAutocompleteDropdown');
}

function setInspectionType(value) {
    document.getElementById("inspectionType").value = document.getElementById("InspectionTypeText_" + value).innerHTML;
    document.getElementById("inspectionType").setAttribute("data-holder", value);
    hideControl('inspectionTypeAutocompleteDropdown');
}


function setUserFullName(value) {
    document.getElementById("inspector").value = document.getElementById("UserFullNameText_" + value).innerHTML;
    document.getElementById("inspector").setAttribute("data-holder", value);
    hideControl('inspectorAutocompleteDropdown');

}

function adjustAutocompleteDropdownWidth(autoCompleteControlId, inputControlId) {
    const dropdown = document.getElementById(autoCompleteControlId);
    const input = document.getElementById(inputControlId);
    const container = input.parentElement;

    // Match width
    dropdown.style.width = input.offsetWidth + "px";

    // Reset dropdown position styles
    dropdown.style.position = "absolute";
    dropdown.style.top = input.offsetTop + input.offsetHeight + "px";
    dropdown.style.left = input.offsetLeft + "px";
    dropdown.style.zIndex = "1055";
}

function searchScheduledRequests() {
    $("#" + divSchedludInspectionVisitRequestsId).find("#btnScheduledInspectionVisitRequestsFilter").click();
}

function searchOnGoingRequests() {
    $("#" + divOnGoingInspectionVisitRequestsId).find("#btnOnGoingInspectionVisitRequestsFilter").click();
}




$(document).on("click", "#advance-search-btn", function () {
    toogleAdvanceSearchBtnStyle("search");
    // call first page action of each tab 
    $("#" + divSchedludInspectionVisitRequestsId).find("#btnScheduledInspectionVisitRequestsFilter").click();
    $("#" + divOnGoingInspectionVisitRequestsId).find("#btnOnGoingInspectionVisitRequestsFilter").click();
});

$(document).on("click", "#cancel-search-btn", function () {
    toogleAdvanceSearchBtnStyle("reset");

    $(':input', '#inspectionVisitRequestsFilterForm')
        .not(':button, :submit, :reset, :hidden')
        .val('')
        .removeAttr('checked')
        .removeAttr('selected');
    $("#inspectionVisitRequestsFilterForm").find("#inspectionSiteType").attr("data-holder", "");
    $("#inspectionVisitRequestsFilterForm").find("#inspectionSite").attr("data-holder", "") ;
    $("#inspectionVisitRequestsFilterForm").find("#inspectionType").attr("data-holder", "") ;
    $("#inspectionVisitRequestsFilterForm").find("#inspector").attr("data-holder", "");
    hideControl('inspectionSiteTypeAutocompleteDropdown');
    hideControl('inspectionSiteAutocompleteDropdown');
    hideControl('inspectionTypeAutocompleteDropdown');
    hideControl('inspectorAutocompleteDropdown');

    disableControl('inspectionSite');
    disableControl('inspectionType');
    disableControl('inspector');

    $("#" + divSchedludInspectionVisitRequestsId).find("#btnScheduledInspectionVisitRequestsFilter").click();
    $("#" + divOnGoingInspectionVisitRequestsId).find("#btnOnGoingInspectionVisitRequestsFilter").click();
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
    var send_form_date_value = document.getElementById("send-from-date-search-filter").value;
    var send_to_date_value = document.getElementById("send-to-date-search-filter").value;
    var inspectionSiteType = document.getElementById("inspectionSiteType").getAttribute("data-holder");
    var inspectionSite = document.getElementById("inspectionSite").getAttribute("data-holder");
    var inspectionType = document.getElementById("inspectionType").getAttribute("data-holder");
    var inspector = document.getElementById("inspector").getAttribute("data-holder");
    var searchText = document.getElementById(componentDiv + "_txtSearch").value;


    PushSearchCriteria("InstanceId", request_id_value, formContent);
    PushSearchCriteria("SendFromDate", send_form_date_value, formContent);
    PushSearchCriteria("SendToDate", send_to_date_value, formContent);
    PushSearchCriteria("InspectionSiteTypeID", inspectionSiteType, formContent);
    PushSearchCriteria("InspectionSiteID", inspectionSite, formContent);
    PushSearchCriteria("InspectionTypeID", inspectionType, formContent);
    PushSearchCriteria("InspectorUserAccountID", inspector, formContent);
    PushSearchCriteria("SearchText", searchText, formContent);

    return formContent;
}

function PushSearchCriteria(key, value, formContent) {
    if (value) { // This checks for both non-empty and not undefined/null/falsey values
        formContent.searchCriterias.push({ key: key, value: value.toString() });
    }
}

