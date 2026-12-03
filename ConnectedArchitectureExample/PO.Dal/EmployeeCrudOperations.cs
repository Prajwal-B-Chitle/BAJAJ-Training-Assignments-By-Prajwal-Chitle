
using Microsoft.Data.SqlClient;
using PO.Models;
using System.Data;

namespace PO.Dal;

public class EmployeeCrudOperations
{
    private readonly string _connectionString = "server = PRAJWALASUS\\SQLEXPRESS;Database = AdoDotNetDB;Integrated Security = true;Encrypt = true; Trust Server Certificate=True";

    public List<Employee> GetAllEmployees()
    {
        List<Employee> employees = new List<Employee>();

        using (SqlConnection CN = new SqlConnection(_connectionString))
        {
            CN.Open();

            using (SqlCommand CMD = new SqlCommand())
            {
                CMD.Connection = CN;
                CMD.CommandType = CommandType.StoredProcedure;
                CMD.CommandText = "GetAllEmployees";

                SqlDataReader DR = CMD.ExecuteReader();

                while (DR.Read())
                {
                    Employee employee = new Employee()
                    {
                        EmployeeId = Convert.ToInt32(DR[0]),
                        EmployeeName = Convert.ToString(DR[1]),
                        City = Convert.ToString(DR[2])
                    };

                    employees.Add(employee);
                }

                DR.Close();
            }

            CN.Close();
        }

        return employees;
    }

    public Employee? GetEmployeeDetails(int employeeId)
    {
        Employee employee = null;

        using (SqlConnection CN = new SqlConnection(_connectionString))
        {
            CN.Open();

            using (SqlCommand CMD = new SqlCommand())
            {
                CMD.Connection = CN;
                CMD.CommandType = CommandType.StoredProcedure;
                CMD.CommandText = "GetEmployeeDetails";
                CMD.Parameters.AddWithValue("@p_EmployeeId", employeeId);

                SqlDataReader DR = CMD.ExecuteReader();

                while (DR.Read())
                {
                    employee = new Employee()
                    {
                        EmployeeId = Convert.ToInt32(DR[0]),
                        EmployeeName = Convert.ToString(DR[1]),
                        City = Convert.ToString(DR[2])
                    };
                }

                DR.Close();
            }

            CN.Close();
        }

        return employee;
    }

    public int InsertEmployee(Employee employee)
    {
        using (SqlConnection CN = new SqlConnection(_connectionString))
        {
            CN.Open();

            using (SqlCommand CMD = new SqlCommand())
            {
                CMD.Connection = CN;
                CMD.CommandType = CommandType.StoredProcedure;
                CMD.CommandText = "InsertEmployee";

                CMD.Parameters.AddWithValue("@p_EmployeeName", employee.EmployeeName);
                CMD.Parameters.AddWithValue("@p_City", employee.City);

                int result = CMD.ExecuteNonQuery();

                if (result > 0)
                {
                    return 1;
                }
                else
                {
                    return 0;
                }
            }
        }
    }

    public int UpdateEmployee(Employee employee)
    {
        using (SqlConnection CN = new SqlConnection(_connectionString))
        {
            CN.Open();

            using (SqlCommand CMD = new SqlCommand())
            {
                CMD.Connection = CN;
                CMD.CommandType = CommandType.StoredProcedure;
                CMD.CommandText = "UpdateEmployee";

                CMD.Parameters.AddWithValue("@p_EmployeeId", employee.EmployeeId);
                CMD.Parameters.AddWithValue("@p_EmployeeName", employee.EmployeeName);
                CMD.Parameters.AddWithValue("@p_City", employee.City);

                int result = CMD.ExecuteNonQuery();

                if (result > 0)
                {
                    return 1;
                }
                else
                {
                    return 0;
                }
            }
        }
    }

    public int DeleteEmployee(int employeeId)
    {
        using (SqlConnection CN = new SqlConnection(_connectionString))
        {
            CN.Open();

            using (SqlCommand CMD = new SqlCommand())
            {
                CMD.Connection = CN;
                CMD.CommandType = CommandType.StoredProcedure;
                CMD.CommandText = "DeleteEmployee";
                CMD.Parameters.AddWithValue("@p_EmployeeId", employeeId);

                int result = CMD.ExecuteNonQuery();

                if (result > 0)
                {
                    return 1;
                }
                else
                {
                    return 0;
                }
            }
        }
    }
}
