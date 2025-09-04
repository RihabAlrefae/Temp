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

        if (data.formComponentContainers[componentIndex].componentUniqueID == "divBusinessRequirementBasicDetails") {
            ajaxCallMessage.successCallBack = populateBusinessRequirementBasicDetails;
            ajaxCallMessage.failureCallBack = populateBusinessRequirementBasicDetails;
        } else if (data.formComponentContainers[componentIndex].componentUniqueID == "divBusinessRequirementReasons") {
            ajaxCallMessage.successCallBack = populateBusinessRequirementReasons;
            ajaxCallMessage.failureCallBack = populateBusinessRequirementReasons;
        }
        else if (data.formComponentContainers[componentIndex].componentUniqueID == "divBusinessRequirementDomains") {
            ajaxCallMessage.successCallBack = populateBusinessRequirementDomains;
            ajaxCallMessage.failureCallBack = populateBusinessRequirementDomains;
        }
        else if (data.formComponentContainers[componentIndex].componentUniqueID == "divBusinessRequirementObjectives") {
            ajaxCallMessage.successCallBack = populateBusinessRequirementObjectives;
            ajaxCallMessage.failureCallBack = populateBusinessRequirementObjectives;
        }

        else {
            continue;
        }

        performAjaxCall(ajaxCallMessage);
    }
}

function populateBusinessRequirementBasicDetails(data) {
    document.getElementById("divBusinessRequirementBasicDetails").innerHTML = data.html;
}

function populateBusinessRequirementReasons(data) {
    if (document.getElementById("divBusinessRequirementReasons") != null) {
        document.getElementById("divBusinessRequirementReasons").innerHTML = data.html;
    }
}

function populateBusinessRequirementDomains(data) {
    if (document.getElementById("divBusinessRequirementDomains") != null) {
        document.getElementById("divBusinessRequirementDomains").innerHTML = data.html;
    }
}

function populateBusinessRequirementObjectives(data) {
    if (document.getElementById("divBusinessRequirementObjectives") != null) {
        document.getElementById("divBusinessRequirementObjectives").innerHTML = data.html;
    }
}

function saveBasicDetails(data) {
    const formContent = new FormContent();

    formContent.FormEncoder = document.getElementById("hdnFormCode").value;

    var saveButton = document.getElementById(data.actionControlId);

    const componentContent = new ComponentContent();

    componentContent.componentUnqiueId = "divBusinessRequirementBasicDetails";

    formContent.componentContents.push(captureComponentContent(componentContent));

    formContent.actionControlId = data.actionControlId;

    return formContent;
}


function saveBusinessRequirementReason(data) {
    const formContent = new FormContent();

    formContent.FormEncoder = document.getElementById("hdnFormCode").value;

    var saveButton = document.getElementById(data.actionControlId);

    const componentContent = new ComponentContent();

    componentContent.componentUnqiueId = saveButton.attributes["data-component-content"].value;

    formContent.componentContents.push(captureComponentContent(componentContent));

    componentContent.componentUnqiueId = saveButton.attributes["data-component-uniqueid"].value;

    formContent.actionControlId = data.actionControlId;

    formContent.ObjectId = saveButton.attributes["data-value"].value;

    return formContent;
}

function refreshBusinessRequirementReasons(data) {
    document.getElementById("btnRefreshBusniessRequirementReasons").click();
}

function refreshBusinessRequirementDomains(data) {
    document.getElementById("btnRefreshBusniessRequirementDomains").click();
}

function refreshBusinessRequirementObjectives(data) {
    document.getElementById("btnRefreshBusniessRequirementObjectives").click();
}

function refreshBusinessRequirementReason() {
    const formContent = new FormContent();

    formContent.FormEncoder = document.getElementById("hdnFormCode").value;

    return formContent;
}

function populateSectors(data) {
    document.getElementById("sectorAutocompleteDropdown").innerHTML = data.html;
    document.getElementById("sectorAutocompleteDropdown").style.display = 'block';
    adjustSectorDropdownWidth("sectorAutocompleteDropdown", "businessRequirementSector");
}

