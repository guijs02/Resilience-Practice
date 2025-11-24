// See https://aka.ms/new-console-template for more information
using System.Net.Http.Json;

Console.WriteLine("Hello, World!");

HttpClient client = new HttpClient();
await Task.Delay(3000);
client.BaseAddress = new Uri("https://localhost:7254");

for (int i = 0; i < 8; i++)
{
    var result = await client.PostAsJsonAsync("/order", new { Product = "Book", Price = 9.99m });

    var content = await result.Content.ReadAsStringAsync();

    Console.WriteLine($"Response {i + 1}: {(int)result.StatusCode} - {content}");
}