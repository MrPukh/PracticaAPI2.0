using PracticaAPI2._0.Models;
using System.Collections.Generic;
using Microsoft.EntityFrameworkCore;

namespace PracticaAPI2._0.Data
{
    public class AppDbContext : DbContext
    {
        public AppDbContext(DbContextOptions<AppDbContext> options)
            : base(options) { }

        public DbSet<User> Users => Set<User>();
        public DbSet<StoredFile> Files => Set<StoredFile>();
        public DbSet<ActivityLog> Logs => Set<ActivityLog>();
        public DbSet<UserStorageLimit> Limits => Set<UserStorageLimit>();
    }
}
