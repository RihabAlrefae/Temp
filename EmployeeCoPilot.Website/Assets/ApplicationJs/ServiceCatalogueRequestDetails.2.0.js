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

        if (data.formComponentContainers[componentIndex].componentUniqueID == "divStepCommentSection") {
            ajaxCallMessage.successCallBack = populateStepCommentSection;
            ajaxCallMessage.failureCallBack = populateStepCommentSection;
        }
        else if (data.formComponentContainers[componentIndex].componentUniqueID == divServiceCatalogueRequestTrailId) {
            ajaxCallMessage.successCallBack = populateServiceCatalogueRequestTrail;
            ajaxCallMessage.failureCallBack = populateServiceCatalogueRequestTrail;
        }
        else if (data.formComponentContainers[componentIndex].componentUniqueID == "divServiceDetails") {
                ajaxCallMessage.successCallBack = populateServiceBasicDetails;
                ajaxCallMessage.failureCallBack = populateServiceBasicDetails;
        }

        else if (data.formComponentContainers[componentIndex].componentUniqueID == "divServiceRelations") {

            ajaxCallMessage.successCallBack = populateServiceRelationsDetails;
            ajaxCallMessage.failureCallBack = populateServiceRelationsDetails;
        }
        else if (data.formComponentContainers[componentIndex].componentUniqueID == "divServiceBeneficiaries") {

            ajaxCallMessage.successCallBack = populateServiceBeneficiaries;
            ajaxCallMessage.failureCallBack = populateServiceBeneficiaries;
        }
        else if (data.formComponentContainers[componentIndex].componentUniqueID == "divServicePartners") {

            ajaxCallMessage.successCallBack = populateServicePartners;
            ajaxCallMessage.failureCallBack = populateServicePartners;
        }
        else if (data.formComponentContainers[componentIndex].componentUniqueID == "divServiceFees") {

            ajaxCallMessage.successCallBack = populateServiceFees;
            ajaxCallMessage.failureCallBack = populateServiceFees;
        }
        else if (data.formComponentContainers[componentIndex].componentUniqueID == "divServicePaymentMethods") {

            ajaxCallMessage.successCallBack = populateServicePaymentMethods;
            ajaxCallMessage.failureCallBack = populateServicePaymentMethods;
        }
        else if (data.formComponentContainers[componentIndex].componentUniqueID == "divServiceOutputs") {

            ajaxCallMessage.successCallBack = populateServiceOutputs;
            ajaxCallMessage.failureCallBack = populateServiceOutputs;
        }
        else if (data.formComponentContainers[componentIndex].componentUniqueID == "divServiceRequirements_Individuals") {

            ajaxCallMessage.successCallBack = populateServiceRequirements_Individuals;
            ajaxCallMessage.failureCallBack = populateServiceRequirements_Individuals;
        }
        else if (data.formComponentContainers[componentIndex].componentUniqueID == "divServiceRequirements_Companies") {

            ajaxCallMessage.successCallBack = populateServiceRequirements_Companies;
            ajaxCallMessage.failureCallBack = populateServiceRequirements_Companies;
        }
        else if (data.formComponentContainers[componentIndex].componentUniqueID == "divServiceTermsAndConditions") {

            ajaxCallMessage.successCallBack = populateServiceTermsAndConditions;
            ajaxCallMessage.failureCallBack = populateServiceTermsAndConditions;
        }

        else if (data.formComponentContainers[componentIndex].componentUniqueID == "divServiceDeliveryChannels_English") {

            ajaxCallMessage.successCallBack = populateServiceDeliveryChannels_English;
            ajaxCallMessage.failureCallBack = populateServiceDeliveryChannels_English;
        }
        else if (data.formComponentContainers[componentIndex].componentUniqueID == "divServiceDeliveryChannels") {

            ajaxCallMessage.successCallBack = populateServiceDeliveryChannels;
            ajaxCallMessage.failureCallBack = populateServiceDeliveryChannels;
        }
        else if (data.formComponentContainers[componentIndex].componentUniqueID == "divServiceInternalRelations") {

            ajaxCallMessage.successCallBack = populateServiceInternalRelations;
            ajaxCallMessage.failureCallBack = populateServiceInternalRelations;
        }
        else if (data.formComponentContainers[componentIndex].componentUniqueID == "divServiceProcedures") {

            ajaxCallMessage.successCallBack = populateServiceProcedures;
            ajaxCallMessage.failureCallBack = populateServiceProcedures;
        }
        else if (data.formComponentContainers[componentIndex].componentUniqueID == "divServiceSupportingDocuments") {

            ajaxCallMessage.successCallBack = populateServiceSupportingDocuments;
            ajaxCallMessage.failureCallBack = populateServiceSupportingDocuments;
        }
        else if (data.formComponentContainers[componentIndex].componentUniqueID == divServiceCataloguetStatusWizardId) {
            ajaxCallMessage.successCallBack = populateServiceCatalogueRequestStatusWizard;
            ajaxCallMessage.failureCallBack = populateServiceCatalogueRequestStatusWizard;
        }
        else if (data.formComponentContainers[componentIndex].componentUniqueID == "divServiceComparision") {
            ajaxCallMessage.successCallBack = populateServiceComparision;
            ajaxCallMessage.failureCallBack = populateServiceComparision;
        }
        else if (data.formComponentContainers[componentIndex].componentUniqueID == "divStepCommentChecklist") {
                ajaxCallMessage.successCallBack = populateStepCommentChecklistSection;
                ajaxCallMessage.failureCallBack = populateStepCommentChecklistSection;
            
        }
        else if (data.formComponentContainers[componentIndex].componentUniqueID == "divStepCommentGrid") {
            ajaxCallMessage.successCallBack = populateStepCommentGridSection;
            ajaxCallMessage.failureCallBack = populateStepCommentGridSection;

        }
        else {
            continue;
        }
        performAjaxCall(ajaxCallMessage);

    }
    setTimeout(() => {
        if (window.SectionDirtyTracking) {
            window.SectionDirtyTracking.setupSectionTracking();
            console.log('Section-based dirty tracking initialized');
        }
    }, 1000);
}

