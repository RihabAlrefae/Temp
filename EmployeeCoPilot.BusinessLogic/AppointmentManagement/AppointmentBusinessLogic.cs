using EmployeeCoPilot.BusinessLogic.BaseClasses;
using EmployeeCoPilot.BusinessLogic.Cache;
using EmployeeCoPilot.BusinessLogic.WorkFlowManagement.Engine;
using EmployeeCoPilot.DataAccess.Data;
using EmployeeCoPilot.DataAccess.DataAccess.AppointmentManagement;
using EmployeeCoPilot.DataAccess.DTO;
using EmployeeCoPilot.DataAccess.DTOs;
using EmployeeCoPilot.DataAccess.Models;
using EmployeeCoPilot.DataAccess.Models.Appointments;
using System.Text.Json;
using static EmployeeCoPilot.BusinessLogic.BaseClasses.CacheServiceHelper;


namespace EmployeeCoPilot.BusinessLogic.AppointmentManagement;

public class AppointmentBusinessLogic : BaseBusinessLogic, IBusinessEntityFactory
{
    private CacheService _cacheService;

    public AppointmentBusinessLogic(AppDbContext context, List<BusinessValidationResult> businessValidationResults) : base(context, businessValidationResults)
    {
    }
    public AppointmentBusinessLogic(AppDbContext context, List<BusinessValidationResult> businessValidationResults, CacheService cacheService) : base(context, businessValidationResults)
    {
        _cacheService = cacheService;
    }

    public AppointmentBusinessLogic() : base()
    {

    }

    public AppointmentBusinessLogic(CacheService cacheService) : base()
    {
        _cacheService = cacheService;
    }

    public override BaseEntity? Get(int id, int operatingUserAccountId)
    {
        AppointmentDataAccess appointmentDataAccess = new AppointmentDataAccess(Context);
        return appointmentDataAccess.Get(id, operatingUserAccountId);
    }

    public BaseEntity? GetForEdit(int id, int operatingUserAccountId)
    {
        AppointmentDataAccess appointmentDataAccess = new AppointmentDataAccess(Context);
        return appointmentDataAccess.GetForEdit(id, operatingUserAccountId);
    }

    public BaseEntity? GetOnDateAndTimeNotCompleted(int requestedServiceID, DateOnly requestedDate, TimeOnly requestedTime)
    {
        AppointmentDataAccess appointmentDataAccess = new AppointmentDataAccess(Context);
        return appointmentDataAccess.GetOnDateAndTimeNotCompleted(requestedServiceID, requestedDate, requestedTime);
    }



    public override List<BaseEntity> GetAll(int operatingUserAccountId)
    {
        return new List<BaseEntity>
        {
            

        };
    }

    public List<Appointment> GetPendingServiceAppointments(int serviceId)
    {
        AppointmentDataAccess appointmentDataAccess = new AppointmentDataAccess(Context);
        return appointmentDataAccess.GetPendingServiceAppointments(serviceId);
    }

    public List<Appointment> GetPendingServiceAppointmentsOnDate(int serviceId, DateOnly date)
    {
        AppointmentDataAccess appointmentDataAccess = new AppointmentDataAccess(Context);
        return appointmentDataAccess.GetPendingServiceAppointmentsOnDate(serviceId, date);
    }



    public void AddAppointmentVisitOutCome(Appointment appointment,
        int visitOutComeId,
        string visitNotes,
        int operatingUserAccountId)
    {
        appointment.VisitNotes = visitNotes;
        appointment.VisitOutcomeID = visitOutComeId;
        ValidateAndPerformSave(appointment, operatingUserAccountId);
    }
    public void CompleteAppointment(Appointment appointment, int operatingUserAccountId)
    {
        appointment.CompletedDate = DateTime.Now;
        ValidateAndPerformSave(appointment, operatingUserAccountId);
    }

    public void CancelAppointment(Appointment appointment, string visitNotes, int operatingUserAccountId)
    {
        appointment.CompletedDate = DateTime.Now;
        appointment.VisitOutcomeID = null;
        appointment.VisitNotes = visitNotes;
        ValidateAndPerformSave(appointment, operatingUserAccountId);
    }




    public override BaseEntity GetForFormInitialize(FormInitContainer formInitContainer, int operatingUserAccountId)
    {
        if (formInitContainer.FormCode == ObjectsContants.APPOINTMENT_LIST)
        {
            BaseEntityList appointmentsList = new BaseEntityList();

            appointmentsList.List = new List<BaseEntity>();

            return appointmentsList;
        }
        else
        {
            int.TryParse(formInitContainer.ObjectID, out int parsedId);

            Appointment dbEntity = new Appointment(); //Get(parsedId, operatingUserAccountId) as Appointment;

            if (dbEntity == null)
            {
                return null;
            }
            else
            {
                return dbEntity;
            }
        }

    }

