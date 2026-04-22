using System;
using System.Threading;
using Common.Core;
using HslCommunication.Profinet.Melsec;

namespace Common.Hardware.PLC
{
    public class MxPlc : IPlc
    {
        #region Fields

        private static MxPlc _mInstance;
        private MelsecMcNet _mPlcMc;
        private readonly Mutex _mAccessMutex;

        private bool _mIsConnected;
        private int _mDelayTime;
        private bool _mConnectThreadFlag;

        #endregion Fields

        #region Properties

        public event EventHandler<bool> ConnectedStateChanged;

        public bool IsConnected
        {
            get => _mIsConnected;
            set
            {
                if (_mIsConnected != value)
                {
                    _mIsConnected = value;
                    ConnectedStateChanged?.Invoke(this, _mIsConnected);
                }
            }
        }

        public string IPAddress { get; set; }

        public int Port { get; set; }

        /// <summary>
        ///     是否开启心跳
        /// </summary>
        public bool EnableHeartBeat { get; set; }

        public int DelayTime
        {
            set => _mDelayTime = value;
        }

        public string HeartBeatAddress { set; get; } = string.Empty;

        #endregion Properties

        #region Implements

        private MxPlc()
        {
            _mPlcMc = null;
            IsConnected = false;
            _mDelayTime = 15;
            _mAccessMutex = new Mutex();
        }

        /// <summary>
        ///     开启断线重连
        /// </summary>
        public void StartHeartBeat()
        {
            //开启PLC线重连
            var mConnectThread = new Thread(ConnectThread)
            {
                IsBackground = true
            };
            mConnectThread.Start();
            _mConnectThreadFlag = true;
        }

        ~MxPlc()
        {
            _mConnectThreadFlag = false;
        }

        public static MxPlc GetInstance()
        {
            return _mInstance ?? (_mInstance = new MxPlc());
        }

        public bool OpenPLC()
        {
            if (IsConnected)
                return true;
            _mPlcMc = new MelsecMcNet(IPAddress, Port);
            var opres = _mPlcMc.ConnectServer();
            if (opres.IsSuccess)
            {
                IsConnected = true;
                return true;
            }

            IsConnected = false;
            return false;
        }

        public void ClosePLC()
        {
            try
            {
                _mPlcMc.ConnectClose();
            }
            catch
            {
                LogHelper.Debug("PLC关闭失败!");
            }
        }

        public bool WriteBool(string deviceName, bool value)
        {
            var errFlag = true;

            if (!_mIsConnected)
                return false;

            try
            {
                _mAccessMutex.WaitOne();
                var res = _mPlcMc.Write(deviceName, value);
                if (res.IsSuccess)
                    errFlag = false;

                Thread.Sleep(_mDelayTime);
                _mAccessMutex.ReleaseMutex();

                if (!errFlag)
                    return true;
                return false;
            }
            catch (Exception ex)
            {
                _mAccessMutex.ReleaseMutex();
                LogHelper.Debug("Write PLC data exception " + ex.Message);
                return false;
            }
        }

        public bool ReadBool(string deviceName, out bool value)
        {
            value = false;
            var errFlag = true;

            if (!_mIsConnected)
                return false;

            try
            {
                _mAccessMutex.WaitOne();
                var res = _mPlcMc.ReadBool(deviceName);
                if (res.IsSuccess)
                {
                    value = res.Content;
                    errFlag = false;
                }

                Thread.Sleep(_mDelayTime);
                _mAccessMutex.ReleaseMutex();

                if (!errFlag)
                    return true;
                return false;
            }
            catch (Exception ex)
            {
                _mAccessMutex.ReleaseMutex();
                LogHelper.Debug("Write PLC data exception " + ex.Message);
                return false;
            }
        }

        public bool WriteBoolArray(string[] deviceName, int size, bool[] value)
        {
            var errFlag = true;

            if (!_mIsConnected)
                return false;

            try
            {
                _mAccessMutex.WaitOne();
                var res = _mPlcMc.Write(deviceName[0], value);
                if (res.IsSuccess)
                    errFlag = false;

                Thread.Sleep(_mDelayTime);
                _mAccessMutex.ReleaseMutex();

                if (!errFlag)
                    return true;
                return false;
            }
            catch (Exception ex)
            {
                _mAccessMutex.ReleaseMutex();
                LogHelper.Debug("Write PLC data exception " + ex.Message);
                return false;
            }
        }

