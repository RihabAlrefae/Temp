using EmployeeCoPilot.API.UIBuilders;
using EmployeeCoPilot.BusinessLogic.AppointmentManagement;
using EmployeeCoPilot.BusinessLogic.BaseClasses;
using EmployeeCoPilot.BusinessLogic.Cache;
using EmployeeCoPilot.DataAccess.DTOs;
using EmployeeCoPilot.DataAccess.Models;
using EmployeeCoPilot.DataAccess.Models.Appointments;
using Microsoft.AspNetCore.Mvc;
using System.Text.Json;
using static EmployeeCoPilot.BusinessLogic.BaseClasses.CacheServiceHelper;

namespace EmployeeCoPilot.API.Controllers;

[ApiController]
[Route("[controller]/[action]")]
public class AppointmentController : BaseApiController
{
    public AppointmentController(ApplicationUIManager applicationUIManager,
        UIContent uIContent,
        CacheService cacheService) : base(applicationUIManager, uIContent, cacheService)
    {
    }


    [HttpPost(Name = "GetAppointmentsList")]
    public IActionResult GetAppointmentsList(UIRenderContainer uIRenderContainer)
    {
        using (var businessEntityLogic = new AppointmentBusinessLogic(_cacheService))
        {
            ApplicationFormComponent applicationFormComponent = FindFormComponentByUniqueCode(businessEntityLogic.Context, businessEntityLogic.BusinessValidationResults, "divAppointmentsList");

            BaseEntityList InspectionVisitRequests = new BaseEntityList();

            int totalRecordsCount = 0;

            InspectionVisitRequests.List = businessEntityLogic.GetAll(-1);


            PopulateList(InspectionVisitRequests,
                         _applicationUIManager.LoadHTML(applicationFormComponent.EditHTML!),
                         uIRenderContainer);

            return Ok(_uIContent);
        }
    }

    [HttpPost(Name = "GetAppointment")]
    public IActionResult GetAppointment(UIRenderContainer uIRenderContainer)
    {
        using (var businessEntityLogic = new AppointmentBusinessLogic(_cacheService))
        {
            ApplicationFormComponent applicationFormComponent = FindFormComponentByUniqueCode(businessEntityLogic.Context, businessEntityLogic.BusinessValidationResults, "divAppointmentsList");

            var appointment = businessEntityLogic.Get(1, CurrentUserAccount.UserAccountID);

            _uIContent.HTML = _applicationUIManager.PopulateHTMLData(_applicationUIManager.LoadHTML(applicationFormComponent.EditHTML), _applicationUIManager.GetDecodedFormCode(uIRenderContainer.FormEncoder), appointment);

            return Ok(_uIContent);
        }
    }

    

    [HttpPost(Name = "SaveAppointment")]
    public IActionResult SaveAppointment(FormContent formContent)
    {
        _applicationUIManager.ValidateDataFormat(formContent, _uIContent, 1);

        using (var businessEntityLogic = new AppointmentBusinessLogic(_cacheService))
        {
            string[] formEncoderFragments = _applicationUIManager.DecodeFormEncode(formContent.FormEncoder);
            ApplicationFormBusinessLogic applicationFormBusinessLogic = new ApplicationFormBusinessLogic(businessEntityLogic.Context, businessEntityLogic.BusinessValidationResults);
            var appForm = applicationFormBusinessLogic.GetByFormCode(formEncoderFragments[0], CurrentUserAccount.UserAccountID);

            if (_uIContent.ControlsValidations.Count != 0)
            {
                _uIContent.FormEncoder = formContent.FormEncoder;
                _uIContent.SuccessCallbackFunction = formContent.SuccessCallbackFunction;
                return Ok(_uIContent);
            }


            //Convert to Recap Model.
            BaseEntity baseEntity = businessEntityLogic.ConvertToModel(formContent,
                                                                       ObjectsContants.APPOINTMENT_EDIT,
                                                                       ObjectId.ToString(),
                                                                       -1);


            baseEntity.BusinessValidationResults = businessEntityLogic.Save(baseEntity, -1);


            _uIContent.FormEncoder = _applicationUIManager.GenerateFormEncoder(ObjectsContants.APPOINTMENT_EDIT, baseEntity.GetIdentity().ToString());//set the new form encoder
            _uIContent.ObjectId = _applicationUIManager.EncryptString(baseEntity.GetIdentity().ToString());
            _uIContent.BusinessValidations = TranslateBusinessValidations(baseEntity.BusinessValidationResults);
            _uIContent.CallbackURL = businessEntityLogic.BuildURL(appForm!.SaveSuccessURL, baseEntity, CurrentUserAccount.UserAccountID);
            
            return Ok(_uIContent);
        }

    }


