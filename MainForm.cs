using CarFleetManager.Controllers;
using CarFleetManager.Models.ViewModels;
using CarFleetManager.UI;

namespace CarFleetManager.Views;

public partial class MainForm : Form
{
    private readonly HomeController _controller = new();
    private readonly List<Button> _navButtons = [];

    public MainForm()
    {
        InitializeComponent();
        UiHelper.StyleMainForm(this);
        UiHelper.StyleAsDanger(btnLogout);

        lblUserName.Text = AppState.CurrentUser?.FullName ?? "";
        lblUserRole.Text = AppState.CurrentUser?.IsAdmin == true ? "● Administrateur" : "● Utilisateur";
        lblUserRole.ForeColor = AppState.CurrentUser?.IsAdmin == true ? Theme.Warning : Theme.Success;

        BuildNavigation();
        ShowDashboard();
    }

    private void BuildNavigation()
    {
        AddNav(btnNavDashboard, "Tableau de bord", "📊", ShowDashboard);
        AddNav(btnNavCars, "Voitures", "🚗", () => OpenForm<CarsForm>());
        AddNav(btnNavReservations, "Réservations", "📅", () => OpenForm<ReservationsForm>());
        AddNav(btnNavConsumption, "Consommation", "⛽", () => OpenForm<ConsumptionForm>());
        AddNav(btnNavReports, "Rapports", "📈", () => OpenForm<ReportsForm>());

        if (AppState.CurrentUser?.IsAdmin == true)
        {
            btnNavUsers.Visible = true;
            AddNav(btnNavUsers, "Utilisateurs", "👥", () => OpenForm<UsersForm>());
        }
    }

    private void AddNav(Button btn, string text, string icon, Action action)
    {
        btn.Text = $"   {icon}   {text}";
        btn.Click += (_, _) => { SetActiveNav(btn); action(); };
        _navButtons.Add(btn);
        if (_navButtons.Count == 1) SetActiveNav(btn);
    }

    private void SetActiveNav(Button btn)
    {
        foreach (var b in _navButtons)
            UiHelper.SetNavActive(b, b == btn);
    }

    private void ShowDashboard()
    {
        Text = "Fleet Studio — Tableau de bord";
        var model = _controller.GetDashboard();

        panelContent.SuspendLayout();
        panelContent.Controls.Clear();
        panelContent.BackColor = Theme.Background;

        var quickPanel = BuildQuickPanel();
        var statsPanel = BuildStatsPanel(model);
        var header = UiHelper.CreateHeader($"Bonjour {model.UserName}", "Vue synthétique de votre activité");

        // Ajout en ordre inverse : le dernier ajouté se place en haut (DockStyle.Top).
        panelContent.Controls.Add(quickPanel);
        panelContent.Controls.Add(statsPanel);
        panelContent.Controls.Add(header);

        panelContent.ResumeLayout(true);
    }

    private static TableLayoutPanel BuildStatsPanel(DashboardViewModel model)
    {
        var grid = new TableLayoutPanel
        {
            Dock = DockStyle.Top,
            Height = 152,
            ColumnCount = 4,
            RowCount = 1,
            BackColor = Color.Transparent,
            Padding = new Padding(0, 16, 0, 8)
        };
        for (int i = 0; i < 4; i++)
            grid.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 25f));
        grid.RowStyles.Add(new RowStyle(SizeType.Percent, 100f));

        AddStat(grid, 0, "Voitures totales", model.TotalCars.ToString(), Theme.Primary, "◆");
        AddStat(grid, 1, "Disponibles", model.AvailableCars.ToString(), Theme.Success, "●");
        AddStat(grid, 2, "Réservations actives", model.ActiveReservations.ToString(), Theme.Purple, "◉");
        AddStat(grid, 3, "Coût carburant", $"{model.TotalFuelCost:N0} €", Theme.Accent, "◈");
        return grid;
    }

    private static void AddStat(TableLayoutPanel grid, int col, string label, string value, Color accent, string icon)
    {
        var card = UiHelper.CreateStatCard(label, value, accent, icon);
        card.Dock = DockStyle.Fill;
        card.Margin = new Padding(col == 0 ? 0 : 8, 0, col == 3 ? 0 : 8, 0);
        grid.Controls.Add(card, col, 0);
    }

    private TableLayoutPanel BuildQuickPanel()
    {
        var card = new Panel
        {
            Dock = DockStyle.Top,
            Height = 168,
            BackColor = Theme.Surface,
            Padding = new Padding(24, 20, 24, 20),
            Margin = new Padding(0, 12, 0, 0)
        };
        card.Paint += (_, e) =>
        {
            using var pen = new Pen(Theme.Border);
            e.Graphics.DrawRectangle(pen, 0, 0, card.Width - 1, card.Height - 1);
        };

        var lblQuick = new Label
        {
            Text = "Lancement rapide",
            Font = Theme.FontSubHeading,
            ForeColor = Theme.TextPrimary,
            Dock = DockStyle.Top,
            Height = 32
        };

        var flow = new FlowLayoutPanel
        {
            Dock = DockStyle.Fill,
            FlowDirection = FlowDirection.LeftToRight,
            WrapContents = true,
            Padding = new Padding(0, 12, 0, 0),
            BackColor = Color.Transparent
        };

        var btnCars = UiHelper.PrimaryButton("Gérer les voitures");
        btnCars.Width = 220;
        btnCars.Click += (_, _) => OpenForm<CarsForm>();
        var btnReserve = UiHelper.CreateButton("Voir les réservations", Theme.PrimaryLight, Color.White, 220);
        btnReserve.Click += (_, _) => OpenForm<ReservationsForm>();
        var btnReports = UiHelper.SecondaryButton("Consulter les rapports");
        btnReports.Width = 220;
        btnReports.Click += (_, _) => OpenForm<ReportsForm>();

        flow.Controls.Add(btnCars);
        flow.Controls.Add(btnReserve);
        flow.Controls.Add(btnReports);

        card.Controls.Add(flow);
        card.Controls.Add(lblQuick);

        // Conteneur pour appliquer une marge supérieure au-dessus de la carte.
        var wrapper = new TableLayoutPanel
        {
            Dock = DockStyle.Top,
            Height = 188,
            ColumnCount = 1,
            RowCount = 1,
            BackColor = Color.Transparent,
            Padding = new Padding(0, 16, 0, 0)
        };
        wrapper.Controls.Add(card, 0, 0);
        return wrapper;
    }

    private void btnLogout_Click(object sender, EventArgs e)
    {
        new AccountController().Logout();
        Close();
    }

    private static void OpenForm<T>() where T : Form, new()
    {
        using var form = new T();
        form.ShowDialog();
    }
}
