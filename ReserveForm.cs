using CarFleetManager.Controllers;
using CarFleetManager.Models;
using CarFleetManager.UI;

namespace CarFleetManager.Views;

public partial class ReserveForm : Form
{
    private readonly CarsController _controller = new();
    private readonly ReservationsController _resController = new();
    private readonly Car _car;
    private readonly int _reservationId;

    public ReserveForm(Car car)
    {
        _car = car;
        _reservationId = 0;
        InitializeComponent();
        UiHelper.StyleDialog(this);
        lblCarName.Text = $"🚗  {car.Brand} {car.Modele}";
        lblCarPlate.Text = car.LicensePlate;
        dtStart.Value = DateTime.Today;
        dtEnd.Value = DateTime.Today.AddDays(1);
        UiHelper.StyleInput(txtCustomerName);
        UiHelper.StyleInput(txtCustomerPhone);
        UiHelper.StyleInput(txtCustomerEmail);
        UiHelper.StyleInput(dtStart);
        UiHelper.StyleInput(dtEnd);
        UiHelper.StyleAsPrimary(btnConfirm);
        UiHelper.StyleAsSecondary(btnCancel);
        CancelButton = btnCancel;
    }

    public ReserveForm(Car car, Reservation reservation)
    {
        _car = car;
        _reservationId = reservation.Id;
        InitializeComponent();
        UiHelper.StyleDialog(this);
        lblFormTitle.Text = "Modifier la réservation";
        Text = lblFormTitle.Text;
        lblCarName.Text = $"🚗  {car.Brand} {car.Modele}";
        lblCarPlate.Text = car.LicensePlate;
        
        txtCustomerName.Text = reservation.CustomerName;
        txtCustomerPhone.Text = reservation.CustomerPhone;
        txtCustomerEmail.Text = reservation.CustomerEmail;
        dtStart.Value = reservation.StartDate;
        dtEnd.Value = reservation.EndDate;

        UiHelper.StyleInput(txtCustomerName);
        UiHelper.StyleInput(txtCustomerPhone);
        UiHelper.StyleInput(txtCustomerEmail);
        UiHelper.StyleInput(dtStart);
        UiHelper.StyleInput(dtEnd);
        UiHelper.StyleAsPrimary(btnConfirm);
        UiHelper.StyleAsSecondary(btnCancel);
        CancelButton = btnCancel;
    }

    private void btnConfirm_Click(object sender, EventArgs e)
    {
        OperationResult result;
        if (_reservationId == 0)
        {
            result = _controller.Reserve(_car.Id, txtCustomerName.Text, txtCustomerPhone.Text, txtCustomerEmail.Text, dtStart.Value, dtEnd.Value);
        }
        else
        {
            result = _resController.Update(_reservationId, txtCustomerName.Text, txtCustomerPhone.Text, txtCustomerEmail.Text, dtStart.Value, dtEnd.Value);
        }

        if (!result.Success)
        {
            MessageBox.Show(result.ErrorMessage, "Erreur", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            return;
        }
        DialogResult = DialogResult.OK;
        Close();
    }
}
