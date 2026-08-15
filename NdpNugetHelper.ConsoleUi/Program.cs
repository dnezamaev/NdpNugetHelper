using NdpNugetHelper.Core;

namespace NdpNugetHelper.ConsoleUi;

internal class Program
{
    static void Main(string[] args)
    {
        var helper = NugetHelper.Builder()
            .UseOfficial()
            .Build();

        var package = PromptForPackageName();
        var framework = PromptForFrameworkVersion();

        var foundVersion = helper.FindHighestPackageVersionForFramework(package, framework);

        Console.WriteLine(string.IsNullOrEmpty(foundVersion)
            ? "No version found for the specified package and framework."
            : foundVersion);
    }

    private static string PromptForPackageName()
    {
        return ReadNonEmptyInput("Enter package name: ");
    }

    private static string PromptForFrameworkVersion()
    {
        return ReadNonEmptyInput("Enter target framework (e.g. net40): ");
    }

    private static string ReadNonEmptyInput(string prompt)
    {
        while (true)
        {
            Console.Write(prompt);
            var input = Console.ReadLine()?.Trim() ?? string.Empty;
            if (!string.IsNullOrEmpty(input))
                return input;
            Console.WriteLine("Input cannot be empty. Please try again.");
        }
    }
}