    [HttpPost(Name = "GetAppointmentServiceAcceptedDays")]
    public IActionResult GetAppointmentServiceAcceptedDays(UIRenderContainer uIRenderContainer)
    {
        using(var businessEntityLogic  = new AppointmentBusinessLogic(_cacheService))
        {
            var serviceAcceptedDaysList = new BaseEntityList();
            int requestedServiceId = 0;
            if (uIRenderContainer.SearchCriterias != null && uIRenderContainer.SearchCriterias.Count > 0)
            {
                requestedServiceId = GetSearchCriteriaValue<int>(uIRenderContainer.SearchCriterias, AppointmentSearchCriteriasForDropDown.REQUESTED_SERVICE_ID);
            }

            var serviceConfiguration = businessEntityLogic.GetServiceAppointmentConfiguration(requestedServiceId);

            var acceptedDays = businessEntityLogic.GetAvailableDays(serviceConfiguration!);
            var servicePendingAppointments = businessEntityLogic.GetPendingServiceAppointments(requestedServiceId);
            HashSet<DateOnly> datesToExclude = new(servicePendingAppointments.Select(item => item.RequestedDate));
            foreach (var dateToExclude in datesToExclude)
            {
                var acceptedDayTimes = businessEntityLogic.GetAvailableDateTimeSlots(serviceConfiguration!, dateToExclude);
                var servicePendingAppointmentsOnDate = servicePendingAppointments.Where(a => a.RequestedDate == dateToExclude);
                HashSet<string> timesToExclude = new(servicePendingAppointmentsOnDate.Select(item => item.RequestedTime.ToString("hh:mm")));
                if (timesToExclude.Count != acceptedDayTimes.Count)
                {
                    datesToExclude.Remove(dateToExclude);
                }
            }
            acceptedDays = acceptedDays.Where(item => !datesToExclude.Contains(item.Date)).ToList();

            serviceAcceptedDaysList.List = acceptedDays.ToList<BaseEntity>();
            string autoCompleteHTML = _applicationUIManager.LoadHTML("\\Appointments\\ServiceAppointmentAvailableDaysList.html");

            // cannot user populateList function 
            _uIContent.HTML = _applicationUIManager.PopulateHTMLData(autoCompleteHTML, ObjectsContants.APPOINTMENT_EDIT, serviceAcceptedDaysList);
            return Ok(_uIContent);
        }

    }


    [HttpPost(Name = "GetAppointmentServiceAcceptedDayTimeSlots")]
    public IActionResult GetAppointmentServiceAcceptedDayTimeSlots(UIRenderContainer uIRenderContainer)
    {
        using (var businessEntityLogic = new AppointmentBusinessLogic(_cacheService))
        {
            var serviceAcceptedDayTimeSlotsList = new BaseEntityList();

            int requestedServiceId = 0;
            DateOnly requestedDate = DateOnly.FromDateTime(DateTime.Now);
            if (uIRenderContainer.SearchCriterias != null && uIRenderContainer.SearchCriterias.Count > 0)
            {
                requestedServiceId = GetSearchCriteriaValue<int>(uIRenderContainer.SearchCriterias, AppointmentSearchCriteriasForDropDown.REQUESTED_SERVICE_ID);
                requestedDate = GetSearchCriteriaValue<DateOnly>(uIRenderContainer.SearchCriterias, AppointmentSearchCriteriasForDropDown.REQUESTED_DATE);
            }

            var serviceConfiguration = businessEntityLogic.GetServiceAppointmentConfiguration(requestedServiceId);
            var acceptTimes = businessEntityLogic.GetAvailableDateTimeSlots(serviceConfiguration!, requestedDate);

            var servicePendingAppointments = businessEntityLogic.GetPendingServiceAppointmentsOnDate(requestedServiceId, requestedDate);
            HashSet<string> timesToExclude = new(servicePendingAppointments.Select(item => item.RequestedTime.ToString("hh:mm")));
            acceptTimes = acceptTimes.Where(item => !timesToExclude.Contains(item.Value)).ToList();

            serviceAcceptedDayTimeSlotsList.List = acceptTimes.ToList<BaseEntity>();
            string autoCompleteHTML = _applicationUIManager.LoadHTML("\\Appointments\\ServiceAppointmentAvailableDayTimeSlotsList.html");

            // cannot user populateList function 
            _uIContent.HTML = _applicationUIManager.PopulateHTMLData(autoCompleteHTML, ObjectsContants.APPOINTMENT_EDIT, serviceAcceptedDayTimeSlotsList);

            return Ok(_uIContent);
        }
    }

}