function populateServiceBasicDetails(data) {
    document.getElementById("divServiceDetails").innerHTML = data.html;
    setupSectionTrackingAfterLoad('divServiceDetails');

}
function populateServiceRelationsDetails(data) {
    if (document.getElementById("divServiceRelations") != null) {
        document.getElementById("divServiceRelations").innerHTML = data.html;
        setupSectionTrackingAfterLoad('divServiceRelations');

    }
}
function populateServiceSupportingDocuments(data) {
    if (document.getElementById("divServiceSupportingDocuments") != null) {
        document.getElementById("divServiceSupportingDocuments").innerHTML = data.html;
        setupSectionTrackingAfterLoad('divServiceSupportingDocuments');

    }
}

function populateServiceProcedures(data) {
    if (document.getElementById("divServiceProcedures") != null) {
        document.getElementById("divServiceProcedures").innerHTML = data.html;
        setupSectionTrackingAfterLoad('divServiceProcedures');

    }
}
function populateServiceBeneficiaries(data) {
    if (document.getElementById("divServiceBeneficiaries") != null) {
        document.getElementById("divServiceBeneficiaries").innerHTML = data.html;
        setupSectionTrackingAfterLoad('divServiceBeneficiaries');
    }
}
function populateServicePartners(data) {
    if (document.getElementById("divServicePartners") != null) {
        document.getElementById("divServicePartners").innerHTML = data.html;
        setupSectionTrackingAfterLoad('divServicePartners');
    }
}
function populateServiceFees(data) {
    if (document.getElementById("divServiceFees") != null) {
        document.getElementById("divServiceFees").innerHTML = data.html;
        setupSectionTrackingAfterLoad('divServiceFees');
    }
}
function populateServicePaymentMethods(data) {
    if (document.getElementById("divServicePaymentMethods") != null) {
        document.getElementById("divServicePaymentMethods").innerHTML = data.html;
        setupSectionTrackingAfterLoad('divServicePaymentMethods');
    }
}
function saveServiceCatalogueItemBasicDetails(data) {
    const formContent = new FormContent();

    formContent.FormEncoder = document.getElementById("hdnFormCode").value;

    const componentContent = new ComponentContent();

    componentContent.componentUnqiueId = "divServiceDetails";

    formContent.componentContents.push(captureComponentContent(componentContent));

    formContent.actionControlId = data.actionControlId;

    markSectionSaved('divServiceDetails');
    return formContent;
}

function populateServiceOutputs(data) {
    if (document.getElementById("divServiceOutputs") != null) {
        document.getElementById("divServiceOutputs").innerHTML = data.html;
        setupSectionTrackingAfterLoad('divServiceOutputs');
    }
}
function populateServiceRequirements_Individuals(data) {
    if (document.getElementById("divServiceRequirements_Individuals") != null) {
        document.getElementById("divServiceRequirements_Individuals").innerHTML = data.html;
        setupSectionTrackingAfterLoad('divServiceRequirements_Individuals');
    }
}
function populateServiceRequirements_Companies(data) {
    if (document.getElementById("divServiceRequirements_Companies") != null) {
        document.getElementById("divServiceRequirements_Companies").innerHTML = data.html;
        setupSectionTrackingAfterLoad('divServiceRequirements_Companies');
    }
}
function populateServiceTermsAndConditions(data) {
    if (document.getElementById("divServiceTermsAndConditions") != null) {
        document.getElementById("divServiceTermsAndConditions").innerHTML = data.html;
        setupSectionTrackingAfterLoad('divServiceTermsAndConditions');
    }
}
function populateServiceCatalogueRequestTrail(data) {
    document.getElementById(divServiceCatalogueRequestTrailId).innerHTML = data.html;

}
function populateServiceComparision(data) {
    document.getElementById('divServiceComparision').innerHTML = data.html;

}
function populateStepCommentSection(data) {
    document.getElementById("divStepCommentSection").innerHTML = data.html;
}
function populateStepCommentChecklistSection(data) {
    document.getElementById("divStepCommentChecklist").innerHTML = data.html;
}

function populateStepCommentGridSection(data) {
    document.getElementById("divStepCommentGrid").innerHTML = data.html;

    setupSectionTrackingAfterLoad('divStepCommentGrid');
}

function saveComment(data) {
    const formContent = new FormContent();

    formContent.FormEncoder = document.getElementById("hdnFormCode").value;

    var saveButton = document.getElementById(data.actionControlId);

    const componentContent = new ComponentContent();

    componentContent.componentUnqiueId = saveButton.attributes["data-component-content"].value;

    formContent.componentContents.push(captureComponentContent(componentContent));

    componentContent.componentUnqiueId = saveButton.attributes["data-component-uniqueid"].value;

    formContent.actionControlId = data.actionControlId;

    formContent.ObjectId = saveButton.attributes["data-value"].value;

    markSectionSaved(componentContent.componentUnqiueId);
    return formContent;
}

function addComment(data) {
    const formContent = new FormContent();

    formContent.FormEncoder = document.getElementById("hdnFormCode").value;

    var saveButton = document.getElementById(data.actionControlId);

    const componentContent = new ComponentContent();

    componentContent.componentUnqiueId = saveButton.attributes["data-component-content"].value;

    formContent.componentContents.push(captureComponentContent(componentContent));

    componentContent.componentUnqiueId = saveButton.attributes["data-component-uniqueid"].value;

    formContent.actionControlId = data.actionControlId;

    formContent.ObjectId = saveButton.attributes["data-value"].value;

    markSectionSaved(componentContent.componentUnqiueId);
    return formContent;
}

function refreshComments(data) {
    document.getElementById("btnRefreshWorkflowStepComments").click();
}

