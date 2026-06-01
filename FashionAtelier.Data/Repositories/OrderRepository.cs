using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using FashionAtelier.Data.Database;
using FashionAtelier.Data.Interfaces;
using FashionAtelier.Shared.DTOs;

namespace FashionAtelier.Data.Repositories
{
    public class OrderRepository : IOrderRepository
    {
        private readonly DatabaseConnectionFactory _connectionFactory;

        public OrderRepository()
        {
            _connectionFactory = new DatabaseConnectionFactory();
        }

        public List<OrderDto> GetAll()
        {
            var orders = new List<OrderDto>();

            string query = @"
                SELECT
                    o.Id,
                    o.ClientId,
                    c.FullName AS ClientName,
                    o.TailorId,
                    t.FullName AS TailorName,
                    o.ModelId,
                    fm.Name AS ModelName,
                    fm.ModelNumber,
                    o.FabricId,
                    f.Name AS FabricName,
                    f.FabricNumber,
                    o.AcceptedAt,
                    o.CompletedAt,
                    o.Status,
                    o.TotalPrice,
                    fm.FabricConsumption
                FROM Orders o
                INNER JOIN Clients c ON c.Id = o.ClientId
                INNER JOIN Tailors t ON t.Id = o.TailorId
                INNER JOIN FashionModels fm ON fm.Id = o.ModelId
                INNER JOIN Fabrics f ON f.Id = o.FabricId
                ORDER BY o.AcceptedAt DESC";

            using (SqlConnection connection = _connectionFactory.CreateConnection())
            using (SqlCommand command = new SqlCommand(query, connection))
            {
                connection.Open();

                using (SqlDataReader reader = command.ExecuteReader())
                {
                    while (reader.Read())
                    {
                        orders.Add(MapOrder(reader));
                    }
                }
            }

            return orders;
        }

        public List<OrderDto> GetByTailorId(int tailorId)
        {
            var orders = new List<OrderDto>();

            string query = @"
        SELECT
            o.Id,
            o.ClientId,
            c.FullName AS ClientName,
            o.TailorId,
            t.FullName AS TailorName,
            o.ModelId,
            fm.Name AS ModelName,
            fm.ModelNumber,
            o.FabricId,
            f.Name AS FabricName,
            f.FabricNumber,
            o.AcceptedAt,
            o.CompletedAt,
            o.Status,
            o.TotalPrice,
            fm.FabricConsumption
        FROM Orders o
        INNER JOIN Clients c ON c.Id = o.ClientId
        INNER JOIN Tailors t ON t.Id = o.TailorId
        INNER JOIN FashionModels fm ON fm.Id = o.ModelId
        INNER JOIN Fabrics f ON f.Id = o.FabricId
        WHERE o.TailorId = @TailorId
        ORDER BY o.AcceptedAt DESC";

            using (SqlConnection connection = _connectionFactory.CreateConnection())
            using (SqlCommand command = new SqlCommand(query, connection))
            {
                command.Parameters.AddWithValue("@TailorId", tailorId);

                connection.Open();

                using (SqlDataReader reader = command.ExecuteReader())
                {
                    while (reader.Read())
                    {
                        orders.Add(MapOrder(reader));
                    }
                }
            }

            return orders;
        }

        public List<OrderDto> GetByClientId(int clientId)
        {
            var orders = new List<OrderDto>();

            string query = @"
        SELECT
            o.Id,
            o.ClientId,
            c.FullName AS ClientName,
            o.TailorId,
            t.FullName AS TailorName,
            o.ModelId,
            fm.Name AS ModelName,
            fm.ModelNumber,
            o.FabricId,
            f.Name AS FabricName,
            f.FabricNumber,
            o.AcceptedAt,
            o.CompletedAt,
            o.Status,
            o.TotalPrice,
            fm.FabricConsumption
        FROM Orders o
        INNER JOIN Clients c ON c.Id = o.ClientId
        INNER JOIN Tailors t ON t.Id = o.TailorId
        INNER JOIN FashionModels fm ON fm.Id = o.ModelId
        INNER JOIN Fabrics f ON f.Id = o.FabricId
        WHERE o.ClientId = @ClientId
        ORDER BY o.AcceptedAt DESC";

            using (SqlConnection connection = _connectionFactory.CreateConnection())
            using (SqlCommand command = new SqlCommand(query, connection))
            {
                command.Parameters.AddWithValue("@ClientId", clientId);

                connection.Open();

                using (SqlDataReader reader = command.ExecuteReader())
                {
                    while (reader.Read())
                    {
                        orders.Add(MapOrder(reader));
                    }
                }
            }

            return orders;
        }

