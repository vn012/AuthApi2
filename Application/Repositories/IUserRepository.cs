using Application.DTOs.Users.Requests;
using Application.DTOs.Users.Responses;

namespace Application.Repositories;

public interface IUserRepository
{
    Task<UserResponseDTO?> GetByIdAsync(int id, CancellationToken cancellationToken);
    Task<UserResponseDTO?> GetByUsernameAsync(string username, CancellationToken cancellationToken);
    Task<(IReadOnlyCollection<UserResponseDTO> Items, int TotalItems)> GetPagedAsync(int page, int pageSize, CancellationToken cancellationToken);
    Task<UserResponseDTO> CreateAsync(CreateUserRequest request, CancellationToken cancellationToken);
    Task<UserResponseDTO> UpdateAsync(int id, UpdateUserRequest request, CancellationToken cancellationToken);
    Task SoftDeleteAsync(int id, CancellationToken cancellationToken);
}
