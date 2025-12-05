using Microsoft.Extensions.Configuration;

namespace Library.Tests;

internal static class ConfigurationManager
{
    static ConfigurationManager()
    {
        var config = new ConfigurationBuilder()
            .SetBasePath(Directory.GetCurrentDirectory())
            .AddJsonFile("appsettings.json", optional: false, reloadOnChange: true)
            .Build();

        ConnectionString = config.GetConnectionString("TestDatabase")
                           ?? throw new Exception("Connection string not found");
    }

    public static string ConnectionString { get; }
}