using cnn_removals.application.Interface;
using cnn_removals.application.Models;
using cnn_removals.application.Services;
using cnn_removals.domain.Entities;
using cnn_removals.domain.Enum;
using Moq;
using Xunit;

namespace cnn_removals.tests.Unit
{
    public class OrderServiceTests
    {
        private readonly Mock<IUnitOfWork> _mockUnitOfWork;
        private readonly QuoteService _orderService;

        public OrderServiceTests()
        {
            _mockUnitOfWork = new Mock<IUnitOfWork>();
            _orderService = new QuoteService(_mockUnitOfWork.Object);
        }

        [Fact]
        public async Task CreateOrderAsync_WithValidRequest_CreatesNewOrder()
        {
            // Arrange
            var userId = Guid.NewGuid();
            var orderRequest = new OrderRequest
            {
                UserId = userId,
                Description = "Move furniture",
                PickupLocation = "123 Main St",
                DeliveryLocation = "456 Oak Ave"
            };

            var mockRepository = new Mock<IRepository<OrderEntity>>();
            _mockUnitOfWork.Setup(u => u.Orders).Returns(mockRepository.Object);

            // Act
            var result = await _orderService.CreateOrderAsync(orderRequest);

            // Assert
            Assert.NotNull(result);
            Assert.Equal(userId, result.UserId);
            Assert.Equal("Move furniture", result.Description);
            Assert.Equal(OrderStatus.Pending, result.Status);

            mockRepository.Verify(r => r.AddAsync(It.IsAny<OrderEntity>()), Times.Once);
            _mockUnitOfWork.Verify(u => u.SaveChangesAsync(), Times.Once);
        }

        [Fact]
        public async Task GetOrderAsync_WithValidOrderId_ReturnsOrder()
        {
            // Arrange
            var orderId = Guid.NewGuid();
            var order = new OrderEntity
            {
                Id = orderId,
                UserId = Guid.NewGuid(),
                Description = "Move furniture",
                PickupLocation = "123 Main St",
                DeliveryLocation = "456 Oak Ave",
                Status = OrderStatus.Pending
            };

            var mockRepository = new Mock<IRepository<OrderEntity>>();
            _mockUnitOfWork.Setup(u => u.Orders).Returns(mockRepository.Object);
            mockRepository.Setup(r => r.GetByIdAsync(orderId)).ReturnsAsync(order);

            // Act
            var result = await _orderService.GetOrderAsync(orderId);

            // Assert
            Assert.NotNull(result);
            Assert.Equal(orderId, result.Id);
            Assert.Equal("Move furniture", result.Description);
        }

        [Fact]
        public async Task GetOrderAsync_WithInvalidOrderId_ThrowsException()
        {
            // Arrange
            var orderId = Guid.NewGuid();

            var mockRepository = new Mock<IRepository<OrderEntity>>();
            _mockUnitOfWork.Setup(u => u.Orders).Returns(mockRepository.Object);
            mockRepository.Setup(r => r.GetByIdAsync(orderId)).ReturnsAsync((OrderEntity)null);

            // Act & Assert
            await Assert.ThrowsAsync<InvalidOperationException>(
                async () => await _orderService.GetOrderAsync(orderId)
            );
        }

        [Fact]
        public async Task GetUserOrdersAsync_ReturnsOnlyUserOrders()
        {
            // Arrange
            var userId = Guid.NewGuid();
            var orders = new List<OrderEntity>
            {
                new OrderEntity { Id = Guid.NewGuid(), UserId = userId, Description = "Order 1" },
                new OrderEntity { Id = Guid.NewGuid(), UserId = Guid.NewGuid(), Description = "Order 2" },
                new OrderEntity { Id = Guid.NewGuid(), UserId = userId, Description = "Order 3" }
            };

            var mockRepository = new Mock<IRepository<OrderEntity>>();
            _mockUnitOfWork.Setup(u => u.Orders).Returns(mockRepository.Object);
            mockRepository.Setup(r => r.GetAllAsync()).ReturnsAsync(orders);

            // Act
            var result = await _orderService.GetUserOrdersAsync(userId);

            // Assert
            Assert.Equal(2, result.Count);
            Assert.All(result, order => Assert.Equal(userId, order.UserId));
        }

