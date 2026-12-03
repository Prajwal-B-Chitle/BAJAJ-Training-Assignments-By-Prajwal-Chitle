
using Microsoft.Data.SqlClient;
using PO.Models;
using System.Data;

namespace PO.Dal;

public class ProductCrudOperations
{
    private readonly string _connectionString = "server = PRAJWALASUS\\SQLEXPRESS;Database = AdoDotNetDB;Integrated Security = true;Encrypt = true; Trust Server Certificate=True";

    public List<Product> GetAllProducts()
    {
        List<Product> products = new List<Product>();

        using (SqlConnection CN = new SqlConnection(_connectionString))
        {
            CN.Open();

            using (SqlCommand CMD = new SqlCommand())
            {
                CMD.Connection = CN;
                CMD.CommandType = CommandType.StoredProcedure;
                CMD.CommandText = "GetAllProducts";

                SqlDataReader DR = CMD.ExecuteReader();

                while (DR.Read())
                {
                    Product product = new Product()
                    {
                        ProductId = Convert.ToInt32(DR[0]),
                        ProductName = Convert.ToString(DR[1]),
                        Price = Convert.ToDecimal(DR[2]),
                        CategoryId = Convert.ToInt32(DR[3])
                    };

                    products.Add(product);
                }

                DR.Close();
            }

            CN.Close();
        }

        return products;
    }

    public Product? GetProductDetails(int productId)
    {
        Product product = null;

        using (SqlConnection CN = new SqlConnection(_connectionString))
        {
            CN.Open();

            using (SqlCommand CMD = new SqlCommand())
            {
                CMD.Connection = CN;
                CMD.CommandType = CommandType.StoredProcedure;
                CMD.CommandText = "GetProductDetails";
                CMD.Parameters.AddWithValue("@p_ProductId", productId);

                SqlDataReader DR = CMD.ExecuteReader();

                while (DR.Read())
                {
                    product = new Product()
                    {
                        ProductId = Convert.ToInt32(DR[0]),
                        ProductName = Convert.ToString(DR[1]),
                        Price = Convert.ToDecimal(DR[2]),
                        CategoryId = Convert.ToInt32(DR[3])
                    };
                }

                DR.Close();
            }

            CN.Close();
        }

        return product;
    }

    public int InsertProduct(Product product)
    {
        using (SqlConnection CN = new SqlConnection(_connectionString))
        {
            CN.Open();

            using (SqlCommand CMD = new SqlCommand())
            {
                CMD.Connection = CN;
                CMD.CommandType = CommandType.StoredProcedure;
                CMD.CommandText = "InsertProduct";

                CMD.Parameters.AddWithValue("@p_ProductName", product.ProductName);
                CMD.Parameters.AddWithValue("@p_Price", product.Price);
                CMD.Parameters.AddWithValue("@p_CategoryId", product.CategoryId);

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

    public int UpdateProduct(Product product)
    {
        using (SqlConnection CN = new SqlConnection(_connectionString))
        {
            CN.Open();

            using (SqlCommand CMD = new SqlCommand())
            {
                CMD.Connection = CN;
                CMD.CommandType = CommandType.StoredProcedure;
                CMD.CommandText = "UpdateProduct";

                CMD.Parameters.AddWithValue("@p_ProductId", product.ProductId);
                CMD.Parameters.AddWithValue("@p_ProductName", product.ProductName);
                CMD.Parameters.AddWithValue("@p_Price", product.Price);
                CMD.Parameters.AddWithValue("@p_CategoryId", product.CategoryId);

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

    public int DeleteProduct(int productId)
    {
        using (SqlConnection CN = new SqlConnection(_connectionString))
        {
            CN.Open();

            using (SqlCommand CMD = new SqlCommand())
            {
                CMD.Connection = CN;
                CMD.CommandType = CommandType.StoredProcedure;
                CMD.CommandText = "DeleteProduct";
                CMD.Parameters.AddWithValue("@p_ProductId", productId);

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
