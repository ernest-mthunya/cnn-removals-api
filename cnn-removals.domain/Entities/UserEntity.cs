using System;
using System.Collections.Generic;
using System.Text;

namespace cnn_removals.domain.Entities
{
    public class UserEntity
    {
        public Guid Id { get; set; } = Guid.NewGuid();

        public string FirstName { get; set; } = null!;

        public string LastName { get; set; } = null!;

        public string Username { get; set; } = null!;

        public string Password { get; set; } = null!;

        public string MobileNumber { get; set; } = null!;

        public string Province { get; set; } = "Western Cape";

        public string City { get; set; } = "Cape Town";

        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

        // Navigation property
        public ICollection<OrderEntity> Orders { get; set; } = new List<OrderEntity>();
    }
}
