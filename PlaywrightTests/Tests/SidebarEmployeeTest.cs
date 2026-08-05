using Microsoft.Playwright;
using Microsoft.Playwright.NUnit;
using NUnit.Framework;
using PlaywrightTests.Pages;
using PlaywrightTests.Utilities;
using System.IO;

namespace PlaywrightTests.Tests;

[Parallelizable(ParallelScope.Self)]
public class SidebarEmployeeTest : BaseEmployeeTest
{

    [SetUp]
    public async Task SetUp()
    {
        await Page.GotoAsync($"{Config.BaseUrl}/web/index.php/dashboard/index", new() { WaitUntil = WaitUntilState.DOMContentLoaded });
    }

    [TearDown]
    public async Task TearDown(){}

    [Test]
    public async Task SidebarEmployee()
    {
        await Expect(Page.GetByRole(AriaRole.Link, new() { Name = "Admin" })).Not.ToBeVisibleAsync();
        await Expect(Page.GetByRole(AriaRole.Link, new() { Name = "My Info" })).ToBeVisibleAsync();
    }
}
