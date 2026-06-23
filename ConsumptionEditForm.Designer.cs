namespace CarFleetManager.Views;

partial class ConsumptionEditForm
{
    private System.ComponentModel.IContainer components = null;
    private Panel panelHeader;
    private Label lblFormTitle;
    private Panel sepHeader;
    private Panel panelBody;
    private TableLayoutPanel tbl;
    private Label lblCar;
    private ComboBox cmbCar;
    private Label lblDate;
    private DateTimePicker dtDate;
    private Label lblLiters;
    private NumericUpDown numLiters;
    private Label lblCost;
    private NumericUpDown numCost;
    private Label lblMileage;
    private NumericUpDown numMileage;
    private Label lblNotes;
    private TextBox txtNotes;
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
        lblCar = new Label();
        cmbCar = new ComboBox();
        lblDate = new Label();
        dtDate = new DateTimePicker();
        lblLiters = new Label();
        numLiters = new NumericUpDown();
        lblCost = new Label();
        numCost = new NumericUpDown();
        lblMileage = new Label();
        numMileage = new NumericUpDown();
        txtNotes = new TextBox();
        lblNotes = new Label();
        panelFooter = new Panel();
        flowFooter = new FlowLayoutPanel();
        btnSave = new Button();
        btnCancel = new Button();
        sepFooter = new Panel();
        panelHeader.SuspendLayout();
        panelBody.SuspendLayout();
        tbl.SuspendLayout();
        ((System.ComponentModel.ISupportInitialize)numLiters).BeginInit();
        ((System.ComponentModel.ISupportInitialize)numCost).BeginInit();
        ((System.ComponentModel.ISupportInitialize)numMileage).BeginInit();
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
        lblFormTitle.Size = new Size(229, 41);
        lblFormTitle.TabIndex = 0;
        lblFormTitle.Text = "Consommation";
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
        panelBody.Size = new Size(629, 680);
        panelBody.TabIndex = 0;
        panelBody.Paint += panelBody_Paint;
        // 
        // tbl
        // 
        tbl.ColumnCount = 1;
        tbl.ColumnStyles.Add(new ColumnStyle());
        tbl.Controls.Add(lblCar, 0, 0);
        tbl.Controls.Add(cmbCar, 0, 1);
        tbl.Controls.Add(lblDate, 0, 2);
        tbl.Controls.Add(dtDate, 0, 3);
        tbl.Controls.Add(lblLiters, 0, 4);
        tbl.Controls.Add(numLiters, 0, 5);
        tbl.Controls.Add(lblCost, 0, 6);
        tbl.Controls.Add(numCost, 0, 7);
        tbl.Controls.Add(lblMileage, 0, 8);
        tbl.Controls.Add(numMileage, 0, 9);
        tbl.Controls.Add(txtNotes, 0, 11);
        tbl.Controls.Add(lblNotes, 0, 10);
        tbl.Dock = DockStyle.Fill;
        tbl.Location = new Point(34, 30);
        tbl.Margin = new Padding(4, 5, 4, 5);
        tbl.Name = "tbl";
        tbl.RowCount = 12;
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
        tbl.RowStyles.Add(new RowStyle());
        tbl.Size = new Size(561, 630);
        tbl.TabIndex = 0;
        tbl.Paint += tbl_Paint;
        // 
        // lblCar
        // 
        lblCar.AutoSize = true;
        lblCar.ForeColor = Color.FromArgb(120, 53, 15);
        lblCar.Location = new Point(0, 0);
        lblCar.Margin = new Padding(0, 0, 0, 5);
        lblCar.Name = "lblCar";
        lblCar.Size = new Size(68, 25);
        lblCar.TabIndex = 0;
        lblCar.Text = "Voiture";
        // 
        // cmbCar
        // 
        cmbCar.Dock = DockStyle.Fill;
        cmbCar.DropDownStyle = ComboBoxStyle.DropDownList;
        cmbCar.Location = new Point(0, 30);
        cmbCar.Margin = new Padding(0, 0, 0, 23);
        cmbCar.Name = "cmbCar";
        cmbCar.Size = new Size(561, 33);
        cmbCar.TabIndex = 1;
        // 
        // lblDate
        // 
        lblDate.AutoSize = true;
        lblDate.ForeColor = Color.FromArgb(120, 53, 15);
        lblDate.Location = new Point(0, 86);
        lblDate.Margin = new Padding(0, 0, 0, 5);
        lblDate.Name = "lblDate";
        lblDate.Size = new Size(49, 25);
        lblDate.TabIndex = 2;
        lblDate.Text = "Date";
        // 
        // dtDate
        // 
        dtDate.Dock = DockStyle.Fill;
        dtDate.Format = DateTimePickerFormat.Short;
        dtDate.Location = new Point(0, 116);
        dtDate.Margin = new Padding(0, 0, 0, 23);
        dtDate.Name = "dtDate";
        dtDate.Size = new Size(561, 31);
        dtDate.TabIndex = 2;
        // 
        // lblLiters
        // 
        lblLiters.AutoSize = true;
        lblLiters.ForeColor = Color.FromArgb(120, 53, 15);
        lblLiters.Location = new Point(0, 170);
        lblLiters.Margin = new Padding(0, 0, 0, 5);
        lblLiters.Name = "lblLiters";
        lblLiters.Size = new Size(53, 25);
        lblLiters.TabIndex = 3;
        lblLiters.Text = "Litres";
        // 
        // numLiters
        // 
        numLiters.Anchor = AnchorStyles.Left;
        numLiters.DecimalPlaces = 2;
        numLiters.Location = new Point(0, 200);
        numLiters.Margin = new Padding(0, 0, 0, 23);
        numLiters.Maximum = new decimal(new int[] { 10000, 0, 0, 0 });
        numLiters.Name = "numLiters";
        numLiters.Size = new Size(214, 31);
        numLiters.TabIndex = 3;
        // 
        // lblCost
        // 
        lblCost.AutoSize = true;
        lblCost.ForeColor = Color.FromArgb(120, 53, 15);
        lblCost.Location = new Point(0, 254);
        lblCost.Margin = new Padding(0, 0, 0, 5);
        lblCost.Name = "lblCost";
        lblCost.Size = new Size(75, 25);
        lblCost.TabIndex = 4;
        lblCost.Text = "Coût (€)";
        // 
        // numCost
        // 
        numCost.Anchor = AnchorStyles.Left;
        numCost.DecimalPlaces = 2;
        numCost.Location = new Point(0, 284);
        numCost.Margin = new Padding(0, 0, 0, 23);
        numCost.Maximum = new decimal(new int[] { 100000, 0, 0, 0 });
        numCost.Name = "numCost";
        numCost.Size = new Size(214, 31);
        numCost.TabIndex = 4;
        // 
        // lblMileage
        // 
        lblMileage.AutoSize = true;
        lblMileage.ForeColor = Color.FromArgb(120, 53, 15);
        lblMileage.Location = new Point(0, 338);
        lblMileage.Margin = new Padding(0, 0, 0, 5);
        lblMileage.Name = "lblMileage";
        lblMileage.Size = new Size(107, 25);
        lblMileage.TabIndex = 5;
        lblMileage.Text = "Kilométrage";
        // 
        // numMileage
        // 
        numMileage.Anchor = AnchorStyles.Left;
        numMileage.Location = new Point(0, 368);
        numMileage.Margin = new Padding(0, 0, 0, 23);
        numMileage.Maximum = new decimal(new int[] { 9999999, 0, 0, 0 });
        numMileage.Name = "numMileage";
        numMileage.Size = new Size(214, 31);
        numMileage.TabIndex = 5;
        // 
        // txtNotes
        // 
        txtNotes.Dock = DockStyle.Fill;
        txtNotes.Location = new Point(0, 452);
        txtNotes.Margin = new Padding(0);
        txtNotes.Multiline = true;
        txtNotes.Name = "txtNotes";
        txtNotes.Size = new Size(561, 178);
        txtNotes.TabIndex = 6;
        // 
        // lblNotes
        // 
        lblNotes.AutoSize = true;
        lblNotes.ForeColor = Color.FromArgb(120, 53, 15);
        lblNotes.Location = new Point(0, 422);
        lblNotes.Margin = new Padding(0, 0, 0, 5);
        lblNotes.Name = "lblNotes";
        lblNotes.Size = new Size(59, 25);
        lblNotes.TabIndex = 6;
        lblNotes.Text = "Notes";
        lblNotes.Click += lblNotes_Click;
        // 
        // panelFooter
        // 
        panelFooter.BackColor = Color.FromArgb(255, 251, 245);
        panelFooter.Controls.Add(flowFooter);
        panelFooter.Controls.Add(sepFooter);
        panelFooter.Dock = DockStyle.Bottom;
        panelFooter.Location = new Point(0, 793);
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
        // ConsumptionEditForm
        // 
        AutoScaleDimensions = new SizeF(10F, 25F);
        AutoScaleMode = AutoScaleMode.Font;
        BackColor = Color.FromArgb(255, 255, 255);
        ClientSize = new Size(629, 900);
        Controls.Add(panelBody);
        Controls.Add(panelHeader);
        Controls.Add(panelFooter);
        FormBorderStyle = FormBorderStyle.FixedDialog;
        Margin = new Padding(4, 5, 4, 5);
        MaximizeBox = false;
        MinimizeBox = false;
        Name = "ConsumptionEditForm";
        StartPosition = FormStartPosition.CenterParent;
        Load += ConsumptionEditForm_Load;
        panelHeader.ResumeLayout(false);
        panelHeader.PerformLayout();
        panelBody.ResumeLayout(false);
        tbl.ResumeLayout(false);
        tbl.PerformLayout();
        ((System.ComponentModel.ISupportInitialize)numLiters).EndInit();
        ((System.ComponentModel.ISupportInitialize)numCost).EndInit();
        ((System.ComponentModel.ISupportInitialize)numMileage).EndInit();
        panelFooter.ResumeLayout(false);
        flowFooter.ResumeLayout(false);
        ResumeLayout(false);
    }
}
