using cnn_removals.application.Interface;
using cnn_removals.application.Models;
using cnn_removals.domain.Entities;
using cnn_removals.domain.Enum;
using System;
using System.Collections.Generic;
using System.Text;

namespace cnn_removals.application.Services
{
    public class QuoteService : IQuoteService
    {
        public Task<OrderEntity> CreateOrderAsync(OrderRequest request)
        {
            var order = new OrderEntity
            {
                UserId = request.UserId,
                Description = request.Description,
                PickupLocation = request.PickupLocation,
                DeliveryLocation = request.DeliveryLocation,
                Status = OrderStatus.Pending
            };
            return Task.FromResult(order);
        }
    }
}
