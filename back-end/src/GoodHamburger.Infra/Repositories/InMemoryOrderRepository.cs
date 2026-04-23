using GoodHamburger.Domain.Entities;
using GoodHamburger.Domain.Repositories;

namespace GoodHamburger.Infra.Repositories;

public class InMemoryOrderRepository : IOrderRepository
{
    private readonly List<Order> _orders = [];
    private readonly SemaphoreSlim _semaphore = new(1, 1);

    public async Task<IReadOnlyCollection<Order>> GetAllAsync(CancellationToken cancellationToken = default)
    {
        await _semaphore.WaitAsync(cancellationToken);
        try
        {
            return _orders.OrderByDescending(order => order.CreatedAtUtc).ToList();
        }
        finally
        {
            _semaphore.Release();
        }
    }

    public async Task<Order?> GetByIdAsync(Guid id, CancellationToken cancellationToken = default)
    {
        await _semaphore.WaitAsync(cancellationToken);
        try
        {
            return _orders.FirstOrDefault(order => order.Id == id);
        }
        finally
        {
            _semaphore.Release();
        }
    }

    public async Task<Order> AddAsync(Order order, CancellationToken cancellationToken = default)
    {
        await _semaphore.WaitAsync(cancellationToken);
        try
        {
            _orders.Add(order);
            return order;
        }
        finally
        {
            _semaphore.Release();
        }
    }

    public async Task UpdateAsync(Order order, CancellationToken cancellationToken = default)
    {
        await _semaphore.WaitAsync(cancellationToken);
        try
        {
            var index = _orders.FindIndex(existing => existing.Id == order.Id);

            if (index >= 0)
            {
                _orders[index] = order;
            }
        }
        finally
        {
            _semaphore.Release();
        }
    }

    public async Task DeleteAsync(Guid id, CancellationToken cancellationToken = default)
    {
        await _semaphore.WaitAsync(cancellationToken);
        try
        {
            var order = _orders.FirstOrDefault(existing => existing.Id == id);

            if (order is not null)
            {
                _orders.Remove(order);
            }
        }
        finally
        {
            _semaphore.Release();
        }
    }
}
