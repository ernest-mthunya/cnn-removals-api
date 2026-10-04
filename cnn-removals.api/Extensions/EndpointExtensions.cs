using Microsoft.AspNetCore.Mvc;
using cnn_removals.application.Interface;
using cnn_removals.application.Models;


namespace cnn_removals.api.Extensions;

public static class EndpointExtensions
{
    public static WebApplication MapApplicationEndpoints(this WebApplication app)
    {
        // Registration endpoint
        app.MapPost("/api/registration/register", async (
           [FromServices] IRegistrationService service,
           [FromBody] UserRequest request) =>
        {
            try
            {
                var user = await service.RegisterAsync(request);
                return Results.Created($"/api/users/{user.Id}", new
                {
                    user.Id,
                    user.FirstName,
                    user.LastName,
                    user.Username,
                    user.MobileNumber,
                    user.Province,
                    user.City,
                    user.CreatedAt
                });
            }
            catch (InvalidOperationException ex)
            {
                return Results.BadRequest(new { error = ex.Message });
            }
        });

        // Login endpoint
        app.MapPost("/api/auth/login", async (
            [FromServices] ILoginService loginService,
            [FromBody] LoginRequest request) =>
        {
            try
            {
                var response = await loginService.LoginAsync(request);
                return Results.Ok(response);
            }
            catch (UnauthorizedAccessException)
            {
                return Results.Unauthorized();
            }
        });

        // Create order endpoint
        app.MapPost("/api/orders/create", async (
            [FromServices] IOrderService orderService,
            [FromBody] OrderRequest request) =>
        {
            try
            {
                var order = await orderService.CreateOrderAsync(request);
                return Results.Created($"/api/orders/{order.Id}", new OrderResponse
                {
                    Id = order.Id,
                    UserId = order.UserId,
                    Description = order.Description,
                    PickupLocation = order.PickupLocation,
                    DeliveryLocation = order.DeliveryLocation,
                    Status = order.Status,
                    CreatedAt = order.CreatedAt,
                    UpdatedAt = order.UpdatedAt
                });
            }
            catch (Exception ex)
            {
                return Results.BadRequest(new { error = ex.Message });
            }
        });

        // Get order endpoint
        app.MapGet("/api/orders/{orderId}", async (
            [FromServices] IOrderService orderService,
            Guid orderId) =>
        {
            try
            {
                var order = await orderService.GetOrderAsync(orderId);
                return Results.Ok(new OrderResponse
                {
                    Id = order.Id,
                    UserId = order.UserId,
                    Description = order.Description,
                    PickupLocation = order.PickupLocation,
                    DeliveryLocation = order.DeliveryLocation,
                    Status = order.Status,
                    CreatedAt = order.CreatedAt,
                    UpdatedAt = order.UpdatedAt
                });
            }
            catch (InvalidOperationException ex)
            {
                return Results.NotFound(new { error = ex.Message });
            }
        });

        // Get user orders endpoint
        app.MapGet("/api/orders/user/{userId}", async (
            [FromServices] IOrderService orderService,
            Guid userId) =>
        {
            try
            {
                var orders = await orderService.GetUserOrdersAsync(userId);
                return Results.Ok(orders.Select(o => new OrderResponse
                {
                    Id = o.Id,
                    UserId = o.UserId,
                    Description = o.Description,
                    PickupLocation = o.PickupLocation,
                    DeliveryLocation = o.DeliveryLocation,
                    Status = o.Status,
                    CreatedAt = o.CreatedAt,
                    UpdatedAt = o.UpdatedAt
                }));
            }
            catch (Exception ex)
            {
                return Results.BadRequest(new { error = ex.Message });
            }
        });

        // Approve order endpoint
        app.MapPut("/api/orders/{orderId}/approve", async (
            [FromServices] IOrderService orderService,
            Guid orderId) =>
        {
            try
            {
                var order = await orderService.ApproveOrderAsync(orderId);
                return Results.Ok(new OrderResponse
                {
                    Id = order.Id,
                    UserId = order.UserId,
                    Description = order.Description,
                    PickupLocation = order.PickupLocation,
                    DeliveryLocation = order.DeliveryLocation,
                    Status = order.Status,
                    CreatedAt = order.CreatedAt,
                    UpdatedAt = order.UpdatedAt
                });
            }
            catch (InvalidOperationException ex)
            {
                return Results.BadRequest(new { error = ex.Message });
            }
        });

        // Reject/Decline order endpoint
        app.MapPut("/api/orders/{orderId}/reject", async (
            [FromServices] IOrderService orderService,
            Guid orderId) =>
        {
            try
            {
                var order = await orderService.RejectOrderAsync(orderId);
                return Results.Ok(new OrderResponse
                {
                    Id = order.Id,
                    UserId = order.UserId,
                    Description = order.Description,
                    PickupLocation = order.PickupLocation,
                    DeliveryLocation = order.DeliveryLocation,
                    Status = order.Status,
                    CreatedAt = order.CreatedAt,
                    UpdatedAt = order.UpdatedAt
                });
            }
            catch (InvalidOperationException ex)
            {
                return Results.BadRequest(new { error = ex.Message });
            }
        });

        return app;
    }
}
