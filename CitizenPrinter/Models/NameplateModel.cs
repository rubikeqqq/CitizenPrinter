namespace CitizenPrinter.Models
{
    public class NameplateModel
    {
        /// <summary>
        /// 批次号
        /// </summary>
        public string? PCH { get; set; }

        /// <summary>
        /// 供应商代码
        /// </summary>
        public string? GYS { get; set; }

        /// <summary>
        /// 零件号
        /// </summary>
        public string? LJH { get; set; }

        /// <summary>
        /// 生产批次号
        /// </summary>
        public string? SCPCH { get; set; }
    }
}
