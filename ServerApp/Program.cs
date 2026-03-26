using Microsoft.AspNetCore.Builder;
using Microsoft.Extensions.DependencyInjection;
using System;

var builder = WebApplication.CreateBuilder(args);

// Activity 2: Resolve CORS errors by allowing the front-end to communicate with the back-end
builder.Services.AddCors(options =>
{
    options.AddPolicy("AllowAll", policy =>
        policy.AllowAnyOrigin()
              .AllowAnyMethod()
              .AllowAnyHeader());
});

// Activity 4: Optimize performance by adding Output Caching to reduce server load
builder.Services.AddOutputCache();

var app = builder.Build();

app.UseCors("AllowAll");
app.UseOutputCache();

// Activity 2 & 3: Updated route to /api/productlist and implemented structured JSON with nested Categories
app.MapGet("/api/productlist", () =>
{
    return new[]
    {
        new
        {
            Id = 1,
            Name = "Laptop",
            Price = 1200.50,
            Stock = 25,
            Category = new { Id = 101, Name = "Electronics" }
        },
        new
        {
            Id = 2,
            Name = "Headphones",
            Price = 50.00,
            Stock = 100,
            Category = new { Id = 102, Name = "Accessories" }
        }
    };
}).CacheOutput(c => c.Expire(TimeSpan.FromMinutes(5))); // Activity 4: Cache the response for 5 minutes

app.Run();