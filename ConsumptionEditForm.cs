using CarFleetManager.Controllers;
using CarFleetManager.Models;
using CarFleetManager.UI;

namespace CarFleetManager.Views;

public partial class ConsumptionEditForm : Form
{
    private readonly ConsumptionController _controller = new();
    private readonly Consumption _item;

    public ConsumptionEditForm() : this(new Consumption { Date = DateTime.Today }) { }

    public ConsumptionEditForm(Consumption item)
    {
        _item = item;
        InitializeComponent();
        UiHelper.StyleDialog(this);
        lblFormTitle.Text = item.Id == 0 ? "Ajouter une consommation" : "Modifier une consommation";
        Text = lblFormTitle.Text;

        cmbCar.DataSource = _controller.GetCarsForSelect();
        cmbCar.DisplayMember = "Name";
        cmbCar.ValueMember = "Id";
        if (item.CarId > 0) cmbCar.SelectedValue = item.CarId;

        dtDate.Value = item.Date;
        numLiters.Value = item.Liters;
        numCost.Value = item.Cost;
        numMileage.Value = item.Mileage;
        txtNotes.Text = item.Notes ?? "";

        UiHelper.StyleInput(cmbCar);
        UiHelper.StyleInput(dtDate);
        UiHelper.StyleInput(numLiters);
        UiHelper.StyleInput(numCost);
        UiHelper.StyleInput(numMileage);
        UiHelper.StyleInput(txtNotes);
        UiHelper.StyleAsPrimary(btnSave);
        UiHelper.StyleAsSecondary(btnCancel);
        CancelButton = btnCancel;
    }

    private void btnSave_Click(object sender, EventArgs e)
    {
        if (cmbCar.SelectedValue is not int carId)
        {
            MessageBox.Show("Sélectionnez une voiture.", "Erreur", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            return;
        }

        _item.CarId = carId;
        _item.Date = dtDate.Value.Date;
        _item.Liters = numLiters.Value;
        _item.Cost = numCost.Value;
        _item.Mileage = (int)numMileage.Value;
        _item.Notes = txtNotes.Text.Trim();

        var result = _item.Id == 0 ? _controller.Create(_item) : _controller.Update(_item);
        if (!result.Success)
        {
            MessageBox.Show(result.ErrorMessage, "Erreur", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            return;
        }

        DialogResult = DialogResult.OK;
        Close();
    }

    private void panelBody_Paint(object sender, PaintEventArgs e)
    {

    }

    private void tbl_Paint(object sender, PaintEventArgs e)
    {

    }

    private void lblNotes_Click(object sender, EventArgs e)
    {

    }

    private void ConsumptionEditForm_Load(object sender, EventArgs e)
    {

    }
}
