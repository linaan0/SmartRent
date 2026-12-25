using Domain.Dto;
using Service.Interface;

namespace Service.Implementation;

public class NullRealtimeNotifier : IRealtimeNotifier
{
    public Task MessageSentAsync(Guid recipientUserId, RealtimeMessageDto message) => Task.CompletedTask;

    public Task MessagesReadAsync(Guid recipientUserId, Guid conversationId) => Task.CompletedTask;

    public Task NotificationCreatedAsync(Guid recipientUserId, RealtimeNotificationDto notification) => Task.CompletedTask;
}