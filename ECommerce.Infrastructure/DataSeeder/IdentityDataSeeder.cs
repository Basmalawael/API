using ECommerce.Domin.Contracts;
using ECommerce.Infrastructure.Data;
using ECommerce.Infrastructure.Entity;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ECommerce.Infrastructure.DataSeeder
{
    public class IdentityDataSeeder : IDataSeeder
    {
        private readonly AppIdentityDbcontext _dbcontext;
        private readonly UserManager<ApplicationUser> _userManager;
        private readonly RoleManager<IdentityRole> _roleManager;

        // 1 . User Add 
        // 2 . Role Add
        // 3 . Connection DataBase : ok 
        // 4 . Programm Infrastraction <>  5. Application 
        // 5 . ربط الداتا بيز ب Identity
        public IdentityDataSeeder(AppIdentityDbcontext dbcontext ,
                                  UserManager<ApplicationUser> userManager ,
                                  RoleManager<IdentityRole> roleManager)
        {
            _dbcontext = dbcontext;
            _userManager = userManager;
            _roleManager = roleManager;
        }
        public async Task SeedDataAsync(CancellationToken ct = default)
        {
            try
            {
                // 1 اشوف في Migration Or Not // Check :

                var pindingMigration = await _dbcontext.Database.GetPendingMigrationsAsync(ct);

                if (pindingMigration.Any())
                    await _dbcontext.Database.MigrateAsync(ct);

                // -----------------------------
                // 2 Check on Role 

                if (!await _roleManager.Roles.AnyAsync(ct)) // مفيشششش 
                {
                    await _roleManager.CreateAsync(new IdentityRole("Admin"));
                    await _roleManager.CreateAsync(new IdentityRole("SuperAdmin"));
                }
                //--------------------------------
                // 3 Check On User

                if (!await _userManager.Users.AnyAsync(ct)) // مفيشششش 
                {
                    var admin = new ApplicationUser()
                    {
                        DisplayName = "BasmalaWael",
                        Email = "basmalawael@gmail.com",
                        UserName = "BasmalaWael",
                        PhoneNumber = "01152334043"
                    };
                    var createdResult = await _userManager.CreateAsync(admin, "P@ssw0rd");

                    if (createdResult.Succeeded)
                    {
                        await _userManager.AddToRoleAsync(admin, "SuperAdmin");
                    }
                    else
                    {
                        Console.WriteLine("CanNot Assign Role To User !!");
                    }
                }
            }
            catch(Exception ex) 
            {
                Console.WriteLine(ex.Message);
            }





        }
    }
}
