using System;
using System.IO;
using System.Net;
using System.Net.Sockets;
using System.Threading.Tasks;

public class TcpService
{
    private TcpListener _listener;
    private bool _isRunning;

    public async Task SendFile(string ip, int port, string filePath)
    {
        try
        {
            using (TcpClient client = new TcpClient())
            {
                await client.ConnectAsync(ip, port);
                using (NetworkStream ns = client.GetStream())
                using (FileStream fs = File.OpenRead(filePath))
                {
                    Logger.Log($"TCP: Šaljem fajl {Path.GetFileName(filePath)}...");
                    await fs.CopyToAsync(ns);
                    Logger.Log("TCP: Slanje završeno.");
                }
            }
        }
        catch (Exception ex)
        {
            Logger.Log($"TCP Greška pri slanju: {ex.Message}");
        }
    }

    public async void StartListening(int port, string downloadDir, string k1, string k2, byte[] leaKey, byte[] iv)
    {
        _listener = new TcpListener(IPAddress.Any, port);
        _listener.Start();
        _isRunning = true;
        Logger.Log($"TCP Server pokrenut na portu {port}. Čekam fajlove...");

        while (_isRunning)
        {
            try
            {
                using (TcpClient client = await _listener.AcceptTcpClientAsync())
                using (NetworkStream ns = client.GetStream())
                {
                    string tempPath = Path.Combine(downloadDir, "received_temp.enc");

                    using (FileStream fs = new FileStream(tempPath, FileMode.Create))
                    {
                        await ns.CopyToAsync(fs);
                    }

                    Logger.Log("TCP: Fajl primljen. Pokrećem verifikaciju i dekripciju...");

                    EncryptionManager.DecryptAndVerify(tempPath, downloadDir, k1, k2, leaKey, iv);
                }
            }
            catch {  }
        }
    }

    public void Stop() { _isRunning = false; _listener?.Stop(); }
}