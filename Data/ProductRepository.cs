using Microsoft.Data.Sqlite;
using WebsiteOfLabs.Model;

namespace WebsiteOfLabs.Data;

public class ProductRepository
{
   public List<Product> GetAllProducts()
   {
      var products = new List<Product>();

      using var connection =
        new SqliteConnection(_connectionString);

      connection.Open();

      using var command = connection.CreateCommand();

      command.CommandText = "SELECT * FROM Products";

      using var reader = command.ExecuteReader();

      while (reader.Read())
      {
         var product = new Product
         {
            Id = reader.GetInt32(0),
            Name = reader.GetString(1),
            Quantity = reader.GetInt32(2),
            Price = reader.GetDouble(3)
         };

         products.Add(product);
      }

      return products;
   }
   private readonly string _connectionString;

   public ProductRepository(IWebHostEnvironment environment)
   {
      string databasePath = Path.Combine(
        environment.ContentRootPath,
        "Data",
        "data.db"
    );

      _connectionString = $"Data Source={databasePath}";
   }
}
