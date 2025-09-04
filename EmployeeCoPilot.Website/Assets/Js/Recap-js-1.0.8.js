//import AjaxCallMessage from './AjaxCallMessage';

class AjaxCallMessage {
    url = "";
    data = "";
    additionalData = "";
    successCallBack = null;
    failureCallBack = null;
    initSuccessCallBack = null;
    initFailureCallBack = null;
}

class Content {
    HTML = "";
    BusinessValidations = [];
    ControlsValidations = [];

}

class FormInitialization {
    formCode = "";
    objectID = "";
}

class UIRenderContainer {
    formEncoder = "";
    applicationFormComponentId = 0;
    objectId = "";
    pageIndex = 0;
    pageSize = 10;
}

class OrderContainer {
    OrderCode = "";
    OrderExpression = "";
    ParentOrderExpression = "";
}

class FileContent {
    Name = "";

    Content = "";
}

class DeveloperInformationUIRender {
    FixelloFormDivId = 0;
    DeveloperId = 0;
    Name = "";
}

class ControlContent {
    controlId = "";
    content = "";
}

class ComponentContent {
    componentUnqiueId = "";
    controlContents = [];
}

class FormContent {
    formEncoder = "";
    applicationFormComponentId = 0;
    componentContents = [];
    files = [];
    searchCriterias = [];
}


async function initForm(code, successCallBack = null, failureCallBack = null, additionalData = "") {
    const ajaxCallMessage = new AjaxCallMessage();
    const formInitialization = new FormInitialization();
    formInitialization.FormCode = code;
    const urlParams = new URLSearchParams(window.location.search);

    // Check if the parameter exists in the query string
    if (urlParams.has("id")) {
        // Return the value of the parameter
        formInitialization.ObjectID = urlParams.get("id");
    }
    else if (urlParams.has("ID")) {
        // Return the value of the parameter
        formInitialization.ObjectID = urlParams.get("ID");
    }
    else if (urlParams.has("Id")) {
        // Return the value of the parameter
        formInitialization.ObjectID = urlParams.get("Id");
    }
    formInitialization.AdditionalData = additionalData;

    ajaxCallMessage.data = JSON.stringify({ formInitialization: formInitialization });
    ajaxCallMessage.additionalData = additionalData;
    ajaxCallMessage.url = "/Masters/CommonServices.aspx/GetFormInit";
    ajaxCallMessage.successCallBack = successCallBack == null ? preBeginFormInit : successCallBack;
    ajaxCallMessage.failureCallBack = failureCallBack == null ? preBeginFormInit : failureCallBack;
    ajaxCallMessage.initSuccessCallBack = initFormSuccess;
    ajaxCallMessage.initFailureCallBack = initFormFailure;

    performAjaxCall(ajaxCallMessage);

    if (urlParams.has("action") && urlParams.get("action") == "success") {
        // show success message
        $(document).ready(function () {
            if (document.getElementById("arabicSwitch").attributes["data-language"].value == "True") {
                showConfirmationMessage("تم التعديل بنجاح", "", "success");
            }
            else {
                showConfirmationMessage("Success", "Operation completed successfully!", "success");
            }

        });
    }
}

function preBeginFormInit(data) {
    if (data != null && data.ObjectInitializationData != null) {
        if (data.ObjectInitializationData.BusinessValidationResults != null) {
            showValidation(data);
        }
    }

    beginFormInit(data);
}

async function initApplicationMenu(code, successCallBack = null, failureCallBack = null, additionalData = "") {
    const ajaxCallMessage = new AjaxCallMessage();
    const formInitialization = new FormInitialization();
    formInitialization.FormCode = code;

    ajaxCallMessage.data = JSON.stringify({ formInitialization: formInitialization });
    ajaxCallMessage.additionalData = additionalData;
    ajaxCallMessage.url = "/Masters/CommonServices.aspx/GetFormInit";
    //ajaxCallMessage.successCallBack = successCallBack == null ? beginFormInit : successCallBack;
    //ajaxCallMessage.failureCallBack = failureCallBack == null ? beginFormInit : failureCallBack;
    ajaxCallMessage.successCallBack = successCallBack;
    ajaxCallMessage.failureCallBack = failureCallBack;
    ajaxCallMessage.initSuccessCallBack = initApplicationMenuSuccess;
    ajaxCallMessage.initFailureCallBack = initApplicationMenuSuccess;

    performAjaxCall(ajaxCallMessage);
}


