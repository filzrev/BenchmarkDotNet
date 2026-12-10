using System.Reflection;
using Xunit.Sdk;

namespace BenchmarkDotNet.IntegrationTests.Xunit;

internal sealed class CustomBeforeAfterTestAttribute : BeforeAfterTestAttribute
{
    public override void Before(MethodInfo methodUnderTest)
    {
        if (!ContinuousIntegration.IsGitHubActions())
            return;

        var testName = methodUnderTest.Name;

        Console.WriteLine($"##[group]{testName}");
    }

    public override void After(MethodInfo methodUnderTest)
    {
        if (!ContinuousIntegration.IsGitHubActions())
            return;

        Console.WriteLine("##[endgroup]");
    }
}
