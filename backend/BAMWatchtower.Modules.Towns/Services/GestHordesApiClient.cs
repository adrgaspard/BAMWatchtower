using System.Text.Json;

namespace BAMWatchtower.Modules.Towns.Services;

public class GestHordesApiClient
{
    private readonly HttpClient _http;

    public GestHordesApiClient(HttpClient http)
    {
        _http = http;
        _http.BaseAddress = new Uri("https://gesthordes.fr");
        _http.DefaultRequestHeaders.Add("Accept", "application/json");
    }

    public async Task<JsonDocument> GetPrototypeAllAsync(CancellationToken ct = default)
    {
        var response = await _http.GetAsync("/rest/v1/prototype/all", ct);
        response.EnsureSuccessStatusCode();
        var json = await response.Content.ReadAsStringAsync(ct);
        return JsonDocument.Parse(json);
    }

    public async Task<JsonDocument> GetCitizensAsync(int townId, CancellationToken ct = default)
    {
        var response = await _http.GetAsync($"/rest/v1/citoyens/{townId}", ct);
        response.EnsureSuccessStatusCode();
        var json = await response.Content.ReadAsStringAsync(ct);
        return JsonDocument.Parse(json);
    }

    public async Task<JsonDocument> GetJournalAsync(int townId, CancellationToken ct = default)
    {
        var response = await _http.GetAsync($"/rest/v1/journal/{townId}", ct);
        response.EnsureSuccessStatusCode();
        var json = await response.Content.ReadAsStringAsync(ct);
        return JsonDocument.Parse(json);
    }

    public async Task<JsonDocument> GetMapAsync(int townId, CancellationToken ct = default)
    {
        var response = await _http.GetAsync($"/rest/v1/carte/{townId}", ct);
        response.EnsureSuccessStatusCode();
        var json = await response.Content.ReadAsStringAsync(ct);
        return JsonDocument.Parse(json);
    }
}
