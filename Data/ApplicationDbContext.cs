using Microsoft.EntityFrameworkCore;
using JuiFoundation.Models;

namespace JuiFoundation.Data
{
    public class ApplicationDbContext : DbContext
    {
        public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options) : base(options) { }

        public DbSet<Donation> Donations { get; set; }
        public DbSet<Contact> Contacts { get; set; }
    }
}