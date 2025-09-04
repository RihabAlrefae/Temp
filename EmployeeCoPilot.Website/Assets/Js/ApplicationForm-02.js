function performAjaxCall(ajaxCallMessage) {

    var header = createHeader();

    fetch(ajaxCallMessage.url, {
        method: 'POST',
        headers: header,
        //body: JSON.stringify(cardBuilderRequest)
        body: JSON.stringify(ajaxCallMessage.data)
    })
        .then(response => response.json())
        .then(data => {

            if (data.html == "SESSION_EXPIRED") {//session is expired
                window.location.href = "Login.html";
            }
            else if (data.html == "NOT_AUTHORIZED") {//not authorized
                window.location.href = "MainView.html?o=AccessDenied";
            }
            //else if (data.html == "SYSTEM_ERROR") {//system error
            //    window.location.href = "MainView.html?o=SystemError&id=" + data.objectId;
            //}

            if (ajaxCallMessage.initSuccessCallBack === null)
                ajaxCallMessage.successCallBack(data);
            else
                ajaxCallMessage.initSuccessCallBack(data, ajaxCallMessage.successCallBack, ajaxCallMessage.failureCallBack, ajaxCallMessage.additionalData);
        })
        .catch(error => console.log('Error:', error));
}
function initForm(code, successCallBack = null, failureCallBack = null, additionalData = "", callInitSuccessCallBack = true) {
    const ajaxCallMessage = new AjaxCallMessage();
    const formInitialization = new FormInitialization();

    var urlCode = getQueryParamCaseInsensitive("o");

    if (urlCode) {
        formInitialization.formCode = urlCode;
    }

    //replace by the value passed in
    if (code != null)
        formInitialization.formCode = code;

    if (urlCode == null && code == null) {
        formInitialization.formCode = "BusinessTasksList";
    }

    formInitialization.commonRequestMessage = "";
    const urlParams = new URLSearchParams(window.location.search);

    // Check if the parameter exists in the query string
    if (urlParams.has("id")) {
        // Return the value of the parameter
        formInitialization.objectID = urlParams.get("id");
    }
    else if (urlParams.has("ID")) {
        // Return the value of the parameter
        formInitialization.objectID = urlParams.get("ID");
    }
    else if (urlParams.has("Id")) {
        // Return the value of the parameter
        formInitialization.objectID = urlParams.get("Id");
    }
    else {
        formInitialization.objectID = "";
    }
    formInitialization.additionalData = additionalData;

    ajaxCallMessage.data = formInitialization;// JSON.stringify({ formInitialization });
    ajaxCallMessage.additionalData = additionalData;
    ajaxCallMessage.url = webAPIURL + 'Initialization/GetFormInit';
    ajaxCallMessage.successCallBack = successCallBack == null ? preBeginFormInit : successCallBack;
    ajaxCallMessage.failureCallBack = failureCallBack == null ? preBeginFormInit : failureCallBack;
    ajaxCallMessage.initSuccessCallBack = callInitSuccessCallBack == true ? initFormSuccess : null;
    ajaxCallMessage.initFailureCallBack = initFormFailure;

    performAjaxCall(ajaxCallMessage);

    if (urlParams.has("action") && urlParams.get("action") == "success") {
        // show success message
        $(document).ready(function () {
            showConfirmationMessage("", "تمت العملية بنجاح", "success");
        });
    }
}

function initFormSuccess(data, successCallBack, failureCallBack, additionalData = "") {

    if (data.formCode == "SESSION_EXPIRED") {
        window.location.href = "Login.html";
    }
    else if (data.formCode == "NOT_AUTHORIZED") {
        window.location.href = "MainView.html?o=AccessDenied";
    }

    setFormEncoder(data);
    ////Set the actions
    //document.getElementById("actionsDiv").innerHTML = data.Actions;
    ////Set form title
    //document.getElementById("formTitle").innerHTML = data.FormTitle;

    //document.getElementById("formTitleIcon").setAttribute("class", document.getElementById("formTitleIcon").attributes["class"].value + " " + data.FormIcon);
    //call beginFormInit
    successCallBack(data);
}

