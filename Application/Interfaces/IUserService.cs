using Application.DTOs.Users.Requests;
using Application.DTOs.Users.Responses;

namespace Application.Interfaces;

public interface IUserService
{
    Task<UserResponseDTO> CreateAsync(CreateUserRequest request, CancellationToken cancellationToken);
    Task<UserResponseDTO> GetByIdAsync(int id, CancellationToken cancellationToken);
    Task<PagedUserResponse> GetPagedAsync(int page, int pageSize, CancellationToken cancellationToken);
    Task<UserResponseDTO> UpdateAsync(int id, UpdateUserRequest request, CancellationToken cancellationToken);
    Task SoftDeleteAsync(int id, CancellationToken cancellationToken);
}