        public bool ReadBoolArray(string[] deviceName, int size, out bool[] value)
        {
            var errFlag = true;
            value = null;

            if (!_mIsConnected)
                return false;

            try
            {
                _mAccessMutex.WaitOne();
                value = new bool[size];
                var res = _mPlcMc.ReadBool(deviceName[0], (ushort)size);
                if (res.IsSuccess)
                {
                    value = res.Content;
                    errFlag = false;
                }

                Thread.Sleep(_mDelayTime);
                _mAccessMutex.ReleaseMutex();

                if (!errFlag)
                    return true;
                return false;
            }
            catch (Exception ex)
            {
                _mAccessMutex.ReleaseMutex();
                LogHelper.Debug("Write PLC data exception " + ex.Message);
                return false;
            }
        }

        public bool WriteShort(string deviceName, short value)
        {
            var errFlag = true;

            if (!_mIsConnected)
                return false;

            try
            {
                _mAccessMutex.WaitOne();
                var res = _mPlcMc.Write(deviceName, value);
                if (res.IsSuccess)
                    errFlag = false;

                Thread.Sleep(_mDelayTime);
                _mAccessMutex.ReleaseMutex();

                if (!errFlag)
                    return true;
                return false;
            }
            catch (Exception ex)
            {
                _mAccessMutex.ReleaseMutex();
                LogHelper.Debug("Write PLC data exception " + ex.Message);
                return false;
            }
        }

        public bool ReadShort(string deviceName, out short value)
        {
            var errFlag = true;
            value = 0;
            if (!_mIsConnected)
                return false;

            try
            {
                _mAccessMutex.WaitOne();
                var read = _mPlcMc.ReadInt16(deviceName);
                if (read.IsSuccess)
                {
                    value = read.Content;
                    errFlag = false;
                }

                Thread.Sleep(_mDelayTime);
                _mAccessMutex.ReleaseMutex();

                if (!errFlag)
                    return true;
                return false;
            }
            catch (Exception ex)
            {
                _mAccessMutex.ReleaseMutex();
                LogHelper.Debug("Write PLC data exception " + ex.Message);
                return false;
            }
        }

        public bool WriteShrotArray(string[] deviceName, int size, short[] value)
        {
            var errFlag = true;

            if (!_mIsConnected)
                return false;

            try
            {
                _mAccessMutex.WaitOne();
                var res = _mPlcMc.Write(deviceName[0], value);
                if (res.IsSuccess)
                    errFlag = false;

                Thread.Sleep(_mDelayTime);
                _mAccessMutex.ReleaseMutex();

                if (!errFlag)
                    return true;
                return false;
            }
            catch (Exception ex)
            {
                _mAccessMutex.ReleaseMutex();
                LogHelper.Debug("Write PLC data exception " + ex.Message);
                return false;
            }
        }

        public bool ReadShortArray(string[] deviceName, int size, out short[] value)
        {
            var errFlag = true;
            value = null;

            if (!_mIsConnected)
                return false;

            try
            {
                _mAccessMutex.WaitOne();
                value = new short[size];
                var read = _mPlcMc.ReadInt16(deviceName[0], (ushort)size);
                if (read.IsSuccess)
                {
                    value = read.Content;
                    errFlag = false;
                }

                Thread.Sleep(_mDelayTime);
                _mAccessMutex.ReleaseMutex();

                if (!errFlag)
                    return true;
                return false;
            }
            catch (Exception ex)
            {
                _mAccessMutex.ReleaseMutex();
                LogHelper.Debug("Write PLC data exception " + ex.Message);
                return false;
            }
        }

        public bool WriteInt(string deviceName, int value)
        {
            var errFlag = true;

            if (!_mIsConnected)
                return false;

            try
            {
                _mAccessMutex.WaitOne();
                var res = _mPlcMc.Write(deviceName, value);
                if (res.IsSuccess)
                    errFlag = false;

                Thread.Sleep(_mDelayTime);
                _mAccessMutex.ReleaseMutex();

                if (!errFlag)
                    return true;
                return false;
            }
            catch (Exception ex)
            {
                _mAccessMutex.ReleaseMutex();
                LogHelper.Debug("Write PLC data exception " + ex.Message);
                return false;
            }
        }

