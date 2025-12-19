using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Net.Http;
using TaskManagement.Services.Interface;

namespace TaskManagement.Services.Services
{
    public class ExternalApiService : IExternalApiService
    {
        private readonly HttpClient _httpClient;

        public ExternalApiService(HttpClient httpClient)
        {
            _httpClient = httpClient;
        }

        public async Task<string> GetApiDataAsync()
        {
            try
            {
                var response = await _httpClient.GetAsync(
                    "https://jsonplaceholder.typicode.com/posts/1");

                response.EnsureSuccessStatusCode();

                return await response.Content.ReadAsStringAsync();
            }
            catch (HttpRequestException ex)
            {
                return $"External API error: {ex.Message}";
            }
        }
    }
}