function refreshCommentGrid() {
    const formContent = new FormContent();

    formContent.FormEncoder = document.getElementById("hdnFormCode").value;

    return formContent;
}

function toggleCommentIsDone(data) {

    var toggleAction = document.getElementById(data.actionControlId);
    var componentUnqiueId = toggleAction.attributes["data-component-uniqueid"].value;   
    var checkValue = toggleAction.checked;

    const formContent = new FormContent();

    formContent.FormEncoder = document.getElementById("hdnFormCode").value;


    const componentContent = new ComponentContent();

    componentContent.componentUnqiueId = componentUnqiueId;
    var controlContent = new ControlContent();
    controlContent.controlId = toggleAction.attributes["id"].value;
    controlContent.content = checkValue.toString();
    componentContent.controlContents.push(controlContent);

    formContent.ObjectId = toggleAction.attributes["data-value"].value;

    formContent.componentContents.push(componentContent);
    formContent.actionControlId = data.actionControlId;

    return formContent;

}

document.addEventListener("change", function (e) {
    // if select all is changed
    if (e.target.id === "selectAllComments") {
        const checked = e.target.checked;
        document.querySelectorAll("input.child[type='checkbox']").forEach(cb => {
            cb.checked = checked;
            // if you want to fire the same onchange logic
            cb.dispatchEvent(new Event("change", { bubbles: true }));
        });
    }

    // if any child checkbox is changed → update "select all"
    if (e.target.classList.contains("child")) {
        const all = document.querySelectorAll("input.child[type='checkbox']");
        const allChecked = [...all].every(cb => cb.checked);
        document.getElementById("selectAllComments").checked = allChecked;
    }
});

function populateServiceDeliveryChannels_English(data) {
    if (document.getElementById("divServiceDeliveryChannels_English") != null) {
        document.getElementById("divServiceDeliveryChannels_English").innerHTML = data.html;
    }
}
function populateServiceDeliveryChannels(data) {
    if (document.getElementById("divServiceDeliveryChannels") != null) {
        document.getElementById("divServiceDeliveryChannels").innerHTML = data.html;
        setupSectionTrackingAfterLoad('divServiceDeliveryChannels');
    }
}
function populateServiceInternalRelations(data) {
    if (document.getElementById("divServiceInternalRelations") != null) {
        document.getElementById("divServiceInternalRelations").innerHTML = data.html;
        setupSectionTrackingAfterLoad('divServiceInternalRelations');
    }
}
function redirectAfterStepCommentSection(data) {
    if (window.markFormAsSaved) {
        window.markFormAsSaved();
        console.log('Form marked as saved before redirect');
    }

    // ✅ تعطيل نظام التحذير للتوجيه:
    if (window.UnsavedChangesWarning) {
        window.UnsavedChangesWarning.disable();
        console.log('Warning system disabled for redirect');
    }

    setTimeout(() => {
        window.location.href = `${window.location.origin}/MainView.html?o=ServiceCatalogueRequestsList&action=success`;
    }, 1000); // 2 seconds

}
function populateServiceCatalogueRequestStatusWizard(data) {
    document.getElementById(divServiceCataloguetStatusWizardId).innerHTML = data.html;
    }

function refresheServiceCatalogueIInternalRelations(data) {
    document.getElementById("btnRefreshServiceDetails_divServiceInternalRelations").click();
}

function refresheDocuments(data) {
    document.getElementById("btnRefreshServiceDetails_divServiceSupportingDocuments").click();
}
function sendServiceItemRequest(data) {

 

    if (!validateNoUnsavedSections()) {
       
        return null; // سيعرض رسالة تحدد الأقسام المتسخة
    }
    const formContent = new FormContent();

    formContent.FormEncoder = document.getElementById("hdnFormCode").value;

    var saveButton = document.getElementById(data.actionControlId);

    const componentContent = new ComponentContent();

    componentContent.componentUnqiueId = "divStepCommentSection";

    formContent.componentContents.push(captureComponentContent(componentContent));

    formContent.actionControlId = data.actionControlId;

    return formContent;

}                                      
function uploadSupportingDoc(control) {
    return new Promise((resolve, reject) => {

        var fileInput = document.getElementById("fileUpload");

        if (fileInput.files.length === 0) {
            showToast("Please select a file to upload", "error");
            return;
        }

        var formEncoder = document.getElementById("hdnFormCode").value;
        let formData = new FormData();
        formData.append("UploadedFile", fileInput.files[0]);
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
                const filePathInput = document.querySelector('#divServiceSupportingDocuments [data-input="supportingDocumentPathHidden"]');

                if (filePathInput) {
                    filePathInput.value = data.fileName;
                }
                authorizeAction(control);
                showToast("File uploaded successfully", "success");
                resolve(data); // ✅ resolved with file data
            })
            .catch(error => {
                showToast("Error uploading file: " + error, "error");
                reject(error); // ❌ failed
            });
    });
}

                          
function uploadFile(control) {
    return new Promise((resolve, reject) => {
        let fileInput = document.getElementById("uplAttachmentFile");
        if (!fileInput.files.length) {
            authorizeAction(control);
            return
        }

        let formData = new FormData();
        formData.append("uploadedFile", fileInput.files[0]);

        fetch(`${webAPIURL}ServiceCatalogueRequest/UploadDocument`, {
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
                const filePathInput = document.querySelector('#divStepCommentSection [data-input="filePathHidden"]');
                if (filePathInput) {
                    filePathInput.value = data.filePath;
                }
                authorizeAction(control);
                showToast("File uploaded successfully", "success");
                resolve(data); // ✅ resolved with file data
            })
            .catch(error => {
                showToast("Error uploading file: " + error, "error");
                reject(error); // ❌ failed
            });
    });
}

