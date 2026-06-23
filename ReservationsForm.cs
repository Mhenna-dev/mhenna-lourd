using CarFleetManager.Controllers;
using CarFleetManager.UI;

namespace CarFleetManager.Views;

public partial class ReservationsForm : Form
{
    private readonly ReservationsController _controller = new();
    public ReservationsForm()
    {
        InitializeComponent();
        UiHelper.StyleListForm(this, "Gestion des réservations");
        UiHelper.StyleGrid(grid);
        UiHelper.StyleAsSecondary(btnRefresh);
        UiHelper.StyleAsPrimary(btnEdit);
        UiHelper.StyleAsDanger(btnCancel);
        UiHelper.StyleAsPrimary(btnComplete);
        UiHelper.StyleAsDanger(btnDelete);
        btnRefresh.Text = "Rafraîchir";
        btnEdit.Text = "Modifier";
        btnCancel.Text = "Annuler";
        btnComplete.Text = "Clôturer";

        LoadData();
    }

    private void LoadData()
    {
        grid.DataSource = _controller.Index();
        UiHelper.NormalizeGridColumns(grid);
        if (grid.Columns.Contains("RawStatus")) grid.Columns["RawStatus"]!.Visible = false;
        if (grid.Columns.Contains("UserId")) grid.Columns["UserId"]!.Visible = false;
        if (grid.Columns.Contains("CarName")) grid.Columns["CarName"]!.HeaderText = "Voiture";
        if (grid.Columns.Contains("UserName")) grid.Columns["UserName"]!.HeaderText = "Créée par";
        if (grid.Columns.Contains("CustomerName")) grid.Columns["CustomerName"]!.HeaderText = "Client";
        if (grid.Columns.Contains("CustomerPhone")) grid.Columns["CustomerPhone"]!.HeaderText = "Téléphone";
        if (grid.Columns.Contains("CustomerEmail")) grid.Columns["CustomerEmail"]!.HeaderText = "Email";
        if (grid.Columns.Contains("StartDate")) grid.Columns["StartDate"]!.HeaderText = "Début";
        if (grid.Columns.Contains("EndDate")) grid.Columns["EndDate"]!.HeaderText = "Fin";
        if (grid.Columns.Contains("TotalCost")) grid.Columns["TotalCost"]!.HeaderText = "Coût total";
        if (grid.Columns.Contains("Status")) grid.Columns["Status"]!.HeaderText = "Statut";
    }

    private int? SelectedId() => grid.CurrentRow?.Cells["Id"].Value is int id ? id : null;

    private void btnRefresh_Click(object sender, EventArgs e) => LoadData();

    private void btnEdit_Click(object sender, EventArgs e)
    {
        var id = SelectedId();
        if (id == null) return;
        var reservation = _controller.GetById(id.Value);
        if (reservation == null) return;

        var carController = new CarsController();
        var car = carController.GetById(reservation.CarId);
        if (car == null) return;

        if (new ReserveForm(car, reservation).ShowDialog() == DialogResult.OK)
            LoadData();
    }

    private void btnCancel_Click(object sender, EventArgs e)
    {
        var id = SelectedId();
        if (id == null) return;
        if (MessageBox.Show("Annuler cette réservation ?", "Confirmation", MessageBoxButtons.YesNo, MessageBoxIcon.Question) != DialogResult.Yes)
            return;
        var result = _controller.Cancel(id.Value);
        if (!result.Success) MessageBox.Show(result.ErrorMessage, "Erreur", MessageBoxButtons.OK, MessageBoxIcon.Warning);
        LoadData();
    }

    private void btnComplete_Click(object sender, EventArgs e)
    {
        var id = SelectedId();
        if (id == null) return;
        if (MessageBox.Show("Marquer comme terminée ?", "Confirmation", MessageBoxButtons.YesNo, MessageBoxIcon.Question) != DialogResult.Yes)
            return;
        var result = _controller.Complete(id.Value);
        if (!result.Success) MessageBox.Show(result.ErrorMessage, "Erreur", MessageBoxButtons.OK, MessageBoxIcon.Warning);
        LoadData();
    }

    private void btnDelete_Click(object sender, EventArgs e)
    {
        var id = SelectedId();
        if (id == null) return;
        if (MessageBox.Show("Supprimer cette réservation ?", "Confirmation", MessageBoxButtons.YesNo, MessageBoxIcon.Warning) != DialogResult.Yes)
            return;
        var result = _controller.Delete(id.Value);
        if (!result.Success) MessageBox.Show(result.ErrorMessage, "Erreur", MessageBoxButtons.OK, MessageBoxIcon.Warning);
        LoadData();
    }
}
