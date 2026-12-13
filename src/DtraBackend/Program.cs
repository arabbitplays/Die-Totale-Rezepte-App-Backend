using System.Text.Json.Serialization;
using DtraBackend.Data;
using DtraBackend.Security;
using DtraBackend.Services;
using Microsoft.AspNetCore.Authentication;
using Microsoft.EntityFrameworkCore;
using Microsoft.Net.Http.Headers;

var builder = WebApplication.CreateBuilder(args);

var connectionString = builder.Configuration.GetConnectionString("DefaultConnection")
                       ?? throw new InvalidOperationException(
                           "Connection string 'DefaultConnection' is not configured.");

builder.Services.AddDbContext<DtraDbContext>(options => options.UseNpgsql(connectionString));

builder.Services.AddScoped<ItemService>();
builder.Services.AddScoped<RecipeService>();
builder.Services.AddSingleton<ShoppingList>();

builder.Services.AddControllers()
    .AddJsonOptions(options =>
    {
        options.JsonSerializerOptions.NumberHandling = JsonNumberHandling.AllowReadingFromString;
    });

var allowedOrigins = builder.Configuration
    .GetSection("Cors:AllowedOrigins")
    .Get<string[]>() ?? [];

builder.Services.AddCors(options =>
{
    options.AddPolicy("Frontend", policy =>
    {
        policy.WithOrigins(allowedOrigins)
            .AllowAnyHeader()
            .AllowAnyMethod()
            .AllowCredentials();
    });
});

var authOptions = BasicAuthOptions.FromConfiguration(builder.Configuration);
builder.Services.AddSingleton(authOptions);
builder.Services
    .AddAuthentication(BasicAuthenticationHandler.SchemeName)
    .AddScheme<AuthenticationSchemeOptions, BasicAuthenticationHandler>(
        BasicAuthenticationHandler.SchemeName,
        _ => { });
builder.Services.AddAuthorization();

var app = builder.Build();

app.UseCors("Frontend");
app.UseAuthentication();

// The Spring backend rejected requests carrying bad Basic credentials even on
// otherwise public endpoints. Keep that behaviour.
app.Use(async (context, next) =>
{
    var authorization = context.Request.Headers[HeaderNames.Authorization].ToString();
    if (authorization.StartsWith("Basic ", StringComparison.OrdinalIgnoreCase)
        && context.User.Identity?.IsAuthenticated != true)
    {
        context.Response.StatusCode = StatusCodes.Status401Unauthorized;
        context.Response.Headers[HeaderNames.WWWAuthenticate] =
            "Basic realm=\"dtra\", charset=\"UTF-8\"";
        return;
    }

    await next(context);
});

app.UseAuthorization();
app.MapControllers();

await DatabaseInitializer.InitializeAsync(app.Services, app.Logger);

app.Run();

public partial class Program
{
}
