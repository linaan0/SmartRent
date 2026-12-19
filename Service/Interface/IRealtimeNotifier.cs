using Domain.Dto;

namespace Service.Interface;

public interface IRealtimeNotifier
{
    Task MessageSentAsync(Guid recipientUserId, RealtimeMessageDto message);
    Task MessagesReadAsync(Guid recipientUserId, Guid conversationId);
    Task NotificationCreatedAsync(Guid recipientUserId, RealtimeNotificationDto notification);
}