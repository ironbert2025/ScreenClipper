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
        lblStatus = new Label();

        SuspendLayout();

        // lblStatus
        lblStatus.Location = new Point(30, 160);
        lblStatus.Size = new Size(795, 25);
        lblStatus.Text = "Ready";
        lblStatus.Font = new Font("Segoe UI", 9F);

        // Form1
        AutoScaleMode = AutoScaleMode.Font;
        ClientSize = new Size(855, 205);
        Text = "ScreenClipper";
        Controls.Add(lblStatus);

        ResumeLayout(false);
    }

    private Label lblStatus;
}
