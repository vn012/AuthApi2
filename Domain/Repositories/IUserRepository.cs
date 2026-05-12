namespace Domain.Repositories;

public interface IUserRepository
{
    Task<Entities.TbUser?> GetByIdAsync(int id, CancellationToken cancellationToken);
    Task<Entities.TbUser?> GetByUsernameAsync(string username, CancellationToken cancellationToken);
    Task<(IReadOnlyCollection<Entities.TbUser> Items, int TotalItems)> GetPagedAsync(int page, int pageSize, CancellationToken cancellationToken);
    Task AddAsync(Entities.TbUser user, CancellationToken cancellationToken);
    Task UpdateAsync(Entities.TbUser user, CancellationToken cancellationToken);
}
