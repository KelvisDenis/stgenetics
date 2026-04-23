using GoodHamburger.Application.DTOs;
using GoodHamburger.Application.Mappers;
using GoodHamburger.Domain.Entities;
using GoodHamburger.Domain.Exceptions;
using GoodHamburger.Domain.Interfaces;
using GoodHamburger.Domain.Repositories;

namespace GoodHamburger.Application.Services;

public class OrderService
{
    private readonly IOrderRepository _orderRepository;
    private readonly IMenuRepository _menuRepository;
    private readonly IOrderPricingService _pricingService;

    public OrderService(IOrderRepository orderRepository, IMenuRepository menuRepository, IOrderPricingService pricingService)
    {
        _orderRepository = orderRepository;
        _menuRepository = menuRepository;
        _pricingService = pricingService;
    }

    public async Task<IReadOnlyCollection<OrderDto>> GetAllAsync(CancellationToken cancellationToken = default)
    {
        var orders = await _orderRepository.GetAllAsync(cancellationToken);
        return orders.Select(OrderMapper.ToDto).ToList();
    }

    public async Task<OrderDto> GetByIdAsync(Guid id, CancellationToken cancellationToken = default)
    {
        var order = await _orderRepository.GetByIdAsync(id, cancellationToken);

        if (order is null)
        {
            throw new NotFoundException($"Order with id '{id}' was not found.");
        }

        return OrderMapper.ToDto(order);
    }

    public async Task<OrderDto> CreateAsync(CreateOrderRequestDto request, CancellationToken cancellationToken = default)
    {
        var menuItems = await ResolveMenuItemsAsync(request.MenuItemIds, cancellationToken);
        var calculation = _pricingService.Calculate(menuItems);
        var orderItems = menuItems.Select(item => new OrderItem(item.Id, item.Name, item.Price)).ToList();

        var order = new Order(Guid.NewGuid(), request.CustomerName, orderItems, calculation);
        await _orderRepository.AddAsync(order, cancellationToken);

        return OrderMapper.ToDto(order);
    }

    public async Task<OrderDto> UpdateAsync(Guid id, UpdateOrderRequestDto request, CancellationToken cancellationToken = default)
    {
        var order = await _orderRepository.GetByIdAsync(id, cancellationToken);

        if (order is null)
        {
            throw new NotFoundException($"Order with id '{id}' was not found.");
        }

        var menuItems = await ResolveMenuItemsAsync(request.MenuItemIds, cancellationToken);
        var calculation = _pricingService.Calculate(menuItems);
        var orderItems = menuItems.Select(item => new OrderItem(item.Id, item.Name, item.Price)).ToList();

        order.Update(request.CustomerName, orderItems, calculation);
        await _orderRepository.UpdateAsync(order, cancellationToken);

        return OrderMapper.ToDto(order);
    }

    public async Task DeleteAsync(Guid id, CancellationToken cancellationToken = default)
    {
        var order = await _orderRepository.GetByIdAsync(id, cancellationToken);

        if (order is null)
        {
            throw new NotFoundException($"Order with id '{id}' was not found.");
        }

        await _orderRepository.DeleteAsync(id, cancellationToken);
    }

    private async Task<IReadOnlyCollection<MenuItem>> ResolveMenuItemsAsync(IEnumerable<Guid> menuItemIds, CancellationToken cancellationToken)
    {
        var ids = menuItemIds?.ToList() ?? [];

        if (ids.Count == 0)
        {
            throw new DomainValidationException("At least one menu item must be selected.");
        }

        var items = await _menuRepository.GetByIdsAsync(ids, cancellationToken);

        if (items.Count != ids.Count)
        {
            var foundIds = items.Select(item => item.Id).ToHashSet();
            var missingId = ids.First(id => !foundIds.Contains(id));
            throw new DomainValidationException($"Menu item '{missingId}' was not found.");
        }

        return ids.Select(id => items.First(item => item.Id == id)).ToList();
    }
}