function setFormEncoder(data) {
    //assign the form code
    var hiddenInput = document.createElement("input");

    // Set the type attribute to "hidden"
    hiddenInput.type = "hidden";

    // Set other attributes as needed, such as id, name, and value
    hiddenInput.id = "hdnFormCode";
    hiddenInput.name = "formCode";
    hiddenInput.value = data.FormEncoder;

    // Append the hidden input to the body
    document.body.appendChild(hiddenInput);
}

function setMasterEncoder(data) {
    //assign the form code
    var hiddenInput = document.createElement("input");

    // Set the type attribute to "hidden"
    hiddenInput.type = "hidden";

    // Set other attributes as needed, such as id, name, and value
    hiddenInput.id = "hdnMasterCode";
    hiddenInput.name = "masterCode";
    hiddenInput.value = data.FormEncoder;

    // Append the hidden input to the body
    document.body.appendChild(hiddenInput);
}

function updateFormEncoder(data) {

    document.getElementById("hdnFormCode").value = data.FormEncoder;
}


function initFormSuccess(data, successCallBack, failureCallBack, additionalData = "") {

    if (data.FormCode == "SESSION_EXPIRED") {
        window.location.href = "/Public/Login.aspx";
    }
    else if (data.FormCode == "NOT_AUTHORIZED") {
        window.location.href = "/Public/AccessDenied.aspx";
    }

    setFormEncoder(data);
    //Set the actions
    document.getElementById("actionsDiv").innerHTML = data.Actions;
    //Set form title
    document.getElementById("formTitle").innerHTML = data.FormTitle;

    document.getElementById("formTitleIcon").setAttribute("class", document.getElementById("formTitleIcon").attributes["class"].value + " " + data.FormIcon);
    //call beginFormInit
    successCallBack(data);
}

function initApplicationMenuSuccess(data, successCallBack, failureCallBack, additionalData = "") {

    if (data.FormCode == "SESSION_EXPIRED") {
        window.location.href = "/Public/Login.aspx";
    }
    else if (data.FormCode == "NOT_AUTHORIZED") {
        window.location.href = "/Public/AccessDenied.aspx";
    }

    setMasterEncoder(data);

    //call beginApplicationMenuFormInit
    successCallBack(data);
}

function initFormFailure(code) {
    alert("Failed to load form" + code);
}

async function performAjaxCall(ajaxCallMessage) {
    $(document).ready(function () {
        $.ajax({
            type: "POST",
            url: ajaxCallMessage.url,
            contentType: "application/json; charset=utf-8",
            data: ajaxCallMessage.data,
            dataType: "json",
            async: true,
            headers: {
                'aaaa': "code"
            },
            success: function (msg) {
                data = jQuery.parseJSON(msg.d);
                //data = msg.d;
                if (ajaxCallMessage.initSuccessCallBack === null) {

                    if (data.HTML == "SESSION_EXPIRED") {
                        window.location.href = "/Public/Login.aspx";
                    }
                    else if (data.HTML == "NOT_AUTHORIZED") {
                        //window.location.href = "/Public/AccessDenied.aspx";to be returned
                        window.location.href = "/Home";
                    }
                    else {
                        ajaxCallMessage.successCallBack(data);
                    }
                }

                else
                    ajaxCallMessage.initSuccessCallBack(data, ajaxCallMessage.successCallBack, ajaxCallMessage.failureCallBack, ajaxCallMessage.additionalData);
            },
            error: function (msg) {
                if (ajaxCallMessage.initFailureCallBack === null)
                    //ajaxCallMessage.failureCallBack(msg);
                    //window.location.href = "/Public/Error.aspx"; to be returned
                    window.location.href = "/Home";
                else
                    //ajaxCallMessage.initFailureCallBack(msg);
                    //window.location.href = "/Public/Error.aspx"; to be returned
                    window.location.href = "/Home";
            }
        });
    });
}

