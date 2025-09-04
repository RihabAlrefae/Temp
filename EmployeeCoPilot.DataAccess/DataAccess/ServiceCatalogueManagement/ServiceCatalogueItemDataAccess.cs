using EmployeeCoPilot.DataAccess.BaseClasses;
using EmployeeCoPilot.DataAccess.Data;
using EmployeeCoPilot.DataAccess.DTOs;
using EmployeeCoPilot.DataAccess.Helper;
using EmployeeCoPilot.DataAccess.Models;
using EmployeeCoPilot.DataAccess.Models.ServiceCatalogue;
using Microsoft.Data.SqlClient;
using Microsoft.EntityFrameworkCore;
using System.Data;

namespace EmployeeCoPilot.DataAccess.DataAccess.ServiceCatalogueManagement
{
    public class ServiceCatalogueItemDataAccess : BaseDataAccess
    {
        public ServiceCatalogueItemDataAccess(AppDbContext context) : base(context)
        {
        }

        public override BaseEntity Get(int id, int operatingUserAccountId)
        {
            return Context.ServiceCatalogueItems.FirstOrDefault(record => record.ServiceCatalogueItemID == id);
        }
        public BaseEntity GetFullBasicDetails(int id, int operatingUserAccountId)
        {
            return Context.VW_SERVICE_CATALOGUE_ITEM.FirstOrDefault(record => record.ServiceCatalogueItemID == id);
        }
        public BaseEntity GetAsNoTracking(int id, int operatingUserAccountId)
        {
            return Context.ServiceCatalogueItems.AsNoTracking().FirstOrDefault(record => record.ServiceCatalogueItemID == id);
        }
        protected override BaseEntity SaveForReal(BaseEntity entity, int operatingUserAccountId)
        {
            if (entity.IsNew)
            {
                //New Record
                var serviceCatalogueItem = entity as ServiceCatalogueItem;
                ((ServiceCatalogueItem)entity).Version = 0;
                ((ServiceCatalogueItem)entity).IsActive = false;

                Context.ServiceCatalogueItems.Add(serviceCatalogueItem);

                Context.SaveChanges();
            }
            else
            {
                //Update Record

                ServiceCatalogueItem dbEntity = this.Get(((ServiceCatalogueItem)entity).ServiceCatalogueItemID, operatingUserAccountId) as ServiceCatalogueItem;//Get the record from DB

                if (dbEntity != null)
                {
                    //Record is found
                    CopyToDBRecord(dbEntity, entity);//Copy the new values to the DB record to be reflected in DB after committing
                }
            }

            return entity;
        }

        public bool CheckServiceCatalogueItemNameExist(string serviceNameAR, string serviceNameEN, int? excludeId = null, string? serviceCode = null)
        {
            bool isActiveServiceExist = Context.ServiceCatalogueItems.Any(s =>
                s.IsActive == true &&
                (s.ServiceNameArabic == serviceNameAR || s.ServiceNameEnglish == serviceNameEN) &&
                (!excludeId.HasValue || s.ServiceCatalogueItemID != excludeId.Value) && (string.IsNullOrEmpty(serviceCode) || s.ServiceCode != serviceCode)
            );

            bool isInactiveServiceWithActiveWorkflowExist = (
                from sci in Context.ServiceCatalogueItems
                join wi in Context.WorkflowInstances on sci.ServiceCatalogueItemID equals wi.BusinessEntityID
                join wdbt in Context.WorkflowDefinitionBusinessTypes
                       on wi.WorkflowDefinitionBusinessTypeID equals wdbt.WorkflowDefinitionBusinessTypeID
                join wbt in Context.WorkflowBusinessTypes
                on wdbt.WorkflowBusinessTypeID equals wbt.WorkflowBusinessTypeID

                where wbt.Code == "SERVICE_CATALOGUE" && !sci.IsActive
                      && wi.WorkflowStatusID == 1
                      && (sci.ServiceNameArabic == serviceNameAR || sci.ServiceNameEnglish == serviceNameEN)
                      && (!excludeId.HasValue || sci.ServiceCatalogueItemID != excludeId.Value)
                      && (string.IsNullOrEmpty(serviceCode) || sci.ServiceCode != serviceCode)
                select wi.WorkflowInstanceID
            ).Any();

            return isActiveServiceExist || isInactiveServiceWithActiveWorkflowExist;
        }

