namespace UserService.Services;

public interface IProfileServiceClient
{
    Task<Guid> CreateProfileAsync(
        string base64Data,
        string? mimeType,
        string? fileName,
        CancellationToken ct);
}
