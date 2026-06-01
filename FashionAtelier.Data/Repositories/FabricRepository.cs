using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using FashionAtelier.Data.Database;
using FashionAtelier.Data.Interfaces;
using FashionAtelier.Shared.DTOs;

namespace FashionAtelier.Data.Repositories
{
    public class FabricRepository : IFabricRepository
    {
        private readonly DatabaseConnectionFactory _connectionFactory;

        public FabricRepository()
        {
            _connectionFactory = new DatabaseConnectionFactory();
        }

        public List<FabricDto> GetAll()
        {
            var fabrics = new List<FabricDto>();

            string query = @"
                SELECT 
                    f.Id,
                    f.FabricNumber,
                    f.Name,
                    f.ManufacturerId,
                    m.Name AS ManufacturerName,
                    f.Width,
                    f.PricePerMeter,
                    f.Color,
                    ISNULL(fs.TotalMeters, 0) AS StockMeters
                FROM Fabrics f
                INNER JOIN Manufacturers m ON m.Id = f.ManufacturerId
                LEFT JOIN FabricStock fs ON fs.FabricId = f.Id
                ORDER BY f.Id";

            using (SqlConnection connection = _connectionFactory.CreateConnection())
            using (SqlCommand command = new SqlCommand(query, connection))
            {
                connection.Open();

                using (SqlDataReader reader = command.ExecuteReader())
                {
                    while (reader.Read())
                    {
                        fabrics.Add(MapFabric(reader));
                    }
                }
            }

            return fabrics;
        }

        public FabricDto GetById(int id)
        {
            string query = @"
                SELECT 
                    f.Id,
                    f.FabricNumber,
                    f.Name,
                    f.ManufacturerId,
                    m.Name AS ManufacturerName,
                    f.Width,
                    f.PricePerMeter,
                    f.Color,
                    ISNULL(fs.TotalMeters, 0) AS StockMeters
                FROM Fabrics f
                INNER JOIN Manufacturers m ON m.Id = f.ManufacturerId
                LEFT JOIN FabricStock fs ON fs.FabricId = f.Id
                WHERE f.Id = @Id";

            using (SqlConnection connection = _connectionFactory.CreateConnection())
            using (SqlCommand command = new SqlCommand(query, connection))
            {
                command.Parameters.AddWithValue("@Id", id);

                connection.Open();

                using (SqlDataReader reader = command.ExecuteReader())
                {
                    if (reader.Read())
                    {
                        return MapFabric(reader);
                    }
                }
            }

            return null;
        }

        public void Add(FabricDto fabric)
        {

            string query = @"
        INSERT INTO Fabrics 
            (FabricNumber, Name, ManufacturerId, Width, PricePerMeter, Color)
        VALUES 
            (@FabricNumber, @Name, @ManufacturerId, @Width, @PricePerMeter, @Color);

        DECLARE @NewFabricId INT = SCOPE_IDENTITY();

        INSERT INTO FabricStock
            (FabricId, TotalMeters)
        VALUES
            (@NewFabricId, @StockMeters);";

            using (SqlConnection connection = _connectionFactory.CreateConnection())
            using (SqlCommand command = new SqlCommand(query, connection))
            {
                FillFabricParameters(command, fabric);
                command.Parameters.AddWithValue("@StockMeters", fabric.StockMeters);

                connection.Open();
                command.ExecuteNonQuery();
            }

            if (fabric.StockMeters > 0)
            {
                AddStockIncomeTransaction(fabric.FabricNumber, fabric.StockMeters);
            }

            /*string query = @"
                INSERT INTO Fabrics 
                    (FabricNumber, Name, ManufacturerId, Width, PricePerMeter, Color)
                VALUES 
                    (@FabricNumber, @Name, @ManufacturerId, @Width, @PricePerMeter, @Color);

                DECLARE @NewFabricId INT = SCOPE_IDENTITY();

                INSERT INTO FabricStock
                    (FabricId, TotalMeters)
                VALUES
                    (@NewFabricId, @StockMeters);

                INSERT INTO StockTransactions
                    (FabricId, Quantity, TransactionType, Reason)
                VALUES
                    (@NewFabricId, @StockMeters, 'Income', N'Початкове додавання тканини');";

            using (SqlConnection connection = _connectionFactory.CreateConnection())
            using (SqlCommand command = new SqlCommand(query, connection))
            {
                FillFabricParameters(command, fabric);
                command.Parameters.AddWithValue("@StockMeters", fabric.StockMeters);

                connection.Open();
                command.ExecuteNonQuery();
            }*/
        }

