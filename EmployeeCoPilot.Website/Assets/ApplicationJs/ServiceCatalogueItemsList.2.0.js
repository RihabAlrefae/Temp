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

        if (data.formComponentContainers[componentIndex].componentUniqueID == "divServiceCatalogueItemsList") {
            ajaxCallMessage.successCallBack = populateSearchResult;
            ajaxCallMessage.failureCallBack = populateSearchResult;
        }

        else {
            continue;
        }
        performAjaxCall(ajaxCallMessage);
    }
}

function loadServiceCatalogueItemsSearchParam(data) {

    const formContent = new FormContent();

    formContent.FormEncoder = document.getElementById("hdnFormCode").value;

    formContent.actionControlId = data.actionControlId;
    formContent.pageIndex = 0;
    formContent.pageSize = 100000;

    if (document.getElementById("txtSearchServiceCatalogueItemText").value != "") {
        formContent.searchCriterias.push(
            {
                key: "SearchText",
                value: document.getElementById("txtSearchServiceCatalogueItemText").value.toString()
            }
        );
    }

    formContent.additionalData = document.getElementById("txtSearchServiceCatalogueItemText").value;

    return formContent;
}

function searchServiceCatalogueItem() {
    if (document.getElementById("btnSearchServiceCatalogueItem") != null)
        document.getElementById("btnSearchServiceCatalogueItem").click();
}

function populateSearchResult(data) {
    document.getElementById("divServiceCatalogueItemsList").innerHTML = data.html;
}

function getServiceCatalogueItemsFilter(data) {
    return sendPaginationFilterCatalogueItem(data, "divServiceCatalogueItemsList");
}

function sendPaginationFilterCatalogueItem(data, componentDiv) {
    const formContent = new FormContent();

    formContent.FormEncoder = document.getElementById("hdnFormCode").value;
    formContent.actionControlId = data.actionControlId;

    var pageIndex = $("#" + componentDiv).find("#" + data.actionControlId).attr("data-page-index");
    formContent.pageIndex = (pageIndex) ? pageIndex : 0;
    formContent.pageSize = 10;

    PushSearchCriteria("BaseServiceId", document.getElementById("base-service-search-filter").value, formContent);
    PushSearchCriteria("ServiceName", document.getElementById("service-name-search-filter").value, formContent);
    PushSearchCriteria("ServiceCode", document.getElementById("service-code-search-filter").value, formContent);
    PushSearchCriteria("BusinessOwnerId", document.getElementById("service-owner-search-filter").value, formContent);
    PushSearchCriteria("PackageId", document.getElementById("service-package-search-filter").value, formContent);
    PushSearchCriteria("ServiceTypeId", document.getElementById("service-type-search-filter").value, formContent);
    PushSearchCriteria("ServiceClassificationId", document.getElementById("service-classification-search-filter").value, formContent);
    PushSearchCriteria("OnlyLastVersion", document.getElementById("service-last-version-search-filter").checked, formContent);
    PushSearchCriteria("SearchText", document.getElementById("txtSearchServiceCatalogueItemText").value, formContent);

    return formContent;
}

$(document).on("click", ".btn-start-workflow", function (e) {
    e.preventDefault();

    const triggerButtonId = $(this).data("trigger-button-id");
    Swal.fire(
        {
            title: "سيتم انشاء طلب جديد, هل انت متأكد",
            icon: "question",
            confirmButtonText: "نعم, ابدأ",
            cancelButtonText: "الغاء",
            showCancelButton: true,
        }).then((result) => {
            if (result.dismiss == 'cancel') {
                return;
            }
            if (result) {
                document.getElementById(triggerButtonId).click();
            }
        });
});
function startWorkflow(data) {
    
    const formContent = new FormContent();
    var startbutton = document.getElementById(data.actionControlId);
    formContent.ObjectId = startbutton.attributes["data-value"].value;
    formContent.FormEncoder = document.getElementById("hdnFormCode").value;
    return formContent;
}

// Advance Search Events

$(document).on("click", "#advance-search-btn", function () {
    toogleAdvanceSearchBtnStyle("search");
    // call first page action of each tab 
    $("#divServiceCatalogueItemsList").find("#btnGetServiceCatalogueItemsFilter").click();
});

$(document).on("click", "#cancel-search-btn", function () {

    toogleAdvanceSearchBtnStyle("reset");
    $(':input', '#serviceCatalogueItemsFilterForm')
        .not(':button, :submit, :reset, :hidden')
        .val('')
        .removeAttr('selected');

    $("#divServiceCatalogueItemsList").find("#btnGetServiceCatalogueItemsFilter").click();
});
function PushSearchCriteria(key, value, formContent) {
    if (value) { // This checks for both non-empty and not undefined/null/falsey values
        formContent.searchCriterias.push({ key: key, value: value.toString() });
    }
}


function downloadTableExcelsheet(id, reportCode) {
    var tableHTML = document.getElementById(id).innerHTML;

    const cardBuilderRequest = {
        commonRequestMessage: tableHTML
    };

    var header = createHeader();

    fetch(webAPIURL + 'UIBuilder/DownloadTableExcelsheet', {
        method: 'POST',
        headers: header,
        body: JSON.stringify(prepareData(cardBuilderRequest))
    })
        .then(response => {
            if (!response.ok) {
                throw new Error(`Error: ${response.statusText}`);
            }
            return response.blob(); // Return the Blob promise
        })
        .then(blob => {
            // Create a download link and trigger download
            const downloadUrl = window.URL.createObjectURL(blob);
            const a = document.createElement("a");
            a.href = downloadUrl;
            a.download = reportCode + ".xlsx"; // Default file name
            document.body.appendChild(a);
            a.click();
            document.body.removeChild(a);
        })
        .catch(error => console.error('Error:', error));
}

