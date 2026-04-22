using Common.Core;
using System.IO;

namespace CitizenPrinter
{
    public class GysConfig
    {
        public List<string>? GysList {  get; set; }

        public string SelectedGys { get; set; } = string.Empty;

        public void SaveConfig()
        {
            string file = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "Config\\gysconfig.xml");
            SerializerHelper.SerializeToXml(this, file);
        }

        public GysConfig LoadConfig()
        {
            string file = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "Config\\gysconfig.xml");
            if (File.Exists(file))
            {
                GysConfig config = SerializerHelper.DeSerializeFromXml<GysConfig>(file);
                return config ;
            }
            else
            {
                return new GysConfig();
            }
        }
    }

    public class SysConfig
    {
        public string? CodePrinterUsb { get; set; } = "usb1";

        public string? NameplatePrinterUsb { get; set; } = "usb2";

        public string? ScanIp { get; set; }

        public string? ScanPort { get; set; }

        public void SaveConfig()
        {
            string file = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "Config\\sysconfig.xml");
            SerializerHelper.SerializeToXml(this, file);
        }

        public SysConfig LoadConfig()
        {
            string file = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "Config\\sysconfig.xml");
            if (File.Exists(file))
            {
                SysConfig config = SerializerHelper.DeSerializeFromXml<SysConfig>(file);
                return config;
            }
            else
            {
                return new SysConfig();
            }
        }
    }
}
