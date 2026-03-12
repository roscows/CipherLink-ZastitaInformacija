using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.IO;

namespace ZIProj
{
    public partial class MainForm : Form
    {
        WatchdogService _fsw = new WatchdogService();
        TcpService _tcp = new TcpService();
        bool _isServerRunning = false;

        public MainForm()
        {
            InitializeComponent();
            tabPage1.Text = "Podešavanja";
            tabPage2.Text = "Algoritmi";
            tabPage3.Text = "FSW Automatik";
            tabPage4.Text = "Mrežna Razmena";
            Logger.Initialize(rtbLogs); 
        }

        private void btnBrowseTarget_Click(object sender, EventArgs e)
        {
            using (var fbd = new FolderBrowserDialog())
            {
                if (fbd.ShowDialog() == DialogResult.OK)
                {
                    txtTargetFolder.Text = fbd.SelectedPath;
                    Logger.Log($"Izabran Target folder: {fbd.SelectedPath}");
                }
            }
        }

        private void btnBrowseX_Click(object sender, EventArgs e)
        {
            using (var fbd = new FolderBrowserDialog())
            {
                if (fbd.ShowDialog() == DialogResult.OK)
                {
                    txtFolderX.Text = fbd.SelectedPath;
                    Logger.Log($"Izabran Folder X: {fbd.SelectedPath}");
                }
            }
        }

        private void btnStartFSW_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrEmpty(txtTargetFolder.Text) || string.IsNullOrEmpty(txtFolderX.Text))
            {
                MessageBox.Show("Molimo izaberite foldere prvo!");
                return;
            }

            try
            {
                _fsw.K1 = txtK1.Text;
                _fsw.K2 = txtK2.Text;
                _fsw.LeaKey = Prepare16Bytes(txtLeaKey.Text);
                _fsw.IV = Prepare16Bytes(txtIV.Text);

                _fsw.Start(txtTargetFolder.Text, txtFolderX.Text, rbLea.Checked);

                btnStartFSW.Enabled = false;
                btnStopFSW.Enabled = true;
                lblFSWStatus.Text = "Status: AKTIVAN";
                lblFSWStatus.ForeColor = Color.Green;
            }
            catch (Exception ex)
            {
                Logger.Log($"Greška pri pokretanju FSW: {ex.Message}");
            }
        }

        private void btnStopFSW_Click(object sender, EventArgs e)
        {
            _fsw.Stop();
            btnStartFSW.Enabled = true;
            btnStopFSW.Enabled = false;
            lblFSWStatus.Text = "Status: ISKLJUČEN";
            lblFSWStatus.ForeColor = Color.Red;
        }

        private void btnStartServer_Click(object sender, EventArgs e)
        {
            if (!_isServerRunning)
            {
                try
                {
                    int port = (int)numPort.Value;

                    byte[] lKey = Prepare16Bytes(txtLeaKey.Text);
                    byte[] lIv = Prepare16Bytes(txtIV.Text);

                    _tcp.StartListening(port, txtFolderX.Text, txtK1.Text, txtK2.Text, lKey, lIv);

                    _isServerRunning = true;
                    btnStartServer.Text = "ZAUSTAVI SERVER";
                    btnStartServer.BackColor = Color.Tomato; 

                    Logger.Log($"TCP Server je pokrenut na portu {port}.");
                }
                catch (Exception ex)
                {
                    Logger.Log($"Greška pri pokretanju servera: {ex.Message}");
                }
            }
            else
            {
                try
                {
                    _tcp.Stop();

                    _isServerRunning = false;
                    btnStartServer.Text = "Slušaj za dolazne fajlove";
                    btnStartServer.BackColor = SystemColors.Control;
                    btnStartServer.UseVisualStyleBackColor = true;

                    Logger.Log("TCP Server je zaustavljen.");
                }
                catch (Exception ex)
                {
                    Logger.Log($"Greška pri gašenju servera: {ex.Message}");
                }
            }
        }

        private async void btnSendFile_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrEmpty(txtIPAddress.Text))
            {
                MessageBox.Show("Unesite IP adresu primaoca!");
                return;
            }

            using (OpenFileDialog ofd = new OpenFileDialog())
            {
                if (Directory.Exists(txtFolderX.Text))
                    ofd.InitialDirectory = txtFolderX.Text;

                ofd.Filter = "Encrypted files (*.enc)|*.enc|All files (*.*)|*.*";

                if (ofd.ShowDialog() == DialogResult.OK)
                {
                    btnSendFile.Enabled = false; 
                    await _tcp.SendFile(txtIPAddress.Text, (int)numPort.Value, ofd.FileName);
                    btnSendFile.Enabled = true;
                }
            }
        }
        private byte[] Prepare16Bytes(string input)
        {
            byte[] bytes = Encoding.ASCII.GetBytes(input);
            byte[] result = new byte[16];

            Array.Copy(bytes, result, Math.Min(bytes.Length, 16));
            return result;
        }
    }
}
