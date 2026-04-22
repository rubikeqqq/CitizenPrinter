using Microsoft.Data.SqlClient;
using System.Data;

namespace CitizenPrinter
{
    public class SqlServer
    {
        public object locker = new object();

        private string MySqlCon = string.Format(("Data Source=.;Initial Catalog=Printer;User Id=Sa; Password=123456;Encrypt=True;TrustServerCertificate=True;"));

        public SqlServer()
        {
        }

        //private string MySqlCon = "Data Source=(local);Initial Catalog=ZHH;Integrated Security=True";

        public DataTable ExecuteQuery(string sqlStr) //用于查询；其实是相当于提供一个可以传参的函数，到时候写一个sql语句，存在string里，传给这个函数，就会自动执行。
        {
            lock (locker)
            {
                SqlConnection con = new SqlConnection(MySqlCon);
                con.Open();
                SqlCommand cmd = new SqlCommand();
                cmd.Connection = con;
                cmd.CommandType = CommandType.Text;
                cmd.CommandText = sqlStr;
                DataTable dt = new DataTable();
                SqlDataAdapter msda;
                msda = new SqlDataAdapter(cmd);
                msda.Fill(dt);
                con.Close();
                return dt;
            }
        }
        public int ExecuteUpdate(string sqlStr)//用于增删改
        {
            lock (locker)
            {
                SqlConnection con = new SqlConnection(MySqlCon);
                con.Open();
                SqlCommand cmd = new SqlCommand();
                cmd.Connection = con;
                cmd.CommandType = CommandType.Text;
                cmd.CommandText = sqlStr;
                int iud = 0;
                iud = cmd.ExecuteNonQuery();
                con.Close();
                return iud;
            }
        }
    }
}