        public List<ClientDto> GetClients()
        {
            var clients = new List<ClientDto>();

            string query = @"
                SELECT Id, UserId, FullName, Phone, Email
                FROM Clients
                ORDER BY FullName";

            using (SqlConnection connection = _connectionFactory.CreateConnection())
            using (SqlCommand command = new SqlCommand(query, connection))
            {
                connection.Open();

                using (SqlDataReader reader = command.ExecuteReader())
                {
                    while (reader.Read())
                    {
                        clients.Add(new ClientDto
                        {
                            Id = Convert.ToInt32(reader["Id"]),
                            UserId = Convert.ToInt32(reader["UserId"]),
                            FullName = reader["FullName"].ToString(),
                            Phone = reader["Phone"] == DBNull.Value ? string.Empty : reader["Phone"].ToString(),
                            Email = reader["Email"] == DBNull.Value ? string.Empty : reader["Email"].ToString()
                        });
                    }
                }
            }

            return clients;
        }

        public List<TailorDto> GetTailors()
        {
            var tailors = new List<TailorDto>();

            string query = @"
                SELECT Id, UserId, FullName, Phone, Specialization
                FROM Tailors
                ORDER BY FullName";

            using (SqlConnection connection = _connectionFactory.CreateConnection())
            using (SqlCommand command = new SqlCommand(query, connection))
            {
                connection.Open();

                using (SqlDataReader reader = command.ExecuteReader())
                {
                    while (reader.Read())
                    {
                        tailors.Add(new TailorDto
                        {
                            Id = Convert.ToInt32(reader["Id"]),
                            UserId = Convert.ToInt32(reader["UserId"]),
                            FullName = reader["FullName"].ToString(),
                            Phone = reader["Phone"] == DBNull.Value ? string.Empty : reader["Phone"].ToString(),
                            Specialization = reader["Specialization"] == DBNull.Value ? string.Empty : reader["Specialization"].ToString()
                        });
                    }
                }
            }

            return tailors;
        }

        public List<FashionModelDto> GetModels()
        {
            var models = new List<FashionModelDto>();

            string query = @"
                SELECT
                    fm.Id,
                    fm.ModelNumber,
                    fm.Name,
                    fm.RecommendedFabricId,
                    f.Name AS RecommendedFabricName,
                    fm.FabricConsumption,
                    fm.SewingPrice,
                    fm.TotalPrice,
                    fm.Description
                FROM FashionModels fm
                INNER JOIN Fabrics f ON f.Id = fm.RecommendedFabricId
                ORDER BY fm.Name";

            using (SqlConnection connection = _connectionFactory.CreateConnection())
            using (SqlCommand command = new SqlCommand(query, connection))
            {
                connection.Open();

                using (SqlDataReader reader = command.ExecuteReader())
                {
                    while (reader.Read())
                    {
                        models.Add(new FashionModelDto
                        {
                            Id = Convert.ToInt32(reader["Id"]),
                            ModelNumber = reader["ModelNumber"].ToString(),
                            Name = reader["Name"].ToString(),
                            RecommendedFabricId = Convert.ToInt32(reader["RecommendedFabricId"]),
                            RecommendedFabricName = reader["RecommendedFabricName"].ToString(),
                            FabricConsumption = Convert.ToDecimal(reader["FabricConsumption"]),
                            SewingPrice = Convert.ToDecimal(reader["SewingPrice"]),
                            TotalPrice = Convert.ToDecimal(reader["TotalPrice"]),
                            Description = reader["Description"] == DBNull.Value ? string.Empty : reader["Description"].ToString()
                        });
                    }
                }
            }

            return models;
        }

        public List<FabricDto> GetFabrics()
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

        public void Create(OrderDto order)
        {
            using (SqlConnection connection = _connectionFactory.CreateConnection())
            {
                connection.Open();

                SqlTransaction transaction = connection.BeginTransaction();

                try
                {
                    OrderCalculationData calculationData = GetCalculationData(
                        connection,
                        transaction,
                        order.ModelId,
                        order.FabricId);

                    if (calculationData.StockMeters < calculationData.FabricConsumption)
                    {
                        throw new Exception("На складі недостатньо тканини для виконання замовлення.");
                    }

                    decimal totalPrice =
                        calculationData.FabricConsumption * calculationData.PricePerMeter
                        + calculationData.SewingPrice;

                    string insertOrderQuery = @"
                        INSERT INTO Orders
                            (ClientId, TailorId, ModelId, FabricId, AcceptedAt, CompletedAt, Status, TotalPrice)
                        VALUES
                            (@ClientId, @TailorId, @ModelId, @FabricId, GETDATE(), NULL, 'Created', @TotalPrice);";

                    using (SqlCommand command = new SqlCommand(insertOrderQuery, connection, transaction))
                    {
                        command.Parameters.AddWithValue("@ClientId", order.ClientId);
                        command.Parameters.AddWithValue("@TailorId", order.TailorId);
                        command.Parameters.AddWithValue("@ModelId", order.ModelId);
                        command.Parameters.AddWithValue("@FabricId", order.FabricId);
                        command.Parameters.AddWithValue("@TotalPrice", totalPrice);

                        command.ExecuteNonQuery();
                    }

                    string updateStockQuery = @"
                        UPDATE FabricStock
                        SET 
                            TotalMeters = TotalMeters - @Quantity,
                            UpdatedAt = GETDATE()
                        WHERE FabricId = @FabricId;";

                    using (SqlCommand command = new SqlCommand(updateStockQuery, connection, transaction))
                    {
                        command.Parameters.AddWithValue("@FabricId", order.FabricId);
                        command.Parameters.AddWithValue("@Quantity", calculationData.FabricConsumption);

                        command.ExecuteNonQuery();
                    }

                    string insertTransactionQuery = @"
                        INSERT INTO StockTransactions
                            (FabricId, Quantity, TransactionType, Reason)
                        VALUES
                            (@FabricId, @Quantity, 'Outcome', N'Списання тканини при створенні замовлення');";

                    using (SqlCommand command = new SqlCommand(insertTransactionQuery, connection, transaction))
                    {
                        command.Parameters.AddWithValue("@FabricId", order.FabricId);
                        command.Parameters.AddWithValue("@Quantity", calculationData.FabricConsumption);

                        command.ExecuteNonQuery();
                    }

                    transaction.Commit();
                }
                catch
                {
                    transaction.Rollback();
                    throw;
                }
            }
        }

