namespace CnnRemovals.Domain.Entities;

public class OrderEntity
{
    public Guid Id { get; set; } = Guid.NewGuid();

    public Guid UserId { get; set; }

    public string Description { get; set; } = null!;

    public string ItemType { get; set; } = null!;

    public decimal QuotedPrice { get; set; }

    public OrderStatus Status { get; set; } = OrderStatus.Pending;

    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

    public DateTime? UpdatedAt { get; set; }
}

public enum OrderStatus
{
    Pending = 0,
    Approved = 1,
    Rejected = 2,
    Completed = 3
}
