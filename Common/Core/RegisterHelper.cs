using System.Diagnostics;
using Microsoft.Win32;

namespace Common.Core
{
    public class RegisterHelper
    {
        private const string RunKey = @"SOFTWARE\Microsoft\Windows\CurrentVersion\Run";

        public static bool SetStart(bool on)
        {
            var appName = Process.GetCurrentProcess().MainModule?.ModuleName;
            var appPath = Process.GetCurrentProcess().MainModule?.FileName;
            return SwitchAutoStart(on, appName, appPath);
        }

        /// <summary>
        ///     将应用程序设为启动或不启动
        /// </summary>
        /// <param name="on"></param>
        /// <param name="appName"></param>
        /// <param name="appPath"></param>
        /// <returns></returns>
        private static bool SwitchAutoStart(bool on, string appName, string appPath)
        {
            var isOk = true;
            if (!IsExsitKey(appName) && on)
                isOk = SelfRunning(true, appName, appPath);
            else if (IsExsitKey(appName) && !on) isOk = SelfRunning(false, appName, appPath);
            return isOk;
        }

        /// <summary>
        ///     写入或删除注册表键值对，即设为开机启动或不启动
        /// </summary>
        /// <param name="on">开机启动</param>
        /// <param name="exeName">应用程序名</param>
        /// <param name="appPath">应用程序路径带程序名</param>
        /// <returns></returns>
        private static bool SelfRunning(bool on, string exeName, string appPath)
        {
            try
            {
                var local = Registry.LocalMachine;
                var key = local.OpenSubKey(RunKey, true);

                if (key == null) local.CreateSubKey(RunKey);

                if (on)
                {
                    key?.SetValue(exeName, appPath);
                    key?.Close();
                }
                else
                {
                    var keyNames = key?.GetValueNames();

                    if (keyNames != null)
                        foreach (var keyName in keyNames)
                            if (keyName.ToUpper() == exeName.ToUpper())
                            {
                                key.DeleteSubKey(exeName);
                                key.Close();
                            }
                }
            }
            catch
            {
                return false;
            }

            return true;
        }

        /// <summary>
        ///     判断注册键值对是否存在，即是否处于开机状态
        /// </summary>
        /// <param name="keyName">键值名</param>
        /// <returns></returns>
        private static bool IsExsitKey(string keyName)
        {
            try
            {
                var local = Registry.LocalMachine;
                var runs = local.OpenSubKey(RunKey, true);

                if (runs == null)
                {
                    var soft = local.CreateSubKey("SOFTWARE");
                    var micro = soft?.CreateSubKey("Microsoft");
                    var window = micro?.CreateSubKey("Windows");
                    var cVersion = window?.CreateSubKey("CurrentVersion");
                    var run = cVersion?.CreateSubKey("Run");
                    runs = run;
                }

                var runsNames = runs?.GetValueNames();
                if (runsNames != null)
                    foreach (var runName in runsNames)
                        if (runName.ToUpper() == keyName.ToUpper())
                            return true;

                return false;
            }
            catch
            {
                return false;
            }
        }
    }
}