using EmployeeCoPilot.DataAccess.BaseClasses;
using EmployeeCoPilot.DataAccess.Data;
using EmployeeCoPilot.DataAccess.Models;
namespace EmployeeCoPilot.DataAccess.DataAccess.NotificationManagement
{
    public class NotificationQueueDataAccess : BaseDataAccess
    {
        public NotificationQueueDataAccess(AppDbContext context) : base(context)
        {
        }


        public override BaseEntity Get(int id, int operatingUserAccountId)
        {
            return Context.Set<NotificationQueue>()
                .FirstOrDefault(nq => nq.NotificationQueueID == id);

        }


        /// <summary>
        /// Gets pending notification queue entries
        /// </summary>
        /// <param name="operatingUserAccountId">ID of the user performing the operation</param>
        /// <returns>List of pending NotificationQueue entities</returns>
        public List<NotificationQueue> GetPendingNotifications(int operatingUserAccountId)
        {
            return Context.Set<NotificationQueue>()
                .Where(nq => nq.Status == "Pending")
                .OrderBy(nq => nq.CreationDate)
                .ToList();
        }


        public List<NotificationQueue> GetFailedNotificationsForRetry(int maxRetryCount, int operatingUserAccountId)
        {
            return Context.Set<NotificationQueue>()
                .Where(nq => nq.Status == "Failed" &&
                       (nq.RetryCount == null || nq.RetryCount < maxRetryCount))
                .OrderBy(nq => nq.LastTriedOn)
                .ToList();
        }

        protected override BaseEntity SaveForReal(BaseEntity entity, int operatingUserAccountId)
        {
            if (entity.IsNew)
            {
                NotificationQueue notificationQueue = entity as NotificationQueue;

                Context.NotificationQueue.Add(notificationQueue);

                Context.SaveChanges();
                // New entity, add to context
            }
            else
            {
                //Update Record

                NotificationQueue dbEntity = this.Get(((NotificationQueue)entity).NotificationQueueID, operatingUserAccountId) as NotificationQueue;//Get the record from DB

                if (dbEntity != null)
                {
                    //Record is found
                    CopyToDBRecord(dbEntity, entity);//Copy the new values to the DB record to be reflected in DB after committing
                }
            }

            return entity;
        }

        /// <summary>
        /// Updates the status of a notification queue entry
        /// </summary>
        /// <param name="notificationQueueId">ID of the notification queue entry</param>
        /// <param name="status">New status</param>
        /// <param name="failureReason">Reason for failure (if applicable)</param>
        /// <param name="operatingUserAccountId">ID of the user performing the operation</param>
        /// <returns>Updated NotificationQueue entity</returns>
        public NotificationQueue UpdateStatus(int notificationQueueId, string status, string failureReason, int operatingUserAccountId)
        {
            try
            {
                NotificationQueue notificationQueue = Context.Set<NotificationQueue>()
                    .FirstOrDefault(nq => nq.NotificationQueueID == notificationQueueId);

                if (notificationQueue == null)
                {
                    throw new Exception($"NotificationQueue with ID {notificationQueueId} not found");
                }

                notificationQueue.Status = status;
                notificationQueue.LastTriedOn = DateTime.Now;

                if (status == "Failed")
                {
                    notificationQueue.FailureReason = failureReason;
                    notificationQueue.RetryCount = (notificationQueue.RetryCount ?? 0) + 1;
                }

                notificationQueue.ModifiedByUserAccountID = operatingUserAccountId;
                notificationQueue.ModificationDate = DateTime.Now;

                Context.SaveChanges();
                return notificationQueue;
            }
            catch (Exception ex)
            {
                // Log exception
                Console.WriteLine($"Error in NotificationQueueDataAccess.UpdateStatus: {ex.Message}");
                throw;
            }
        }
    }
}
