using EmployeeCoPilot.DataAccess.BaseClasses;
using EmployeeCoPilot.DataAccess.Data;
using EmployeeCoPilot.DataAccess.DTOs;
using EmployeeCoPilot.DataAccess.Helper;
using EmployeeCoPilot.DataAccess.Models;
using EmployeeCoPilot.DataAccess.Models.Appointments;
using Microsoft.Data.SqlClient;
using System.Data;


namespace EmployeeCoPilot.DataAccess.DataAccess.AppointmentManagement;

public class AppointmentDataAccess : BaseDataAccess
{
    public AppointmentDataAccess(AppDbContext context) : base(context) { }

    public override BaseEntity? Get(int id, int operatingUserAccountId)
    {
        return Context.VW_APPOINTMENTS.FirstOrDefault(x => x.AppointmentID == id);
    }
    public BaseEntity? GetForEdit(int id, int operatingUserAccountId)
    {
        return Context.Appointments.FirstOrDefault(x => x.AppointmentID == id);
    }

    public BaseEntity? GetOnDateAndTimeNotCompleted(int requestedServiceId, DateOnly requestedDate, TimeOnly requestedTime)
    {
        return Context.Appointments.FirstOrDefault(x => x.RequestedServiceID == requestedServiceId &&
                                                        x.RequestedDate == requestedDate &&
                                                        x.RequestedTime == requestedTime &&
                                                        x.CompletedDate == null);
    }


    public override List<BaseEntity> GetAll(int operatingUserAccountId)
    {
        return Context.Appointments.Select(x => (BaseEntity)x).ToList();
    }

    public List<Appointment> GetPendingServiceAppointments(int serviceId) 
    {
        return Context.Appointments.Where(a => a.RequestedServiceID == serviceId &&
                                               a.CompletedDate == null).ToList();
    }

    public List<Appointment> GetPendingServiceAppointmentsOnDate(int serviceId, DateOnly date) 
    {
        return Context.Appointments.Where(a => a.RequestedServiceID == serviceId &&
                                               a.RequestedDate == date &&
                                               a.CompletedDate == null).ToList();
    }

