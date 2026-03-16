using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Text;
using Hotel19706779.Models;

namespace Hotel19706779.Data
{
    public class ApplicationDbContext : IdentityDbContext
    {
        public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options)
            : base(options)
        {
        }
        public DbSet<Hotel19706779.Models.Room> Room { get; set; }
        public DbSet<Hotel19706779.Models.Customer> Customer { get; set; }
        public DbSet<Hotel19706779.Models.Booking> Booking { get; set; }
    }
}
