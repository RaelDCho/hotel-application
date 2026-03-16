using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Text;
using Hotel.Models;

namespace Hotel.Data
{
    public class ApplicationDbContext : IdentityDbContext
    {
        public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options)
            : base(options)
        {
        }
        public DbSet<Hotel.Models.Room> Room { get; set; }
        public DbSet<Hotel.Models.Customer> Customer { get; set; }
        public DbSet<Hotel.Models.Booking> Booking { get; set; }
    }
}
