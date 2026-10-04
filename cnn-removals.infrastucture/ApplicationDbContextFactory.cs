using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Design;
using Microsoft.Extensions.Configuration;
using System;
using System.Collections.Generic;
using System.Text;

namespace cnn_removals.infrastucture
{
    public class ApplicationDbContextFactory : IDesignTimeDbContextFactory<ApplicationDbContext>
    {
        public ApplicationDbContext CreateDbContext(string[] args)
        {
            // Find the API project directory
            var basePath = Directory.GetCurrentDirectory();

            // If we're in infrastructure project folder, go up one level
            if (basePath.EndsWith("cnn-removals.infrastucture", StringComparison.OrdinalIgnoreCase))
            {
                basePath = Path.Combine(basePath, "..");
            }

            var apiPath = Path.Combine(basePath, "cnn-removals.api");

            var configuration = new ConfigurationBuilder()
                .SetBasePath(apiPath)
                .AddJsonFile("appsettings.json", optional: false, reloadOnChange: true)
                .Build();

            var optionsBuilder = new DbContextOptionsBuilder<ApplicationDbContext>();
            var connectionString = configuration.GetConnectionString("DefaultConnection");

            optionsBuilder.UseNpgsql(connectionString);

            return new ApplicationDbContext(optionsBuilder.Options);
        }
    }
}
