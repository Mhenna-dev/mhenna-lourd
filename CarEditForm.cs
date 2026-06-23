using CarFleetManager.Controllers;
using CarFleetManager.Models;
using CarFleetManager.UI;

namespace CarFleetManager.Views;

public partial class CarEditForm : Form
{
    private readonly CarsController _controller = new();
    private readonly Car _car;

    public CarEditForm() : this(new Car()) { }

    public CarEditForm(Car car)
    {
        _car = car;
        InitializeComponent();
        UiHelper.StyleDialog(this);
        lblFormTitle.Text = car.Id == 0 ? "Ajouter une voiture" : "Modifier une voiture";
        Text = lblFormTitle.Text;

        txtBrand.Text = car.Brand;
        txtModele.Text = car.Modele;
        txtPlate.Text = car.LicensePlate;
        numYear.Value = car.Year > 0 ? car.Year : DateTime.Today.Year;
        numRate.Value = car.DailyRate;
        chkAvailable.Checked = car.IsAvailable;

        UiHelper.StyleInput(txtBrand);
        UiHelper.StyleInput(txtModele);
        UiHelper.StyleInput(txtPlate);
        UiHelper.StyleInput(numYear);
        UiHelper.StyleInput(numRate);
        UiHelper.StyleAsPrimary(btnSave);
        UiHelper.StyleAsSecondary(btnCancel);
        CancelButton = btnCancel;
    }

    private void btnSave_Click(object sender, EventArgs e)
    {
        _car.Brand = txtBrand.Text.Trim();
        _car.Modele = txtModele.Text.Trim();
        _car.LicensePlate = txtPlate.Text.Trim();
        _car.Year = (int)numYear.Value;
        _car.DailyRate = numRate.Value;
        _car.IsAvailable = chkAvailable.Checked;

        var result = _car.Id == 0 ? _controller.Create(_car) : _controller.Update(_car);
        if (!result.Success)
        {
            MessageBox.Show(result.ErrorMessage, "Erreur", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            return;
        }

        DialogResult = DialogResult.OK;
        Close();
    }

    private void tbl_Paint(object sender, PaintEventArgs e)
    {

    }
}