        public bool ReadInt(string deviceName, out int value)
        {
            var errFlag = true;

            value = 0;

            if (!_mIsConnected)
                return false;

            try
            {
                _mAccessMutex.WaitOne();
                var read = _mPlcMc.ReadInt32(deviceName);
                if (read.IsSuccess)
                {
                    value = read.Content;
                    errFlag = false;
                }

                Thread.Sleep(_mDelayTime);
                _mAccessMutex.ReleaseMutex();

                if (!errFlag)
                    return true;
                return false;
            }
            catch (Exception ex)
            {
                _mAccessMutex.ReleaseMutex();
                LogHelper.Debug("Write PLC data exception " + ex.Message);
                return false;
            }
        }

        public bool WriteIntArray(string[] deviceName, int size, int[] value)
        {
            var errFlag = true;

            if (!_mIsConnected)
                return false;

            try
            {
                _mAccessMutex.WaitOne();
                var res = _mPlcMc.Write(deviceName[0], value);
                if (res.IsSuccess)
                    errFlag = false;

                Thread.Sleep(_mDelayTime);
                _mAccessMutex.ReleaseMutex();

                if (!errFlag)
                    return true;
                return false;
            }
            catch (Exception ex)
            {
                _mAccessMutex.ReleaseMutex();
                LogHelper.Debug("Write PLC data exception " + ex.Message);
                return false;
            }
        }

        public bool ReadIntArray(string[] deviceName, int size, out int[] value)
        {
            var errFlag = true;
            value = null;
            if (!_mIsConnected)
                return false;

            try
            {
                _mAccessMutex.WaitOne();
                value = new int[size];
                var read = _mPlcMc.ReadInt32(deviceName[0], (ushort)size);

                if (read.IsSuccess)
                {
                    value = read.Content;
                    errFlag = false;
                }

                Thread.Sleep(_mDelayTime);
                _mAccessMutex.ReleaseMutex();

                if (!errFlag)
                    return true;
                return false;
            }
            catch (Exception ex)
            {
                _mAccessMutex.ReleaseMutex();
                LogHelper.Debug("Write PLC data exception " + ex.Message);
                return false;
            }
        }

        public bool WriteDouble(string deviceName, double value, int pointNum = 3)
        {
            var temp = 0;
            switch (pointNum)
            {
                case 0:
                    temp = (int)value;
                    break;

                case 1:
                    temp = (int)(value * 10);
                    break;

                case 2:
                    temp = (int)(value * 100);
                    break;

                case 3:
                    temp = (int)(value * 1000);
                    break;
            }

            return WriteInt(deviceName, temp);
        }

        public bool ReadDouble(string deviceName, out double value, int pointNum = 3)
        {
            var res = ReadInt(deviceName, out var val);
            double temp = 0;

            switch (pointNum)
            {
                case 0:
                    temp = val;
                    break;

                case 1:
                    temp = val / 10.0;
                    break;

                case 2:
                    temp = val / 100.0;
                    break;

                case 3:
                    temp = val / 1000.0;
                    break;

                case 4:
                    temp = val / 10000.0;
                    break;
            }

            value = temp;
            return res;
        }

        public bool WriteString(string address, string result)
        {
            var errFlag = true;

            if (!_mIsConnected)
                return false;

            try
            {
                _mAccessMutex.WaitOne();
                var res = _mPlcMc.Write(address, result);

                if (res.IsSuccess)
                    errFlag = false;
                Thread.Sleep(_mDelayTime);
                _mAccessMutex.ReleaseMutex();

                if (!errFlag)
                    return true;
                return false;
            }
            catch (Exception ex)
            {
                _mAccessMutex.ReleaseMutex();
                LogHelper.Debug("Write PLC data exception " + ex.Message);
                return false;
            }
        }

        /// <summary>
        ///     断线重连线程
        /// </summary>
        private void ConnectThread()
        {
            //如果没有设置心跳 直接返回
            if (string.IsNullOrEmpty(HeartBeatAddress) && EnableHeartBeat)
                return;
            while (_mConnectThreadFlag)
            {
                //循环次数
                var loopCount = 0;
                var index = 0;
                //连接PLC
                OpenPLC();
                //已经连接上
                while (IsConnected && _mConnectThreadFlag)
                {
                    Thread.Sleep(100);
                    if (loopCount < 5)
                    {
                        if (index != 1)
                        {
                            IsConnected = WriteShort(HeartBeatAddress, 0);
                            index = 1;
                        }
                    }
                    else
                    {
                        if (index != 0)
                        {
                            IsConnected = WriteShort(HeartBeatAddress, 0);
                            index = 0;
                        }
                    }

                    loopCount++;
                    loopCount = loopCount % 20;
                }

                Thread.Sleep(1000);
            }
        }

        #endregion Implements
    }
}