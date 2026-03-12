namespace ZIProj
{
    partial class MainForm
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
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
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            this.tabControl1 = new System.Windows.Forms.TabControl();
            this.tabPage1 = new System.Windows.Forms.TabPage();
            this.btnBrowseX = new System.Windows.Forms.Button();
            this.txtFolderX = new System.Windows.Forms.TextBox();
            this.lblFolderX = new System.Windows.Forms.Label();
            this.btnBrowseTarget = new System.Windows.Forms.Button();
            this.txtTargetFolder = new System.Windows.Forms.TextBox();
            this.lblTarget = new System.Windows.Forms.Label();
            this.tabPage2 = new System.Windows.Forms.TabPage();
            this.groupBox1 = new System.Windows.Forms.GroupBox();
            this.txtIV = new System.Windows.Forms.TextBox();
            this.txtLeaKey = new System.Windows.Forms.TextBox();
            this.txtK2 = new System.Windows.Forms.TextBox();
            this.txtK1 = new System.Windows.Forms.TextBox();
            this.txtIV2 = new System.Windows.Forms.Label();
            this.txtLeaKey1 = new System.Windows.Forms.Label();
            this.txtK22 = new System.Windows.Forms.Label();
            this.txtK11 = new System.Windows.Forms.Label();
            this.rbLea = new System.Windows.Forms.RadioButton();
            this.rbFoursquare = new System.Windows.Forms.RadioButton();
            this.tabPage3 = new System.Windows.Forms.TabPage();
            this.lblFSWStatus = new System.Windows.Forms.Label();
            this.btnStopFSW = new System.Windows.Forms.Button();
            this.btnStartFSW = new System.Windows.Forms.Button();
            this.tabPage4 = new System.Windows.Forms.TabPage();
            this.groupBox3 = new System.Windows.Forms.GroupBox();
            this.btnSendFile = new System.Windows.Forms.Button();
            this.txtIPAddress = new System.Windows.Forms.TextBox();
            this.label2 = new System.Windows.Forms.Label();
            this.groupBox2 = new System.Windows.Forms.GroupBox();
            this.btnStartServer = new System.Windows.Forms.Button();
            this.numPort = new System.Windows.Forms.NumericUpDown();
            this.label1 = new System.Windows.Forms.Label();
            this.rtbLogs = new System.Windows.Forms.RichTextBox();
            this.tabControl1.SuspendLayout();
            this.tabPage1.SuspendLayout();
            this.tabPage2.SuspendLayout();
            this.groupBox1.SuspendLayout();
            this.tabPage3.SuspendLayout();
            this.tabPage4.SuspendLayout();
            this.groupBox3.SuspendLayout();
            this.groupBox2.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.numPort)).BeginInit();
            this.SuspendLayout();
            // 
            // tabControl1
            // 
            this.tabControl1.Controls.Add(this.tabPage1);
            this.tabControl1.Controls.Add(this.tabPage2);
            this.tabControl1.Controls.Add(this.tabPage3);
            this.tabControl1.Controls.Add(this.tabPage4);
            this.tabControl1.Dock = System.Windows.Forms.DockStyle.Top;
            this.tabControl1.Location = new System.Drawing.Point(0, 0);
            this.tabControl1.Name = "tabControl1";
            this.tabControl1.SelectedIndex = 0;
            this.tabControl1.Size = new System.Drawing.Size(882, 221);
            this.tabControl1.TabIndex = 0;
            // 
            // tabPage1
            // 
            this.tabPage1.Controls.Add(this.btnBrowseX);
            this.tabPage1.Controls.Add(this.txtFolderX);
            this.tabPage1.Controls.Add(this.lblFolderX);
            this.tabPage1.Controls.Add(this.btnBrowseTarget);
            this.tabPage1.Controls.Add(this.txtTargetFolder);
            this.tabPage1.Controls.Add(this.lblTarget);
            this.tabPage1.Location = new System.Drawing.Point(4, 25);
            this.tabPage1.Name = "tabPage1";
            this.tabPage1.Padding = new System.Windows.Forms.Padding(3);
            this.tabPage1.Size = new System.Drawing.Size(874, 192);
            this.tabPage1.TabIndex = 0;
            this.tabPage1.Text = "tabPage1";
            this.tabPage1.UseVisualStyleBackColor = true;
            // 
            // btnBrowseX
            // 
            this.btnBrowseX.Location = new System.Drawing.Point(281, 33);
            this.btnBrowseX.Name = "btnBrowseX";
            this.btnBrowseX.Size = new System.Drawing.Size(75, 23);
            this.btnBrowseX.TabIndex = 5;
            this.btnBrowseX.Text = "Pretraži...";
            this.btnBrowseX.UseVisualStyleBackColor = true;
            this.btnBrowseX.Click += new System.EventHandler(this.btnBrowseX_Click);
            // 
            // txtFolderX
            // 
            this.txtFolderX.Location = new System.Drawing.Point(135, 35);
            this.txtFolderX.Name = "txtFolderX";
            this.txtFolderX.ReadOnly = true;
            this.txtFolderX.Size = new System.Drawing.Size(129, 22);
            this.txtFolderX.TabIndex = 4;
            // 
            // lblFolderX
            // 
            this.lblFolderX.AutoSize = true;
            this.lblFolderX.Location = new System.Drawing.Point(11, 33);
            this.lblFolderX.Name = "lblFolderX";
            this.lblFolderX.Size = new System.Drawing.Size(92, 16);
            this.lblFolderX.TabIndex = 3;
            this.lblFolderX.Text = "Direktorijum X ";
            // 
            // btnBrowseTarget
            // 
            this.btnBrowseTarget.Location = new System.Drawing.Point(281, 5);
            this.btnBrowseTarget.Name = "btnBrowseTarget";
            this.btnBrowseTarget.Size = new System.Drawing.Size(75, 23);
            this.btnBrowseTarget.TabIndex = 2;
            this.btnBrowseTarget.Text = "Pretraži...";
            this.btnBrowseTarget.UseVisualStyleBackColor = true;
            this.btnBrowseTarget.Click += new System.EventHandler(this.btnBrowseTarget_Click);
            // 
            // txtTargetFolder
            // 
            this.txtTargetFolder.Location = new System.Drawing.Point(135, 6);
            this.txtTargetFolder.Name = "txtTargetFolder";
            this.txtTargetFolder.ReadOnly = true;
            this.txtTargetFolder.Size = new System.Drawing.Size(129, 22);
            this.txtTargetFolder.TabIndex = 1;
            // 
            // lblTarget
            // 
            this.lblTarget.AutoSize = true;
            this.lblTarget.Location = new System.Drawing.Point(8, 3);
            this.lblTarget.Name = "lblTarget";
            this.lblTarget.Size = new System.Drawing.Size(121, 16);
            this.lblTarget.TabIndex = 0;
            this.lblTarget.Text = "Target Direktorijum";
            // 
            // tabPage2
            // 
            this.tabPage2.Controls.Add(this.groupBox1);
            this.tabPage2.Location = new System.Drawing.Point(4, 25);
            this.tabPage2.Name = "tabPage2";
            this.tabPage2.Padding = new System.Windows.Forms.Padding(3);
            this.tabPage2.Size = new System.Drawing.Size(874, 192);
            this.tabPage2.TabIndex = 1;
            this.tabPage2.Text = "tabPage2";
            this.tabPage2.UseVisualStyleBackColor = true;
            // 
            // groupBox1
            // 
            this.groupBox1.Controls.Add(this.txtIV);
            this.groupBox1.Controls.Add(this.txtLeaKey);
            this.groupBox1.Controls.Add(this.txtK2);
            this.groupBox1.Controls.Add(this.txtK1);
            this.groupBox1.Controls.Add(this.txtIV2);
            this.groupBox1.Controls.Add(this.txtLeaKey1);
            this.groupBox1.Controls.Add(this.txtK22);
            this.groupBox1.Controls.Add(this.txtK11);
            this.groupBox1.Controls.Add(this.rbLea);
            this.groupBox1.Controls.Add(this.rbFoursquare);
            this.groupBox1.Location = new System.Drawing.Point(8, 6);
            this.groupBox1.Name = "groupBox1";
            this.groupBox1.Size = new System.Drawing.Size(376, 180);
            this.groupBox1.TabIndex = 0;
            this.groupBox1.TabStop = false;
            this.groupBox1.Text = "groupBox1";
            // 
            // txtIV
            // 
            this.txtIV.Location = new System.Drawing.Point(258, 143);
            this.txtIV.MaxLength = 16;
            this.txtIV.Name = "txtIV";
            this.txtIV.Size = new System.Drawing.Size(112, 22);
            this.txtIV.TabIndex = 9;
            // 
            // txtLeaKey
            // 
            this.txtLeaKey.Location = new System.Drawing.Point(258, 102);
            this.txtLeaKey.MaxLength = 16;
            this.txtLeaKey.Name = "txtLeaKey";
            this.txtLeaKey.Size = new System.Drawing.Size(112, 22);
            this.txtLeaKey.TabIndex = 8;
            // 
            // txtK2
            // 
            this.txtK2.Location = new System.Drawing.Point(258, 62);
            this.txtK2.Name = "txtK2";
            this.txtK2.Size = new System.Drawing.Size(112, 22);
            this.txtK2.TabIndex = 7;
            // 
            // txtK1
            // 
            this.txtK1.Location = new System.Drawing.Point(258, 23);
            this.txtK1.Name = "txtK1";
            this.txtK1.Size = new System.Drawing.Size(112, 22);
            this.txtK1.TabIndex = 6;
            // 
            // txtIV2
            // 
            this.txtIV2.AutoSize = true;
            this.txtIV2.Location = new System.Drawing.Point(101, 146);
            this.txtIV2.Name = "txtIV2";
            this.txtIV2.Size = new System.Drawing.Size(146, 16);
            this.txtIV2.TabIndex = 5;
            this.txtIV2.Text = "PCBC IV (16 karaktera):";
            // 
            // txtLeaKey1
            // 
            this.txtLeaKey1.AutoSize = true;
            this.txtLeaKey1.Location = new System.Drawing.Point(101, 105);
            this.txtLeaKey1.Name = "txtLeaKey1";
            this.txtLeaKey1.Size = new System.Drawing.Size(151, 16);
            this.txtLeaKey1.TabIndex = 4;
            this.txtLeaKey1.Text = "LEA Ključ (16 karaktera):";
            // 
            // txtK22
            // 
            this.txtK22.AutoSize = true;
            this.txtK22.Location = new System.Drawing.Point(106, 62);
            this.txtK22.Name = "txtK22";
            this.txtK22.Size = new System.Drawing.Size(120, 16);
            this.txtK22.TabIndex = 3;
            this.txtK22.Text = "Foursquare Ključ 2:";
            // 
            // txtK11
            // 
            this.txtK11.AutoSize = true;
            this.txtK11.Location = new System.Drawing.Point(106, 26);
            this.txtK11.Name = "txtK11";
            this.txtK11.Size = new System.Drawing.Size(120, 16);
            this.txtK11.TabIndex = 2;
            this.txtK11.Text = "Foursquare Ključ 1:";
            // 
            // rbLea
            // 
            this.rbLea.AutoSize = true;
            this.rbLea.Location = new System.Drawing.Point(7, 49);
            this.rbLea.Name = "rbLea";
            this.rbLea.Size = new System.Drawing.Size(93, 20);
            this.rbLea.TabIndex = 1;
            this.rbLea.Text = "LEA-PCBC";
            this.rbLea.UseVisualStyleBackColor = true;
            // 
            // rbFoursquare
            // 
            this.rbFoursquare.AutoSize = true;
            this.rbFoursquare.Checked = true;
            this.rbFoursquare.Location = new System.Drawing.Point(7, 22);
            this.rbFoursquare.Name = "rbFoursquare";
            this.rbFoursquare.Size = new System.Drawing.Size(97, 20);
            this.rbFoursquare.TabIndex = 0;
            this.rbFoursquare.TabStop = true;
            this.rbFoursquare.Text = "Foursquare";
            this.rbFoursquare.UseVisualStyleBackColor = true;
            // 
            // tabPage3
            // 
            this.tabPage3.Controls.Add(this.lblFSWStatus);
            this.tabPage3.Controls.Add(this.btnStopFSW);
            this.tabPage3.Controls.Add(this.btnStartFSW);
            this.tabPage3.Location = new System.Drawing.Point(4, 25);
            this.tabPage3.Name = "tabPage3";
            this.tabPage3.Padding = new System.Windows.Forms.Padding(3);
            this.tabPage3.Size = new System.Drawing.Size(874, 192);
            this.tabPage3.TabIndex = 2;
            this.tabPage3.Text = "tabPage3";
            this.tabPage3.UseVisualStyleBackColor = true;
            // 
            // lblFSWStatus
            // 
            this.lblFSWStatus.AutoSize = true;
            this.lblFSWStatus.ForeColor = System.Drawing.Color.Red;
            this.lblFSWStatus.Location = new System.Drawing.Point(216, 42);
            this.lblFSWStatus.Name = "lblFSWStatus";
            this.lblFSWStatus.Size = new System.Drawing.Size(122, 16);
            this.lblFSWStatus.TabIndex = 2;
            this.lblFSWStatus.Text = "Status: ISKLJUČEN";
            // 
            // btnStopFSW
            // 
            this.btnStopFSW.BackColor = System.Drawing.Color.Red;
            this.btnStopFSW.Enabled = false;
            this.btnStopFSW.Location = new System.Drawing.Point(28, 58);
            this.btnStopFSW.Name = "btnStopFSW";
            this.btnStopFSW.Size = new System.Drawing.Size(149, 23);
            this.btnStopFSW.TabIndex = 1;
            this.btnStopFSW.Text = "ZAUSTAVI FSW";
            this.btnStopFSW.UseVisualStyleBackColor = false;
            this.btnStopFSW.Click += new System.EventHandler(this.btnStopFSW_Click);
            // 
            // btnStartFSW
            // 
            this.btnStartFSW.BackColor = System.Drawing.Color.Green;
            this.btnStartFSW.Location = new System.Drawing.Point(28, 17);
            this.btnStartFSW.Name = "btnStartFSW";
            this.btnStartFSW.Size = new System.Drawing.Size(149, 23);
            this.btnStartFSW.TabIndex = 0;
            this.btnStartFSW.Text = "POKRENI FSW";
            this.btnStartFSW.UseVisualStyleBackColor = false;
            this.btnStartFSW.Click += new System.EventHandler(this.btnStartFSW_Click);
            // 
            // tabPage4
            // 
            this.tabPage4.Controls.Add(this.groupBox3);
            this.tabPage4.Controls.Add(this.groupBox2);
            this.tabPage4.Location = new System.Drawing.Point(4, 25);
            this.tabPage4.Name = "tabPage4";
            this.tabPage4.Padding = new System.Windows.Forms.Padding(3);
            this.tabPage4.Size = new System.Drawing.Size(874, 192);
            this.tabPage4.TabIndex = 3;
            this.tabPage4.Text = "tabPage4";
            this.tabPage4.UseVisualStyleBackColor = true;
            // 
            // groupBox3
            // 
            this.groupBox3.Controls.Add(this.btnSendFile);
            this.groupBox3.Controls.Add(this.txtIPAddress);
            this.groupBox3.Controls.Add(this.label2);
            this.groupBox3.Location = new System.Drawing.Point(388, 6);
            this.groupBox3.Name = "groupBox3";
            this.groupBox3.Size = new System.Drawing.Size(382, 183);
            this.groupBox3.TabIndex = 1;
            this.groupBox3.TabStop = false;
            this.groupBox3.Text = "Klijent";
            // 
            // btnSendFile
            // 
            this.btnSendFile.Location = new System.Drawing.Point(6, 70);
            this.btnSendFile.Name = "btnSendFile";
            this.btnSendFile.Size = new System.Drawing.Size(256, 23);
            this.btnSendFile.TabIndex = 3;
            this.btnSendFile.Text = "Izaberi i Pošalji Kriptovan Fajl";
            this.btnSendFile.UseVisualStyleBackColor = true;
            this.btnSendFile.Click += new System.EventHandler(this.btnSendFile_Click);
            // 
            // txtIPAddress
            // 
            this.txtIPAddress.Location = new System.Drawing.Point(137, 30);
            this.txtIPAddress.Name = "txtIPAddress";
            this.txtIPAddress.Size = new System.Drawing.Size(100, 22);
            this.txtIPAddress.TabIndex = 1;
            this.txtIPAddress.Text = "127.0.0.1";
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Location = new System.Drawing.Point(17, 30);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(69, 16);
            this.label2.TabIndex = 0;
            this.label2.Text = "IP Adresa:";
            // 
            // groupBox2
            // 
            this.groupBox2.Controls.Add(this.btnStartServer);
            this.groupBox2.Controls.Add(this.numPort);
            this.groupBox2.Controls.Add(this.label1);
            this.groupBox2.Location = new System.Drawing.Point(8, 6);
            this.groupBox2.Name = "groupBox2";
            this.groupBox2.Size = new System.Drawing.Size(374, 183);
            this.groupBox2.TabIndex = 0;
            this.groupBox2.TabStop = false;
            this.groupBox2.Text = "Server";
            // 
            // btnStartServer
            // 
            this.btnStartServer.Location = new System.Drawing.Point(183, 24);
            this.btnStartServer.Name = "btnStartServer";
            this.btnStartServer.Size = new System.Drawing.Size(173, 23);
            this.btnStartServer.TabIndex = 2;
            this.btnStartServer.Text = "Slušaj za dolazne fajlove";
            this.btnStartServer.UseVisualStyleBackColor = true;
            this.btnStartServer.Click += new System.EventHandler(this.btnStartServer_Click);
            // 
            // numPort
            // 
            this.numPort.Location = new System.Drawing.Point(57, 25);
            this.numPort.Maximum = new decimal(new int[] {
            9999,
            0,
            0,
            0});
            this.numPort.Name = "numPort";
            this.numPort.Size = new System.Drawing.Size(120, 22);
            this.numPort.TabIndex = 1;
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Location = new System.Drawing.Point(6, 27);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(34, 16);
            this.label1.TabIndex = 0;
            this.label1.Text = "Port:";
            // 
            // rtbLogs
            // 
            this.rtbLogs.BackColor = System.Drawing.Color.Black;
            this.rtbLogs.Dock = System.Windows.Forms.DockStyle.Fill;
            this.rtbLogs.ForeColor = System.Drawing.Color.Lime;
            this.rtbLogs.Location = new System.Drawing.Point(0, 221);
            this.rtbLogs.Name = "rtbLogs";
            this.rtbLogs.Size = new System.Drawing.Size(882, 382);
            this.rtbLogs.TabIndex = 1;
            this.rtbLogs.Text = "";
            // 
            // MainForm
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(882, 603);
            this.Controls.Add(this.rtbLogs);
            this.Controls.Add(this.tabControl1);
            this.Name = "MainForm";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "CryptoGuard v1.0 - Zaštita Informacija 2025";
            this.tabControl1.ResumeLayout(false);
            this.tabPage1.ResumeLayout(false);
            this.tabPage1.PerformLayout();
            this.tabPage2.ResumeLayout(false);
            this.groupBox1.ResumeLayout(false);
            this.groupBox1.PerformLayout();
            this.tabPage3.ResumeLayout(false);
            this.tabPage3.PerformLayout();
            this.tabPage4.ResumeLayout(false);
            this.groupBox3.ResumeLayout(false);
            this.groupBox3.PerformLayout();
            this.groupBox2.ResumeLayout(false);
            this.groupBox2.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.numPort)).EndInit();
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.TabControl tabControl1;
        private System.Windows.Forms.TabPage tabPage1;
        private System.Windows.Forms.TabPage tabPage2;
        private System.Windows.Forms.Button btnBrowseTarget;
        private System.Windows.Forms.TextBox txtTargetFolder;
        private System.Windows.Forms.Label lblTarget;
        private System.Windows.Forms.TabPage tabPage3;
        private System.Windows.Forms.TabPage tabPage4;
        private System.Windows.Forms.RichTextBox rtbLogs;
        private System.Windows.Forms.Button btnBrowseX;
        private System.Windows.Forms.TextBox txtFolderX;
        private System.Windows.Forms.Label lblFolderX;
        private System.Windows.Forms.GroupBox groupBox1;
        private System.Windows.Forms.RadioButton rbLea;
        private System.Windows.Forms.RadioButton rbFoursquare;
        private System.Windows.Forms.Label txtIV2;
        private System.Windows.Forms.Label txtLeaKey1;
        private System.Windows.Forms.Label txtK22;
        private System.Windows.Forms.Label txtK11;
        private System.Windows.Forms.Button btnStopFSW;
        private System.Windows.Forms.Button btnStartFSW;
        private System.Windows.Forms.Label lblFSWStatus;
        private System.Windows.Forms.GroupBox groupBox3;
        private System.Windows.Forms.GroupBox groupBox2;
        private System.Windows.Forms.Button btnSendFile;
        private System.Windows.Forms.TextBox txtIPAddress;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.Button btnStartServer;
        private System.Windows.Forms.NumericUpDown numPort;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.TextBox txtIV;
        private System.Windows.Forms.TextBox txtLeaKey;
        private System.Windows.Forms.TextBox txtK2;
        private System.Windows.Forms.TextBox txtK1;
    }
}