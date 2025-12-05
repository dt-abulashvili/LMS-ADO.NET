using Microsoft.Extensions.Configuration;

namespace Library.Tests;

internal abstract class BaseTest
{
    protected readonly string _testConnectionString;

    protected BaseTest()
    {
        _testConnectionString = ConfigurationManager.ConnectionString;
    }
}
