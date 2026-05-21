using System.Text.Encodings.Web;
using System.Text.Json;
using System.Text.Json.Serialization;
using RequestAPI.Models;

namespace RequestAPI.Repositories;

public class JsonRequestRepository : IRequestRepository
{
    private readonly string _filePath;
    private readonly SemaphoreSlim _lock = new(1, 1);

    private readonly JsonSerializerOptions _options = new()
    {
        WriteIndented = true,
        Converters    = { new JsonStringEnumConverter() },
        Encoder       = JavaScriptEncoder.UnsafeRelaxedJsonEscaping
    };

    public JsonRequestRepository(string filePath)
    {
        _filePath = filePath;
        EnsureFileExists();
    }

    private void EnsureFileExists()
    {
        var dir = Path.GetDirectoryName(_filePath);
        if (!string.IsNullOrEmpty(dir))
            Directory.CreateDirectory(dir);
        if (!File.Exists(_filePath))
            File.WriteAllText(_filePath, "[]");
    }

    public async Task<List<UserRequest>> GetAllAsync()
    {
        await _lock.WaitAsync();
        try
        {
            var json = await File.ReadAllTextAsync(_filePath);
            if (string.IsNullOrWhiteSpace(json)) return new();
            return JsonSerializer.Deserialize<List<UserRequest>>(
                       json, _options) ?? new();
        }
        catch (JsonException) { return new(); }
        finally { _lock.Release(); }
    }

    public async Task<UserRequest?> GetByIdAsync(Guid id)
    {
        var all = await GetAllAsync();
        return all.FirstOrDefault(x => x.Id == id);
    }

    public async Task AddAsync(UserRequest request)
    {
        var all = await GetAllAsync();
        all.Add(request);
        await SaveAsync(all);
    }

    public async Task UpdateAsync(UserRequest request)
    {
        var all   = await GetAllAsync();
        var index = all.FindIndex(x => x.Id == request.Id);
        if (index >= 0)
        {
            all[index] = request;
            await SaveAsync(all);
        }
    }

    public async Task DeleteAsync(Guid id)
    {
        var all = await GetAllAsync();
        all.RemoveAll(x => x.Id == id);
        await SaveAsync(all);
    }

    private async Task SaveAsync(List<UserRequest> requests)
    {
        await _lock.WaitAsync();
        try
        {
            var json = JsonSerializer.Serialize(requests, _options);
            await File.WriteAllTextAsync(_filePath, json);
        }
        finally { _lock.Release(); }
    }
}