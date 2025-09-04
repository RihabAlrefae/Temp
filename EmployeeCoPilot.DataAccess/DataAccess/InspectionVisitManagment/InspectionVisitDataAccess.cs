using EmployeeCoPilot.DataAccess.BaseClasses;
using EmployeeCoPilot.DataAccess.Data;
using EmployeeCoPilot.DataAccess.DTOs;
using EmployeeCoPilot.DataAccess.Helper;
using EmployeeCoPilot.DataAccess.Models;
using EmployeeCoPilot.DataAccess.Models.Inspection;
using Microsoft.Data.SqlClient;
using System.Data;

namespace EmployeeCoPilot.DataAccess.DataAccess.InspectionVisitManagment;

public class InspectionVisitDataAccess : BaseDataAccess
{
    public InspectionVisitDataAccess(AppDbContext context) : base(context)
    {
    }

    public override BaseEntity Get(int id, int operatingUserAccountId)
    {
        return Context.VW_INSPECTION_VISITS.FirstOrDefault(record => record.InspectionVisitID == id);
    }
    public BaseEntity GetForEdit(int id, int operatingUserAccountId)
    {
        return Context.InspectionVisits.FirstOrDefault(record => record.InspectionVisitID == id);
    }


    public List<VW_INSPECTION_VISIT> GetActiveSiteInspectionVisitsList(int inspectionSiteID, int inspectionTypeID, DateOnly scheduledDate)
    {
        var result = Context.VW_INSPECTION_VISITS
            .Where(v => v.CompletedDate == null & v.InspectionSiteID == inspectionSiteID && v.InspectionTypeID == inspectionTypeID && v.ScheduledDate == scheduledDate)
            .ToList();

        return result;
    }

    public List<VW_INSPECTION_VISIT> GetSiteInspectionVisitsList(int inspectionSiteID)
    {
        var result = Context.VW_INSPECTION_VISITS
            .Where(v => v.InspectionSiteID == inspectionSiteID)
            .ToList();

        return result;
    }



    public List<VW_INSPECTION_VISIT> GetActiveInspectorInspectionVisitsList(int inspectorUserAccountID, DateOnly scheduledDate)
    {
        var result = Context.VW_INSPECTION_VISITS
            .Where(v => v.CompletedDate == null && v.InspectorUserAccountID == inspectorUserAccountID && v.ScheduledDate == scheduledDate)
            .ToList();

        return result;
    }


