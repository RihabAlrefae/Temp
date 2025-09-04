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

        if (data.formComponentContainers[componentIndex].componentUniqueID == "divUserDetails") {
            ajaxCallMessage.successCallBack = populateUserDetails;
            ajaxCallMessage.failureCallBack = populateUserDetails;
        }

        else if (data.formComponentContainers[componentIndex].componentUniqueID == "divUserRoles") {

            ajaxCallMessage.successCallBack = populateUserRoles;
            ajaxCallMessage.failureCallBack = populateUserRoles;
        }

        else {
            continue;
        }
        performAjaxCall(ajaxCallMessage);
    }

}

function populateUserDetails(data) {
    document.getElementById("divUserDetails").innerHTML = data.html;
}

function populateUserRoles(data) {
    document.getElementById("divUserRoles").innerHTML = data.html;
}

function saveUserProfileBasicDetails(data) {
    const formContent = new FormContent();

    formContent.FormEncoder = document.getElementById("hdnFormCode").value;

    var saveButton = document.getElementById(data.actionControlId);

    const componentContent = new ComponentContent();

    componentContent.componentUnqiueId = "divUserDetails";

    formContent.componentContents.push(captureComponentContent(componentContent));

    formContent.actionControlId = data.actionControlId;

    return formContent;
}





