using Microsoft.Data.SqlClient;
using System.Data;


namespace EmployeeAPI.DataAccessLayer
{
    public class DbAccess
    {

        private readonly string _connectionString;

        public DbAccess(IConfiguration configuration)
        {
            _connectionString = configuration.GetConnectionString("DefaultConnection");
        }
        public DataTable ExecuteQuery(string sql, Dictionary<string, object> parameters = null)
        {
            var dataTable = new DataTable();    

            using(SqlConnection conn = new SqlConnection(_connectionString)) 
            using(SqlCommand cmd = new SqlCommand(sql, conn)) 
            {
                if(parameters != null) 
                {
                    foreach(var param in parameters) 
                    {
                        cmd.Parameters.AddWithValue(param.Key, param.Value ?? DBNull.Value);
                    }
                }
                conn.Open();
                using (SqlDataAdapter adapter = new SqlDataAdapter(cmd)) 
                {
                    adapter.Fill(dataTable);
                }
                conn.Close();
            }   
            return dataTable;   
        }

        public int ExecuteNonQuery(string sql, Dictionary<string, object> parameters = null)
        {
            int affectedRows = 0;
            using (SqlConnection conn = new SqlConnection(_connectionString))
            using (SqlCommand cmd = new SqlCommand(sql, conn))
            {
                if (parameters != null)
                {
                    foreach (var param in parameters)
                    {
                        cmd.Parameters.AddWithValue(param.Key, param.Value ?? DBNull.Value);
                    }
                }
                conn.Open();
                affectedRows = cmd.ExecuteNonQuery();
                conn.Close();
            }
            return affectedRows;
        }
    }
}
