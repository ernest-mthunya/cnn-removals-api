using System;
using System.Collections.Generic;
using System.Text;

namespace cnn_removals.application.Models
{
    public class OrderRequest
    {
        public Guid UserId { get; set; }
        public string Description { get; set; } = null!;
        public string PickupLocation { get; set; } = null!;

        public string DeliveryLocation { get; set; } = null!;
    }
}