async function performAjaxGetCall(ajaxCallMessage) {
    $.ajax({
        url: ajaxCallMessage.url, // Replace with your API endpoint
        method: 'GET',
        async: true,
        success: function (msg) {
            data = msg;
            //data = msg.d;
            if (ajaxCallMessage.initSuccessCallBack === null) {

                if (data.HTML == "SESSION_EXPIRED") {
                    window.location.href = "/Public/Login.aspx";
                }
                else if (data.HTML == "NOT_AUTHORIZED") {
                    //window.location.href = "/Public/AccessDenied.aspx";to be returned
                    window.location.href = "/Home";
                }
                else {
                    ajaxCallMessage.successCallBack(data);
                }
            }

            else
                ajaxCallMessage.initSuccessCallBack(data, ajaxCallMessage.successCallBack, ajaxCallMessage.failureCallBack, ajaxCallMessage.additionalData);
        },
        error: function (xhr, status, error) {
            if (ajaxCallMessage.initFailureCallBack === null)
                //ajaxCallMessage.failureCallBack(msg);
                //window.location.href = "/Public/Error.aspx"; to be returned
                window.location.href = "/Home";
            else
                //ajaxCallMessage.initFailureCallBack(msg);
                //window.location.href = "/Public/Error.aspx"; to be returned
                window.location.href = "/Home";
        }
    });

}

function preSaveForm() {

    //alert("Base Coming!");
}

function childSaveForm(formContent) {
    return formContent;
}

function saveForm1() {

    preSaveForm();

    const formContent = new FormContent();

    formContent.FormEncoder = document.getElementById("hdnFormCode").value;

    var divWithData = $('div[data-div="true"]');

    for (var divIndex = 0; divIndex < divWithData.length; divIndex++) {

        const divContent = new DivContent();
        divContent.DivId = divWithData[divIndex].attributes["id"].value;

        var elementsWithAttribute = $('#' + divContent.DivId + ' [data-input]');
        //alert("Coming!");

        for (var elementIndex = 0; elementIndex < elementsWithAttribute.length; elementIndex++) {
            //  alert(document.getElementById(elementsWithAttribute[elementIndex].attributes["id"].value).value);

            const controlContent = new ControlContent();
            controlContent.ControlId = elementsWithAttribute[elementIndex].attributes["id"].value;
            controlContent.Content = document.getElementById(elementsWithAttribute[elementIndex].attributes["id"].value).value;

            divContent.ControlContents.push(controlContent);
        }

        formContent.DivContents.push(divContent);
    }



    const ajaxCallMessage = new AjaxCallMessage();

    ajaxCallMessage.data = JSON.stringify({ formContent: formContent });

    ajaxCallMessage.additionalData = "";
    ajaxCallMessage.url = '/UserManagement/Userslist.aspx/Save';
    ajaxCallMessage.successCallBack = postSave;
    ajaxCallMessage.failureCallBack = postSave;

    performAjaxCall(ajaxCallMessage);
}

function saveForm() {

    preSaveForm();

    const formContent = new FormContent();

    formContent.FormEncoder = document.getElementById("hdnFormCode").value;

    var divWithData = $('div[data-div="true"]');

    for (var divIndex = 0; divIndex < divWithData.length; divIndex++) {

        const divContent = new DivContent();
        divContent.DivId = divWithData[divIndex].attributes["id"].value;

        var elementsWithAttribute = $('#' + divContent.DivId + ' [data-input]');
        //alert("Coming!");

        for (var elementIndex = 0; elementIndex < elementsWithAttribute.length; elementIndex++) {
            //  alert(document.getElementById(elementsWithAttribute[elementIndex].attributes["id"].value).value);

            const controlContent = new ControlContent();
            controlContent.ControlId = elementsWithAttribute[elementIndex].attributes["id"].value;

            if (document.getElementById(elementsWithAttribute[elementIndex].attributes["id"].value).attributes["type"] != null &&
                document.getElementById(elementsWithAttribute[elementIndex].attributes["id"].value).attributes["type"].value == "checkbox") {
                controlContent.Content = document.getElementById(elementsWithAttribute[elementIndex].attributes["id"].value).checked;
            }
            else {
                controlContent.Content = document.getElementById(elementsWithAttribute[elementIndex].attributes["id"].value).value;
            }

            divContent.ControlContents.push(controlContent);
        }

        formContent.DivContents.push(divContent);
    }

    const updateFormContent = childSaveForm(formContent);

    return updateFormContent;


}

