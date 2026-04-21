using System.Globalization;
using FluentValidation;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using UserService.Data;
using UserService.Models;
using UserService.Services;

namespace UserService.Controllers;

[ApiController]
[Route("api/[controller]")]
public class UsersController : ControllerBase
{
    private readonly UserDbContext _db;
    private readonly IValidator<CreateUserRequest> _validator;
    private readonly IProfileServiceClient _profileClient;
    private readonly ILogger<UsersController> _logger;

    public UsersController(
        UserDbContext db,
        IValidator<CreateUserRequest> validator,
        IProfileServiceClient profileClient,
        ILogger<UsersController> logger)
    {
        _db = db;
        _validator = validator;
        _profileClient = profileClient;
        _logger = logger;
    }

    [HttpPost]
    [ProducesResponseType(typeof(CreateUserResponse), StatusCodes.Status201Created)]
    [ProducesResponseType(typeof(ValidationErrorResponse), StatusCodes.Status400BadRequest)]
    public async Task<IActionResult> Create(
        [FromBody] CreateUserRequest request,
        CancellationToken ct)
    {
        var validation = await _validator.ValidateAsync(request, ct);
        if (!validation.IsValid)
        {
            var errors = validation.Errors
                .GroupBy(e => e.PropertyName)
                .ToDictionary(
                    g => ToCamelCase(g.Key),
                    g => g.Select(e => e.ErrorMessage).ToArray());
            return BadRequest(new ValidationErrorResponse("Validation failed", errors));
        }

        var birthDay = DateOnly.ParseExact(
            request.BirthDay,
            "dd/MM/yyyy",
            CultureInfo.InvariantCulture);

        Guid profileId;
        try
        {
            profileId = await _profileClient.CreateProfileAsync(
                request.ProfileBase64,
                request.ProfileMimeType,
                request.ProfileFileName,
                ct);
        }
        catch (HttpRequestException ex)
        {
            _logger.LogError(ex, "profile-service call failed");
            return StatusCode(
                StatusCodes.Status502BadGateway,
                new { message = "profile-service unavailable" });
        }

        var user = new User
        {
            FirstName = request.FirstName.Trim(),
            LastName = request.LastName.Trim(),
            Email = request.Email.Trim(),
            Phone = request.Phone.Trim(),
            BirthDay = birthDay,
            Occupation = request.Occupation,
            Sex = request.Sex,
            ProfileId = profileId
        };

        _db.Users.Add(user);
        await _db.SaveChangesAsync(ct);

        _logger.LogInformation("user created id={UserId} profile={ProfileId}", user.Id, profileId);

        return CreatedAtAction(
            nameof(GetById),
            new { id = user.Id },
            new CreateUserResponse(user.Id, "save data success"));
    }

    [HttpGet("{id:long}")]
    [ProducesResponseType(typeof(UserDto), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> GetById(long id, CancellationToken ct)
    {
        var user = await _db.Users
            .AsNoTracking()
            .FirstOrDefaultAsync(u => u.Id == id, ct);

        if (user is null) return NotFound();

        var dto = new UserDto(
            user.Id,
            user.FirstName,
            user.LastName,
            user.Email,
            user.Phone,
            user.BirthDay.ToString("dd/MM/yyyy", CultureInfo.InvariantCulture),
            user.Occupation,
            user.Sex,
            user.ProfileId,
            user.CreatedAt);

        return Ok(dto);
    }

    private static string ToCamelCase(string s) =>
        string.IsNullOrEmpty(s) || char.IsLower(s[0])
            ? s
            : char.ToLowerInvariant(s[0]) + s[1..];
}
