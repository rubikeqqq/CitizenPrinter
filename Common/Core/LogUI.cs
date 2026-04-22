using System;
using System.Collections.Generic;
using System.Drawing;

namespace Common.Core
{
    /// <summary>
    ///     UI界面Log
    /// </summary>
    public class LogUI
    {
        private static readonly Queue<LogInfo> Msgs = new Queue<LogInfo>();
        private static readonly Queue<string> ToolMsg = new Queue<string>();

        private static readonly object Lock = new object();

        ~LogUI()
        {
        }

        /// <summary>
        ///     添加项目的log
        /// </summary>
        /// <param name="message"></param>
        /// <param name="color"></param>
        public static void AddLog(string message, Color color)
        {
            lock (Lock)
            {
                var info = new LogInfo(DateTime.Now, message, color);
                Msgs.Enqueue(info);
            }
        }

        public static void AddLog(string message)
        {
            AddLog(message, Color.Black);
        }

        /// <summary>
        ///     显示整个项目的log
        /// </summary>
        /// <returns></returns>
        public static LogInfo GetLog()
        {
            lock (Lock)
            {
                if (Msgs.Count > 0) return Msgs.Dequeue();
                return null;
            }
        }

        /// <summary>
        /// 添加工具栏的log
        /// </summary>
        /// <param name="message"></param>
        public static void AddToolLog(string message)
        {
            lock (Lock)
            {
                ToolMsg.Enqueue(DateTime.Now.ToString("HH:mm:ss") + "     " + message + "\r\n");
            }
        }

        /// <summary>
        /// 显示工具栏的log
        /// </summary>
        /// <returns></returns>
        public static string GetToolLog()
        {
            lock (Lock)
            {
                if (ToolMsg.Count > 0)
                {
                    return ToolMsg.Dequeue();
                }

                return null;
            }
        }
    }

    public class LogInfo
    {
        public Color Color;
        public string Message;
        public DateTime Time;

        public LogInfo(DateTime time, string message, Color c)
        {
            Time = time;
            Message = message;
            Color = c;
        }
    }
}