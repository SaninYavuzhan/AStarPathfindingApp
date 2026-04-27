namespace AStarPathfindingApp;

partial class Form1
{
    /// <summary>
    ///  Required designer variable.
    /// </summary>
    private System.ComponentModel.IContainer components = null;

    /// <summary>
    ///  Clean up any resources being used.
    /// </summary>
    /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
    protected override void Dispose(bool disposing)
    {
        if (disposing && (components != null))
        {
            components.Dispose();
        }
        base.Dispose(disposing);
    }

    #region Windows Form Designer generated code

    /// <summary>
    ///  Required method for Designer support - do not modify
    ///  the contents of this method with the code editor.
    /// </summary>
    private void InitializeComponent()
    {
        pnlGrid = new Panel();
        btnStart = new Button();
        btnReset = new Button();
        lblInstructions = new Label();
        lblStatus = new Label();
        topPanel = new Panel();
        topPanel.SuspendLayout();
        SuspendLayout();
        // 
        // pnlGrid
        // 
        pnlGrid.BackColor = Color.White;
        pnlGrid.BorderStyle = BorderStyle.FixedSingle;
        pnlGrid.Location = new Point(20, 82);
        pnlGrid.Name = "pnlGrid";
        pnlGrid.Size = new Size(750, 510);
        pnlGrid.TabIndex = 0;
        pnlGrid.Paint += pnlGrid_Paint;
        pnlGrid.MouseDown += pnlGrid_MouseDown;
        // 
        // btnStart
        // 
        btnStart.BackColor = Color.FromArgb(46, 125, 50);
        btnStart.FlatStyle = FlatStyle.Flat;
        btnStart.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
        btnStart.ForeColor = Color.White;
        btnStart.Location = new Point(14, 14);
        btnStart.Name = "btnStart";
        btnStart.Size = new Size(110, 38);
        btnStart.TabIndex = 1;
        btnStart.Text = "Start";
        btnStart.UseVisualStyleBackColor = false;
        btnStart.Click += btnStart_Click;
        // 
        // btnReset
        // 
        btnReset.BackColor = Color.FromArgb(198, 40, 40);
        btnReset.FlatStyle = FlatStyle.Flat;
        btnReset.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
        btnReset.ForeColor = Color.White;
        btnReset.Location = new Point(130, 14);
        btnReset.Name = "btnReset";
        btnReset.Size = new Size(110, 38);
        btnReset.TabIndex = 2;
        btnReset.Text = "Reset";
        btnReset.UseVisualStyleBackColor = false;
        btnReset.Click += btnReset_Click;
        // 
        // lblInstructions
        // 
        lblInstructions.AutoSize = true;
        lblInstructions.Font = new Font("Segoe UI", 10F);
        lblInstructions.ForeColor = Color.FromArgb(33, 33, 33);
        lblInstructions.Location = new Point(260, 22);
        lblInstructions.Name = "lblInstructions";
        lblInstructions.Size = new Size(503, 19);
        lblInstructions.TabIndex = 3;
        lblInstructions.Text = "Sol tık: Duvar | Sağ tık: Hedef | Orta tık: Başlangıç | Hücreye tekrar tıklayarak kaldır";
        // 
        // lblStatus
        // 
        lblStatus.AutoSize = true;
        lblStatus.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
        lblStatus.ForeColor = Color.FromArgb(25, 118, 210);
        lblStatus.Location = new Point(20, 606);
        lblStatus.Name = "lblStatus";
        lblStatus.Size = new Size(349, 19);
        lblStatus.TabIndex = 4;
        lblStatus.Text = "Grid hazır. Başlangıç ve hedef noktası belirlenebilir.";
        // 
        // topPanel
        // 
        topPanel.BackColor = Color.FromArgb(245, 245, 245);
        topPanel.Controls.Add(btnStart);
        topPanel.Controls.Add(lblInstructions);
        topPanel.Controls.Add(btnReset);
        topPanel.Location = new Point(0, 0);
        topPanel.Name = "topPanel";
        topPanel.Size = new Size(794, 68);
        topPanel.TabIndex = 5;
        // 
        // Form1
        // 
        this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
        this.BackColor = Color.FromArgb(236, 239, 241);
        this.ClientSize = new System.Drawing.Size(794, 641);
        this.Controls.Add(topPanel);
        this.Controls.Add(lblStatus);
        this.Controls.Add(pnlGrid);
        this.FormBorderStyle = FormBorderStyle.FixedSingle;
        this.MaximizeBox = false;
        this.Name = "Form1";
        this.StartPosition = FormStartPosition.CenterScreen;
        this.Text = "A* En Kisa Yol Bulma";
        this.Load += Form1_Load;
        topPanel.ResumeLayout(false);
        topPanel.PerformLayout();
        ResumeLayout(false);
        PerformLayout();
    }

    #endregion

    private Panel pnlGrid;
    private Button btnStart;
    private Button btnReset;
    private Label lblInstructions;
    private Label lblStatus;
    private Panel topPanel;
}
