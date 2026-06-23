using CarFleetManager.Controllers;
using CarFleetManager.UI;

namespace CarFleetManager.Views;

public partial class ConsumptionForm : Form
{
    private readonly ConsumptionController _controller = new();

    public ConsumptionForm()
    {
        InitializeComponent();
        UiHelper.StyleListForm(this, "Gestion de consommation");
        UiHelper.StyleGrid(grid);
        UiHelper.StyleAsSecondary(btnRefresh);
        UiHelper.StyleAsPrimary(btnAdd);
        UiHelper.StyleAsSecondary(btnEdit);
        UiHelper.StyleAsDanger(btnDelete);
        btnRefresh.Text = "Rafraîchir";
        btnAdd.Text = "Nouvelle entrée";
        LoadData();
    }

    private void LoadData()
    {
        grid.DataSource = _controller.Index();
        UiHelper.NormalizeGridColumns(grid);
    }

    private void btnRefresh_Click(object sender, EventArgs e) => LoadData();

    private void btnAdd_Click(object sender, EventArgs e)
    {
        if (new ConsumptionEditForm().ShowDialog() == DialogResult.OK)
            LoadData();
    }

    private void btnEdit_Click(object sender, EventArgs e)
    {
        if (grid.CurrentRow?.Cells["Id"].Value is not int id) return;
        var item = _controller.GetById(id);
        if (item == null) return;
        if (new ConsumptionEditForm(item).ShowDialog() == DialogResult.OK)
            LoadData();
    }

    private void btnDelete_Click(object sender, EventArgs e)
    {
        if (grid.CurrentRow?.Cells["Id"].Value is not int id) return;
        if (MessageBox.Show("Supprimer cette consommation ?", "Confirmation", MessageBoxButtons.YesNo, MessageBoxIcon.Warning) != DialogResult.Yes)
            return;
        _controller.Delete(id);
        LoadData();
    }
}
