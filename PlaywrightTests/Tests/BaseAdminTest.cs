using Microsoft.Playwright;
using Microsoft.Playwright.NUnit;
using NUnit.Framework;
using PlaywrightTests.Utilities;
using System.IO;

namespace PlaywrightTests.Tests;

[TestFixture]
public class BaseAdminTest : PageTest
{
    private string AuthFile = Path.GetFullPath(".auth/admin.json");

    public override BrowserNewContextOptions ContextOptions()
    {
        return new BrowserNewContextOptions
        {
            StorageStatePath = AuthFile
        };
    }


    [OneTimeSetUp]
    public async Task GlobalSetup()
    {
        await AuthSetup.ValidateSession(Config.AdminUser, Config.AdminPassword, AuthFile);
    }
}