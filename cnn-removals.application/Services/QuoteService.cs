using cnn_removals.application.Interface;
using cnn_removals.application.Models;
using cnn_removals.domain.Entities;
using cnn_removals.domain.Enum;
using System;
using System.Collections.Generic;
using System.Text;

namespace cnn_removals.application.Services
{
    public class QuoteService : IQuoteService, IOrderService
    {
        private readonly IUnitOfWork _unitOfWork;

        public QuoteService(IUnitOfWork unitOfWork)
        {
            _unitOfWork = unitOfWork;
        }

        public async Task<OrderEntity> CreateOrderAsync(OrderRequest request)
        {
            var order = new OrderEntity
            {
                UserId = request.UserId,
                Description = request.Description,
                PickupLocation = request.PickupLocation,
                DeliveryLocation = request.DeliveryLocation,
                Status = OrderStatus.Pending,
                CreatedAt = DateTime.UtcNow
            };

            await _unitOfWork.Orders.AddAsync(order);
            await _unitOfWork.SaveChangesAsync();

            return order;
        }

        public async Task<OrderEntity> GetOrderAsync(Guid orderId)
        {
            var order = await _unitOfWork.Orders.GetByIdAsync(orderId);
            if (order == null)
                throw new InvalidOperationException($"Order with ID {orderId} not found");
            return order;
        }

        public async Task<List<OrderEntity>> GetUserOrdersAsync(Guid userId)
        {
            var orders = await _unitOfWork.Orders.GetAllAsync();
            return orders.Where(o => o.UserId == userId).ToList();
        }

        public async Task<OrderEntity> ApproveOrderAsync(Guid orderId)
        {
            var order = await GetOrderAsync(orderId);

            if (order.Status != OrderStatus.Pending)
                throw new InvalidOperationException($"Only pending orders can be approved. Current status: {order.Status}");

            order.Status = OrderStatus.Approved;
            order.UpdatedAt = DateTime.UtcNow;

            await _unitOfWork.SaveChangesAsync();
            return order;
        }

        public async Task<OrderEntity> RejectOrderAsync(Guid orderId)
        {
            var order = await GetOrderAsync(orderId);

            if (order.Status != OrderStatus.Pending)
                throw new InvalidOperationException($"Only pending orders can be rejected. Current status: {order.Status}");

            order.Status = OrderStatus.Rejected;
            order.UpdatedAt = DateTime.UtcNow;

            await _unitOfWork.SaveChangesAsync();
            return order;
        }
    }
}
