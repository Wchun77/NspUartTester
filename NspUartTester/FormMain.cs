using System;
using System.Drawing;
using System.IO.Ports;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace NspUartTester
{
    public partial class FormMain : Form
    {
        private SerialPort _serial;
        private NspDriver _nsp;
        private bool _connected = false;

        public FormMain()
        {
            InitializeComponent();
        }

        private void FormMain_Load(object sender, EventArgs e)
        {
            cmbPort.Items.AddRange(SerialPort.GetPortNames());
            if (cmbPort.Items.Count > 0)
                cmbPort.SelectedIndex = 0;

            int[] bauds = { 9600, 19200, 38400, 57600, 115200 };
            foreach (int b in bauds)
                cmbBaud.Items.Add(b);
            cmbBaud.SelectedItem = 115200;
        }

        private void btnConnect_Click(object sender, EventArgs e)
        {
            if (_connected)
                Disconnect();
            else
                Connect();
        }

        private void Connect()
        {
            if (cmbPort.SelectedItem == null || cmbBaud.SelectedItem == null)
            {
                Log("Select port and baud rate first.", Color.Yellow);
                return;
            }

            try
            {
                _serial = new SerialPort(
                    cmbPort.SelectedItem.ToString(),
                    (int)cmbBaud.SelectedItem,
                    Parity.None,
                    8,
                    StopBits.One);
                _serial.ReadTimeout = 200;
                _serial.WriteTimeout = 200;
                _serial.Open();

                _nsp = new NspDriver(_serial);
                _connected = true;

                btnConnect.Text = "Disconnect";
                lblStatus.Text = $"Connected: {cmbPort.SelectedItem} @ {cmbBaud.SelectedItem} bps";
                lblStatus.ForeColor = Color.Green;
                Log($"Connected to {cmbPort.SelectedItem}.", Color.LimeGreen);
            }
            catch (Exception ex)
            {
                Log($"Connect failed: {ex.Message}", Color.Red);
            }
        }

        private void Disconnect()
        {
            try { _serial?.Close(); _serial?.Dispose(); } catch { }
            _serial = null;
            _nsp = null;
            _connected = false;

            btnConnect.Text = "Connect";
            lblStatus.Text = "Disconnected";
            lblStatus.ForeColor = Color.Gray;
            Log("Disconnected.", Color.Gray);
        }

        // Log helper - safe to call from background thread
        private void Log(string msg, Color color)
        {
            if (txtLog.InvokeRequired)
            {
                txtLog.Invoke(new Action(() => Log(msg, color)));
                return;
            }
            string line = $"[{DateTime.Now:HH:mm:ss.fff}] {msg}\n";
            txtLog.SelectionStart = txtLog.TextLength;
            txtLog.SelectionLength = 0;
            txtLog.SelectionColor = color;
            txtLog.AppendText(line);
            txtLog.ScrollToCaret();
        }

        private string InterpretRtn(byte rtn)
        {
            switch (rtn)
            {
                case NspDriver.RTN_RIGHT: return "OK (0xA5)";
                case NspDriver.RTN_ERROR: return "ERROR (0xFA)";
                case NspDriver.RTN_UNSUPPORTED: return "UNSUPPORTED (0x5F)";
                default: return $"UNKNOWN (0x{rtn:X2})";
            }
        }

        private Color RtnColor(byte rtn)
        {
            return rtn == NspDriver.RTN_RIGHT ? Color.LimeGreen : Color.Red;
        }

        private void SetButtonsEnabled(bool enabled)
        {
            btnPlay.Enabled = enabled;
            btnStop.Enabled = enabled;
            btnPause.Enabled = enabled;
            btnResume.Enabled = enabled;
            btnPlaySleep.Enabled = enabled;
            btnSetVol.Enabled = enabled;
            btnRepeat.Enabled = enabled;
            btnStopRepeat.Enabled = enabled;
            btnMultiPlay.Enabled = enabled;
            btnReset.Enabled = enabled;
            btnPwrDown.Enabled = enabled;
            btnReadStatus.Enabled = enabled;
        }

        // Play - wait ready first, NSP rejects play while busy
        private async void btnPlay_Click(object sender, EventArgs e)
        {
            if (!_connected) { Log("Not connected.", Color.Yellow); return; }
            ushort idx = (ushort)nudIndex.Value;
            SetButtonsEnabled(false);
            byte rtn = await Task.Run(() => { _nsp.WaitReady(); return _nsp.Play(idx); });
            Log($"PLAY({idx}) -> {InterpretRtn(rtn)}", RtnColor(rtn));
            SetButtonsEnabled(true);
        }

        // Stop - no WaitReady, must be sent during playback
        private async void btnStop_Click(object sender, EventArgs e)
        {
            if (!_connected) { Log("Not connected.", Color.Yellow); return; }
            SetButtonsEnabled(false);
            byte rtn = await Task.Run(() => _nsp.Stop());
            Log($"STOP -> {InterpretRtn(rtn)}", RtnColor(rtn));
            SetButtonsEnabled(true);
        }

        // Pause - no WaitReady, must be sent during playback
        private async void btnPause_Click(object sender, EventArgs e)
        {
            if (!_connected) { Log("Not connected.", Color.Yellow); return; }
            SetButtonsEnabled(false);
            byte rtn = await Task.Run(() => _nsp.Pause());
            Log($"PAUSE -> {InterpretRtn(rtn)}", RtnColor(rtn));
            SetButtonsEnabled(true);
        }

        // Resume - no WaitReady, must be sent while paused
        private async void btnResume_Click(object sender, EventArgs e)
        {
            if (!_connected) { Log("Not connected.", Color.Yellow); return; }
            SetButtonsEnabled(false);
            byte rtn = await Task.Run(() => _nsp.Resume());
            Log($"RESUME -> {InterpretRtn(rtn)}", RtnColor(rtn));
            SetButtonsEnabled(true);
        }

        // PlaySleep - wait ready first
        private async void btnPlaySleep_Click(object sender, EventArgs e)
        {
            if (!_connected) { Log("Not connected.", Color.Yellow); return; }
            ushort idx = (ushort)nudIndex.Value;
            SetButtonsEnabled(false);
            byte rtn = await Task.Run(() => { _nsp.WaitReady(); return _nsp.PlaySleep(idx); });
            Log($"PLAY_SLEEP({idx}) -> {InterpretRtn(rtn)}", RtnColor(rtn));
            SetButtonsEnabled(true);
        }

        private void trkVolume_Scroll(object sender, EventArgs e)
        {
            lblVolumeVal.Text = $"0x{trkVolume.Value:X2}";
        }

        // SetVol - wait ready first
        private async void btnSetVol_Click(object sender, EventArgs e)
        {
            if (!_connected) { Log("Not connected.", Color.Yellow); return; }
            byte vol = (byte)trkVolume.Value;
            SetButtonsEnabled(false);
            byte rtn = await Task.Run(() => { _nsp.WaitReady(); return _nsp.SetVolume(vol); });
            Log($"SET_VOL(0x{vol:X2}) -> {InterpretRtn(rtn)}", RtnColor(rtn));
            SetButtonsEnabled(true);
        }

        // Repeat - wait ready first
        private async void btnRepeat_Click(object sender, EventArgs e)
        {
            if (!_connected) { Log("Not connected.", Color.Yellow); return; }
            byte count = (byte)nudRepeat.Value;
            SetButtonsEnabled(false);
            byte rtn = await Task.Run(() => { _nsp.WaitReady(); return _nsp.Repeat(count); });
            Log($"REPEAT({count}) -> {InterpretRtn(rtn)}", RtnColor(rtn));
            SetButtonsEnabled(true);
        }

        // StopRepeat - no WaitReady, sent during playback
        private async void btnStopRepeat_Click(object sender, EventArgs e)
        {
            if (!_connected) { Log("Not connected.", Color.Yellow); return; }
            SetButtonsEnabled(false);
            byte rtn = await Task.Run(() => _nsp.StopRepeat());
            Log($"STOP_REPEAT -> {InterpretRtn(rtn)}", RtnColor(rtn));
            SetButtonsEnabled(true);
        }

        // MultiPlay - wait ready first
        private async void btnMultiPlay_Click(object sender, EventArgs e)
        {
            if (!_connected) { Log("Not connected.", Color.Yellow); return; }

            string[] parts = txtMultiPlay.Text.Split(',');
            byte[] indices = new byte[parts.Length];
            for (int i = 0; i < parts.Length; i++)
            {
                if (!byte.TryParse(parts[i].Trim(), out indices[i]))
                {
                    Log($"Invalid index at position {i}: '{parts[i].Trim()}'", Color.Yellow);
                    return;
                }
            }

            SetButtonsEnabled(false);
            byte rtn = await Task.Run(() => { _nsp.WaitReady(); return _nsp.MultiPlay(indices); });
            Log($"MULTI_PLAY({txtMultiPlay.Text.Trim()}) -> {InterpretRtn(rtn)}", RtnColor(rtn));
            SetButtonsEnabled(true);
        }

        // Reset - no WaitReady
        private async void btnReset_Click(object sender, EventArgs e)
        {
            if (!_connected) { Log("Not connected.", Color.Yellow); return; }
            SetButtonsEnabled(false);
            byte rtn = await Task.Run(() => _nsp.Reset());
            Log($"RESET -> {InterpretRtn(rtn)}", RtnColor(rtn));
            SetButtonsEnabled(true);
        }

        // PwrDown - no WaitReady
        private async void btnPwrDown_Click(object sender, EventArgs e)
        {
            if (!_connected) { Log("Not connected.", Color.Yellow); return; }
            SetButtonsEnabled(false);
            byte rtn = await Task.Run(() => _nsp.PowerDown());
            Log($"PWR_DOWN -> {InterpretRtn(rtn)}", RtnColor(rtn));
            SetButtonsEnabled(true);
        }

        // ReadStatus - no WaitReady, just query current state
        private async void btnReadStatus_Click(object sender, EventArgs e)
        {
            if (!_connected) { Log("Not connected.", Color.Yellow); return; }
            SetButtonsEnabled(false);

            byte capturedStatus = 0;
            byte rtn = await Task.Run(() => _nsp.ReadStatus(out capturedStatus));

            if (rtn == NspDriver.RTN_RIGHT)
            {
                bool playing = (capturedStatus & 0x80) != 0;
                bool cmdValid = (capturedStatus & 0x40) != 0;
                Log($"READ_STATUS -> 0x{capturedStatus:X2} | Playing={playing} | CmdValid={cmdValid}", Color.Cyan);
            }
            else
            {
                Log($"READ_STATUS -> {InterpretRtn(rtn)}", Color.Red);
            }

            SetButtonsEnabled(true);
        }

        private void btnClearLog_Click(object sender, EventArgs e)
        {
            txtLog.Clear();
        }
    }
}