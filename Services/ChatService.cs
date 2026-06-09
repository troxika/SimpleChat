using System.Text;
using SimpleChat.Models;

namespace SimpleChat.Services;

public class ChatService
{
    private readonly string _messagesFilePath;
    private static readonly object _fileLock = new object();
    private readonly ILogger<ChatService> _logger;
    
    public ChatService(ILogger<ChatService> logger)
    {
        _logger = logger;
        _messagesFilePath = Path.Combine(AppContext.BaseDirectory, "chat_messages.txt");
        
        // Создаем файл если не существует
        if (!File.Exists(_messagesFilePath))
        {
            File.WriteAllText(_messagesFilePath, "", Encoding.UTF8);
        }
    }
    
    public string SaveMessage(string username, string message)
    {
        try
        {
            var timestamp = DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss");
            var formattedMessage = $"{timestamp}: {username}: {message}";
            
            lock (_fileLock)
            {
                File.AppendAllText(_messagesFilePath, formattedMessage + Environment.NewLine, Encoding.UTF8);
            }
            
            _logger.LogInformation("Сообщение сохранено от {Username} в {Timestamp}", username, timestamp);
            return timestamp;
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Ошибка при сохранении сообщения от {Username}", username);
            throw;
        }
    }
    
    public List<ChatMessage> GetMessages()
    {
        try
        {
            if (!File.Exists(_messagesFilePath))
                return new List<ChatMessage>();
            
            lock (_fileLock)
            {
                var lines = File.ReadAllLines(_messagesFilePath, Encoding.UTF8);
                var messages = new List<ChatMessage>();
                
                foreach (var line in lines)
                {
                    if (string.IsNullOrWhiteSpace(line))
                        continue;
                    
                    // Парсим строку формата: "дата: имя пользователя: сообщение"
                    var parts = line.Split(new[] { ": " }, 3, StringSplitOptions.None);
                    if (parts.Length == 3)
                    {
                        messages.Add(new ChatMessage
                        {
                            Timestamp = parts[0],
                            Username = parts[1],
                            Content = parts[2]
                        });
                    }
                    else
                    {
                        _logger.LogWarning("Некорректный формат строки: {Line}", line);
                    }
                }
                
                // Возвращаем последние 100 сообщений для оптимизации
                return messages.TakeLast(100).ToList();
            }
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Ошибка при чтении сообщений");
            return new List<ChatMessage>();
        }
    }
    
    public async Task ClearMessagesAsync()
    {
        try
        {
            await Task.Run(() =>
            {
                lock (_fileLock)
                {
                    if (File.Exists(_messagesFilePath))
                    {
                        File.WriteAllText(_messagesFilePath, "", Encoding.UTF8);
                        _logger.LogInformation("История чата очищена");
                    }
                }
            });
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Ошибка при очистке сообщений");
            throw;
        }
    }
    
    public int GetMessagesCount()
    {
        try
        {
            if (!File.Exists(_messagesFilePath))
                return 0;
            
            lock (_fileLock)
            {
                var lines = File.ReadAllLines(_messagesFilePath, Encoding.UTF8);
                return lines.Count(l => !string.IsNullOrWhiteSpace(l));
            }
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Ошибка при подсчете сообщений");
            return 0;
        }
    }
}