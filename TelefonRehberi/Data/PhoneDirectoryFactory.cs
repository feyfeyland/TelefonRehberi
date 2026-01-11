using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Design;

namespace TelefonRehberi.Data
{
    public class PhoneDirectoryFactory : IDesignTimeDbContextFactory<PhoneDirectory>
    {
        public PhoneDirectory CreateDbContext(string[] args)
        {
            var optionsBuilder = new DbContextOptionsBuilder<PhoneDirectory>();
            optionsBuilder.UseNpgsql("Host=localhost;Port=5432;Database=postgres;Username=postgres;Password=1234");

            return new PhoneDirectory(optionsBuilder.Options);
        }
    }
}

