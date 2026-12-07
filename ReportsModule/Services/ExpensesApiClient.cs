using System.Net.Http.Json;
using ReportsModule.Models;

namespace ReportsModule.Services;

public class ExpensesApiClient
{
    private readonly IHttpClientFactory _clientFactory;

    public ExpensesApiClient(IHttpClientFactory clientFactory)
    {
        _clientFactory = clientFactory;
    }

    public async Task<List<ExpenseDto>> GetExpensesAsync(DateTime? startDate = null, DateTime? endDate = null)
    {
        var client = _clientFactory.CreateClient("ExpensesApi");
        var url = "Expenses?";
        
        if (startDate.HasValue) url += $"startDate={startDate.Value:yyyy-MM-dd}&";
        if (endDate.HasValue) url += $"endDate={endDate.Value:yyyy-MM-dd}";

        var response = await client.GetAsync(url);
        response.EnsureSuccessStatusCode();

        return await response.Content.ReadFromJsonAsync<List<ExpenseDto>>() ?? new List<ExpenseDto>();
    }

    public async Task<List<CategoryDto>> GetCategoriesAsync()
    {
        var client = _clientFactory.CreateClient("ExpensesApi");
        var response = await client.GetAsync("Expenses/categories");
        response.EnsureSuccessStatusCode();

        return await response.Content.ReadFromJsonAsync<List<CategoryDto>>() ?? new List<CategoryDto>();
    }
}