function initSignature() {
    const canvas = document.getElementById('signatureCanvas');
    const ctx = canvas.getContext('2d');
    const clearSignatureBtn = document.getElementById('clearSignature');
    const saveSignatureBtn = document.getElementById('saveSignature');
    let isDrawing = false;
    let startX, startY;

    ctx.lineWidth = 2;
    ctx.lineCap = 'round';
    ctx.strokeStyle = '#000000';

    canvas.addEventListener('mousedown', (e) => {

        isDrawing = true;
        startX = e.clientX - canvas.offsetLeft - 20;
        startY = e.clientY - canvas.offsetTop - 20;

    });

    canvas.addEventListener('mousemove', (e) => {
        if (isDrawing) {
            draw(e);
        }
    });

    canvas.addEventListener('mouseup', (e) => {
        isDrawing = false;
        draw(e);
    });

    function draw(e) {

        const currentX = e.clientX - canvas.offsetLeft - 20;
        const currentY = e.clientY - canvas.offsetTop - 20;


        ctx.beginPath();
        ctx.moveTo(startX, startY);
        ctx.lineTo(currentX, currentY);
        ctx.stroke();

        document.getElementById("generateSingatureToken").removeAttribute("disabled");

        startX = currentX;
        startY = currentY;
    }

    clearSignatureBtn.addEventListener('click', () => {
        ctx.clearRect(0, 0, canvas.width, canvas.height);
        document.getElementById("generateSingatureToken").setAttribute("disabled", "true");
    });

    saveSignatureBtn.addEventListener('click', () => {
        const image = canvas.toDataURL('image/png');
        //const a = document.createElement('a');
        //a.href = image;
        //a.download = 'signature.png';
        //a.click();
        saveSignature(image);
    });
}

function getControlValue(html, controlName) {
    // Create a new DOMParser object
    const parser = new DOMParser();

    // Parse the HTML string
    const parsedHtml = parser.parseFromString(html, 'text/html');

    return parsedHtml.getElementById(controlName).value
}

function childPostSave(data) {

}

function postSave(data) {
    if (data.statusText != "error" && data.statusText != "parsererror") {

        if (data.HTML == "SESSION_EXPIRED") {
            window.location.href = "/Public/Login.aspx";
        }
        else if (data.HTML == "NOT_AUTHORIZED") {
            //window.location.href = "/Public/AccessDenied.aspx"; to be returned
            window.location.href = "/Home";
        }

        showValidation(data);



        if ((data.ControlsValidations != null && data.ControlsValidations.length > 0)
            || (data.BusinessValidations != null && data.BusinessValidations.length > 0)) {
            document.getElementById("errorsDiv").scrollIntoView({ behavior: "smooth", block: "center" });
            if (document.getElementById("arabicSwitch").attributes["data-language"].value == "True") {
                showConfirmationMessage("خطأ", "يرجى تصحيح الأخطاء و المحاولة مرة أخرى", "error");
            }
            else {
                showConfirmationMessage("Check Errors", "Please correct the errors and try again!", "error");
            }
        }
        else {
            document.getElementById("hdnFormCode").value = data.FormEncoder;
            document.getElementById("actionsDiv").innerHTML = data.Actions;

            if (data.SuccessCallbackFunction != null && data.SuccessCallbackFunction != "") {
                window[data.SuccessCallbackFunction](data);
                return;
            }
            else if (data.CallbackURL != null && data.CallbackURL != "") {
                window.location.href = data.CallbackURL;//redirect to success URL
            }
            else {
                if (document.getElementById("arabicSwitch").attributes["data-language"].value == "True") {
                    showConfirmationMessage("تم التعديل بنجاح", "", "success");//just show success msg
                }
                else {
                    showConfirmationMessage("نجاح", "تمت العملية بنجاح", "success");//just show success msg
                }
            }
        }
    }
    else {
        //window.location.href = "/Public/Error.aspx"; to be returned
        window.location.href = "/Home";
    }

    childPostSave(data);
}

function showSuccessMessage() {

    showConfirmationMessage("نجاح", "تمت العملية بنجاح", "نجاح");//just show success msg
}

function showConfirmationMessage(header, message, icon) {

    //    Swal.fire(header, message, icon);

    Swal.fire(
        {
            title: header,
            text: message,
            icon: icon,
            confirmButtonText: 'موافق' ,// Custom text for the OK button
            buttonsStyling: false,
            customClass:{
                confirmButton:'dld-btn dld-btn-secondary dld-btn-sm'
            },
            
        }
    );
}



function clearValidationMessage(control) {
    var validationspan = document.getElementById(control.id + 'validationspan');
    if (validationspan != null)
        control.parentElement.removeChild(validationspan);
}

