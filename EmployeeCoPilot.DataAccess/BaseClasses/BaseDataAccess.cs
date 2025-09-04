using EmployeeCoPilot.DataAccess.Data;
using EmployeeCoPilot.DataAccess.Models;
using System.Reflection;

namespace EmployeeCoPilot.DataAccess.BaseClasses;

public abstract class BaseDataAccess
{
    
    public AppDbContext Context
    {
        get; set;
    }
    public BaseDataAccess(AppDbContext context)
    {
        Context = context;
    }


    public virtual BaseEntity? Get(int id, int operatingUserAccountId)
    {
        throw new NotImplementedException();
    }

    public virtual List<BaseEntity> GetAll(int operatingUserAccountId)
    {
        throw new NotImplementedException();
    }

    
    public BaseEntity Save(BaseEntity entity, int operatingUserAccountId)
    {
        //update creation & Modification values

        if (entity.IsNew)
        {
            PropertyInfo creationDateProp = entity.GetType().GetProperty("CreationDate");

            if (creationDateProp != null)
            {
                creationDateProp.SetValue(entity, DateTime.Now);
            }

            PropertyInfo createdByProp = entity.GetType().GetProperty("CreatedByUserAccountID");

            if (createdByProp != null)
            {
                createdByProp.SetValue(entity, operatingUserAccountId);
            }
        }

        PropertyInfo modificationDateProp = entity.GetType().GetProperty("ModificationDate");

        if (modificationDateProp != null)
        {
            modificationDateProp.SetValue(entity, DateTime.Now);
        }

        PropertyInfo modifiedByProp = entity.GetType().GetProperty("ModifiedByUserAccountID");

        if (modifiedByProp != null)
        {
            modifiedByProp.SetValue(entity, operatingUserAccountId);
        }

        entity = SaveForReal(entity, operatingUserAccountId);

        return entity;
    }

    protected virtual BaseEntity SaveForReal(BaseEntity entity, int operatingUserAccountId)
    {
        throw new NotImplementedException();
    }

    public virtual  BaseEntity Delete(BaseEntity entity, int operatingUserAccountId)
    {
        throw new NotImplementedException();
    }

    public virtual void CopyToDBRecord(BaseEntity dbEntity, BaseEntity newEntity)
    {
        foreach (PropertyInfo propInfo in dbEntity.GetType().GetProperties())
        {
            if (IsPropertyAuditable(propInfo))
            {
                object newValue = propInfo.GetValue(newEntity, null);

                if (propInfo.GetSetMethod() != null)
                {
                    propInfo.SetValue(dbEntity, newValue, null);
                }
            }
        }
    }

    public virtual bool IsPropertyAuditable(PropertyInfo propInfo)
    {
        //Exclude all default properties and EF properties
        if (propInfo.PropertyType.IsPublic &&
               (!propInfo.PropertyType.IsGenericType || (propInfo.PropertyType.IsGenericType && propInfo.PropertyType.IsValueType)) &&
               !propInfo.PropertyType.IsEnum &&
               propInfo.PropertyType.Namespace.StartsWith("System") &&
               propInfo.Name != "EntityKey" &&
            propInfo.Name != "CreatedByName" &&
            propInfo.Name != "ModifiedByName" &&
            propInfo.Name != "ModifiedOn" &&
            propInfo.Name != "CreatedOn")
        {
            return true;
        }

        return false;
    }

}
