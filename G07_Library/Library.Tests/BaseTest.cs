using Microsoft.Extensions.Configuration;

namespace Library.Tests;

internal abstract class BaseTest
{
    protected readonly string TestConnectionString;

    protected BaseTest()
    {
        var config = new ConfigurationBuilder()
            .SetBasePath(Directory.GetCurrentDirectory())
            .AddJsonFile("appsettings.json", optional: false, reloadOnChange: true)
            .Build();

        TestConnectionString = config.GetConnectionString("TestDatabase")
            ?? throw new Exception("Connection string not found");
    }
}