function setFormEncoder(data) {
    //assign the form code
    var hiddenInput = document.createElement("input");

    // Set the type attribute to "hidden"
    hiddenInput.type = "hidden";

    // Set other attributes as needed, such as id, name, and value
    hiddenInput.id = "hdnFormCode";
    hiddenInput.name = "formCode";
    hiddenInput.value = data.formEncoder;

    // Append the hidden input to the body
    document.body.appendChild(hiddenInput);
}

function preBeginFormInit(data) {
    if (data != null && data.ObjectInitializationData != null) {
        if (data.ObjectInitializationData.BusinessValidationResults != null) {
            showValidation(data);
        }
    }

    loadScript(data.javascriptFileName, function () {
        // This will be executed after the script is loaded
        beginFormInit(data);
    });

    //beginFormInit(data);
}

function preSaveForm() {

    //alert("Base Coming!");
}

function childSaveForm(formContent) {
    return formContent;
}

function saveForm() {

    preSaveForm();

    const formContent = new FormContent();

    formContent.formEncoder = document.getElementById("hdnFormCode").value;

    var componentsWithData = $('div[data-div="true"]');

    for (var componentIndex = 0; componentIndex < componentsWithData.length; componentIndex++) {

        const componentContent = new ComponentContent();

        componentContent.componentUnqiueId = componentsWithData[componentIndex].attributes["id"].value;

        formContent.componentContents.push(captureComponentContent(componentContent));
    }

    const updateFormContent = childSaveForm(formContent);

    return updateFormContent;
}

function captureComponentContent(componentContent) {

    var elementsWithAttribute = $('#' + componentContent.componentUnqiueId + ' [data-input]');
    // Remove unchecked radio buttons from the elementsWithAttribute collection
    elementsWithAttribute = filterRadioButtonElements(elementsWithAttribute);
    for (var elementIndex = 0; elementIndex < elementsWithAttribute.length; elementIndex++) {

        const controlContent = new ControlContent();
        controlContent.controlId = elementsWithAttribute[elementIndex].attributes["id"].value;

        if (elementsWithAttribute[elementIndex].attributes["data-input"] != null)
            controlContent.propertyName = elementsWithAttribute[elementIndex].attributes["data-input"].value;

        if (document.getElementById(elementsWithAttribute[elementIndex].attributes["id"].value).attributes["type"] != null &&
            document.getElementById(elementsWithAttribute[elementIndex].attributes["id"].value).attributes["type"].value == "checkbox") {
            controlContent.content = document.getElementById(elementsWithAttribute[elementIndex].attributes["id"].value).checked.toString();
        }
        else if (document.getElementById(elementsWithAttribute[elementIndex].attributes["id"].value).attributes["type"] != null &&
            document.getElementById(elementsWithAttribute[elementIndex].attributes["id"].value).attributes["type"].value == "radio") {
            controlContent.content = document.getElementById(elementsWithAttribute[elementIndex].attributes["id"].value).value;
        }
        else {
            //check if the data-holder attribute is not found, then normal fetching
            if (document.getElementById(elementsWithAttribute[elementIndex].attributes["id"].value).attributes["data-holder"] == null) {
                controlContent.content = document.getElementById(elementsWithAttribute[elementIndex].attributes["id"].value).value;
            }
            else {
                //data-holder is found then grap the attribute value
                controlContent.content = document.getElementById(elementsWithAttribute[elementIndex].attributes["id"].value).attributes["data-holder"].value;
            }
        }

        componentContent.controlContents.push(controlContent);
    }

    return componentContent;
}

