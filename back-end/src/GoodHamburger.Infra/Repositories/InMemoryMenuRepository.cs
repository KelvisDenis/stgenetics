using GoodHamburger.Domain.Entities;
using GoodHamburger.Domain.Repositories;
using GoodHamburger.Infra.Seed;

namespace GoodHamburger.Infra.Repositories;

public class InMemoryMenuRepository : IMenuRepository
{
    private readonly List<MenuItem> _menuItems = MenuSeed.Build().ToList();

    public Task<IReadOnlyCollection<MenuItem>> GetAllAsync(CancellationToken cancellationToken = default)
    {
        return Task.FromResult<IReadOnlyCollection<MenuItem>>(_menuItems.ToList());
    }

    public Task<IReadOnlyCollection<MenuItem>> GetByIdsAsync(IEnumerable<Guid> ids, CancellationToken cancellationToken = default)
    {
        var set = ids.ToHashSet();
        var items = _menuItems.Where(item => set.Contains(item.Id)).ToList();
        return Task.FromResult<IReadOnlyCollection<MenuItem>>(items);
    }
}
