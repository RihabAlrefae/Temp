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

        if (data.formComponentContainers[componentIndex].componentUniqueID == "divInspectionVisitDetails") {
            ajaxCallMessage.successCallBack = populateInspectionVistDetails;
            ajaxCallMessage.failureCallBack = populateInspectionVistDetails;
        }
        else {
            continue;
        }

        performAjaxCall(ajaxCallMessage);
    }
}

function populateInspectionVistDetails(data) {
    document.getElementById("divInspectionVisitDetails").innerHTML = data.html;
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


function saveInspectionVisitBasicDetails(data) {
    const formContent = new FormContent();

    formContent.FormEncoder = document.getElementById("hdnFormCode").value;

    var saveButton = document.getElementById(data.actionControlId);

    const componentContent = new ComponentContent();

    componentContent.componentUnqiueId = "divInspectionVisitDetails";

    formContent.componentContents.push(captureComponentContent(componentContent));

    formContent.actionControlId = data.actionControlId;

    return formContent;
}

function adjustAutocompleteDropdownWidth(autoCompleteControlId, inputControlId) {
    document.getElementById(autoCompleteControlId).style.width = document.getElementById(inputControlId).offsetWidth + "px"; // Set dropdown width to input field width
    document.getElementById(autoCompleteControlId).style.left = document.getElementById(inputControlId).getBoundingClientRect().left + "px"; // Align left position
}


function calcEndTime(timeSpan) {
    const startTimeInput = document.getElementById('dtScheduledTimeStart');
    const endTimeInput = document.getElementById('dtScheduledTimeEnd');

    // Get the selected time from the first input
    const startTimeString = startTimeInput.value;

    // If no time is selected, do nothing
    if (!startTimeString) {
        return;
    }

    // Create a Date object from the selected time string.
    // We use a dummy date (e.g., today) and just work with the time part.
    const [hours, minutes] = startTimeString.split(':').map(Number);
    const startDate = new Date();
    startDate.setHours(hours, minutes, 0, 0);

    // Calculate the minutes to add from the timeSpan parameter
    const minutesToAdd = timeSpan * 60;

    // Add the minutes to the Date object
    const newDate = new Date(startDate.getTime() + minutesToAdd * 60000);

    // Get the new hours and minutes
    const newHours = newDate.getHours();
    const newMinutes = newDate.getMinutes();

    // Format the new time to "HH:mm" with leading zeros if needed
    const formattedHours = String(newHours).padStart(2, '0');
    const formattedMinutes = String(newMinutes).padStart(2, '0');
    const newTimeString = `${formattedHours}:${formattedMinutes}`;

    // Set the new calculated time in the second input
    endTimeInput.value = newTimeString;
}