function filterRadioButtonElements(elementsWithAttribute) {
    var groupsWithCheckedRadio = {};
    elementsWithAttribute.each(function () {
        var $this = $(this);
        if ($this.is(':radio') && $this.is(':checked')) {
            var dataInput = $this.attr('data-input');
            if (dataInput) {
                groupsWithCheckedRadio[dataInput] = true;
            }
        }
    });

    var firstRadioKeptForGroup = {};
    var filteredElementsArray = [];

    elementsWithAttribute.each(function () {
        var $this = $(this);
        var dataInput = $this.attr('data-input');

        if (!$this.is(':radio')) {
            filteredElementsArray.push(this); // Add the DOM element
            return; // Move to the next element in the loop
        }

        if (dataInput && groupsWithCheckedRadio[dataInput]) {
            if ($this.is(':checked')) {
                filteredElementsArray.push(this); // Add the checked radio button
            }
            return; // Move to the next element in the loop
        }
        if (dataInput && !firstRadioKeptForGroup[dataInput]) {
            filteredElementsArray.push(this);
            firstRadioKeptForGroup[dataInput] = true;
        }
    });

    return filteredElementsArray;
}

function authorizeAction(control) {

    var actionEncoder = control.attributes["data-action-authorize"].value;
    const saveMethod = 'Initialization/AuthorizeAction';
    const uiRenderContainer = new UIRenderContainer();
    const ajaxCallMessage = new AjaxCallMessage();
    uiRenderContainer.formEncoder = actionEncoder;
    uiRenderContainer.callerFormEncoder = document.getElementById("hdnFormCode").value;
    uiRenderContainer.actionControlId = control.id;
    ajaxCallMessage.data = uiRenderContainer;// JSON.stringify({ uiRenderContainer: uiRenderContainer });
    ajaxCallMessage.additionalData = "";
    ajaxCallMessage.url = `${webAPIURL}${saveMethod}`;
    ajaxCallMessage.successCallBack = performAuthorizedAction;
    ajaxCallMessage.failureCallBack = performAuthorizedAction;
    performAjaxCall(ajaxCallMessage);
}

function performAuthorizedAction(data) {

    var formContent;

    if (data.callbackFunction != null && data.callbackFunction != "")
        formContent = window[data.callbackFunction](data);
    else
        formContent = commonCallbackFunction(data);

    const ajaxCallMessage = new AjaxCallMessage();

    if (data.successCallbackFunction != null)
        formContent.successCallbackFunction = data.successCallbackFunction;

    ajaxCallMessage.data = formContent;// JSON.stringify({ formContent: formContent });

    ajaxCallMessage.additionalData = "";
    ajaxCallMessage.url = `${webAPIURL}${data.callbackURL}`;
    ajaxCallMessage.successCallBack = postSave;
    ajaxCallMessage.failureCallBack = postSave;

    performAjaxCall(ajaxCallMessage);

}

