using System.Net.Http;
using System.Text;
using System.Text.Json;
using BLB_Backend.Models;
using System.Diagnostics;


namespace BLB_Backend.Services
{
    public class ApiClient
    {
        private readonly HttpClient _http;

        public ApiClient()
        {
            _http = new HttpClient
            {
                BaseAddress = new Uri("http://localhost:5042/") 
            };
            //_http.DefaultRequestHeaders.Add("X-API-Key", "your_super_long_random_key");
        }

        public async Task SendReadEventAsync(TblReadEvent readEvent)
        {
            var json = JsonSerializer.Serialize(readEvent);
            var content = new StringContent(json, Encoding.UTF8, "application/json");

            var sw = Stopwatch.StartNew();
            var response = await _http.PostAsync("api/TblReadEvents", content);
            sw.Stop();
            Console.WriteLine($"POST took {sw.ElapsedMilliseconds} ms");

            if (!response.IsSuccessStatusCode)
            {
                var body = await response.Content.ReadAsStringAsync();
                Console.WriteLine($"API ERROR: {response.StatusCode} {body}");
            }
        }
    }
}