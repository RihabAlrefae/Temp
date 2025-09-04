using EmployeeCoPilot.DataAccess.BaseClasses;
using EmployeeCoPilot.DataAccess.Data;
using EmployeeCoPilot.DataAccess.Models;
using EmployeeCoPilot.DataAccess.Models.Inspection;
using EmployeeCoPilot.DataAccess.Models.SupportingDocuments;

namespace EmployeeCoPilot.DataAccess.DataAccess.InspectionVisitManagment;

public class InspectionVisitCriteriaDataAccess : BaseDataAccess
{
    public InspectionVisitCriteriaDataAccess(AppDbContext context) : base(context)
    {
    }

    public override BaseEntity? Get(int id, int operatingUserAccountId)
    {
        return Context.InspectionVisitCriterias.FirstOrDefault(c => c.InspectionVisitCriteriaID == id);

    }

    public InspectionVisitCriteria? GetByVisitAndCriteriaConfiguration(int inspectionVisitId, int criteriaConfigurationId)
    {
        return Context.InspectionVisitCriterias.FirstOrDefault(c => c.InspectionVisitID == inspectionVisitId && c.InspectionCriteriaConfigurationID == criteriaConfigurationId);
    }
    public List<InspectionVisitCriteria> GetInspectionVisitCriterias(int inspectionVisitId)
    {
      return Context.InspectionVisitCriterias.Where(c => c.InspectionVisitID == inspectionVisitId).ToList();
    }

    protected override BaseEntity SaveForReal(BaseEntity entity, int operatingUserAccountId)
    {
        if (entity.IsNew)
        {
            //New Record
            var inspectionVisitCriteria = entity as InspectionVisitCriteria;

            Context.InspectionVisitCriterias.Add(inspectionVisitCriteria!);

            Context.SaveChanges();
        }
        else
        {
            InspectionVisitCriteria dbEntity = Get(((InspectionVisitCriteria)entity).InspectionVisitCriteriaID, operatingUserAccountId) as InspectionVisitCriteria;//Get the record from DB

            if (dbEntity != null)
            {
                // TODO Create New Entity with Same Code 
                //Record is found
                CopyToDBRecord(dbEntity, entity);//Copy the new values to the DB record to be reflected in DB after committing
            }
        }

        return entity;
    }

    public override BaseEntity Delete(BaseEntity entity, int operatingUserAccountId)
    {
        InspectionVisitCriteria dbEntity = this.Get(entity.GetIdentity(), operatingUserAccountId)! as InspectionVisitCriteria;//Get the record from DB

        if (dbEntity != null)
        {
            //record is found

            this.Context.InspectionVisitCriterias.Remove(dbEntity);//Remove the record from the data set

            this.Context.SaveChanges();
        }

        return dbEntity;
    }

}
