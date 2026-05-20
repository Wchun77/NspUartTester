using System;
using System.Diagnostics;
using System.IO.Ports;

namespace NspUartTester
{
    public class NspDriver
    {
        private SerialPort _port;

        // Command IDs
        private const byte CMD_PLAY = 0x7F;
        private const byte CMD_STOP = 0x80;
        private const byte CMD_RESET = 0x81;
        private const byte CMD_PWR_DOWN = 0x82;
        private const byte CMD_REPEAT = 0x7C;
        private const byte CMD_STOP_REPEAT = 0x7B;
        private const byte CMD_MULTI_PLAY = 0x7D;
        private const byte CMD_SET_VOL = 0xF0;
        private const byte CMD_GET_VOL = 0xF1;
        private const byte CMD_READ_STATUS = 0x11;
        private const byte CMD_READ_ID = 0x10;
        private const byte CMD_GET_FW_VER = 0x17;
        private const byte CMD_PLAY_SLEEP = 0x7E;
        private const byte CMD_PLAY_REPEAT = 0x74;
        private const byte CMD_PAUSE = 0x78;
        private const byte CMD_RESUME = 0x79;
        private const byte CMD_AUTO_SLEEP_EN = 0x83;
        private const byte CMD_AUTO_SLEEP_DIS = 0x84;

        // Response bytes
        public const byte RTN_RIGHT = 0xA5;
        public const byte RTN_ERROR = 0xFA;
        public const byte RTN_UNSUPPORTED = 0x5F;

        // Status bit masks
        private const byte BIT7_SP_BUSY = 0x80;
        private const byte BIT6_CMD_VALID = 0x40;

        public NspDriver(SerialPort port)
        {
            _port = port;
        }

        // Compute checksum: sum of all bytes & 0xFF, then XOR 0xFF
        private byte CalcChecksum(byte[] data, int count)
        {
            byte sum = 0;
            for (int i = 0; i < count; i++)
                sum = (byte)((sum + data[i]) & 0xFF);
            return (byte)(sum ^ 0xFF);
        }

        // Flush any leftover bytes in RX buffer before sending a new command
        private void FlushRx()
        {
            System.Threading.Thread.Sleep(10);
            if (_port.BytesToRead > 0)
                _port.DiscardInBuffer();
        }

        // Send bytes and read back 1 byte response
        // Waits up to 200ms for NSP to reply before giving up
        private byte SendCmd(byte[] payload)
        {
            if (_port == null || !_port.IsOpen)
                return RTN_ERROR;

            FlushRx();
            _port.Write(payload, 0, payload.Length);

            var sw = Stopwatch.StartNew();
            while (_port.BytesToRead < 1 && sw.ElapsedMilliseconds < 200)
                System.Threading.Thread.Sleep(5);

            if (_port.BytesToRead > 0)
                return (byte)_port.ReadByte();

            return RTN_ERROR;
        }

        // Read status register
        // Returns RTN_RIGHT if communication OK, status byte written to out param
        // Status: BIT7=playing, BIT6=cmd valid
        public byte ReadStatus(out byte status)
        {
            status = 0;

            if (_port == null || !_port.IsOpen)
                return RTN_ERROR;

            FlushRx();

            byte cs = CalcChecksum(new byte[] { CMD_READ_STATUS }, 1);
            _port.Write(new byte[] { CMD_READ_STATUS, cs }, 0, 2);

            // READ_STATUS returns 2 bytes: [status_value, checksum]
            // Wait up to 200ms for both bytes to arrive
            var sw = Stopwatch.StartNew();
            while (_port.BytesToRead < 2 && sw.ElapsedMilliseconds < 200)
                System.Threading.Thread.Sleep(5);

            if (_port.BytesToRead >= 2)
            {
                status = (byte)_port.ReadByte();
                _port.ReadByte(); // checksum byte, discard
                return RTN_RIGHT;
            }

            return RTN_ERROR;
        }

        // Wait until NSP is not busy and cmd is valid
        // Returns true if ready within timeout
        public bool WaitReady(int timeoutMs = 1000)
        {
            var sw = Stopwatch.StartNew();
            while (sw.ElapsedMilliseconds < timeoutMs)
            {
                byte status;
                byte rtn = ReadStatus(out status);
                if (rtn == RTN_RIGHT)
                {
                    bool busy = (status & BIT7_SP_BUSY) != 0;
                    bool cmdValid = (status & BIT6_CMD_VALID) != 0;
                    if (!busy && cmdValid)
                        return true;
                }
                System.Threading.Thread.Sleep(10);
            }
            return false;
        }

