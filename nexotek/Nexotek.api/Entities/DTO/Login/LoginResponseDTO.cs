using Microsoft.AspNetCore.Identity;

namespace Nexotek.api.Entities.DTO.Login
{
    public record  LoginResponseDTO
    {
        public string Message { get;init; } = string.Empty;
        public string Token { get; init; } = string.Empty;
    }
}
