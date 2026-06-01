using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using FashionAtelier.Data.Database;
using FashionAtelier.Data.Interfaces;
using FashionAtelier.Shared.DTOs;

namespace FashionAtelier.Data.Repositories
{
    public class AnalyticsRepository : IAnalyticsRepository
    {
        private readonly DatabaseConnectionFactory _connectionFactory;

        public AnalyticsRepository()
        {
            _connectionFactory = new DatabaseConnectionFactory();
        }

        public AnalyticsSummaryDto GetSummary(DateTime dateFrom, DateTime dateTo)
        {
            var summary = new AnalyticsSummaryDto();

            string query = @"
                SELECT 
                    COUNT(*) AS OrdersCount,
                    ISNULL(SUM(TotalPrice), 0) AS Revenue
                FROM Orders
                WHERE AcceptedAt >= @DateFrom AND AcceptedAt < @DateTo;

                SELECT TOP 1 t.FullName
                FROM Orders o
                INNER JOIN Tailors t ON t.Id = o.TailorId
                WHERE o.AcceptedAt >= @DateFrom AND o.AcceptedAt < @DateTo
                GROUP BY t.FullName
                ORDER BY COUNT(*) DESC;

                SELECT TOP 1 fm.Name
                FROM Orders o
                INNER JOIN FashionModels fm ON fm.Id = o.ModelId
                WHERE o.AcceptedAt >= @DateFrom AND o.AcceptedAt < @DateTo
                GROUP BY fm.Name
                ORDER BY COUNT(*) DESC;

                SELECT TOP 1 f.Name
                FROM Orders o
                INNER JOIN Fabrics f ON f.Id = o.FabricId
                WHERE o.AcceptedAt >= @DateFrom AND o.AcceptedAt < @DateTo
                GROUP BY f.Name
                ORDER BY COUNT(*) DESC;

                SELECT TOP 1 m.Name
                FROM Fabrics f
                INNER JOIN Manufacturers m ON m.Id = f.ManufacturerId
                GROUP BY m.Name
                ORDER BY COUNT(*) DESC;";

            using (SqlConnection connection = _connectionFactory.CreateConnection())
            using (SqlCommand command = new SqlCommand(query, connection))
            {
                command.Parameters.AddWithValue("@DateFrom", dateFrom);
                command.Parameters.AddWithValue("@DateTo", dateTo.AddDays(1));

                connection.Open();

                using (SqlDataReader reader = command.ExecuteReader())
                {
                    if (reader.Read())
                    {
                        summary.OrdersCount = Convert.ToInt32(reader["OrdersCount"]);
                        summary.Revenue = Convert.ToDecimal(reader["Revenue"]);
                    }

                    if (reader.NextResult() && reader.Read())
                    {
                        summary.MostLoadedTailor = reader[0].ToString();
                    }

                    if (reader.NextResult() && reader.Read())
                    {
                        summary.MostPopularModel = reader[0].ToString();
                    }

                    if (reader.NextResult() && reader.Read())
                    {
                        summary.MostPopularFabric = reader[0].ToString();
                    }

                    if (reader.NextResult() && reader.Read())
                    {
                        summary.TopManufacturer = reader[0].ToString();
                    }
                }
            }

            return summary;
        }

        public List<AnalyticsItemDto> GetOrdersByClients(DateTime dateFrom, DateTime dateTo)
        {
            string query = @"
                SELECT 
                    c.FullName AS Name,
                    COUNT(*) AS Count,
                    ISNULL(SUM(o.TotalPrice), 0) AS Amount
                FROM Orders o
                INNER JOIN Clients c ON c.Id = o.ClientId
                WHERE o.AcceptedAt >= @DateFrom AND o.AcceptedAt < @DateTo
                GROUP BY c.FullName
                ORDER BY Count DESC";

            return ExecuteAnalyticsList(query, dateFrom, dateTo);
        }

