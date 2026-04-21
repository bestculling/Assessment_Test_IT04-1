using FluentValidation;
using Microsoft.EntityFrameworkCore;
using UserService.Data;
using UserService.Middleware;
using UserService.Services;
using UserService.Validators;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddControllers();
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

builder.Services.AddDbContext<UserDbContext>(options =>
    options.UseNpgsql(builder.Configuration.GetConnectionString("DefaultConnection")));

builder.Services.AddValidatorsFromAssemblyContaining<CreateUserValidator>();

builder.Services.AddHttpClient<IProfileServiceClient, ProfileServiceClient>((sp, client) =>
{
    var baseUrl = builder.Configuration["ProfileService:BaseUrl"]
        ?? throw new InvalidOperationException("ProfileService:BaseUrl not configured");
    client.BaseAddress = new Uri(baseUrl);
    client.Timeout = TimeSpan.FromSeconds(30);
});

builder.Services.AddCors(options =>
{
    options.AddDefaultPolicy(policy =>
        policy.AllowAnyOrigin()
              .AllowAnyMethod()
              .AllowAnyHeader());
});

var app = builder.Build();

await WaitForDatabaseAsync(app);

if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseMiddleware<ExceptionHandlingMiddleware>();
app.UseCors();
app.MapControllers();
app.MapGet("/health", () => Results.Ok(new { status = "ok" }));

app.Run();

static async Task WaitForDatabaseAsync(WebApplication app)
{
    using var scope = app.Services.CreateScope();
    var db = scope.ServiceProvider.GetRequiredService<UserDbContext>();
    var logger = scope.ServiceProvider.GetRequiredService<ILogger<Program>>();

    const int maxAttempts = 30;
    for (int attempt = 1; attempt <= maxAttempts; attempt++)
    {
        try
        {
            if (await db.Database.CanConnectAsync())
            {
                logger.LogInformation("database connected");
                return;
            }
        }
        catch (Exception ex)
        {
            logger.LogWarning("db not ready (attempt {Attempt}/{Max}): {Err}",
                attempt, maxAttempts, ex.Message);
        }
        await Task.Delay(TimeSpan.FromSeconds(2));
    }
    logger.LogError("database never became available; continuing anyway");
}
