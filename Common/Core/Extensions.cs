#region USING

using System;
using System.Text;
using System.Windows.Forms;

#endregion

namespace Common.Core
{
    /// <summary>
    ///     Exception的扩展方法
    /// </summary>
    public static class Extensions
    {
        public static void ShowException(this Exception source, string mes = null)
        {
            MessageBox.Show(source.LogException(mes).ToString(), "提示", MessageBoxButtons.OK, MessageBoxIcon.Error);
        }


        public static StringBuilder LogException(this Exception source, string mes = null)
        {
            var stringBuilder = new StringBuilder();
            stringBuilder.Append("\n==========Exception==========\n");
            stringBuilder.AppendFormat("【异常信息】： {0} \n", mes);
            stringBuilder.AppendFormat("【异常时间】： {0} \n", DateTime.Now);
            stringBuilder.AppendFormat("【异常程序】： {0} \n", source.Source);
            stringBuilder.AppendFormat("【异常方法】： {0} \n", source.TargetSite);
            stringBuilder.AppendFormat("【异常消息】： {0} \n", source.Message);
            stringBuilder.AppendFormat("【堆栈信息】：\r\n{0} ", source.StackTrace);
            stringBuilder.Append("\n==========Exception==========\n");
            LogHelper.Error(stringBuilder.ToString());
            return stringBuilder;
        }
    }
}