using Domain.Dto;
using Domain.Entities;
using Domain.Enums;
using Microsoft.Extensions.Logging;
using Repository.Interface;
using Service.Interface;

namespace Service.Implementation;

public class MessageService : IMessageService
{
    private const int MaxContentLength = 2000;

    private readonly IRepository<Message> _messageRepository;
    private readonly IRepository<Conversation> _conversationRepository;
    private readonly IConversationService _conversationService;
    private readonly INotificationService _notificationService;
    private readonly IRealtimeNotifier _realtimeNotifier;
    private readonly ILogger<MessageService> _logger;

    public MessageService(
        IRepository<Message> messageRepository,
        IRepository<Conversation> conversationRepository,
        IConversationService conversationService,
        INotificationService notificationService,
        IRealtimeNotifier realtimeNotifier,
        ILogger<MessageService> logger)
    {
        _messageRepository = messageRepository;
        _conversationRepository = conversationRepository;
        _conversationService = conversationService;
        _notificationService = notificationService;
        _realtimeNotifier = realtimeNotifier;
        _logger = logger;
    }

    public async Task<Message> SendAsync(Guid conversationId, Guid senderId, string content)
    {
        if (string.IsNullOrWhiteSpace(content))
        {
            throw new ArgumentException("Message content cannot be empty");
        }

        content = content.Trim();
        if (content.Length > MaxContentLength)
        {
            throw new ArgumentException($"Message content cannot be longer than {MaxContentLength} characters");
        }

        // Samo ucesnik moze da pisuva
        var conversation = await _conversationService.GetByIdNotNullAsync(conversationId, senderId);

        var message = await _messageRepository.InsertAsync(new Message
        {
            Id = Guid.NewGuid(),
            ConversationId = conversationId,
            SenderId = senderId,
            Content = content,
            SentAt = DateTime.UtcNow,
            Status = MessageStatus.Sent
        });

        var tracked = await _conversationRepository.Get(selector: x => x, predicate: x => x.Id == conversationId);
        if (tracked != null)
        {
            tracked.LastMessageAt = message.SentAt;
            await _conversationRepository.UpdateAsync(tracked);
        }

        var dto = new RealtimeMessageDto(message.Id, message.ConversationId, message.SenderId, message.Content, message.SentAt);

        foreach (var recipientId in conversation.Participants.Where(p => p.UserId != senderId).Select(p => p.UserId))
        {
            // Izvestuvanje i real time se sporedni, porakata e vekje zacuvana
            try
            {
                await _notificationService.CreateAsync(
                    recipientId,
                    NotificationType.NewMessage,
                    "New Message",
                    content.Length > 100 ? content[..100] + "..." : content,
                    conversationId,
                    "Conversation");

                await _realtimeNotifier.MessageSentAsync(recipientId, dto);
            }
            catch (Exception ex)
            {
                _logger.LogWarning(ex, "Notifying user {UserId} about message {MessageId} failed", recipientId, message.Id);
            }
        }

        return message;
    }

    public async Task<PaginatedResult<Message>> GetPagedByConversationAsync(
        Guid conversationId, Guid userId, int pageNumber, int pageSize)
    {
        await _conversationService.GetByIdNotNullAsync(conversationId, userId);

        return await _messageRepository.GetAllPagedAsync(
            selector: x => x,
            pageNumber: pageNumber,
            pageSize: pageSize,
            predicate: x => x.ConversationId == conversationId,
            orderBy: q => q.OrderByDescending(x => x.SentAt),
            asNoTracking: true);
    }
}