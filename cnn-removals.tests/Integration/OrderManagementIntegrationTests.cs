using cnn_removals.application.Interface;
using cnn_removals.application.Models;
using cnn_removals.application.Services;
using cnn_removals.domain.Entities;
using cnn_removals.domain.Enum;
using cnn_removals.infrastucture.Repository;
using Xunit;

namespace cnn_removals.tests.Integration
{
    public class OrderManagementIntegrationTests : IClassFixture<DatabaseFixture>
    {
        private readonly DatabaseFixture _fixture;

        public OrderManagementIntegrationTests(DatabaseFixture fixture)
        {
            _fixture = fixture;
            _fixture.ResetDatabase();
        }

        private async Task<UserEntity> CreateTestUser(string username = "testuser")
        {
            var user = new UserEntity
            {
                Id = Guid.NewGuid(),
                FirstName = "Test",
                LastName = "User",
                Username = username,
                Password = "hashed_password",
                MobileNumber = "0712345678",
                Province = "Western Cape",
                City = "Cape Town"
            };

            _fixture.Context.Users.Add(user);
            await _fixture.Context.SaveChangesAsync();
            return user;
        }

        [Fact]
        public async Task CreateOrder_WithValidRequest_SavesOrderToDatabase()
        {
            // Arrange
            var user = await CreateTestUser();
            var orderRequest = new OrderRequest
            {
                UserId = user.Id,
                Description = "Move furniture",
                PickupLocation = "123 Main St",
                DeliveryLocation = "456 Oak Ave"
            };

            var unitOfWork = new UnitOfWork(_fixture.Context);
            var orderService = new QuoteService(unitOfWork);

            // Act
            var result = await orderService.CreateOrderAsync(orderRequest);
            var orderFromDb = await _fixture.Context.Orders.FindAsync(result.Id);

            // Assert
            Assert.NotNull(orderFromDb);
            Assert.Equal(user.Id, orderFromDb.UserId);
            Assert.Equal("Move furniture", orderFromDb.Description);
            Assert.Equal(OrderStatus.Pending, orderFromDb.Status);
        }

        [Fact]
        public async Task GetUserOrders_ReturnsAllOrdersForUser()
        {
            // Arrange
            var user1 = await CreateTestUser("user1");
            var user2 = await CreateTestUser("user2");

            var orders = new List<OrderEntity>
            {
                new OrderEntity
                {
                    Id = Guid.NewGuid(),
                    UserId = user1.Id,
                    Description = "Order 1",
                    PickupLocation = "Loc1",
                    DeliveryLocation = "Loc2",
                    Status = OrderStatus.Pending
                },
                new OrderEntity
                {
                    Id = Guid.NewGuid(),
                    UserId = user1.Id,
                    Description = "Order 2",
                    PickupLocation = "Loc3",
                    DeliveryLocation = "Loc4",
                    Status = OrderStatus.Pending
                },
                new OrderEntity
                {
                    Id = Guid.NewGuid(),
                    UserId = user2.Id,
                    Description = "Order 3",
                    PickupLocation = "Loc5",
                    DeliveryLocation = "Loc6",
                    Status = OrderStatus.Pending
                }
            };

            foreach (var order in orders)
            {
                _fixture.Context.Orders.Add(order);
            }
            await _fixture.Context.SaveChangesAsync();

            var unitOfWork = new UnitOfWork(_fixture.Context);
            var orderService = new QuoteService(unitOfWork);

            // Act
            var user1Orders = await orderService.GetUserOrdersAsync(user1.Id);
            var user2Orders = await orderService.GetUserOrdersAsync(user2.Id);

            // Assert
            Assert.Equal(2, user1Orders.Count);
            Assert.Single(user2Orders);
            Assert.All(user1Orders, order => Assert.Equal(user1.Id, order.UserId));
        }

        [Fact]
        public async Task ApproveOrder_ChangesStatusFromPendingToApproved()
        {
            // Arrange
            var user = await CreateTestUser();
            var order = new OrderEntity
            {
                Id = Guid.NewGuid(),
                UserId = user.Id,
                Description = "Move furniture",
                PickupLocation = "Loc1",
                DeliveryLocation = "Loc2",
                Status = OrderStatus.Pending
            };

            _fixture.Context.Orders.Add(order);
            await _fixture.Context.SaveChangesAsync();

            var unitOfWork = new UnitOfWork(_fixture.Context);
            var orderService = new QuoteService(unitOfWork);

            // Act
            var result = await orderService.ApproveOrderAsync(order.Id);
            var orderFromDb = await _fixture.Context.Orders.FindAsync(order.Id);

            // Assert
            Assert.Equal(OrderStatus.Approved, result.Status);
            Assert.Equal(OrderStatus.Approved, orderFromDb.Status);
            Assert.NotNull(orderFromDb.UpdatedAt);
        }

