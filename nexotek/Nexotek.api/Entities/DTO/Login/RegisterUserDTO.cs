namespace Nexotek.api.Entities.DTO.Login
{
    public record RegisterUserDTO
    {
        public string FullName { get; set; } = string.Empty;
        public string Email { get; set; } = string.Empty;
        public string FirstName { get; set; } = string.Empty;
        public string LastName { get; set; } = string.Empty;
        public string PBXLogin { get; set; } = string.Empty;
        public string DomainLogin { get; set; } = string.Empty;
        public string IntNo { get; set; } = string.Empty;
        public string DDINo { get; set; } = string.Empty;
        public string RemoteNo { get; set; } = string.Empty;
        public string Account { get; set; } = string.Empty;
        public string Token { get; set; } = string.Empty;
        public string? Password { get; set; } = string.Empty;
    }
}
