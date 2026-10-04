using cnn_removals.domain.Enum;
using System;
using System.Collections.Generic;
using System.Text;

namespace cnn_removals.domain.Entities
{
    public class OrderEntity
    {
        public Guid Id { get; set; } = Guid.NewGuid();

        public Guid UserId { get; set; }

        public string Description { get; set; } = null!;

        public string PickupLocation { get; set; } = null!;

        public string DeliveryLocation { get; set; } = null!;

        public OrderStatus Status { get; set; } = OrderStatus.Pending;

        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

        public DateTime? UpdatedAt { get; set; }

        // Navigation property
        public UserEntity User { get; set; } = null!;
    }
}
