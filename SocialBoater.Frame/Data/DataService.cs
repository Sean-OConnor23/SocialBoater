using SocialBoater.Frame.Data.Interfaces;
using System.Diagnostics;
using System.Net.Http.Json;

namespace SocialBoater.Frame.Data
{
    public class DataService : IDataService
    {
        private readonly HttpClient _httpClient;
        public DataService(HttpClient httpClient) 
        {
            _httpClient = httpClient;
        }

        public async Task<List<T>> GetAllAsync<T>(string endpoint)
        {
            return await _httpClient.GetFromJsonAsync<List<T>>(endpoint) ?? new List<T>();
        }

        // 2. CREATE: Add a new row to any table
        public async Task<bool> AddAsync<T>(string endpoint, T item)
        {
            var response = await _httpClient.PostAsJsonAsync(endpoint, item);
            return response.IsSuccessStatusCode;
        }

        // 3. UPDATE: Update a specific row (requires ID)
        public async Task<bool> UpdateAsync<T>(string endpoint, int id, T item)
        {
            var response = await _httpClient.PutAsJsonAsync($"{endpoint}/{id}", item);
            return response.IsSuccessStatusCode;
        }

        // 4. DELETE: Remove a specific row
        public async Task<bool> DeleteAsync(string endpoint, int id)
        {
            var response = await _httpClient.DeleteAsync($"{endpoint}/{id}");
            return response.IsSuccessStatusCode;
        }

        public async Task<T?> GetByIdAsync<T>(string endpoint, string id)
        {
            try
            {
                // Resulting URL: your-api.azurewebsites.net
                return await _httpClient.GetFromJsonAsync<T>($"{endpoint}/{id}");
            }
            catch (HttpRequestException ex)
            {
                Debug.WriteLine($"Error fetching item: {ex.Message}");
                return default;
            }
        }
    }
}
