
// ========================================
// UNSAVED CHANGES WARNING SYSTEM
// ========================================

/**
 * Unsaved Changes Warning System
 * Integrated with ServiceCardEdit functionality
 */
(function () {
    'use strict';

    // Configuration
    const CONFIG = {
        warningClass: 'unsaved-warning-message',
        hiddenClass: 'd-none',
        warningMessageArabic: 'لديك تغييرات غير محفوظة؟',
        warningMessageEnglish: 'You have unsaved changes. Are you sure you want to leave?',
        saveButtonSelectors: [
            'button[id*="Save"]',
            'button[id*="save"]',
            'button[id*="حفظ"]',
            'button[data-action="EDIT"]',
            '.btn-save',
            '.save-btn'
        ].join(', '),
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

    // State management
    let initialFormState = {};
    let isFormSaved = true;
    let warningElements = [];
    let isSystemEnabled = true;
    let isSystemInitialized = false;

    /**
     * Initialize the unsaved changes warning system
     */
    function initializeUnsavedChangesSystem() {
        if (isSystemInitialized) return;

        console.log('Initializing unsaved changes warning system for ServiceCardEdit...');

        try {
            createWarningElements();
            attachBeforeUnloadListener();
            isSystemInitialized = true;
            console.log('Unsaved changes warning system initialized successfully');
        } catch (error) {
            console.error('Error initializing unsaved changes warning system:', error);
        }
    }

    /**
     * Setup form tracking after dynamic content is loaded
     */
    function setupFormTracking() {
        if (!isSystemEnabled || !isSystemInitialized) return;

        try {
            captureInitialFormState();
            attachFormListeners();
            attachSaveListeners();
            console.log('Form tracking setup completed');
        } catch (error) {
            console.error('Error setting up form tracking:', error);
        }
    }

    /**
     * Create warning paragraph elements
     */
    function createWarningElements() {
        // Remove existing warning elements if any
        document.querySelectorAll(`.${CONFIG.warningClass}`).forEach(el => el.remove());

        // Create Arabic warning element
        const arabicWarning = document.createElement('p');
        arabicWarning.className = `${CONFIG.warningClass} ${CONFIG.hiddenClass} alert alert-warning`;
        arabicWarning.style.cssText = `
        display: none !important;
        visibility: hidden !important;
        position: absolute;
        top: -9999px;
        left: -9999px;
    `;
        arabicWarning.textContent = CONFIG.warningMessageArabic;
        arabicWarning.setAttribute('data-lang', 'ar');

        // Create English warning element
        const englishWarning = document.createElement('p');
        englishWarning.className = `${CONFIG.warningClass} ${CONFIG.hiddenClass} alert alert-warning`;
        englishWarning.style.cssText = arabicWarning.style.cssText;
        englishWarning.textContent = CONFIG.warningMessageEnglish;
        englishWarning.setAttribute('data-lang', 'en');

        // Add to document
        document.body.insertBefore(arabicWarning, document.body.firstChild);
        document.body.insertBefore(englishWarning, document.body.firstChild);

        warningElements = [arabicWarning, englishWarning];

        console.log('Warning elements created');
    }

    /**
     * Capture initial form state
     */
    function captureInitialFormState() {
        const formElements = document.querySelectorAll(CONFIG.formElementSelectors);
        initialFormState = {};

        formElements.forEach((element, index) => {
            const key = element.id || element.name || `element_${index}`;

            if (element.type === 'checkbox' || element.type === 'radio') {
                initialFormState[key] = element.checked;
            } else if (element.type === 'file') {
                initialFormState[key] = element.files.length;
            } else {
                initialFormState[key] = element.value;
            }
        });

        console.log(`Captured initial form state for ${formElements.length} elements`);
    }

    /**
     * Check if form has unsaved changes
     */
    function hasUnsavedChanges() {
        if (!isSystemEnabled) return false;

        const formElements = document.querySelectorAll(CONFIG.formElementSelectors);

        for (let i = 0; i < formElements.length; i++) {
            const element = formElements[i];
            const key = element.id || element.name || `element_${i}`;
            const initialValue = initialFormState[key];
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
     * Show warning indicators
     */
    function showWarningIndicators() {
        if (!isSystemEnabled) return;

        // Show warning paragraphs
        warningElements.forEach(element => {
            element.classList.remove(CONFIG.hiddenClass);
        });

        // Add asterisk to page title
        if (!document.title.includes('*')) {
            document.title = document.title + ' *';
        }

        isFormSaved = false;
        console.log('Warning indicators shown');
    }

    /**
     * Hide warning indicators
     */
    function hideWarningIndicators() {
        // Hide warning paragraphs
        warningElements.forEach(element => {
            element.classList.add(CONFIG.hiddenClass);
        });

        // Remove asterisk from page title
        document.title = document.title.replace(' *', '');

        isFormSaved = true;
        console.log('Warning indicators hidden');
    }

    /**
     * Attach form change listeners
     */
    function attachFormListeners() {
        const formElements = document.querySelectorAll(CONFIG.formElementSelectors);

        formElements.forEach(element => {
            // Remove existing listeners to avoid duplicates
            element.removeEventListener('input', handleFormChange);
            element.removeEventListener('change', handleFormChange);

            // Use different events for different element types
            if (element.type === 'file') {
                element.addEventListener('change', handleFormChange);
            } else if (element.tagName.toLowerCase() === 'select') {
                element.addEventListener('change', handleFormChange);
            } else if (element.type === 'checkbox' || element.type === 'radio') {
                element.addEventListener('change', handleFormChange);
            } else {
                // For text inputs, use input event with debouncing
                let timeout;
                element.addEventListener('input', function () {
                    clearTimeout(timeout);
                    timeout = setTimeout(handleFormChange, 300);
                });
            }
        });

        console.log(`Added change listeners to ${formElements.length} form elements`);
    }

    /**
     * Handle form changes
     */
    function handleFormChange() {
        if (!isSystemEnabled) return;

        if (hasUnsavedChanges()) {
            showWarningIndicators();
        } else {
            hideWarningIndicators();
        }
    }

    /**
     * Attach save button listeners
     */
    function attachSaveListeners() {
        const saveButtons = document.querySelectorAll(CONFIG.saveButtonSelectors);

        saveButtons.forEach(button => {
            // Remove existing listener to avoid duplicates
            button.removeEventListener('click', handleSaveAction);
            button.addEventListener('click', handleSaveAction);
        });

        console.log(`Added save listeners to ${saveButtons.length} buttons`);
    }

    /**
     * Handle save action
     */
    function handleSaveAction() {
        console.log('Save action detected');
        // Don't mark as saved immediately, wait for success callback
    }

    /**
     * Attach beforeunload listener using user's preferred method
     */
    function attachBeforeUnloadListener() {
        window.addEventListener('beforeunload', function (event) {
            var assessmentForm = isAssessmentFormSubmitted();

            if (!assessmentForm.isSubmitted) {
                event.returnValue = assessmentForm.message; // For older browsers
                return assessmentForm.message;
            }
        });

        console.log('beforeunload listener attached');
    }

    /**
     * User's preferred method to check if form is submitted
     */
    function isAssessmentFormSubmitted() {
        const visibleWarningParagraphs = document.querySelectorAll(`p.${CONFIG.warningClass}:not(.${CONFIG.hiddenClass})`);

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

    /**
     * Mark form as saved
     */
    function markFormAsSaved() {
        hideWarningIndicators();
        captureInitialFormState(); // Update baseline
        console.log('Form marked as saved');
    }

    /**
     * Mark form as unsaved
     */
    function markFormAsUnsaved() {
        if (isSystemEnabled) {
            showWarningIndicators();
            console.log('Form marked as unsaved');
        }
    }

    /**
     * Reset baseline state
     */
    function resetBaseline() {
        captureInitialFormState();
        hideWarningIndicators();
        console.log('Baseline reset');
    }

    /**
     * Enable the warning system
     */
    function enableSystem() {
        isSystemEnabled = true;
        console.log('Warning system enabled');
    }

    /**
     * Disable the warning system
     */
    function disableSystem() {
        isSystemEnabled = false;
        hideWarningIndicators();
        console.log('Warning system disabled');
    }

    // Global API
    window.UnsavedChangesWarning = {
        markAsSaved: markFormAsSaved,
        markAsUnsaved: markFormAsUnsaved,
        hasUnsavedChanges: hasUnsavedChanges,
        resetBaseline: resetBaseline,
        enable: enableSystem,
        disable: disableSystem,
        isAssessmentFormSubmitted: isAssessmentFormSubmitted,
        setupFormTracking: setupFormTracking
    };

    // Helper functions for easier integration
    window.markFormAsSaved = markFormAsSaved;
    window.markFormAsUnsaved = markFormAsUnsaved;
    window.isAssessmentFormSubmitted = isAssessmentFormSubmitted;

    // Initialize the system when DOM is ready
    if (document.readyState === 'loading') {
        document.addEventListener('DOMContentLoaded', initializeUnsavedChangesSystem);
    } else {
        initializeUnsavedChangesSystem();
    }

})();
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

        if (data.formComponentContainers[componentIndex].componentUniqueID == "divServiceDetails") {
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
        else if (data.formComponentContainers[componentIndex].componentUniqueID == "divServiceDeliveryChannels") {

            ajaxCallMessage.successCallBack = populateServiceDeliveryChannels;
            ajaxCallMessage.failureCallBack = populateServiceDeliveryChannels;
        }
        else if (data.formComponentContainers[componentIndex].componentUniqueID == "divServiceInternalRelations") {

            ajaxCallMessage.successCallBack = populateServiceInternalRelations;
            ajaxCallMessage.failureCallBack = populateServiceInternalRelations;
        }
        else {
            continue;
        }

        performAjaxCall(ajaxCallMessage);
        setTimeout(() => {
            if (window.UnsavedChangesWarning) {
                window.UnsavedChangesWarning.setupFormTracking();
            }
        }, 1000);
    }
}
function filterBusinessOwners(data) {
    const formContent = new FormContent();

    formContent.FormEncoder = document.getElementById("hdnFormCode").value;

    //formContent.additionalData = document.getElementById("businessRequirementSector").value;
    if ((document.getElementById("drpBusinessOwners").value.length >= 3)) {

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

function populateServiceBasicDetails(data) {
    document.getElementById("divServiceDetails").innerHTML = data.html;
    setTimeout(() => {
        if (window.UnsavedChangesWarning) {
            window.UnsavedChangesWarning.setupFormTracking();
        }
    }, 100);
}

function populateServiceRelationsDetails(data) {
    if (document.getElementById("divServiceRelations") != null) {
        document.getElementById("divServiceRelations").innerHTML = data.html;
    }
}
function populateServiceBeneficiaries(data) {
    if (document.getElementById("divServiceBeneficiaries") != null) {
        document.getElementById("divServiceBeneficiaries").innerHTML = data.html;
    }
}
function populateServicePartners(data) {
    if (document.getElementById("divServicePartners") != null) {
        document.getElementById("divServicePartners").innerHTML = data.html;
    }
}
function populateServiceFees(data) {
    if (document.getElementById("divServiceFees") != null) {
        document.getElementById("divServiceFees").innerHTML = data.html;
    }
}
function populateServicePaymentMethods(data) {
    if (document.getElementById("divServicePaymentMethods") != null) {
        document.getElementById("divServicePaymentMethods").innerHTML = data.html;
    }
}
function populateServiceOutputs(data) {
    if (document.getElementById("divServiceOutputs") != null) {
        document.getElementById("divServiceOutputs").innerHTML = data.html;
    }
}
function populateServiceRequirements_Individuals(data) {
    if (document.getElementById("divServiceRequirements_Individuals") != null) {
        document.getElementById("divServiceRequirements_Individuals").innerHTML = data.html;
    }
}
function populateServiceRequirements_Companies(data) {
    if (document.getElementById("divServiceRequirements_Companies") != null) {
        document.getElementById("divServiceRequirements_Companies").innerHTML = data.html;
    }
}
function populateServiceDeliveryChannels(data) {
    if (document.getElementById("divServiceDeliveryChannels") != null) {
        document.getElementById("divServiceDeliveryChannels").innerHTML = data.html;
    }
}
function populateServiceInternalRelations(data) {
    if (document.getElementById("divServiceInternalRelations") != null) {
        document.getElementById("divServiceInternalRelations").innerHTML = data.html;
    }
}
function populateServiceTermsAndConditions(data) {
    if (document.getElementById("divServiceTermsAndConditions") != null) {
        document.getElementById("divServiceTermsAndConditions").innerHTML = data.html;
    }
}
function saveServiceCatalogueItemBasicDetails(data) {
    const formContent = new FormContent();

    formContent.FormEncoder = document.getElementById("hdnFormCode").value;

    var saveButton = document.getElementById(data.actionControlId);

    const componentContent = new ComponentContent();

    componentContent.componentUnqiueId = "divServiceDetails";

    formContent.componentContents.push(captureComponentContent(componentContent));

    formContent.actionControlId = data.actionControlId;
    if (window.markFormAsSaved) {
        window.markFormAsSaved();
    }
    return formContent;
}

function getComponentUnqiueId(data) {

    const formContent = new UIRenderContainer();

    formContent.FormEncoder = document.getElementById("hdnFormCode").value;

    formContent.objectId = data.actionControlId.substring(data.actionControlId.indexOf('_') + 1);

    formContent.actionControlId = data.actionControlId;

    return formContent;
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

    return formContent;
}
function refresheServiceCatalogueItemDetails(data) {
    var t = "btnRefreshServiceDetails_" + data.objectId; 
    document.getElementById(t).click();
}
function refresheServiceCatalogueIInternalRelations(data) {
    document.getElementById("btnRefreshServiceInternalRelations").click();
}
function populateServiceDetails(data) {
    if (document.getElementById(data.objectId) != null) {
        document.getElementById(data.objectId).innerHTML = data.html;
    }
}
function setDocument(value) {
    document.getElementById("businessTypeDocument").value = document.getElementById("DocumentItemText_" + value).innerHTML;
    document.getElementById("businessTypeDocument").setAttribute("data-holder", value);
    hideControl('documentAutocompleteDropdown');

}
function populateDepartments(data) {
    document.getElementById("departmentAutocompleteDropdown").innerHTML = data.html;
    document.getElementById("departmentAutocompleteDropdown").style.display = 'block';
    adjustSectorDropdownWidth("departmentAutocompleteDropdown", "businessRequirementDepartment");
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