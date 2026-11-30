using MongoDB.Bson;
using Reviews.Domain.Common;
using Reviews.Domain.Exceptions;

namespace Reviews.Domain.Entities;

public sealed class Discussion : BaseEntity
{
    private readonly List<DiscussionMessage> _messages = new();

    public string ProductId { get; private set; } = "";
    public string Title { get; private set; } = "";
    public string AuthorId { get; private set; } = "";
    public ObjectId? ReviewId { get; private set; }
    public IReadOnlyCollection<DiscussionMessage> Messages => _messages.AsReadOnly();
    public bool IsClosed { get; private set; }

    private Discussion() { }

    public Discussion(string productId, string title, string authorId, ObjectId? reviewId = null)
    {
        if (string.IsNullOrWhiteSpace(productId) || string.IsNullOrWhiteSpace(title) || string.IsNullOrWhiteSpace(authorId))
            throw new DomainException("Discussion fields are required");
        ProductId = productId; Title = title; AuthorId = authorId; ReviewId = reviewId;
    }

    public void AddMessage(string authorId, string text)
    {
        if (IsClosed) throw new DomainException("Discussion is closed");
        _messages.Add(new DiscussionMessage(authorId, text));
        Touch();
    }

    public void Close() { IsClosed = true; Touch(); }
}

public sealed class DiscussionMessage
{
    private readonly List<DiscussionReply> _replies = new();
    public string AuthorId { get; private set; } = "";
    public string Text { get; private set; } = "";
    public DateTime CreatedAt { get; private set; } = DateTime.UtcNow;
    public IReadOnlyCollection<DiscussionReply> Replies => _replies.AsReadOnly();

    private DiscussionMessage() { }
    public DiscussionMessage(string authorId, string text)
    {
        if (string.IsNullOrWhiteSpace(authorId) || string.IsNullOrWhiteSpace(text))
            throw new DomainException("Message fields required");
        AuthorId = authorId; Text = text;
    }

    public void AddReply(string authorId, string text) => _replies.Add(new DiscussionReply(authorId, text));
}

public sealed class DiscussionReply
{
    public string AuthorId { get; private set; } = "";
    public string Text { get; private set; } = "";
    public DateTime CreatedAt { get; private set; } = DateTime.UtcNow;

    private DiscussionReply() { }
    public DiscussionReply(string authorId, string text)
    {
        if (string.IsNullOrWhiteSpace(authorId) || string.IsNullOrWhiteSpace(text))
            throw new DomainException("Reply fields required");
        AuthorId = authorId; Text = text;
    }
}
