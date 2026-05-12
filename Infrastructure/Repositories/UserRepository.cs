using Application.DTOs.Users.Requests;
using Application.DTOs.Users.Responses;
using Application.Repositories;
using AutoMapper;
using Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;

namespace Infrastructure.Repositories;

public class UserRepository : IUserRepository
{
    private readonly AuthDbContext _context;
    private readonly IMapper _mapper;

    public UserRepository(AuthDbContext context, IMapper mapper)
    {
        _context = context;
        _mapper = mapper;
    }

    public async Task<UserResponseDTO?> GetByIdAsync(int id, CancellationToken cancellationToken)
    {
        var user = await _context.TbUsers.FirstOrDefaultAsync(x => x.Id == id, cancellationToken);
        return user is null ? null : _mapper.Map<UserResponseDTO>(user);
    }

    public async Task<UserResponseDTO?> GetByUsernameAsync(string username, CancellationToken cancellationToken)
    {
        var user = await _context.TbUsers.FirstOrDefaultAsync(x => x.Username == username, cancellationToken);
        return user is null ? null : _mapper.Map<UserResponseDTO>(user);
    }

    
    public async Task<(IReadOnlyCollection<UserResponseDTO> Items, int TotalItems)> GetPagedAsync(int page, int pageSize, CancellationToken cancellationToken)
    {
        var query = _context.TbUsers.Where(x => x.IsActive).AsNoTracking();
        var totalItems = await query.CountAsync(cancellationToken);
        var items = await query
            .OrderBy(x => x.Id)
            .Skip((page - 1) * pageSize)
            .Take(pageSize)
            .ToListAsync(cancellationToken);

        var mapped = _mapper.Map<List<UserResponseDTO>>(items);
        return (mapped, totalItems);
    }

    public async Task<UserResponseDTO> CreateAsync(CreateUserRequest request, CancellationToken cancellationToken)
    {
        var now = DateTime.UtcNow;
        var user = _mapper.Map<Domain.Entities.TbUser>(request);
        user.IsActive = true;
        user.CreatedAt = now;
        user.UpdatedAt = now;

        await _context.TbUsers.AddAsync(user, cancellationToken);
        await _context.SaveChangesAsync(cancellationToken);

        return _mapper.Map<UserResponseDTO>(user);
    }

    public async Task<UserResponseDTO> UpdateAsync(int id, UpdateUserRequest request, CancellationToken cancellationToken)
    {
        var user = await _context.TbUsers.FirstOrDefaultAsync(x => x.Id == id, cancellationToken);
        if (user is null)
            throw new InvalidOperationException($"Usuário {id} não encontrado.");

        user.Username = request.Username;
        user.Email = request.Email;
        user.ColaboradorId = request.ColaboradorId;
        user.EmailConfirmed = request.EmailConfirmed;
        user.UpdatedAt = DateTime.UtcNow;

        _context.TbUsers.Update(user);
        await _context.SaveChangesAsync(cancellationToken);

        return _mapper.Map<UserResponseDTO>(user);
    }

    public async Task SoftDeleteAsync(int id, CancellationToken cancellationToken)
    {
        var user = await _context.TbUsers.FirstOrDefaultAsync(x => x.Id == id, cancellationToken);
        if (user is null)
            throw new InvalidOperationException($"Usuário {id} não encontrado.");

        user.IsActive = false;
        user.UpdatedAt = DateTime.UtcNow;

        _context.TbUsers.Update(user);
        await _context.SaveChangesAsync(cancellationToken);
    }
}
