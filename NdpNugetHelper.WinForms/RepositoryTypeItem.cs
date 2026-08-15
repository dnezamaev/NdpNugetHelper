namespace NdpNugetHelper.WinForms
{
    public class RepositoryTypeItem
    {
        public Core.RepositoryTypes RepositoryType { get; set; }
        public string Name { get; set; }

        public RepositoryTypeItem(Core.RepositoryTypes repositoryType, string? name = null)
        {
            RepositoryType = repositoryType;
            Name = string.IsNullOrWhiteSpace(name) ? repositoryType.ToString() : name!;
        }

        public override string ToString() => Name;
    }
}