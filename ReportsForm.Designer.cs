namespace CarFleetManager.Views;

partial class ReportsForm
{
    private System.ComponentModel.IContainer components = null;

    private Panel panelContent;
    private TableLayoutPanel layout;
    private Panel panelHeader;
    private Label lblTitle;
    private Label lblSubtitle;

    private FlowLayoutPanel panelStats;

    private Panel panelReservationsSection;
    private Label lblReservations;
    private DataGridView gridReservations;

    private Panel panelConsumptionsSection;
    private Label lblConsumptions;
    private DataGridView gridConsumptions;

    protected override void Dispose(bool disposing)
    {
        if (disposing && components != null)
            components.Dispose();

        base.Dispose(disposing);
    }

    private void InitializeComponent()
    {
        panelContent = new Panel();
        layout = new TableLayoutPanel();
        panelHeader = new Panel();
        lblSubtitle = new Label();
        lblTitle = new Label();
        panelStats = new FlowLayoutPanel();
        panelReservationsSection = new Panel();
        gridReservations = new DataGridView();
        lblReservations = new Label();
        panelConsumptionsSection = new Panel();
        gridConsumptions = new DataGridView();
        lblConsumptions = new Label();
        panelContent.SuspendLayout();
        layout.SuspendLayout();
        panelHeader.SuspendLayout();
        panelReservationsSection.SuspendLayout();
        ((System.ComponentModel.ISupportInitialize)gridReservations).BeginInit();
        panelConsumptionsSection.SuspendLayout();
        ((System.ComponentModel.ISupportInitialize)gridConsumptions).BeginInit();
        SuspendLayout();
        // 
        // panelContent
        // 
        panelContent.BackColor = Color.FromArgb(255, 251, 245);
        panelContent.Controls.Add(layout);
        panelContent.Dock = DockStyle.Fill;
        panelContent.Name = "panelContent";
        panelContent.Padding = new Padding(24);
        // 
        // layout
        // 
        layout.ColumnCount = 1;
        layout.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
        layout.Controls.Add(panelHeader, 0, 0);
        layout.Controls.Add(panelStats, 0, 1);
        layout.Controls.Add(panelReservationsSection, 0, 2);
        layout.Controls.Add(panelConsumptionsSection, 0, 3);
        layout.Dock = DockStyle.Fill;
        layout.Name = "layout";
        layout.RowCount = 4;
        layout.RowStyles.Add(new RowStyle(SizeType.Absolute, 70F));
        layout.RowStyles.Add(new RowStyle(SizeType.Absolute, 150F));
        layout.RowStyles.Add(new RowStyle(SizeType.Percent, 50F));
        layout.RowStyles.Add(new RowStyle(SizeType.Percent, 50F));
        // 
        // panelHeader
        // 
        panelHeader.BackColor = Color.Transparent;
        panelHeader.Controls.Add(lblSubtitle);
        panelHeader.Controls.Add(lblTitle);
        panelHeader.Dock = DockStyle.Fill;
        panelHeader.Margin = new Padding(0);
        panelHeader.Name = "panelHeader";
        // 
        // lblSubtitle
        // 
        lblSubtitle.AutoSize = true;
        lblSubtitle.Font = new Font("Segoe UI", 10F);
        lblSubtitle.ForeColor = Color.FromArgb(120, 53, 15);
        lblSubtitle.Location = new Point(0, 38);
        lblSubtitle.Name = "lblSubtitle";
        lblSubtitle.Text = "Statistiques et synthèse de l'activité";
        // 
        // lblTitle
        // 
        lblTitle.AutoSize = true;
        lblTitle.Font = new Font("Segoe UI Semibold", 18F, FontStyle.Bold);
        lblTitle.ForeColor = Color.FromArgb(67, 20, 7);
        lblTitle.Location = new Point(0, 0);
        lblTitle.Name = "lblTitle";
        lblTitle.Text = "Rapports";
        // 
        // panelStats
        // 
        panelStats.AutoScroll = true;
        panelStats.BackColor = Color.Transparent;
        panelStats.Dock = DockStyle.Fill;
        panelStats.Margin = new Padding(0, 0, 0, 8);
        panelStats.Name = "panelStats";
        panelStats.WrapContents = false;
        // 
        // panelReservationsSection
        // 
        panelReservationsSection.BackColor = Color.FromArgb(255, 255, 255);
        panelReservationsSection.Controls.Add(gridReservations);
        panelReservationsSection.Controls.Add(lblReservations);
        panelReservationsSection.Dock = DockStyle.Fill;
        panelReservationsSection.Margin = new Padding(0, 0, 0, 12);
        panelReservationsSection.Name = "panelReservationsSection";
        panelReservationsSection.Padding = new Padding(1);
        // 
        // gridReservations
        // 
        gridReservations.AllowUserToAddRows = false;
        gridReservations.AllowUserToDeleteRows = false;
        gridReservations.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
        gridReservations.BackgroundColor = Color.White;
        gridReservations.BorderStyle = BorderStyle.None;
        gridReservations.Dock = DockStyle.Fill;
        gridReservations.Name = "gridReservations";
        gridReservations.ReadOnly = true;
        gridReservations.RowHeadersVisible = false;
        gridReservations.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
        // 
        // lblReservations
        // 
        lblReservations.AutoSize = true;
        lblReservations.Dock = DockStyle.Top;
        lblReservations.Font = new Font("Segoe UI Semibold", 12F, FontStyle.Bold);
        lblReservations.ForeColor = Color.FromArgb(67, 20, 7);
        lblReservations.Name = "lblReservations";
        lblReservations.Padding = new Padding(14, 12, 0, 12);
        lblReservations.Text = "Réservations";
        // 
        // panelConsumptionsSection
        // 
        panelConsumptionsSection.BackColor = Color.FromArgb(255, 255, 255);
        panelConsumptionsSection.Controls.Add(gridConsumptions);
        panelConsumptionsSection.Controls.Add(lblConsumptions);
        panelConsumptionsSection.Dock = DockStyle.Fill;
        panelConsumptionsSection.Margin = new Padding(0);
        panelConsumptionsSection.Name = "panelConsumptionsSection";
        panelConsumptionsSection.Padding = new Padding(1);
        // 
        // gridConsumptions
        // 
        gridConsumptions.AllowUserToAddRows = false;
        gridConsumptions.AllowUserToDeleteRows = false;
        gridConsumptions.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
        gridConsumptions.BackgroundColor = Color.White;
        gridConsumptions.BorderStyle = BorderStyle.None;
        gridConsumptions.Dock = DockStyle.Fill;
        gridConsumptions.Name = "gridConsumptions";
        gridConsumptions.ReadOnly = true;
        gridConsumptions.RowHeadersVisible = false;
        gridConsumptions.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
        // 
        // lblConsumptions
        // 
        lblConsumptions.AutoSize = true;
        lblConsumptions.Dock = DockStyle.Top;
        lblConsumptions.Font = new Font("Segoe UI Semibold", 12F, FontStyle.Bold);
        lblConsumptions.ForeColor = Color.FromArgb(67, 20, 7);
        lblConsumptions.Name = "lblConsumptions";
        lblConsumptions.Padding = new Padding(14, 12, 0, 12);
        lblConsumptions.Text = "Dernières consommations";
        // 
        // ReportsForm
        // 
        AutoScaleDimensions = new SizeF(7F, 15F);
        AutoScaleMode = AutoScaleMode.Font;
        BackColor = Color.FromArgb(255, 251, 245);
        ClientSize = new Size(1050, 650);
        Controls.Add(panelContent);
        Name = "ReportsForm";
        StartPosition = FormStartPosition.CenterParent;
        Text = "Rapports";
        panelContent.ResumeLayout(false);
        layout.ResumeLayout(false);
        panelHeader.ResumeLayout(false);
        panelHeader.PerformLayout();
        panelReservationsSection.ResumeLayout(false);
        panelReservationsSection.PerformLayout();
        ((System.ComponentModel.ISupportInitialize)gridReservations).EndInit();
        panelConsumptionsSection.ResumeLayout(false);
        panelConsumptionsSection.PerformLayout();
        ((System.ComponentModel.ISupportInitialize)gridConsumptions).EndInit();
        ResumeLayout(false);
    }
}
