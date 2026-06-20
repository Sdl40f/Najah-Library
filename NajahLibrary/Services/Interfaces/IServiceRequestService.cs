using SmartAdmin.Domain.Entities;
using SmartAdmin.Domain.Enums;

namespace SmartAdmin.Services.Interfaces;

public interface IServiceRequestService
{
    Task<ServiceRequest> CreateRequestAsync(int serviceId, int clientId, string? notes, IEnumerable<Microsoft.AspNetCore.Http.IFormFile>? files, string uploadsPath);
    Task UpdateStatusAsync(int requestId, RequestStatus newStatus, string changedByUserId, string? note = null);
    Task AssignEmployeeAsync(int requestId, int employeeId);
    Task<string> UploadFileAsync(Microsoft.AspNetCore.Http.IFormFile file, string uploadsPath);
}
