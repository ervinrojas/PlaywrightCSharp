using Microsoft.Playwright;

namespace PlaywrightTests.Pages;

public class BasePage
{
    protected IPage Page;

    public BasePage(IPage page)
    {
        Page = page;
    }

    public async Task NavigateTo(string url)
    {
        await Page.GotoAsync(url);
    }
}