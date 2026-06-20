using Microsoft.AspNetCore.Http;
using SmartAdmin.Domain.Entities;
using SmartAdmin.Domain.Enums;
using SmartAdmin.Repositories.Interfaces;
using SmartAdmin.Services.Interfaces;

namespace SmartAdmin.Services.Implementations;

public class ServiceRequestService(IUnitOfWork uow, INotificationService notificationService) : IServiceRequestService
{
    private static readonly string[] AllowedExtensions = [".pdf", ".jpg", ".jpeg", ".png", ".doc", ".docx"];
    private const long MaxFileSizeBytes = 10 * 1024 * 1024; // 10MB

    public async Task<ServiceRequest> CreateRequestAsync(int serviceId, int clientId, string? notes, IEnumerable<IFormFile>? files, string uploadsPath)
    {
        var service = await uow.Services.GetByIdAsync(serviceId)
            ?? throw new InvalidOperationException("الخدمة غير موجودة");

        // التأكد من أن الزبون أدخل المعلومات المهمة اللازمة لمعالجة طلبه
        var hasNotes = !string.IsNullOrWhiteSpace(notes);
        var hasFiles = files?.Any(f => f.Length > 0) == true;
        var requiresDocuments = !string.IsNullOrWhiteSpace(service.RequiredDocumentsAr);

        if (requiresDocuments && !hasFiles)
            throw new InvalidOperationException("هذه الخدمة تتطلب إرفاق الوثائق المطلوبة. يرجى رفع وثيقة واحدة على الأقل.");

        if (!hasNotes && !hasFiles)
            throw new InvalidOperationException("يرجى إدخال ملاحظات الطلب أو إرفاق وثيقة حتى نتمكن من معالجة طلبك.");

        var tracking = uow.ServiceRequests.GenerateTrackingNumber();

        var request = new ServiceRequest
        {
            TrackingNumber = tracking,
            ServiceId = serviceId,
            ClientId = clientId,
            Status = RequestStatus.New,
            ServicePrice = service.Price,
            ClientNotes = notes,
            EstimatedCompletionAt = DateTime.UtcNow.AddDays(service.EstimatedDays)
        };

        await uow.ServiceRequests.AddAsync(request);
        await uow.SaveChangesAsync();

        if (files != null)
        {
            foreach (var file in files.Where(f => f.Length > 0))
            {
                var filePath = await UploadFileAsync(file, uploadsPath);
                request.Files.Add(new ServiceRequestFile
                {
                    RequestId = request.Id,
                    FileName = Path.GetFileName(filePath),
                    OriginalFileName = file.FileName,
                    FilePath = filePath,
                    ContentType = file.ContentType,
                    FileSizeBytes = file.Length
                });
            }
            await uow.SaveChangesAsync();
        }

        request.StatusHistory.Add(new RequestStatusHistory
        {
            RequestId = request.Id,
            Status = RequestStatus.New,
            Note = "تم إنشاء الطلب",
            ChangedByUserId = clientId.ToString()
        });
        await uow.SaveChangesAsync();

        return request;
    }

    public async Task UpdateStatusAsync(int requestId, RequestStatus newStatus, string changedByUserId, string? note = null)
    {
        var request = await uow.ServiceRequests.GetByIdAsync(requestId)
            ?? throw new InvalidOperationException("الطلب غير موجود");

        request.Status = newStatus;
        request.UpdatedAt = DateTime.UtcNow;

        if (newStatus == RequestStatus.Completed)
            request.CompletedAt = DateTime.UtcNow;

        uow.ServiceRequests.Update(request);

        request.StatusHistory.Add(new RequestStatusHistory
        {
            RequestId = requestId,
            Status = newStatus,
            Note = note,
            ChangedByUserId = changedByUserId,
            ChangedAt = DateTime.UtcNow
        });

        await uow.SaveChangesAsync();
        await notificationService.NotifyRequestStatusChangeAsync(requestId);
    }

    public async Task AssignEmployeeAsync(int requestId, int employeeId)
    {
        var request = await uow.ServiceRequests.GetByIdAsync(requestId)
            ?? throw new InvalidOperationException("الطلب غير موجود");

        request.AssignedEmployeeId = employeeId;
        if (request.Status == RequestStatus.New || request.Status == RequestStatus.UnderReview)
            request.Status = RequestStatus.InProgress;

        uow.ServiceRequests.Update(request);
        await uow.SaveChangesAsync();
    }

    public async Task<string> UploadFileAsync(IFormFile file, string uploadsPath)
    {
        var ext = Path.GetExtension(file.FileName).ToLowerInvariant();
        if (!AllowedExtensions.Contains(ext))
            throw new InvalidOperationException($"نوع الملف {ext} غير مسموح به");

        if (file.Length > MaxFileSizeBytes)
            throw new InvalidOperationException("حجم الملف يتجاوز الحد المسموح به (10 ميغا)");

        Directory.CreateDirectory(uploadsPath);
        var fileName = $"{Guid.NewGuid()}{ext}";
        var fullPath = Path.Combine(uploadsPath, fileName);

        using var stream = new FileStream(fullPath, FileMode.Create);
        await file.CopyToAsync(stream);

        return fileName;
    }
}
