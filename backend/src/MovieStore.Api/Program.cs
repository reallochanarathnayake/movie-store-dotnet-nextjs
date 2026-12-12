using MovieStore.Api.Extensions;
using MovieStore.Application;
using MovieStore.Persistence;
using Scalar.AspNetCore;

// args means command line arguments
// as a example dotnet run --envirnment Development
var builder = WebApplication.CreateBuilder(args);

// Register authentication & authorization based services
builder.Services.AddAuth(builder.Configuration);

// Register API-layer services including:
// HttpContextAccesser
// CurrentUser
// Mediator with behaviors
// Global Exception Handler
builder.Services.AddApiServices();

// Register persistence services, including:
// DbContext
// Repository registrations
builder.Services.AddPersistence(builder.Configuration.GetConnectionString("DefaultConnection"));

// Register Application services, including:
// Fluent validation
builder.Services.AddApplication();

builder.Services.AddOpenApi();

var app = builder.Build();

app.UseExceptionHandler();

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
    app.MapScalarApiReference();
}

app.UseHttpsRedirection();

app.UseAuthentication();
app.UseAuthorization();

// Map Application Endpoints, Including:
// Movie Endpoints
// User Endpoints
app.MapEndpoints();

app.Run();
