namespace Nexotek.api.Entities.DTO.Login
{
    public record LoginUserDTO 
    {
        public string Email { get; set; } = string.Empty;
        public string Password { get; set; } = string.Empty;
    }
}
