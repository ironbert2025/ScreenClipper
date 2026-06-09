namespace ScreenClipper;

public partial class Form1 : Form
{
    private const string SaveFolder = @"C:\Forum";

    public Form1()
    {
        InitializeComponent();
    }

    private void CaptureAndSave(string symbol, string zoneType)
    {
        Screen target = GetTargetScreen();
        Rectangle bounds = target.Bounds;

        using var bitmap = new Bitmap(bounds.Width, bounds.Height);
        using var g = Graphics.FromImage(bitmap);
        g.CopyFromScreen(bounds.Location, Point.Empty, bounds.Size);

        string fileName = $"{symbol}_{zoneType}_{DateTime.Now:yyyyMMdd}.png";
        string fullPath = Path.Combine(SaveFolder, fileName);
        bitmap.Save(fullPath, System.Drawing.Imaging.ImageFormat.Png);

        lblStatus.Text = $"Saved: {fileName}";
    }

    private Screen GetTargetScreen()
    {
        Screen current = Screen.FromControl(this);
        foreach (Screen s in Screen.AllScreens)
        {
            if (s.DeviceName != current.DeviceName)
                return s;
        }
        return current; // fallback: same screen if only one monitor
    }

    private void btnSpyDz_Click(object sender, EventArgs e) => CaptureAndSave("SPY", "DZ");
    private void btnSpySz_Click(object sender, EventArgs e) => CaptureAndSave("SPY", "SZ");
}
