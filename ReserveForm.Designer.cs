namespace CarFleetManager.Views;

partial class ReserveForm
{
    private System.ComponentModel.IContainer components = null;
    private Panel panelHeader;
    private Label lblFormTitle;
    private Panel sepHeader;
    private Panel panelBody;
    private TableLayoutPanel tbl;
    private Panel panelCarInfo;
    private Label lblCarName;
    private Label lblCarPlate;

    private Label lblCustomerName;
    private TextBox txtCustomerName;
    private Label lblCustomerPhone;
    private TextBox txtCustomerPhone;
    private Label lblCustomerEmail;
    private TextBox txtCustomerEmail;

    private Label lblStart;
    private DateTimePicker dtStart;
    private Label lblEnd;
    private DateTimePicker dtEnd;
    private Panel panelFooter;
    private Panel sepFooter;
    private FlowLayoutPanel flowFooter;
    private Button btnConfirm;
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
        panelCarInfo = new Panel();
        lblCarName = new Label();
        lblCarPlate = new Label();

        lblCustomerName = new Label();
        txtCustomerName = new TextBox();
        lblCustomerPhone = new Label();
        txtCustomerPhone = new TextBox();
        lblCustomerEmail = new Label();
        txtCustomerEmail = new TextBox();

        lblStart = new Label();
        dtStart = new DateTimePicker();
        lblEnd = new Label();
        dtEnd = new DateTimePicker();
        panelFooter = new Panel();
        sepFooter = new Panel();
        flowFooter = new FlowLayoutPanel();
        btnConfirm = new Button();
        btnCancel = new Button();
        panelHeader.SuspendLayout();
        panelBody.SuspendLayout();
        tbl.SuspendLayout();
        panelCarInfo.SuspendLayout();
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
        panelHeader.Height = 68;
        panelHeader.Name = "panelHeader";
        // 
        // lblFormTitle
        // 
        lblFormTitle.AutoSize = true;
        lblFormTitle.Font = new Font("Segoe UI Semibold", 15F, FontStyle.Bold);
        lblFormTitle.ForeColor = Color.FromArgb(67, 20, 7);
        lblFormTitle.Location = new Point(24, 20);
        lblFormTitle.Name = "lblFormTitle";
        lblFormTitle.Text = "Réserver une voiture";
        // 
        // sepHeader
        // 
        sepHeader.BackColor = Color.FromArgb(254, 215, 170);
        sepHeader.Dock = DockStyle.Bottom;
        sepHeader.Height = 1;
        sepHeader.Name = "sepHeader";
        // 
        // panelBody
        // 
        panelBody.BackColor = Color.FromArgb(255, 255, 255);
        panelBody.Controls.Add(tbl);
        panelBody.Dock = DockStyle.Fill;
        panelBody.Name = "panelBody";
        panelBody.Padding = new Padding(24, 18, 24, 12);
        // 
        // tbl
        // 
        tbl.ColumnCount = 1;
        tbl.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
        tbl.Controls.Add(panelCarInfo, 0, 0);

        tbl.Controls.Add(lblCustomerName, 0, 1);
        tbl.Controls.Add(txtCustomerName, 0, 2);
        tbl.Controls.Add(lblCustomerPhone, 0, 3);
        tbl.Controls.Add(txtCustomerPhone, 0, 4);
        tbl.Controls.Add(lblCustomerEmail, 0, 5);
        tbl.Controls.Add(txtCustomerEmail, 0, 6);