        public bool HasActiveWorkflowInstanceByServiceCode(string serviceCode)
        {
            var serviceItem = Context.ServiceCatalogueItems.AsNoTracking()
                 .Where(s => s.ServiceCode == serviceCode && s.IsActive == false && s.Version == 0)
                 .OrderByDescending(s => s.Version).ThenByDescending(s => s.CreationDate)
                 .FirstOrDefault();

            if (serviceItem == null)
                return false;

            var hasActiveWorkflow = (from wi in Context.WorkflowInstances
                                     join wdbt in Context.WorkflowDefinitionBusinessTypes
                                         on wi.WorkflowDefinitionBusinessTypeID equals wdbt.WorkflowDefinitionBusinessTypeID
                                     join wbt in Context.WorkflowBusinessTypes
                                         on wdbt.WorkflowBusinessTypeID equals wbt.WorkflowBusinessTypeID
                                     where wi.BusinessEntityID == serviceItem.ServiceCatalogueItemID
                                        && wi.WorkflowStatusID == 1
                                        && wbt.Code == "SERVICE_CATALOGUE"
                                     select wi)
                    .Any();


            return hasActiveWorkflow;
        }

        public int GetServiceCatalogueItemLastVersion(string serviceCode, int operatingUserAccountId)
        {

            int version = Context.ServiceCatalogueItems
                            .Where(s => s.ServiceCode == serviceCode)
                            .Max(s => (int?)s.Version) ?? -1;
            return version;
        }

        public List<BaseEntity> GetServiceCatalogueItemsList(ServiceCatalogueItemsListAdvanceSearchCriteria serviceCatalogueItemsListAdvanceSearchCriteria,
                out int totalRecords,
                int operatingUserAccountId)
        {

            string sql = $@"GetPagedServiceCatalogueItems";
            //var pageSize = Math.Max(1, serviceCatalogueItemsListAdvanceSearchCriteria.PageSize);
            var parameters = new List<SqlParameter>
            {
                new SqlParameter("@BaseServiceId", serviceCatalogueItemsListAdvanceSearchCriteria.BaseServiceId),
                new SqlParameter("@ServiceName", serviceCatalogueItemsListAdvanceSearchCriteria.ServiceName),
                new SqlParameter("@ServiceCode", serviceCatalogueItemsListAdvanceSearchCriteria.ServiceCode),
                new SqlParameter("@BusinessOwnerId", serviceCatalogueItemsListAdvanceSearchCriteria.BusinessOwnerId),
                new SqlParameter("@PackageId", serviceCatalogueItemsListAdvanceSearchCriteria.PackageId),
                new SqlParameter("@ServiceTypeId", serviceCatalogueItemsListAdvanceSearchCriteria.ServiceTypeId),
                new SqlParameter("@ServiceClassificationId", serviceCatalogueItemsListAdvanceSearchCriteria.ServiceClassificationId),
                new SqlParameter("@OnlyLastVersion", serviceCatalogueItemsListAdvanceSearchCriteria.OnlyLastVersion),
                new SqlParameter("@IsActive", serviceCatalogueItemsListAdvanceSearchCriteria.ShowActiveServices),
                new SqlParameter("@PageIndex", serviceCatalogueItemsListAdvanceSearchCriteria.PageIndex),
                new SqlParameter("@PageSize", serviceCatalogueItemsListAdvanceSearchCriteria.PageSize),
            };
            //var searchResult = ExecuteStoredProcedure("GetPagedServiceCatalogueItems", parameters.ToArray(), out totalRecords);
            var results = ExecuteStoredProcedure("GetPagedServiceCatalogueItems", parameters.ToArray(), out totalRecords)
                     .Where(x => string.IsNullOrEmpty(serviceCatalogueItemsListAdvanceSearchCriteria.SearchText) ||
                            (x.ServiceNameArabic != null && x.ServiceNameArabic.Contains(serviceCatalogueItemsListAdvanceSearchCriteria.SearchText, StringComparison.OrdinalIgnoreCase)) ||
                            (x.ServiceCode != null && x.ServiceCode.Contains(serviceCatalogueItemsListAdvanceSearchCriteria.SearchText, StringComparison.OrdinalIgnoreCase)) ||
                            (x.ArabicBaseServiceName != null && x.ArabicBaseServiceName.Contains(serviceCatalogueItemsListAdvanceSearchCriteria.SearchText, StringComparison.OrdinalIgnoreCase)) ||
                            (x.ArabicBusinessOwnerName != null && x.ArabicBusinessOwnerName.Contains(serviceCatalogueItemsListAdvanceSearchCriteria.SearchText, StringComparison.OrdinalIgnoreCase)) ||
                            (x.ArabicPackageName != null && x.ArabicPackageName.Contains(serviceCatalogueItemsListAdvanceSearchCriteria.SearchText, StringComparison.OrdinalIgnoreCase)))
                     .ToList();


            return results.Cast<BaseEntity>().ToList(); // ✅ This matches return type
        }

