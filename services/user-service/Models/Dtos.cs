namespace UserService.Models;

public record CreateUserRequest(
    string FirstName,
    string LastName,
    string Email,
    string Phone,
    string BirthDay,
    string Occupation,
    string Sex,
    string ProfileBase64,
    string? ProfileMimeType,
    string? ProfileFileName
);

public record CreateUserResponse(long Id, string Message);

public record ValidationErrorResponse(string Message, Dictionary<string, string[]> Errors);

public record UserDto(
    long Id,
    string FirstName,
    string LastName,
    string Email,
    string Phone,
    string BirthDay,
    string Occupation,
    string Sex,
    Guid ProfileId,
    DateTime CreatedAt
);
