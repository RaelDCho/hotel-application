using Microsoft.AspNetCore.Identity;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Hotel19706779.Models;

namespace Hotel19706779.Data
{
    public class SeedRoles
    {
        public static async Task CreateRoles(IServiceProvider serviceProvider, IConfiguration Configuration)
        {
            // RoleManager and UserManager objects decelared - Lecture 9, slide 55
            var RoleManager = serviceProvider.GetRequiredService<RoleManager<IdentityRole>>();
            var UserManager = serviceProvider.GetRequiredService<UserManager<IdentityUser>>();
            // role names
            string[] roleNames = { "Administrator", "Customers" };
            IdentityResult roleResult;

            foreach (var roleName in roleNames)
            {
                // check if role exists already
                var roleExist = await RoleManager.RoleExistsAsync(roleName);
                if (!roleExist)
                {
                    // create role
                    roleResult = await RoleManager.CreateAsync(new IdentityRole(roleName));
                }

                // create admin user that maintains web app
                // their username will be read from configuration file (appsettings.json)
                var poweruser = new IdentityUser
                {
                    UserName = Configuration.GetSection("UserSettings")["UserEmail"],
                    Email = Configuration.GetSection("UserSettings")["UserEmail"]
                };

                string userPassword = Configuration.GetSection("UserSettings")["UserPassword"];
                var user = await UserManager.FindByEmailAsync(Configuration.GetSection("UserSettings")["UserEmail"]);
                // if admin doesn't exist in database, create it. else, do nothing
                if (user == null)
                {
                    var createPowerUser = await UserManager.CreateAsync(poweruser, userPassword);
                    if (createPowerUser.Succeeded)
                    {
                        // assign new user with "Administrator" role
                        await UserManager.AddToRoleAsync(poweruser, "Administrator");
                    }
                }
            }
        }
    }
}
