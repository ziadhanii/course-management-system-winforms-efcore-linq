using System.Security.Claims;
using System.Text;
using System.Threading.RateLimiting;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Microsoft.IdentityModel.Tokens;
using Microsoft.OpenApi;
using Swashbuckle.AspNetCore.SwaggerGen;

namespace API.Auth;

public sealed record JwtSettings(string Key, string Issuer, string Audience)
{
    public const string StampClaim = "stamp";
    public const string RoleClaim = "role";
    public const string InstructorClaim = "instructor_id";
    public SymmetricSecurityKey SigningKey => new(Encoding.UTF8.GetBytes(Key));
}

internal static class AuthSetup
{
    public static IServiceCollection AddCourseAuthentication(this IServiceCollection services,
        IConfiguration configuration, string connectionString)
    {
        var key = configuration["Jwt:Key"];
        if (key is null || Encoding.UTF8.GetByteCount(key) < 32)
            throw new InvalidOperationException("Configure Jwt:Key with at least 32 bytes of randomly generated secret material.");

        var settings = new JwtSettings(key, configuration["Jwt:Issuer"] ?? "CourseManagementAPI",
            configuration["Jwt:Audience"] ?? "CourseManagementClients");
        services.AddSingleton(settings);
        services.AddDbContext<AuthDbContext>(options => options.UseSqlServer(connectionString,
            sql => sql.MigrationsHistoryTable("__EFMigrationsHistory", "auth")));
        services.AddIdentityCore<AppUser>(options =>
        {
            options.User.RequireUniqueEmail = true;
            options.ClaimsIdentity.UserIdClaimType = "sub";
            options.Password.RequiredLength = 12;
            options.Lockout.AllowedForNewUsers = true;
            options.Lockout.MaxFailedAccessAttempts = 5;
            options.Lockout.DefaultLockoutTimeSpan = TimeSpan.FromMinutes(15);
        }).AddRoles<IdentityRole>().AddEntityFrameworkStores<AuthDbContext>();
        services.AddScoped<AuthService>();
        services.AddScoped<ProfileService>();
        services.AddHttpContextAccessor();
        services.AddScoped<CourseAccess>();
        services.AddAuthorization();
        services.AddAuthentication(JwtBearerDefaults.AuthenticationScheme).AddJwtBearer(options =>
        {
            options.MapInboundClaims = false;
            options.IncludeErrorDetails = false;
            options.Events = new JwtBearerEvents
            {
                OnTokenValidated = async context =>
                {
                    var users = context.HttpContext.RequestServices.GetRequiredService<UserManager<AppUser>>();
                    var user = context.Principal is null ? null : await users.GetUserAsync(context.Principal);
                    var stamp = context.Principal?.FindFirst(JwtSettings.StampClaim)?.Value;
                    if (user is null || stamp is null || stamp != await users.GetSecurityStampAsync(user))
                        context.Fail("Session is no longer valid.");
                }
            };
            options.TokenValidationParameters = new TokenValidationParameters
            {
                ValidAlgorithms = [SecurityAlgorithms.HmacSha256],
                ValidateIssuerSigningKey = true,
                IssuerSigningKey = settings.SigningKey,
                ValidateIssuer = true,
                ValidIssuer = settings.Issuer,
                ValidateAudience = true,
                ValidAudience = settings.Audience,
                ValidateLifetime = true,
                ClockSkew = TimeSpan.FromSeconds(30),
                NameClaimType = "sub",
                RoleClaimType = JwtSettings.RoleClaim
            };
        });
        services.AddRateLimiter(options =>
        {
            options.RejectionStatusCode = StatusCodes.Status429TooManyRequests;
            options.AddPolicy("auth", context => RateLimitPartition.GetFixedWindowLimiter(
                context.Connection.RemoteIpAddress?.ToString() ?? "unknown", _ => new FixedWindowRateLimiterOptions
                {
                    PermitLimit = 30,
                    Window = TimeSpan.FromMinutes(1),
                    QueueLimit = 0
                }));
        });
        return services;
    }
}

internal sealed class BearerOperationFilter : IOperationFilter
{
    public void Apply(OpenApiOperation operation, OperationFilterContext context)
    {
        var metadata = context.ApiDescription.ActionDescriptor.EndpointMetadata;
        if (!metadata.OfType<Microsoft.AspNetCore.Authorization.IAuthorizeData>().Any()
            || metadata.OfType<Microsoft.AspNetCore.Authorization.IAllowAnonymous>().Any())
            return;

        operation.Security ??= [];
        operation.Security.Add(new OpenApiSecurityRequirement
        {
            [new OpenApiSecuritySchemeReference("Bearer", context.Document)] = []
        });
        if (operation.Responses is not null)
        {
            operation.Responses.TryAdd("401", new OpenApiResponse { Description = "Unauthorized" });
            operation.Responses.TryAdd("403", new OpenApiResponse { Description = "Forbidden" });
        }
    }
}
