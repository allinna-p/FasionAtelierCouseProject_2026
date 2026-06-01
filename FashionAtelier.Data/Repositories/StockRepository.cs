using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using FashionAtelier.Data.Database;
using FashionAtelier.Data.Interfaces;
using FashionAtelier.Shared.DTOs;

namespace FashionAtelier.Data.Repositories
{
    public class StockRepository : IStockRepository
    {
        private readonly DatabaseConnectionFactory _connectionFactory;

        public StockRepository()
        {
            _connectionFactory = new DatabaseConnectionFactory();
        }

        public List<FabricDto> GetStockBalances()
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
                ORDER BY f.Name";

            using (SqlConnection connection = _connectionFactory.CreateConnection())
            using (SqlCommand command = new SqlCommand(query, connection))
            {
                connection.Open();

                using (SqlDataReader reader = command.ExecuteReader())
                {
                    while (reader.Read())
                    {
                        fabrics.Add(new FabricDto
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
                        });
                    }
                }
            }

            return fabrics;
        }

        public List<StockTransactionDto> GetTransactions()
        {
            var transactions = new List<StockTransactionDto>();

            string query = @"
                SELECT 
                    st.Id,
                    st.FabricId,
                    f.FabricNumber,
                    f.Name AS FabricName,
                    st.Quantity,
                    st.TransactionType,
                    st.Reason,
                    st.CreatedAt
                FROM StockTransactions st
                INNER JOIN Fabrics f ON f.Id = st.FabricId
                ORDER BY st.CreatedAt DESC";

            using (SqlConnection connection = _connectionFactory.CreateConnection())
            using (SqlCommand command = new SqlCommand(query, connection))
            {
                connection.Open();

                using (SqlDataReader reader = command.ExecuteReader())
                {
                    while (reader.Read())
                    {
                        transactions.Add(new StockTransactionDto
                        {
                            Id = Convert.ToInt32(reader["Id"]),
                            FabricId = Convert.ToInt32(reader["FabricId"]),
                            FabricNumber = reader["FabricNumber"].ToString(),
                            FabricName = reader["FabricName"].ToString(),
                            Quantity = Convert.ToDecimal(reader["Quantity"]),
                            TransactionType = reader["TransactionType"].ToString(),
                            Reason = reader["Reason"] == DBNull.Value ? string.Empty : reader["Reason"].ToString(),
                            CreatedAt = Convert.ToDateTime(reader["CreatedAt"])
                        });
                    }
                }
            }

            return transactions;
        }

        public void AddIncome(int fabricId, decimal quantity, string reason)
        {
            string query = @"
                UPDATE FabricStock
                SET 
                    TotalMeters = TotalMeters + @Quantity,
                    UpdatedAt = GETDATE()
                WHERE FabricId = @FabricId;

                INSERT INTO StockTransactions
                    (FabricId, Quantity, TransactionType, Reason)
                VALUES
                    (@FabricId, @Quantity, 'Income', @Reason);";

            using (SqlConnection connection = _connectionFactory.CreateConnection())
            using (SqlCommand command = new SqlCommand(query, connection))
            {
                command.Parameters.AddWithValue("@FabricId", fabricId);
                command.Parameters.AddWithValue("@Quantity", quantity);
                command.Parameters.AddWithValue(
                    "@Reason",
                    string.IsNullOrWhiteSpace(reason)
                        ? "Поповнення складу"
                        : reason);

                connection.Open();
                command.ExecuteNonQuery();
            }
        }
    }
}