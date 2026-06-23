using CarFleetManager.Controllers;
using CarFleetManager.UI;

namespace CarFleetManager.Views;

public partial class CarsForm : Form
{
    private readonly CarsController _controller = new();

    public CarsForm()
    {
        InitializeComponent();
        UiHelper.StyleListForm(this, "Gestion de voitures");
        UiHelper.StyleGrid(grid);
        UiHelper.StyleAsSecondary(btnRefresh);
        UiHelper.StyleAsPrimary(btnReserve);
        UiHelper.StyleAsPrimary(btnAdd);
        UiHelper.StyleAsSecondary(btnEdit);
        UiHelper.StyleAsDanger(btnDelete);
        btnReserve.Text = "Planifier";
        btnAdd.Text = "Nouveau";
        btnRefresh.Text = "Rafraîchir";

        LoadData();
    }

    private void LoadData()
    {
        grid.DataSource = _controller.Index();
        UiHelper.NormalizeGridColumns(grid);
    }

    private int? SelectedId() => grid.CurrentRow?.Cells["Id"].Value is int id ? id : null;

    private void btnRefresh_Click(object sender, EventArgs e) => LoadData();

    private void btnAdd_Click(object sender, EventArgs e)
    {
        if (new CarEditForm().ShowDialog() == DialogResult.OK) LoadData();
    }

    private void btnEdit_Click(object sender, EventArgs e)
    {
        var id = SelectedId();
        if (id == null) return;
        var car = _controller.GetById(id.Value);
        if (car == null) return;
        if (new CarEditForm(car).ShowDialog() == DialogResult.OK) LoadData();
    }

    private void btnDelete_Click(object sender, EventArgs e)
    {
        var id = SelectedId();
        if (id == null) return;
        if (MessageBox.Show("Supprimer cette voiture ?", "Confirmation", MessageBoxButtons.YesNo, MessageBoxIcon.Warning) != DialogResult.Yes)
            return;
        _controller.Delete(id.Value);
        LoadData();
    }

    private void btnReserve_Click(object sender, EventArgs e)
    {
        var id = SelectedId();
        if (id == null) return;
        var car = _controller.GetById(id.Value);
        if (car == null || !car.IsAvailable)
        {
            MessageBox.Show("Cette voiture n'est pas disponible.", "Réservation", MessageBoxButtons.OK, MessageBoxIcon.Information);
            return;
        }
        if (new ReserveForm(car).ShowDialog() == DialogResult.OK) LoadData();
    }
}
