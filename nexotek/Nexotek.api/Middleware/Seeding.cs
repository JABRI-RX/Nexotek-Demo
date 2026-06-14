using Microsoft.AspNetCore.Identity;
using System.Threading.Tasks;

namespace Nexotek.api.Middleware
{
    public static class Seeding
    {
        public  static async Task<WebApplication> AddSeeding(this WebApplication app)
        {
            // Add any seeding related services here if needed
            string[] roles = ["Admin", "User", "Moderator"];
            
            using (var scope = app.Services.CreateScope())
            {
                var roleManager = scope.ServiceProvider.GetRequiredService<RoleManager<IdentityRole>>();
                foreach(var role in roles)
                {
                    if(!await  roleManager.RoleExistsAsync(role))
                        await roleManager.CreateAsync(new IdentityRole(role));
                }
                //seeding group id 
                //var authService = scope.ServiceProvider.GetRequiredService<Services.Interface.login.IAuthService>();
                //if(await authService.GetGroupsCount() == 0)
                //{
                //    await authService.AddGroup("Speiclist group", null);
                //        await authService.AddGroup("Sappers", 0);
                //        await authService.AddGroup("Plumers", 0);
                //        await authService.AddGroup("Mechanics", 0);// TODO this hard id should be removed 
                //        await authService.AddGroup("Doctors", 0);// TODO this hard id should be removed 
                //            await authService.AddGroup("Dentists", 1);// TODO this hard id should be removed 
                //            await authService.AddGroup("Surgeons", 1);// TODO this hard id should be removed 
                
                //}
            }

            return app;
        }
    }
}
