using Microsoft.EntityFrameworkCore;
using WebApp.Models;

namespace WebApp.Data
{
    public class AppDbContext(DbContextOptions options) :
    DbContext(options)
    {
        public DbSet<User> Users { get; set; }

        public DbSet<BackupCode> BackupCodes { get; set; }
    }

}
