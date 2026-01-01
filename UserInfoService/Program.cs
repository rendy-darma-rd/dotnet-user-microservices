using System.Linq;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Http;
using Microsoft.Extensions.DependencyInjection;
using System.Net.Http;
using System.Net.Http.Json;
using System.Collections.Generic;
using System.Text.Json;

var builder = WebApplication.CreateBuilder(args);
builder.Services.AddHttpClient();

var app = builder.Build();

var userDetails = new[]
{
    new { userId = 1, Gender = "Male", Village = "Konohagakure" },
    new { userId = 2, Gender = "Male", Village = "Konohagakure" },
    new { userId = 3, Gender = "Male", Village = "Sunagakure" },
    new { userId = 4, Gender = "Male", Village = "Konohagakure" },
    new { userId = 5, Gender = "Female", Village = "Sunagakure" },
    new { userId = 6, Gender = "Male", Village = "Kumogakure" },
    new { userId = 7, Gender = "Male", Village = "Kirigakure" },
    new { userId = 8, Gender = "Female", Village = "Amegakure" },
    new { userId = 9, Gender = "Male", Village = "Amegakure" },
    new { userId = 10, Gender = "Female", Village = "Amegakure" }
};

app.MapGet("/userinfo/{id}", async (int id, IHttpClientFactory httpClientFactory) =>
{
    var client = httpClientFactory.CreateClient();

    // Fetch user basic info from UserService
    var userResponse = await client.GetFromJsonAsync<JsonElement>(
        $"http://user-service:8080/user/{id}"
    );

    if (userResponse.ValueKind == JsonValueKind.Undefined || userResponse.ValueKind == JsonValueKind.Null)
    {
        return Results.NotFound(new { Message = $"User with ID {id} not found" });
    }

    // Get Gender and Village from local userDetails
    var userDetail = userDetails.FirstOrDefault(u => u.userId == id);
    
    if (userDetail == null)
    {
        return Results.NotFound(new { Message = $"User details for ID {id} not found" });
    }

    var userId = userResponse.GetProperty("userId").GetInt32();
    var name = userResponse.GetProperty("name").GetString();

    return Results.Ok(new
    {
        User = new
        {
            userId,
            name,
            userDetail.Gender,
            userDetail.Village
        }
    });
});

app.Run();