        [Fact]
        public async Task ApproveOrderAsync_WithPendingOrder_ChangesStatusToApproved()
        {
            // Arrange
            var orderId = Guid.NewGuid();
            var order = new OrderEntity
            {
                Id = orderId,
                UserId = Guid.NewGuid(),
                Description = "Move furniture",
                Status = OrderStatus.Pending,
                UpdatedAt = null
            };

            var mockRepository = new Mock<IRepository<OrderEntity>>();
            _mockUnitOfWork.Setup(u => u.Orders).Returns(mockRepository.Object);
            mockRepository.Setup(r => r.GetByIdAsync(orderId)).ReturnsAsync(order);

            var beforeTime = DateTime.UtcNow;

            // Act
            var result = await _orderService.ApproveOrderAsync(orderId);

            var afterTime = DateTime.UtcNow;

            // Assert
            Assert.Equal(OrderStatus.Approved, result.Status);
            Assert.NotNull(result.UpdatedAt);
            Assert.True(result.UpdatedAt >= beforeTime && result.UpdatedAt <= afterTime);
            _mockUnitOfWork.Verify(u => u.SaveChangesAsync(), Times.Once);
        }

        [Fact]
        public async Task ApproveOrderAsync_WithNonPendingOrder_ThrowsException()
        {
            // Arrange
            var orderId = Guid.NewGuid();
            var order = new OrderEntity
            {
                Id = orderId,
                UserId = Guid.NewGuid(),
                Description = "Move furniture",
                Status = OrderStatus.Approved
            };

            var mockRepository = new Mock<IRepository<OrderEntity>>();
            _mockUnitOfWork.Setup(u => u.Orders).Returns(mockRepository.Object);
            mockRepository.Setup(r => r.GetByIdAsync(orderId)).ReturnsAsync(order);

            // Act & Assert
            await Assert.ThrowsAsync<InvalidOperationException>(
                async () => await _orderService.ApproveOrderAsync(orderId)
            );

            _mockUnitOfWork.Verify(u => u.SaveChangesAsync(), Times.Never);
        }

        [Fact]
        public async Task RejectOrderAsync_WithPendingOrder_ChangesStatusToRejected()
        {
            // Arrange
            var orderId = Guid.NewGuid();
            var order = new OrderEntity
            {
                Id = orderId,
                UserId = Guid.NewGuid(),
                Description = "Move furniture",
                Status = OrderStatus.Pending,
                UpdatedAt = null
            };

            var mockRepository = new Mock<IRepository<OrderEntity>>();
            _mockUnitOfWork.Setup(u => u.Orders).Returns(mockRepository.Object);
            mockRepository.Setup(r => r.GetByIdAsync(orderId)).ReturnsAsync(order);

            // Act
            var result = await _orderService.RejectOrderAsync(orderId);

            // Assert
            Assert.Equal(OrderStatus.Rejected, result.Status);
            Assert.NotNull(result.UpdatedAt);
            _mockUnitOfWork.Verify(u => u.SaveChangesAsync(), Times.Once);
        }

        [Fact]
        public async Task RejectOrderAsync_WithNonPendingOrder_ThrowsException()
        {
            // Arrange
            var orderId = Guid.NewGuid();
            var order = new OrderEntity
            {
                Id = orderId,
                UserId = Guid.NewGuid(),
                Description = "Move furniture",
                Status = OrderStatus.Rejected
            };

            var mockRepository = new Mock<IRepository<OrderEntity>>();
            _mockUnitOfWork.Setup(u => u.Orders).Returns(mockRepository.Object);
            mockRepository.Setup(r => r.GetByIdAsync(orderId)).ReturnsAsync(order);

            // Act & Assert
            await Assert.ThrowsAsync<InvalidOperationException>(
                async () => await _orderService.RejectOrderAsync(orderId)
            );

            _mockUnitOfWork.Verify(u => u.SaveChangesAsync(), Times.Never);
        }

        [Fact]
        public async Task CreateOrderAsync_SetsStatusToPending()
        {
            // Arrange
            var orderRequest = new OrderRequest
            {
                UserId = Guid.NewGuid(),
                Description = "Move furniture",
                PickupLocation = "123 Main St",
                DeliveryLocation = "456 Oak Ave"
            };

            var mockRepository = new Mock<IRepository<OrderEntity>>();
            _mockUnitOfWork.Setup(u => u.Orders).Returns(mockRepository.Object);

            // Act
            var result = await _orderService.CreateOrderAsync(orderRequest);

            // Assert
            Assert.Equal(OrderStatus.Pending, result.Status);
        }
    }
}
