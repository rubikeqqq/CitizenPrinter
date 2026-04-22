using System;
using System.Diagnostics;
using System.Linq;
using System.Windows.Forms;

namespace Common.Core
{
    public class Basic
    {
        public static string AppDir = AppDomain.CurrentDomain.BaseDirectory;

        public static bool CheckCanStart()
        {
            var process = Process
                .GetProcesses()
                .AsParallel()
                .FirstOrDefault(
                    p =>
                        p.ProcessName == Process.GetCurrentProcess().ProcessName
                        && p.Id != Process.GetCurrentProcess().Id
                );
            return process == null;
        }

        public static TEnum[] GetEnumValues<TEnum>()
            where TEnum : struct
        {
            return (TEnum[])Enum.GetValues(typeof(TEnum));
        }

        public static TEnum GetEnumFromString<TEnum>(string value)
            where TEnum : struct
        {
            return (TEnum)Enum.Parse(typeof(TEnum), value);
        }

        public static void InfoMessage(string content)
        {
            LogHelper.Info(content);
            MessageBox.Show(content, "系统提示", MessageBoxButtons.OK, MessageBoxIcon.Asterisk);
        }
    }
}