function showValidation(data) {

    if (data.controlsValidations != null && data.controlsValidations.length > 0) {
        for (var validationIndex = 0; validationIndex < data.controlsValidations.length; validationIndex++) {

            if (document.getElementById(data.controlsValidations[validationIndex].controlId + "validationspan") == null) {
                const element = document.getElementById(data.controlsValidations[validationIndex].controlId);
                var span = document.createElement('span');
                //span.setAttribute('onkeyup', 'clearValidationMessage();');
                span.setAttribute('id', data.controlsValidations[validationIndex].controlId + "validationspan");
                span.setAttribute('class', 'text text-white badge bg-danger fs-md mt-2 p-2 pt-1 pb-1 border-radius-3');
                span.textContent = data.controlsValidations[validationIndex].validationText;

                element.parentElement.appendChild(span);
                // Check if the element already has an onchange attribute
                var existingOnChange = element.getAttribute('onchange');
                if (existingOnChange) {
                    // If it does, append the new function to the existing one
                    if (!existingOnChange.includes('clearValidationMessage(this)')) {
                        element.setAttribute('onchange', element.getAttribute('onchange') + '; clearValidationMessage(this);');
                    }
                } else {
                    // If it doesn't, set the onchange attribute with the new function
                    element.setAttribute('onchange', 'clearValidationMessage(this);');
                }
            }
        }
        document.getElementById(data.controlsValidations[0].controlId).focus();
        document.getElementById(data.controlsValidations[0].controlId).scrollIntoView({ behavior: "smooth", block: "center" });
    }

    if (data.objectInitializationData != null && data.objectInitializationData.businessValidationResults != null && data.objectInitializationData.businessValidationResults.length > 0) {
        //if (document.getElementById("arabicSwitch").attributes["data-language"].value == "True") {
        //    document.getElementById("errorsDiv").innerHTML =
        //        "<div class='alert border border-danger text-black fs-3 fw-400' role='alert'><strong>يرجى تصحيح الأخطاء التالية</strong><ul class='fa-ul' id='errorsList'></ul></div>";
        //}
        //else {
        //    document.getElementById("errorsDiv").innerHTML =
        //        "<div class='alert gradient-color border border-danger text-white fs-lg fw-400' role='alert'><strong><i class='fal fa-exclamation-triangle mr-1'></i>Please review the errors.</strong><ul class='fa-ul' id='errorsList'></ul></div>";
        //}
        document.getElementById("errorsDiv").innerHTML =
            "<div class='alert border border-danger text-black fs-3 fw-400' role='alert'><strong>يرجى تصحيح الملاحظات التالية</strong><ul class='fa-ul' id='errorsList'></ul></div>";

        for (var validationIndex = 0; validationIndex < data.objectInitializationData.businessValidationResults.length; validationIndex++) {
            document.getElementById("errorsList").innerHTML +=
                "<li><i class='fa - li fa fa - square'></i>" + data.objectInitializationData.businessValidationResults[validationIndex].validationText + "</li>";

          //  document.getElementById("formTitle").scrollIntoView({ behavior: "smooth", block: "center" });
        }
    }
    else {
        document.getElementById("errorsDiv").innerHTML = "";
    }


    if (data.businessValidations != null && data.businessValidations.length > 0) {
        //if (document.getElementById("arabicSwitch").attributes["data-language"].value == "True") {
        //    document.getElementById("errorsDiv").innerHTML =
        //        "<div class='alert border border-danger text-black fs-3 fw-400' role='alert'><strong>يرجى تصحيح الأخطاء التالية</strong><ul class='fa-ul' id='errorsList'></ul></div>";
        //}
        //else {
        //    document.getElementById("errorsDiv").innerHTML =
        //        "<div class='alert gradient-color border border-danger text-white fs-lg fw-400' role='alert'><strong><i class='fal fa-exclamation-triangle mr-1'></i>Please review the errors.</strong><ul class='fa-ul' id='errorsList'></ul></div>";
        //}

        document.getElementById("errorsDiv").innerHTML =
            `
           <div class="dld-notification dld-notification-error">
              <div class="dld-notification-content">
                <div class="dld-notification-icon"><i class="bx bx-x-circle dld-icon-error fs-4 me-4"></i></div>
                <div class="dld-notification-text">
                  <h5 class="dld-notification-title">الرجاء مراجعة الملاحظات التالية</h5>

                  <ul class='dld-notification-message fa-ul  mt-2' id='errorsList'>
                    
                    </ul>
                </div>
              </div>
            </div>
            `;
            
        for (var validationIndex = 0; validationIndex < data.businessValidations.length; validationIndex++) {
            document.getElementById("errorsList").innerHTML +=
                "<li><i class='fa - li fa fa - square'></i>" + data.businessValidations[validationIndex].validationText + "</li>";

//            document.getElementById("formTitle").scrollIntoView({ behavior: "smooth", block: "center" });
        }
    }
    else {
        document.getElementById("errorsDiv").innerHTML = "";
    }

}

