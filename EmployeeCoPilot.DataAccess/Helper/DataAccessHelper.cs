using EmployeeCoPilot.DataAccess.Data;
using EmployeeCoPilot.DataAccess.DTO;
using Microsoft.Data.SqlClient;
using Microsoft.EntityFrameworkCore;
using System.Data;

namespace EmployeeCoPilot.DataAccess.Helper;

internal static class DataAccessHelper
{
    public static List<T> ExecuteStoredProcedure<T>(AppDbContext appContext,
        string spName,
        List<SqlParameter> parameters,
        Func<IDataRecord, T> mapFunction, // Generic mapping function
        out int totalRecords) where T : class
    {
        totalRecords = 0; // Initialize the out parameter

        var connection = appContext.Database.GetDbConnection();
        var resultList = new List<T>();

        try
        {
            using (var command = connection.CreateCommand())
            {
                command.CommandText = spName;
                command.CommandType = CommandType.StoredProcedure;

                // Add parameters
                if (parameters != null)
                {
                    command.Parameters.AddRange(parameters.ToArray());
                }

                // Open the connection if it's not already open
                if (connection.State != ConnectionState.Open)
                {
                    connection.Open();
                }

                using (var reader = command.ExecuteReader())
                {
                    while (reader.Read())
                    {
                        // Read TotalRecordsCount from the first row only
                        // It will be the same for all rows returned by the paged query
                        if (totalRecords == 0) // Only set it once
                        {
                            try
                            {
                                // Get the ordinal once for efficiency if many rows, or just use GetOrdinal repeatedly
                                // You might cache this index if performance is critical for very large pages
                                totalRecords = reader.GetInt32(reader.GetOrdinal("TotalRecordsCount"));
                            }
                            catch (IndexOutOfRangeException)
                            {
                                // This means "TotalRecordsCount" column was not found.
                                // Log an error or handle as appropriate.
                                Console.WriteLine("Warning: 'TotalRecordsCount' column not found in SP result.");
                                // totalRecords remains 0, or you can throw if it's mandatory
                            }
                        }

                        // Use the provided mapFunction to create the object of type T
                        resultList.Add(mapFunction(reader));
                    }
                }
            }
        }
        catch (Exception ex)
        {
            throw; // Re-throw the exception after logging
        }

        return resultList;
    }

    public static List<SqlParameter> FormatWorkflowInstanceStoredProcedureParamerters(WorkflowsInstanceListSearchCriteria searchCriteria)
    {
        string? workflowDefinitionCodes = (searchCriteria.WorkflowDefinitionCodes is not null) ? string.Join(",", searchCriteria.WorkflowDefinitionCodes) : null;
        string? stepCodes = (searchCriteria.StepCodes is not null) ? string.Join(",", searchCriteria.StepCodes) : null;

        var parameters = new List<SqlParameter>
            {
                new SqlParameter("@RequestScope ", searchCriteria.RequestScope),
                new SqlParameter("@RequestStatus", searchCriteria.RequestStatus),
                new SqlParameter("@BusinessTypeCode", searchCriteria.BusinessTypeCode),
                new SqlParameter("@WorkflowDefinitionCodes", workflowDefinitionCodes),
                new SqlParameter("@StepCodes", stepCodes),
                new SqlParameter("@InstanceId", searchCriteria.InstanceId),
                new SqlParameter("@InstanceCreateFromDate", searchCriteria.InstanceCreateFromDate),
                new SqlParameter("@InstanceCreateToDate", searchCriteria.InstanceCreateToDate),
                new SqlParameter("@SentFromAccountID", searchCriteria.SentFromAccountID),
                new SqlParameter("@SendFromDate", searchCriteria.SendFromDate),
                new SqlParameter("@SendToDate", searchCriteria.SendToDate),
                new SqlParameter("@OwnerUserAccountID", searchCriteria.OwnerUserAccountID),
                new SqlParameter("@CurrentLoggedInUserID", searchCriteria.CurrentLoggedInUserID),
                new SqlParameter("@SearchText", searchCriteria.SearchText),

            };

        return parameters;
    }


