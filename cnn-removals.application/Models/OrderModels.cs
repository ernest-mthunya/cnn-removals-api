using cnn_removals.domain.Enum;
using System;
using System.Collections.Generic;
using System.Text;

namespace cnn_removals.application.Models
{
    public class UpdateOrderStatusRequest
    {
        public Guid OrderId { get; set; }
        public OrderStatus Status { get; set; }
    }

    public class OrderResponse
    {
        public Guid Id { get; set; }
        public Guid UserId { get; set; }
        public string Description { get; set; } = null!;
        public string PickupLocation { get; set; } = null!;
        public string DeliveryLocation { get; set; } = null!;
        public OrderStatus Status { get; set; }
        public DateTime CreatedAt { get; set; }
        public DateTime? UpdatedAt { get; set; }
    }
}