    public List<BaseEntity> GetRequests(AppointmentsAdvanceSearchCriteria searchCriteria, out int totalRecordsCount)
    {
        var parameters = new List<SqlParameter>
        {
            new SqlParameter("@RequestedServiceID ", searchCriteria.RequestedServiceID),
            new SqlParameter("@CustomerTypeID ", searchCriteria.CustomerTypeID),
            new SqlParameter("@CustomerName ", searchCriteria.CustomerName),
            new SqlParameter("@CustomerEmail", searchCriteria.CustomerEmail),
            new SqlParameter("@RequestedDateFrom", searchCriteria.RequestedDateFrom),
            new SqlParameter("@RequestedDateTo", searchCriteria.RequestedDateTo),
            new SqlParameter("@VisitCategoryID", searchCriteria.VisitCategoryID),
            new SqlParameter("@VisitReason", searchCriteria.VisitReason),
            new SqlParameter("@VisitOutcomeID", searchCriteria.VisitOutcomeID),
            new SqlParameter("@VisitNotes", searchCriteria.VisitNotes),
            new SqlParameter("@CompletedDateFrom", searchCriteria.CompletedDateFrom),
            new SqlParameter("@CompletedDateTo", searchCriteria.CompletedDateTo),
            new SqlParameter("@PageIndex", searchCriteria.PageIndex),
            new SqlParameter("@PageSize", searchCriteria.PageSize),
        };
        // Format Requests Search Criteria Parameters
        var workflowInstanceSearchCriteria = DataAccessHelper.FormatWorkflowInstanceStoredProcedureParamerters(searchCriteria);
        parameters.AddRange(workflowInstanceSearchCriteria);


        Func<IDataRecord, AppointmentRequestsResult> mapper = (reader) =>
        {
            // Map Request Workflow Instances Result Result
            var result = reader.PopulateWorkflowInstanceRequestBase<AppointmentRequestsResult>();

            result.AppointmentID = reader.GetInt32(reader.GetOrdinal("AppointmentID"));
            result.ArabicRequestedServiceName = reader.GetString(reader.GetOrdinal("ArabicRequestedServiceName"));
            result.EnglishRequestedService = !reader.IsDBNull(reader.GetOrdinal("EnglishRequestedService")) ? reader.GetString(reader.GetOrdinal("EnglishRequestedService")) : null;
            result.RequestedServiceID = reader.GetInt32(reader.GetOrdinal("RequestedServiceID"));
            result.ArabicCustomerType = reader.GetString(reader.GetOrdinal("ArabicCustomerType"));
            result.EnglishCustomerType = !reader.IsDBNull(reader.GetOrdinal("EnglishCustomerType")) ? reader.GetString(reader.GetOrdinal("EnglishCustomerType")) : null;
            result.CustomerTypeID = reader.GetInt32(reader.GetOrdinal("CustomerTypeID"));
            result.CustomerName = reader.GetString(reader.GetOrdinal("CustomerName"));
            result.CustomerEmail = reader.GetString(reader.GetOrdinal("CustomerEmail"));
            result.RequestedDate = DateOnly.FromDateTime(reader.GetDateTime(reader.GetOrdinal("RequestedDate")));
            result.RequestedTime = TimeOnly.Parse(reader.GetValue(reader.GetOrdinal("RequestedTime")).ToString()!);
            result.ArabicVisitCategory = reader.GetString(reader.GetOrdinal("ArabicVisitCategory"));
            result.EnglishVisitCategory = !reader.IsDBNull(reader.GetOrdinal("EnglishVisitCategory")) ? reader.GetString(reader.GetOrdinal("EnglishVisitCategory")) : null;
            result.VisitCategoryID = reader.GetInt32(reader.GetOrdinal("VisitCategoryID"));
            result.VisitReason = reader.GetString(reader.GetOrdinal("VisitReason"));
            result.ArabicVisitOutcome = !reader.IsDBNull(reader.GetOrdinal("ArabicVisitOutcome")) ? reader.GetString(reader.GetOrdinal("ArabicVisitOutcome")) : null;
            result.EnglishVisitOutcome = !reader.IsDBNull(reader.GetOrdinal("EnglishVisitOutcome")) ? reader.GetString(reader.GetOrdinal("EnglishVisitOutcome")) : null;
            result.VisitOutcomeID = !reader.IsDBNull(reader.GetOrdinal("VisitOutcomeID")) ? reader.GetInt32(reader.GetOrdinal("VisitOutcomeID")) : null;
            result.VisitNotes = !reader.IsDBNull(reader.GetOrdinal("VisitNotes")) ? reader.GetString(reader.GetOrdinal("VisitNotes")) : null;
            result.CompletedDate = !reader.IsDBNull(reader.GetOrdinal("CompletedDate")) ? reader.GetDateTime(reader.GetOrdinal("CompletedDate")) : null;
            return result;
        };


        var result = DataAccessHelper.ExecuteStoredProcedure(Context,
            $@"GetAppointmentRequests",
            parameters,
            mapper,
            out totalRecordsCount);

        return result.ToList<BaseEntity>();
    }




    protected override BaseEntity SaveForReal(BaseEntity entity, int operatingUserAccountId)
    {
        if (entity.IsNew)
        {
            //New Record
            var appointment = entity as Appointment;

            Context.Appointments.Add(appointment);

            Context.SaveChanges();
        }
        else
        {
            Appointment dbEntity = Get(((Appointment)entity).AppointmentID, operatingUserAccountId) as Appointment;//Get the record from DB

            if (dbEntity != null)
            {
                //Record is found
                CopyToDBRecord(dbEntity, entity);//Copy the new values to the DB record to be reflected in DB after committing
            }
        }

        return entity;
    }

}

