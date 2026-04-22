namespace CitizenPrinter.Models
{
    /// <summary>
    /// 设置条码序列号和铭牌批次号
    /// </summary>
    public class SettingCodeAndLabelModel
    {
        /// <summary>
        /// 条码序列号
        /// </summary>
        public int XLH { get; set; } = 1;

        /// <summary>
        /// 铭牌批次号
        /// </summary>
        public int PCH { get; set; } = 1;
    }
}
