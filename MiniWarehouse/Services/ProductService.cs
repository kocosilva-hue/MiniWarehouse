using Microsoft.JSInterop;
using MiniWarehouse.Models;
using System.Text.Json;

namespace MiniWarehouse.Services
{
    public class ProductService
    {
        private readonly IJSRuntime _js;
        private const string Key = "warehouse_data";

        public ProductService(IJSRuntime js) => _js = js;

        public async Task<List<Product>> GetAllAsync()
        {
            var data = await _js.InvokeAsync<string>("localStorage.getItem", Key);
            if (string.IsNullOrEmpty(data)) return new List<Product>();
            return JsonSerializer.Deserialize<List<Product>>(data) ?? new List<Product>();
        }

        public async Task AddAsync(Product p)
        {
            var list = await GetAllAsync();
            list.Add(p);
            await Save(list);
        }

        public async Task RemoveByIdAsync(Guid id)
        {
            var list = await GetAllAsync();
            list.RemoveAll(x => x.Id == id);
            await Save(list);
        }

        public async Task UpdateAsync(Guid id, Product updated)
        {
            var list = await GetAllAsync();
            var index = list.FindIndex(x => x.Id == id);
            if (index != -1) { list[index] = updated; await Save(list); }
        }

        private async Task Save(List<Product> list)
            => await _js.InvokeVoidAsync("localStorage.setItem", Key, JsonSerializer.Serialize(list));
    }
}
