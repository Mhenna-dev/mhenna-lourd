using CarFleetManager.Controllers;
using CarFleetManager.UI;

namespace CarFleetManager.Views;

public partial class UsersForm : Form
{
    private readonly UsersController _controller = new();

    public UsersForm()
    {
        InitializeComponent();
        var access = _controller.CheckAdminAccess();
        if (!access.Success)
        {
            MessageBox.Show(access.ErrorMessage, "Accès refusé", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            Close();
            return;
        }

        UiHelper.StyleListForm(this, "Gestion utilisateurs");
        UiHelper.StyleGrid(grid);
        UiHelper.StyleAsSecondary(btnRefresh);
        UiHelper.StyleAsPrimary(btnAdd);
        UiHelper.StyleAsSecondary(btnEdit);
        UiHelper.StyleAsDanger(btnDelete);
        btnRefresh.Text = "Rafraîchir";
        btnAdd.Text = "Nouveau compte";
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
        if (new UserEditForm().ShowDialog() == DialogResult.OK) LoadData();
    }

    private void btnEdit_Click(object sender, EventArgs e)
    {
        if (grid.CurrentRow?.Cells["Id"].Value is not int id) return;
        var user = _controller.GetById(id);
        if (user == null) return;
        if (new UserEditForm(user).ShowDialog() == DialogResult.OK) LoadData();
    }

    private void btnDelete_Click(object sender, EventArgs e)
    {
        if (grid.CurrentRow?.Cells["Id"].Value is not int id) return;
        if (MessageBox.Show("Supprimer cet utilisateur ?", "Confirmation", MessageBoxButtons.YesNo, MessageBoxIcon.Warning) != DialogResult.Yes)
            return;
        var result = _controller.Delete(id);
        if (!result.Success) MessageBox.Show(result.ErrorMessage, "Erreur", MessageBoxButtons.OK, MessageBoxIcon.Warning);
        LoadData();
    }
}
