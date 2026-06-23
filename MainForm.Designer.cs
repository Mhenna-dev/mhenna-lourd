namespace CarFleetManager.Views;

partial class MainForm
{
    private System.ComponentModel.IContainer components = null;
    private Panel panelSidebar;
    private Label lblLogo;
    private Panel panelUserCard;
    private Label lblUserName;
    private Label lblUserRole;
    private Button btnNavDashboard;
    private Button btnNavCars;
    private Button btnNavReservations;
    private Button btnNavConsumption;
    private Button btnNavReports;
    private Button btnNavUsers;
    private Button btnLogout;
    private Panel panelContent;

    protected override void Dispose(bool disposing)
    {
        if (disposing && components != null) components.Dispose();
        base.Dispose(disposing);
    }

    private void InitializeComponent()
    {
        panelSidebar = new Panel();
        lblLogo = new Label();
        panelUserCard = new Panel();
        lblUserName = new Label();
        lblUserRole = new Label();
        btnNavDashboard = new Button();
        btnNavCars = new Button();
        btnNavReservations = new Button();
        btnNavConsumption = new Button();
        btnNavReports = new Button();
        btnNavUsers = new Button();
        btnLogout = new Button();
        panelContent = new Panel();
        panelSidebar.SuspendLayout();
        panelUserCard.SuspendLayout();
        SuspendLayout();
        // 
        // panelSidebar
        // 
        panelSidebar.BackColor = Color.FromArgb(255, 247, 237);
        panelSidebar.Controls.Add(btnLogout);
        panelSidebar.Controls.Add(btnNavUsers);
        panelSidebar.Controls.Add(btnNavReports);
        panelSidebar.Controls.Add(btnNavConsumption);
        panelSidebar.Controls.Add(btnNavReservations);
        panelSidebar.Controls.Add(btnNavCars);
        panelSidebar.Controls.Add(btnNavDashboard);
        panelSidebar.Controls.Add(panelUserCard);
        panelSidebar.Controls.Add(lblLogo);
        panelSidebar.Dock = DockStyle.Left;
        panelSidebar.Location = new Point(0, 0);
        panelSidebar.Name = "panelSidebar";
        panelSidebar.Size = new Size(248, 720);
        panelSidebar.TabIndex = 0;
        // 
        // lblLogo
        // 
        lblLogo.AutoSize = true;
        lblLogo.Font = new Font("Segoe UI Semibold", 14F, FontStyle.Bold);
        lblLogo.ForeColor = Color.FromArgb(67, 20, 7);
        lblLogo.Location = new Point(20, 24);
        lblLogo.Name = "lblLogo";
        lblLogo.Size = new Size(150, 25);
        lblLogo.TabIndex = 0;
        lblLogo.Text = "Fleet Studio";
        // 
        // panelUserCard
        // 
        panelUserCard.BackColor = Color.FromArgb(255, 237, 213);
        panelUserCard.Controls.Add(lblUserName);
        panelUserCard.Controls.Add(lblUserRole);
        panelUserCard.Location = new Point(20, 72);
        panelUserCard.Name = "panelUserCard";
        panelUserCard.Padding = new Padding(14, 12, 14, 12);
        panelUserCard.Size = new Size(208, 76);
        panelUserCard.TabIndex = 1;
        // 
        // lblUserName
        // 
        lblUserName.AutoSize = true;
        lblUserName.Font = new Font("Segoe UI Semibold", 11F, FontStyle.Bold);
        lblUserName.ForeColor = Color.FromArgb(67, 20, 7);
        lblUserName.Location = new Point(14, 12);
        lblUserName.Name = "lblUserName";
        lblUserName.Size = new Size(120, 25);
        lblUserName.TabIndex = 0;
        lblUserName.Text = "Nom utilisateur";
        // 
        // lblUserRole
        // 
        lblUserRole.AutoSize = true;
        lblUserRole.Font = new Font("Segoe UI", 9F);
        lblUserRole.ForeColor = Color.FromArgb(120, 53, 15);
        lblUserRole.Location = new Point(14, 42);
        lblUserRole.Name = "lblUserRole";
        lblUserRole.Size = new Size(100, 20);
        lblUserRole.TabIndex = 1;
        lblUserRole.Text = "Role utilisateur";
        // 
        // btnNavDashboard
        // 
        btnNavDashboard.BackColor = Color.FromArgb(255, 247, 237);
        btnNavDashboard.FlatAppearance.BorderColor = Color.FromArgb(254, 215, 170);
        btnNavDashboard.FlatStyle = FlatStyle.Flat;
        btnNavDashboard.Font = new Font("Segoe UI", 10F);
        btnNavDashboard.ForeColor = Color.FromArgb(120, 53, 15);
        btnNavDashboard.Location = new Point(20, 176);
        btnNavDashboard.Name = "btnNavDashboard";
        btnNavDashboard.Size = new Size(208, 44);
        btnNavDashboard.TabIndex = 2;
        btnNavDashboard.Text = "Tableau de bord";
        btnNavDashboard.TextAlign = ContentAlignment.MiddleLeft;
        btnNavDashboard.UseVisualStyleBackColor = false;
        // 
        // btnNavCars
        // 
        btnNavCars.BackColor = Color.FromArgb(255, 247, 237);
        btnNavCars.FlatAppearance.BorderColor = Color.FromArgb(254, 215, 170);
        btnNavCars.FlatStyle = FlatStyle.Flat;
        btnNavCars.Font = new Font("Segoe UI", 10F);
        btnNavCars.ForeColor = Color.FromArgb(120, 53, 15);
        btnNavCars.Location = new Point(20, 228);
        btnNavCars.Name = "btnNavCars";
        btnNavCars.Size = new Size(208, 44);
        btnNavCars.TabIndex = 3;
        btnNavCars.Text = "Voitures";
        btnNavCars.TextAlign = ContentAlignment.MiddleLeft;
        btnNavCars.UseVisualStyleBackColor = false;
        // 
        // btnNavReservations
        // 
        btnNavReservations.BackColor = Color.FromArgb(255, 247, 237);
        btnNavReservations.FlatAppearance.BorderColor = Color.FromArgb(254, 215, 170);
        btnNavReservations.FlatStyle = FlatStyle.Flat;
        btnNavReservations.Font = new Font("Segoe UI", 10F);
        btnNavReservations.ForeColor = Color.FromArgb(120, 53, 15);
        btnNavReservations.Location = new Point(20, 280);
        btnNavReservations.Name = "btnNavReservations";
        btnNavReservations.Size = new Size(208, 44);
        btnNavReservations.TabIndex = 4;
        btnNavReservations.Text = "Reservations";
        btnNavReservations.TextAlign = ContentAlignment.MiddleLeft;
        btnNavReservations.UseVisualStyleBackColor = false;
        // 
        // btnNavConsumption
        // 
        btnNavConsumption.BackColor = Color.FromArgb(255, 247, 237);
        btnNavConsumption.FlatAppearance.BorderColor = Color.FromArgb(254, 215, 170);
        btnNavConsumption.FlatStyle = FlatStyle.Flat;
        btnNavConsumption.Font = new Font("Segoe UI", 10F);
        btnNavConsumption.ForeColor = Color.FromArgb(120, 53, 15);
        btnNavConsumption.Location = new Point(20, 332);
        btnNavConsumption.Name = "btnNavConsumption";
        btnNavConsumption.Size = new Size(208, 44);
        btnNavConsumption.TabIndex = 5;
        btnNavConsumption.Text = "Consommation";
        btnNavConsumption.TextAlign = ContentAlignment.MiddleLeft;
        btnNavConsumption.UseVisualStyleBackColor = false;
        // 
        // btnNavReports
        // 
        btnNavReports.BackColor = Color.FromArgb(255, 247, 237);
        btnNavReports.FlatAppearance.BorderColor = Color.FromArgb(254, 215, 170);
        btnNavReports.FlatStyle = FlatStyle.Flat;
        btnNavReports.Font = new Font("Segoe UI", 10F);
        btnNavReports.ForeColor = Color.FromArgb(120, 53, 15);
        btnNavReports.Location = new Point(20, 384);
        btnNavReports.Name = "btnNavReports";
        btnNavReports.Size = new Size(208, 44);
        btnNavReports.TabIndex = 6;
        btnNavReports.Text = "Rapports";
        btnNavReports.TextAlign = ContentAlignment.MiddleLeft;
        btnNavReports.UseVisualStyleBackColor = false;
        // 
        // btnNavUsers
        // 
        btnNavUsers.BackColor = Color.FromArgb(255, 247, 237);
        btnNavUsers.FlatAppearance.BorderColor = Color.FromArgb(254, 215, 170);
        btnNavUsers.FlatStyle = FlatStyle.Flat;
        btnNavUsers.Font = new Font("Segoe UI", 10F);
        btnNavUsers.ForeColor = Color.FromArgb(120, 53, 15);
        btnNavUsers.Location = new Point(20, 436);
        btnNavUsers.Name = "btnNavUsers";
        btnNavUsers.Size = new Size(208, 44);
        btnNavUsers.TabIndex = 7;
        btnNavUsers.Text = "Utilisateurs";
        btnNavUsers.TextAlign = ContentAlignment.MiddleLeft;
        btnNavUsers.UseVisualStyleBackColor = false;
        btnNavUsers.Visible = false;
        // 
        // btnLogout
        // 
        btnLogout.Anchor = AnchorStyles.Bottom | AnchorStyles.Left;
        btnLogout.BackColor = Color.FromArgb(255, 237, 213);
        btnLogout.FlatAppearance.BorderColor = Color.FromArgb(254, 215, 170);
        btnLogout.FlatStyle = FlatStyle.Flat;
        btnLogout.Font = new Font("Segoe UI", 10F);
        btnLogout.ForeColor = Color.FromArgb(120, 53, 15);
        btnLogout.Location = new Point(20, 656);
        btnLogout.Name = "btnLogout";
        btnLogout.Size = new Size(208, 44);
        btnLogout.TabIndex = 8;
        btnLogout.Text = "Deconnexion";
        btnLogout.UseVisualStyleBackColor = false;
        btnLogout.Click += btnLogout_Click;
        // 
        // panelContent
        // 
        panelContent.BackColor = Color.FromArgb(255, 251, 245);
        panelContent.Dock = DockStyle.Fill;
        panelContent.Location = new Point(248, 0);
        panelContent.Name = "panelContent";
        panelContent.Padding = new Padding(32, 28, 32, 28);
        panelContent.Size = new Size(872, 720);
        panelContent.TabIndex = 1;
        // 
        // MainForm
        // 
        AutoScaleDimensions = new SizeF(7F, 15F);
        AutoScaleMode = AutoScaleMode.Font;
        ClientSize = new Size(1120, 720);
        Controls.Add(panelContent);
        Controls.Add(panelSidebar);
        MinimumSize = new Size(1000, 650);
        Name = "MainForm";
        StartPosition = FormStartPosition.CenterScreen;
        Text = "Fleet Studio";
        panelSidebar.ResumeLayout(false);
        panelSidebar.PerformLayout();
        panelUserCard.ResumeLayout(false);
        panelUserCard.PerformLayout();
        ResumeLayout(false);
    }
}