        public List<AnalyticsItemDto> GetOrdersByTailors(DateTime dateFrom, DateTime dateTo)
        {
            string query = @"
                SELECT 
                    t.FullName AS Name,
                    COUNT(*) AS Count,
                    ISNULL(SUM(o.TotalPrice), 0) AS Amount
                FROM Orders o
                INNER JOIN Tailors t ON t.Id = o.TailorId
                WHERE o.AcceptedAt >= @DateFrom AND o.AcceptedAt < @DateTo
                GROUP BY t.FullName
                ORDER BY Count DESC";

            return ExecuteAnalyticsList(query, dateFrom, dateTo);
        }

        public List<AnalyticsItemDto> GetPopularModels(DateTime dateFrom, DateTime dateTo)
        {
            string query = @"
                SELECT 
                    fm.Name AS Name,
                    COUNT(*) AS Count,
                    ISNULL(SUM(o.TotalPrice), 0) AS Amount
                FROM Orders o
                INNER JOIN FashionModels fm ON fm.Id = o.ModelId
                WHERE o.AcceptedAt >= @DateFrom AND o.AcceptedAt < @DateTo
                GROUP BY fm.Name
                ORDER BY Count DESC";

            return ExecuteAnalyticsList(query, dateFrom, dateTo);
        }

        public List<AnalyticsItemDto> GetPopularFabrics(DateTime dateFrom, DateTime dateTo)
        {
            string query = @"
                SELECT 
                    f.Name AS Name,
                    COUNT(*) AS Count,
                    ISNULL(SUM(o.TotalPrice), 0) AS Amount
                FROM Orders o
                INNER JOIN Fabrics f ON f.Id = o.FabricId
                WHERE o.AcceptedAt >= @DateFrom AND o.AcceptedAt < @DateTo
                GROUP BY f.Name
                ORDER BY Count DESC";

            return ExecuteAnalyticsList(query, dateFrom, dateTo);
        }

        public List<AnalyticsItemDto> GetManufacturersByFabricCount()
        {
            var items = new List<AnalyticsItemDto>();

            string query = @"
                SELECT 
                    m.Name AS Name,
                    COUNT(f.Id) AS Count,
                    0 AS Amount
                FROM Manufacturers m
                LEFT JOIN Fabrics f ON f.ManufacturerId = m.Id
                GROUP BY m.Name
                ORDER BY Count DESC";

            using (SqlConnection connection = _connectionFactory.CreateConnection())
            using (SqlCommand command = new SqlCommand(query, connection))
            {
                connection.Open();

                using (SqlDataReader reader = command.ExecuteReader())
                {
                    while (reader.Read())
                    {
                        items.Add(MapAnalyticsItem(reader));
                    }
                }
            }

            return items;
        }

        public List<AnalyticsItemDto> GetRevenueByModels(DateTime dateFrom, DateTime dateTo)
        {
            string query = @"
                SELECT 
                    fm.Name AS Name,
                    COUNT(*) AS Count,
                    ISNULL(SUM(o.TotalPrice), 0) AS Amount
                FROM Orders o
                INNER JOIN FashionModels fm ON fm.Id = o.ModelId
                WHERE o.AcceptedAt >= @DateFrom AND o.AcceptedAt < @DateTo
                GROUP BY fm.Name
                ORDER BY Amount DESC";

            return ExecuteAnalyticsList(query, dateFrom, dateTo);
        }

        private List<AnalyticsItemDto> ExecuteAnalyticsList(string query, DateTime dateFrom, DateTime dateTo)
        {
            var items = new List<AnalyticsItemDto>();

            using (SqlConnection connection = _connectionFactory.CreateConnection())
            using (SqlCommand command = new SqlCommand(query, connection))
            {
                command.Parameters.AddWithValue("@DateFrom", dateFrom);
                command.Parameters.AddWithValue("@DateTo", dateTo.AddDays(1));

                connection.Open();

                using (SqlDataReader reader = command.ExecuteReader())
                {
                    while (reader.Read())
                    {
                        items.Add(MapAnalyticsItem(reader));
                    }
                }
            }

            return items;
        }

        private AnalyticsItemDto MapAnalyticsItem(SqlDataReader reader)
        {
            return new AnalyticsItemDto
            {
                Name = reader["Name"].ToString(),
                Count = Convert.ToInt32(reader["Count"]),
                Amount = Convert.ToDecimal(reader["Amount"])
            };
        }
    }
}