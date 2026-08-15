using NuGet.Common;
using NuGet.Configuration;
using NuGet.Frameworks;
using NuGet.Packaging;
using NuGet.Protocol;
using NuGet.Protocol.Core.Types;
using NuGet.Versioning;

using System.Threading.Tasks;

namespace NdpNugetHelper.Core;

public class NugetHelper
{
    internal NugetHelper() { }

    public SourceRepository RepositoryUsed { get; internal set; }

    public static NugetHelperBuilder Builder() => new NugetHelperBuilder();

    public static IEnumerable<string> GetFrameworksList()
    {
        // # for comments, empty lines are ignored
        return File.ReadAllLines("FrameworksList.txt")
            .Select(line => line.Trim())
            .Where(line => !string.IsNullOrEmpty(line) && !line.StartsWith("#"));
    }

    public async Task<IEnumerable<NuGetVersion>> GetPackageVersions(string packageId)
    {
        var repository = RepositoryUsed ?? throw new InvalidOperationException("RepositoryUsed is not set.");
        var resource = repository.GetResource<FindPackageByIdResource>();
        return await resource.GetAllVersionsAsync(packageId, new SourceCacheContext(), NullLogger.Instance, CancellationToken.None);
    }

    public string? FindHighestPackageVersionForFramework(string packageId, string desiredFrameworkShortName)
    {
        return FindHighestPackageForFramework(packageId, desiredFrameworkShortName)
            ?.Identity
            ?.Version
            ?.ToString();
    }

    public IPackageSearchMetadata? FindHighestPackageForFramework(string packageId, string desiredFrameworkShortName)
    {
        var desiredFramework = NuGetFramework.Parse(desiredFrameworkShortName);

        var reducer = new FrameworkReducer();

        var logger = NullLogger.Instance;
        var cancellationToken = CancellationToken.None;

        var packages = SearchPackageMetadata(packageId, logger, cancellationToken).Result;

        var sortedPackages = packages.OrderByDescending(m => m.Identity.Version).ToList();

        foreach (var package in sortedPackages)
        {
            // Frameworks are explicitly defined per Dependency Group
            if (package.DependencySets == null)
            {
                continue;
            }

            var packageSupportedFrameworks =
                GetSupportedFrameworks(package);

            NuGetFramework nearestMatch =
                reducer.GetNearest(desiredFramework, packageSupportedFrameworks);

            if (nearestMatch != null)
            {
                //Console.WriteLine($"Version: {package.Identity.Version}, Nearest Framework Match: {nearestMatch.GetShortFolderName()}");
                return package;
            }

            //foreach (var dependencyGroup in package.DependencySets)
            //{
            //    var frameworkInfo = dependencyGroup.TargetFramework;
            //    //var compatibleFrameworks = frameworkExpander.Expand(frameworkInfo);
            //    //var compatibleFrameworksList = string.Join(", ", compatibleFrameworks.Select(f => f.GetShortFolderName()));
            //    //Console.WriteLine($"- Framework TFM: {compatibleFrameworksList}");
            //    //Console.WriteLine($"- Framework TFM: {dependencyGroup.TargetFramework.GetShortFolderName()}");
            //}
        }

        return null;
    }

    private static List<NuGetFramework> GetSupportedFrameworks(IPackageSearchMetadata package)
    {
        return package.DependencySets
            .Select(d => d.TargetFramework)
            .Where(f => !f.IsUnsupported)
            .ToList();
    }

    private async Task<IEnumerable<IPackageSearchMetadata>> SearchPackageMetadata(string packageId, ILogger logger, CancellationToken cancellationToken)
    {
        var repository = RepositoryUsed ?? throw new InvalidOperationException("RepositoryUsed is not set.");
        SourceCacheContext cache = new SourceCacheContext();
        PackageMetadataResource resource = repository.GetResource<PackageMetadataResource>();

        var packages = await resource.GetMetadataAsync(
            packageId,
            includePrerelease: false,
            includeUnlisted: false,
            cache,
            logger,
            cancellationToken);

        return packages;
    }

    public void DownloadPackageFrameworks(string packageId, string version)
    {
        ILogger logger = NullLogger.Instance;
        CancellationToken cancellationToken = CancellationToken.None;

        SourceCacheContext cache = new SourceCacheContext();
        var repository = RepositoryUsed ?? throw new InvalidOperationException("RepositoryUsed is not set.");
        FindPackageByIdResource resource = repository.GetResource<FindPackageByIdResource>();

        NuGetVersion packageVersion = new NuGetVersion(version);
        using MemoryStream packageStream = new MemoryStream();

        _ = resource.CopyNupkgToStreamAsync(
            packageId,
            packageVersion,
            packageStream,
            cache,
            logger,
            cancellationToken)
            .Result;

        Console.WriteLine($"Downloaded package {packageId} {packageVersion}");

        using PackageArchiveReader packageReader = new PackageArchiveReader(packageStream);
        NuspecReader nuspecReader = packageReader.GetNuspecReaderAsync(cancellationToken).Result;
        var dependencyGroups = nuspecReader.GetDependencyGroups();

        Console.WriteLine($"Frameworks for package {packageId} version {version}:");
        foreach (var dependencyGroup in dependencyGroups)
        {
            Console.WriteLine($"- Framework TFM: {dependencyGroup.TargetFramework.GetShortFolderName()}");
        }

        //Console.WriteLine($"Tags: {nuspecReader.GetTags()}");
        //Console.WriteLine($"Description: {nuspecReader.GetDescription()}");       
        
        //var repository = GetRepository();
        //var resource = repository.GetResource<FindPackageByIdResource>();
        //var packageIdentity = new NuGet.Packaging.Core.PackageIdentity(packageId, new NuGet.Versioning.NuGetVersion(version));
        //var packageReader = resource.GetPackageDownloaderAsync(packageIdentity, new SourceCacheContext(), NullLogger.Instance, CancellationToken.None).Result;
        //using (var packageStream = packageReader.GetStreamAsync().Result)
        //{
        //    using (var packageArchiveReader = new NuGet.Packaging.PackageArchiveReader(packageStream))
        //    {
        //        var nuspecReader = packageArchiveReader.NuspecReader;
        //        var dependencyGroups = nuspecReader.GetDependencyGroups();
        //        Console.WriteLine($"Frameworks for package {packageId} version {version}:");
        //        foreach (var dependencyGroup in dependencyGroups)
        //        {
        //            Console.WriteLine($"- Framework TFM: {dependencyGroup.TargetFramework.GetShortFolderName()}");
        //        }
        //    }
        //}
    }

    //public void FindPackage(string packageId, string version)
    //{
    //    var repository = GetRepository();
    //    PackageSearchResource resource = repository.GetResource<PackageSearchResource>();
    //    SearchFilter searchFilter = new SearchFilter(includePrerelease: true);

    //    var results = resource.SearchAsync(
    //        "NuGet.Protocol",
    //        searchFilter,
    //        skip: 0,
    //        take: 1,
    //        NullLogger.Instance,
    //        CancellationToken.None)
    //        .Result;

    //    //var resource = repository.GetResource<FindPackageByIdResource>();
    //    //var versions = resource.GetAllVersionsAsync(packageId, new SourceCacheContext(), NullLogger.Instance, CancellationToken.None).Result;

    //    //if (versions.Contains(new NuGet.Versioning.NuGetVersion(version)))
    //    //{
    //    //    Console.WriteLine($"Package {packageId} version {version} found.");
    //    //}
    //    //else
    //    //{
    //    //    Console.WriteLine($"Package {packageId} version {version} not found.");
    //    //}
    //}
}
