using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Design;

namespace ASI.Basecode.Data
{
    public class AsiBasecodeDBContextFactory : IDesignTimeDbContextFactory<AsiBasecodeDBContext>
    {
        public AsiBasecodeDBContext CreateDbContext(string[] args)
        {
            var optionsBuilder = new DbContextOptionsBuilder<AsiBasecodeDBContext>();

            optionsBuilder.UseSqlServer(
                "Server=(localdb)\\MSSQLLocalDB;Database=AsiBasecodeDB;Trusted_Connection=True;TrustServerCertificate=True;"
            );

            return new AsiBasecodeDBContext(optionsBuilder.Options);
        }
    }
}
