using cnn_removals.api.Services;
using cnn_removals.api.Models;
using cnn_removals.api.Extensions;

var builder = WebApplication.CreateBuilder(args);

// Add services
builder.Services.AddApplicationServices(builder.Configuration);

var app = builder.Build();

if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
}

app.UseHttpsRedirection();

app.MapApplicationEndpoints();

app.Run();

