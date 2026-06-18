namespace ScreenClipper;

public partial class Form1 : Form
{
    private const string SaveFolder = @"C:\Forum";
    private static readonly string[] Symbols = { "SPY", "QQQ", "MES", "MNQ", "MCL", "MGC", "AAPL", "TSLA" };

    public Form1()
    {
        InitializeComponent();
        CreateSymbolButtons();
    }

    private void CreateSymbolButtons()
    {
        const int startX = 30, startY = 30;
        const int buttonWidth = 120, buttonHeight = 50;
        const int gapX = 15, gapY = 10;

        for (int i = 0; i < Symbols.Length; i++)
        {
            string symbol = Symbols[i];
            int x = startX + i * (buttonWidth + gapX);

            Controls.Add(MakeCaptureButton(symbol, "SZ", x, startY, buttonWidth, buttonHeight));
            Controls.Add(MakeCaptureButton(symbol, "DZ", x, startY + buttonHeight + gapY, buttonWidth, buttonHeight));
        }

        int totalWidth = startX * 2 + Symbols.Length * buttonWidth + (Symbols.Length - 1) * gapX;
        ClientSize = new Size(totalWidth, ClientSize.Height);
        lblStatus.Width = totalWidth - startX * 2;
    }

    private Button MakeCaptureButton(string symbol, string zoneType, int x, int y, int width, int height)
    {
        var button = new Button
        {
            Location = new Point(x, y),
            Size = new Size(width, height),
            Text = $"{symbol}_{zoneType}",
            Font = new Font("Segoe UI", 11F, FontStyle.Bold)
        };
        button.Click += (_, _) => CaptureAndSave(symbol, zoneType);
        return button;
    }

    private void CaptureAndSave(string symbol, string zoneType)
    {
        Screen target = GetTargetScreen();
        Rectangle bounds = target.Bounds;

        using var bitmap = new Bitmap(bounds.Width, bounds.Height);
        using var g = Graphics.FromImage(bitmap);
        g.CopyFromScreen(bounds.Location, Point.Empty, bounds.Size);

        Directory.CreateDirectory(SaveFolder);
        string fileName = $"{symbol}_{zoneType}_{DateTime.Now:yyyyMMdd_HHmmss}.png";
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

}
