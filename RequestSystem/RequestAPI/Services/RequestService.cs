using RequestAPI.Models;
using RequestAPI.Repositories;

namespace RequestAPI.Services;

public class RequestService : IRequestService
{
    private readonly IRequestRepository _repo;

    public RequestService(IRequestRepository repo) => _repo = repo;

    public Task<List<UserRequest>> GetAllAsync() => _repo.GetAllAsync();
    public Task<UserRequest?> GetByIdAsync(Guid id) => _repo.GetByIdAsync(id);

    public async Task<UserRequest> CreateAsync(UserRequest request)
    {
        if (string.IsNullOrWhiteSpace(request.Title))
            throw new ArgumentException("Тема заявки не может быть пустой.");
        if (string.IsNullOrWhiteSpace(request.AuthorName))
            throw new ArgumentException("Укажите автора заявки.");

        request.Id        = Guid.NewGuid();
        request.CreatedAt = DateTime.Now;
        request.Status    = RequestStatus.Новая;

        await _repo.AddAsync(request);
        return request;
    }

    public async Task<bool> UpdateAsync(Guid id, UserRequest request)
    {
        var existing = await _repo.GetByIdAsync(id);
        if (existing is null) return false;
        request.Id        = id;
        request.CreatedAt = existing.CreatedAt;
        await _repo.UpdateAsync(request);
        return true;
    }

    public async Task<bool> DeleteAsync(Guid id)
    {
        var existing = await _repo.GetByIdAsync(id);
        if (existing is null) return false;
        await _repo.DeleteAsync(id);
        return true;
    }

    public async Task<bool> ChangeStatusAsync(Guid id, RequestStatus status)
    {
        var request = await _repo.GetByIdAsync(id);
        if (request is null) return false;
        request.ChangeStatus(status);
        await _repo.UpdateAsync(request);
        return true;
    }

    public async Task<List<UserRequest>> SearchAsync(string query)
    {
        if (string.IsNullOrWhiteSpace(query)) return await _repo.GetAllAsync();
        var all = await _repo.GetAllAsync();
        var q   = query.ToLower();
        return all.Where(r =>
            r.Title.ToLower().Contains(q) ||
            r.AuthorName.ToLower().Contains(q) ||
            r.Description.ToLower().Contains(q)).ToList();
    }
}