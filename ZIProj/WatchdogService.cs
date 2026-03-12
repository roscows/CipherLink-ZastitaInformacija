using System;
using System.IO;

public class WatchdogService
{
    private FileSystemWatcher _watcher;
    private string _outputDir;
    private bool _useLea;
    public string K1 { get; set; }
    public string K2 { get; set; }
    public byte[] LeaKey { get; set; }
    public byte[] IV { get; set; }

    public void Start(string targetPath, string outputDir, bool useLea)
    {
        _outputDir = outputDir;
        _useLea = useLea;

        _watcher = new FileSystemWatcher(targetPath);
        _watcher.NotifyFilter = NotifyFilters.FileName | NotifyFilters.LastWrite;

        _watcher.Created += OnCreated;

        _watcher.EnableRaisingEvents = true;
        Logger.Log($"FSW: Pokrenut na putanji {targetPath}");
    }

    public void Stop()
    {
        if (_watcher != null)
        {
            _watcher.EnableRaisingEvents = false;
            _watcher.Dispose();
            Logger.Log("FSW: Zaustavljen.");
        }
    }

    private void OnCreated(object sender, FileSystemEventArgs e)
    {
        Logger.Log($"FSW: Detektovan novi fajl: {e.Name}");

        System.Threading.Thread.Sleep(500);

        EncryptionManager.ProcessFile(e.FullPath, _outputDir, K1, K2, _useLea, LeaKey, IV);
    }
}