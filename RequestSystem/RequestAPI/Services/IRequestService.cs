using RequestAPI.Models;

namespace RequestAPI.Services;

public interface IRequestService
{
    Task<List<UserRequest>> GetAllAsync();
    Task<UserRequest?>      GetByIdAsync(Guid id);
    Task<UserRequest>       CreateAsync(UserRequest request);
    Task<bool>              UpdateAsync(Guid id, UserRequest request);
    Task<bool>              DeleteAsync(Guid id);
    Task<bool>              ChangeStatusAsync(Guid id, RequestStatus status);
    Task<List<UserRequest>> SearchAsync(string query);
}