    public override BaseEntity ConvertToModel(FormContent formContent, string formCode, string objectId, int operatingUserAccountId)
    {
        Appointment appointment = null;

        if (!string.IsNullOrWhiteSpace(objectId) && int.Parse(objectId) != 0)
        {
            appointment = this.GetForEdit(int.Parse(objectId), operatingUserAccountId) as Appointment;
        }
        else
        {
            Dictionary<string, object> additionalData = new Dictionary<string, object>();

            appointment = InitializeNewEntity(operatingUserAccountId, additionalData) as Appointment;
        }

        if (!string.IsNullOrEmpty(objectId) && int.Parse(objectId) != 0)
        {
            appointment.AppointmentID = int.Parse(objectId);
        }



        UIBusinessEntitiesFactoryEngine uIBusinessEntitiesFactoryEngine = new UIBusinessEntitiesFactoryEngine();

        UIBusinessLogicBaseClass uiBusinessLogicBaseClass = uIBusinessEntitiesFactoryEngine.GetUIBusinessEntityFactory(formCode, Context, BusinessValidationResults);

        uiBusinessLogicBaseClass.ConvertToModel(appointment, formContent, formCode, objectId, operatingUserAccountId);

        return appointment;
    }

    public override BaseEntity InitializeNewEntity(int operatingUserAccountId, Dictionary<string, object> additionalData)
    {
        return new Appointment();
    }

    
    public BaseEntity CreateBusinessEntity()
    {
        return new Appointment();
    }

    public override List<BusinessValidationResult> ValidateBeforeSave(BaseEntity entity, int operatingUserAccountId)
    {
        List<BusinessValidationResult> businessValidationResults = new List<BusinessValidationResult>();

        var appointment = (Appointment)entity;
        if(appointment.IsNew)
        {
            var existingAppointment = GetOnDateAndTimeNotCompleted(appointment.RequestedServiceID, appointment.RequestedDate, appointment.RequestedTime);
            if (existingAppointment != null)
            {
                businessValidationResults.Add(new BusinessValidationResult()
                {
                    ValidationType = ValidationResultType.Error,
                    ValidationCode = "ERROR_APPOINTMENT_CONFLICT_TIMING_WITH_EXISTING_ONE",
                    LocalizedNeeded = true,
                    ValidationText = "يوجود موعد محجوز بنفس اليوم والتاريخ للخدمة المطلوبة .. يرجى اختيار توقيت آخر",
                });
            }
        }
        
        return businessValidationResults;
    }

    protected override BaseEntity PerformSave(BaseEntity entity, int operatingUserAccountId)
    {
        bool _isnew = entity.IsNew;

        AppointmentDataAccess appointmentDataAccess = new AppointmentDataAccess(Context);

        var createdEntity = appointmentDataAccess.Save(entity, operatingUserAccountId) as Appointment;

        if (_isnew)
        {
           StartWorkflow(createdEntity, operatingUserAccountId);
        }
        return createdEntity;
    }

    private int StartWorkflow(Appointment createdEntity, int operatingUserAccountId)
    {
        WorkflowEngine workflowEngine = new WorkflowEngine(Context, BusinessValidationResults, _cacheService);

        string workflowDefinitionCode = WorkflowDefinitionCode.SERVICE_APPOINTMENT_RESERVATION;
        var serviceConfiguration = GetServiceAppointmentConfiguration(createdEntity.RequestedServiceID);

        StartWorkflowContainer startWorkflowContainer = new StartWorkflowContainer
        {
            DefinitionCode = workflowDefinitionCode,
            BusinessEntityId = createdEntity.GetIdentity(),
            StepOwnerUserAccountID = serviceConfiguration.RequestReceiverUserAccountID,
        };
        return workflowEngine.StartWorkflowByCode(startWorkflowContainer, serviceConfiguration.RequestReceiverUserAccountID);
    }

    

    public AppointmentRequestedServiceConfiguration GetServiceAppointmentConfiguration(int serviceId)
    {
        var businessEntityLogic = new LookupManager(_cacheService);
        var serviceAcceptedTimingConfigurationString = businessEntityLogic.GetBusinessConfiguration(BusinesTypeCodes.SERVICE_APPOINTMENT);
        var serviceAcceptedTimingConfiguration = JsonSerializer.Deserialize<List<AppointmentRequestedServiceConfiguration>>(serviceAcceptedTimingConfigurationString);
        var serviceConfiguration = serviceAcceptedTimingConfiguration!.SingleOrDefault(s => s.ServiceID == serviceId);
        return serviceConfiguration;
    }

    

