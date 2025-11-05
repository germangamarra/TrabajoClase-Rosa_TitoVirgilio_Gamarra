using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Options;

namespace Repository.Tests.ContextFactory;
  
public class SqlContextFactory
    {
        public static SqlContext CreateInMemoryContext(string dbName = null, bool ensureClean = false)
        {
            var name = dbName ?? Guid.NewGuid().ToString();
            var options = new DbContextOptionsBuilder<SqlContext>()
                .UseInMemoryDatabase(name)
                .Options;

            var context = new SqlContext(options);

            if (ensureClean)
            {
                context.Database.EnsureDeleted();
                context.Database.EnsureCreated();
            }

            return context;
        }
    }