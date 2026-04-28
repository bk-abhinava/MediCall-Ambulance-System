using Microsoft.EntityFrameworkCore;
using AmbulanceAPI.Models;
using AmbulanceAPI.Data;

namespace AmbulanceAPI.Data
{
    public class ApplicationDbContext : DbContext
    {
        public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options)
            : base(options)
        {
        }

        public DbSet<Ambulance> Ambulances { get; set; }
        public DbSet<User> Users { get; set; }
    }
}