using System.Globalization;
using System.Net.Http.Json;
using System.Text.Json.Serialization;

namespace ProjetIntegration.Services;

public class GeocodingService
{
    private readonly HttpClient _httpClient;

    public GeocodingService(HttpClient httpClient)
    {
        _httpClient = httpClient;
        
        // Nominatim requires a valid User-Agent header
        if (!_httpClient.DefaultRequestHeaders.Contains("User-Agent"))
        {
            _httpClient.DefaultRequestHeaders.Add("User-Agent", "BlazorLeafletApp/1.0");
        }
    }

    public async Task<(double Lat, double Lng)?> GetCoordinatesAsync(string address)
    {
        if (string.IsNullOrWhiteSpace(address)) return null;

        try
        {
            var url = $"https://nominatim.openstreetmap.org/search?format=json&q={Uri.EscapeDataString(address)}";
            
            using var cts = new CancellationTokenSource(TimeSpan.FromSeconds(5));
            var response = await _httpClient.GetFromJsonAsync<NominatimResult[]>(url, cts.Token);

            if (response != null && response.Length > 0)
            {
                // Print the matched location to the terminal for debugging
                Console.WriteLine($"[Geocoding] '{address}' -> Found: '{response[0].DisplayName}' ({response[0].Lat}, {response[0].Lon})");

                if (double.TryParse(response[0].Lat, CultureInfo.InvariantCulture, out double lat) && 
                    double.TryParse(response[0].Lon, CultureInfo.InvariantCulture, out double lon))
                {
                    return (lat, lon);
                }
            }
            else
            {
                Console.WriteLine($"[Geocoding] No results returned for address: '{address}'");
            }
        }
        catch (Exception ex)
        {
            Console.WriteLine($"[Geocoding Error]: {ex.Message}");
        }

        return null;
    }

    private class NominatimResult
    {
        [JsonPropertyName("lat")]
        public string Lat { get; set; } = string.Empty;

        [JsonPropertyName("lon")]
        public string Lon { get; set; } = string.Empty;

        [JsonPropertyName("display_name")]
        public string DisplayName { get; set; } = string.Empty;
    }
}