function saveServiceCatalogueItemDetails(data) {
    const formContent = new FormContent();

    formContent.FormEncoder = document.getElementById("hdnFormCode").value;

    var saveButton = document.getElementById(data.actionControlId);

    const componentContent = new ComponentContent();

    componentContent.componentUnqiueId = saveButton.attributes["data-component-content"].value;

    formContent.componentContents.push(captureComponentContent(componentContent));

    componentContent.componentUnqiueId = saveButton.attributes["data-component-uniqueid"].value;

    formContent.actionControlId = data.actionControlId;

    formContent.ObjectId = saveButton.attributes["data-value"].value;
    markSectionSaved(componentContent.componentUnqiueId);
    return formContent;
}

$(document).on("change", ".toggle-exclusion-service", function (e) {

    var toggleFor = $(this).attr("data-toggle-for");
    var checkValue = $(this).is(':checked');
    var componentUnqiueId = $(this).attr("data-component-uniqueid");
    var tableDeleteActions = $("#" + componentUnqiueId).find("button.delete-detail");
    var realAction = "btnServiceDetailsExcludedStatus_" + toggleFor;
    if (checkValue && tableDeleteActions.length > 0) {
        Swal.fire(
            {
                title: "سيتم حذف كامل محتويات الجدول .. اضغط موافق للمتابعة ",
                icon: "question",
                confirmButtonText: 'موافق',
                cancelButtonText: "إلغاء",
                showCancelButton: true,
            }).then((result) => {
                if (result.dismiss == 'cancel') {
                    $(this).prop("checked", false);
                    return;
                }
                if (result) {
                    document.getElementById(realAction).click();
                }
            });
    } else {
        document.getElementById(realAction).click();
    }

});

function pickServiceCatalogueRequest(data) {
    
    const formContent = new FormContent();
    var pickButton = document.getElementById(data.actionControlId);
    formContent.FormEncoder = document.getElementById("hdnFormCode").value;
    return formContent;
} 
function downlaodTrailFile(data) {
    
    const formContent = new FormContent();
    var filedownloadButton = document.getElementById(data.actionControlId);
    formContent.ObjectId = data.attributes["data-value"].value;
    formContent.FormEncoder = document.getElementById("hdnFormCode").value;

    fetch(`${webAPIURL}ServiceCatalogueRequest/DownloadTrailDocument`, {
        method: "POST",
        headers: {
            "Content-Type": "application/json"
        },
        body: JSON.stringify(formContent)
    })
        .then(response => {
            if (!response.ok) {
                throw new Error(`HTTP error! Status: ${response.status}`);
            }

            const disposition = response.headers.get("Content-Disposition");
            let fileName = "downloaded-file";

            if (disposition && disposition.includes("filename=")) {
                const match = disposition.match(/filename="?(.+)"?/);
                if (match.length > 1) {
                    fileName = decodeURIComponent(match[1]);
                }
            }

            return response.blob().then(blob => ({ blob, fileName }));
        })
        .then(({ blob, fileName }) => {
            const blobUrl = window.URL.createObjectURL(blob);
            const a = document.createElement("a");
            a.href = blobUrl;
            a.download = fileName;
            document.body.appendChild(a);
            a.click();
            document.body.removeChild(a);
            window.URL.revokeObjectURL(blobUrl);

            showToast("File downloaded successfully", "success");
        })
        .catch(error => {
            showToast("Error downloading file: " + error.message, "error");
            console.error("Download failed:", error);
        });
    

}

function openModal(stepid) {
    const modalElement = document.getElementById('commentModal_' + stepid);
    // Ensure the Bootstrap JavaScript is loaded and accessible
    if (modalElement && typeof bootstrap !== 'undefined' && bootstrap.Modal) {
        const modalObject = new bootstrap.Modal(modalElement);
        modalObject.show();
    } else {
        console.error("Error: Modal element not found or Bootstrap is not loaded correctly.");
    }
}

function toggleServiceDetailDataEntry(data) {

    var toggleAction = document.getElementById(data.actionControlId);
    var componentUnqiueId = toggleAction.attributes["data-component-uniqueid"].value;
    var lookupName = toggleAction.attributes["data-input"].value;
    var checkValue = document.getElementById("toggleServiceDetailsExcludedStatus_" + lookupName).checked;

    const formContent = new FormContent();

    formContent.FormEncoder = document.getElementById("hdnFormCode").value;


    const componentContent = new ComponentContent();

    componentContent.componentUnqiueId = componentUnqiueId;
    var controlContent = new ControlContent();
    controlContent.controlId = "toggleServiceDetailsExcludedStatus_" + lookupName;
    controlContent.propertyName = lookupName;
    controlContent.content = checkValue.toString();
    componentContent.controlContents.push(controlContent);

    formContent.componentContents.push(componentContent);
    formContent.actionControlId = data.actionControlId;

    return formContent;

}



function toggleServiceDetailDataEntrySuccess(data) {
    var t = "btnRefreshServiceDetails_" + data.objectId;
    document.getElementById(t).click();
    
}

function translateServiceCatalogueContent(data) {
    var action = document.getElementById(data.actionControlId);

    const translateInput = new ControlContent();
    translateInput.propertyName = action.attributes["data-input-id"].value;
    translateInput.controlId = action.attributes["data-input-id"].value;
    translateInput.content = document.getElementById(translateInput.controlId).value;


    const componentContent = new ComponentContent();
    componentContent.controlContents.push(translateInput);

    const formContent = new FormContent();
    formContent.FormEncoder = document.getElementById("hdnFormCode").value;
    formContent.componentContents.push(componentContent);
    formContent.actionControlId = data.actionControlId;

    return formContent;
}

function translateServiceCatalogueContentSuccess(data) {
    var action = document.getElementById(data.actionControlId);
    var translateOutputId = action.attributes["data-result-id"].value;
    document.getElementById(translateOutputId).value = data.businessObject.translateContent;
}

function refresheServiceCatalogueItemDetails(data) {
    var t = "btnRefreshServiceDetails_" + data.objectId;
    document.getElementById(t).click();
}


