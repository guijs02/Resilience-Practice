var builder = WebApplication.CreateBuilder(args);

// Add services to the container.
// Learn more about configuring OpenAPI at https://aka.ms/aspnet/openapi
builder.Services.AddOpenApi();

var app = builder.Build();

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
}

app.UseHttpsRedirection();



app.MapPost("api/payment", async (OrderRequest order) =>
{
    await Task.Delay(500); // Simulate some processing delay
    
    return Results.InternalServerError("Payment service unavailable");
    //return Results.Ok("Payment processed successfully");
})
.WithName("Payment");

app.Run();
public record OrderRequest(string Product, decimal Price)
{
}

