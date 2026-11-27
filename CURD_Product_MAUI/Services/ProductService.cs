using ProductShared;
using System;
using System.Collections.Generic;
using System.Text;

namespace CURD_Product_MAUI.Services
{
    public class ProductService
    {
        private readonly HttpClient _httpClient;
        private readonly string _baseUrl;

        public ProductService()
        {
            _httpClient = new HttpClient();
            // Thay 5000 bằng port HTTP thực tế của API (xem trong Properties/launchSettings.json)
            _baseUrl = DeviceInfo.Platform == DevicePlatform.Android
                ? "http://10.0.2.2:5231/api/Product"
                : "http://localhost:5231/api/Product";
        }

        public async Task<List<Product>> GetProductsAsync()
        {
            return await _httpClient.GetFromJsonAsync<List<Product>>(_baseUrl) ?? new List<Product>();
        }

        public async Task AddProductAsync(Product product)
        {
            await _httpClient.PostAsJsonAsync(_baseUrl, product);
        }

        public async Task UpdateProductAsync(Product product)
        {
            await _httpClient.PutAsJsonAsync($"{_baseUrl}/{product.Id}", product);
        }

        public async Task DeleteProductAsync(int id)
        {
            await _httpClient.DeleteAsync($"{_baseUrl}/{id}");
        }
    }
}
