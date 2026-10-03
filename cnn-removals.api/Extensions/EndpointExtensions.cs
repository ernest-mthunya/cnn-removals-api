using Microsoft.AspNetCore.Mvc;
using cnn_removals.application.Interface;
using cnn_removals.application.Models;


namespace cnn_removals.api.Extensions;

public static class EndpointExtensions
{
    public static WebApplication MapApplicationEndpoints(this WebApplication app)
    {
        app.MapPost("/api/registration/register", async (
           [FromServices] IRegistrationService service,
           [FromBody] UserRequest request) =>
        {
            var user = await service.RegisterAsync(request);

            return Results.Created($"/api/users/{user.Id}", user);
        });

        app.MapPost("/api/quotes/create-order", async (
            [FromServices] IQuoteService service,
           [FromBody] OrderRequest request) =>
        {
            var order = await service.CreateOrderAsync(request);

            return Results.Created($"/api/orders/{order.Id}", order);
        });

        return app;
    }
}
