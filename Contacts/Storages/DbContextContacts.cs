using Contacts.Models;
using Microsoft.EntityFrameworkCore;
using System.Reflection;

namespace Contacts.Storage
{
    public class DbContextContacts : DbContext
    {
        public DbContextContacts() { }
        public DbContextContacts(DbContextOptions options) : base(options) { }

        public DbSet<Contact> Contacts { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            modelBuilder.ApplyConfigurationsFromAssembly(Assembly.GetExecutingAssembly());
            base.OnModelCreating(modelBuilder);
        }
    }
}
