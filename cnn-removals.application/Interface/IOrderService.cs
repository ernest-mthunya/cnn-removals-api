using cnn_removals.application.Models;
using cnn_removals.domain.Entities;
using System;
using System.Collections.Generic;
using System.Text;
using System.Threading.Tasks;

namespace cnn_removals.application.Interface
{
    public interface IOrderService
    {
        /// <summary>
        /// Creates a new order
        /// </summary>
        Task<OrderEntity> CreateOrderAsync(OrderRequest request);

        /// <summary>
        /// Gets an order by ID
        /// </summary>
        Task<OrderEntity> GetOrderAsync(Guid orderId);

        /// <summary>
        /// Gets all orders for a specific user
        /// </summary>
        Task<List<OrderEntity>> GetUserOrdersAsync(Guid userId);

        /// <summary>
        /// Approves a pending order
        /// </summary>
        Task<OrderEntity> ApproveOrderAsync(Guid orderId);

        /// <summary>
        /// Rejects a pending order
        /// </summary>
        Task<OrderEntity> RejectOrderAsync(Guid orderId);
    }
}
