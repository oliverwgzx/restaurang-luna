using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using RestaurangLunaMvc.Models;

namespace RestaurangLunaMvc.Data
{
    public class RestaurangLunaMvcContext : DbContext
    {
        public RestaurangLunaMvcContext (DbContextOptions<RestaurangLunaMvcContext> options)
            : base(options)
        {
        }

        public DbSet<RestaurangLunaMvc.Models.Admin> Admin { get; set; } = default!;
        public DbSet<RestaurangLunaMvc.Models.Table> Table { get; set; } = default!;
    }
}
