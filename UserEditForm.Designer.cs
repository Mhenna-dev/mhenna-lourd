namespace CarFleetManager.Views;

partial class UserEditForm
{
    private System.ComponentModel.IContainer components = null;
    private Panel panelHeader;
    private Label lblFormTitle;
    private Panel sepHeader;
    private Panel panelBody;
    private TableLayoutPanel tbl;
    private Label lblUsername;
    private TextBox txtUsername;
    private Label lblPassword;
    private TextBox txtPassword;
    private Label lblFullName;
    private TextBox txtFullName;
    private Label lblEmail;
    private TextBox txtEmail;
    private Label lblRole;
    private ComboBox cmbRole;
    private Panel panelFooter;
    private Panel sepFooter;
    private FlowLayoutPanel flowFooter;
    private Button btnSave;
    private Button btnCancel;

    protected override void Dispose(bool disposing)
    {
        if (disposing && components != null) components.Dispose();
        base.Dispose(disposing);
    }

    private void InitializeComponent()
    {
        panelHeader = new Panel();
        lblFormTitle = new Label();
        sepHeader = new Panel();
        panelBody = new Panel();
        tbl = new TableLayoutPanel();
        lblUsername = new Label();
        txtUsername = new TextBox();
        lblPassword = new Label();
        txtPassword = new TextBox();
        lblFullName = new Label();
        txtFullName = new TextBox();
        lblEmail = new Label();
        txtEmail = new TextBox();
        lblRole = new Label();
        cmbRole = new ComboBox();
        panelFooter = new Panel();
        flowFooter = new FlowLayoutPanel();
        btnSave = new Button();
        btnCancel = new Button();
        sepFooter = new Panel();
        panelHeader.SuspendLayout();
        panelBody.SuspendLayout();
        tbl.SuspendLayout();
        panelFooter.SuspendLayout();
        flowFooter.SuspendLayout();
        SuspendLayout();
        // 
        // panelHeader
        // 
        panelHeader.BackColor = Color.FromArgb(255, 255, 255);
        panelHeader.Controls.Add(lblFormTitle);
        panelHeader.Controls.Add(sepHeader);
        panelHeader.Dock = DockStyle.Top;
        panelHeader.Location = new Point(0, 0);
        panelHeader.Margin = new Padding(4, 5, 4, 5);
        panelHeader.Name = "panelHeader";
        panelHeader.Size = new Size(629, 113);
        panelHeader.TabIndex = 1;
        // 
        // lblFormTitle
        // 
        lblFormTitle.AutoSize = true;
        lblFormTitle.Font = new Font("Segoe UI Semibold", 15F, FontStyle.Bold);
        lblFormTitle.ForeColor = Color.FromArgb(67, 20, 7);
        lblFormTitle.Location = new Point(34, 33);
        lblFormTitle.Margin = new Padding(4, 0, 4, 0);
        lblFormTitle.Name = "lblFormTitle";
        lblFormTitle.Size = new Size(159, 41);
        lblFormTitle.TabIndex = 0;
        lblFormTitle.Text = "Utilisateur";
        // 
        // sepHeader
        // 
        sepHeader.BackColor = Color.FromArgb(254, 215, 170);
        sepHeader.Dock = DockStyle.Bottom;
        sepHeader.Location = new Point(0, 111);
        sepHeader.Margin = new Padding(4, 5, 4, 5);
        sepHeader.Name = "sepHeader";
        sepHeader.Size = new Size(629, 2);
        sepHeader.TabIndex = 1;
        // 
        // panelBody
        // 
        panelBody.BackColor = Color.FromArgb(255, 255, 255);
        panelBody.Controls.Add(tbl);
        panelBody.Dock = DockStyle.Fill;
        panelBody.Location = new Point(0, 113);
        panelBody.Margin = new Padding(4, 5, 4, 5);
        panelBody.Name = "panelBody";
        panelBody.Padding = new Padding(34, 30, 34, 20);
        panelBody.Size = new Size(629, 563);
        panelBody.TabIndex = 0;
        // 
        // tbl
        // 
        tbl.ColumnCount = 1;
        tbl.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
        tbl.Controls.Add(txtUsername, 0, 1);
        tbl.Controls.Add(lblPassword, 0, 2);
        tbl.Controls.Add(txtPassword, 0, 3);
        tbl.Controls.Add(lblFullName, 0, 4);
        tbl.Controls.Add(txtFullName, 0, 5);
        tbl.Controls.Add(lblEmail, 0, 6);
        tbl.Controls.Add(txtEmail, 0, 7);
        tbl.Controls.Add(lblRole, 0, 8);
        tbl.Controls.Add(cmbRole, 0, 9);
        tbl.Controls.Add(lblUsername, 0, 0);
        tbl.Dock = DockStyle.Fill;
        tbl.Location = new Point(34, 30);
        tbl.Margin = new Padding(4, 5, 4, 5);
        tbl.Name = "tbl";
        tbl.RowCount = 10;
        tbl.RowStyles.Add(new RowStyle());
        tbl.RowStyles.Add(new RowStyle());
        tbl.RowStyles.Add(new RowStyle());
        tbl.RowStyles.Add(new RowStyle());
        tbl.RowStyles.Add(new RowStyle());
        tbl.RowStyles.Add(new RowStyle());
        tbl.RowStyles.Add(new RowStyle());
        tbl.RowStyles.Add(new RowStyle());
        tbl.RowStyles.Add(new RowStyle());
        tbl.RowStyles.Add(new RowStyle());
        tbl.Size = new Size(561, 513);
        tbl.TabIndex = 0;
        // 
        // lblUsername
        // 
        lblUsername.AutoSize = true;
        lblUsername.ForeColor = Color.FromArgb(120, 53, 15);
        lblUsername.Location = new Point(0, 0);
        lblUsername.Margin = new Padding(0, 0, 0, 5);
        lblUsername.Name = "lblUsername";
        lblUsername.Size = new Size(148, 25);
        lblUsername.TabIndex = 0;
        lblUsername.Text = "Nom d'utilisateur";
        // 
        // txtUsername
        // 
        txtUsername.Dock = DockStyle.Fill;
        txtUsername.Location = new Point(0, 30);
        txtUsername.Margin = new Padding(0, 0, 0, 23);
        txtUsername.Name = "txtUsername";
        txtUsername.Size = new Size(561, 31);
        txtUsername.TabIndex = 1;
        // 
        // lblPassword
        // 
        lblPassword.AutoSize = true;
        lblPassword.ForeColor = Color.FromArgb(120, 53, 15);
        lblPassword.Location = new Point(0, 84);
        lblPassword.Margin = new Padding(0, 0, 0, 5);
        lblPassword.Name = "lblPassword";
        lblPassword.Size = new Size(120, 25);
        lblPassword.TabIndex = 2;
        lblPassword.Text = "Mot de passe";
        // 
        // txtPassword
        // 
        txtPassword.Dock = DockStyle.Fill;
        txtPassword.Location = new Point(0, 114);
        txtPassword.Margin = new Padding(0, 0, 0, 23);
        txtPassword.Name = "txtPassword";
        txtPassword.Size = new Size(561, 31);
        txtPassword.TabIndex = 2;
        txtPassword.UseSystemPasswordChar = true;
        // 
        // lblFullName
        // 
        lblFullName.AutoSize = true;
        lblFullName.ForeColor = Color.FromArgb(120, 53, 15);
        lblFullName.Location = new Point(0, 168);
        lblFullName.Margin = new Padding(0, 0, 0, 5);
        lblFullName.Name = "lblFullName";
        lblFullName.Size = new Size(122, 25);
        lblFullName.TabIndex = 3;
        lblFullName.Text = "Nom complet";
        // 
        // txtFullName
        // 
        txtFullName.Dock = DockStyle.Fill;
        txtFullName.Location = new Point(0, 198);
        txtFullName.Margin = new Padding(0, 0, 0, 23);
        txtFullName.Name = "txtFullName";
        txtFullName.Size = new Size(561, 31);
        txtFullName.TabIndex = 3;
        // 
        // lblEmail
        // 
        lblEmail.AutoSize = true;
        lblEmail.ForeColor = Color.FromArgb(120, 53, 15);
        lblEmail.Location = new Point(0, 252);
        lblEmail.Margin = new Padding(0, 0, 0, 5);
        lblEmail.Name = "lblEmail";
        lblEmail.Size = new Size(54, 25);
        lblEmail.TabIndex = 4;
        lblEmail.Text = "Email";
        // 
        // txtEmail
        // 
        txtEmail.Dock = DockStyle.Fill;
        txtEmail.Location = new Point(0, 282);
        txtEmail.Margin = new Padding(0, 0, 0, 23);
        txtEmail.Name = "txtEmail";
        txtEmail.Size = new Size(561, 31);
        txtEmail.TabIndex = 4;
        // 
        // lblRole
        // 
        lblRole.AutoSize = true;
        lblRole.ForeColor = Color.FromArgb(120, 53, 15);
        lblRole.Location = new Point(0, 336);
        lblRole.Margin = new Padding(0, 0, 0, 5);
        lblRole.Name = "lblRole";
        lblRole.Size = new Size(46, 25);
        lblRole.TabIndex = 5;
        lblRole.Text = "Rôle";
        // 
        // cmbRole
        // 
        cmbRole.Anchor = AnchorStyles.Left;
        cmbRole.DropDownStyle = ComboBoxStyle.DropDownList;
        cmbRole.Location = new Point(0, 423);
        cmbRole.Margin = new Padding(0);
        cmbRole.Name = "cmbRole";
        cmbRole.Size = new Size(215, 33);
        cmbRole.TabIndex = 5;
        // 
        // panelFooter
        // 
        panelFooter.BackColor = Color.FromArgb(255, 251, 245);
        panelFooter.Controls.Add(flowFooter);
        panelFooter.Controls.Add(sepFooter);
        panelFooter.Dock = DockStyle.Bottom;
        panelFooter.Location = new Point(0, 676);
        panelFooter.Margin = new Padding(4, 5, 4, 5);
        panelFooter.Name = "panelFooter";
        panelFooter.Padding = new Padding(23, 20, 23, 20);
        panelFooter.Size = new Size(629, 107);
        panelFooter.TabIndex = 2;
        // 
        // flowFooter
        // 
        flowFooter.Controls.Add(btnSave);
        flowFooter.Controls.Add(btnCancel);
        flowFooter.Dock = DockStyle.Fill;
        flowFooter.FlowDirection = FlowDirection.RightToLeft;
        flowFooter.Location = new Point(23, 22);
        flowFooter.Margin = new Padding(4, 5, 4, 5);
        flowFooter.Name = "flowFooter";
        flowFooter.Size = new Size(583, 65);
        flowFooter.TabIndex = 0;
        flowFooter.WrapContents = false;
        // 
        // btnSave
        // 
        btnSave.Location = new Point(383, 0);
        btnSave.Margin = new Padding(11, 0, 0, 0);
        btnSave.Name = "btnSave";
        btnSave.Size = new Size(200, 67);
        btnSave.TabIndex = 6;
        btnSave.Text = "Enregistrer";
        btnSave.Click += btnSave_Click;
        // 
        // btnCancel
        // 
        btnCancel.DialogResult = DialogResult.Cancel;
        btnCancel.Location = new Point(215, 0);
        btnCancel.Margin = new Padding(11, 0, 0, 0);
        btnCancel.Name = "btnCancel";
        btnCancel.Size = new Size(157, 67);
        btnCancel.TabIndex = 7;
        btnCancel.Text = "Annuler";
        // 
        // sepFooter
        // 
        sepFooter.BackColor = Color.FromArgb(254, 215, 170);
        sepFooter.Dock = DockStyle.Top;
        sepFooter.Location = new Point(23, 20);
        sepFooter.Margin = new Padding(4, 5, 4, 5);
        sepFooter.Name = "sepFooter";
        sepFooter.Size = new Size(583, 2);
        sepFooter.TabIndex = 1;
        // 
        // UserEditForm
        // 
        AutoScaleDimensions = new SizeF(10F, 25F);
        AutoScaleMode = AutoScaleMode.Font;
        BackColor = Color.FromArgb(255, 255, 255);
        ClientSize = new Size(629, 783);
        Controls.Add(panelBody);
        Controls.Add(panelHeader);
        Controls.Add(panelFooter);
        FormBorderStyle = FormBorderStyle.FixedDialog;
        Margin = new Padding(4, 5, 4, 5);
        MaximizeBox = false;
        MinimizeBox = false;
        Name = "UserEditForm";
        StartPosition = FormStartPosition.CenterParent;
        panelHeader.ResumeLayout(false);
        panelHeader.PerformLayout();
        panelBody.ResumeLayout(false);
        tbl.ResumeLayout(false);
        tbl.PerformLayout();
        panelFooter.ResumeLayout(false);
        flowFooter.ResumeLayout(false);
        ResumeLayout(false);
    }
}
