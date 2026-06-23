using CarFleetManager.Controllers;
using CarFleetManager.UI;

namespace CarFleetManager.Views;

public partial class ReportsForm : Form
{
    public ReportsForm()
    {
        InitializeComponent();
        UiHelper.StyleListForm(this, "Insights");
        Size = new Size(1050, 650);
        UiHelper.StyleGrid(gridReservations);
        UiHelper.StyleGrid(gridConsumptions);
        lblTitle.Text = "Insights";
        lblSubtitle.Text = "Indicateurs globaux et tendances de la flotte";
        lblReservations.Text = "Historique des réservations";
        lblConsumptions.Text = "Consommation récente";
        LoadData();
    }

    private void LoadData()
    {
        var model = new ReportsController().Index();

        panelStats.Controls.Clear();
        panelStats.Controls.Add(UiHelper.CreateStatCard("Revenus", $"{model.TotalRevenue:N0} €", Theme.Success, "●"));
        panelStats.Controls.Add(UiHelper.CreateStatCard("Carburant", $"{model.TotalFuelCost:N0} €", Theme.Warning, "◆"));
        panelStats.Controls.Add(UiHelper.CreateStatCard("Litres", $"{model.TotalLiters:N0} L", Theme.Primary, "◈"));
        panelStats.Controls.Add(UiHelper.CreateStatCard("Actives", model.ActiveReservations.ToString(), Theme.Purple, "◉"));

        gridReservations.DataSource = model.Reservations;
        gridConsumptions.DataSource = model.RecentConsumptions;
        UiHelper.NormalizeGridColumns(gridReservations, hideIdColumn: false);
        UiHelper.NormalizeGridColumns(gridConsumptions, hideIdColumn: false);

        if (gridReservations.Columns.Contains("RawStatus")) gridReservations.Columns["RawStatus"]!.Visible = false;
        if (gridReservations.Columns.Contains("UserId")) gridReservations.Columns["UserId"]!.Visible = false;
        if (gridReservations.Columns.Contains("CarName")) gridReservations.Columns["CarName"]!.HeaderText = "Voiture";
        if (gridReservations.Columns.Contains("UserName")) gridReservations.Columns["UserName"]!.HeaderText = "Créée par";
        if (gridReservations.Columns.Contains("CustomerName")) gridReservations.Columns["CustomerName"]!.HeaderText = "Client";
        if (gridReservations.Columns.Contains("CustomerPhone")) gridReservations.Columns["CustomerPhone"]!.HeaderText = "Téléphone";
        if (gridReservations.Columns.Contains("CustomerEmail")) gridReservations.Columns["CustomerEmail"]!.HeaderText = "Email";
        if (gridReservations.Columns.Contains("StartDate")) gridReservations.Columns["StartDate"]!.HeaderText = "Début";
        if (gridReservations.Columns.Contains("EndDate")) gridReservations.Columns["EndDate"]!.HeaderText = "Fin";
        if (gridReservations.Columns.Contains("TotalCost")) gridReservations.Columns["TotalCost"]!.HeaderText = "Coût total";
        if (gridReservations.Columns.Contains("Status")) gridReservations.Columns["Status"]!.HeaderText = "Statut";

        if (gridConsumptions.Columns.Contains("CarName")) gridConsumptions.Columns["CarName"]!.HeaderText = "Voiture";
        if (gridConsumptions.Columns.Contains("Liters")) gridConsumptions.Columns["Liters"]!.HeaderText = "Litres";
        if (gridConsumptions.Columns.Contains("Cost")) gridConsumptions.Columns["Cost"]!.HeaderText = "Coût";
        if (gridConsumptions.Columns.Contains("Mileage")) gridConsumptions.Columns["Mileage"]!.HeaderText = "Kilométrage";
    }
}