function postSave(data) {
    if (data.statusText != "error" && data.statusText != "parsererror") {

        if (data.html == "SESSION_EXPIRED") {//session is expired
            window.location.href = "Login.html";
        }
        else if (data.html == "NOT_AUTHORIZED") {//not authorized
            window.location.href = "MainView.html?o=AccessDenied";
        }
        else if (data.html == "SYSTEM_ERROR") {//system error
            window.location.href = "MainView.html?o=SystemError&id=" + data.objectId;
        }
        else 
        {//Success Operation

            showValidation(data);


            if ((data.controlsValidations != null && data.controlsValidations.length > 0)
                || (data.businessValidations != null && data.businessValidations.length > 0)) {
                document.getElementById("errorsDiv").scrollIntoView({ behavior: "smooth", block: "center" });
                // showConfirmationMessage("الأخطاء", "يرجى مراجعة الأخطاء و المحاولة مرة أخرى", "خطأ");
                Swal.fire({
  title: 'الأخطاء',
  text: 'يرجى مراجعة الأخطاء و المحاولة مرة أخرى',
  icon: 'error',
  confirmButtonText: 'موافق',
  customClass: {
    confirmButton: 'btn btn-secondary dld-btn dld-btn-sm rounded-sm',
  },
  buttonsStyling: false // Needed to apply your custom class
});
            }
            else {
                document.getElementById("hdnFormCode").value = data.formEncoder;
                /*document.getElementById("actionsDiv").innerHTML = data.Actions;*/

                if (data.successCallbackFunction != null && data.successCallbackFunction != "") {
                    window[data.successCallbackFunction](data);
                    return;
                }
                else if (data.callbackURL != null && data.callbackURL != "") {
                    window.location.href = data.callbackURL;//redirect to success URL
                }
                else {
                    showConfirmationMessage("نجاح العملية", "تمت العملية بنجاح", "success");//just show success msg
                }
            }

        }
    }
    else {
        window.location.href = "/Public/Error.aspx";
    }
}

function authenticate() {

    const uiRenderContainer = new UIRenderContainer();
    const ajaxCallMessage = new AjaxCallMessage();
    uiRenderContainer.formEncoder = "actionEncoder";
    uiRenderContainer.callerFormEncoder = "";
    ajaxCallMessage.data = uiRenderContainer;// JSON.stringify({ uiRenderContainer: uiRenderContainer });
    ajaxCallMessage.additionalData = "";
    ajaxCallMessage.url = webAPIURL + 'Initialization/Authenticate';
    ajaxCallMessage.successCallBack = performAuthorizedAction;
    ajaxCallMessage.failureCallBack = performAuthorizedAction;
    performAjaxCall(ajaxCallMessage);
}

function loadScript(scriptname, callback) {
    const existingScript = document.getElementById("loadedScript");

    if (existingScript) {
        // Remove the existing script
        existingScript.remove();
    }

    const script = document.createElement('script');
    script.src = '/assets/applicationjs/' + scriptname; // Replace with the path to your JavaScript file
    script.id = "loadedScript";
    script.onload = callback;
    document.head.appendChild(script);
}

// function populateApplicationMenu(data) {
//     document.getElementById('applicationSideMenu').outerHTML = data.actions;
// }

function populateTopNavigation(data) {
    document.getElementById('topNavigation').outerHTML = data.contentHTML;
    const savedLang = localStorage.getItem('lang') || 'ar';
    setLanguageLabel(savedLang);
}

function populateLogin(data) {
    //check if the cooies is available and can login directly
    let userprofile = getCookie('userprofile');

    if (userprofile != null) {
        window.location.href = "/MainView.html";
    }
    else {
        document.getElementById('mainContent').innerHTML = data.contentHTML;
    }
}

function callPerformLogin() {
    if (event.key === "Enter") {
        event.preventDefault(); // Prevent default form submission
        document.getElementById("btnLogin").click(); // Trigger button click
    }
}

