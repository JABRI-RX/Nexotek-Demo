 
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Microsoft.Identity.Client;
using Microsoft.IdentityModel.Tokens;
using Nexotek.api.Database;
using Nexotek.api.Entities.DTO.Login;
using Nexotek.api.Entities.DTO.Users;
using Nexotek.api.Entities.Hard;
using Nexotek.api.Services.Interface.login;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;


namespace Nexotek.api.Services.Implementation.Login
{
    public class AuthService : IAuthService
    {
        private readonly    SignInManager<User> _signInManager;
        private readonly UserManager<User> _userManager;
        private readonly NexotekDbContext _nexotekDb;
        private readonly IConfiguration _configuration;

        public AuthService(SignInManager<User> signInManager,UserManager<User> userManager,IConfiguration configuration,NexotekDbContext nexotekDb)
        {
            _signInManager = signInManager;
            _userManager = userManager;
            _configuration = configuration;
            _nexotekDb = nexotekDb;
        }

        public async Task<bool> AddGroup(string name, int? parentGroupId)
        {
            //TODO GROUP check no time
            var group =  _nexotekDb.Groups.AddAsync(new Group
            {
                Name = name,
                ParentGroupId = parentGroupId
            });
            await _nexotekDb.SaveChangesAsync();
            return true;
        }
        public async Task<int> GetGroupsCount()
        {
            return await _nexotekDb.Groups.CountAsync();
        }
        public async Task<ResponseDTO<LoginResponseDTO>> GenerateJWTToken(User user)
        {

            var jwtSettings = _configuration.GetSection("JwtSettings");
            var key = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(jwtSettings["Key"]!));
            var claims = new List<Claim>
            {
                 new Claim(JwtRegisteredClaimNames.Sub, user.Id),
                new Claim(JwtRegisteredClaimNames.Email, user.Email ?? string.Empty),
                new Claim(JwtRegisteredClaimNames.Jti, Guid.NewGuid().ToString()), // unique token ID
                new Claim(ClaimTypes.Name, user.UserName ?? string.Empty),
                new Claim("UserName", user.UserName ?? string.Empty)
            };
            var roles = await _userManager.GetRolesAsync(user);
            foreach(var role in roles)
                claims.Add(new Claim(ClaimTypes.Role, role));

            var token = new JwtSecurityToken(
                issuer: jwtSettings["Issuer"],
                audience: jwtSettings["Audience"],
                claims: claims,
                expires: DateTime.UtcNow.AddMinutes(double.Parse(jwtSettings["ExpireMinutes"]!)),
                signingCredentials: new SigningCredentials(key, SecurityAlgorithms.HmacSha256)
                );
            return  new ResponseDTO<LoginResponseDTO>
            {
                IsSuccess = true,
                Message = "Token generated successfully",
                Data = new LoginResponseDTO
                {
                    Message = "Token generated successfully",
                    Token = new JwtSecurityTokenHandler().WriteToken(token)
                }
            };
        }

        public async Task<IEnumerable<ListUserDTO>> GetUsersByFilter(string? groupId)
        {
            var query = _userManager.Users.Include(u=>u.Group) .AsQueryable();
            if ( !groupId.IsNullOrEmpty())
                query = query.Where(u => u.GroupId == int.Parse(groupId)  );

            var users = await query.ToListAsync();
            return users.Select(u => new ListUserDTO
            {
                Id = u.Id,
                FirstName = u.FirstName,
                LastName = u.LastName,
                PBXLogin = u.PBXLogin,
                DomainLogin = u.DomainLogin,
                IntNo = u.IntNo,
                DDINo = u.DDINo,
                RemoteNo = u.RemoteNo,
                Account = u.Account,
                GroupName = u.Group?.Name ?? "No Group",
                Token = Guid.NewGuid().ToString()  //just a placeholder
            });
        }

        public async Task<ResponseDTO<User>> LoginUser(LoginUserDTO loginUser)
        {
            var user = await _userManager.FindByEmailAsync(loginUser.Email);   
            if (user == null)
            {
                return new ResponseDTO<User>
                {
                    IsSuccess = false,
                    Message = "Invalid email or password",
                    Data = null
                };
            }
            //TODO do better
            var result = await _signInManager.PasswordSignInAsync(user.UserName, loginUser.Password, false, true);
            if(!result.Succeeded)
            {
                return new ResponseDTO<User>
                {
                    IsSuccess = false,
                    Message = "Invalid email or password",
                    Data = null
                };
            }
            //siccess
            return new ResponseDTO<User>
            {
                IsSuccess = true,
                Message = "Login successful",
                Data = user
            };
        }

        public async Task<ResponseDTO<IdentityResult>> RegisterUser(RegisterUserDTO registerUser)
        {
            var existingUser = await _userManager.FindByEmailAsync(registerUser.Email);
            if(existingUser != null)
            {
                return new ResponseDTO<IdentityResult>
                {
                    IsSuccess = false,
                    Message = "Email already in use",
                    Data = null
                };
            }
            var user = new User
            {
                UserName = registerUser.Email,
                Email = registerUser.Email,
            };
            var result = await _userManager.CreateAsync(user, registerUser.Password);
            if(!result.Succeeded)
               return new ResponseDTO<IdentityResult>
                {
                    IsSuccess = false,
                    Message = "User registration failed",
                    Data = result
                };
            //assign role
            var roleResult = await _userManager.AddToRoleAsync(user, "User");
            if(!roleResult.Succeeded)
            {
                await _userManager.DeleteAsync(user);
                return new ResponseDTO<IdentityResult>
                {
                    IsSuccess = false,
                    Message = "Failed to assign role",
                    Data = roleResult
                };
            }   
            //good
            return new ResponseDTO<IdentityResult>
            {
                IsSuccess = true,
                Message = "User registered successfully",
                Data = result
             };

        }
        public static ListGroupDTO MapGroup(Group group)
        {
            return new ListGroupDTO
            {
                Id = group.Id,
                Name = group.Name,
                Children = group.Children.Select(MapGroup).ToList()
            };
        }
        public async Task<IEnumerable<ListGroupDTO>> GetAllGroups()
        {
            var result =  await _nexotekDb
                .Groups
                .Include(a => a.Children)
                .ToListAsync();
            var  group = result.Where(result => result.ParentGroupId == null);
            return group.Select(MapGroup);
            
        }
    }
}
