using System.Data;
using Microsoft.Data.SqlClient;
namespace DisconnectedApp;


internal class Program
{
    static void Main(string[] args)
    {
        Console.WriteLine("Disconnected App");
        string connectionString = "server=PRAJWALASUS\\SQLEXPRESS;Database=AdoDotNetDb;Integrated Security=True;Encrypt=True;Trust Server Certificate=True";
        using (SqlConnection CN = new SqlConnection(connectionString))
        {
            using (SqlDataAdapter DA = new SqlDataAdapter("Select * from Customers", CN))
            {
                DataSet DS = new DataSet();
                DA.Fill(DS, "dtCustomers");
                Console.WriteLine("Data from Database");
                foreach (DataRow row in DS.Tables[0].Rows)
                {
                    Console.WriteLine(row["CustomerId"] + " " + row["ContactName"] + " " + row["City"]);
                }
            }

        }
    }
}
