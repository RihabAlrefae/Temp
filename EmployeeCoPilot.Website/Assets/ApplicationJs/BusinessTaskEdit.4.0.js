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

        if (data.formComponentContainers[componentIndex].componentUniqueID == "divTaskBasicDetails") {
            ajaxCallMessage.successCallBack = populateTaskBasicDetails;
            ajaxCallMessage.failureCallBack = populateTaskBasicDetails;
        }
        else if (data.formComponentContainers[componentIndex].componentUniqueID == "divTaskExtraFields") {
            ajaxCallMessage.successCallBack = populateTaskExtraFields;
            ajaxCallMessage.failureCallBack = populateTaskExtraFields;
        }
        else {
            continue;
        }

        performAjaxCall(ajaxCallMessage);
    }
}

function populateTaskBasicDetails(data) {
    document.getElementById("divTaskBasicDetails").innerHTML = data.html;
}

function populateTaskExtraFields(data) {
    if (document.getElementById("divTaskExtraFields") != null) {
        document.getElementById("divTaskExtraFields").innerHTML = data.html;
    }
}

function saveBasicDetails(data) {
    const formContent = new FormContent();

    formContent.FormEncoder = document.getElementById("hdnFormCode").value;

    var saveButton = document.getElementById(data.actionControlId);

    const componentContent = new ComponentContent();

    componentContent.componentUnqiueId = "divTaskBasicDetails";

    formContent.componentContents.push(captureComponentContent(componentContent));

    formContent.actionControlId = data.actionControlId;

    return formContent;
}


function saveExtraField(data) {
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

function addExtraField(data) {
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

function refreshExtraFields(data) {
    document.getElementById("btnRefreshExtraField").click();
}

function refreshExtraField() {
    const formContent = new FormContent();

    formContent.FormEncoder = document.getElementById("hdnFormCode").value;

    return formContent;
}

function setExternalSource() {
    if (document.getElementById("drpSources").selectedOptions[0].attributes["code"].value != "EXTERNAL") {
        disableControl("drpExternalSources");
        document.getElementById("drpExternalSources").value = "";
    }
    else {
        enableControl("drpExternalSources");
    }
}