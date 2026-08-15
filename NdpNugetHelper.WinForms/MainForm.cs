using NdpNugetHelper.Core;

namespace NdpNugetHelper.WinForms;

public partial class MainForm : Form
{
    public MainForm()
    {
        InitializeComponent();
    }

    private void MainForm_Load(object sender, EventArgs e)
    {
        var items = Enum.GetValues(typeof(Core.RepositoryTypes))
                        .Cast<Core.RepositoryTypes>()
                        .Select(rt => new RepositoryTypeItem(rt))
                        .ToList();

        comboBoxRepositoryType.DisplayMember = nameof(RepositoryTypeItem.Name);
        comboBoxRepositoryType.ValueMember = nameof(RepositoryTypeItem.RepositoryType);
        comboBoxRepositoryType.DataSource = items;

        textBoxRepositoryPath.Text = NugetHelperBuilder.OfficialNugetSource;

        var frameworks = NugetHelper.GetFrameworksList().ToArray();
        comboBoxDesiredFramework.Items.AddRange(frameworks);
    }

    private void buttonFind_Click(object sender, EventArgs e)
    {
        var helper = new NugetHelperBuilder()
            .UseRepository((RepositoryTypes)comboBoxRepositoryType.SelectedValue, textBoxRepositoryPath.Text)
            .Build();

        var foundVersion = 
            helper.FindHighestPackageVersionForFramework(
                textBoxPackageId.Text, 
                comboBoxDesiredFramework.Text);

        textBoxFoundVersion.Text = foundVersion?.ToString() ?? "Not found";
    }
}
