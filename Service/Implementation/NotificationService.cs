using Domain.Dto;
using Domain.Entities;
using Domain.Enums;
using Microsoft.Extensions.Logging;
using Repository.Interface;
using Service.Interface;

namespace Service.Implementation;

public class NotificationService : INotificationService
{
    private readonly IRepository<Notification> _notificationRepository;
    private readonly IRealtimeNotifier _realtimeNotifier;
    private readonly ILogger<NotificationService> _logger;

    public NotificationService(IRepository<Notification> notificationRepository,
        IRealtimeNotifier realtimeNotifier,
        ILogger<NotificationService> logger)
    {
        _notificationRepository = notificationRepository;
        _realtimeNotifier = realtimeNotifier;
        _logger = logger;
    }

    public async Task<Notification> CreateAsync(
        Guid userId,
        NotificationType type,
        string title,
        string content,
        Guid? relatedEntityId = null,
        string? relatedEntityType = null) {
        
        var notification = new Notification
        {
            UserId = userId,
            Type = type,
            Title = title,
            Content = content,
            RelatedEntityId = relatedEntityId,
            RelatedEntityType = relatedEntityType,
            IsRead = false,
            CreatedAt = DateTime.UtcNow
        };

        var result = await _notificationRepository.InsertAsync(notification);

        // Real-time e najdobar obid, ako padne izvestuvanjeto sepak e zacuvano
        try
        {
            await _realtimeNotifier.NotificationCreatedAsync(
                userId,
                new RealtimeNotificationDto(
                    result.Id,
                    result.Type,
                    result.Title,
                    result.Content,
                    result.RelatedEntityId,
                    result.RelatedEntityType,
                    result.CreatedAt)
            );
        }
        catch (Exception ex)
        {
            _logger.LogWarning(ex, "Real-time delivery of notification {NotificationId} failed", result.Id);
        }

        return result;
    }

    public async Task<PaginatedResult<Notification>> GetPagedAsync(Guid userId, int pageNumber, int pageSize)
    {
        return await _notificationRepository.GetAllPagedAsync(
            selector: x => x,
            pageNumber: pageNumber,
            pageSize: pageSize,
            predicate: x => x.UserId == userId,
            orderBy: q => q.OrderByDescending(x => x.CreatedAt),
            asNoTracking: true);
    }

    public async Task<List<Notification>> GetUnreadAsync(Guid userId)
    {
        var result = await _notificationRepository.GetAllAsync(
            selector: x => x,
            predicate: x => x.UserId == userId && !x.IsRead,
            orderBy: q => q.OrderByDescending(x => x.CreatedAt));

        return result.ToList();
    }

    public async Task<int> GetUnreadCountAsync(Guid userId)
    {
        var ids = await _notificationRepository.GetAllAsync(
            selector: x => x.Id,
            predicate: x => x.UserId == userId && !x.IsRead);

        return ids.Count();
    }

    public async Task<Notification> MarkAsReadAsync(Guid userId, Guid notificationId)
    {
        // Se bara i po UserId, za da ne moze nekoj da oznaci tugja poraka kako read
        var notification = await _notificationRepository.Get(
            selector: x => x,
            predicate: x => x.Id == notificationId && x.UserId == userId);

        if (notification == null)
        {
            throw new InvalidOperationException($"Notification with id {notificationId} not found");
        }

        if (!notification.IsRead)
        {
            notification.IsRead = true;
            notification.ReadAt = DateTime.UtcNow;
            await _notificationRepository.UpdateAsync(notification);
        }

        return notification;
    }

    public async Task MarkAllAsReadAsync(Guid userId)
    {
        var unread = await _notificationRepository.GetAllAsync(
            selector: x => x,
            predicate: x => x.UserId == userId && !x.IsRead);

        var now = DateTime.UtcNow;

        foreach (var notification in unread)
        {
            notification.IsRead = true;
            notification.ReadAt = now;
            await _notificationRepository.UpdateAsync(notification);
        }
    }
}