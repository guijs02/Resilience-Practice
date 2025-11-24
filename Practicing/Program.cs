using Microsoft.AspNetCore.RateLimiting;
using Polly;
using System.Net;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.
// Learn more about configuring OpenAPI at https://aka.ms/aspnet/openapi
builder.Services.AddOpenApi();

builder.Services.AddRateLimiter(options =>
{
    options.AddFixedWindowLimiter("fixed", opt =>
    {
        opt.PermitLimit = 3;
        opt.Window = TimeSpan.FromMinutes(1);
    });

    options.RejectionStatusCode = StatusCodes.Status429TooManyRequests;
});


var app = builder.Build();

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
}

app.UseHttpsRedirection();
app.UseRateLimiter();

app.MapPost("/order", async (OrderRequest order) =>
{
    var orderService = new OrderService();
    var result = await orderService.Execute(order);
    return result ? Results.Ok("Order placed successfully") :
            Results.InternalServerError("Order placement failed");
})
.WithName("Order")
.RequireRateLimiting("fixed");

app.Run();

public record OrderRequest(string Product, decimal Price)
{
}

public class OrderService
{
    public async Task<bool> Execute(OrderRequest order)
    {
        using var httpClient = new HttpClient();

        httpClient.BaseAddress = new Uri("https://localhost:7280");

        var response = await _retryPolicy.ExecuteAsync(() => httpClient.PostAsJsonAsync("/api/payment", order));

        return response.IsSuccessStatusCode;
    }

    private static readonly IAsyncPolicy<HttpResponseMessage> _retryPolicy =
    Policy<HttpResponseMessage>
        .Handle<HttpRequestException>()
        .Or<TaskCanceledException>() // timeout
        .OrResult(resp => (int)resp.StatusCode >= 500 || resp.StatusCode == HttpStatusCode.RequestTimeout)
        .WaitAndRetryAsync(
            retryCount: 3,
            sleepDurationProvider: _ => TimeSpan.FromSeconds(4)
        );
}



public static class Policies
{
    public static IAsyncPolicy<HttpResponseMessage> GetRateLimitPolicy()
    {
        return Policy.RateLimitAsync<HttpResponseMessage>(3, TimeSpan.FromSeconds(1));
    }

    //public static IAsyncPolicy<HttpResponseMessage> GetRetryPolicy()
    //{
    //    return HttpPolicyExtensions
    //        .HandleTransientHttpError()
    //        .OrResult(msg => msg.StatusCode == System.Net.HttpStatusCode.TooManyRequests)
    //        .WaitAndRetryAsync(3, retryAttempt => TimeSpan.FromSeconds(Math.Pow(2, retryAttempt)));
    //}
}