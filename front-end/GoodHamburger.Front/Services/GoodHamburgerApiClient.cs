using System.Net;
using System.Net.Http.Json;
using GoodHamburger.Front.Models;

namespace GoodHamburger.Front.Services;

public class GoodHamburgerApiClient
{
    private readonly HttpClient _httpClient;

    public GoodHamburgerApiClient(HttpClient httpClient)
    {
        _httpClient = httpClient;
    }

    public async Task<List<MenuItemViewModel>> GetMenuAsync()
    {
        return await _httpClient.GetFromJsonAsync<List<MenuItemViewModel>>("/api/menu") ?? [];
    }

    public async Task<List<OrderViewModel>> GetOrdersAsync()
    {
        return await _httpClient.GetFromJsonAsync<List<OrderViewModel>>("/api/orders") ?? [];
    }

    public async Task<OrderViewModel> GetOrderAsync(Guid id)
    {
        var response = await _httpClient.GetAsync($"/api/orders/{id}");
        return await ReadResponseAsync<OrderViewModel>(response);
    }

    public async Task<OrderViewModel> CreateOrderAsync(OrderFormModel model)
    {
        var response = await _httpClient.PostAsJsonAsync("/api/orders", new
        {
            customerName = model.CustomerName,
            menuItemIds = model.SelectedMenuItemIds
        });

        return await ReadResponseAsync<OrderViewModel>(response);
    }

    public async Task<OrderViewModel> UpdateOrderAsync(Guid id, OrderFormModel model)
    {
        var response = await _httpClient.PutAsJsonAsync($"/api/orders/{id}", new
        {
            customerName = model.CustomerName,
            menuItemIds = model.SelectedMenuItemIds
        });

        return await ReadResponseAsync<OrderViewModel>(response);
    }

    public async Task DeleteOrderAsync(Guid id)
    {
        var response = await _httpClient.DeleteAsync($"/api/orders/{id}");

        if (response.StatusCode == HttpStatusCode.NoContent)
        {
            return;
        }

        await EnsureSuccessAsync(response);
    }

    private async Task<T> ReadResponseAsync<T>(HttpResponseMessage response)
    {
        await EnsureSuccessAsync(response);
        return (await response.Content.ReadFromJsonAsync<T>())!;
    }

    private async Task EnsureSuccessAsync(HttpResponseMessage response)
    {
        if (response.IsSuccessStatusCode)
        {
            return;
        }

        var apiError = await response.Content.ReadFromJsonAsync<ApiErrorViewModel>();
        var message = apiError?.Message ?? "Erro ao comunicar com a API.";
        throw new InvalidOperationException(message);
    }
}
