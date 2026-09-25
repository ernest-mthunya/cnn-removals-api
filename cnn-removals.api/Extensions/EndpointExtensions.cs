using cnn_removals.api.Models;
using CnnRemovals.Application.Services;


namespace cnn_removals.api.Extensions;

public static class EndpointExtensions
{
    public static WebApplication MapApplicationEndpoints(this WebApplication app)
    {
        // Registration endpoint
        app.MapPost("/api/registration/register", async (IRegistrationService service, UserRegistrationRequest request) =>
        {
            var user = await service.RegisterAsync(request.FirstName, request.LastName, request.Username, request.Password, request.MobileNumber, request.Province, request.City);
            return Results.Created($"/api/users/{user.Id}", user);
        })
        .WithName("RegisterUser")
        .WithOpenApi();

        // Quote endpoint
        app.MapPost("/api/quotes/create-order", async (IQuoteService service, OrderRequest request) =>
        {
            var order = await service.CreateOrderAsync(request.UserId, request.Description, request.ItemType, request.QuotedPrice);
            return Results.Created($"/api/orders/{order.Id}", order);
        })
        .WithName("CreateOrder")
        .WithOpenApi();

        return app;
    }
}
