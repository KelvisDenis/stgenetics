using GoodHamburger.Application.DTOs;
using GoodHamburger.Domain.Entities;

namespace GoodHamburger.Application.Mappers;

public static class MenuMapper
{
    public static MenuItemDto ToDto(MenuItem item) =>
        new(item.Id, item.Name, item.Type.ToString(), item.Price);
}
