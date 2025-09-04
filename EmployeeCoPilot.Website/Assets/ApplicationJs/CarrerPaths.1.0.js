function beginFormInit(data) {

    //populate the content html
    document.getElementById('mainContent').innerHTML = data.contentHTML;

    for (var componentIndex = 0; componentIndex < data.formComponentContainers.length; componentIndex++) {

        const ajaxCallMessage = new AjaxCallMessage();

        const uiRenderContainer = new UIRenderContainer();

        uiRenderContainer.applicationFormComponentId = data.formComponentContainers[componentIndex].applicationFormComponentId;
        //uiRenderContainer.formEncoder = document.getElementById("hdnFormCode").value;
        uiRenderContainer.commonRequestMessage = "";
        ajaxCallMessage.data = uiRenderContainer;
        ajaxCallMessage.additionalData = "";
        ajaxCallMessage.url = `${webAPIURL}${data.formComponentContainers[componentIndex].url}`;

        if (data.formComponentContainers[componentIndex].componentUniqueID == "treeComponent") {
            ajaxCallMessage.successCallBack = populatetreeComponent;
            ajaxCallMessage.failureCallBack = populatetreeComponent;
        }
        else if (data.formComponentContainers[componentIndex].componentUniqueID == "divCarrerPathPositions") {
            ajaxCallMessage.successCallBack = populatePositions;
            ajaxCallMessage.failureCallBack = populatePositions;
        }  
        else if (data.formComponentContainers[componentIndex].componentUniqueID == "divPositionRequiredSkills") {
            ajaxCallMessage.successCallBack = populatePositionRequiredSkills;
            ajaxCallMessage.failureCallBack = populatePositionRequiredSkills;
        } 
        else if (data.formComponentContainers[componentIndex].componentUniqueID == "divPositionTrainingProgramsComponent") {
            ajaxCallMessage.successCallBack = populatePositionTrainingProgramsComponent;
            ajaxCallMessage.failureCallBack = populatePositionTrainingProgramsComponent;
        }
        else if (data.formComponentContainers[componentIndex].componentUniqueID == "divPositionBehavioralCompetenciesComponent") {
            ajaxCallMessage.successCallBack = populatePositionBehavioralCompetenciesComponent;
            ajaxCallMessage.failureCallBack = populatePositionBehavioralCompetenciesComponent;
        }
        else if (data.formComponentContainers[componentIndex].componentUniqueID == "divPositionLeadershipCompetenciesComponent") {
            ajaxCallMessage.successCallBack = populatePositionLeadershipCompetenciesComponent;
            ajaxCallMessage.failureCallBack = populatePositionLeadershipCompetenciesComponent;
        }
        else {
            continue;
        }

        performAjaxCall(ajaxCallMessage);
    }
}