        [Fact]
        public async Task RejectOrder_ChangesStatusFromPendingToRejected()
        {
            // Arrange
            var user = await CreateTestUser();
            var order = new OrderEntity
            {
                Id = Guid.NewGuid(),
                UserId = user.Id,
                Description = "Move furniture",
                PickupLocation = "Loc1",
                DeliveryLocation = "Loc2",
                Status = OrderStatus.Pending
            };

            _fixture.Context.Orders.Add(order);
            await _fixture.Context.SaveChangesAsync();

            var unitOfWork = new UnitOfWork(_fixture.Context);
            var orderService = new QuoteService(unitOfWork);

            // Act
            var result = await orderService.RejectOrderAsync(order.Id);
            var orderFromDb = await _fixture.Context.Orders.FindAsync(order.Id);

            // Assert
            Assert.Equal(OrderStatus.Rejected, result.Status);
            Assert.Equal(OrderStatus.Rejected, orderFromDb.Status);
            Assert.NotNull(orderFromDb.UpdatedAt);
        }

        [Fact]
        public async Task ApproveNonPendingOrder_ThrowsException()
        {
            // Arrange
            var user = await CreateTestUser();
            var order = new OrderEntity
            {
                Id = Guid.NewGuid(),
                UserId = user.Id,
                Description = "Move furniture",
                PickupLocation = "Loc1",
                DeliveryLocation = "Loc2",
                Status = OrderStatus.Approved // Already approved
            };

            _fixture.Context.Orders.Add(order);
            await _fixture.Context.SaveChangesAsync();

            var unitOfWork = new UnitOfWork(_fixture.Context);
            var orderService = new QuoteService(unitOfWork);

            // Act & Assert
            await Assert.ThrowsAsync<InvalidOperationException>(
                async () => await orderService.ApproveOrderAsync(order.Id)
            );
        }

        [Fact]
        public async Task RejectNonPendingOrder_ThrowsException()
        {
            // Arrange
            var user = await CreateTestUser();
            var order = new OrderEntity
            {
                Id = Guid.NewGuid(),
                UserId = user.Id,
                Description = "Move furniture",
                PickupLocation = "Loc1",
                DeliveryLocation = "Loc2",
                Status = OrderStatus.Rejected // Already rejected
            };

            _fixture.Context.Orders.Add(order);
            await _fixture.Context.SaveChangesAsync();

            var unitOfWork = new UnitOfWork(_fixture.Context);
            var orderService = new QuoteService(unitOfWork);

            // Act & Assert
            await Assert.ThrowsAsync<InvalidOperationException>(
                async () => await orderService.RejectOrderAsync(order.Id)
            );
        }

        [Fact]
        public async Task OrderStatusTransitions_ValidWorkflow()
        {
            // Arrange
            var user = await CreateTestUser();
            var orderRequest = new OrderRequest
            {
                UserId = user.Id,
                Description = "Move furniture",
                PickupLocation = "123 Main St",
                DeliveryLocation = "456 Oak Ave"
            };

            var unitOfWork = new UnitOfWork(_fixture.Context);
            var orderService = new QuoteService(unitOfWork);

            // Act - Create order (Pending)
            var order = await orderService.CreateOrderAsync(orderRequest);
            Assert.Equal(OrderStatus.Pending, order.Status);

            // Approve order
            var approvedOrder = await orderService.ApproveOrderAsync(order.Id);
            Assert.Equal(OrderStatus.Approved, approvedOrder.Status);

            // Verify order is still approved in database
            var orderFromDb = await _fixture.Context.Orders.FindAsync(order.Id);
            Assert.Equal(OrderStatus.Approved, orderFromDb.Status);

            // Assert - Cannot approve again
            await Assert.ThrowsAsync<InvalidOperationException>(
                async () => await orderService.ApproveOrderAsync(order.Id)
            );
        }

        [Fact]
        public async Task CreateMultipleOrders_SavesAllToDatabase()
        {
            // Arrange
            var user = await CreateTestUser();
            var orderRequests = new List<OrderRequest>
            {
                new OrderRequest
                {
                    UserId = user.Id,
                    Description = "Order 1",
                    PickupLocation = "Loc1",
                    DeliveryLocation = "Loc2"
                },
                new OrderRequest
                {
                    UserId = user.Id,
                    Description = "Order 2",
                    PickupLocation = "Loc3",
                    DeliveryLocation = "Loc4"
                }
            };

            var unitOfWork = new UnitOfWork(_fixture.Context);
            var orderService = new QuoteService(unitOfWork);

            // Act
            foreach (var request in orderRequests)
            {
                await orderService.CreateOrderAsync(request);
            }

            var userOrders = await orderService.GetUserOrdersAsync(user.Id);

            // Assert
            Assert.Equal(2, userOrders.Count);
        }
    }
}
