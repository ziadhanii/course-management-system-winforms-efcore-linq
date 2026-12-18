using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Security.Cryptography;
using System.Text;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.WebUtilities;
using Microsoft.EntityFrameworkCore;
using Microsoft.IdentityModel.Tokens;

namespace API.Auth;

public sealed class AuthService(UserManager<AppUser> users, AuthDbContext database, JwtSettings jwt)
{
    public async Task<(AppUser? User, IdentityResult Result)> CreateAsync(string email, string password, string role,
        int? instructorId, CancellationToken cancellationToken)
    {
        await using var transaction = await database.Database.BeginTransactionAsync(cancellationToken);
        var user = new AppUser { Email = email, UserName = email, InstructorId = instructorId };
        var result = await users.CreateAsync(user, password);
        if (!result.Succeeded)
            return (null, result);

        result = await users.AddToRoleAsync(user, role);
        if (!result.Succeeded)
            throw new InvalidOperationException("Could not assign the configured role. Verify the auth migrations were applied.");

        await transaction.CommitAsync(cancellationToken);
        return (user, result);
    }

    public async Task<TokenResponse?> LoginAsync(Credentials request, CancellationToken cancellationToken)
    {
        var user = await users.FindByEmailAsync(request.Email);
        if (user is null || await users.IsLockedOutAsync(user))
            return null;

        if (!await users.CheckPasswordAsync(user, request.Password))
        {
            await users.AccessFailedAsync(user);
            return null;
        }

        if (!(await users.ResetAccessFailedCountAsync(user)).Succeeded)
            return null;

        var token = await CreateTokensAsync(user, DateTimeOffset.UtcNow);
        await database.SaveChangesAsync(cancellationToken);
        return token;
    }

    public async Task<TokenResponse?> RefreshAsync(string token, CancellationToken cancellationToken)
    {
        var now = DateTimeOffset.UtcNow;
        var existing = await database.RefreshTokens.Include(x => x.User)
            .SingleOrDefaultAsync(x => x.Hash == Hash(token), cancellationToken);
        if (existing is null || existing.RevokedAt is not null || existing.ExpiresAt <= now
            || existing.SecurityStamp != await users.GetSecurityStampAsync(existing.User)
            || await users.IsLockedOutAsync(existing.User))
            return null;

        existing.RevokedAt = now;
        var replacement = await CreateTokensAsync(existing.User, now);
        try
        {
            await database.SaveChangesAsync(cancellationToken);
            return replacement;
        }
        catch (DbUpdateConcurrencyException)
        {
            // A simultaneous refresh or revocation already used this token.
            return null;
        }
    }

    public async Task RevokeAsync(string token, CancellationToken cancellationToken)
    {
        var existing = await database.RefreshTokens.FindAsync([Hash(token)], cancellationToken);
        if (existing is null || existing.RevokedAt is not null)
            return;

        existing.RevokedAt = DateTimeOffset.UtcNow;
        try { await database.SaveChangesAsync(cancellationToken); }
        catch (DbUpdateConcurrencyException) { /* Already invalidated. */ }
    }

    public async Task<AccountResponse?> GetAccountAsync(string id)
    {
        var user = await users.FindByIdAsync(id);
        return user is null ? null : new AccountResponse(user.Id, user.Email!, (await users.GetRolesAsync(user)).ToArray());
    }

    private async Task<TokenResponse> CreateTokensAsync(AppUser user, DateTimeOffset now)
    {
        var expiry = now.AddMinutes(15);
        var stamp = await users.GetSecurityStampAsync(user);
        var claims = new List<Claim>
        {
            new(JwtRegisteredClaimNames.Sub, user.Id),
            new(JwtSettings.StampClaim, stamp),
            new(JwtRegisteredClaimNames.Jti, Guid.NewGuid().ToString("N"))
        };
        claims.AddRange((await users.GetRolesAsync(user)).Select(role => new Claim(JwtSettings.RoleClaim, role)));
        if (user.InstructorId is int instructorId)
            claims.Add(new Claim(JwtSettings.InstructorClaim, instructorId.ToString(System.Globalization.CultureInfo.InvariantCulture)));

        var accessToken = new JwtSecurityToken(jwt.Issuer, jwt.Audience, claims, now.UtcDateTime, expiry.UtcDateTime,
            new SigningCredentials(jwt.SigningKey, SecurityAlgorithms.HmacSha256));
        var refresh = WebEncoders.Base64UrlEncode(RandomNumberGenerator.GetBytes(32));
        var refreshExpiry = now.AddDays(14);
        database.RefreshTokens.Add(new RefreshToken { Hash = Hash(refresh), UserId = user.Id, SecurityStamp = stamp, ExpiresAt = refreshExpiry });
        return new(new JwtSecurityTokenHandler().WriteToken(accessToken), expiry, refresh, refreshExpiry);
    }

    private static string Hash(string value) => Convert.ToHexString(SHA256.HashData(Encoding.UTF8.GetBytes(value)));
}