function authorizeAction(control) {

    var actionEncoder = control.attributes["data-action-authorize"].value;
    const uiRenderContainer = new UIRenderContainer();
    const ajaxCallMessage = new AjaxCallMessage();
    uiRenderContainer.FormEncoder = actionEncoder;
    uiRenderContainer.CallerFormEncoder = document.getElementById("hdnFormCode").value;
    uiRenderContainer.ActionControlId = control.id;
    ajaxCallMessage.data = JSON.stringify({ uiRenderContainer: uiRenderContainer });
    ajaxCallMessage.additionalData = "";
    ajaxCallMessage.url = "/Masters/CommonServices.aspx/AuthorizeAction";
    ajaxCallMessage.successCallBack = performAuthorizedAction;
    ajaxCallMessage.failureCallBack = performAuthorizedAction;
    performAjaxCall(ajaxCallMessage);
}

function saveSignature(data) {
    const ajaxCallMessage = new AjaxCallMessage();
    ajaxCallMessage.data = JSON.stringify({ image: data });
    ajaxCallMessage.additionalData = "";
    ajaxCallMessage.url = "/UserManagement/Userslist.aspx/SaveSignature";
    ajaxCallMessage.successCallBack = performAuthorizedAction;
    ajaxCallMessage.failureCallBack = performAuthorizedAction;
    performAjaxCall(ajaxCallMessage);
}

function doAuthorizeAction(actionEncoder) {

}

function commonCallbackFunction(data) {
    const formContent = new FormContent();

    formContent.FormEncoder = document.getElementById("hdnFormCode").value;
    if (data.ActionControlId != null && data.ActionControlId != "") {
        var control = document.getElementById(data.ActionControlId);
        if (control != null && control.attributes["data-action-authorize"] != null) {
            formContent.CallerFormEncoder = control.attributes["data-action-authorize"].value;
        }
    }

    return formContent;
}

function performAuthorizedAction(data) {

    var formContent;

    if (data.CallbackFunction != null && data.CallbackFunction != "")
        formContent = window[data.CallbackFunction](data);
    else
        formContent = commonCallbackFunction(data);

    const ajaxCallMessage = new AjaxCallMessage();

    if (data.SuccessCallbackFunction != null)
        formContent.SuccessCallbackFunction = data.SuccessCallbackFunction;

    ajaxCallMessage.data = JSON.stringify({ formContent: formContent });

    ajaxCallMessage.additionalData = "";
    ajaxCallMessage.url = data.CallbackURL;
    ajaxCallMessage.successCallBack = postSave;
    ajaxCallMessage.failureCallBack = postSave;

    performAjaxCall(ajaxCallMessage);

}


function closeForm(control) {
    window.location.href = control.attributes["data-close-url"].value;
}


function uploadFile(control) {
    var fileUpload = $('#fileInput').get(0);
    var files = fileUpload.files;
    var fileData = new FormData();
    fileData.append(files[0].name, files[0]);
    $(document).ready(function () {
        $.ajax({
            url: '/RecapAgreements/ProjectsList.aspx/UploadFile',
            type: 'POST',
            contentType: false,
            processData: false,
            cache: false,
            data: fileData,
            success: function (result) {
                $('#status').html(result);
            },
            error: function (error) {
                $('#status').html(error.statusText);
            }
        });
    });
}

async function performAjaxCallNonJSON(ajaxCallMessage) {
    $(document).ready(function () {
        $.ajax({
            type: "POST",
            url: ajaxCallMessage.url,
            contentType: false,
            processData: false,
            data: ajaxCallMessage.data,
            async: true,
            headers: {
                'aaaa': "code"
            },
            success: function (msg) {
                data = jQuery.parseJSON(msg.d);

                if (ajaxCallMessage.initSuccessCallBack === null)
                    ajaxCallMessage.successCallBack(data);
                else
                    ajaxCallMessage.initSuccessCallBack(data, ajaxCallMessage.successCallBack, ajaxCallMessage.failureCallBack, ajaxCallMessage.additionalData);
            },
            error: function (msg) {
                if (ajaxCallMessage.initFailureCallBack === null)
                    //ajaxCallMessage.failureCallBack(msg);
                    //window.location.href = "/Public/Error.aspx"; to be returned
                    window.location.href = "/Home";
                else
                    //ajaxCallMessage.initFailureCallBack(msg);
                    //window.location.href = "/Public/Error.aspx"; to be returned
                    window.location.href = "/Home";
            }
        });
    });
}

function navigateToServiceProvideRegistration() {
    window.location.href = "/ServiceProvider/NewRegistration";
}

