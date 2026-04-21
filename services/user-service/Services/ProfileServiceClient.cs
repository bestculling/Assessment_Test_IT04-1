using System.Net.Http.Json;

namespace UserService.Services;

public class ProfileServiceClient : IProfileServiceClient
{
    private readonly HttpClient _http;
    private readonly ILogger<ProfileServiceClient> _logger;

    public ProfileServiceClient(HttpClient http, ILogger<ProfileServiceClient> logger)
    {
        _http = http;
        _logger = logger;
    }

    public async Task<Guid> CreateProfileAsync(
        string base64Data,
        string? mimeType,
        string? fileName,
        CancellationToken ct)
    {
        var payload = new ProfileCreateRequest(base64Data, mimeType, fileName);

        using var response = await _http.PostAsJsonAsync("/api/profiles", payload, ct);
        if (!response.IsSuccessStatusCode)
        {
            var body = await response.Content.ReadAsStringAsync(ct);
            _logger.LogError("profile-service returned {Status}: {Body}", response.StatusCode, body);
            throw new HttpRequestException(
                $"profile-service returned {(int)response.StatusCode}",
                inner: null,
                statusCode: response.StatusCode);
        }

        var result = await response.Content.ReadFromJsonAsync<ProfileCreateResponse>(cancellationToken: ct)
            ?? throw new InvalidOperationException("empty response from profile-service");

        if (!Guid.TryParse(result.Id, out var profileId))
        {
            throw new InvalidOperationException($"invalid profile id received: {result.Id}");
        }
        return profileId;
    }

    private record ProfileCreateRequest(
        string Base64Data,
        string? MimeType,
        string? FileName);

    private record ProfileCreateResponse(string Id);
}
