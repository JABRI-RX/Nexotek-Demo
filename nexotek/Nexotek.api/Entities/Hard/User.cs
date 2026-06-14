using Microsoft.AspNetCore.Identity;
using System.ComponentModel.DataAnnotations;

namespace Nexotek.api.Entities.Hard
{
    public class User : IdentityUser
    {
   
        public string FirstName { get; set; } = string.Empty;
        public string LastName { get; set; } = string.Empty;
        public string PBXLogin { get; set; } = string.Empty;
        public string DomainLogin { get; set; } = string.Empty;
        public string IntNo { get; set; } = string.Empty;
        public string DDINo { get; set; } = string.Empty;
        public string RemoteNo{ get; set; } = string.Empty;
        public string Account { get; set; } = string.Empty;
        public string Token { get; set; } = string.Empty;
        public int? GroupId { get; set; }
        public Group? Group { get; set; } = null!;
    }
}
