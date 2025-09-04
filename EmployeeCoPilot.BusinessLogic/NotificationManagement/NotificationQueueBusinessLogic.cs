using EmployeeCoPilot.BusinessLogic.BaseClasses;
using EmployeeCoPilot.DataAccess.Data;
using EmployeeCoPilot.DataAccess.DataAccess.NotificationManagement;
using EmployeeCoPilot.DataAccess.Models;
using System.Net;
using System.Net.Mail;

namespace EmployeeCoPilot.BusinessLogic.NotificationManagement
{
    public class NotificationQueueBusinessLogic : BaseBusinessLogic, IBusinessEntityFactory
    {
        public NotificationQueueBusinessLogic(AppDbContext context, List<BusinessValidationResult> businessValidationResults)
            : base(context, businessValidationResults)
        {
        }
        public NotificationQueueBusinessLogic()
            : base()
        {
        }

        protected override BaseEntity PerformSave(BaseEntity entity, int operatingUserAccountId)
        {
            NotificationQueueDataAccess entityDataAccess = new NotificationQueueDataAccess(Context);

            var createdEntity = entityDataAccess.Save(entity, operatingUserAccountId) as NotificationQueue;

            return createdEntity;
        }
        public BaseEntity CreateBusinessEntity()
        {
            return new NotificationQueue();
        }

        //private static byte[] ConvertHtmlToImage(string html)
        //{

        //    // 1. Convert HTML to PDF in memory
        //    PdfDocument pdf = PdfGenerator.GeneratePdf(html, PdfSharpCore.PageSize.A4);

        //    using var pdfStream = new MemoryStream();
        //    pdf.Save(pdfStream, false);
        //    pdfStream.Position = 0;

        //    // 2. Use SkiaSharp to draw a bitmap with placeholder content (simulate PDF preview)
        //    using var surface = SKSurface.Create(new SKImageInfo(800, 1000));
        //    var canvas = surface.Canvas;
        //    canvas.Clear(SKColors.White);

        //    // ⚠️ You may render just text instead of full HTML for now
        //    // Full PDF → Image rendering is more complex (see note below)

        //    using var paint = new SKPaint
        //    {
        //        TextSize = 24,
        //        Color = SKColors.Black,
        //        IsAntialias = true
        //    };

        //    canvas.DrawText("HTML to Image Placeholder", 50, 100, paint);

        //    // 3. Export image as PNG
        //    using var image = surface.Snapshot();
        //    using var data = image.Encode(SKEncodedImageFormat.Png, 100);

        //    return data.ToArray();
        //}


    }
}
