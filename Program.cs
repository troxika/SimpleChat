using SimpleChat.Services;

var builder = WebApplication.CreateBuilder(args);

// Добавляем сервисы Razor Pages
builder.Services.AddRazorPages();

// Регистрируем сервис чата
builder.Services.AddSingleton<ChatService>();

var app = builder.Build();

// Настройка для разработки
if (app.Environment.IsDevelopment())
{
    app.UseDeveloperExceptionPage();
}

// Разрешаем статические файлы
app.UseStaticFiles();

// Маршрутизация для Razor Pages
app.MapRazorPages();

// API эндпоинты
app.MapPost("/api/send", async (HttpRequest request, ChatService chatService) =>
{
    try
    {
        string username;
        string message;
        
        if (request.HasFormContentType)
        {
            var form = await request.ReadFormAsync();
            username = form["username"].ToString();
            message = form["message"].ToString();
        }
        else
        {
            var json = await request.ReadFromJsonAsync<SendMessageRequest>();
            if (json == null)
                return Results.BadRequest(new { error = "Invalid request format" });
            
            username = json.Username;
            message = json.Message;
        }
        
        if (string.IsNullOrWhiteSpace(username) || string.IsNullOrWhiteSpace(message))
            return Results.BadRequest(new { error = "Username and message are required" });
        
        var timestamp = chatService.SaveMessage(username, message);
        
        return Results.Ok(new { success = true, timestamp = timestamp });
    }
    catch (Exception)
    {
        return Results.StatusCode(500);
    }
});

app.MapGet("/api/messages", (ChatService chatService) =>
{
    try
    {
        var messages = chatService.GetMessages();
        return Results.Ok(messages);
    }
    catch (Exception)
    {
        return Results.StatusCode(500);
    }
});

// Перенаправляем корневой путь на страницу чата
app.MapGet("/", () => Results.Redirect("/Index"));

app.Run();

// Запись для JSON десериализации - вынесено за пределы инструкций верхнего уровня
public record SendMessageRequest(string Username, string Message);