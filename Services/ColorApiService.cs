using MauiAndroidApp.Models;
using System.Text.Json;

namespace MauiAndroidApp.Services
{
    public class ColorApiService
    {
        private readonly HttpClient _httpClient;
        private const string BaseUrl = "https://www.thecolorapi.com/id?hex=";

        public ColorApiService()
        {
            _httpClient = new HttpClient();
        }

        public async Task<string> GetColorNameFromHex(string hex)
        {
            // Remove o '#' para garantir o formato correto da URL, se necessário
            string cleanHex = hex.TrimStart('#');
            string requestUrl = $"{BaseUrl}{cleanHex}";

            try
            {
                var response = await _httpClient.GetAsync(requestUrl);
                response.EnsureSuccessStatusCode(); // Lança exceção para erros HTTP

                string jsonString = await response.Content.ReadAsStringAsync();
                
                // Desserializa o JSON
                var apiResponse = JsonSerializer.Deserialize<ColorApiResponse>(jsonString, 
                    new JsonSerializerOptions { PropertyNameCaseInsensitive = true });
                
                // Retorna o nome da cor obtido
                return apiResponse?.name?.value ?? "Cor Desconhecida";
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine($"Erro na API para {hex}: {ex.Message}");
                return "Erro na API";
            }
        }
    }
}