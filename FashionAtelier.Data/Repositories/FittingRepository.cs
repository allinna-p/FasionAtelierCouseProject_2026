using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using FashionAtelier.Data.Database;
using FashionAtelier.Data.Interfaces;
using FashionAtelier.Shared.DTOs;

namespace FashionAtelier.Data.Repositories
{
    public class FittingRepository : IFittingRepository
    {
        private readonly DatabaseConnectionFactory _connectionFactory;

        public FittingRepository()
        {
            _connectionFactory = new DatabaseConnectionFactory();
        }

        public List<FittingDto> GetByOrderId(int orderId)
        {
            var fittings = new List<FittingDto>();

            string query = @"
                SELECT 
                    fit.Id,
                    fit.OrderId,
                    fit.FittingNumber,
                    fit.FittingDate,
                    fit.Notes,
                    c.FullName AS ClientName,
                    fm.Name AS ModelName
                FROM Fittings fit
                INNER JOIN Orders o ON o.Id = fit.OrderId
                INNER JOIN Clients c ON c.Id = o.ClientId
                INNER JOIN FashionModels fm ON fm.Id = o.ModelId
                WHERE fit.OrderId = @OrderId
                ORDER BY fit.FittingNumber";

            using (SqlConnection connection = _connectionFactory.CreateConnection())
            using (SqlCommand command = new SqlCommand(query, connection))
            {
                command.Parameters.AddWithValue("@OrderId", orderId);

                connection.Open();

                using (SqlDataReader reader = command.ExecuteReader())
                {
                    while (reader.Read())
                    {
                        fittings.Add(new FittingDto
                        {
                            Id = Convert.ToInt32(reader["Id"]),
                            OrderId = Convert.ToInt32(reader["OrderId"]),
                            FittingNumber = Convert.ToInt32(reader["FittingNumber"]),
                            FittingDate = Convert.ToDateTime(reader["FittingDate"]),
                            Notes = reader["Notes"] == DBNull.Value ? string.Empty : reader["Notes"].ToString(),
                            ClientName = reader["ClientName"].ToString(),
                            ModelName = reader["ModelName"].ToString()
                        });
                    }
                }
            }

            return fittings;
        }

        public int GetFittingCountByOrderId(int orderId)
        {
            string query = @"
                SELECT COUNT(*)
                FROM Fittings
                WHERE OrderId = @OrderId";

            using (SqlConnection connection = _connectionFactory.CreateConnection())
            using (SqlCommand command = new SqlCommand(query, connection))
            {
                command.Parameters.AddWithValue("@OrderId", orderId);

                connection.Open();

                return Convert.ToInt32(command.ExecuteScalar());
            }
        }

        public void Add(FittingDto fitting)
        {
            string query = @"
                INSERT INTO Fittings
                    (OrderId, FittingNumber, FittingDate, Notes)
                VALUES
                    (@OrderId, @FittingNumber, @FittingDate, @Notes)";

            using (SqlConnection connection = _connectionFactory.CreateConnection())
            using (SqlCommand command = new SqlCommand(query, connection))
            {
                command.Parameters.AddWithValue("@OrderId", fitting.OrderId);
                command.Parameters.AddWithValue("@FittingNumber", fitting.FittingNumber);
                command.Parameters.AddWithValue("@FittingDate", fitting.FittingDate);
                command.Parameters.AddWithValue(
                    "@Notes",
                    string.IsNullOrWhiteSpace(fitting.Notes)
                        ? (object)DBNull.Value
                        : fitting.Notes);

                connection.Open();
                command.ExecuteNonQuery();
            }
        }
    }
} 