function populateDepartments(data) {
    document.getElementById("departmentAutocompleteDropdown").innerHTML = data.html;
    document.getElementById("departmentAutocompleteDropdown").style.display = 'block';
    adjustSectorDropdownWidth("departmentAutocompleteDropdown", "businessRequirementDepartment");
}

function populateSections(data) {
    document.getElementById("sectionAutocompleteDropdown").innerHTML = data.html;
    document.getElementById("sectionAutocompleteDropdown").style.display = 'block';
    adjustSectorDropdownWidth("sectionAutocompleteDropdown", "businessRequirementSection");
}


function adjustSectorDropdownWidth(autoCompleteControlId, inputControlId) {
    document.getElementById(autoCompleteControlId).style.width = document.getElementById(inputControlId).offsetWidth + "px"; // Set dropdown width to input field width
    document.getElementById(autoCompleteControlId).style.left = document.getElementById(inputControlId).getBoundingClientRect().left + "px"; // Align left position
}

function hideControl(controlId) {
    document.getElementById(controlId).style.display = 'none';
}

function filterSectors(data) {
    const formContent = new FormContent();

    formContent.FormEncoder = document.getElementById("hdnFormCode").value;

    //formContent.additionalData = document.getElementById("businessRequirementSector").value;

    formContent.searchCriterias.push(
        {
            key: "SearchText",
            value: document.getElementById("businessRequirementSector").value
        }
    );

    return formContent;
}

function filterDepartments(data) {
    const formContent = new FormContent();

    formContent.FormEncoder = document.getElementById("hdnFormCode").value;

    formContent.searchCriterias.push(
        {
            key: "SectorId",
            value: document.getElementById("businessRequirementSector").attributes["data-holder"].value
        }
    );

    formContent.searchCriterias.push(
        {
            key: "SearchText",
            value: document.getElementById("businessRequirementDepartment").value
        }
    );

    return formContent;
}

function filterSections(data) {
    const formContent = new FormContent();

    formContent.FormEncoder = document.getElementById("hdnFormCode").value;

    formContent.searchCriterias.push(
        {
            key: "DepartmentId",
            value: document.getElementById("businessRequirementDepartment").attributes["data-holder"].value
        }
    );

    formContent.searchCriterias.push(
        {
            key: "SearchText",
            value: document.getElementById("businessRequirementSection").value
        }
    );

    return formContent;
}

function setSector(value) {
    document.getElementById("businessRequirementSector").value = document.getElementById("SectorItemText_" + value).innerHTML;

    var oldValue = "";

    oldValue = document.getElementById("businessRequirementSector").attributes["data-holder"].value;

    document.getElementById("businessRequirementSector").setAttribute("data-holder", value);

    hideControl('sectorAutocompleteDropdown');

    //clear the department & section if changed

    if (value != oldValue) {
        document.getElementById("businessRequirementDepartment").setAttribute("data-holder", "");
        document.getElementById("businessRequirementDepartment").value = "";

        document.getElementById("businessRequirementSection").setAttribute("data-holder", "");
        document.getElementById("businessRequirementSection").value = "";
    }

}

function setDepartment(value) {
    document.getElementById("businessRequirementDepartment").value = document.getElementById("DepartmentItemText_" + value).innerHTML;

    var oldValue = "";

    oldValue = document.getElementById("businessRequirementDepartment").attributes["data-holder"].value;

    document.getElementById("businessRequirementDepartment").setAttribute("data-holder", value);

    hideControl('departmentAutocompleteDropdown');

    //clear the section if changed

    if (value != oldValue) {
        document.getElementById("businessRequirementSection").setAttribute("data-holder", "");
        document.getElementById("businessRequirementSection").value = "";
    }
}

function setSection(value) {
    document.getElementById("businessRequirementSection").value = document.getElementById("SectionItemText_" + value).innerHTML;
    document.getElementById("businessRequirementSection").setAttribute("data-holder", value);
    hideControl('sectionAutocompleteDropdown');
}