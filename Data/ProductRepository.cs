
using Microsoft.Data.SqlClient;
using SewStitchLab9.Models;
using System.Data;

namespace SewStitchLab9.Data
{
    public class ProductRepository
    {
        private readonly string _connectionString;

        public ProductRepository(IConfiguration configuration)
        {
            _connectionString =
                configuration.GetConnectionString("DefaultConnection")
                ?? throw new InvalidOperationException(
                    "Database connection string is missing.");
        }

        public async Task<List<ProductModel>> GetAllAsync()
        {
            var products = new List<ProductModel>();

            const string sql = """
                SELECT ProductId, ProductName, Category,
                       Material, Color, Size, ImagePath,
                       Price, IsAvailable
                FROM dbo.Products
                ORDER BY ProductId DESC;
                """;

            await using var connection =
                new SqlConnection(_connectionString);

            await using var command = new SqlCommand(sql, connection);

            await connection.OpenAsync();

            await using var reader = await command.ExecuteReaderAsync();

            while (await reader.ReadAsync())
            {
                products.Add(MapProduct(reader));
            }

            return products;
        }

        public async Task<ProductModel?> GetByIdAsync(int id)
        {
            const string sql = """
                SELECT ProductId, ProductName, Category,
                       Material, Color, Size, ImagePath,
                       Price, IsAvailable
                FROM dbo.Products
                WHERE ProductId = @ProductId;
                """;

            await using var connection =
                new SqlConnection(_connectionString);

            await using var command = new SqlCommand(sql, connection);

            command.Parameters.Add("@ProductId", SqlDbType.Int).Value = id;

            await connection.OpenAsync();

            await using var reader = await command.ExecuteReaderAsync();

            if (await reader.ReadAsync())
            {
                return MapProduct(reader);
            }

            return null;
        }

        public async Task CreateAsync(ProductModel product)
        {
            const string sql = """
                INSERT INTO dbo.Products
                    (ProductName, Category, Material, Color,
                     Size, ImagePath, Price, IsAvailable)
                VALUES
                    (@ProductName, @Category, @Material, @Color,
                     @Size, @ImagePath, @Price, @IsAvailable);
                """;

            await using var connection =
                new SqlConnection(_connectionString);

            await using var command = new SqlCommand(sql, connection);

            AddProductParameters(command, product);

            await connection.OpenAsync();
            await command.ExecuteNonQueryAsync();
        }

        public async Task UpdateAsync(ProductModel product)
        {
            const string sql = """
                UPDATE dbo.Products
                SET ProductName = @ProductName,
                    Category = @Category,
                    Material = @Material,
                    Color = @Color,
                    Size = @Size,
                    ImagePath = @ImagePath,
                    Price = @Price,
                    IsAvailable = @IsAvailable
                WHERE ProductId = @ProductId;
                """;

            await using var connection =
                new SqlConnection(_connectionString);

            await using var command = new SqlCommand(sql, connection);

            AddProductParameters(command, product);

            command.Parameters.Add("@ProductId", SqlDbType.Int)
                .Value = product.ProductId;

            await connection.OpenAsync();
            await command.ExecuteNonQueryAsync();
        }

        public async Task DeleteAsync(int id)
        {
            const string sql =
                "DELETE FROM dbo.Products WHERE ProductId = @ProductId;";

            await using var connection =
                new SqlConnection(_connectionString);

            await using var command = new SqlCommand(sql, connection);

            command.Parameters.Add("@ProductId", SqlDbType.Int).Value = id;

            await connection.OpenAsync();
            await command.ExecuteNonQueryAsync();
        }

        private static void AddProductParameters(
            SqlCommand command, ProductModel product)
        {
            command.Parameters.Add("@ProductName", SqlDbType.NVarChar, 100)
                .Value = product.ProductName;

            command.Parameters.Add("@Category", SqlDbType.NVarChar, 50)
                .Value = product.Category;

            command.Parameters.Add("@Material", SqlDbType.NVarChar, 100)
                .Value = (object?)product.Material ?? DBNull.Value;

            command.Parameters.Add("@Color", SqlDbType.NVarChar, 50)
                .Value = (object?)product.Color ?? DBNull.Value;

            command.Parameters.Add("@Size", SqlDbType.NVarChar, 50)
                .Value = (object?)product.Size ?? DBNull.Value;

            command.Parameters.Add("@ImagePath", SqlDbType.NVarChar, 255)
                .Value = (object?)product.ImagePath ?? DBNull.Value;

            var priceParameter =
                command.Parameters.Add("@Price", SqlDbType.Decimal);

            priceParameter.Precision = 10;
            priceParameter.Scale = 2;
            priceParameter.Value = product.Price;

            command.Parameters.Add("@IsAvailable", SqlDbType.Bit)
                .Value = product.IsAvailable;
        }

        private static ProductModel MapProduct(SqlDataReader reader)
        {
            return new ProductModel
            {
                ProductId = reader.GetInt32(
                    reader.GetOrdinal("ProductId")),

                ProductName = reader.GetString(
                    reader.GetOrdinal("ProductName")),

                Category = reader.GetString(
                    reader.GetOrdinal("Category")),

                Material = reader.IsDBNull(
                    reader.GetOrdinal("Material"))
                    ? null
                    : reader.GetString(reader.GetOrdinal("Material")),

                Color = reader.IsDBNull(
                    reader.GetOrdinal("Color"))
                    ? null
                    : reader.GetString(reader.GetOrdinal("Color")),

                Size = reader.IsDBNull(
                    reader.GetOrdinal("Size"))
                    ? null
                    : reader.GetString(reader.GetOrdinal("Size")),

                ImagePath = reader.IsDBNull(
                    reader.GetOrdinal("ImagePath"))
                    ? null
                    : reader.GetString(reader.GetOrdinal("ImagePath")),

                Price = reader.GetDecimal(
                    reader.GetOrdinal("Price")),

                IsAvailable = reader.GetBoolean(
                    reader.GetOrdinal("IsAvailable"))
            };
        }
    }
}
