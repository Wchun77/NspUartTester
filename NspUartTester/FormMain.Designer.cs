namespace NspUartTester
{
    partial class FormMain
    {
        private System.ComponentModel.IContainer components = null;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
                components.Dispose();
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        private void InitializeComponent()
        {
            this.grpConnection = new System.Windows.Forms.GroupBox();
            this.btnConnect = new System.Windows.Forms.Button();
            this.lblBaud = new System.Windows.Forms.Label();
            this.cmbBaud = new System.Windows.Forms.ComboBox();
            this.lblPort = new System.Windows.Forms.Label();
            this.cmbPort = new System.Windows.Forms.ComboBox();
            this.grpPlayback = new System.Windows.Forms.GroupBox();
            this.nudIndex = new System.Windows.Forms.NumericUpDown();
            this.lblIndex = new System.Windows.Forms.Label();
            this.btnPlay = new System.Windows.Forms.Button();
            this.btnStop = new System.Windows.Forms.Button();
            this.btnPause = new System.Windows.Forms.Button();
            this.btnResume = new System.Windows.Forms.Button();
            this.btnPlaySleep = new System.Windows.Forms.Button();
            this.grpVolume = new System.Windows.Forms.GroupBox();
            this.trkVolume = new System.Windows.Forms.TrackBar();
            this.lblVolumeVal = new System.Windows.Forms.Label();
            this.btnSetVol = new System.Windows.Forms.Button();
            this.grpRepeat = new System.Windows.Forms.GroupBox();
            this.nudRepeat = new System.Windows.Forms.NumericUpDown();
            this.lblRepeat = new System.Windows.Forms.Label();
            this.btnRepeat = new System.Windows.Forms.Button();
            this.btnStopRepeat = new System.Windows.Forms.Button();
            this.grpSystem = new System.Windows.Forms.GroupBox();
            this.btnReset = new System.Windows.Forms.Button();
            this.btnPwrDown = new System.Windows.Forms.Button();
            this.btnReadStatus = new System.Windows.Forms.Button();
            this.grpMultiPlay = new System.Windows.Forms.GroupBox();
            this.txtMultiPlay = new System.Windows.Forms.TextBox();
            this.lblMultiPlay = new System.Windows.Forms.Label();
            this.btnMultiPlay = new System.Windows.Forms.Button();
            this.grpLog = new System.Windows.Forms.GroupBox();
            this.txtLog = new System.Windows.Forms.RichTextBox();
            this.btnClearLog = new System.Windows.Forms.Button();
            this.lblStatus = new System.Windows.Forms.Label();

            // grpConnection
            this.grpConnection.Controls.Add(this.cmbPort);
            this.grpConnection.Controls.Add(this.lblPort);
            this.grpConnection.Controls.Add(this.cmbBaud);
            this.grpConnection.Controls.Add(this.lblBaud);
            this.grpConnection.Controls.Add(this.btnConnect);
            this.grpConnection.Location = new System.Drawing.Point(12, 12);
            this.grpConnection.Size = new System.Drawing.Size(360, 65);
            this.grpConnection.Text = "Connection";

            this.lblPort.Text = "Port:";
            this.lblPort.Location = new System.Drawing.Point(8, 26);
            this.lblPort.Size = new System.Drawing.Size(30, 20);

            this.cmbPort.Location = new System.Drawing.Point(42, 23);
            this.cmbPort.Size = new System.Drawing.Size(80, 21);
            this.cmbPort.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;

            this.lblBaud.Text = "Baud:";
            this.lblBaud.Location = new System.Drawing.Point(132, 26);
            this.lblBaud.Size = new System.Drawing.Size(35, 20);

            this.cmbBaud.Location = new System.Drawing.Point(170, 23);
            this.cmbBaud.Size = new System.Drawing.Size(90, 21);
            this.cmbBaud.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;

            this.btnConnect.Text = "Connect";
            this.btnConnect.Location = new System.Drawing.Point(272, 21);
            this.btnConnect.Size = new System.Drawing.Size(75, 25);
            this.btnConnect.Click += new System.EventHandler(this.btnConnect_Click);

            // grpPlayback
            this.grpPlayback.Controls.Add(this.lblIndex);
            this.grpPlayback.Controls.Add(this.nudIndex);
            this.grpPlayback.Controls.Add(this.btnPlay);
            this.grpPlayback.Controls.Add(this.btnStop);
            this.grpPlayback.Controls.Add(this.btnPause);
            this.grpPlayback.Controls.Add(this.btnResume);
            this.grpPlayback.Controls.Add(this.btnPlaySleep);
            this.grpPlayback.Location = new System.Drawing.Point(12, 85);
            this.grpPlayback.Size = new System.Drawing.Size(360, 100);
            this.grpPlayback.Text = "Playback";

            this.lblIndex.Text = "Index:";
            this.lblIndex.Location = new System.Drawing.Point(8, 26);
            this.lblIndex.Size = new System.Drawing.Size(38, 20);

            this.nudIndex.Location = new System.Drawing.Point(50, 23);
            this.nudIndex.Size = new System.Drawing.Size(70, 20);
            this.nudIndex.Minimum = 1;
            this.nudIndex.Maximum = 65535;
            this.nudIndex.Value = 1;

            this.btnPlay.Text = "Play";
            this.btnPlay.Location = new System.Drawing.Point(130, 22);
            this.btnPlay.Size = new System.Drawing.Size(60, 25);
            this.btnPlay.Click += new System.EventHandler(this.btnPlay_Click);

            this.btnStop.Text = "Stop";
            this.btnStop.Location = new System.Drawing.Point(196, 22);
            this.btnStop.Size = new System.Drawing.Size(60, 25);
            this.btnStop.Click += new System.EventHandler(this.btnStop_Click);

            this.btnPause.Text = "Pause";
            this.btnPause.Location = new System.Drawing.Point(8, 55);
            this.btnPause.Size = new System.Drawing.Size(70, 25);
            this.btnPause.Click += new System.EventHandler(this.btnPause_Click);

            this.btnResume.Text = "Resume";
            this.btnResume.Location = new System.Drawing.Point(85, 55);
            this.btnResume.Size = new System.Drawing.Size(70, 25);
            this.btnResume.Click += new System.EventHandler(this.btnResume_Click);

            this.btnPlaySleep.Text = "PlaySleep";
            this.btnPlaySleep.Location = new System.Drawing.Point(162, 55);
            this.btnPlaySleep.Size = new System.Drawing.Size(80, 25);
            this.btnPlaySleep.Click += new System.EventHandler(this.btnPlaySleep_Click);

            // grpVolume
            this.grpVolume.Controls.Add(this.trkVolume);
            this.grpVolume.Controls.Add(this.lblVolumeVal);
            this.grpVolume.Controls.Add(this.btnSetVol);
            this.grpVolume.Location = new System.Drawing.Point(12, 193);
            this.grpVolume.Size = new System.Drawing.Size(360, 65);
            this.grpVolume.Text = "Volume";

            this.trkVolume.Location = new System.Drawing.Point(8, 20);
            this.trkVolume.Size = new System.Drawing.Size(240, 35);
            this.trkVolume.Minimum = 0;
            this.trkVolume.Maximum = 0x80;
            this.trkVolume.Value = 0x80;
            this.trkVolume.TickFrequency = 16;
            this.trkVolume.Scroll += new System.EventHandler(this.trkVolume_Scroll);

            this.lblVolumeVal.Text = "0x80";
            this.lblVolumeVal.Location = new System.Drawing.Point(255, 28);
            this.lblVolumeVal.Size = new System.Drawing.Size(40, 20);

            this.btnSetVol.Text = "Set Vol";
            this.btnSetVol.Location = new System.Drawing.Point(300, 25);
            this.btnSetVol.Size = new System.Drawing.Size(55, 25);
            this.btnSetVol.Click += new System.EventHandler(this.btnSetVol_Click);

            // grpRepeat
            this.grpRepeat.Controls.Add(this.lblRepeat);
            this.grpRepeat.Controls.Add(this.nudRepeat);
            this.grpRepeat.Controls.Add(this.btnRepeat);
            this.grpRepeat.Controls.Add(this.btnStopRepeat);
            this.grpRepeat.Location = new System.Drawing.Point(12, 266);
            this.grpRepeat.Size = new System.Drawing.Size(360, 60);
            this.grpRepeat.Text = "Repeat";

            this.lblRepeat.Text = "Times (0=loop):";
            this.lblRepeat.Location = new System.Drawing.Point(8, 26);
            this.lblRepeat.Size = new System.Drawing.Size(95, 20);

            this.nudRepeat.Location = new System.Drawing.Point(108, 23);
            this.nudRepeat.Size = new System.Drawing.Size(55, 20);
            this.nudRepeat.Minimum = 0;
            this.nudRepeat.Maximum = 255;
            this.nudRepeat.Value = 1;

            this.btnRepeat.Text = "Repeat";
            this.btnRepeat.Location = new System.Drawing.Point(172, 22);
            this.btnRepeat.Size = new System.Drawing.Size(70, 25);
            this.btnRepeat.Click += new System.EventHandler(this.btnRepeat_Click);

            this.btnStopRepeat.Text = "Stop Repeat";
            this.btnStopRepeat.Location = new System.Drawing.Point(250, 22);
            this.btnStopRepeat.Size = new System.Drawing.Size(85, 25);
            this.btnStopRepeat.Click += new System.EventHandler(this.btnStopRepeat_Click);

            // grpMultiPlay
            this.grpMultiPlay.Controls.Add(this.lblMultiPlay);
            this.grpMultiPlay.Controls.Add(this.txtMultiPlay);
            this.grpMultiPlay.Controls.Add(this.btnMultiPlay);
            this.grpMultiPlay.Location = new System.Drawing.Point(12, 334);
            this.grpMultiPlay.Size = new System.Drawing.Size(360, 65);
            this.grpMultiPlay.Text = "Multi Play (1-byte index, comma separated)";

            this.lblMultiPlay.Text = "Indices:";
            this.lblMultiPlay.Location = new System.Drawing.Point(8, 26);
            this.lblMultiPlay.Size = new System.Drawing.Size(48, 20);

            this.txtMultiPlay.Location = new System.Drawing.Point(60, 23);
            this.txtMultiPlay.Size = new System.Drawing.Size(200, 20);
            this.txtMultiPlay.Text = "1,2,3";

            this.btnMultiPlay.Text = "MultiPlay";
            this.btnMultiPlay.Location = new System.Drawing.Point(268, 22);
            this.btnMultiPlay.Size = new System.Drawing.Size(80, 25);
            this.btnMultiPlay.Click += new System.EventHandler(this.btnMultiPlay_Click);

            // grpSystem
            this.grpSystem.Controls.Add(this.btnReset);
            this.grpSystem.Controls.Add(this.btnPwrDown);
            this.grpSystem.Controls.Add(this.btnReadStatus);
            this.grpSystem.Location = new System.Drawing.Point(12, 407);
            this.grpSystem.Size = new System.Drawing.Size(360, 60);
            this.grpSystem.Text = "System";

            this.btnReset.Text = "Reset";
            this.btnReset.Location = new System.Drawing.Point(8, 22);
            this.btnReset.Size = new System.Drawing.Size(70, 25);
            this.btnReset.Click += new System.EventHandler(this.btnReset_Click);

            this.btnPwrDown.Text = "Pwr Down";
            this.btnPwrDown.Location = new System.Drawing.Point(86, 22);
            this.btnPwrDown.Size = new System.Drawing.Size(80, 25);
            this.btnPwrDown.Click += new System.EventHandler(this.btnPwrDown_Click);

            this.btnReadStatus.Text = "Read Status";
            this.btnReadStatus.Location = new System.Drawing.Point(174, 22);
            this.btnReadStatus.Size = new System.Drawing.Size(88, 25);
            this.btnReadStatus.Click += new System.EventHandler(this.btnReadStatus_Click);

            // grpLog
            this.grpLog.Controls.Add(this.txtLog);
            this.grpLog.Controls.Add(this.btnClearLog);
            this.grpLog.Location = new System.Drawing.Point(385, 12);
            this.grpLog.Size = new System.Drawing.Size(390, 460);
            this.grpLog.Text = "Log";

            this.txtLog.Location = new System.Drawing.Point(8, 20);
            this.txtLog.Size = new System.Drawing.Size(373, 400);
            this.txtLog.ReadOnly = true;
            this.txtLog.BackColor = System.Drawing.Color.Black;
            this.txtLog.ForeColor = System.Drawing.Color.LimeGreen;
            this.txtLog.Font = new System.Drawing.Font("Consolas", 9f);

            this.btnClearLog.Text = "Clear";
            this.btnClearLog.Location = new System.Drawing.Point(310, 428);
            this.btnClearLog.Size = new System.Drawing.Size(70, 25);
            this.btnClearLog.Click += new System.EventHandler(this.btnClearLog_Click);

            // lblStatus
            this.lblStatus.Text = "Disconnected";
            this.lblStatus.Location = new System.Drawing.Point(12, 478);
            this.lblStatus.Size = new System.Drawing.Size(760, 20);
            this.lblStatus.ForeColor = System.Drawing.Color.Gray;

            // FormMain
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(790, 505);
            this.Controls.Add(this.grpConnection);
            this.Controls.Add(this.grpPlayback);
            this.Controls.Add(this.grpVolume);
            this.Controls.Add(this.grpRepeat);
            this.Controls.Add(this.grpMultiPlay);
            this.Controls.Add(this.grpSystem);
            this.Controls.Add(this.grpLog);
            this.Controls.Add(this.lblStatus);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedSingle;
            this.MaximizeBox = false;
            this.Text = "NSP UART Tester";
            this.Load += new System.EventHandler(this.FormMain_Load);

            ((System.ComponentModel.ISupportInitialize)(this.nudIndex)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.trkVolume)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.nudRepeat)).EndInit();
        }

        #endregion

        private System.Windows.Forms.GroupBox grpConnection;
        private System.Windows.Forms.ComboBox cmbPort;
        private System.Windows.Forms.Label lblPort;
        private System.Windows.Forms.ComboBox cmbBaud;
        private System.Windows.Forms.Label lblBaud;
        private System.Windows.Forms.Button btnConnect;
        private System.Windows.Forms.GroupBox grpPlayback;
        private System.Windows.Forms.Label lblIndex;
        private System.Windows.Forms.NumericUpDown nudIndex;
        private System.Windows.Forms.Button btnPlay;
        private System.Windows.Forms.Button btnStop;
        private System.Windows.Forms.Button btnPause;
        private System.Windows.Forms.Button btnResume;
        private System.Windows.Forms.Button btnPlaySleep;
        private System.Windows.Forms.GroupBox grpVolume;
        private System.Windows.Forms.TrackBar trkVolume;
        private System.Windows.Forms.Label lblVolumeVal;
        private System.Windows.Forms.Button btnSetVol;
        private System.Windows.Forms.GroupBox grpRepeat;
        private System.Windows.Forms.NumericUpDown nudRepeat;
        private System.Windows.Forms.Label lblRepeat;
        private System.Windows.Forms.Button btnRepeat;
        private System.Windows.Forms.Button btnStopRepeat;
        private System.Windows.Forms.GroupBox grpMultiPlay;
        private System.Windows.Forms.TextBox txtMultiPlay;
        private System.Windows.Forms.Label lblMultiPlay;
        private System.Windows.Forms.Button btnMultiPlay;
        private System.Windows.Forms.GroupBox grpSystem;
        private System.Windows.Forms.Button btnReset;
        private System.Windows.Forms.Button btnPwrDown;
        private System.Windows.Forms.Button btnReadStatus;
        private System.Windows.Forms.GroupBox grpLog;
        private System.Windows.Forms.RichTextBox txtLog;
        private System.Windows.Forms.Button btnClearLog;
        private System.Windows.Forms.Label lblStatus;
    }
}