function performLogin() {
    const uiRenderContainer = new UIRenderContainer();
    const ajaxCallMessage = new AjaxCallMessage();

    uiRenderContainer.additionalData = document.getElementById("txtUsername").value + "|" + document.getElementById("txtPassword").value;
    ajaxCallMessage.data = uiRenderContainer;
    ajaxCallMessage.additionalData = "";
    ajaxCallMessage.url = webAPIURL + 'UserManagement/Authenticate';
    ajaxCallMessage.successCallBack = performSuccessLogin;
    ajaxCallMessage.failureCallBack = performFailureLogin;
    performAjaxCall(ajaxCallMessage);
}

function performSuccessLogin(data) {

    if (data.actions == "Authenticated") {
        //create cookies
        setCookie("userprofile", data.businessObject, 1);

        window.location.href = "/MainView.html";
        document.getElementById("wrongLogin").style.display = "none";
    }
    else if (data.actions == "UnAuthenticated") {
        document.getElementById("txtPassword").value = "";
        document.getElementById("wrongLogin").style.display = "block";
    }
    else {
        document.getElementById("wrongLogin").style.display = "none";
        window.location.href = "/Error.html";
    }
}

function performFailureLogin(data) {
    alert('Server Error');
}


function showLoding() {
    Swal.fire({
        title: 'يتم معالجة الطلب .. الرجاء الانتظار', // Your custom text
        allowOutsideClick: false,
        allowEscapeKey: false,
        showConfirmButton: false, // This removes the "OK" button
        onOpen: () => {
            Swal.showLoading(); // This displays the loading spinner
        }
    });
}

function toogleAdvanceSearchBtnStyle(opertionType) { // search, reset
    var btn = document.getElementById("advnceSearchOffCanvasBtn");

    if (opertionType === "search") {
        btn.classList.remove("dld-btn-outline-secondary");
        btn.classList.add("btn");
        btn.classList.add("btn-danger");
    }
    if (opertionType === "reset") {
        btn.classList.remove("btn");
        btn.classList.remove("btn-danger");
        btn.classList.add("dld-btn-outline-secondary");
    }
}


function enableFormEdit(formDiv) {
    var elementsWithAttribute = $('#' + formDiv + ' [data-input]');

    for (var elementIndex = 0; elementIndex < elementsWithAttribute.length; elementIndex++) {
        var controlId = elementsWithAttribute[elementIndex].attributes["id"].value;
        enableControl(controlId);
    }
}


/**
 * populatePDFFile common function for export PDF
 * @param {any} data
 */
function populatePDFFile(data) {
    eval(`var docDefinition = ${data.html};`);
    pdfMake.createPdf(docDefinition).open();
}

/**
 * reverse string common function for export arabic PDF
 * @param {any} str
 * @returns
 */
function reverseString(str) {
    // Return the original input if it's not a valid string.
    if (!str || typeof str !== 'string') {
        return str;
    }

    // Handle multiline strings.
    // This is the new logic that doesn't break the original functionality.
    if (str.includes('\n')) {
        return str.split('\n').map(line => {
            const firstSpaceIndex = line.indexOf(' ');
            // For each line, reverse the words and trim whitespace.
            const part1 = line.substring(0, firstSpaceIndex + 1);
            const part2 = line.substring(firstSpaceIndex + 1);
            line = part1 + ' ' + part2;
            return line.split(' ').reverse().join(' ');
        }).join('\n');

    }

    const firstSpaceIndex = str.indexOf(' ');
    if (firstSpaceIndex !== -1) {
        const part1 = str.substring(0, firstSpaceIndex + 1);
        const part2 = str.substring(firstSpaceIndex + 1);
        str = part1 + ' ' + part2;
    }

    // Reverse the words in the single-line string.
    return str.split(' ').reverse().join(' ');
}

/**
 * reverse column common function for export arabic PDF
 * @param {any} str
 * @returns
 */
function reverseColumn(cols) {
    return cols.reverse();
}

