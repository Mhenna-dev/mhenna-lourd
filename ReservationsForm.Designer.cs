namespace CarFleetManager.Views;

partial class ReservationsForm
{
    private System.ComponentModel.IContainer components = null;
    private Panel panelContent;
    private Panel panelHeader;
    private Label lblTitle;
    private Label lblSubtitle;
    private Panel panelCard;
    private DataGridView grid;
    private Panel panelToolbar;
    private FlowLayoutPanel flowToolbar;
    private Button btnRefresh;
    private Button btnEdit;
    private Button btnCancel;
    private Button btnComplete;
    private Button btnDelete;

    protected override void Dispose(bool disposing)
    {
        if (disposing && components != null) components.Dispose();
        base.Dispose(disposing);
    }

    private void InitializeComponent()
    {
        panelContent = new Panel();
        panelCard = new Panel();
        grid = new DataGridView();
        panelToolbar = new Panel();
        flowToolbar = new FlowLayoutPanel();
        btnRefresh = new Button();
        btnEdit = new Button();
        btnCancel = new Button();
        btnComplete = new Button();
        btnDelete = new Button();
        panelHeader = new Panel();
        lblSubtitle = new Label();
        lblTitle = new Label();
        panelContent.SuspendLayout();
        panelCard.SuspendLayout();
        ((System.ComponentModel.ISupportInitialize)grid).BeginInit();
        panelToolbar.SuspendLayout();
        flowToolbar.SuspendLayout();
        panelHeader.SuspendLayout();
        SuspendLayout();
        // 
        // panelContent
        // 
        panelContent.BackColor = Color.FromArgb(255, 251, 245);
        panelContent.Controls.Add(panelCard);
        panelContent.Controls.Add(panelHeader);
        panelContent.Dock = DockStyle.Fill;
        panelContent.Name = "panelContent";
        panelContent.Padding = new Padding(24);
        // 
        // panelHeader
        // 
        panelHeader.Controls.Add(lblSubtitle);
        panelHeader.Controls.Add(lblTitle);
        panelHeader.Dock = DockStyle.Top;
        panelHeader.Height = 64;
        panelHeader.Name = "panelHeader";
        // 
        // lblTitle
        // 
        lblTitle.AutoSize = true;
        lblTitle.Font = new Font("Segoe UI Semibold", 16F, FontStyle.Bold);
        lblTitle.ForeColor = Color.FromArgb(67, 20, 7);
        lblTitle.Location = new Point(0, 0);
        lblTitle.Name = "lblTitle";
        lblTitle.Text = "Gestion des réservations";
        // 
        // lblSubtitle
        // 
        lblSubtitle.AutoSize = true;
        lblSubtitle.Font = new Font("Segoe UI", 10F);
        lblSubtitle.ForeColor = Color.FromArgb(120, 53, 15);
        lblSubtitle.Location = new Point(0, 34);
        lblSubtitle.Name = "lblSubtitle";
        lblSubtitle.Text = "Suivez et gérez toutes les locations";
        // 
        // panelCard
        // 
        panelCard.BackColor = Color.FromArgb(255, 255, 255);
        panelCard.Controls.Add(grid);
        panelCard.Controls.Add(panelToolbar);
        panelCard.Dock = DockStyle.Fill;
        panelCard.Name = "panelCard";
        panelCard.Padding = new Padding(1);
        // 
        // panelToolbar
        // 
        panelToolbar.BackColor = Color.FromArgb(255, 255, 255);
        panelToolbar.Controls.Add(flowToolbar);
        panelToolbar.Dock = DockStyle.Top;
        panelToolbar.Height = 56;
        panelToolbar.Name = "panelToolbar";
        panelToolbar.Padding = new Padding(11, 9, 11, 9);
        // 
        // flowToolbar
        // 
        flowToolbar.Controls.Add(btnRefresh);
        flowToolbar.Controls.Add(btnEdit);
        flowToolbar.Controls.Add(btnCancel);
        flowToolbar.Controls.Add(btnComplete);
        flowToolbar.Controls.Add(btnDelete);
        flowToolbar.Dock = DockStyle.Fill;
        flowToolbar.FlowDirection = FlowDirection.LeftToRight;
        flowToolbar.Name = "flowToolbar";
        flowToolbar.WrapContents = false;
        // 
        // btnRefresh
        // 
        btnRefresh.Margin = new Padding(0, 0, 8, 0);
        btnRefresh.Name = "btnRefresh";
        btnRefresh.Size = new Size(120, 38);
        btnRefresh.Text = "Actualiser";
        btnRefresh.Click += btnRefresh_Click;
        // 
        // btnEdit
        // 
        btnEdit.Margin = new Padding(0, 0, 8, 0);
        btnEdit.Name = "btnEdit";
        btnEdit.Size = new Size(120, 38);
        btnEdit.Text = "Modifier";
        btnEdit.Click += btnEdit_Click;
        // 
        // btnCancel
        // 
        btnCancel.Margin = new Padding(0, 0, 8, 0);
        btnCancel.Name = "btnCancel";
        btnCancel.Size = new Size(120, 38);
        btnCancel.Text = "Annuler";
        btnCancel.Click += btnCancel_Click;
        // 
        // btnComplete
        // 
        btnComplete.Margin = new Padding(0, 0, 8, 0);
        btnComplete.Name = "btnComplete";
        btnComplete.Size = new Size(120, 38);
        btnComplete.Text = "Terminer";
        btnComplete.Click += btnComplete_Click;
        // 
        // btnDelete
        // 
        btnDelete.Margin = new Padding(0, 0, 8, 0);
        btnDelete.Name = "btnDelete";
        btnDelete.Size = new Size(120, 38);
        btnDelete.Text = "Supprimer";
        btnDelete.Click += btnDelete_Click;
        // 
        // grid
        // 
        grid.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
        grid.Dock = DockStyle.Fill;
        grid.MultiSelect = false;
        grid.Name = "grid";
        grid.ReadOnly = true;
        grid.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
        // 
        // ReservationsForm
        // 
        AutoScaleDimensions = new SizeF(7F, 15F);
        AutoScaleMode = AutoScaleMode.Font;
        BackColor = Color.FromArgb(255, 251, 245);
        ClientSize = new Size(1000, 600);
        Controls.Add(panelContent);
        Name = "ReservationsForm";
        StartPosition = FormStartPosition.CenterParent;
        Text = "Gestion des réservations";
        panelContent.ResumeLayout(false);
        panelCard.ResumeLayout(false);
        ((System.ComponentModel.ISupportInitialize)grid).EndInit();
        panelToolbar.ResumeLayout(false);
        flowToolbar.ResumeLayout(false);
        panelHeader.ResumeLayout(false);
        panelHeader.PerformLayout();
        ResumeLayout(false);
    }
}
