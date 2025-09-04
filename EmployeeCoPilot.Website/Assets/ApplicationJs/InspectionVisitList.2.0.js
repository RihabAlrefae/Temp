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

        if (data.formComponentContainers[componentIndex].componentUniqueID == "divInspectionVisitsList") {
            ajaxCallMessage.successCallBack = populateListResult;
            ajaxCallMessage.failureCallBack = populateListResult;
        }
        else {
            continue;
        }

        performAjaxCall(ajaxCallMessage);
    }
}


function loadInspectionSearchParam(data) {
    return SendPaginationFilterRequest(data, "divInspectionVisitsList");

}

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

    //clear the sites & types if changed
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
    document.getElementById(autoCompleteControlId).style.width = document.getElementById(inputControlId).offsetWidth + "px"; // Set dropdown width to input field width
    document.getElementById(autoCompleteControlId).style.left = document.getElementById(inputControlId).getBoundingClientRect().left + "px"; // Align left position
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

function populateListResult(data) {
    document.getElementById("divInspectionVisitsList").innerHTML = data.html;

    const historyFinalChartElements = document.querySelectorAll('.final-chart');

    historyFinalChartElements.forEach(function (itemElement) {
        initChart(itemElement, "CATEGORY");
    });

}

function searchCompletedVisits() {
    $("#divInspectionVisitsList").find("#btnGetInspectionVisitFilter").click();
}

$(document).on("click", "#advance-search-btn", function () {
    toogleAdvanceSearchBtnStyle("search");
    // call first page action of each tab 
    $("#divInspectionVisitsList").find("#btnGetInspectionVisitFilter").click();
});

$(document).on("click", "#cancel-search-btn", function () {
    toogleAdvanceSearchBtnStyle("reset");

    $(':input', '#inspectionVisitsFilterForm')
        .not(':button, :submit, :reset, :hidden')
        .val('')
        .removeAttr('checked')
        .removeAttr('selected');
    $("#inspectionVisitsFilterForm").find("#inspectionSiteType").attr("data-holder", "");
    $("#inspectionVisitsFilterForm").find("#inspectionSite").attr("data-holder", "");
    $("#inspectionVisitsFilterForm").find("#inspectionType").attr("data-holder", "");
    $("#inspectionVisitsFilterForm").find("#inspector").attr("data-holder", "");
    hideControl('inspectionSiteTypeAutocompleteDropdown');
    hideControl('inspectionSiteAutocompleteDropdown');
    hideControl('inspectionTypeAutocompleteDropdown');
    hideControl('inspectorAutocompleteDropdown');

    disableControl('inspectionSite');
    disableControl('inspectionType');
    disableControl('inspector');

    $("#divInspectionVisitsList").find("#btnGetInspectionVisitFilter").click();
});


function initChart(chartItem, chartType) {
    var chartItemAssesmentValue = chartItem.attributes["value"].value;


    const bootstrapColors = {
        primary: '#696cff',
        secondary: '#8592a3',
        success: '#71dd37',
        info: '#03c3ec',
        warning: '#ffab00',
        danger: '#ff3e1d',
    };


    var height = 70;
    var width = 70;
    var hollowSize = '60%';
    var dataLabelValueFontSize = '14px';
    var dataLabelValueOffsetY = 4;
    var fillColor = bootstrapColors.secondary;

    if (chartType == 'CATEGORY') {
        height = 82;
        width = 82;
        hollowSize = '72%';
        dataLabelValueFontSize = '12px';
        dataLabelValueOffsetY = 5;
        fillColor = bootstrapColors.primary;
    } else if (chartType == 'TOTAL') {
        height = 90;
        width = 90;
        hollowSize = '70%';
        dataLabelValueFontSize = '15px';
        dataLabelValueOffsetY = 6;
        fillColor = bootstrapColors.info;
    }


    // --- ApexCharts Options ---
    var options = {
        chart: {
            height: height, // Key: Significantly reduced height to match image size
            width: width,  // Key: Set width explicitly for a perfect circle
            type: 'radialBar',
            sparkline: {
                enabled: true // Keeps it compact without extra labels/axes
            },
            parentHeightOffset: 0, // Critical for tight spacing
        },
        series: [chartItemAssesmentValue],

        plotOptions: {
            radialBar: {
                startAngle: -90,
                endAngle: 270,
                hollow: {
                    margin: 0,
                    size: hollowSize, // Adjusted for similar bar thickness
                    background: '#fff', // White background for hollow
                    position: 'front',
                    dropShadow: {
                        enabled: false, // Image doesn't show shadow, so disable
                    }
                },
                track: {
                    background: '#eceff1', // Light grey from image for the track
                    strokeWidth: '100%',   // Fill the track completely
                    opacity: 1,
                    margin: 0,             // No margin for track
                },
                dataLabels: {
                    show: true,
                    name: {
                        show: false // No label needed
                    },
                    value: {
                        show: true,
                        fontSize: dataLabelValueFontSize, // Font size to match 35% in image
                        fontWeight: 530,  // Match boldness
                        color: '#333',    // Dark grey text color for the value
                        offsetY: dataLabelValueOffsetY,       // Centered
                        formatter: function (val) {
                            return val + '%';
                        }
                    },
                    total: {
                        show: false
                    }
                }
            }
        },
        fill: {
            type: 'solid',
            // Dynamic color based on value, using Bootstrap's color palette
            colors: [function ({ value, seriesIndex, w }) {
                if (value <= 20)
                    return bootstrapColors.danger;
                else if (value > 20 && value <= 50)
                    return bootstrapColors.warning;
                else if (value > 50)
                    return bootstrapColors.info;
                return fillColor;
            }]
        },
        stroke: {
            lineCap: 'round', // Rounded ends
            width: 5,         // Adjusted for bar thickness
        },
        tooltip: {
            enabled: false // No tooltip needed
        },
        // No labels property needed
    };
    var chartId = chartItem.attributes["id"].value;
    var chart = new ApexCharts(chartItem, options);

    chart.render();

}
