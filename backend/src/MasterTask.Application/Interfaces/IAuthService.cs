using MasterTask.Application.Common.Models;
using MasterTask.Application.DTOs.Auth;

namespace MasterTask.Application.Interfaces;

public interface IAuthService
{
    Task<Result<AuthResponseDto>> RegisterAsync(
        RegisterDto request,
        CancellationToken cancellationToken = default);

    Task<Result<AuthResponseDto>> LoginAsync(
        LoginDto request,
        CancellationToken cancellationToken = default);

    Task<Result<AuthResponseDto>> RefreshTokenAsync(
        RefreshTokenDto request,
        CancellationToken cancellationToken = default);
}