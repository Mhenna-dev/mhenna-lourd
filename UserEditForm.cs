using CarFleetManager.Controllers;
using CarFleetManager.Models;
using CarFleetManager.UI;

namespace CarFleetManager.Views;

public partial class UserEditForm : Form
{
    private readonly UsersController _controller = new();
    private readonly User _user;

    public UserEditForm() : this(new User { Role = 0 }) { }

    public UserEditForm(User user)
    {
        _user = user;
        InitializeComponent();
        UiHelper.StyleDialog(this);
        lblFormTitle.Text = user.Id == 0 ? "Ajouter un utilisateur" : "Modifier un utilisateur";
        Text = lblFormTitle.Text;

        txtUsername.Text = user.Username;
        // On laisse le champ mot de passe vide en modification pour ne pas afficher le hash.
        txtFullName.Text = user.FullName;
        txtEmail.Text = user.Email;
        cmbRole.Items.AddRange(["Standard", "Administrateur"]);
        cmbRole.SelectedIndex = user.IsAdmin ? 1 : 0;

        UiHelper.StyleInput(txtUsername);
        UiHelper.StyleInput(txtPassword);
        UiHelper.StyleInput(txtFullName);
        UiHelper.StyleInput(txtEmail);
        UiHelper.StyleInput(cmbRole);
        UiHelper.StyleAsPrimary(btnSave);
        UiHelper.StyleAsSecondary(btnCancel);
        CancelButton = btnCancel;
    }

    private void btnSave_Click(object sender, EventArgs e)
    {
        _user.Username = txtUsername.Text.Trim();
        
        // On met à jour le mot de passe uniquement s'il est saisi (pour un ajout, ou pour le changer)
        if (!string.IsNullOrWhiteSpace(txtPassword.Text))
        {
            _user.Password = BCrypt.Net.BCrypt.HashPassword(txtPassword.Text);
        }
        else if (_user.Id == 0)
        {
            MessageBox.Show("Le mot de passe est obligatoire pour un nouvel utilisateur.", "Erreur", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            return;
        }

        _user.FullName = txtFullName.Text.Trim();
        _user.Email = txtEmail.Text.Trim();
        _user.Role = cmbRole.SelectedIndex == 1 ? 1 : 0;

        var result = _user.Id == 0 ? _controller.Create(_user) : _controller.Update(_user);
        if (!result.Success)
        {
            MessageBox.Show(result.ErrorMessage, "Erreur", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            return;
        }

        DialogResult = DialogResult.OK;
        Close();
    }
}
