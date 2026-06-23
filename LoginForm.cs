using CarFleetManager.Controllers;
using CarFleetManager.UI;

namespace CarFleetManager.Views;

public partial class LoginForm : Form
{
    private readonly AccountController _controller = new();

    public LoginForm()
    {
        InitializeComponent();
        BackColor = Theme.Background;
        UiHelper.StyleTextBox(txtUsername);
        UiHelper.StyleTextBox(txtPassword);
        UiHelper.StyleAsPrimary(btnLogin);
        btnLogin.Font = Theme.FontSubHeading;
        lblError.ForeColor = Theme.Danger;
        AcceptButton = btnLogin;
    }

    private void btnLogin_Click(object sender, EventArgs e)
    {
        lblError.Text = "";
        var result = _controller.Login(txtUsername.Text, txtPassword.Text);
        if (!result.Success)
        {
            lblError.Text = result.ErrorMessage ?? "";
            return;
        }

        Hide();
        var main = new MainForm();
        main.FormClosed += (_, _) => 
        {
            if (AppState.CurrentUser == null)
            {
                // Si l'utilisateur est déconnecté, on vide le mot de passe et on réaffiche le login
                txtPassword.Text = "";
                Show();
            }
            else
            {
                // Sinon, l'application est simplement fermée (croix rouge)
                Close();
            }
        };
        main.Show();
    }
}