function showPosition(control) {
    // Hide all
    document.querySelectorAll('.step-panel').forEach(panel => {
        panel.classList.add('d-none');
    });

    // Show selected
    document.getElementById('step-' + control.attributes["data-record"].value).classList.remove('d-none');

    // Highlight active step
    document.querySelectorAll('.stepper-item').forEach(btn => {
        btn.classList.remove('active', 'btn-primary');
        //btn.classList.add('btn-outline-secondary');
    });


    const activeBtn = document.querySelectorAll('.stepper-item')[(control.attributes["data-record"].value) - 1];
    activeBtn.classList.add('active','text-white');
    // activeBtn.classList.remove('btn-outline-secondary');


    document.getElementById('divRequiredSkills').classList.remove('d-none');
    document.getElementById('divTrainingPrograms').classList.remove('d-none');
    document.getElementById('divPositionLeadershipCompetencies').classList.remove('d-none');
    document.getElementById('divBehavioralCompetencies').classList.remove('d-none');

    const uiRenderContainer = new UIRenderContainer();
    const ajaxCallMessage = new AjaxCallMessage();

    uiRenderContainer.objectId = control.attributes["data-value"].value;
    ajaxCallMessage.data = uiRenderContainer;
    ajaxCallMessage.additionalData = "";
    ajaxCallMessage.url = webAPIURL + 'CareerPath/GetPositionRequiredSkills';
    ajaxCallMessage.successCallBack = populatePositionRequiredSkills;
    ajaxCallMessage.failureCallBack = populatePositionRequiredSkills;
    performAjaxCall(ajaxCallMessage);

    const ajaxCallMessage1 = new AjaxCallMessage();

    ajaxCallMessage1.data = uiRenderContainer;
    ajaxCallMessage1.additionalData = "";
    ajaxCallMessage1.url = webAPIURL + 'CareerPath/GetPositionBehavioralCompetencies';
    ajaxCallMessage1.successCallBack = populatePositionBehavioralCompetenciesComponent;
    ajaxCallMessage1.failureCallBack = populatePositionBehavioralCompetenciesComponent;
    performAjaxCall(ajaxCallMessage1); 
                                             
    const ajaxCallMessage2 = new AjaxCallMessage();
    ajaxCallMessage2.data = uiRenderContainer;
    ajaxCallMessage2.additionalData = "";
    ajaxCallMessage2.url = webAPIURL + 'CareerPath/GetPositionLeadershipCompetencies';
    ajaxCallMessage2.successCallBack = populatePositionLeadershipCompetenciesComponent;
    ajaxCallMessage2.failureCallBack = populatePositionLeadershipCompetenciesComponent;
    performAjaxCall(ajaxCallMessage2);
                                            
    const ajaxCallMessage3 = new AjaxCallMessage();
    ajaxCallMessage3.data = uiRenderContainer;
    ajaxCallMessage3.additionalData = "";
    ajaxCallMessage3.url = webAPIURL + 'CareerPath/GetPositionTrainingPrograms';
    ajaxCallMessage3.successCallBack = populatePositionTrainingProgramsComponent;
    ajaxCallMessage3.failureCallBack = populatePositionTrainingProgramsComponent;
    performAjaxCall(ajaxCallMessage3);

}
function getPositions(control) {
    const uiRenderContainer = new UIRenderContainer();
    const ajaxCallMessage = new AjaxCallMessage();

    uiRenderContainer.objectId = control.attributes["data-value"].value;
    uiRenderContainer.componentUniqueID = control.attributes["data-component-uniqueid"].value;
    ajaxCallMessage.data = uiRenderContainer;
    ajaxCallMessage.additionalData = "";
    ajaxCallMessage.url = webAPIURL + 'CareerPath/GetPositions';
    ajaxCallMessage.successCallBack = populatePositions;
    ajaxCallMessage.failureCallBack = populatePositions;
    performAjaxCall(ajaxCallMessage);
   
}
function populatetreeComponent(data) {
    document.getElementById("treeComponent").innerHTML = data.html;
}

function populatePositions(data) {
    if (document.getElementById("divCarrerPathPositions") != null) {
        document.getElementById("divCarrerPathPositions").innerHTML = data.html;
    }

    document.getElementById('divRequiredSkills').classList.add('d-none');
    document.getElementById('divTrainingPrograms').classList.add('d-none');
    document.getElementById('divPositionLeadershipCompetencies').classList.add('d-none');
    document.getElementById('divBehavioralCompetencies').classList.add('d-none');

    const activeBtn = document.querySelectorAll('.stepper-item')[0];
    if (activeBtn != null) {
        activeBtn.classList.add('active', 'btn-primary');
        showPosition(activeBtn);
    }
}   
function populatePositionRequiredSkills(data) {
    if (document.getElementById("divPositionRequiredSkills") != null) {
        document.getElementById("divPositionRequiredSkills").innerHTML = data.html;
    }
}    
function populatePositionTrainingProgramsComponent(data) {
    if (document.getElementById("divPositionTrainingProgramsComponent") != null) {
        document.getElementById("divPositionTrainingProgramsComponent").innerHTML = data.html;
    }
}    
function populatePositionLeadershipCompetenciesComponent(data) {
    if (document.getElementById("divPositionLeadershipCompetenciesComponent") != null) {
        document.getElementById("divPositionLeadershipCompetenciesComponent").innerHTML = data.html;
    }
}    
function populatePositionBehavioralCompetenciesComponent(data) {
    if (document.getElementById("divPositionBehavioralCompetenciesComponent") != null) {
        document.getElementById("divPositionBehavioralCompetenciesComponent").innerHTML = data.html;
    }
}
// document.addEventListener('click', function (e) {
//     const toggle = e.target.closest('.tree-toggle');
//     if (!toggle) return;

//     const parentTd = toggle.closest('td.tree-node');
//     if (!parentTd) return;

//     const childTbody = parentTd.querySelector('.tree-children');
//     if (!childTbody) return;

    

//     childTbody.classList.toggle('open');
// });

document.addEventListener('click', function (e) {
    console.log("Clicked:", e.target);
    const toggle = e.target.closest('.tree-toggle');
    if (!toggle) return;

    const parentTd = toggle.closest('td.tree-node');
    if (!parentTd) return;

    const childTbody = parentTd.querySelector('.tree-children');
    if (!childTbody) return;

    
    // Toggle the open class on the children
    const isOpen = childTbody.classList.toggle('open');

    // Find the icon element and toggle its class
    const icon = toggle.querySelector('.toggle-icon');
    if (icon) {
        icon.classList.toggle('bx-chevron-right', !isOpen);
        icon.classList.toggle('bx-chevron-down', isOpen);
    }
});
