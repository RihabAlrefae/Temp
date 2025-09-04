
using EmployeeCoPilot.DataAccess.Data;
using EmployeeCoPilot.DataAccess.Models;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;

namespace EmployeeCoPilot.BusinessLogic.BaseClasses;

public class BaseBusinessLogic : IDisposable
{
    public AppDbContext Context { get; set; }

    public BaseBusinessLogic()
    {
        var configuration = new ConfigurationBuilder()
       .SetBasePath(Directory.GetCurrentDirectory()) // Set to the path where appsettings.json resides
       .AddJsonFile("appsettings.json", optional: false, reloadOnChange: true)
       .Build();

        // Retrieve the connection string
        string connectionString = configuration.GetConnectionString("DefaultConnection");

        var optionsBuilder = new DbContextOptionsBuilder<AppDbContext>();
        optionsBuilder.UseSqlServer(connectionString);

        // Initialize the DbContext
        Context = new AppDbContext(optionsBuilder.Options);

        this.BusinessValidationResults = new List<BusinessValidationResult>();
    }

    public BaseBusinessLogic(AppDbContext context, List<BusinessValidationResult> businessValidationResults)
    {
        Context = context;

        this.BusinessValidationResults = businessValidationResults;
    }
    public List<BusinessValidationResult> BusinessValidationResults { get; set; }

    public virtual BaseEntity? Get(int id, int operatingUserAccountId)
    {
        throw new NotImplementedException();
    }

    public virtual List<BaseEntity> GetAll(int operatingUserAccountId)
    {
        throw new NotImplementedException();
    }

    public List<BusinessValidationResult> Save(BaseEntity entity, int operatingUserAccountId)
    {
        using (var transaction = Context.Database.BeginTransaction())
        {
            try
            {
                this.BusinessValidationResults.AddRange(this.ValidateBeforeSave(entity, operatingUserAccountId));

                if (this.BusinessValidationResults.Count(v => v.ValidationType == ValidationResultType.Error) == 0)
                {
                    PerformSave(entity, operatingUserAccountId);
                    Context.SaveChanges();
                    // Commit transaction
                    transaction.Commit();
                    return this.BusinessValidationResults.Count != 0 ? this.BusinessValidationResults : entity.BusinessValidationResults;
                }
            }
            catch (Exception ex)
            {
                // Rollback transaction on error
                transaction.Rollback();

                throw ex;
            }
        }

        return this.BusinessValidationResults;
    }

    public List<BusinessValidationResult> Delete(BaseEntity entity, int operatingUserAccountId)
    {
        using (var transaction = Context.Database.BeginTransaction())
        {
            try
            {
                this.BusinessValidationResults.AddRange(this.ValidateBeforeDelete(entity, operatingUserAccountId));

                if (this.BusinessValidationResults.Count(v => v.ValidationType == ValidationResultType.Error) == 0)
                {
                    PerformDelete(entity, operatingUserAccountId);
                    Context.SaveChanges();
                    // Commit transaction
                    transaction.Commit();
                    return this.BusinessValidationResults;
                }
            }
            catch
            {
                // Rollback transaction on error
                transaction.Rollback();
                throw;
            }
        }

        return this.BusinessValidationResults;
    }

    public virtual List<BusinessValidationResult> ValidateBeforeSave(BaseEntity entity, int operatingUserAccountId)
    {
        return new List<BusinessValidationResult>();
    }

    public virtual List<BusinessValidationResult> ValidateBeforeDelete(BaseEntity entity, int operatingUserAccountId)
    {
        return new List<BusinessValidationResult>();
    }

    public virtual void ValidateAndPerformSave(BaseEntity entity, int operatingUserAccountId)
    {
        this.BusinessValidationResults.AddRange(this.ValidateBeforeSave(entity, operatingUserAccountId));

        if (this.BusinessValidationResults.Count(v => v.ValidationType == ValidationResultType.Error) == 0)
        {
            PerformSave(entity, operatingUserAccountId);
        }
    }

    public virtual void ValidateAndPerformDelete(BaseEntity entity, int operatingUserAccountId)
    {
        this.BusinessValidationResults.AddRange(this.ValidateBeforeDelete(entity, operatingUserAccountId));

        if (this.BusinessValidationResults.Count(v => v.ValidationType == ValidationResultType.Error) == 0)
        {
            PerformDelete(entity, operatingUserAccountId);
        }
    }



    protected virtual BaseEntity PerformSave(BaseEntity entity, int operatingUserAccountId)
    {
        throw new NotImplementedException();
    }

    protected virtual BaseEntity PerformDelete(BaseEntity entity, int operatingUserAccountId)
    {
        throw new NotImplementedException();
    }

    public virtual BaseEntity GetForFormInitialize(FormInitContainer formInitContainer, int operatingUserAccountId)
    {
        throw new NotImplementedException();
    }
    public virtual BaseEntity InitializeNewEntity(int operatingUserAccountId, Dictionary<string, object> additionalData) { throw new NotImplementedException(); }

    public virtual BaseEntity ValidateBusinessEntityOnInit(BaseEntity baseEntity, string formCode, int operatingUserAccountId)
    {
        return baseEntity;
    }

    public virtual string AdjustFormMainActionsToEntityStatus(string actionsHTML, string formCode, BaseEntity baseEntity, int operatingUserAccountId)
    {
        UIBusinessEntitiesFactoryEngine uIBusinessEntitiesFactoryEngine = new UIBusinessEntitiesFactoryEngine();
        UIBusinessLogicBaseClass uibusinessLogicBaseClass = uIBusinessEntitiesFactoryEngine.GetUIBusinessEntityFactory(formCode, this.Context, this.BusinessValidationResults);

        return uibusinessLogicBaseClass.AdjustFormMainActionsToEntityStatus(actionsHTML, formCode, baseEntity, operatingUserAccountId);
    }

    public virtual string AdjustFormActionsToEntityStatus(string formHTML, string formCode, BaseEntity baseEntity, int operatingUserAccountId)
    {
        UIBusinessEntitiesFactoryEngine uIBusinessEntitiesFactoryEngine = new UIBusinessEntitiesFactoryEngine();
        UIBusinessLogicBaseClass uibusinessLogicBaseClass = uIBusinessEntitiesFactoryEngine.GetUIBusinessEntityFactory(formCode, this.Context, this.BusinessValidationResults);

        formHTML = uibusinessLogicBaseClass.AdjustFormActionsToEntityStatus(formHTML, formCode, baseEntity, operatingUserAccountId);

        return formHTML;
    }

    public virtual BaseEntity ConvertToModel(FormContent formContent, string formCode, string objectId, int operatingUserAccountId)
    {
        return null;
    }

    public virtual string BuildURL(string successURL, BaseEntity baseEntity, int operatingUserAccountId)
    {
        if (baseEntity != null)
        {
            successURL = successURL.Replace("{ObjectID}", baseEntity.GetIdentity().ToString());
        }

        return successURL;
    }

    public object GetAdditionalData(string key, Dictionary<string, object> additionalData)
    {
        if (additionalData != null && additionalData.ContainsKey(key))
        {
            return additionalData[key];
        }
        return null;
    }

        public void Dispose()
        {
            if (Context != null)
            {
                Context.Dispose();
                Context = null; // Good practice to null out
            }
        }
    }
