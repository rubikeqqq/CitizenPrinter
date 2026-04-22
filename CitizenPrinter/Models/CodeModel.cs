namespace CitizenPrinter.Models
{
    /// <summary>
    /// 条码
    /// </summary>
    public class CodeModel
    {
        /// <summary>
        /// 序列号
        /// </summary>
        public string? XLH { get; set; }
        /// <summary>
        /// 供应商代码
        /// </summary>
        public string? GYS {  get; set; }

        /// <summary>
        /// 零件号
        /// </summary>
        public string? LJH { get; set; }

        /// <summary>
        /// 生产序列号
        /// </summary>
        public string? SCXLH { get; set; }
    }
}