        private List<VW_SERVICE_CATALOGUE_ITEMS_LIST> ExecuteStoredProcedure(string spName, SqlParameter[] parameters, out int totalRecords)
        {
            totalRecords = 0;
            using (var command = Context.Database.GetDbConnection().CreateCommand())
            {
                command.CommandText = spName; // Your stored procedure call
                command.CommandType = CommandType.StoredProcedure;
                // Add parameters
                command.Parameters.AddRange(parameters);

                var totalCountParam = new SqlParameter("@TotalRecordsCount", SqlDbType.Int);
                totalCountParam.Direction = ParameterDirection.Output;
                command.Parameters.Add(totalCountParam);

                Context.Database.OpenConnection();

                var result = new List<VW_SERVICE_CATALOGUE_ITEMS_LIST>();
                using (var reader = command.ExecuteReader())
                {
                    while (reader.Read())
                    {
                        // Map reader fields to your result model
                        result.Add(new VW_SERVICE_CATALOGUE_ITEMS_LIST
                        {
                            ServiceCatalogueItemID = reader.GetInt32(reader.GetOrdinal("ServiceCatalogueItemID")),
                            ServiceCode = reader["ServiceCode"]?.ToString(),
                            ServiceNameArabic = reader["ServiceNameArabic"]?.ToString(),
                            ServiceNameEnglish = reader["ServiceNameEnglish"]?.ToString(),
                            BaseServiceID = reader["BaseServiceID"] as int?,
                            ArabicBaseServiceName = reader["ArabicBaseServiceName"]?.ToString(),
                            EnglishBaseServiceName = reader["EnglishBaseServiceName"]?.ToString(),
                            PackegeID = reader["PackegeID"] as int?,
                            ArabicPackageName = reader["ArabicPackageName"]?.ToString(),
                            EnglishPackageName = reader["EnglishPackageName"]?.ToString(),
                            Version = reader.GetInt32(reader.GetOrdinal("Version")),
                            BusinessOwnerID = reader["BusinessOwnerID"] as int?,
                            ArabicBusinessOwnerName = reader["ArabicBusinessOwnerName"]?.ToString(),
                            EnglishBusinessOwnerName = reader["EnglishBusinessOwnerName"]?.ToString(),
                            ClassificationID = reader["ClassificationID"] as int?,
                            // IsActive: If you still have this column in the view, uncomment the line below:
                            IsActive = reader.GetBoolean(reader.GetOrdinal("IsActive")),
                            ActivationDate = reader.GetDateTime(reader.GetOrdinal("ActivationDate"))
                        });
                    }
                }

                totalRecords = totalCountParam.Value != DBNull.Value && totalCountParam.Value != null ? (int)totalCountParam.Value : 0;
                return result;
            }
        }

