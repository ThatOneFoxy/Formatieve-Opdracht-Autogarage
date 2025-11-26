using Microsoft.Data.SqlClient;
using System.Data;

namespace AutoGarage.DAL
{
    internal class DatabaseMgr
    {
        private SqlConnection connection;
        private readonly string connectionString = "Data Source=FRAGMATICLAPTOP\\SQLEXPRESS01;Initial Catalog=AutoGarage;Integrated Security=True;Trust Server Certificate=True"; //hoort hier eigenlijk niet maaaaaaaaar ja

        public DatabaseMgr() 
        {
            connection = new SqlConnection(connectionString);
        }

        public SqlConnection ObtainConnection()
        {
            return connection;
        }

        public void OpenConx()
        {
            connection.Open();
        }

        public void CloseConx()
        {
            if (connection != null && connection.State != ConnectionState.Closed)
            {
                connection.Close();
            }
        }
    }
}