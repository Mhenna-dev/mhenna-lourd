namespace CarFleetManager.Views;

partial class CarEditForm
{
    private System.ComponentModel.IContainer components = null;
    private Panel panelHeader;
    private Label lblFormTitle;
    private Panel sepHeader;
    private Panel panelBody;
    private TableLayoutPanel tbl;
    private Label lblBrand;
    private TextBox txtBrand;
    private Label lblModele;
    private TextBox txtModele;
    private Label lblPlate;
    private TextBox txtPlate;
    private Label lblYear;
    private NumericUpDown numYear;
    private Label lblRate;
    private NumericUpDown numRate;
    private CheckBox chkAvailable;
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
        lblBrand = new Label();
        txtBrand = new TextBox();
        lblModele = new Label();
        txtModele = new TextBox();
        lblPlate = new Label();
        txtPlate = new TextBox();
        lblYear = new Label();
        numYear = new NumericUpDown();
        lblRate = new Label();
        numRate = new NumericUpDown();
        chkAvailable = new CheckBox();
        panelFooter = new Panel();
        flowFooter = new FlowLayoutPanel();
        btnSave = new Button();
        btnCancel = new Button();
        sepFooter = new Panel();
        panelHeader.SuspendLayout();
        panelBody.SuspendLayout();
        tbl.SuspendLayout();
        ((System.ComponentModel.ISupportInitialize)numYear).BeginInit();
        ((System.ComponentModel.ISupportInitialize)numRate).BeginInit();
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
        lblFormTitle.Size = new Size(117, 41);
        lblFormTitle.TabIndex = 0;
        lblFormTitle.Text = "Voiture";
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
        panelBody.Location = new Point(0, 0);
        panelBody.Margin = new Padding(4, 5, 4, 5);
        panelBody.Name = "panelBody";
        panelBody.Padding = new Padding(34, 30, 34, 20);
        panelBody.Size = new Size(629, 720);
        panelBody.TabIndex = 0;
        // 
        // tbl
        // 
        tbl.ColumnCount = 1;
        tbl.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
        tbl.Controls.Add(lblBrand, 0, 0);
        tbl.Controls.Add(txtBrand, 0, 1);
        tbl.Controls.Add(lblModele, 0, 2);
        tbl.Controls.Add(txtModele, 0, 3);
        tbl.Controls.Add(lblPlate, 0, 4);
        tbl.Controls.Add(txtPlate, 0, 5);
        tbl.Controls.Add(lblYear, 0, 6);
        tbl.Controls.Add(numYear, 0, 7);
        tbl.Controls.Add(lblRate, 0, 8);
        tbl.Controls.Add(numRate, 0, 9);
        tbl.Controls.Add(chkAvailable, 0, 10);
        tbl.Dock = DockStyle.Fill;
        tbl.Location = new Point(34, 30);
        tbl.Margin = new Padding(4, 5, 4, 5);
        tbl.Name = "tbl";
        tbl.RowCount = 11;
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
        tbl.RowStyles.Add(new RowStyle());
        tbl.Size = new Size(561, 670);
        tbl.TabIndex = 0;
        tbl.Paint += tbl_Paint;
        // 
        // lblBrand
        // 
        lblBrand.AutoSize = true;
        lblBrand.ForeColor = Color.FromArgb(120, 53, 15);
        lblBrand.Location = new Point(0, 0);
        lblBrand.Margin = new Padding(0, 0, 0, 5);
        lblBrand.Name = "lblBrand";
        lblBrand.Size = new Size(73, 25);
        lblBrand.TabIndex = 0;
        lblBrand.Text = "Marque";
        // 
        // txtBrand
        // 
        txtBrand.Dock = DockStyle.Fill;
        txtBrand.Location = new Point(0, 30);
        txtBrand.Margin = new Padding(0, 0, 0, 23);
        txtBrand.Name = "txtBrand";
        txtBrand.Size = new Size(561, 31);
        txtBrand.TabIndex = 1;
        // 
        // lblModele
        // 
        lblModele.AutoSize = true;
        lblModele.ForeColor = Color.FromArgb(120, 53, 15);
        lblModele.Location = new Point(0, 84);
        lblModele.Margin = new Padding(0, 0, 0, 5);
        lblModele.Name = "lblModele";
        lblModele.Size = new Size(72, 25);
        lblModele.TabIndex = 2;
        lblModele.Text = "Modèle";
        // 
        // txtModele
        // 
        txtModele.Dock = DockStyle.Fill;
        txtModele.Location = new Point(0, 114);
        txtModele.Margin = new Padding(0, 0, 0, 23);
        txtModele.Name = "txtModele";
        txtModele.Size = new Size(561, 31);
        txtModele.TabIndex = 2;
        // 
        // lblPlate
        // 
        lblPlate.AutoSize = true;
        lblPlate.ForeColor = Color.FromArgb(120, 53, 15);
        lblPlate.Location = new Point(0, 168);
        lblPlate.Margin = new Padding(0, 0, 0, 5);
        lblPlate.Name = "lblPlate";
        lblPlate.Size = new Size(136, 25);
        lblPlate.TabIndex = 3;
        lblPlate.Text = "Immatriculation";
        // 
        // txtPlate
        // 
        txtPlate.Dock = DockStyle.Fill;
        txtPlate.Location = new Point(0, 198);
        txtPlate.Margin = new Padding(0, 0, 0, 23);
        txtPlate.Name = "txtPlate";
        txtPlate.Size = new Size(561, 31);
        txtPlate.TabIndex = 3;
        // 
        // lblYear
        // 
        lblYear.AutoSize = true;
        lblYear.ForeColor = Color.FromArgb(120, 53, 15);
        lblYear.Location = new Point(0, 252);
        lblYear.Margin = new Padding(0, 0, 0, 5);
        lblYear.Name = "lblYear";
        lblYear.Size = new Size(62, 25);
        lblYear.TabIndex = 4;
        lblYear.Text = "Année";
        // 
        // numYear
        // 
        numYear.Anchor = AnchorStyles.Left;
        numYear.Location = new Point(0, 282);
        numYear.Margin = new Padding(0, 0, 0, 23);
        numYear.Maximum = new decimal(new int[] { 2100, 0, 0, 0 });
        numYear.Minimum = new decimal(new int[] { 1990, 0, 0, 0 });
        numYear.Name = "numYear";
        numYear.Size = new Size(214, 31);
        numYear.TabIndex = 4;
        numYear.Value = new decimal(new int[] { 2026, 0, 0, 0 });
        // 
        // lblRate
        // 
        lblRate.AutoSize = true;
        lblRate.ForeColor = Color.FromArgb(120, 53, 15);
        lblRate.Location = new Point(0, 336);
        lblRate.Margin = new Padding(0, 0, 0, 5);
        lblRate.Name = "lblRate";
        lblRate.Size = new Size(117, 25);
        lblRate.TabIndex = 5;
        lblRate.Text = "Tarif / jour (€)";
        // 
        // numRate
        // 
        numRate.Anchor = AnchorStyles.Left;
        numRate.DecimalPlaces = 2;
        numRate.Location = new Point(0, 366);
        numRate.Margin = new Padding(0, 0, 0, 23);
        numRate.Maximum = new decimal(new int[] { 10000, 0, 0, 0 });
        numRate.Name = "numRate";
        numRate.Size = new Size(214, 31);
        numRate.TabIndex = 5;
        // 
        // chkAvailable
        // 
        chkAvailable.Anchor = AnchorStyles.Left;
        chkAvailable.AutoSize = true;
        chkAvailable.Checked = true;
        chkAvailable.CheckState = CheckState.Checked;
        chkAvailable.ForeColor = Color.FromArgb(67, 20, 7);
        chkAvailable.Location = new Point(0, 534);
        chkAvailable.Margin = new Padding(0, 7, 0, 0);
        chkAvailable.Name = "chkAvailable";
        chkAvailable.Size = new Size(223, 29);
        chkAvailable.TabIndex = 6;
        chkAvailable.Text = "Disponible à la location";
        // 
        // panelFooter
        // 
        panelFooter.BackColor = Color.FromArgb(255, 251, 245);
        panelFooter.Controls.Add(flowFooter);
        panelFooter.Controls.Add(sepFooter);
        panelFooter.Dock = DockStyle.Bottom;
        panelFooter.Location = new Point(0, 710);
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
        btnSave.TabIndex = 7;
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
        btnCancel.TabIndex = 8;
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
        // CarEditForm
        // 
        AutoScaleDimensions = new SizeF(10F, 25F);
        AutoScaleMode = AutoScaleMode.Font;
        BackColor = Color.FromArgb(255, 255, 255);
        ClientSize = new Size(629, 817);
        Controls.Add(panelBody);
        Controls.Add(panelHeader);
        Controls.Add(panelFooter);
        FormBorderStyle = FormBorderStyle.FixedDialog;
        Margin = new Padding(4, 5, 4, 5);
        MaximizeBox = false;
        MinimizeBox = false;
        Name = "CarEditForm";
        StartPosition = FormStartPosition.CenterParent;
        panelHeader.ResumeLayout(false);
        panelHeader.PerformLayout();
        panelBody.ResumeLayout(false);
        tbl.ResumeLayout(false);
        tbl.PerformLayout();
        ((System.ComponentModel.ISupportInitialize)numYear).EndInit();
        ((System.ComponentModel.ISupportInitialize)numRate).EndInit();
        panelFooter.ResumeLayout(false);
        flowFooter.ResumeLayout(false);
        ResumeLayout(false);
    }
}