function logout() {
    const ajaxCallMessage = new AjaxCallMessage();

    // ajaxCallMessage.data = JSON.stringify({ username: username, password: password });
    ajaxCallMessage.additionalData = "";
    ajaxCallMessage.url = "/Masters/CommonServices.aspx/Logout";
    ajaxCallMessage.successCallBack = logoutSuccess;
    ajaxCallMessage.failureCallBack = logoutFailed;
    ajaxCallMessage.initSuccessCallBack = null;
    ajaxCallMessage.initFailureCallBack = null;

    performAjaxCall(ajaxCallMessage);
}

function logoutSuccess(data) {
    if (data.BusinessValidations == null || data.BusinessValidations.length == 0) {
        window.location.href = data.CallbackURL;

    }
}
function logoutFailed(data) {

}

function setHomeImages() {
    var imageIndex = Math.floor(Math.random() * 24) + 1;
    document.getElementById("imgHomeSer1").src = "/Assets/Images/home_image_" + imageIndex + ".jpg";
    document.getElementById("imgHomeSer1").setAttribute("style", "");

    var imageIndex = Math.floor(Math.random() * 24) + 1;
    document.getElementById("imgHomeSer2").src = "/Assets/Images/home_image_" + imageIndex + ".jpg";
    document.getElementById("imgHomeSer2").setAttribute("style", "");

    var imageIndex = Math.floor(Math.random() * 24) + 1;
    document.getElementById("imgHomeSer3").src = "/Assets/Images/home_image_" + imageIndex + ".jpg";
    document.getElementById("imgHomeSer3").setAttribute("style", "");

    var imageIndex = Math.floor(Math.random() * 24) + 1;
    document.getElementById("imgHomeSer4").src = "/Assets/Images/home_image_" + imageIndex + ".jpg";
    document.getElementById("imgHomeSer4").setAttribute("style", "");
}

function keepSessionAlive() {

    const ajaxCallMessage = new AjaxCallMessage();
    const orderContainer = new OrderContainer();
    orderContainer.OrderExpression = document.getElementById('orderText').value;
    ajaxCallMessage.url = "/Home.aspx/MatchOrder";
    ajaxCallMessage.data = JSON.stringify({ orderContainer: orderContainer });
    ajaxCallMessage.successCallBack = keeSessionAliveResponse;
    ajaxCallMessage.failureCallBack = goHomePage;

    performAjaxCall(ajaxCallMessage);
}

function executeOrder() {

    const ajaxCallMessage = new AjaxCallMessage();
    const orderContainer = new OrderContainer();
    orderContainer.OrderExpression = document.getElementById('orderText').value;
    ajaxCallMessage.url = "/Home.aspx/ExecuteOrder";
    ajaxCallMessage.data = JSON.stringify({ orderContainer: orderContainer });
    ajaxCallMessage.successCallBack = execureOrderResult;
    ajaxCallMessage.failureCallBack = goHomePage;

    performAjaxCall(ajaxCallMessage);
}

function executeSubOrder1(orderId, orderCode) {

    var parentOrderExpression = document.getElementById(orderId).attributes["order"].value;

    const ajaxCallMessage = new AjaxCallMessage();
    const orderContainer = new OrderContainer();
    //orderContainer.OrderExpression = document.getElementById('orderText').value;
    orderContainer.OrderCode = orderCode;
    orderContainer.ParentOrderExpression = parentOrderExpression;
    ajaxCallMessage.url = "/Home.aspx/ExecuteOrder";
    ajaxCallMessage.data = JSON.stringify({ orderContainer: orderContainer });
    ajaxCallMessage.successCallBack = execureOrderResult;
    ajaxCallMessage.failureCallBack = goHomePage;

    performAjaxCall(ajaxCallMessage);
}

function keeSessionAliveResponse(data) {
    // document.getElementById('chatResponse').innerHTML += data;
    document.getElementById('nextOrders').innerHTML = data;
}

function execureOrderResult(data) {
    // document.getElementById('chatResponse').innerHTML += data;
    document.getElementById('executeOrderResultDiv').innerHTML += data[0].HTML;
    //document.getElementById('nextOrders').innerHTML = data[0].NextOrdersHTML;
    makeAllDraggable();
}

function goHomePage() {
    window.location.href = "/Home";
}

function shareViaWhatApp(message) {

    // Encode message to be included in the URL
    var encodedMessage = encodeURIComponent(message);

    // WhatsApp URL with pre-filled text
    var whatsappUrl = "https://wa.me/?text=" + encodedMessage;

    // Open WhatsApp in a new tab
    window.open(whatsappUrl, '_blank');
}






