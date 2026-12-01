using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BlogPost.Infrastructure.Data
{
    public class AuthDbContext : IdentityDbContext
    {
        public AuthDbContext(DbContextOptions<AuthDbContext> options) : base(options) { }

        protected override void OnModelCreating(ModelBuilder builder)
        {
            base.OnModelCreating(builder);

            var readerRoleId = "52940507-4a0b-4b91-bb89-e32ef9fe3257";
            var writerRoleId = "c8440f73-b331-4de0-aa9b-7aaa8b40b695";


            //create reader and writer role
            var roles = new List<IdentityRole>
            {
                new IdentityRole
                {
                    Id = readerRoleId,
                    Name = "Reader",
                    NormalizedName = "Reader".ToUpper(),
                    ConcurrencyStamp = readerRoleId
                },
                new IdentityRole
                {
                    Id = writerRoleId,
                    Name = "Writer",
                    NormalizedName = "Writer".ToUpper(),
                    ConcurrencyStamp = writerRoleId
                }
            };


            // seed the role
            builder.Entity<IdentityRole>().HasData(roles);

            //create and adming user    
            var adminUserId = "d613618d-b74e-414d-8a18-5addde6d751a";
            var admin = new IdentityUser
            {
                Id = adminUserId,
                UserName = "vishal@admin.com",
                Email = "vishalrawatssr@gmail.com",
                NormalizedUserName = "VISHAL@ADMIN.COM",
                NormalizedEmail = "VISHALRAWATSSR@GMAIL.COM",
                EmailConfirmed = true,
                PasswordHash = "AQAAAAIAAYagAAAAEKDaso1tZI6aXqQhY1hVJMdrCtFQouMbWUT46202T08idLx0GCX1dmBLnnswseu5lw==",
                SecurityStamp = "7c1e5f0a-3b2d-4e8f-9a6b-1d2c3e4f5a6b",
                ConcurrencyStamp = "9e8d7c6b-5a4f-4b3e-8d2c-1f0e9d8c7b6a"
            };
            builder.Entity<IdentityUser>().HasData(admin);

            //give role to admin
            var adminRoles = new List<IdentityUserRole<string>>()
            {
                new()
                {
                    UserId = adminUserId,
                    RoleId = readerRoleId
                },
                new()
                {
                    UserId = adminUserId,
                    RoleId = writerRoleId
                }
            };
            builder.Entity<IdentityUserRole<string>>().HasData(adminRoles);
        }
    }
}