    public static T PopulateWorkflowInstanceRequestBase<T>(this IDataRecord reader) where T : WorkflowRequestsResult, new()
    {
        // Create a new instance of T (which must inherit from WorkflowInstanceRequest)
        T instance = new T()
        {
            WorkflowInstanceID = reader.GetInt32(reader.GetOrdinal("WorkflowInstanceID")),
            WorkflowInstanceCompletedData = !reader.IsDBNull(reader.GetOrdinal("WorkflowInstanceCompletedData")) ? reader.GetDateTime(reader.GetOrdinal("WorkflowInstanceCompletedData")) : (DateTime?)null,
            BusinessEntityID = reader.GetInt32(reader.GetOrdinal("BusinessEntityID")),
            BusinessTypeCode = reader.GetString(reader.GetOrdinal("BusinessTypeCode")),
            BusinessTypeNameArabic = reader.GetString(reader.GetOrdinal("BusinessTypeNameArabic")),
            BusinessTypeNameEnglish = reader.GetString(reader.GetOrdinal("BusinessTypeNameEnglish")),
            WorkflowDefinitionCode = reader.GetString(reader.GetOrdinal("WorkflowDefinitionCode")),
            WorkflowDefinitionNameArabic = reader.GetString(reader.GetOrdinal("WorkflowDefinitionNameArabic")),
            WorkflowDefinitionNameEnglish = reader.GetString(reader.GetOrdinal("WorkflowDefinitionNameEnglish")),
            WorkflowStepCode = reader.GetString(reader.GetOrdinal("WorkflowStepCode")),
            WorkflowStepNameArabic = reader.GetString(reader.GetOrdinal("WorkflowStepNameArabic")),
            WorkflowStepNameEnglish = reader.GetString(reader.GetOrdinal("WorkflowStepNameEnglish")),
            WorkflowInstanceStepID = reader.GetInt32(reader.GetOrdinal("WorkflowInstanceStepID")),
            WorkflowStepStartedDate = !reader.IsDBNull(reader.GetOrdinal("WorkflowStepStartedDate")) ? reader.GetDateTime(reader.GetOrdinal("WorkflowStepStartedDate")) : (DateTime?)null,
            WorkflowStepCompletedDate = !reader.IsDBNull(reader.GetOrdinal("WorkflowStepCompletedDate")) ? reader.GetDateTime(reader.GetOrdinal("WorkflowStepCompletedDate")) : (DateTime?)null,
            WorkflowStepCreatedDate = reader.GetDateTime(reader.GetOrdinal("WorkflowStepCreatedDate")),
            WorkflowStepStatusID = reader.GetInt32(reader.GetOrdinal("WorkflowStepStatusID")),
            WorkflowStepStatusCode = reader.GetString(reader.GetOrdinal("WorkflowStepStatusCode")),
            WorkflowStepStatusNameArabic = reader.GetString(reader.GetOrdinal("WorkflowStepStatusNameArabic")),
            WorkflowStepStatusNameEnglish = reader.GetString(reader.GetOrdinal("WorkflowStepStatusNameEnglish")),
            WorkflowStepCreatorUserAccountID = reader.GetInt32(reader.GetOrdinal("WorkflowStepCreatorUserAccountID")),
            WorkflowStepCreatorUserNameArabic = reader.GetString(reader.GetOrdinal("WorkflowStepCreatorUserNameArabic")),
            WorkflowStepCreatorUserNameEnglish = reader.GetString(reader.GetOrdinal("WorkflowStepCreatorUserNameEnglish")),
            WorkflowStepOwnerUserAccountID = !reader.IsDBNull(reader.GetOrdinal("WorkflowStepOwnerUserAccountID")) ? reader.GetInt32(reader.GetOrdinal("WorkflowStepOwnerUserAccountID")) : 0,//reader.GetInt32(reader.GetOrdinal("WorkflowStepOwnerUserAccountID")),
            WorkflowStepOwnerUserNameArabic = !reader.IsDBNull(reader.GetOrdinal("WorkflowStepOwnerUserNameArabic")) ? reader.GetString(reader.GetOrdinal("WorkflowStepOwnerUserNameArabic")): string.Empty,//reader.GetString(reader.GetOrdinal("WorkflowStepOwnerUserNameArabic")),
            WorkflowStepOwnerUserNameEnglish = !reader.IsDBNull(reader.GetOrdinal("WorkflowStepOwnerUserNameEnglish")) ? reader.GetString(reader.GetOrdinal("WorkflowStepOwnerUserNameEnglish")): string.Empty//reader.GetString(reader.GetOrdinal("WorkflowStepOwnerUserNameEnglish")),
        };
        return instance;
    }


}