        public BaseEntity GetOldVersion(ServiceCatalogueItem newVersion, int operatingUserAccountId)
        {
            return Context.ServiceCatalogueItems
                .Where(s => s.ServiceCode == newVersion.ServiceCode && s.IsActive == true && s.ServiceCatalogueItemID != newVersion.ServiceCatalogueItemID)
                .OrderByDescending(s => s.Version)
                .FirstOrDefault();
        }

        public List<BaseEntity> GetRequests(ServiceCatalogueRequestsAdvanceSearchCriteria searchCriteria, out int totalRecordsCount)
        {
            var parameters = new List<SqlParameter>
        {
            new SqlParameter("@ServiceName", searchCriteria.ServiceArabicName),
            new SqlParameter("@BaseServiceID", searchCriteria.BaseServiceID),
            new SqlParameter("@ServiceCode", searchCriteria.ServiceCode),
            new SqlParameter("@BusinessOwnerID", searchCriteria.BusinessOwnerID),
            new SqlParameter("@PageIndex", searchCriteria.PageIndex),
            new SqlParameter("@PageSize", searchCriteria.PageSize),
        };
            // Format Requests Search Criteria Parameters
            var workflowInstanceSearchCriteria = DataAccessHelper.FormatWorkflowInstanceStoredProcedureParamerters(searchCriteria);
            parameters.AddRange(workflowInstanceSearchCriteria);


            Func<IDataRecord, ServiceCatalogueRequestsResult> mapper = (reader) =>
            {
                // Map Request Workflow Instances Result Result
                var result = reader.PopulateWorkflowInstanceRequestBase<ServiceCatalogueRequestsResult>();

                result.ServiceCatalogueItemID = reader.GetInt32(reader.GetOrdinal("ServiceCatalogueItemID"));
                result.ServiceCode = reader.GetString(reader.GetOrdinal("ServiceCode"));
                result.ServiceNameArabic = reader.GetString(reader.GetOrdinal("ServiceNameArabic"));
                result.ServiceNameEnglish = reader.GetString(reader.GetOrdinal("ServiceNameEnglish"));
                result.ArabicBaseServiceName = reader.GetString(reader.GetOrdinal("ArabicBaseServiceName"));
                result.ArabicPackageName = reader.GetString(reader.GetOrdinal("ArabicPackageName"));
                result.ArabicBusinessOwnerName = reader.GetString(reader.GetOrdinal("ArabicBusinessOwnerName"));

                return result;
            };


            var result = DataAccessHelper.ExecuteStoredProcedure(Context,
                $@"GetServiceCatalogueRequests",
                parameters,
                mapper,
                out totalRecordsCount);

            var serviceCatalogueRequests = result
                              .Cast<ServiceCatalogueRequestsResult>();

            var results = serviceCatalogueRequests
         .Where(x => string.IsNullOrEmpty(searchCriteria.SearchText) ||
                                (x.WorkflowInstanceID != null && x.WorkflowInstanceID.ToString().Contains(searchCriteria.SearchText, StringComparison.OrdinalIgnoreCase)) ||
                                (x.ServiceNameArabic != null && x.ServiceNameArabic.Contains(searchCriteria.SearchText, StringComparison.OrdinalIgnoreCase)) ||
                                (x.WorkflowDefinitionNameArabic != null && x.WorkflowDefinitionNameArabic.Contains(searchCriteria.SearchText, StringComparison.OrdinalIgnoreCase)) ||
                                (x.WorkflowStepNameArabic != null && x.WorkflowStepNameArabic.Contains(searchCriteria.SearchText, StringComparison.OrdinalIgnoreCase)))
         .ToList();

            return results.ToList<BaseEntity>();
        }

        public void UpdateRelatedServiceIDToModifiedServiceId(int oldServiceId, int newServiceId)
        {
            var relationsToUpdate = Context.ServiceRelations
            .Where(r => r.RelatedServiceCatalogueItemID == oldServiceId)
            .ToList();

            foreach (var relation in relationsToUpdate)
            {
                relation.RelatedServiceCatalogueItemID = newServiceId;
            }

        }

    }
}
