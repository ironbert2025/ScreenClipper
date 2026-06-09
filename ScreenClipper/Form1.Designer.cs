namespace ScreenClipper;

partial class Form1
{
    private System.ComponentModel.IContainer components = null;

    protected override void Dispose(bool disposing)
    {
        if (disposing && (components != null))
            components.Dispose();
        base.Dispose(disposing);
    }

    private void InitializeComponent()
    {
        btnSpyDz = new Button();
        btnSpySz = new Button();
        lblStatus = new Label();

        SuspendLayout();

        // btnSpyDz
        btnSpyDz.Location = new Point(30, 30);
        btnSpyDz.Size = new Size(120, 50);
        btnSpyDz.Text = "SPY_DZ";
        btnSpyDz.Font = new Font("Segoe UI", 11F, FontStyle.Bold);
        btnSpyDz.Click += btnSpyDz_Click;

        // btnSpySz
        btnSpySz.Location = new Point(170, 30);
        btnSpySz.Size = new Size(120, 50);
        btnSpySz.Text = "SPY_SZ";
        btnSpySz.Font = new Font("Segoe UI", 11F, FontStyle.Bold);
        btnSpySz.Click += btnSpySz_Click;

        // lblStatus
        lblStatus.Location = new Point(30, 100);
        lblStatus.Size = new Size(400, 25);
        lblStatus.Text = "Ready";
        lblStatus.Font = new Font("Segoe UI", 9F);

        // Form1
        AutoScaleMode = AutoScaleMode.Font;
        ClientSize = new Size(460, 150);
        Text = "ScreenClipper";
        Controls.Add(btnSpyDz);
        Controls.Add(btnSpySz);
        Controls.Add(lblStatus);

        ResumeLayout(false);
    }

    private Button btnSpyDz;
    private Button btnSpySz;
    private Label lblStatus;
}
