using Microsoft.EntityFrameworkCore;
using TelefonRehberi.Models;

namespace TelefonRehberi.Data
{
    public class PhoneDirectory : DbContext
    {
        public PhoneDirectory(DbContextOptions<PhoneDirectory> options)
        : base(options) { }

        public DbSet<Person> Persons { get; set; }
    }
}