        public void StartOrder(int orderId)
        {
            string query = @"
        UPDATE Orders
        SET Status = 'InProgress'
        WHERE Id = @OrderId
          AND Status = 'Created'";

            using (SqlConnection connection = _connectionFactory.CreateConnection())
            using (SqlCommand command = new SqlCommand(query, connection))
            {
                command.Parameters.AddWithValue("@OrderId", orderId);

                connection.Open();
                command.ExecuteNonQuery();
            }
        }
        public void CompleteOrder(int orderId)
        {
            string query = @"
        UPDATE Orders
        SET 
            Status = 'Completed',
            CompletedAt = GETDATE()
        WHERE Id = @OrderId";

            using (SqlConnection connection = _connectionFactory.CreateConnection())
            using (SqlCommand command = new SqlCommand(query, connection))
            {
                command.Parameters.AddWithValue("@OrderId", orderId);

                connection.Open();
                command.ExecuteNonQuery();
            }
        }
        private OrderCalculationData GetCalculationData(
            SqlConnection connection,
            SqlTransaction transaction,
            int modelId,
            int fabricId)
        {
            string query = @"
                SELECT 
                    fm.FabricConsumption,
                    fm.SewingPrice,
                    f.PricePerMeter,
                    ISNULL(fs.TotalMeters, 0) AS StockMeters
                FROM FashionModels fm
                INNER JOIN Fabrics f ON f.Id = @FabricId
                LEFT JOIN FabricStock fs ON fs.FabricId = f.Id
                WHERE fm.Id = @ModelId";

            using (SqlCommand command = new SqlCommand(query, connection, transaction))
            {
                command.Parameters.AddWithValue("@ModelId", modelId);
                command.Parameters.AddWithValue("@FabricId", fabricId);

                using (SqlDataReader reader = command.ExecuteReader())
                {
                    if (reader.Read())
                    {
                        return new OrderCalculationData
                        {
                            FabricConsumption = Convert.ToDecimal(reader["FabricConsumption"]),
                            SewingPrice = Convert.ToDecimal(reader["SewingPrice"]),
                            PricePerMeter = Convert.ToDecimal(reader["PricePerMeter"]),
                            StockMeters = Convert.ToDecimal(reader["StockMeters"])
                        };
                    }
                }
            }

            throw new Exception("Не вдалося отримати дані для розрахунку замовлення.");
        }

        private OrderDto MapOrder(SqlDataReader reader)
        {
            return new OrderDto
            {
                Id = Convert.ToInt32(reader["Id"]),
                ClientId = Convert.ToInt32(reader["ClientId"]),
                ClientName = reader["ClientName"].ToString(),
                TailorId = Convert.ToInt32(reader["TailorId"]),
                TailorName = reader["TailorName"].ToString(),
                ModelId = Convert.ToInt32(reader["ModelId"]),
                ModelName = reader["ModelName"].ToString(),
                ModelNumber = reader["ModelNumber"].ToString(),
                FabricId = Convert.ToInt32(reader["FabricId"]),
                FabricName = reader["FabricName"].ToString(),
                FabricNumber = reader["FabricNumber"].ToString(),
                AcceptedAt = Convert.ToDateTime(reader["AcceptedAt"]),
                CompletedAt = reader["CompletedAt"] == DBNull.Value
                    ? (DateTime?)null
                    : Convert.ToDateTime(reader["CompletedAt"]),
                Status = reader["Status"].ToString(),
                TotalPrice = Convert.ToDecimal(reader["TotalPrice"]),
                FabricConsumption = Convert.ToDecimal(reader["FabricConsumption"])
            };
        }

        private class OrderCalculationData
        {
            public decimal FabricConsumption { get; set; }

            public decimal SewingPrice { get; set; }

            public decimal PricePerMeter { get; set; }

            public decimal StockMeters { get; set; }
        }
    }
}