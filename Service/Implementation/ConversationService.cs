using Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Repository.Interface;
using Service.Interface;

namespace Service.Implementation;

public class ConversationService : IConversationService
{
    private readonly IRepository<Conversation> _conversationRepository;
    private readonly IRepository<ConversationParticipant> _participantRepository;
    private readonly IRepository<Message> _messageRepository;

    public ConversationService(
        IRepository<Conversation> conversationRepository,
        IRepository<ConversationParticipant> participantRepository,
        IRepository<Message> messageRepository)
    {
        _conversationRepository = conversationRepository;
        _participantRepository = participantRepository;
        _messageRepository = messageRepository;
    }

    public async Task<Conversation> GetOrCreateAsync(Guid currentUserId, Guid otherUserId, Guid? listingId)
    {
        if (currentUserId == otherUserId)
        {
            throw new InvalidOperationException("Cannot start a conversation with yourself");
        }

        // Postoecki razgovor
        var existing = await _conversationRepository.Get(
            selector: x => x,
            predicate: x => x.ListingId == listingId
                            && x.Participants.Any(p => p.UserId == currentUserId)
                            && x.Participants.Any(p => p.UserId == otherUserId),
            include: q => q.Include(x => x.Participants));

        if (existing != null)
        {
            return existing;
        }

        var conversation = new Conversation
        {
            Id = Guid.NewGuid(),
            ListingId = listingId,
            CreatedAt = DateTime.UtcNow,
            Participants = new List<ConversationParticipant>
            {
                new() { Id = Guid.NewGuid(), UserId = currentUserId, JoinedAt = DateTime.UtcNow },
                new() { Id = Guid.NewGuid(), UserId = otherUserId, JoinedAt = DateTime.UtcNow }
            }
        };

        return await _conversationRepository.InsertAsync(conversation);
    }

    public async Task<PaginatedResult<Conversation>> GetPagedForUserAsync(Guid userId, int pageNumber, int pageSize)
    {
        return await _conversationRepository.GetAllPagedAsync(
            selector: x => x,
            pageNumber: pageNumber,
            pageSize: pageSize,
            predicate: x => x.Participants.Any(p => p.UserId == userId),
            orderBy: q => q.OrderByDescending(x => x.LastMessageAt ?? x.CreatedAt),
            include: q => q.Include(x => x.Participants),
            asNoTracking: true);
    }

    public async Task<Conversation> GetByIdNotNullAsync(Guid conversationId, Guid userId)
    {
        // ist odgovor za ne postoi ili ne si ucesnik
        var conversation = await _conversationRepository.Get(
            selector: x => x,
            predicate: x => x.Id == conversationId && x.Participants.Any(p => p.UserId == userId),
            include: q => q.Include(x => x.Participants));

        if (conversation == null)
        {
            throw new InvalidOperationException($"Conversation with id {conversationId} not found");
        }

        return conversation;
    }

    public async Task<bool> IsParticipantAsync(Guid conversationId, Guid userId)
    {
        var id = await _participantRepository.Get(
            selector: x => (Guid?)x.Id,
            predicate: x => x.ConversationId == conversationId && x.UserId == userId);

        return id != null;
    }

    public async Task MarkAsReadAsync(Guid conversationId, Guid userId)
    {
        var participant = await _participantRepository.Get(
            selector: x => x,
            predicate: x => x.ConversationId == conversationId && x.UserId == userId);

        if (participant == null)
        {
            throw new InvalidOperationException($"Conversation with id {conversationId} not found");
        }

        participant.LastReadAt = DateTime.UtcNow;
        await _participantRepository.UpdateAsync(participant);
    }

    public async Task<int> GetUnreadCountAsync(Guid conversationId, Guid userId)
    {
        var participant = await _participantRepository.Get(
            selector: x => x,
            predicate: x => x.ConversationId == conversationId && x.UserId == userId);

        if (participant == null)
        {
            throw new InvalidOperationException($"Conversation with id {conversationId} not found");
        }

        var lastRead = participant.LastReadAt;
        var ids = await _messageRepository.GetAllAsync(
            selector: x => x.Id,
            predicate: x => x.ConversationId == conversationId
                            && x.SenderId != userId
                            && (lastRead == null || x.SentAt > lastRead));

        return ids.Count();
    }
}