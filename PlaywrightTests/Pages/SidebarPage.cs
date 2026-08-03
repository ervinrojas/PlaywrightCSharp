using Microsoft.Playwright;

namespace PlaywrightTests.Pages;

public class SidebarPage : BasePage
{
    private readonly Dictionary<string, string> _menuHrefs = new()
    {
        ["Admin"] = "/web/index.php/admin/viewAdminModule",
        ["PIM"] = "/web/index.php/pim/viewPimModule",
        ["Leave"] = "/web/index.php/leave/viewLeaveModule",
        ["Time"] = "/web/index.php/time/viewTimeModule",
        ["Recruitment"] = "/web/index.php/recruitment/viewRecruitmentModule",
        ["My Info"] = "/web/index.php/pim/viewMyDetails",
        ["Performance"] = "/web/index.php/performance/viewPerformanceModule",
        ["Dashboard"] = "/web/index.php/dashboard/index",
        ["Directory"] = "/web/index.php/directory/viewDirectory",
        ["Maintenance"] = "/web/index.php/maintenance/viewMaintenanceModule",
        ["Claim"] = "/web/index.php/claim/viewClaimModule",
        ["Buzz"] = "/web/index.php/buzz/viewBuzz"
    };

    public SidebarPage(IPage page) : base(page) { }

    public async Task ClickMenuItem(string menuName)
    {
        if (_menuHrefs.TryGetValue(menuName, out var href))
        {
            var menuItem = Page.Locator($".oxd-sidepanel-body a[href='{href}']");
            await menuItem.WaitForAsync(new() { State = WaitForSelectorState.Visible, Timeout = 15000 });
            await menuItem.ClickAsync();
            return;
        }

        await Page.GetByRole(AriaRole.Link, new() { Name = menuName, Exact = true }).ClickAsync();
    }

    public string CurrentUrl => Page.Url;
}
