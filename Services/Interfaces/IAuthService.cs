using ASP.NET_16_TaskFlow_with_ownership.DTOs;
using ASP.NET_16_TaskFlow_with_ownership.DTOs.Auth_DTOs;


namespace ASP.NET_16_TaskFlow_with_ownership.Services.Interfaces;

public interface IAuthService
{
    Task<AuthResponseDto> RegisterAsync(RegisterRequestDto registerRequest);
    Task<AuthResponseDto> LoginAsync(LoginRequestDto loginRequest);

    Task<AuthResponseDto> RefreshTokenAsync(RefreshTokenRequest refreshTokenRequest);

    Task RevokeRefreshTokenAsync(RefreshTokenRequest refreshTokenRequest);
}