        tbl.Controls.Add(lblStart, 0, 7);
        tbl.Controls.Add(dtStart, 0, 8);
        tbl.Controls.Add(lblEnd, 0, 9);
        tbl.Controls.Add(dtEnd, 0, 10);
        tbl.Dock = DockStyle.Fill;
        tbl.Name = "tbl";
        tbl.RowCount = 11;
        tbl.RowStyles.Add(new RowStyle(SizeType.Absolute, 84F));
        tbl.RowStyles.Add(new RowStyle(SizeType.AutoSize));
        tbl.RowStyles.Add(new RowStyle(SizeType.AutoSize));
        tbl.RowStyles.Add(new RowStyle(SizeType.AutoSize));
        tbl.RowStyles.Add(new RowStyle(SizeType.AutoSize));
        tbl.RowStyles.Add(new RowStyle(SizeType.AutoSize));
        tbl.RowStyles.Add(new RowStyle(SizeType.AutoSize));
        tbl.RowStyles.Add(new RowStyle(SizeType.AutoSize));
        tbl.RowStyles.Add(new RowStyle(SizeType.AutoSize));
        tbl.RowStyles.Add(new RowStyle(SizeType.AutoSize));
        tbl.RowStyles.Add(new RowStyle(SizeType.AutoSize));
        // 
        // panelCarInfo
        // 
        panelCarInfo.BackColor = Color.FromArgb(255, 237, 213);
        panelCarInfo.Controls.Add(lblCarPlate);
        panelCarInfo.Controls.Add(lblCarName);
        panelCarInfo.Dock = DockStyle.Fill;
        panelCarInfo.Margin = new Padding(0, 0, 0, 16);
        panelCarInfo.Name = "panelCarInfo";
        // 
        // lblCarName
        // 
        lblCarName.AutoSize = true;
        lblCarName.Font = new Font("Segoe UI Semibold", 12F, FontStyle.Bold);
        lblCarName.ForeColor = Color.FromArgb(67, 20, 7);
        lblCarName.Location = new Point(16, 12);
        lblCarName.Name = "lblCarName";
        lblCarName.Text = "Voiture";
        // 
        // lblCarPlate
        // 
        lblCarPlate.AutoSize = true;
        lblCarPlate.Font = new Font("Segoe UI", 9F);
        lblCarPlate.ForeColor = Color.FromArgb(120, 53, 15);
        lblCarPlate.Location = new Point(16, 40);
        lblCarPlate.Name = "lblCarPlate";
        lblCarPlate.Text = "Plaque";
        // 
        // lblCustomerName
        // 
        lblCustomerName.AutoSize = true;
        lblCustomerName.ForeColor = Color.FromArgb(120, 53, 15);
        lblCustomerName.Margin = new Padding(0, 0, 0, 3);
        lblCustomerName.Name = "lblCustomerName";
        lblCustomerName.Text = "Nom et prénom du client";
        // 
        // txtCustomerName
        // 
        txtCustomerName.Dock = DockStyle.Fill;
        txtCustomerName.Margin = new Padding(0, 0, 0, 14);
        txtCustomerName.Name = "txtCustomerName";
        txtCustomerName.TabIndex = 1;
        // 
        // lblCustomerPhone
        // 
        lblCustomerPhone.AutoSize = true;
        lblCustomerPhone.ForeColor = Color.FromArgb(120, 53, 15);
        lblCustomerPhone.Margin = new Padding(0, 0, 0, 3);
        lblCustomerPhone.Name = "lblCustomerPhone";
        lblCustomerPhone.Text = "Téléphone du client";
        // 
        // txtCustomerPhone
        // 
        txtCustomerPhone.Dock = DockStyle.Fill;
        txtCustomerPhone.Margin = new Padding(0, 0, 0, 14);
        txtCustomerPhone.Name = "txtCustomerPhone";
        txtCustomerPhone.TabIndex = 2;
        // 
        // lblCustomerEmail
        // 
        lblCustomerEmail.AutoSize = true;
        lblCustomerEmail.ForeColor = Color.FromArgb(120, 53, 15);
        lblCustomerEmail.Margin = new Padding(0, 0, 0, 3);
        lblCustomerEmail.Name = "lblCustomerEmail";
        lblCustomerEmail.Text = "Email du client";
        // 
        // txtCustomerEmail
        // 
        txtCustomerEmail.Dock = DockStyle.Fill;
        txtCustomerEmail.Margin = new Padding(0, 0, 0, 14);
        txtCustomerEmail.Name = "txtCustomerEmail";
        txtCustomerEmail.TabIndex = 3;
        // 
        // lblStart
        // 
        lblStart.AutoSize = true;
        lblStart.ForeColor = Color.FromArgb(120, 53, 15);
        lblStart.Margin = new Padding(0, 0, 0, 3);
        lblStart.Name = "lblStart";
        lblStart.Text = "Date de début";
        // 
        // dtStart
        // 
        dtStart.Dock = DockStyle.Fill;
        dtStart.Format = DateTimePickerFormat.Short;
        dtStart.Margin = new Padding(0, 0, 0, 14);
        dtStart.Name = "dtStart";
        dtStart.TabIndex = 4;
        // 
        // lblEnd
        // 
        lblEnd.AutoSize = true;
        lblEnd.ForeColor = Color.FromArgb(120, 53, 15);
        lblEnd.Margin = new Padding(0, 0, 0, 3);
        lblEnd.Name = "lblEnd";
        lblEnd.Text = "Date de fin";
        // 
        // dtEnd
        // 
        dtEnd.Dock = DockStyle.Fill;
        dtEnd.Format = DateTimePickerFormat.Short;
        dtEnd.Margin = new Padding(0, 0, 0, 0);
        dtEnd.Name = "dtEnd";
        dtEnd.TabIndex = 5;
        // 
        // panelFooter
        // 
        panelFooter.BackColor = Color.FromArgb(255, 251, 245);
        panelFooter.Controls.Add(flowFooter);
        panelFooter.Controls.Add(sepFooter);
        panelFooter.Dock = DockStyle.Bottom;
        panelFooter.Height = 64;
        panelFooter.Name = "panelFooter";
        panelFooter.Padding = new Padding(16, 12, 16, 12);
        // 
        // sepFooter
        // 
        sepFooter.BackColor = Color.FromArgb(254, 215, 170);
        sepFooter.Dock = DockStyle.Top;
        sepFooter.Height = 1;
        sepFooter.Name = "sepFooter";
        // 
        // flowFooter
        // 
        flowFooter.Controls.Add(btnConfirm);
        flowFooter.Controls.Add(btnCancel);
        flowFooter.Dock = DockStyle.Fill;
        flowFooter.FlowDirection = FlowDirection.RightToLeft;
        flowFooter.Name = "flowFooter";
        flowFooter.WrapContents = false;
        // 
        // btnConfirm
        // 
        btnConfirm.Margin = new Padding(8, 0, 0, 0);
        btnConfirm.Name = "btnConfirm";
        btnConfirm.Size = new Size(140, 40);
        btnConfirm.TabIndex = 6;
        btnConfirm.Text = "Confirmer";
        btnConfirm.Click += btnConfirm_Click;
        // 
        // btnCancel
        // 
        btnCancel.DialogResult = DialogResult.Cancel;
        btnCancel.Margin = new Padding(8, 0, 0, 0);
        btnCancel.Name = "btnCancel";
        btnCancel.Size = new Size(110, 40);
        btnCancel.TabIndex = 7;
        btnCancel.Text = "Annuler";
        // 
        // ReserveForm
        // 
        AutoScaleDimensions = new SizeF(7F, 15F);
        AutoScaleMode = AutoScaleMode.Font;
        BackColor = Color.FromArgb(255, 255, 255);
        ClientSize = new Size(440, 560);
        Controls.Add(panelBody);
        Controls.Add(panelHeader);
        Controls.Add(panelFooter);
        FormBorderStyle = FormBorderStyle.FixedDialog;
        MaximizeBox = false;
        MinimizeBox = false;
        Name = "ReserveForm";
        StartPosition = FormStartPosition.CenterParent;
        Text = "Réserver une voiture";
        panelHeader.ResumeLayout(false);
        panelHeader.PerformLayout();
        panelBody.ResumeLayout(false);
        tbl.ResumeLayout(false);
        tbl.PerformLayout();
        panelCarInfo.ResumeLayout(false);
        panelCarInfo.PerformLayout();
        panelFooter.ResumeLayout(false);
        flowFooter.ResumeLayout(false);
        ResumeLayout(false);
    }
}
