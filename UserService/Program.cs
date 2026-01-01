using System.Linq;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Http;

var builder = WebApplication.CreateBuilder(args);
var app = builder.Build();

var users = new[]
{
    new { userId = 1, Name = "Uzumaki Naruto" },
    new { userId = 2, Name = "Uchiha Sasuke" },
    new { userId = 3, Name = "Gaara" },
    new { userId = 4, Name = "Nara Shikamaru" },
    new { userId = 5, Name = "Temari" },
    new { userId = 6, Name = "Killer Bee" },
    new { userId = 7, Name = "Mangetsu Hozuki" },
    new { userId = 8, Name = "Konan" },
    new { userId = 9, Name = "Pain" },
    new { userId = 10, Name = "Yugito Nii" }
};

app.MapGet("/user/{id}", (int id) =>
{
    var user = users.FirstOrDefault(u => u.userId == id);
    
    if (user == null)
    {
        return Results.NotFound(new { Message = $"User with ID {id} not found" });
    }
    
    return Results.Ok(user);
});

app.Run();