        // Wait until playback finishes (SP_BUSY goes low)
        public bool WaitPlayEnd(int timeoutMs = 30000)
        {
            var sw = Stopwatch.StartNew();
            while (sw.ElapsedMilliseconds < timeoutMs)
            {
                byte status;
                byte rtn = ReadStatus(out status);
                if (rtn == RTN_RIGHT)
                {
                    bool busy = (status & BIT7_SP_BUSY) != 0;
                    if (!busy)
                        return true;
                }
                System.Threading.Thread.Sleep(20);
            }
            return false;
        }

        // Play index (1~65535)
        public byte Play(ushort index)
        {
            byte hi = (byte)(index >> 8);
            byte lo = (byte)(index & 0xFF);
            byte cs = CalcChecksum(new byte[] { CMD_PLAY, hi, lo }, 3);
            return SendCmd(new byte[] { CMD_PLAY, hi, lo, cs });
        }

        // Stop
        public byte Stop()
        {
            byte cs = CalcChecksum(new byte[] { CMD_STOP }, 1);
            return SendCmd(new byte[] { CMD_STOP, cs });
        }

        // Reset
        public byte Reset()
        {
            byte cs = CalcChecksum(new byte[] { CMD_RESET }, 1);
            return SendCmd(new byte[] { CMD_RESET, cs });
        }

        // Power down
        public byte PowerDown()
        {
            byte cs = CalcChecksum(new byte[] { CMD_PWR_DOWN }, 1);
            return SendCmd(new byte[] { CMD_PWR_DOWN, cs });
        }

        // Set volume (0x00~0x80)
        public byte SetVolume(byte vol)
        {
            byte cs = CalcChecksum(new byte[] { CMD_SET_VOL, vol }, 2);
            return SendCmd(new byte[] { CMD_SET_VOL, vol, cs });
        }

        // Repeat current playlist n times (0 = loop forever)
        public byte Repeat(byte count)
        {
            byte cs = CalcChecksum(new byte[] { CMD_REPEAT, count }, 2);
            return SendCmd(new byte[] { CMD_REPEAT, count, cs });
        }

        // Stop repeat after current play finishes
        public byte StopRepeat()
        {
            byte cs = CalcChecksum(new byte[] { CMD_STOP_REPEAT }, 1);
            return SendCmd(new byte[] { CMD_STOP_REPEAT, cs });
        }

        // Play then enter sleep mode after playback completes
        public byte PlaySleep(ushort index)
        {
            byte hi = (byte)(index >> 8);
            byte lo = (byte)(index & 0xFF);
            byte cs = CalcChecksum(new byte[] { CMD_PLAY_SLEEP, hi, lo }, 3);
            return SendCmd(new byte[] { CMD_PLAY_SLEEP, hi, lo, cs });
        }

        // Play with repeat count
        public byte PlayWithRepeat(ushort index, byte repeatCount)
        {
            byte hi = (byte)(index >> 8);
            byte lo = (byte)(index & 0xFF);
            byte cs = CalcChecksum(new byte[] { CMD_PLAY_REPEAT, hi, lo, repeatCount }, 4);
            return SendCmd(new byte[] { CMD_PLAY_REPEAT, hi, lo, repeatCount, cs });
        }

        // Pause
        public byte Pause()
        {
            byte cs = CalcChecksum(new byte[] { CMD_PAUSE }, 1);
            return SendCmd(new byte[] { CMD_PAUSE, cs });
        }

        // Resume
        public byte Resume()
        {
            byte cs = CalcChecksum(new byte[] { CMD_RESUME }, 1);
            return SendCmd(new byte[] { CMD_RESUME, cs });
        }

        // Multi play: indices array (1-byte index, max 32, range 1~255)
        public byte MultiPlay(byte[] indices)
        {
            if (indices == null || indices.Length == 0 || indices.Length > 32)
                return RTN_ERROR;

            byte count = (byte)indices.Length;
            byte[] payload = new byte[2 + count + 1];
            payload[0] = CMD_MULTI_PLAY;
            payload[1] = count;
            for (int i = 0; i < count; i++)
                payload[2 + i] = indices[i];
            payload[2 + count] = CalcChecksum(payload, 2 + count);

            return SendCmd(payload);
        }

        // Auto sleep enable
        public byte AutoSleepEnable()
        {
            byte cs = CalcChecksum(new byte[] { CMD_AUTO_SLEEP_EN }, 1);
            return SendCmd(new byte[] { CMD_AUTO_SLEEP_EN, cs });
        }

        // Auto sleep disable
        public byte AutoSleepDisable()
        {
            byte cs = CalcChecksum(new byte[] { CMD_AUTO_SLEEP_DIS }, 1);
            return SendCmd(new byte[] { CMD_AUTO_SLEEP_DIS, cs });
        }
    }
}