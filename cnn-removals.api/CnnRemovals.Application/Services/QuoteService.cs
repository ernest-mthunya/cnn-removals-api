using CnnRemovals.Domain.Entities;

namespace CnnRemovals.Application.Services;

public interface IQuoteService
{
    Task<OrderEntity> CreateOrderAsync(Guid userId, string description, string itemType, decimal quotedPrice);
}

public class QuoteService : IQuoteService
{
    private readonly List<OrderEntity> _orders = new();

    public Task<OrderEntity> CreateOrderAsync(Guid userId, string description, string itemType, decimal quotedPrice)
    {
        var order = new OrderEntity
        {
            UserId = userId,
            Description = description,
            ItemType = itemType,
            QuotedPrice = quotedPrice,
            Status = OrderStatus.Pending
        };

        _orders.Add(order);
        return Task.FromResult(order);
    }
}
