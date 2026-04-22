namespace CitizenPrinter.Models
{
    public class SqlCodeModel
    {
        public DateTime? Time { get; set; }

        public string? SN { get; set; }

        /// <summary>
        /// 供应商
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

        /// <summary>
        /// 生产序列号
        /// </summary>
        public string? SCXLH { get; set; }
    }
}
