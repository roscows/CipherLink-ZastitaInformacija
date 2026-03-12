using System;
using System.IO;
using System.Windows.Forms;

public static class Logger
{
    private static RichTextBox _output;
    private static string _logFilePath = "aktivnosti_log.txt";

    public static void Initialize(RichTextBox rtb)
    {
        _output = rtb;
    }

    public static void Log(string message)
    {
        string timestamp = DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss");
        string logEntry = $"[{timestamp}] {message}";

        try { File.AppendAllText(_logFilePath, logEntry + Environment.NewLine); } catch { }

        if (_output != null)
        {
            if (_output.InvokeRequired)
            {
                _output.Invoke(new Action(() => UpdateUI(logEntry)));
            }
            else
            {
                UpdateUI(logEntry);
            }
        }
    }

    private static void UpdateUI(string entry)
    {
        _output.AppendText(entry + Environment.NewLine);
        _output.ScrollToCaret(); 
    }
}