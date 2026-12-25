using Domain.Entities;

namespace Web.Extensions;

public static class ConversationExtensions
{
    public static ConversationResponse ToResponse(this Conversation c) =>
        new(c.Id, c.ListingId, c.CreatedAt, c.LastMessageAt, c.Participants.Select(p => p.UserId).ToList());

    public static MessageResponse ToResponse(this Message m) =>
        new(m.Id, m.ConversationId, m.SenderId, m.Content, m.SentAt, m.Status.ToString());
}