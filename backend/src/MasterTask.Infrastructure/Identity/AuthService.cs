using System.Security.Cryptography;
using System.Text;
using MasterTask.Application.Common.Models;
using MasterTask.Application.DTOs.Auth;
using MasterTask.Application.Interfaces;
using MasterTask.Infrastructure.Persistence;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Options;

namespace MasterTask.Infrastructure.Identity;

public sealed class AuthService : IAuthService
{
    private readonly UserManager<ApplicationUser> _userManager;
    private readonly SignInManager<ApplicationUser> _signInManager;
    private readonly MasterTaskDbContext _dbContext;
    private readonly JwtTokenService _jwtTokenService;
    private readonly JwtSettings _jwtSettings;

    public AuthService(
        UserManager<ApplicationUser> userManager,
        SignInManager<ApplicationUser> signInManager,
        MasterTaskDbContext dbContext,
        JwtTokenService jwtTokenService,
        IOptions<JwtSettings> jwtOptions)
    {
        _userManager = userManager;
        _signInManager = signInManager;
        _dbContext = dbContext;
        _jwtTokenService = jwtTokenService;
        _jwtSettings = jwtOptions.Value;
    }

    public async Task<Result<AuthResponseDto>> RegisterAsync(
        RegisterDto request,
        CancellationToken cancellationToken = default)
    {
        if (request.Password != request.ConfirmPassword)
            return Result<AuthResponseDto>.Failure("Passwords do not match.");

        var existingUser = await _userManager.FindByEmailAsync(request.Email);

        if (existingUser is not null)
            return Result<AuthResponseDto>.Failure("Email is already registered.");

        var user = new ApplicationUser
        {
            UserName = request.Email,
            Email = request.Email
        };

        var result = await _userManager.CreateAsync(user, request.Password);

        if (!result.Succeeded)
        {
            var errors = string.Join("; ",
                result.Errors.Select(error => error.Description));

            return Result<AuthResponseDto>.Failure(errors);
        }

        var roleResult = await _userManager.AddToRoleAsync(
            user,
            IdentityRoles.User);

        if (!roleResult.Succeeded)
        {
            await _userManager.DeleteAsync(user);

            var errors = string.Join("; ",
                roleResult.Errors.Select(error => error.Description));

            return Result<AuthResponseDto>.Failure(
                $"User was created but role assignment failed: {errors}");
        }

        var response = await CreateAuthResponseAsync(user, cancellationToken);

        return Result<AuthResponseDto>.Success(response);
    }

    public async Task<Result<AuthResponseDto>> LoginAsync(
        LoginDto request,
        CancellationToken cancellationToken = default)
    {
        var user = await _userManager.FindByEmailAsync(request.Email);

        if (user is null)
            return Result<AuthResponseDto>.Failure("Invalid email or password.");

        var signInResult = await _signInManager.CheckPasswordSignInAsync(
            user,
            request.Password,
            lockoutOnFailure: true);

        if (!signInResult.Succeeded)
        {
            return Result<AuthResponseDto>.Failure(
                signInResult.IsLockedOut
                    ? "Account is temporarily locked. Try again later."
                    : "Invalid email or password.");
        }

        var response = await CreateAuthResponseAsync(user, cancellationToken);

        return Result<AuthResponseDto>.Success(response);
    }

    public async Task<Result<AuthResponseDto>> RefreshTokenAsync(
        RefreshTokenDto request,
        CancellationToken cancellationToken = default)
    {
        var tokenHash = HashToken(request.RefreshToken);

        var storedToken = await _dbContext.RefreshTokens
            .FirstOrDefaultAsync(
                token => token.TokenHash == tokenHash,
                cancellationToken);

        if (storedToken is null ||
            storedToken.RevokedAt.HasValue ||
            storedToken.ExpiresAt <= DateTime.UtcNow)
        {
            return Result<AuthResponseDto>.Failure(
                "Invalid or expired refresh token.");
        }

        var user = await _userManager.FindByIdAsync(
            storedToken.UserId.ToString());

        if (user is null)
            return Result<AuthResponseDto>.Failure("User not found.");

        storedToken.RevokedAt = DateTime.UtcNow;

        var response = await CreateAuthResponseAsync(user, cancellationToken);

        return Result<AuthResponseDto>.Success(response);
    }

    private async Task<AuthResponseDto> CreateAuthResponseAsync(
        ApplicationUser user,
        CancellationToken cancellationToken)
    {
        var (accessToken, accessTokenExpiresAt) =
            _jwtTokenService.GenerateAccessToken(
                user.Id,
                user.Email!,
                await _userManager.GetRolesAsync(user));

        var refreshToken = Convert.ToBase64String(
            RandomNumberGenerator.GetBytes(64));

        var refreshTokenExpiresAt = DateTime.UtcNow.AddDays(
            _jwtSettings.RefreshTokenExpirationDays);

        var refreshTokenEntity = new MasterTask.Domain.Entities.RefreshToken
        {
            UserId = user.Id,
            TokenHash = HashToken(refreshToken),
            ExpiresAt = refreshTokenExpiresAt
        };

        _dbContext.RefreshTokens.Add(refreshTokenEntity);

        await _dbContext.SaveChangesAsync(cancellationToken);

        return new AuthResponseDto
        {
            UserId = user.Id,
            Email = user.Email!,
            AccessToken = accessToken,
            AccessTokenExpiresAt = accessTokenExpiresAt,
            RefreshToken = refreshToken,
            RefreshTokenExpiresAt = refreshTokenExpiresAt
        };
    }

    private static string HashToken(string token)
    {
        var hash = SHA256.HashData(Encoding.UTF8.GetBytes(token));
        return Convert.ToHexString(hash);
    }
}
