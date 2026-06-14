namespace Nexotek.api.Entities.DTO.Users
{
    public record ListUserDTO
    {
        public string Id { get; set; }
        public string FirstName { get; set; } = string.Empty;
        public string LastName { get; set; } = string.Empty;
        public string PBXLogin { get; set; } = string.Empty;
        public string DomainLogin { get; set; } = string.Empty;
        public string IntNo { get; set; } = string.Empty;
        public string DDINo { get; set; } = string.Empty;
        public string RemoteNo { get; set; } = string.Empty;
        public string Account { get; set; } = string.Empty;
        public string Token { get; set; } = string.Empty;
        public string GroupName { get; set; } = string.Empty;
    }
}
