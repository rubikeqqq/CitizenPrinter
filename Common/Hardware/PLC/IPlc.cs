namespace Common.Hardware.PLC
{
    /// <summary>
    ///     PLC接口
    /// </summary>
    public interface IPlc
    {
        bool IsConnected { get; }

        bool OpenPLC();

        void ClosePLC();
    }
}