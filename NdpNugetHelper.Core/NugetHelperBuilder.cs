using NuGet.Configuration;
using NuGet.Protocol;
using NuGet.Protocol.Core.Types;

namespace NdpNugetHelper.Core;

public sealed class NugetHelperBuilder
{
    private SourceRepository? _repository;

    public const string OfficialNugetSource = "https://api.nuget.org/v3/index.json";

    public NugetHelperBuilder UseOfficial()
    {
        return UseNetwork(OfficialNugetSource);
    }

    public NugetHelperBuilder UseNetwork(string source)
    {
        _repository = Repository.Factory.GetCoreV3(source);
        return this;
    }

    public NugetHelperBuilder UseDirectory(string path)
    {
        var packageSource = new PackageSource(path);
        _repository = Repository.Factory.GetCoreV3(packageSource);
        return this;
    }

    public NugetHelperBuilder UseRepository(SourceRepository repository)
    {
        _repository = repository;
        return this;
    }

    public NugetHelperBuilder UseRepository(RepositoryTypes repositoryType, string path)
    {
        switch (repositoryType)
        {
            case RepositoryTypes.Network:
                return UseNetwork(path);
            case RepositoryTypes.Directory:
                return UseDirectory(path);
            default:
                throw new ArgumentOutOfRangeException(nameof(repositoryType), repositoryType, "Unknown repository type");
        }
    }

    public NugetHelper Build()
    {
        var helper = new NugetHelper();
        helper.RepositoryUsed = _repository ?? throw new InvalidOperationException("RepositoryUsed is not set.");
        return helper;
    }
}
