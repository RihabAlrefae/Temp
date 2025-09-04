using EmployeeCoPilot.DataAccess.BaseClasses;
using EmployeeCoPilot.DataAccess.Data;
using EmployeeCoPilot.DataAccess.Models;
using EmployeeCoPilot.DataAccess.Models.Inspection;

namespace EmployeeCoPilot.DataAccess.DataAccess.InspectionVisitManagment;

public class InspectionCriteriaConfigurationDataAccess : BaseDataAccess
{
    public InspectionCriteriaConfigurationDataAccess(AppDbContext context) : base(context)
    {
    }

    public List<BaseEntity> GetInspectionCriteriaConfigurationsByInspectionCategoryIDs(int[] inspectionCriteriaCategoriesIDs)
    {
        return Context.InspectionCriteriaConfigurations.Where(c => inspectionCriteriaCategoriesIDs.Contains(c.InspectionCategoryID)).ToList<BaseEntity>();
    }

    public List<InspectionCriteriaConfiguration> GetInspectionCriteriaConfigurationsByIds(int[] ids)
    {
        return Context.InspectionCriteriaConfigurations.Where(c => ids.Contains(c.InspectionCriteriaConfigurationID)).ToList();
    }



    protected override BaseEntity SaveForReal(BaseEntity entity, int operatingUserAccountId)
    {
        if (entity.IsNew)
        {
            //New Record
            var inspectionCriteriaConfiguration = entity as InspectionCriteriaConfiguration;
            inspectionCriteriaConfiguration!.Code = Guid.NewGuid().ToString();

            Context.InspectionCriteriaConfigurations.Add(inspectionCriteriaConfiguration);

            Context.SaveChanges();
        }
        else
        {
            InspectionCriteriaConfiguration dbEntity = Get(((InspectionCriteriaConfiguration)entity).InspectionCriteriaConfigurationID, operatingUserAccountId) as InspectionCriteriaConfiguration;//Get the record from DB

            if (dbEntity != null)
            {
                // TODO Create New Entity with Same Code 
                //Record is found
                CopyToDBRecord(dbEntity, entity);//Copy the new values to the DB record to be reflected in DB after committing
            }
        }

        return entity;
    }

}