        private void AddStockIncomeTransaction(string fabricNumber, decimal quantity)
        {
            string query = @"
        INSERT INTO StockTransactions
            (FabricId, Quantity, TransactionType, Reason)
        SELECT 
            Id, 
            @Quantity, 
            'Income', 
            N'Початкове додавання тканини'
        FROM Fabrics
        WHERE FabricNumber = @FabricNumber;";

            using (SqlConnection connection = _connectionFactory.CreateConnection())
            using (SqlCommand command = new SqlCommand(query, connection))
            {
                command.Parameters.AddWithValue("@Quantity", quantity);
                command.Parameters.AddWithValue("@FabricNumber", fabricNumber);

                connection.Open();
                command.ExecuteNonQuery();
            }
        }

        public void Update(FabricDto fabric)
        {
            string query = @"
                UPDATE Fabrics
                SET
                    FabricNumber = @FabricNumber,
                    Name = @Name,
                    ManufacturerId = @ManufacturerId,
                    Width = @Width,
                    PricePerMeter = @PricePerMeter,
                    Color = @Color
                WHERE Id = @Id;

                UPDATE FabricStock
                SET
                    TotalMeters = @StockMeters,
                    UpdatedAt = GETDATE()
                WHERE FabricId = @Id;";

            using (SqlConnection connection = _connectionFactory.CreateConnection())
            using (SqlCommand command = new SqlCommand(query, connection))
            {
                command.Parameters.AddWithValue("@Id", fabric.Id);
                FillFabricParameters(command, fabric);
                command.Parameters.AddWithValue("@StockMeters", fabric.StockMeters);

                connection.Open();
                command.ExecuteNonQuery();
            }
        }

        public void Delete(int id)
        {
            string query = @"
                DELETE FROM Fabrics
                WHERE Id = @Id";

            using (SqlConnection connection = _connectionFactory.CreateConnection())
            using (SqlCommand command = new SqlCommand(query, connection))
            {
                command.Parameters.AddWithValue("@Id", id);

                connection.Open();
                command.ExecuteNonQuery();
            }
        }

        private FabricDto MapFabric(SqlDataReader reader)
        {
            return new FabricDto
            {
                Id = Convert.ToInt32(reader["Id"]),
                FabricNumber = reader["FabricNumber"].ToString(),
                Name = reader["Name"].ToString(),
                ManufacturerId = Convert.ToInt32(reader["ManufacturerId"]),
                ManufacturerName = reader["ManufacturerName"].ToString(),
                Width = Convert.ToDecimal(reader["Width"]),
                PricePerMeter = Convert.ToDecimal(reader["PricePerMeter"]),
                Color = reader["Color"] == DBNull.Value ? string.Empty : reader["Color"].ToString(),
                StockMeters = Convert.ToDecimal(reader["StockMeters"])
            };
        }

        private void FillFabricParameters(SqlCommand command, FabricDto fabric)
        {
            command.Parameters.AddWithValue("@FabricNumber", fabric.FabricNumber);
            command.Parameters.AddWithValue("@Name", fabric.Name);
            command.Parameters.AddWithValue("@ManufacturerId", fabric.ManufacturerId);
            command.Parameters.AddWithValue("@Width", fabric.Width);
            command.Parameters.AddWithValue("@PricePerMeter", fabric.PricePerMeter);
            command.Parameters.AddWithValue("@Color", string.IsNullOrWhiteSpace(fabric.Color) ? (object)DBNull.Value : fabric.Color);
        }
    }
}