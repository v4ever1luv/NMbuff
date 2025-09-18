using System;
using System.Runtime.InteropServices;
using System.Text;
using System.Windows.Forms;

class Program : Form
{
    [DllImport("user32.dll")]
    private static extern bool IsWindowVisible(IntPtr hWnd);
    [DllImport("user32.dll")]
    private static extern int GetWindowText(IntPtr hWnd, StringBuilder text, int count);
    [DllImport("user32.dll")]
    private static extern int GetWindowTextLength(IntPtr hWnd);
    [DllImport("user32.dll")]
    private static extern bool EnumWindows(EnumWindowsProc enumProc, IntPtr lParam);
    [DllImport("user32.dll")]
    private static extern void keybd_event(byte bVk, byte bScan, int dwFlags, int dwExtraInfo);
    [DllImport("user32.dll")]
    private static extern IntPtr GetForegroundWindow();
    [DllImport("user32.dll")]
    private static extern bool SetForegroundWindow(IntPtr hWnd);

    private delegate bool EnumWindowsProc(IntPtr hWnd, IntPtr lParam);

    private ListBox listWindows;
    private Button btnRefresh, btnBuff;
    private TextBox txtSeconds;
    private CheckBox chkAuto;
    private System.Windows.Forms.Timer buffTimer;

    private IntPtr selectedWindow = IntPtr.Zero;
    private const int KEYEVENTF_KEYUP = 0x0002;
    private const byte VK_F2 = 0x71;

    public Program()
    {
        this.Text = "Buff Tool VLTK 2.0 - 1 cửa sổ";
        this.Width = 400;
        this.Height = 300;

        listWindows = new ListBox { Left = 10, Top = 10, Width = 360, Height = 180 };
        btnRefresh = new Button { Left = 10, Top = 200, Width = 100, Text = "Làm mới" };
        btnBuff = new Button { Left = 120, Top = 200, Width = 100, Text = "Buff ngay" };
        txtSeconds = new TextBox { Left = 230, Top = 200, Width = 50, Text = "10" };
        chkAuto = new CheckBox { Left = 290, Top = 202, Width = 100, Text = "Auto Buff" };

        this.Controls.Add(listWindows);
        this.Controls.Add(btnRefresh);
        this.Controls.Add(btnBuff);
        this.Controls.Add(txtSeconds);
        this.Controls.Add(chkAuto);

        btnRefresh.Click += (s, e) => LoadWindows();
        btnBuff.Click += (s, e) => BuffSelectedWindow();
        listWindows.SelectedIndexChanged += (s, e) =>
        {
            if (listWindows.SelectedItem is WindowItem wi)
                selectedWindow = wi.Handle;
        };
        chkAuto.CheckedChanged += (s, e) => ToggleAuto();

        buffTimer = new System.Windows.Forms.Timer();
        buffTimer.Tick += (s, e) => BuffSelectedWindow();

        LoadWindows();
    }

    private void LoadWindows()
    {
        listWindows.Items.Clear();
        EnumWindows((hWnd, lParam) =>
        {
            if (IsWindowVisible(hWnd))
            {
                int len = GetWindowTextLength(hWnd);
                if (len > 0)
                {
                    StringBuilder sb = new StringBuilder(len + 1);
                    GetWindowText(hWnd, sb, sb.Capacity);
                    string title = sb.ToString();
                    if (!string.IsNullOrWhiteSpace(title))
                    {
                        listWindows.Items.Add(new WindowItem { Handle = hWnd, Title = title });
                    }
                }
            }
            return true;
        }, IntPtr.Zero);
    }

    private void BuffSelectedWindow()
    {
        if (selectedWindow == IntPtr.Zero) return;

        IntPtr originalWindow = GetForegroundWindow();
        SetForegroundWindow(selectedWindow);
        System.Threading.Thread.Sleep(120); // focus đủ lâu để game nhận F2
        keybd_event(VK_F2, 0, 0, 0);
        keybd_event(VK_F2, 0, KEYEVENTF_KEYUP, 0);

        if (originalWindow != IntPtr.Zero && originalWindow != selectedWindow)
        {
            System.Threading.Thread.Sleep(50);
            SetForegroundWindow(originalWindow);
        }
    }

    private void ToggleAuto()
    {
        if (chkAuto.Checked)
        {
            if (int.TryParse(txtSeconds.Text, out int sec) && sec > 0)
            {
                buffTimer.Interval = sec * 1000;
                buffTimer.Start();
            }
        }
        else
        {
            buffTimer.Stop();
        }
    }

    [STAThread]
    static void Main()
    {
        Application.EnableVisualStyles();
        Application.Run(new Program());
    }

    private class WindowItem
    {
        public IntPtr Handle { get; set; }
        public string Title { get; set; } = ""; // tránh CS8618
        public override string ToString() => Title;
    }
}
