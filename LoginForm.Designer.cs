namespace CarFleetManager.Views;

partial class LoginForm
{
    private System.ComponentModel.IContainer components = null;
    private Panel panelLeft;
    private Label lblIcon;
    private Label lblBrand;
    private Label lblTagline;
    private Panel panelRight;
    private Label lblTitle;
    private Label lblSubtitle;
    private Label lblUsername;
    private TextBox txtUsername;
    private Label lblPassword;
    private TextBox txtPassword;
    private Label lblError;
    private Button btnLogin;

    protected override void Dispose(bool disposing)
    {
        if (disposing && components != null) components.Dispose();
        base.Dispose(disposing);
    }

    private void InitializeComponent()
    {
        panelLeft = new Panel();
        lblTagline = new Label();
        lblBrand = new Label();
        lblIcon = new Label();
        panelRight = new Panel();
        btnLogin = new Button();
        lblError = new Label();
        txtPassword = new TextBox();
        lblPassword = new Label();
        txtUsername = new TextBox();
        lblUsername = new Label();
        lblSubtitle = new Label();
        lblTitle = new Label();
        panelLeft.SuspendLayout();
        panelRight.SuspendLayout();
        SuspendLayout();
        // 
        // panelLeft
        // 
        panelLeft.BackColor = Color.FromArgb(17, 94, 89);
        panelLeft.Controls.Add(lblTagline);
        panelLeft.Controls.Add(lblBrand);
        panelLeft.Controls.Add(lblIcon);
        panelLeft.Dock = DockStyle.Left;
        panelLeft.Location = new Point(0, 0);
        panelLeft.Name = "panelLeft";
        panelLeft.Size = new Size(380, 560);
        panelLeft.TabIndex = 0;
        panelLeft.Paint += panelLeft_Paint;
        // 
        // lblIcon
        // 
        lblIcon.AutoSize = true;
        lblIcon.Font = new Font("Segoe UI", 42F);
        lblIcon.ForeColor = Color.White;
        lblIcon.Location = new Point(40, 70);
        lblIcon.Name = "lblIcon";
        lblIcon.Text = "\U0001f9ed";
        // 
        // lblBrand
        // 
        lblBrand.AutoSize = true;
        lblBrand.Font = new Font("Segoe UI Semibold", 22F, FontStyle.Bold);
        lblBrand.ForeColor = Color.White;
        lblBrand.Location = new Point(40, 180);
        lblBrand.Name = "lblBrand";
        lblBrand.Text = "FLEET\nMANAGER";
        // 
        // lblTagline
        // 
        lblTagline.AutoSize = true;
        lblTagline.Font = new Font("Segoe UI", 10F);
        lblTagline.ForeColor = Color.FromArgb(203, 213, 225);
        lblTagline.Location = new Point(40, 320);
        lblTagline.Name = "lblTagline";
        lblTagline.Text = "Une expérience plus nette,\nplus rapide et plus pro\npour votre flotte.";
        // 
        // panelRight
        // 
        panelRight.BackColor = Color.FromArgb(255, 251, 245);
        panelRight.Controls.Add(btnLogin);
        panelRight.Controls.Add(lblError);
        panelRight.Controls.Add(txtPassword);
        panelRight.Controls.Add(lblPassword);
        panelRight.Controls.Add(txtUsername);
        panelRight.Controls.Add(lblUsername);
        panelRight.Controls.Add(lblSubtitle);
        panelRight.Controls.Add(lblTitle);
        panelRight.Dock = DockStyle.Fill;
        panelRight.Location = new Point(380, 0);
        panelRight.Name = "panelRight";
        panelRight.Padding = new Padding(56, 0, 56, 0);
        panelRight.Size = new Size(520, 560);
        panelRight.TabIndex = 1;
        // 
        // lblTitle
        // 
        lblTitle.AutoSize = true;
        lblTitle.Font = new Font("Segoe UI Semibold", 16F, FontStyle.Bold);
        lblTitle.ForeColor = Color.FromArgb(67, 20, 7);
        lblTitle.Location = new Point(56, 80);
        lblTitle.Name = "lblTitle";
        lblTitle.Text = "Bienvenue";
        // 
        // lblSubtitle
        // 
        lblSubtitle.AutoSize = true;
        lblSubtitle.Font = new Font("Segoe UI", 10F);
        lblSubtitle.ForeColor = Color.FromArgb(120, 53, 15);
        lblSubtitle.Location = new Point(56, 120);
        lblSubtitle.Name = "lblSubtitle";
        lblSubtitle.Text = "Connectez-vous pour ouvrir votre espace";
        // 
        // lblUsername
        // 
        lblUsername.AutoSize = true;
        lblUsername.Font = new Font("Segoe UI Semibold", 11F, FontStyle.Bold);
        lblUsername.ForeColor = Color.FromArgb(67, 20, 7);
        lblUsername.Location = new Point(56, 180);
        lblUsername.Name = "lblUsername";
        lblUsername.Text = "Nom d'utilisateur";
        // 
        // txtUsername
        // 
        txtUsername.Location = new Point(56, 208);
        txtUsername.Name = "txtUsername";
        txtUsername.Size = new Size(340, 23);
        txtUsername.TabIndex = 0;
        // 
        // lblPassword
        // 
        lblPassword.AutoSize = true;
        lblPassword.Font = new Font("Segoe UI Semibold", 11F, FontStyle.Bold);
        lblPassword.ForeColor = Color.FromArgb(67, 20, 7);
        lblPassword.Location = new Point(56, 258);
        lblPassword.Name = "lblPassword";
        lblPassword.Text = "Mot de passe";
        // 
        // txtPassword
        // 
        txtPassword.Location = new Point(56, 286);
        txtPassword.Name = "txtPassword";
        txtPassword.Size = new Size(340, 23);
        txtPassword.TabIndex = 1;
        txtPassword.UseSystemPasswordChar = true;
        // 
        // lblError
        // 
        lblError.AutoSize = true;
        lblError.Location = new Point(56, 330);
        lblError.MaximumSize = new Size(340, 0);
        lblError.Name = "lblError";
        lblError.Text = "";
        // 
        // btnLogin
        // 
        btnLogin.Location = new Point(56, 366);
        btnLogin.Name = "btnLogin";
        btnLogin.Size = new Size(340, 46);
        btnLogin.TabIndex = 2;
        btnLogin.Text = "Entrer";
        btnLogin.Click += btnLogin_Click;
        // 
        // LoginForm
        // 
        AutoScaleDimensions = new SizeF(7F, 15F);
        AutoScaleMode = AutoScaleMode.Font;
        BackColor = Color.FromArgb(255, 251, 245);
        ClientSize = new Size(900, 560);
        Controls.Add(panelRight);
        Controls.Add(panelLeft);
        FormBorderStyle = FormBorderStyle.FixedSingle;
        MaximizeBox = false;
        Name = "LoginForm";
        StartPosition = FormStartPosition.CenterScreen;
        Text = "Fleet Studio";
        panelLeft.ResumeLayout(false);
        panelLeft.PerformLayout();
        panelRight.ResumeLayout(false);
        panelRight.PerformLayout();
        ResumeLayout(false);
    }

    private void panelLeft_Paint(object sender, PaintEventArgs e)
    {
        using var brush = new SolidBrush(Color.FromArgb(249, 115, 22));
        e.Graphics.FillEllipse(brush, -80, -80, 260, 260);
        using var brush2 = new SolidBrush(Color.FromArgb(55, 20, 184, 166));
        e.Graphics.FillEllipse(brush2, 220, 360, 200, 200);
    }
}
