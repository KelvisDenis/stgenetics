using GoodHamburger.Domain.Entities;

namespace GoodHamburger.Domain.Repositories;

public interface IMenuRepository
{
    Task<IReadOnlyCollection<MenuItem>> GetAllAsync(CancellationToken cancellationToken = default);
    Task<IReadOnlyCollection<MenuItem>> GetByIdsAsync(IEnumerable<Guid> ids, CancellationToken cancellationToken = default);
}
