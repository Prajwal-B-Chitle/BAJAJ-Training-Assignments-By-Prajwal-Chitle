
using Microsoft.Data.SqlClient;
using PO.Models;
using System.Data;

namespace PO.Dal;

public class CategoryCrudOperations
{
    private readonly string _connectionString = "server = PRAJWALASUS\\SQLEXPRESS;Database = AdoDotNetDB;Integrated Security = true;Encrypt = true; Trust Server Certificate=True";

    public List<Category> GetAllCategories()
    {
        List<Category> categories = new List<Category>();

        using (SqlConnection CN = new SqlConnection(_connectionString))
        {
            CN.Open();

            using (SqlCommand CMD = new SqlCommand())
            {
                CMD.Connection = CN;
                CMD.CommandType = CommandType.StoredProcedure;
                CMD.CommandText = "GetAllCategories";

                SqlDataReader DR = CMD.ExecuteReader();

                while (DR.Read())
                {
                    Category category = new Category()
                    {
                        CategoryId = Convert.ToInt32(DR[0]),
                        CategoryName = Convert.ToString(DR[1])
                    };

                    categories.Add(category);
                }

                DR.Close();
            }

            CN.Close();
        }

        return categories;
    }

    public Category? GetCategoryDetails(int categoryId)
    {
        Category category = null;

        using (SqlConnection CN = new SqlConnection(_connectionString))
        {
            CN.Open();

            using (SqlCommand CMD = new SqlCommand())
            {
                CMD.Connection = CN;
                CMD.CommandType = CommandType.StoredProcedure;
                CMD.CommandText = "GetCategoryDetails";
                CMD.Parameters.AddWithValue("@p_CategoryId", categoryId);

                SqlDataReader DR = CMD.ExecuteReader();

                while (DR.Read())
                {
                    category = new Category()
                    {
                        CategoryId = Convert.ToInt32(DR[0]),
                        CategoryName = Convert.ToString(DR[1])
                    };
                }

                DR.Close();
            }

            CN.Close();
        }

        return category;
    }

    public int InsertCategory(Category category)
    {
        using (SqlConnection CN = new SqlConnection(_connectionString))
        {
            CN.Open();

            using (SqlCommand CMD = new SqlCommand())
            {
                CMD.Connection = CN;
                CMD.CommandType = CommandType.StoredProcedure;
                CMD.CommandText = "InsertCategory";

                CMD.Parameters.AddWithValue("@p_CategoryName", category.CategoryName);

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

    public int UpdateCategory(Category category)
    {
        using (SqlConnection CN = new SqlConnection(_connectionString))
        {
            CN.Open();

            using (SqlCommand CMD = new SqlCommand())
            {
                CMD.Connection = CN;
                CMD.CommandType = CommandType.StoredProcedure;
                CMD.CommandText = "UpdateCategory";

                CMD.Parameters.AddWithValue("@p_CategoryId", category.CategoryId);
                CMD.Parameters.AddWithValue("@p_CategoryName", category.CategoryName);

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

    public int DeleteCategory(int categoryId)
    {
        using (SqlConnection CN = new SqlConnection(_connectionString))
        {
            CN.Open();

            using (SqlCommand CMD = new SqlCommand())
            {
                CMD.Connection = CN;
                CMD.CommandType = CommandType.StoredProcedure;
                CMD.CommandText = "DeleteCategory";
                CMD.Parameters.AddWithValue("@p_CategoryId", categoryId);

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
