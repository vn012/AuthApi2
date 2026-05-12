using Application.DTOs.Users.Requests;
using Application.DTOs.Users.Responses;
using Application.Exceptions;
using Application.Interfaces;
using Application.Repositories;
using AutoMapper;
using Domain.Entities;
using Microsoft.Extensions.Logging;

namespace Application.Services;

public class UserService : IUserService
{
    private readonly IUserRepository _userRepository;
    private readonly IMapper _mapper;
    private readonly ILogger<UserService> _logger;

    public UserService(IUserRepository userRepository, IMapper mapper, ILogger<UserService> logger)
    {
        _userRepository = userRepository;
        _mapper = mapper;
        _logger = logger;
    }

    #region POST
    public async Task<UserResponseDTO> CreateAsync(CreateUserRequest request, CancellationToken cancellationToken)
    {
        var existingUser = await _userRepository.GetByUsernameAsync(request.Username, cancellationToken);
        if (existingUser is not null)
        {
            throw new BusinessException($"Username '{request.Username}' já está em uso.");
        }

        var result = await _userRepository.CreateAsync(request, cancellationToken);
        _logger.LogInformation("Usuário {UserId} criado com sucesso", result.Id);
        return result;
    }

    #endregion

    #region GET
    
    //GetById
    public async Task<UserResponseDTO> GetByIdAsync(int id, CancellationToken cancellationToken)
    {
        var user = await _userRepository.GetByIdAsync(id, cancellationToken);
        if (user is null || !user.IsActive)
        {
            throw new NotFoundException($"Usuário {id} não encontrado.");
        }

        return user;
    }

    public async Task<PagedUserResponse> GetPagedAsync(int page, int pageSize, CancellationToken cancellationToken)
    {
        if (page <= 0 || pageSize <= 0)
        {
            throw new BusinessException("page e pageSize devem ser maiores que zero.");
        }

        var (items, totalItems) = await _userRepository.GetPagedAsync(page, pageSize, cancellationToken);
        var totalPages = (int)Math.Ceiling(totalItems / (double)pageSize);

        return new PagedUserResponse
        {
            Items = items,
            Page = page,
            PageSize = pageSize,
            TotalItems = totalItems,
            TotalPages = totalPages
        };
    }

    #endregion
    public async Task<UserResponseDTO> UpdateAsync(int id, UpdateUserRequest request, CancellationToken cancellationToken)
    {
        var user = await _userRepository.GetByIdAsync(id, cancellationToken);
        if (user is null || !user.IsActive)
        {
            throw new NotFoundException($"Usuário {id} não encontrado.");
        }

        var existingUser = await _userRepository.GetByUsernameAsync(request.Username, cancellationToken);
        if (existingUser is not null && existingUser.Id != id)
        {
            throw new BusinessException($"Username '{request.Username}' já está em uso.");
        }

        var result = await _userRepository.UpdateAsync(id, request, cancellationToken);
        _logger.LogInformation("Usuário {UserId} atualizado com sucesso", result.Id);
        return result;
    }

    public async Task SoftDeleteAsync(int id, CancellationToken cancellationToken)
    {
        var user = await _userRepository.GetByIdAsync(id, cancellationToken);
        if (user is null || !user.IsActive)
        {
            throw new NotFoundException($"Usuário {id} não encontrado.");
        }

        await _userRepository.SoftDeleteAsync(id, cancellationToken);
        _logger.LogInformation("Usuário {UserId} desativado (soft delete)", id);
    }
}
