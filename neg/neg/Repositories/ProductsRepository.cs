using neg.Models;
using neg.Modules;
using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace neg.Repositories
{
    public class ProductsRepository
    {
        public List<ProductModel> GetProducts()
        {
            var products = new List<ProductModel>();

            try
            {
                using (var connection = new SqlConnection(ConnectionString.connectionString))
                {
                    connection.Open();
                    string sql = "SELECT * FROM Products ORDER BY Id DESC";

                    using (var command = new SqlCommand(sql, connection))
                    {
                        using (var reader = command.ExecuteReader())
                        {
                            while (reader.Read())
                            {
                                var product = new ProductModel
                                {
                                    Id = reader.GetInt32(0),
                                    Name = reader.GetString(1),
                                    Product = reader.GetString(2),
                                    Quantity = reader.GetInt32(3),
                                    PaymentMethod = reader.GetString(4),
                                    TotalAmount = reader.GetDecimal(5),

                                };

                                products.Add(product);
                            }
                        }
                    }

                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error in GetProduct: {ex.Message}");
            }

            return products;
        }
    

    public void CreateProducts(ProductModel product)
        {
            try
            {
                using (var connection = new SqlConnection(ConnectionString.connectionString))
                {
                    connection.Open();
                    string sql = "INSERT INTO Products" +
                        "(Name, Product, Quantity, PaymentMethod,TotalAmount) " +
                                 "VALUES (@Name, @Product, @Quantity, @PaymentMethod, @TotalAmount )";

                    using (var command = new SqlCommand(sql, connection))
                    {

                        command.Parameters.AddWithValue("@Name", product.Name);
                        command.Parameters.AddWithValue("@Product", product.Product);
                        command.Parameters.AddWithValue("@Quantity", product.Quantity);
                        command.Parameters.AddWithValue("@PaymentMethod", product.PaymentMethod);
                        command.Parameters.AddWithValue("@TotalAmount", product.TotalAmount);


                        command.ExecuteNonQuery();
                    }
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error in CreateProducts: {ex.Message}");
            }
        }

        public void DeleteProduct(int Id)
        {
            try
            {
                using (SqlConnection connection = new SqlConnection(ConnectionString.connectionString))
                {
                    connection.Open();
                    string sql = "DELETE FROM Products WHERE Id = @Id";

                    using (SqlCommand command = new SqlCommand(sql, connection))
                    {
                        command.Parameters.AddWithValue("@Id", Id);
                        command.ExecuteNonQuery();
                    }
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error in DeleteUser: {ex.Message}");
            }
        }
    }
}
