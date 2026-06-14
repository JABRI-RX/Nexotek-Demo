using Azure;
using Microsoft.AspNetCore.Identity;
using Nexotek.api.Entities.DTO.Login;
using Nexotek.api.Entities.DTO.Users;
using Nexotek.api.Entities.Hard;

namespace Nexotek.api.Services.Interface.login
{
    public interface IAuthService
    {
        Task<ResponseDTO<IdentityResult>> RegisterUser(RegisterUserDTO registerUser);
        Task<ResponseDTO<User>> LoginUser(LoginUserDTO loginUser);
        Task<ResponseDTO<LoginResponseDTO>> GenerateJWTToken(User user);
        //for now i use only group filtering  but in the future i will add more filters
        Task<IEnumerable<ListUserDTO>> GetUsersByFilter(string? groupId);
        Task<bool> AddGroup(string name,int? parentGroupId);
        Task<int> GetGroupsCount();
        Task<IEnumerable<ListGroupDTO>> GetAllGroups();
    }
}
