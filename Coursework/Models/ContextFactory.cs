// Models/ContextFactory.cs
using Microsoft.EntityFrameworkCore;

namespace Coursework.Models
{
    public static class ContextFactory
    {
        public static Context CreateContext()
        {
            var optionsBuilder = new DbContextOptionsBuilder<Context>();
            optionsBuilder.UseSqlite(Config.ConnectionString);

            return new Context(optionsBuilder.Options);
        }

        public static DbContextOptions<Context> GetOptions()
        {
            var optionsBuilder = new DbContextOptionsBuilder<Context>();
            optionsBuilder.UseSqlite(Config.ConnectionString);
            return optionsBuilder.Options;
        }
    }
}
