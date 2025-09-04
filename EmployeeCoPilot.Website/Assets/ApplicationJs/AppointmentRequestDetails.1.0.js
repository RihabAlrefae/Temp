const divServiceCatalogueRequestTrailId = "divRequestTrail";
const divServiceCataloguetStatusWizardId = "divRequestStatusWizard";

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

        if (data.formComponentContainers[componentIndex].componentUniqueID == divServiceCatalogueRequestTrailId) {
            ajaxCallMessage.successCallBack = populateRequestTrail;
            ajaxCallMessage.failureCallBack = populateRequestTrail;
        }
        else if (data.formComponentContainers[componentIndex].componentUniqueID == divServiceCataloguetStatusWizardId) {
            ajaxCallMessage.successCallBack = populateRequestStatusWizard;
            ajaxCallMessage.failureCallBack = populateRequestStatusWizard;
        }
        else if (data.formComponentContainers[componentIndex].componentUniqueID == "divAppointmentDetails") {
            ajaxCallMessage.successCallBack = populateAppointmentDetails;
            ajaxCallMessage.failureCallBack = populateAppointmentDetails;
        }
        else if (data.formComponentContainers[componentIndex].componentUniqueID == "divAppointmentOutCome") {
            ajaxCallMessage.successCallBack = populateAppointmentOutCome;
            ajaxCallMessage.failureCallBack = populateAppointmentOutCome;
        }
        else if (data.formComponentContainers[componentIndex].componentUniqueID == "divStepCommentSection") {
            ajaxCallMessage.successCallBack = populateStepCommentSection;
            ajaxCallMessage.failureCallBack = populateStepCommentSection;
        }
        else {
            continue;
        }
        performAjaxCall(ajaxCallMessage);
    }
}

function populateRequestTrail(data) {
    document.getElementById(divServiceCatalogueRequestTrailId).innerHTML = data.html;

}
function populateRequestStatusWizard(data) {
    document.getElementById(divServiceCataloguetStatusWizardId).innerHTML = data.html;
}

function populateAppointmentDetails(data) {
    document.getElementById("divAppointmentDetails").innerHTML = data.html;
}

function populateAppointmentOutCome(data) {
    document.getElementById("divAppointmentOutCome").innerHTML = data.html;
}

function populateStepCommentSection(data) {
    document.getElementById("divStepCommentSection").innerHTML = data.html;
}



function sendAppointmentRequest(data) {

    var actionButton = document.getElementById(data.actionControlId);

    const formContent = new FormContent();
    formContent.FormEncoder = document.getElementById("hdnFormCode").value;

    const componentContent = new ComponentContent();
    componentContent.componentUnqiueId = "divStepCommentSection";
    formContent.componentContents.push(captureComponentContent(componentContent));
    formContent.ObjectId = actionButton.attributes["data-value"].value;
    formContent.actionControlId = data.actionControlId;
    return formContent;

}

function saveAppointmentVisitOutCome(data) {
    const formContent = new FormContent();

    formContent.FormEncoder = document.getElementById("hdnFormCode").value;

    var saveButton = document.getElementById(data.actionControlId);

    const componentContent = new ComponentContent();

    componentContent.componentUnqiueId = "divAppointmentOutCome";

    formContent.componentContents.push(captureComponentContent(componentContent));

    formContent.actionControlId = data.actionControlId;

    return formContent;
}

function refefrshCurrentPage(data) {
    location.reload();
}

function cancelRequestValidation() {

    const triggerButtonId = "btnCancelRealAction";
    Swal.fire(
        {
            title: "للمتابعة يرجى إدخال سبب الرفض",
            icon: "warning",
            confirmButtonText: "إلغاء الموعد",
            cancelButtonText: "الاحتفاظ بالموعد",
            showCancelButton: true,
            input: "textarea",
            showLoaderOnConfirm: true,
            allowOutsideClick: false,
            allowEscapeKey: false,
            preConfirm: (notes) => {
                if (notes) {
                    document.getElementById("txtStepComment").value = notes;
                }
                else {
                    Swal.showValidationMessage('سبب الإلغاء مطلوب')
                }
            }
        }).then((result) => {
            if (result.dismiss == 'cancel') {
                return;
            }
            if (result) {
                document.getElementById(triggerButtonId).removeAttribute("disabled");
                document.getElementById(triggerButtonId).click();
            }
        });
    

}


var delegatedUserOptionsHtml = "";
function delegateAppointment() {

    const btnGetDelegatedUsers = "btnGetDelegatedUsers";

    document.getElementById(btnGetDelegatedUsers).removeAttribute("disabled");
    document.getElementById(btnGetDelegatedUsers).click();
}

function getDelegatedUsers(data) {
    var actionButton = document.getElementById(data.actionControlId);

    const formContent = new FormContent();
    formContent.FormEncoder = document.getElementById("hdnFormCode").value;
    formContent.ObjectId = actionButton.attributes["data-value"].value;
    formContent.actionControlId = data.actionControlId;
    return formContent;
}

function populateDelegatedUsers(data) {
    delegatedUserOptionsHtml = data.html;

    const triggerButtonId = "btnDelegateRealAction";
    Swal.fire(
        {
            title: "للمتابعة يرجى اختيار الشخص المفوّض",
            icon: "info",
            confirmButtonText: "تأكيد التفويض",
            cancelButtonText: "الاحتفاظ بالموعد",
            showCancelButton: true,
            html: data.html,
            showLoaderOnConfirm: true,
            allowOutsideClick: false,
            allowEscapeKey: false,
            preConfirm: () => {
                var delegatedUser = document.getElementById("drpDelegatedUsers").value;
                
                if (delegatedUser) {
                    document.getElementById("txtOwnerUserAccountID").value = delegatedUser;
                }
                else {
                    Swal.showValidationMessage('الحقل مطلوب')
                }
            }
        }).then((result) => {
            if (result.dismiss == 'cancel') {
                return;
            }
            if (result) {
                document.getElementById(triggerButtonId).removeAttribute("disabled");
                document.getElementById(triggerButtonId).click();
            }
        });
}

