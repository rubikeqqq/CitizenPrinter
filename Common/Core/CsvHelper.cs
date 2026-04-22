using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.IO;
using System.Text;
using System.Threading;

namespace Common.Core
{
    public class CsvHelper
    {
        private static readonly string DataPath = "D:\\Data\\";
        private static readonly object Lock = new object( );
        public static void ReadCsv( string path , out List<string> data )
        {
            data = new List<string>( );
            lock(Lock)
            {
                StreamReader sr;
                try
                {

                    using(sr = new StreamReader( path ,Encoding.Default))
                    {
                        string str = "";
                        while((str = sr.ReadLine( )) != null)
                        {
                            data.Add( str );
                        }
                    }
                }
                catch(Exception)
                {
                    foreach(Process process in Process.GetProcesses( ))
                    {
                        if(process.ProcessName.ToUpper( ).Equals( "EXCEL" ))
                            process.Kill( );    //杀进程
                    }
                    GC.Collect( );
                    Thread.Sleep( 10 );
                    using(sr = new StreamReader( path, Encoding.Default))
                    {
                        string str = "";
                        while((str = sr.ReadLine( )) != null)
                        {
                            data.Add( str );
                        }
                    }
                }
            }
        }

        public static void WriteCsv(string text,string DataPath= "D:\\Data\\")
        {
            if (!Directory.Exists(Path.Combine(DataPath,DateTime.Now.ToString("yyyyMMdd"))))
            {
                Directory.CreateDirectory(Path.Combine(DataPath, DateTime.Now.ToString("yyyyMMdd")));
            }

            string fileFullFileName = Path.Combine(Path.Combine(DataPath, DateTime.Now.ToString("yyyyMMdd")), DateTime.Now.ToString("yyyyMMdd") + ".csv");
            if (!File.Exists(fileFullFileName))
            {
                StreamWriter sw;
                using (sw = new StreamWriter(fileFullFileName, true, Encoding.UTF8))
                {

                    var header = "时间,批次顺序号,供应商代码,零件号,生产批次号";

                    sw.WriteLine(header);
                }
            }
            lock (Lock)
            {
                StreamWriter sw;
                try
                {
                    using(sw = File.AppendText( fileFullFileName ))
                    {
                        sw.WriteLine( DateTime.Now.ToString( "HH:mm:ss," ) + text );
                    }
                }
                catch
                {
                    foreach(Process process in System.Diagnostics.Process.GetProcesses( ))
                    {
                        if(process.ProcessName.ToUpper( ).Equals( "EXCEL" ))
                            process.Kill( );    //杀进程
                    }
                    GC.Collect( );
                    Thread.Sleep( 200 );
                    using(sw = File.AppendText( fileFullFileName ))
                    {
                        sw.WriteLine( DateTime.Now.ToString( "HH:mm:ss," ) + text );
                    }
                }
            }
        }

    }
}
