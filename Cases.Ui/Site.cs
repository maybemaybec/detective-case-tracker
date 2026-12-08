using OpenQA.Selenium;
using OpenQA.Selenium.Chrome;

namespace Cases.Ui;

public sealed class Site : IDisposable
{
    private const int WaitSeconds = 5;
    private const int PollMilliseconds = 100;

    private readonly Server server = new();
    private readonly IWebDriver driver;

    public Site()
    {
        var options = new ChromeOptions();
        options.AddArguments("--headless=new", "--no-sandbox", "--disable-dev-shm-usage", "--window-size=1280,1400", "--lang=uk");
        driver = new ChromeDriver(options);
    }

    public void Dispose()
    {
        driver.Quit();
        server.Dispose();
    }

    public string Url => driver.Url;

    public string Source => driver.PageSource;

    public void Go(string path) => driver.Navigate().GoToUrl(server.Url + path);

    public IWebElement Find(string selector) => driver.FindElement(Locator(selector));

    public IReadOnlyCollection<IWebElement> FindAll(string selector) => driver.FindElements(Locator(selector));

    private static By Locator(string selector) => selector.StartsWith('/') ? By.XPath(selector) : By.CssSelector(selector);

    public bool Exists(string css) => FindAll(css).Count > 0;

    public string Text(string css) => Find(css).Text;

    public void Click(string selector)
    {
        var page = driver.FindElement(By.TagName("html"));
        Find(selector).Click();
        Until(() => IsStale(page));
    }

    public void Press(string selector) => Find(selector).Click();

    private static bool IsStale(IWebElement element)
    {
        try
        {
            _ = element.Enabled;
            return false;
        }
        catch (WebDriverException)
        {
            return true;
        }
    }

    public void Type(string name, string value)
    {
        var field = driver.FindElement(By.Name(name));
        field.Clear();
        field.SendKeys(value);
    }

    public void SetValue(string name, string value) =>
        ((IJavaScriptExecutor)driver).ExecuteScript("arguments[0].value = arguments[1]", driver.FindElement(By.Name(name)), value);

    public void Choose(string selectId, string optionText) =>
        driver.FindElement(By.XPath($"//select[@id='{selectId}']/option[normalize-space()='{optionText}']")).Click();

    public void Submit() => Click("#save");

    public void SubmitInvalid() => Press("#save");

    public void ClickLink(string text) => Click($"//a[normalize-space()='{text}']");

    public bool Until(Func<bool> condition)
    {
        var deadline = DateTime.UtcNow.AddSeconds(WaitSeconds);
        while (DateTime.UtcNow < deadline)
        {
            if (condition())
            {
                return true;
            }
            Thread.Sleep(PollMilliseconds);
        }
        return condition();
    }

    public string Validation(string field)
    {
        var css = $"[data-valmsg-for='{field}']";
        Until(() => Exists(css) && Text(css) != "");
        return Text(css);
    }

    public byte[] Screenshot() => ((ITakesScreenshot)driver).GetScreenshot().AsByteArray;

    public static string Unique(string prefix) => $"{prefix} {Guid.NewGuid():N}"[..(prefix.Length + 7)];

    public string CreateCase(string title, string? description = null)
    {
        Go("/Cases/Create");
        Type("Title", title);
        if (description is not null)
        {
            Type("Description", description);
        }
        Submit();
        return title;
    }

    public void OpenCase(string title)
    {
        Go("/Cases?text=" + Uri.EscapeDataString(title));
        ClickLink(title);
    }

    public string CreateDetective(string name, string rank = "Детектив", int years = 5)
    {
        Go("/Detectives/Create");
        Type("Name", name);
        Type("Rank", rank);
        Type("Experience", years.ToString());
        Submit();
        return name;
    }

    public void AddSuspect(string caseTitle, string name)
    {
        OpenCase(caseTitle);
        Click("#add-Suspects");
        Type("Name", name);
        Submit();
    }

    public void AddEvidence(string caseTitle, string title)
    {
        OpenCase(caseTitle);
        Click("#add-Evidence");
        Type("Title", title);
        Submit();
    }

    public void Assign(string caseTitle, string detective)
    {
        OpenCase(caseTitle);
        Choose("detectiveId", detective);
        Click("#assign");
    }
}
