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
        else if (data.formComponentContainers[componentIndex].componentUniqueID == "divInspectionVisitDetails") {
            ajaxCallMessage.successCallBack = populateInspectionVistDetails;
            ajaxCallMessage.failureCallBack = populateInspectionVistDetails;
        }
        else if (data.formComponentContainers[componentIndex].componentUniqueID == "divInpsectionSiteHistory") {
            ajaxCallMessage.successCallBack = populateInpsectionSiteHistory;
            ajaxCallMessage.failureCallBack = populateInpsectionSiteHistory;
        }
        else if (data.formComponentContainers[componentIndex].componentUniqueID == "divInpsectionVisitCriterias") {
            ajaxCallMessage.successCallBack = populateInpsectionVisitCriterias;
            ajaxCallMessage.failureCallBack = populateInpsectionVisitCriterias;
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

function populateInspectionVistDetails(data) {
    document.getElementById("divInspectionVisitDetails").innerHTML = data.html;
}

function populateInpsectionSiteHistory(data) {
    document.getElementById("divInpsectionSiteHistory").innerHTML = data.html;;

    const historyFinalChartElements = document.querySelectorAll('.history-final-chart');

    historyFinalChartElements.forEach(function (itemElement) {
        initChart(itemElement, "CATEGORY");
    });


    // Get the current URL
    const currentUrl = window.location.href;
    // Create a URL object
    const url = new URL(currentUrl);
    // Use URLSearchParams to get query parameters
    const params = new URLSearchParams(url.search);
    const requestId = params.get('id');

    var currentRequestRow = document.getElementById("requestHistory_" + requestId);
    if (currentRequestRow) {
        currentRequestRow.classList.add("table-active");
        // Access the first <td> and then the <i> element within it
        var firstTd = currentRequestRow.getElementsByTagName("td")[0];
        if (firstTd) {
            var iconElement = firstTd.getElementsByTagName("span")[0];
            if (iconElement) {
                iconElement.classList.remove("d-none");
            }
        }
    }

}


function populateInpsectionVisitCriterias(data) {
    document.getElementById("divInpsectionVisitCriterias").innerHTML = data.html;
    const criteriaCategoriesChartElements = document.querySelectorAll('.category-chart');
    const criteriaChartElements = document.querySelectorAll('.criteria-chart');
    const fullWeightChartElements = document.querySelectorAll(".total-chart");


    criteriaCategoriesChartElements.forEach(function (itemElement) {
        initChart(itemElement, "CATEGORY");
    });

    criteriaChartElements.forEach(function (itemElement) {
        initChart(itemElement, "CRITERIA");
    });

    fullWeightChartElements.forEach(function (itemElement) {
        initChart(itemElement, "TOTAL");
    });

    var tooltipTriggerList = [].slice.call(document.querySelectorAll('[data-bs-toggle="tooltip"]'))
    var tooltipList = tooltipTriggerList.map(function (tooltipTriggerEl) {
        return new bootstrap.Tooltip(tooltipTriggerEl)
    });

    // remove all attachments
    // Use a CSS attribute selector to find all elements whose ID starts with "attachmentControlBtn_"
    const elementsToRemove = document.querySelectorAll('[id^="attachmentControlBtn_@IdAttachmentFileName"]');

    // Iterate through the NodeList and remove each element.
    elementsToRemove.forEach(element => {
        element.remove();
    });

    var attachmentsTables = document.getElementsByClassName("attachmentsTable");
    for (let i = 0; i < attachmentsTables.length; i++) {
        const rows = attachmentsTables[i].querySelectorAll("tr");

        // Loop through each row
        rows.forEach((row, index) => {
            // Get the first td element of the current row
            const firstTd = row.querySelector("td");

            // Check if a td was found
            if (firstTd) {
                // Set its inner text to the current row number (index + 1)
                firstTd.innerText = "المرفق " + (index + 1);
            }
        });
    }

}

function populateStepCommentSection(data) {
    document.getElementById("divStepCommentSection").innerHTML = data.html;
}

function loadInspectionSiteVisitsHistory(data) {
    const formContent = new FormContent();

    formContent.FormEncoder = document.getElementById("hdnFormCode").value;
    formContent.actionControlId = data.actionControlId;


    var pageIndex = $("#divInpsectionSiteHistory").find("#" + data.actionControlId).attr("data-page-index");
    formContent.pageIndex = (pageIndex) ? pageIndex : 0;
    formContent.pageSize = 5;

    return formContent;

}

function exportCompletedVisitAsPDF(data) {
    const formContent = new FormContent();

    formContent.FormEncoder = document.getElementById("hdnFormCode").value;
    formContent.actionControlId = data.actionControlId;


    return formContent;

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


function saveInspectionVisitCriteriaAssessmentValues(data) {
    showLoding();
    hideWarningMessage();
    const formContent = new FormContent();

    formContent.FormEncoder = document.getElementById("hdnFormCode").value;

    var assessmentForms = document.getElementsByClassName("assessmentCriteriaForm");
    for (let i = 0; i < assessmentForms.length; i++) {
        let criteriaId = assessmentForms[i].querySelector("input[data-input='InspectionVisitCriteriaID']").value;
        var criteriaAttachmentInputs = assessmentForms[i].querySelectorAll("input.attachmentFileHidden");
        const attachmetns = [];
        // Loop through each found element and push its value to the array.
        criteriaAttachmentInputs.forEach(input => {
            attachmetns.push(input.value);
        });
        const combinedString = attachmetns.join(",");
        assessmentForms[i].querySelector("input#attachmentFilesHidden_" + criteriaId).value = combinedString;

        const componentUnqiueId = assessmentForms[i].attributes["id"].value;
        const componentContent = new ComponentContent();
        componentContent.componentUnqiueId = componentUnqiueId;
        formContent.componentContents.push(captureComponentContent(componentContent));

    }

    formContent.actionControlId = data.actionControlId;

    return formContent;
}


const imageControlTemplate =
    `
        <tr class="attachmentControlBtnTemplate"  id="attachmentControlBtn_@IdAttachmentFileName">
            <td>@Record</td>
            <td>
                <button class="dld-btn dld-btn-secondary dld-btn-sm" id="viewBtn_@AttachmentFileName" type="button" onclick="viewAttachment('@AttachmentFileName')">
                    <i class='bx bx-image-alt'></i>
                </button>

                <button class=" dld-btn dld-btn-primary dld-btn-sm bg-red-500" type="button" onclick="deleteAttachment('@AttachmentFileName')">
                    <i class='bx bx-trash-alt'></i>
                </button>
                <input type="hidden" class="attachmentFileHidden" value="@AttachmentFileName" />
            </td>
        </tr>
    `

function uploadFile(id) {
    return new Promise((resolve, reject) => {
        let downloadSection = document.getElementById("downloadAttachmentSection_" + id);
        let attachmentTable = downloadSection.querySelector("tbody#attachmentsTable_" + id);
        const rowCount = attachmentTable.querySelectorAll("tr").length;
        let fileInput = document.getElementById("attachmentFile_" + id);
        if (rowCount >= 5) {
            fileInput.value = '';
            showToast("لقد تجاوزت الحد المسموح به لعدد المرفقات المحدد", "error");
            return;
        }
        if (!fileInput.files.length) {
            return;
        }
        const file = fileInput.files[0];
        const fileName = file.name;
        const fileExtension = fileName.split('.').pop().toLowerCase();;

        const fileSize = file.size; 
        const maxSizeBytes = 5 * 1024 * 1024;
        if (fileSize > maxSizeBytes) {
            showToast("عذراً، لا يمكن تحميل المرفق. حجم الملف يتجاوز الحد الأقصى المسموح به.", "error");
            // Clear the file input to prevent submission
            fileInput.value = '';
            return;
        }

        var formEncoder = document.getElementById("hdnFormCode").value;
        let formData = new FormData();
        formData.append("UploadedFile", file);
        formData.append("FormEncoder", formEncoder);

        fetch(`${webAPIURL}BusinessEntityDocument/UploadBusinessDocument`, {
            method: "POST",
            body: formData
        })
            .then(response => {
                if (!response.ok) {
                    throw new Error(`HTTP error! Status: ${response.status}`);
                }
                return response.json();
            })
            .then(data => {
                const tempDiv = document.createElement('tbody');
                tempDiv.innerHTML = imageControlTemplate;
                const newTr = tempDiv.firstElementChild;

                downloadSection.classList.remove("d-none");
                
                newTr.setAttribute("id", "attachmentControlBtn_" + data.fileName.replaceAll("\\", ""))
                const firstTd = newTr.querySelector("td");
                firstTd.innerText = "المرفق " + (rowCount + 1);
                const buttons = newTr.querySelectorAll('button');
                const escapedFileName = data.fileName.replace(/\\/g, '\\\\');
                buttons.forEach(button => {
                    const onclickAttr = button.getAttribute('onclick');
                    if (onclickAttr) {
                        // Use a regular expression to find the parameter inside the onclick function call.
                        // This pattern matches a string inside single quotes.
                        const newOnclickAttr = onclickAttr.replace(/'[^']+'/, "'" + escapedFileName + "'");
                        button.setAttribute('onclick', newOnclickAttr);
                    }
                });
                const hiddenInput = newTr.querySelectorAll('input.attachmentFileHidden');
                hiddenInput[0].value = escapedFileName;
                attachmentTable.appendChild(newTr);
                fileInput.value = '';
                newTr.classList.remove("d-none");

                showWarningMessage(id);
                showToast("تم رفع المرفق بنجاح", "success");
                resolve(data);
            })
            .catch(error => {
                showToast("حدث خطأ برفع المرفق " + error, "error");
                reject(error);
            });
    });
}

function viewAttachment(attachmentName) {
    return new Promise((resolve, reject) => {

        var formEncoder = document.getElementById("hdnFormCode").value;

        const viewData = {
            FileName: attachmentName,
            FormEncoder: formEncoder
        };

        fetch(`${webAPIURL}BusinessEntityDocument/ViewDocumentByName`, {
            method: "POST",
            headers: {
                "Content-Type": "application/json" // Crucial: Tell the server we're sending JSON
            },
            body: JSON.stringify(viewData)
        })
            .then(response => {
                if (!response.ok) {
                    throw new Error(`HTTP error! Status: ${response.status}`);
                }

                return response.json();

            })
            .then(data => {
                const imgModal = document.getElementById('imageModal');
                if (imgModal) {
                    var imgElement = document.getElementById('modalImage');
                    imgElement.attributes["src"].value = data.fileBase64;
                    const modalObject = new bootstrap.Modal(imgModal);
                    modalObject.show();
                }
            })
            .catch(error => {
                showToast("حدث خطأ بعرض المرفق " + error, "error");
                reject(error);
            });
    });
}

function deleteAttachment(attachmentName) {
    return new Promise((resolve, reject) => {
        var attachmentNameId = attachmentName.replaceAll("\\", "");
        let attachmentControlBtn = document.getElementById("attachmentControlBtn_" + attachmentNameId);

        var formEncoder = document.getElementById("hdnFormCode").value;

        const deleteData = {
            FileName: attachmentName,
            FormEncoder: formEncoder
        };

        fetch(`${webAPIURL}BusinessEntityDocument/DeleteDocumentByName`, {
            method: "POST",
            headers: {
                "Content-Type": "application/json" // Crucial: Tell the server we're sending JSON
            },
            body: JSON.stringify(deleteData)
        })
            .then(response => {
                if (!response.ok) {
                    throw new Error(`HTTP error! Status: ${response.status}`);
                }
                return response.json();
            })
            .then(data => {

                const attachmentTable = attachmentControlBtn.closest('tbody');
                
                const criteriaId = attachmentTable.getAttribute('data-criteria-id');
                attachmentControlBtn.remove();
                const rowCount = attachmentTable.querySelectorAll("tr").length;
                if (rowCount == 0) {
                    let downloadSection = document.getElementById("downloadAttachmentSection_" + criteriaId);
                    downloadSection.classList.add("d-none");
                } else {
                    
                    const rows = attachmentTable.querySelectorAll("tr");

                    // Loop through each row
                    rows.forEach((row, index) => {
                        // Get the first td element of the current row
                        const firstTd = row.querySelector("td");

                        // Check if a td was found
                        if (firstTd) {
                            // Set its inner text to the current row number (index + 1)
                            firstTd.innerText = "المرفق " + (index + 1);
                        }
                    });
                }
                showWarningMessage(criteriaId);
                showToast("تم حذف المرفق بنجاح", "success");
                resolve(data);
            })
            .catch(error => {
                showToast("حدث خطأ بحذف المرفق " + error, "error");
                reject(error);
            });
    });
}


function showWarningMessage(id) {
    document.getElementById("changeFormWarningMessage_" + id).classList.remove("d-none");

}
function hideWarningMessage() {
    const visibleWarningParagraphs = document.querySelectorAll('p.unsaved-warning-message:not(.d-none)');
    if (visibleWarningParagraphs.length > 0) {
        visibleWarningParagraphs.forEach(pElement => {
            pElement.classList.add("d-none");
        });
    }

}


function redirectToRequestPage(data) {
    const currentUrl = new URL(window.location.href);
    const searchParams = currentUrl.searchParams;
    newParams = { action: 'success' }
    // Update or add new parameters
    for (const key in newParams) {
        if (newParams.hasOwnProperty(key)) {
            const value = newParams[key];
            if (value === null || value === undefined) {
                // Remove the parameter if value is null/undefined
                searchParams.delete(key);
            } else {
                // Add or update the parameter
                searchParams.set(key, value);
            }
        }
    }

    // Assign the new URL back to the browser's location
    window.location.href = currentUrl.toString();
}

function finalizeVisitValidation() {

    const triggerButtonId = "btnFinalizeRealAction";

    var assessmentForm = isAssessmentFormSubmitted();

    if (!assessmentForm.isSubmitted) {
        Swal.fire(
            {
                title: assessmentForm.message,
                icon: "warning",
                confirmButtonText: "موافق",
                showCancelButton: false,
            });
    } else {
        Swal.fire(
            {
                title: "للمتابعة يرجى إدخال ملاحظاتك على الزيارة",
                icon: "info",
                confirmButtonText: "إنهاء الزيارة",
                cancelButtonText: "إلغاء",
                buttonsStyling: false,
                showCancelButton: true,
                input: "textarea",
                showLoaderOnConfirm: true,
                allowOutsideClick: false,
                allowEscapeKey: false,
                customClass: {
                    confirmButton: 'dld-btn dld-btn-secondary dld-btn-sm me-2',
                    cancelButton: 'dld-btn dld-btn-secondary dld-btn-sm bg-gray-400',
                    input: 'input-field text-dark heading-5 shadow-md rounded-sm'
                },
                preConfirm: (notes) => {
                    if (notes) {
                        document.getElementById("txtStepComment").value = notes;
                    }
                    else {
                        Swal.showValidationMessage('ملاحظاتك على الزيارة مطلوبة')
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

}

function cancelRequestValidation() {

    const triggerButtonId = "btnCancelRealAction";
    var isVisitStarted = false;
    var inspectionVisitCriteriaDiv = document.getElementById("divInpsectionVisitCriterias");
    if (inspectionVisitCriteriaDiv && inspectionVisitCriteriaDiv.innerHTML.trim() != "") {
        isVisitStarted = true;
    }

    if (isVisitStarted) {
        Swal.fire(
            {
                title: "تأكيد إلغاء الزيارة الجارية",
                text: "لقد بدأت الزيارة بالفعل. سيؤدي إلغاؤها الآن إلى فقدان كافة بيانات التقييم المدخلة. هل أنت متأكد من رغبتك في المتابعة؟ للتأكيد أدخل سبب الإلغاء",
                icon: "warning",
                confirmButtonText: "إلغاء الزيارة",
                cancelButtonText: "الاحتفاظ بالزيارة",
                showCancelButton: true,
                input: "textarea",
                showLoaderOnConfirm: true,
                allowOutsideClick: false,
                allowEscapeKey: false,
                buttonsStyling: false,
                customClass: {
                    confirmButton: 'dld-btn dld-btn-secondary dld-btn-sm me-2',
                    cancelButton: 'dld-btn dld-btn-secondary dld-btn-sm bg-gray-400',
                    input: 'input-field text-dark heading-5 shadow-md rounded-sm'
                },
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
    } else {
        Swal.fire(
            {
                title: "للمتابعة يرجى إدخال سبب الإلغاء",
                icon: "warning",
                confirmButtonText: "إلغاء الزيارة",
                cancelButtonText: "الاحتفاظ بالزيارة",
                showCancelButton: true,
                input: "textarea",
                showLoaderOnConfirm: true,
                allowOutsideClick: false,
                allowEscapeKey: false,
                 buttonsStyling: false,
                customClass: {
                    confirmButton: 'dld-btn dld-btn-secondary dld-btn-sm me-2',
                    cancelButton: 'dld-btn dld-btn-secondary dld-btn-sm bg-gray-400',
                    input: 'input-field text-dark heading-5 shadow-md rounded-sm'
                },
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

}


function sendInspectionVisitRequest(data) {
    showLoding();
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

function calculateAssement(complianceType, criteriaId, categoryId,
    criteriaWeightWithinCategory, criteriaWeightWithinTotal) {

    const currentSelect = document.getElementById(complianceType + '_' + criteriaId);
    const criteriaChart = document.getElementById('criteria-chart_' + criteriaId);
    const criteriaCategoryChart = document.getElementById('category-chart_' + categoryId);
    const totalAssessmentChart_Top = document.getElementById("totalChart_Top");
    const totalAssessmentChart_Bottom = document.getElementById("totalChart_Bottom");

    var currentCriteriaAssessment = criteriaChart.attributes["chart-value"].value;
    // var currentCriteriaAssessment = currentCriteriaPercentage / 100.0;

    var newCriteriaValue = currentSelect.value;
    if (!newCriteriaValue)
        newCriteriaValue = 0;

    var newCriteriaAssessment = (newCriteriaValue / 5.0);
    criteriaChart.attributes["chart-value"].value = newCriteriaAssessment;


    var currentCategoryAssessment = criteriaCategoryChart.attributes["chart-value"].value;
    //var currentCategoryAssessment = currentCategoryPercentage / 100.0;


    var newCategoryAssessment = (currentCategoryAssessment - currentCriteriaAssessment * parseFloat(criteriaWeightWithinCategory));
    newCategoryAssessment += (newCriteriaAssessment * parseFloat(criteriaWeightWithinCategory));
    criteriaCategoryChart.attributes["chart-value"].value = newCategoryAssessment;
    //newCategoryAssessment = roundToTwoDecimalPlaces(newCategoryAssessment);


    var currentTotalAssessment = totalAssessmentChart_Top.attributes["chart-value"].value;
    // var currentTotalAssessment = currentTotalPercentage / 100.0;

    var newTotalAssessment = currentTotalAssessment - (currentCriteriaAssessment * parseFloat(criteriaWeightWithinTotal));
    newTotalAssessment += (newCriteriaAssessment * parseFloat(criteriaWeightWithinTotal));
    totalAssessmentChart_Top.attributes["chart-value"].value = newTotalAssessment;
    totalAssessmentChart_Bottom.attributes["chart-value"].value = newTotalAssessment;
    //newTotalAssessment = roundToTwoDecimalPlaces(newTotalAssessment).toFixed(2);;

    var newCriteriaPercentage = newCriteriaAssessment * 100.0;
    var newCategoryPercentage = parseFloat(newCategoryAssessment * 100.0).toFixed(2);
    var newTotalPercentage = parseFloat(newTotalAssessment * 100.0).toFixed(2);


    UpdateChart(criteriaChart, newCriteriaPercentage);
    UpdateChart(criteriaCategoryChart, newCategoryPercentage);
    UpdateChart(totalAssessmentChart_Top, newTotalPercentage);
    UpdateChart(totalAssessmentChart_Bottom, newTotalPercentage);

    showWarningMessage(criteriaId);
}


var charts = new Map();
function initChart(chartItem, chartType) {
    var chartItemAssesmentValue = chartItem.attributes["chart-percentage"].value;


    const bootstrapColors = {
        primary: '#696cff',
        secondary: '#8592a3',
        success: '#71dd37',
        info: '#03c3ec',
        warning: '#ffab00',
        danger: '#ff3e1d',
    };


    var height = 75;
    var width = 75;
    var hollowSize = '72%';
    var dataLabelValueFontSize = '14px';
    var dataLabelValueOffsetY = 4;
    var fillColor = bootstrapColors.secondary;

    if (chartType == 'CATEGORY') {
        height = 75;
        width = 75;
        hollowSize = '72%';
        dataLabelValueFontSize = '6px';
        dataLabelValueOffsetY = 5;
        fillColor = bootstrapColors.primary;
    } else if (chartType == 'TOTAL') {
        height = 75;
        width = 75;
        hollowSize = '70%';
        dataLabelValueFontSize = '15px';
        dataLabelValueOffsetY = 6;
        fillColor = bootstrapColors.info;
    }


    // --- ApexCharts Options ---
    var options = {
        chart: {
            height: height, // Key: Significantly reduced height to match image size
            width: width,  // Key: Set width explicitly for a perfect circle
            type: 'radialBar',
            sparkline: {
                enabled: true // Keeps it compact without extra labels/axes
            },
            parentHeightOffset: 0, // Critical for tight spacing
        },
        series: [chartItemAssesmentValue],

        plotOptions: {
            radialBar: {
                startAngle: -90,
                endAngle: 270,
                hollow: {
                    margin: 0,
                    size: hollowSize, // Adjusted for similar bar thickness
                    background: '#fff', // White background for hollow
                    position: 'front',
                    dropShadow: {
                        enabled: false, // Image doesn't show shadow, so disable
                    }
                },
                track: {
                    background: '#eceff1', // Light grey from image for the track
                    strokeWidth: '100%',   // Fill the track completely
                    opacity: 1,
                    margin: 0,             // No margin for track
                },
                dataLabels: {
                    show: true,
                    name: {
                        show: false // No label needed
                    },
                    value: {
                        show: true,
                        fontSize: dataLabelValueFontSize, // Font size to match 35% in image
                        fontWeight: 530,  // Match boldness
                        color: '#333',    // Dark grey text color for the value
                        offsetY: dataLabelValueOffsetY,       // Centered
                        formatter: function (val) {
                            return val + '%';
                        }
                    },
                    total: {
                        show: false
                    }
                }
            }
        },
        fill: {
            type: 'solid',
            // Dynamic color based on value, using Bootstrap's color palette
            colors: [function ({ value, seriesIndex, w }) {
                if (value <= 20)
                    return bootstrapColors.danger;
                else if (value > 20 && value <= 50)
                    return bootstrapColors.warning;
                else if (value > 50)
                    return bootstrapColors.info;
                return fillColor;
            }]
        },
        stroke: {
            lineCap: 'round', // Rounded ends
            width: 5,         // Adjusted for bar thickness
        },
        tooltip: {
            enabled: false // No tooltip needed
        },
        // No labels property needed
    };
    var chartId = chartItem.attributes["id"].value;
    var chart = new ApexCharts(chartItem, options);
    charts.set(chartId, chart);

    chart.render();

}

function UpdateChart(chartElement, newSeriresValue) {

    // Update percentage value within the element
    chartElement.attributes["chart-percentage"].value = newSeriresValue;

    // Get chart object and update progress value
    const chartId = chartElement.attributes["id"].value;
    var chart = charts.get(chartId);
    chart.updateSeries([newSeriresValue]);
}

// function showToast(message, type) {
//     console.log(`${type}: ${message}`);
//     if (typeof bootstrap !== 'undefined') {
//         var toastEl = document.getElementById('toast');
//         var toast = new bootstrap.Toast(toastEl);
//         document.getElementById('toastBody').innerHTML = message;
//         document.getElementById('toast').className = ` bs-toast toast bg-${type === 'error' ? 'danger' : 'success'}`;
//         document.getElementById('toastHeader').innerText = `${type === 'error' ? 'إشعار فشل' : 'إشعار نجاح'}`;
//         toast.show();
//     }
// }

function showToast(message, type = 'success') {
    const toast = document.getElementById('toast');
    const toastIcon = document.getElementById('toast-icon');
    const toastMessage = document.getElementById('toastMessage');

    toastMessage.textContent = message;


    toast.style.background = type === 'error' ? '#dc3545' : '#28a745';


    toastIcon.className = type === 'error' ? 'bx bx-error-alt fs-4' : 'bx bx-check-circle fs-4';


    toast.classList.add('show');


    setTimeout(() => {
        toast.classList.remove('show');
    }, 3000);
}




window.addEventListener('beforeunload', function (event) {
    var assessmentForm = isAssessmentFormSubmitted();
    if (!assessmentForm.isSubmitted) {
        event.returnValue = assessmentForm.message;// For older browsers
        return assessmentForm.message;
    }
});

function isAssessmentFormSubmitted() {
    const visibleWarningParagraphs = document.querySelectorAll('p.unsaved-warning-message:not(.d-none)');
    if (visibleWarningParagraphs.length > 0) {
        return {
            isSubmitted: false,
            message: visibleWarningParagraphs[0].innerText
        };
    }
    return {
        isSubmitted: true,
        message: ""
    };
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
