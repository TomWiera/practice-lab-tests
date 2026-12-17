using Allure.Net.Commons;
using NUnit.Framework;
using OpenQA.Selenium;

namespace PracticeLab.Testing.Selenium.Reporting;

public static class FailureArtifacts
{
    public static void CaptureScreenshot(IWebDriver driver, string name)
    {
        ArgumentNullException.ThrowIfNull(driver);

        if (driver is not ITakesScreenshot camera)
        {
            return;
        }

        Screenshot screenshot;
        try
        {
            screenshot = camera.GetScreenshot();
        }
        catch (WebDriverException exception)
        {
            TestContext.Progress.WriteLine($"Screenshot '{name}' could not be taken: {exception.Message}");
            return;
        }

        var directory = Path.Combine(TestContext.CurrentContext.WorkDirectory, "screenshots");
        Directory.CreateDirectory(directory);

        var fileName = string.Concat(name.Split(Path.GetInvalidFileNameChars())) + ".png";
        var path = Path.Combine(directory, fileName);
        screenshot.SaveAsFile(path);

        TestContext.AddTestAttachment(path, name);
        AllureApi.AddAttachment(name, "image/png", screenshot.AsByteArray, "png");
    }
}