    public string? GetUserType(int userId, out int? serviceId)
    {
        var businessEntityLogic = new LookupManager(_cacheService);
        var serviceAcceptedTimingConfigurationString = businessEntityLogic.GetBusinessConfiguration(BusinesTypeCodes.SERVICE_APPOINTMENT);
        var serviceAcceptedTimingConfiguration = JsonSerializer.Deserialize<List<AppointmentRequestedServiceConfiguration>>(serviceAcceptedTimingConfigurationString);
        var userConfiguration = serviceAcceptedTimingConfiguration!.SingleOrDefault(s => s.RequestReceiverUserAccountID == userId);

        // check if he is main receiver
        if(userConfiguration != null)
        {
            serviceId = userConfiguration.ServiceID;
            return AppointmentUserType.MAIN_SERVICE_REQUEST_RECEIVER;

        }

        // check if he can delegate service to him
        foreach(var service in serviceAcceptedTimingConfiguration!)
        {
            if( service.RequestDelegationToUserAccountIDs != null &&
                service.RequestDelegationToUserAccountIDs.Contains(userId))
            {
                serviceId = service.ServiceID;
                return AppointmentUserType.SERVICE_REQUEST_DELEGATER;
            }
        }


        serviceId = null;
        return null;
    }

    public List<AvailableDayDto> GetAvailableDays(AppointmentRequestedServiceConfiguration config)
    {
        List<AvailableDayDto> availableDays = new List<AvailableDayDto>();
        HashSet<DateOnly> uniqueDates = new HashSet<DateOnly>(); // To avoid duplicate dates

        DateOnly startDate = DateOnly.FromDateTime(DateTime.Today);
        DateOnly endDate = startDate.AddDays(config.WeeksToDisplay * 7);

        for (DateOnly currentDate = startDate; currentDate < endDate; currentDate = currentDate.AddDays(1))
        {
            string currentDayName = currentDate.DayOfWeek.ToString();

            // Check if there's any accepted timing for this day of the week
            if (config.AcceptedTiming.Any(at => at.Day.Equals(currentDayName, StringComparison.OrdinalIgnoreCase)))
            {
                // Add only the date part to ensure uniqueness for the day selection
                if (uniqueDates.Add(currentDate))
                {
                    availableDays.Add(new AvailableDayDto
                    {
                        DayOfWeekName = currentDayName,
                        Date = currentDate,
                        Text = $"{currentDayName}, {currentDate.ToString(@"dd/MM/yyyy")}"
                    });
                }
            }
        }

        // Sort the days chronologically
        return availableDays.OrderBy(d => d.Date).ToList();
    }

    public List<AvailableSlotDto> GetAvailableDateTimeSlots(AppointmentRequestedServiceConfiguration config, DateOnly selectedDate)
    {
        List<AvailableSlotDto> slots = new List<AvailableSlotDto>();

        // Convert VisitPeriod and VisitsTimeSpan from hours (double) to TimeSpan
        TimeSpan visitDuration = TimeSpan.FromHours(config.VisitPeriod);
        TimeSpan breakDuration = TimeSpan.FromHours(config.VisitsTimeSpan);

        string selectedDayName = selectedDate.DayOfWeek.ToString();

        // Find all accepted timing configurations for the selected day
        foreach (var acceptedTiming in config.AcceptedTiming.Where(at => at.Day.Equals(selectedDayName, StringComparison.OrdinalIgnoreCase)))
        {
            // Get the start and end times for the current accepted timing block
            TimeSpan blockStartTime = acceptedTiming.StartTime.ToTimeSpan();
            TimeSpan blockEndTime = acceptedTiming.EndTime.ToTimeSpan();

            // Start generating slots from the block's start time
            TimeSpan currentSlotStartTime = blockStartTime;

            // Loop to create slots within the accepted time block
            while (currentSlotStartTime + visitDuration <= blockEndTime)
            {
                // Calculate the end time for the current slot
                TimeSpan currentSlotEndTime = currentSlotStartTime + visitDuration;

                // Add the new slot to our list
                slots.Add(new AvailableSlotDto
                {
                    TimeFrom = currentSlotStartTime,
                    TimeTo = currentSlotEndTime,
                    Value = currentSlotStartTime.ToString(@"hh\:mm"),
                    Text = $"From: {currentSlotStartTime.ToString(@"hh\:mm")}, To: {currentSlotEndTime.ToString(@"hh\:mm")}"
                });

                // Move to the start time of the next potential slot, including the break
                currentSlotStartTime = currentSlotEndTime + breakDuration;
            }
        }

        return slots.OrderBy(s => s.TimeFrom).ToList(); // Sort slots by start time
    }


}