    public List<BaseEntity> GetRequests(InspectionVisitRequestsAdvanceSearchCriteria searchCriteria, out int totalRecordsCount)
    {
        string? inspectionSiteTypeID = (searchCriteria.InspectionSiteTypeID is not null && searchCriteria.InspectionSiteTypeID.Count() != 0)
                                            ? string.Join(",", searchCriteria.InspectionSiteTypeID.ToArray())
                                            : null;

        var parameters = new List<SqlParameter>
        {
            new SqlParameter("@InspectionSiteTypeID ", inspectionSiteTypeID),
            new SqlParameter("@InspectionSiteID ", searchCriteria.InspectionSiteID),
            new SqlParameter("@InspectionTypeID", searchCriteria.InspectionTypeID),
            new SqlParameter("@InspectorUserAccountID", searchCriteria.InspectorUserAccountID),
            new SqlParameter("@ScheduledDateFrom", searchCriteria.ScheduledDateFrom),
            new SqlParameter("@ScheduledDateTo", searchCriteria.ScheduledDateTo),
            new SqlParameter("@PageIndex", searchCriteria.PageIndex),
            new SqlParameter("@PageSize", searchCriteria.PageSize),
        };
        // Format Requests Search Criteria Parameters
        var workflowInstanceSearchCriteria = DataAccessHelper.FormatWorkflowInstanceStoredProcedureParamerters(searchCriteria);
        parameters.AddRange(workflowInstanceSearchCriteria);


        Func<IDataRecord, InspectionVisitRequestsResult> mapper = (reader) =>
        {
            // Map Request Workflow Instances Result Result
            var result = reader.PopulateWorkflowInstanceRequestBase<InspectionVisitRequestsResult>();

            result.InspectionVisitID = reader.GetInt32(reader.GetOrdinal("InspectionVisitID"));
            result.ArabicInspectionSiteTypeName = reader.GetString(reader.GetOrdinal("ArabicInspectionSiteTypeName"));
            result.EnglishInspectionSiteTypeName = !reader.IsDBNull(reader.GetOrdinal("EnglishInspectionSiteTypeName")) ? reader.GetString(reader.GetOrdinal("EnglishInspectionSiteTypeName")) : null;
            result.ArabicInspectionSiteName = reader.GetString(reader.GetOrdinal("ArabicInspectionSiteName"));
            result.EnglishInspectionSiteName = !reader.IsDBNull(reader.GetOrdinal("EnglishInspectionSiteName")) ? reader.GetString(reader.GetOrdinal("EnglishInspectionSiteName")) : null;
            result.ArabicInspectionTypeName = reader.GetString(reader.GetOrdinal("ArabicInspectionTypeName"));
            result.EnglishInspectionTypeName = !reader.IsDBNull(reader.GetOrdinal("EnglishInspectionTypeName")) ? reader.GetString(reader.GetOrdinal("EnglishInspectionTypeName")) : null;
            result.ArabicInspectorName = reader.GetString(reader.GetOrdinal("ArabicInspectorName"));
            result.EnglishInspectorName = !reader.IsDBNull(reader.GetOrdinal("EnglishInspectorName")) ? reader.GetString(reader.GetOrdinal("EnglishInspectorName")) : null;
            result.ScheduledDate = DateOnly.FromDateTime(reader.GetDateTime(reader.GetOrdinal("ScheduledDate")));
            result.ScheduledTimeStart = TimeOnly.Parse(reader.GetValue(reader.GetOrdinal("ScheduledTimeStart")).ToString()!);
            result.ScheduledTimeEnd = TimeOnly.Parse(reader.GetValue(reader.GetOrdinal("ScheduledTimeEnd")).ToString()!);
            result.CompletedDate = !reader.IsDBNull(reader.GetOrdinal("CompletedDate")) ? reader.GetDateTime(reader.GetOrdinal("CompletedDate")) : (DateTime?)null;
            result.FinalResultPercentage = !reader.IsDBNull(reader.GetOrdinal("FinalResultPercentage")) ? reader.GetDecimal(reader.GetOrdinal("FinalResultPercentage")) : null;
            result.Notes = !reader.IsDBNull(reader.GetOrdinal("Notes")) ? reader.GetString(reader.GetOrdinal("Notes")) : null;
            return result;
        };


        var result = DataAccessHelper.ExecuteStoredProcedure(Context,
            $@"GetInspectionVisitRequests",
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
            var inspectionVisit = entity as InspectionVisit;
            inspectionVisit.CompletedDate = null;

            Context.InspectionVisits.Add(inspectionVisit);

            Context.SaveChanges();
        }
        else
        {
            InspectionVisit dbEntity = Get(((InspectionVisit)entity).InspectionVisitID, operatingUserAccountId) as InspectionVisit;//Get the record from DB

            if (dbEntity != null)
            {
                //Record is found
                CopyToDBRecord(dbEntity, entity);//Copy the new values to the DB record to be reflected in DB after committing
            }
        }

        return entity;
    }

    public BaseEntity GetPreviousCompletedVisit(int inspectionSiteID, int inspectionTypeID)
    {
        return Context.VW_INSPECTION_VISITS.Where(record => record.InspectionSiteID == inspectionSiteID && record.InspectionTypeID == inspectionTypeID && record.CompletedDate != null && record.FinalResultPercentage != null)
                .OrderByDescending(s => s.CompletedDate)
                .FirstOrDefault(); ;

    }

}
