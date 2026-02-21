using Microsoft.EntityFrameworkCore;
using ModernMVCApp.Models;

namespace ModernMVCApp.Data
{
    public class MyAppContext: DbContext
    {
        public MyAppContext(DbContextOptions<MyAppContext> options) : base(options)
        {
            
        }

        public DbSet<Item> Items { get; set; }
    }
}
