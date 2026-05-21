using System.Net.Http.Json;
using System.Text.Encodings.Web;
using System.Text.Json;
using System.Text.Json.Serialization;

namespace RequestUI;

public enum RequestStatus
{
    Новая     = 0,
    ВРаботе   = 1,
    Выполнена = 2,
    Отменена  = 3
}

public static class RequestStatusExtensions
{
    public static string GetDisplayName(this RequestStatus status) =>
        status switch
        {
            RequestStatus.Новая     => "Новая",
            RequestStatus.ВРаботе   => "В работе",
            RequestStatus.Выполнена => "Выполнена",
            RequestStatus.Отменена  => "Отменена",
            _                       => status.ToString()
        };
}

public class UserRequest
{
    public Guid          Id            { get; set; }
    public string        Title         { get; set; } = string.Empty;
    public string        Description   { get; set; } = string.Empty;
    public string        AuthorName    { get; set; } = string.Empty;
    public DateTime      CreatedAt     { get; set; }
    public DateTime?     UpdatedAt     { get; set; }
    public RequestStatus Status        { get; set; }
    public string        Priority      { get; set; } = "Обычный";
    public string?       AssignedTo    { get; set; }
    public List<string>  StatusHistory { get; set; } = new();
}

public class ApiClient
{
    private readonly HttpClient _http;
    private readonly JsonSerializerOptions _options;
    
    public ApiClient(string baseUrl = "http://localhost:5227")
    {
        _http = new HttpClient { BaseAddress = new Uri(baseUrl) };
        _options = new JsonSerializerOptions
        {
            Converters               = { new JsonStringEnumConverter() },
            Encoder                  = JavaScriptEncoder.UnsafeRelaxedJsonEscaping,
            PropertyNameCaseInsensitive = true
        };
    }

    public async Task<List<UserRequest>> GetAllAsync()
    {
        var response = await _http.GetAsync("api/requests");
        response.EnsureSuccessStatusCode();
        var json = await response.Content.ReadAsStringAsync();
        return JsonSerializer.Deserialize<List<UserRequest>>(json, _options) ?? new();
    }

    public async Task<UserRequest?> CreateAsync(UserRequest request)
    {
        var response = await _http.PostAsJsonAsync("api/requests", request, _options);
        response.EnsureSuccessStatusCode();
        var json = await response.Content.ReadAsStringAsync();
        return JsonSerializer.Deserialize<UserRequest>(json, _options);
    }

    public async Task ChangeStatusAsync(Guid id, RequestStatus status)
    {
        var response = await _http.PutAsync(
            $"api/requests/{id}/status?status={status}", null);
        response.EnsureSuccessStatusCode();
    }

    public async Task DeleteAsync(Guid id)
    {
        var response = await _http.DeleteAsync($"api/requests/{id}");
        response.EnsureSuccessStatusCode();
    }

    public async Task<List<UserRequest>> SearchAsync(string query)
    {
        if (string.IsNullOrWhiteSpace(query))
            return await GetAllAsync();

        var response = await _http.GetAsync(
            $"api/requests/search?query={Uri.EscapeDataString(query)}");
        response.EnsureSuccessStatusCode();
        var json = await response.Content.ReadAsStringAsync();
        return JsonSerializer.Deserialize<List<UserRequest>>(json, _options) ?? new();
    }
}