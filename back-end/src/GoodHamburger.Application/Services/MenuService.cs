using GoodHamburger.Application.DTOs;
using GoodHamburger.Application.Mappers;
using GoodHamburger.Domain.Repositories;

namespace GoodHamburger.Application.Services;

public class MenuService
{
    private readonly IMenuRepository _menuRepository;

    public MenuService(IMenuRepository menuRepository)
    {
        _menuRepository = menuRepository;
    }

    public async Task<IReadOnlyCollection<MenuItemDto>> GetMenuAsync(CancellationToken cancellationToken = default)
    {
        var items = await _menuRepository.GetAllAsync(cancellationToken);
        return items.Select(MenuMapper.ToDto).ToList();
    }
}
