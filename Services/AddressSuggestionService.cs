using System.Net.Http.Json;
using System.Text.Json.Serialization;

namespace ProjetIntegration.Services;

public class AddressSuggestionService
{
    private readonly HttpClient _httpClient;

    public AddressSuggestionService(HttpClient httpClient)
    {
        _httpClient = httpClient;
    }

    public record AddressSuggestion(string Label);

    public async Task<List<AddressSuggestion>> SearchAddressesAsync(
        string address,
        CancellationToken cancellationToken = default)
    {
        if (string.IsNullOrWhiteSpace(address) || address.Trim().Length < 3)
        {
            return new List<AddressSuggestion>();
        }

        var url = $"https://photon.komoot.io/api/?q={Uri.EscapeDataString(address)}&limit=5&lang=fr";

        var response = await _httpClient.GetFromJsonAsync<PhotonResponse>(
            url, cancellationToken);

        if (response?.Features == null)
        {
            return new List<AddressSuggestion>();
        }

        return response.Features
            .Where(f => f.Properties != null)
            .Select(f => new AddressSuggestion(ConstruireAdresse(f.Properties!)))
            .Where(s => !string.IsNullOrWhiteSpace(s.Label))
            .DistinctBy(s => s.Label)
            .ToList();
    }

    private static string ConstruireAdresse(PhotonProperties p)
    {
        var rue = string.Join(" ", new[]
        {
            p.Housenumber,
            p.Street
        }.Where(s => !string.IsNullOrWhiteSpace(s)));

        return string.Join(", ", new[]
        {
            rue,
            p.City ?? p.Name,
            p.State,
            p.Country
        }
        .Where(s => !string.IsNullOrWhiteSpace(s))
        .Distinct());
    }

    private class PhotonResponse
    {
        [JsonPropertyName("features")]
        public List<PhotonFeature> Features { get; set; } = new();
    }

    private class PhotonFeature
    {
        [JsonPropertyName("properties")]
        public PhotonProperties? Properties { get; set; }
    }

    private class PhotonProperties
    {
        [JsonPropertyName("name")]
        public string? Name { get; set; }

        [JsonPropertyName("housenumber")]
        public string? Housenumber { get; set; }

        [JsonPropertyName("street")]
        public string? Street { get; set; }

        [JsonPropertyName("city")]
        public string? City { get; set; }

        [JsonPropertyName("state")]
        public string? State { get; set; }

        [JsonPropertyName("country")]
        public string? Country { get; set; }
    }
}