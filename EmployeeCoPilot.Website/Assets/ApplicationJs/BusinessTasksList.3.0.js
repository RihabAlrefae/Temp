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

        if (data.formComponentContainers[componentIndex].componentUniqueID == "divPendingTasks") {
            ajaxCallMessage.successCallBack = populatePendingTasks;
            ajaxCallMessage.failureCallBack = populatePendingTasks;
        }
        else if (data.formComponentContainers[componentIndex].componentUniqueID == "pendingTasksSummary") {
            ajaxCallMessage.successCallBack = populatePendingTasksSummary;
            ajaxCallMessage.failureCallBack = populatePendingTasksSummary;
        } else if (data.formComponentContainers[componentIndex].componentUniqueID == "lateTasksSummary") {
            ajaxCallMessage.successCallBack = populateLateTasksSummary;
            ajaxCallMessage.failureCallBack = populateLateTasksSummary;
        }
        else if (data.formComponentContainers[componentIndex].componentUniqueID == "inQueueTasksSummary") {
            ajaxCallMessage.successCallBack = populateInQueueTasksSummary;
            ajaxCallMessage.failureCallBack = populateInQueueTasksSummary;
        }
        else if (data.formComponentContainers[componentIndex].componentUniqueID == "completedTasksSummary") {
            ajaxCallMessage.successCallBack = populateCompletedTasksSummary;
            ajaxCallMessage.failureCallBack = populateCompletedTasksSummary;
        }
        else {
            continue;
        }

        performAjaxCall(ajaxCallMessage);
    }
}

function populatePendingTasks(data) {
    document.getElementById("divPendingTasks").innerHTML = data.html;
}

function populatePendingTasksSummary(data) {
    document.getElementById("pendingTasksSummary").innerHTML = data.html;
}

function populateLateTasksSummary(data) {
    document.getElementById("lateTasksSummary").innerHTML = data.html;

}

function populateInQueueTasksSummary(data) {
    document.getElementById("inQueueTasksSummary").innerHTML = data.html;
}
function populateCompletedTasksSummary(data) {
    document.getElementById("completedTasksSummary").innerHTML = data.html;
}

function populateLateTasks(data) {
    document.getElementById("divLateTasks").innerHTML = data.html;
}

function searchTasks() {
    document.getElementById("btnSearchTasks").click();
}

function loadTasksSearchParam(data) {

    const formContent = new FormContent();

    formContent.FormEncoder = document.getElementById("hdnFormCode").value;

    formContent.actionControlId = data.actionControlId;


    if (document.getElementById("txtSearchTaskText").value != "") {
        formContent.searchCriterias.push(
            {
                key: "SearchText",
                value: document.getElementById("txtSearchTaskText").value.toString()
            }
        );
    }
    formContent.searchCriterias.push(
        {
            key: "ShowCompleted",
            value: "True".toString()
        }
    );

    formContent.additionalData = document.getElementById("txtSearchTaskText").value;

    return formContent;
}