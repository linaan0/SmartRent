using Service.Interface;
using Web.Extensions;
using Web.Request;

namespace Web.Mapper;

public class NotificationMapper
{
    private readonly INotificationService _notificationService;

    public NotificationMapper(INotificationService notificationService)
    {
        _notificationService = notificationService;
    }

    public async Task<PaginatedResponse<NotificationResponse>> GetAllPaginatedAsync(Guid userId, PaginatedRequest request)
    {
        var result = await _notificationService.GetPagedAsync(userId, request.PageNumber, request.PageSize);
        return result.ToPaginatedResponse(x => x.ToResponse());
    }

    public async Task<List<NotificationResponse>> GetUnreadAsync(Guid userId)
    {
        var result = await _notificationService.GetUnreadAsync(userId);
        return result.Select(x => x.ToResponse()).ToList();
    }

    public async Task<int> GetUnreadCountAsync(Guid userId)
    {
        return await _notificationService.GetUnreadCountAsync(userId);
    }

    public async Task<NotificationResponse> MarkAsReadAsync(Guid userId, Guid notificationId)
    {
        var result = await _notificationService.MarkAsReadAsync(userId, notificationId);
        return result.ToResponse();
    }

    public async Task MarkAllAsReadAsync(Guid userId)
    {
        await _notificationService.MarkAllAsReadAsync(userId);
    }
}