function populateServiceDetails(data) {
    if (document.getElementById(data.objectId) != null) {
        document.getElementById(data.objectId).innerHTML = data.html;
        setupSectionTrackingAfterLoad(data.objectId);
    }
}
function returnServiceItemRequest(data) {

}
function getComponentUnqiueId(data) {

    const formContent = new UIRenderContainer();

    formContent.FormEncoder = document.getElementById("hdnFormCode").value;

    formContent.objectId = data.actionControlId.substring(data.actionControlId.indexOf('_') + 1);

    formContent.actionControlId = data.actionControlId;

    return formContent;
}


function populateBusinessEntityDocuments(data) {
    if (document.getElementById("divServiceSupportingDocuments") != null) {
        document.getElementById("divServiceSupportingDocuments").innerHTML = data.html;
    }
}

function refreshBusinessEntityDocuments() {
    const formContent = new FormContent();
    formContent.FormEncoder = document.getElementById("hdnFormCode").value;
    return formContent;
}

function saveBusinessEntityDocument(data) {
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

function deleteBusinessEntityDocument(data) {
    const formContent = new FormContent();
    formContent.FormEncoder = document.getElementById("hdnFormCode").value;

    var deleteButton = document.getElementById(data.actionControlId);

    formContent.actionControlId = data.actionControlId;
    formContent.ObjectId = deleteButton.attributes["data-value"].value;
    formContent.SuccessCallbackFunction = "refreshBusinessEntityDocuments";

    return formContent;
}

function filterDocuments(data) {
    const formContent = new FormContent();
    formContent.FormEncoder = document.getElementById("hdnFormCode").value;

    const filterButton = document.getElementById(data.actionControlId);

    // Get the container <tr> id
    const rowId = filterButton.getAttribute("data-component-content");
    const tr = document.getElementById(rowId);

    if (!tr) {
        showToast("Row not found", "error");
        return formContent;
    }

    // Try to find the input *only* inside the selected <tr>
    const input = tr.querySelector('[data-input="SupportingDocumentID"]');

    if (!input) {
        showToast("Document input not found", "error");
        return formContent;
    }

    const value = input.value;

    formContent.searchCriterias.push({
        key: "SearchText",
        value: value
    });

    return formContent;
}

function uploadBusinessEntityDocument(data) {
    const formData = new FormData();

    var uploadButton = document.getElementById(data.actionControlId);
    var fileInput = document.getElementById("fileUpload_" + uploadButton.attributes["data-value"].value);

    if (fileInput.files.length === 0) {
        showToast("Please select a file to upload", "error");
        return;
    }

    formData.append("File", fileInput.files[0]);
    formData.append("FormEncoder", document.getElementById("hdnFormCode").value);
    formData.append("BusinessEntityDocumentId", uploadButton.attributes["data-value"].value);
    formData.append("SuccessCallbackFunction", "refreshBusinessEntityDocuments");
}

function downloadBusinessEntityDocument(documentId) {
    fetch(`${webAPIURL}BusinessEntityDocument/DownloadBusinessDocument?documentId=${documentId}`, {
        method: "GET"
    })
        .then(response => {
            if (!response.ok) {
                throw new Error(`HTTP error! Status: ${response.status}`);
            }

            const disposition = response.headers.get("Content-Disposition");
            let fileName = "downloaded-file";

            if (disposition && disposition.includes("filename=")) {
                const match = disposition.match(/filename="?(.+)"?/);
                if (match.length > 1) {
                    fileName = decodeURIComponent(match[1]);
                }
            }

            return response.blob().then(blob => ({ blob, fileName }));
        })
        .then(({ blob, fileName }) => {
            const blobUrl = window.URL.createObjectURL(blob);
            const a = document.createElement("a");
            a.href = blobUrl;
            a.download = fileName;
            document.body.appendChild(a);
            a.click();
            document.body.removeChild(a);
            window.URL.revokeObjectURL(blobUrl);

            showToast("File downloaded successfully", "success");
        })
        .catch(error => {
            showToast("Error downloading file: " + error.message, "error");
            console.error("Download failed:", error);
        });
}

function populateDocuments(data) {

    document.getElementById("documentAutocompleteDropdown").innerHTML = data.html;
    document.getElementById("documentAutocompleteDropdown").style.display = 'block';
    adjustDropdownWidth("documentAutocompleteDropdown", "businessTypeDocument");
}

function adjustDropdownWidth(autoCompleteControlId, inputControlId) {
    document.getElementById(autoCompleteControlId).style.width = document.getElementById(inputControlId).offsetWidth + "px";
    document.getElementById(autoCompleteControlId).style.left = document.getElementById(inputControlId).getBoundingClientRect().left + "px";
}

function hideDocumentDropdown() {
    document.getElementById("documentAutocompleteDropdown").style.display = 'none';
}

function setDocument(value) {
    document.getElementById("businessTypeDocument").value = document.getElementById("DocumentItemText_" + value).innerHTML;
    document.getElementById("businessTypeDocument").setAttribute("data-holder", value);
    hideDocumentDropdown();
    document.getElementById("businessTypeDocument").dispatchEvent(new Event('input', { bubbles: true }));

    // Show the save button when a document is selected
    var componentId = document.getElementById("businessTypeDocument").closest("tr").id;
    var saveButtonId = "btnSaveBusinessEntityDocuments_" + document.getElementById("businessTypeDocument").getAttribute("data-holder");
    showControl(saveButtonId);
}

function showFileUploadSection(documentId) {
    var uploadSection = document.getElementById("uploadSection_" + documentId);
    if (uploadSection.style.display === "none") {
        uploadSection.style.display = "block";
    } else {
        uploadSection.style.display = "none";
    }
}
function filterBusinessOwners(data) {
    const formContent = new FormContent();

    formContent.FormEncoder = document.getElementById("hdnFormCode").value;

    //formContent.additionalData = document.getElementById("businessRequirementSector").value;
    if ((document.getElementById("drpBusinessOwners").value.length >= 3) ) {
 
        formContent.searchCriterias.push(
            {
                key: "SearchText",
                value: document.getElementById("drpBusinessOwners").value
            }
        );
    return formContent;
    }
    return;
}


function setBusinessOwner(value) {
    document.getElementById("drpBusinessOwners").value = document.getElementById("SectionItemText_" + value).innerHTML;
    document.getElementById("drpBusinessOwners").setAttribute("data-holder", value);
    hideControl('businessOwnersAutocompleteDropdown');

}
function populateBusinessOwners(data) {
    document.getElementById("businessOwnersAutocompleteDropdown").innerHTML = data.html;
    document.getElementById("businessOwnersAutocompleteDropdown").style.display = 'block';
    adjustSectorDropdownWidth("businessOwnersAutocompleteDropdown", "drpBusinessOwners");
}

function adjustSectorDropdownWidth(autoCompleteControlId, inputControlId) {
    document.getElementById(autoCompleteControlId).style.width = document.getElementById(inputControlId).offsetWidth + "px"; // Set dropdown width to input field width
    document.getElementById(autoCompleteControlId).style.left = document.getElementById(inputControlId).getBoundingClientRect().left + "px"; // Align left position
}

// Helper function to show a control
function showControl(controlId) {
    if (document.getElementById(controlId)) {
        document.getElementById(controlId).style.display = 'block';
    }
}

// Helper function to hide a control
function hideControl(controlId) {
    if (document.getElementById(controlId)) {
        document.getElementById(controlId).style.display = 'none';
    }
}


$(document).on("click", "#ShowEnglish", function () {
    $(".arabicColumnDesc").addClass("d-none");
    $(".englishColumnDesc").removeClass("d-none");
});

$(document).on("click", "#ShowArabic", function () {
    $(".englishColumnDesc").addClass("d-none");
    $(".arabicColumnDesc").removeClass("d-none");
});

// Helper function to show toast messages
function showToast(message, type) {
    // Implement according to your UI framework
    console.log(`${type}: ${message}`);
    // Example implementation with Bootstrap toast
    if (typeof bootstrap !== 'undefined') {
        var toastEl = document.getElementById('toast');
        var toast = new bootstrap.Toast(toastEl);
        document.getElementById('toastBody').innerHTML = message;
        document.getElementById('toast').className = `toast bg-${type === 'error' ? 'danger' : 'success'}`;
        toast.show();
    }
}
document.querySelectorAll('.document-actions').forEach(function (element) {
    var hasDocument = element.getAttribute('data-has-document') === 'true';
    if (hasDocument) {
        element.querySelector('.download-btn').style.display = 'inline-block';
    }
});

/**
 * Section-Based Dirty Tracking System
 * Simple approach where each section tracks its own dirty state
 */
(function () {
    'use strict';

    // Configuration - REMOVE excludeSelectors for these divs
    const CONFIG = {
        warningClass: 'unsaved-warning-message',
        hiddenClass: 'd-none',
        warningMessageArabic: 'لديك تغييرات غير محفوظة؟',
        warningMessageEnglish: 'You have unsaved changes. Are you sure you want to leave?',

        // ✅ REMOVE the excludeSelectors for these divs, keep only truly excluded ones
        excludeSelectors: [
            // Keep only search/filter elements that should never be tracked
            '#searchSection input, #searchSection select, #searchSection textarea',
            'input[type="hidden"]',
            '#toggleServiceDetailsExcludedStatus_SERVICE_DELIVIRY_CHANNELS' 
        ].join(', '),

        // ✅ Define trackable sections
        trackableSections: [
            'divStepCommentSection',
            'divServiceRelations',
            'divStepCommentGrid',
            'divServiceInternalRelations',
            'divServicePartners',
            'divServiceBeneficiaries',
            'divServiceProcedures',
            'divServiceFees',
            'divServicePaymentMethods',
            'divServiceDeliveryChannels',
            'divServiceOutputs',
            'divServiceRequirements_Individuals',
            'divServiceRequirements_Companies',
            'divServiceTermsAndConditions',
            'divServiceSupportingDocuments',
            'divServiceDetails'
        ],

        formElementSelectors: [
            'input[type="text"]',
            'input[type="email"]',
            'input[type="number"]',
            'input[type="tel"]',
            'input[type="url"]',
            'input[type="password"]',
            'input[type="search"]',
            'input[type="date"]',
            'input[type="time"]',
            'input[type="datetime-local"]',
            'input[type="month"]',
            'input[type="week"]',
            'input[type="color"]',
            'input[type="range"]',
            'input[type="file"]',
            'input[type="checkbox"]',
            'input[type="radio"]',
            'textarea',
            'select'
        ].join(', ')
    };

    // Section states - each section tracks its own dirty state
    let sectionStates = {};
    let sectionInitialStates = {};
    let isSystemEnabled = true;
    let isSystemInitialized = false;

    /**
     * Initialize the section-based dirty tracking system
     */
    function initializeSectionTracking() {
        if (isSystemInitialized) return;

        console.log('Initializing section-based dirty tracking...');

        try {
            initializeSectionStates();
            attachBeforeUnloadListener();
            isSystemInitialized = true;
            console.log('Section-based dirty tracking initialized successfully');
        } catch (error) {
            console.error('Error initializing section tracking:', error);
        }
    }

    /**
     * Initialize states for all trackable sections
     */
    function initializeSectionStates() {
        CONFIG.trackableSections.forEach(sectionId => {
            sectionStates[sectionId] = {
                isDirty: false,
                warningElement: null
            };
            sectionInitialStates[sectionId] = {};
        });
    }

    /**
     * Setup tracking for all sections after content is loaded
     */
    function setupSectionTracking() {
        if (!isSystemEnabled || !isSystemInitialized) return;

        try {
            CONFIG.trackableSections.forEach(sectionId => {
                setupSingleSectionTracking(sectionId);
            });
            console.log('Section tracking setup completed');
        } catch (error) {
            console.error('Error setting up section tracking:', error);
        }
    }

    /**
     * Setup tracking for a single section
     */
    function setupSingleSectionTracking(sectionId) {
        const sectionElement = document.getElementById(sectionId);
        if (!sectionElement) {
            console.log(`Section ${sectionId} not found, skipping`);
            return;
        }

        // Capture initial state for this section
        captureSectionInitialState(sectionId);

        // Create warning element for this section
        createSectionWarningElement(sectionId);

        // Attach listeners for this section
        attachSectionListeners(sectionId);

        // Attach save button listener for this section
        attachSectionSaveListener(sectionId);

        console.log(`Section tracking setup for: ${sectionId}`);
    }

    /**
     * Capture initial state for a specific section
     */
    function captureSectionInitialState(sectionId) {
        const sectionElement = document.getElementById(sectionId);
        if (!sectionElement) return;

        const formElements = sectionElement.querySelectorAll(CONFIG.formElementSelectors);
        const excludedElements = document.querySelectorAll(CONFIG.excludeSelectors);
        const excludedArray = Array.from(excludedElements);

        // Filter out excluded elements
        const validElements = Array.from(formElements).filter(element => !excludedArray.includes(element));

        sectionInitialStates[sectionId] = {};

        validElements.forEach((element, index) => {
            const key = element.id || element.name || `element_${index}`;

            if (element.type === 'checkbox' || element.type === 'radio') {
                sectionInitialStates[sectionId][key] = element.checked;
            } else if (element.type === 'file') {
                sectionInitialStates[sectionId][key] = element.files.length;
            } else {
                sectionInitialStates[sectionId][key] = element.value;
            }
        });

        console.log(`Captured initial state for section: ${sectionId} (${validElements.length} elements)`);
    }

    /**
     * Create warning element for a specific section
     */
    function createSectionWarningElement(sectionId) {
        // Remove existing warning for this section
        const existingWarning = document.querySelector(`.${CONFIG.warningClass}[data-section="${sectionId}"]`);
        if (existingWarning) {
            existingWarning.remove();
        }

        // Create new warning element
        const warningElement = document.createElement('div');
        warningElement.className = `${CONFIG.warningClass} ${CONFIG.hiddenClass} alert alert-warning`;
        warningElement.setAttribute('data-section', sectionId);
        warningElement.style.cssText = `
            margin: 5px 0;
            padding: 8px 12px;
            background-color: #fff3cd;
            border: 1px solid #ffeaa7;
            color: #856404;
            font-size: 14px;
            border-radius: 4px;
        `;
        warningElement.textContent = `هذا القسم يحتوي على تغييرات غير محفوظة - This section has unsaved changes`;

        // Insert warning at the top of the section
        const sectionElement = document.getElementById(sectionId);
        if (sectionElement) {
            sectionElement.insertBefore(warningElement, sectionElement.firstChild);
            sectionStates[sectionId].warningElement = warningElement;
        }
    }

    /**
     * Attach change listeners for a specific section
     */
    function attachSectionListeners(sectionId) {
        const sectionElement = document.getElementById(sectionId);
        if (!sectionElement) return;

        const formElements = sectionElement.querySelectorAll(CONFIG.formElementSelectors);
        const excludedElements = document.querySelectorAll(CONFIG.excludeSelectors);
        const excludedArray = Array.from(excludedElements);

        // Filter out excluded elements
        const validElements = Array.from(formElements).filter(element => !excludedArray.includes(element));

        validElements.forEach(element => {
            // Remove existing listeners to avoid duplicates
            element.removeEventListener('input', () => handleSectionChange(sectionId));
            element.removeEventListener('change', () => handleSectionChange(sectionId));

            // Add new listeners
            if (element.type === 'file') {
                element.addEventListener('change', () => handleSectionChange(sectionId));
            } else if (element.tagName.toLowerCase() === 'select') {
                element.addEventListener('change', () => handleSectionChange(sectionId));
            } else if (element.type === 'checkbox' || element.type === 'radio') {
                element.addEventListener('change', () => handleSectionChange(sectionId));
            } else {
                // For text inputs, use input event with debouncing
                let timeout;
                element.addEventListener('input', function () {
                    clearTimeout(timeout);
                    timeout = setTimeout(() => handleSectionChange(sectionId), 300);
                });
            }
        });

        console.log(`Added listeners to ${validElements.length} elements in section: ${sectionId}`);
    }

    /**
     * Handle change in a specific section
     */
    function handleSectionChange(sectionId) {
        if (!isSystemEnabled) return;

     const isDirty = checkSectionDirty(sectionId);

        if (isDirty) {
            markSectionAsDirty(sectionId);
        } else {
            markSectionAsClean(sectionId);
        }

        // Update global page title based on any dirty sections
        updateGlobalPageTitle();
    }

    /**
     * Check if a specific section has unsaved changes
     */
    function checkSectionDirty(sectionId) {
        const sectionElement = document.getElementById(sectionId);
        if (!sectionElement) return false;

        const formElements = sectionElement.querySelectorAll(CONFIG.formElementSelectors);
        const excludedElements = document.querySelectorAll(CONFIG.excludeSelectors);
        const excludedArray = Array.from(excludedElements);

        // Filter out excluded elements
        const validElements = Array.from(formElements).filter(element => !excludedArray.includes(element));

        for (let i = 0; i < validElements.length; i++) {
            const element = validElements[i];
            const key = element.id || element.name || `element_${i}`;
            const initialValue = sectionInitialStates[sectionId][key];
            let currentValue;

            if (element.type === 'checkbox' || element.type === 'radio') {
                currentValue = element.checked;
            } else if (element.type === 'file') {
                currentValue = element.files.length;
            } else {
                currentValue = element.value;
            }

            if (currentValue !== initialValue) {
                return true;
            }
        }

        return false;
    }

    /**
     * Mark a section as dirty
     */
    function markSectionAsDirty(sectionId) {
        if (!sectionStates[sectionId]) return;

        sectionStates[sectionId].isDirty = true;

        // Show section warning
        if (sectionStates[sectionId].warningElement) {
            sectionStates[sectionId].warningElement.classList.remove(CONFIG.hiddenClass);
        }

        console.log(`Section marked as dirty: ${sectionId}`);
    }

    /**
     * Mark a section as clean
     */
    function markSectionAsClean(sectionId) {
        if (!sectionStates[sectionId]) return;

        sectionStates[sectionId].isDirty = false;

        // Hide section warning
        if (sectionStates[sectionId].warningElement) {
            sectionStates[sectionId].warningElement.classList.add(CONFIG.hiddenClass);
        }

        console.log(`Section marked as clean: ${sectionId}`);
    }

    /**
     * Update global page title based on dirty sections
     */
    function updateGlobalPageTitle() {
        const hasDirtySections = Object.values(sectionStates).some(state => state.isDirty);

        if (hasDirtySections && !document.title.includes('*')) {
            document.title = document.title + ' *';
        } else if (!hasDirtySections && document.title.includes('*')) {
            document.title = document.title.replace(' *', '');
        }
    }

    /**
     * Attach save button listener for a specific section
     */
    function attachSectionSaveListener(sectionId) {
        // Look for save buttons inside this section
        const sectionElement = document.getElementById(sectionId);
        if (!sectionElement) return;

        // Find save buttons with various patterns
        const saveButtons = sectionElement.querySelectorAll(`
            button[id*="Save"][id*="${sectionId}"],
            button[id*="save"][id*="${sectionId}"],
            button[data-section="${sectionId}"][data-action*="save"],
            button[data-component-uniqueid="${sectionId}"]
        `);

        saveButtons.forEach(button => {
            button.removeEventListener('click', () => handleSectionSave(sectionId));
            button.addEventListener('click', () => handleSectionSave(sectionId));
        });

        console.log(`Added save listeners to ${saveButtons.length} buttons in section: ${sectionId}`);
    }

    /**
     * Handle save action for a specific section
     */
    function handleSectionSave(sectionId) {
        console.log(`Save action detected for section: ${sectionId}`);

        // Mark this section as clean and update its initial state
        markSectionAsClean(sectionId);
        captureSectionInitialState(sectionId);

        // Update global page title
        updateGlobalPageTitle();

        console.log(`Section saved: ${sectionId}`);
    }

    /**
     * Check if any section has unsaved changes (for beforeunload)
     */
    function hasAnySectionUnsavedChanges() {
        return Object.values(sectionStates).some(state => state.isDirty);
    }

    /**
     * Get list of dirty sections
     */
    function getDirtySections() {
        return Object.keys(sectionStates).filter(sectionId => sectionStates[sectionId].isDirty);
    }

    /**
     * Attach beforeunload listener
     */
    function attachBeforeUnloadListener() {
        window.addEventListener('beforeunload', function (event) {
            if (hasAnySectionUnsavedChanges()) {
                const dirtySections = getDirtySections();
                const message = `لديك تغييرات غير محفوظة في الأقسام التالية: ${dirtySections.join(', ')}\nYou have unsaved changes in the following sections: ${dirtySections.join(', ')}`;
                event.returnValue = message;
                return message;
            }
        });

        console.log('beforeunload listener attached for section tracking');
    }

    /**
     * Public API for section-based tracking
     */
    window.SectionDirtyTracking = {
        setupSectionTracking: setupSectionTracking,
        setupSingleSectionTracking: setupSingleSectionTracking,
        markSectionAsClean: markSectionAsClean,
        markSectionAsDirty: markSectionAsDirty,
        checkSectionDirty: checkSectionDirty,
        hasAnySectionUnsavedChanges: hasAnySectionUnsavedChanges,
        getDirtySections: getDirtySections,
        getSectionState: (sectionId) => sectionStates[sectionId],
        getAllSectionStates: () => sectionStates
    };

    // Helper functions for easier integration
    window.markSectionAsSaved = markSectionAsClean;
    window.markSectionAsUnsaved = markSectionAsDirty;
    window.checkSectionDirty = checkSectionDirty;

    // Initialize the system when DOM is ready
    if (document.readyState === 'loading') {
        document.addEventListener('DOMContentLoaded', initializeSectionTracking);
    } else {
        initializeSectionTracking();
    }

})();

// ========================================
// INTEGRATION HELPERS
// ========================================

/**
 * Helper function to mark a section as saved after successful save
 * Call this from your save success callbacks
 */
function markSectionSaved(sectionId) {
    if (window.SectionDirtyTracking) {
        window.SectionDirtyTracking.markSectionAsClean(sectionId);
        console.log(`Section marked as saved: ${sectionId}`);
    }
}

/**
 * Helper function to setup tracking for a specific section after dynamic content load
 */
function setupSectionTrackingAfterLoad(sectionId) {
    setTimeout(() => {
        if (window.SectionDirtyTracking) {
            window.SectionDirtyTracking.setupSingleSectionTracking(sectionId);
        }
    }, 100);
}

/**
 * Validation function for sendServiceItemRequest - check if any section is dirty
 */
function validateNoUnsavedSections() {
    if (window.SectionDirtyTracking && window.SectionDirtyTracking.hasAnySectionUnsavedChanges()) {
        const dirtySections = window.SectionDirtyTracking.getDirtySections();
        const message = `لا يمكن إرسال الطلب لوجود تغييرات غير محفوظة في الأقسام التالية:\n${dirtySections.join('\n')}\n\nيرجى حفظ جميع الأقسام أولاً.`;

        alert(message);
        return false;
    }
    return true;
}

