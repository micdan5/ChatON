using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using DbUp;

namespace Webserver.Services
{
    public class DbMigrator : IHostedService
    {
        Configuration Config = new Configuration();

        public Task StartAsync(CancellationToken cancellationToken)
        {
            Console.WriteLine("Migrating database...");

            MigrateDB();
            return Task.CompletedTask;
        }

        public Task StopAsync(CancellationToken cancellationToken)
        {
            return Task.CompletedTask;
        }
        public void MigrateDB()
        {
            var connection = Config.ReadConfigValue("Database:ConnectionString");
            var MigrationScripts = Config.ReadConfigValue("Settings:DbMigrationScripts");

            try
            {
                var upgrader = DeployChanges.To
                    .PostgresqlDatabase(connection)
                    .WithScriptsFromFileSystem(MigrationScripts)
                    .LogToConsole()
                    .JournalToPostgresqlTable("public", "schemaversions")
                    .Build();

                var result = upgrader.PerformUpgrade();
                if (!result.Successful)
                {
                    Console.Error.WriteLine(result.Error);
                }

                Console.WriteLine("Success! Database is up to date.");
            }
            catch (Exception ex)
            {
                Console.Error.WriteLine(ex);
            }
        }
    }
}
