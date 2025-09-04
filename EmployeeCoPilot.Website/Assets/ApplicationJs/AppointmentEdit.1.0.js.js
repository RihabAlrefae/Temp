
function populateappointmentEdit(data) {
    document.getElementById('mainContent').innerHTML = data.contentHTML;
    setFormEncoder(data);
}

initForm('AppointmentEdit', populateappointmentEdit, populateappointmentEdit, null, false);


async function performSaveAppointment() {
    const formContent = new FormContent();
    const ajaxCallMessage = new AjaxCallMessage();

    const componentContent = new ComponentContent();
    componentContent.componentUnqiueId = "divAppointmentDetails";
    formContent.componentContents.push(captureComponentContent(componentContent));

    formContent.FormEncoder = document.getElementById("hdnFormCode").value;


    ajaxCallMessage.data = formContent;
    ajaxCallMessage.additionalData = "";
    ajaxCallMessage.url = webAPIURL + 'Appointment/SaveAppointment';
    ajaxCallMessage.successCallBack = postSaveAppointment;
    ajaxCallMessage.failureCallBack = postSaveAppointment;
    await performAjaxCall(ajaxCallMessage);
}

function postSaveAppointment(data) {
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
        else {//Success Operation

            showValidation(data);

            var requiredServiceValidation = document.getElementById("drpAppointmentServicesvalidationspan");
            if (requiredServiceValidation) {
                var daysValidation = document.getElementById("dtRequestedDatevalidationspan");
                var timesValidation = document.getElementById("dtRequestedTimevalidationspan");

                if (daysValidation)
                    daysValidation.remove();
                if (timesValidation)
                    timesValidation.remove();

            }


            if ((data.controlsValidations != null && data.controlsValidations.length > 0)
                || (data.businessValidations != null && data.businessValidations.length > 0)) {
                document.getElementById("errorsDiv").scrollIntoView({ behavior: "smooth", block: "center" });
                showConfirmationMessage("الملاحظات", "يرجى مراجعة الملاحظات و المحاولة مرة أخرى", "error");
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



function getAvailableDays() {
    document.getElementById("availableDays").innerHTML = "";
    document.getElementById("availableTimeSlots").innerHTML = "";

    var selectedService = document.getElementById("drpAppointmentServices").value;

    if (!selectedService) {
        document.getElementById("availableDaysMessage").classList.remove("d-none");
        return;
    }

    document.getElementById("availableDaysMessage").classList.add("d-none");

    const formContent = new FormContent();
    const ajaxCallMessage = new AjaxCallMessage();

    formContent.FormEncoder = document.getElementById("hdnFormCode").value;

    formContent.searchCriterias.push(
        {
            key: "RequestedServiceID",
            value: selectedService
        });
    

    ajaxCallMessage.data = formContent;
    ajaxCallMessage.additionalData = "";
    ajaxCallMessage.url = webAPIURL + 'Appointment/GetAppointmentServiceAcceptedDays';
    ajaxCallMessage.successCallBack = populateAvailableDays;
    ajaxCallMessage.failureCallBack = populateAvailableDays;
    performAjaxCall(ajaxCallMessage);

    var hiddenRequestedTime = document.getElementById("dtRequestedTime");
    hiddenRequestedTime.value = "";
}

function populateAvailableDays(data) {
    document.getElementById("availableDays").innerHTML = data.html;
    const radioElement = document.getElementsByName("RequestedDate")[0];
    radioElement.checked = true;
    radioElement.dispatchEvent(new Event('change', { bubbles: true }));
}


function getAvailableDayTimeSlots(date) {
    var hiddenRequestedTime = document.getElementById("dtRequestedTime");
    hiddenRequestedTime.value = "";

    var selectedService = document.getElementById("drpAppointmentServices").value;

    if (!selectedService) {
        document.getElementById("availableDaysMessage").classList.remove("d-none");
        return;
    }

    var hiddenRequestedDate = document.getElementById("dtRequestedDate");
    hiddenRequestedDate.value = date;
    clearValidationMessage(hiddenRequestedDate);

    const formContent = new FormContent();
    const ajaxCallMessage = new AjaxCallMessage();

    formContent.FormEncoder = document.getElementById("hdnFormCode").value;

    formContent.searchCriterias.push(
        {
            key: "RequestedServiceID",
            value: selectedService
        });
    
    formContent.searchCriterias.push(
        {
            key: "RequestedDate",
            value: date
        });


    ajaxCallMessage.data = formContent;
    ajaxCallMessage.additionalData = "";
    ajaxCallMessage.url = webAPIURL + 'Appointment/GetAppointmentServiceAcceptedDayTimeSlots';
    ajaxCallMessage.successCallBack = populateAvailableDayTimeSlots;
    ajaxCallMessage.failureCallBack = populateAvailableDayTimeSlots;
    performAjaxCall(ajaxCallMessage);
}

function populateAvailableDayTimeSlots(data) {
    document.getElementById("availableTimeSlots").innerHTML = data.html;
}

function setRequestedTimeSlots(time) {
    var hiddenRequestedTime = document.getElementById("dtRequestedTime");
    hiddenRequestedTime.value = time;
    clearValidationMessage(hiddenRequestedTime);
}


$(function () {
    const selectIds = ['#drpVisitCategory', '#drpCustomerTypes', '#drpAppointmentServices'];

    const interval = setInterval(function () {
        let allCleaned = true;

        selectIds.forEach(function (id) {
            const $select = $(id);
            const $options = $select.find('option');

            if ($select.length && $options.length > 0) {
                $options.each(function () {
                    if ($(this).val() === '' && $(this).text().trim() === '---اختر---') {
                        $(this).remove();
                    }
                });
            } else {
                allCleaned = false;
            }
        });

        if (allCleaned) {
            clearInterval(interval);
        }
    }, 100);
});



