using FashionAtelier.Shared.DTOs;
using FashionAtelier.Shared.Responses;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Data.SqlClient;

namespace FashionAtelier.Server.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class AnalyticsController : ControllerBase
    {
        private readonly IConfiguration _configuration;

        public AnalyticsController(IConfiguration configuration)
        {
            _configuration = configuration;
        }

        [HttpGet("summary")]
        public IActionResult GetSummary([FromQuery] DateTime dateFrom, [FromQuery] DateTime dateTo)
        {
            try
            {
                dateTo = dateTo.Date.AddDays(1).AddTicks(-1);

                AnalyticsSummaryDto summary = new AnalyticsSummaryDto();

                string connectionString = GetConnectionString();

                using (SqlConnection connection = new SqlConnection(connectionString))
                {
                    connection.Open();

                    string ordersQuery = @"
                        SELECT
                            COUNT(*) AS OrdersCount,
                            ISNULL(SUM(TotalPrice), 0) AS Revenue
                        FROM Orders
                        WHERE AcceptedAt BETWEEN @DateFrom AND @DateTo";

                    using (SqlCommand command = new SqlCommand(ordersQuery, connection))
                    {
                        command.Parameters.AddWithValue("@DateFrom", dateFrom.Date);
                        command.Parameters.AddWithValue("@DateTo", dateTo);

                        using (SqlDataReader reader = command.ExecuteReader())
                        {
                            if (reader.Read())
                            {
                                summary.OrdersCount = Convert.ToInt32(reader["OrdersCount"]);
                                summary.Revenue = Convert.ToDecimal(reader["Revenue"]);
                            }
                        }
                    }

                    summary.MostLoadedTailor = GetTopName(connection, @"
                        SELECT TOP 1 t.FullName
                        FROM Orders o
                        INNER JOIN Tailors t ON t.Id = o.TailorId
                        WHERE o.AcceptedAt BETWEEN @DateFrom AND @DateTo
                        GROUP BY t.FullName
                        ORDER BY COUNT(*) DESC", dateFrom.Date, dateTo);

                    summary.MostPopularModel = GetTopName(connection, @"
                        SELECT TOP 1 m.Name
                        FROM Orders o
                        INNER JOIN FashionModels m ON m.Id = o.ModelId
                        WHERE o.AcceptedAt BETWEEN @DateFrom AND @DateTo
                        GROUP BY m.Name
                        ORDER BY COUNT(*) DESC", dateFrom.Date, dateTo);

                    summary.MostPopularFabric = GetTopName(connection, @"
                        SELECT TOP 1 f.Name
                        FROM Orders o
                        INNER JOIN Fabrics f ON f.Id = o.FabricId
                        WHERE o.AcceptedAt BETWEEN @DateFrom AND @DateTo
                        GROUP BY f.Name
                        ORDER BY COUNT(*) DESC", dateFrom.Date, dateTo);

                    summary.TopManufacturer = GetTopName(connection, @"
                        SELECT TOP 1 mf.Name
                        FROM Orders o
                        INNER JOIN Fabrics f ON f.Id = o.FabricId
                        INNER JOIN Manufacturers mf ON mf.Id = f.ManufacturerId
                        WHERE o.AcceptedAt BETWEEN @DateFrom AND @DateTo
                        GROUP BY mf.Name
                        ORDER BY COUNT(*) DESC", dateFrom.Date, dateTo);
                }

                return Ok(ApiResponse<AnalyticsSummaryDto>.Ok(summary));
            }
            catch (Exception ex)
            {
                return StatusCode(500, new
                {
                    success = false,
                    message = "Помилка сервера під час завантаження зведеної аналітики.",
                    error = ex.Message,
                    innerError = ex.InnerException?.Message
                });
            }
        }

        [HttpGet("orders-by-clients")]
        public IActionResult GetOrdersByClients([FromQuery] DateTime dateFrom, [FromQuery] DateTime dateTo)
        {
            string query = @"
                SELECT
                    c.FullName AS Name,
                    COUNT(*) AS Count,
                    ISNULL(SUM(o.TotalPrice), 0) AS Amount
                FROM Orders o
                INNER JOIN Clients c ON c.Id = o.ClientId
                WHERE o.AcceptedAt BETWEEN @DateFrom AND @DateTo
                GROUP BY c.FullName
                ORDER BY Count DESC";

            return GetAnalyticsItems(query, dateFrom, dateTo, "Помилка сервера під час завантаження аналітики за клієнтами.");
        }

        [HttpGet("orders-by-tailors")]
        public IActionResult GetOrdersByTailors([FromQuery] DateTime dateFrom, [FromQuery] DateTime dateTo)
        {
            string query = @"
                SELECT
                    t.FullName AS Name,
                    COUNT(*) AS Count,
                    ISNULL(SUM(o.TotalPrice), 0) AS Amount
                FROM Orders o
                INNER JOIN Tailors t ON t.Id = o.TailorId
                WHERE o.AcceptedAt BETWEEN @DateFrom AND @DateTo
                GROUP BY t.FullName
                ORDER BY Count DESC";

            return GetAnalyticsItems(query, dateFrom, dateTo, "Помилка сервера під час завантаження аналітики за закрійниками.");
        }

        [HttpGet("popular-models")]
        public IActionResult GetPopularModels([FromQuery] DateTime dateFrom, [FromQuery] DateTime dateTo)
        {
            string query = @"
                SELECT
                    m.Name AS Name,
                    COUNT(*) AS Count,
                    ISNULL(SUM(o.TotalPrice), 0) AS Amount
                FROM Orders o
                INNER JOIN FashionModels m ON m.Id = o.ModelId
                WHERE o.AcceptedAt BETWEEN @DateFrom AND @DateTo
                GROUP BY m.Name
                ORDER BY Count DESC";

            return GetAnalyticsItems(query, dateFrom, dateTo, "Помилка сервера під час завантаження популярних моделей.");
        }

        [HttpGet("popular-fabrics")]
        public IActionResult GetPopularFabrics([FromQuery] DateTime dateFrom, [FromQuery] DateTime dateTo)
        {
            string query = @"
                SELECT
                    f.Name AS Name,
                    COUNT(*) AS Count,
                    ISNULL(SUM(o.TotalPrice), 0) AS Amount
                FROM Orders o
                INNER JOIN Fabrics f ON f.Id = o.FabricId
                WHERE o.AcceptedAt BETWEEN @DateFrom AND @DateTo
                GROUP BY f.Name
                ORDER BY Count DESC";

            return GetAnalyticsItems(query, dateFrom, dateTo, "Помилка сервера під час завантаження популярних тканин.");
        }

        [HttpGet("manufacturers")]
        public IActionResult GetManufacturersByFabricCount()
        {
            try
            {
                List<AnalyticsItemDto> items = new List<AnalyticsItemDto>();

                string connectionString = GetConnectionString();

                string query = @"
                    SELECT
                        m.Name AS Name,
                        COUNT(f.Id) AS Count,
                        0 AS Amount
                    FROM Manufacturers m
                    LEFT JOIN Fabrics f ON f.ManufacturerId = m.Id
                    GROUP BY m.Name
                    ORDER BY Count DESC";

                using (SqlConnection connection = new SqlConnection(connectionString))
                using (SqlCommand command = new SqlCommand(query, connection))
                {
                    connection.Open();

                    using (SqlDataReader reader = command.ExecuteReader())
                    {
                        while (reader.Read())
                        {
                            items.Add(new AnalyticsItemDto
                            {
                                Name = reader["Name"].ToString() ?? string.Empty,
                                Count = Convert.ToInt32(reader["Count"]),
                                Amount = Convert.ToDecimal(reader["Amount"])
                            });
                        }
                    }
                }

                return Ok(ApiResponse<List<AnalyticsItemDto>>.Ok(items));
            }
            catch (Exception ex)
            {
                return StatusCode(500, new
                {
                    success = false,
                    message = "Помилка сервера під час завантаження аналітики виробників.",
                    error = ex.Message,
                    innerError = ex.InnerException?.Message
                });
            }
        }

        private IActionResult GetAnalyticsItems(string query, DateTime dateFrom, DateTime dateTo, string errorMessage)
        {
            try
            {
                dateTo = dateTo.Date.AddDays(1).AddTicks(-1);

                List<AnalyticsItemDto> items = new List<AnalyticsItemDto>();

                string connectionString = GetConnectionString();

                using (SqlConnection connection = new SqlConnection(connectionString))
                using (SqlCommand command = new SqlCommand(query, connection))
                {
                    command.Parameters.AddWithValue("@DateFrom", dateFrom.Date);
                    command.Parameters.AddWithValue("@DateTo", dateTo);

                    connection.Open();

                    using (SqlDataReader reader = command.ExecuteReader())
                    {
                        while (reader.Read())
                        {
                            items.Add(new AnalyticsItemDto
                            {
                                Name = reader["Name"].ToString() ?? string.Empty,
                                Count = Convert.ToInt32(reader["Count"]),
                                Amount = Convert.ToDecimal(reader["Amount"])
                            });
                        }
                    }
                }

                return Ok(ApiResponse<List<AnalyticsItemDto>>.Ok(items));
            }
            catch (Exception ex)
            {
                return StatusCode(500, new
                {
                    success = false,
                    message = errorMessage,
                    error = ex.Message,
                    innerError = ex.InnerException?.Message
                });
            }
        }

        private string GetTopName(SqlConnection connection, string query, DateTime dateFrom, DateTime dateTo)
        {
            using (SqlCommand command = new SqlCommand(query, connection))
            {
                command.Parameters.AddWithValue("@DateFrom", dateFrom);
                command.Parameters.AddWithValue("@DateTo", dateTo);

                object result = command.ExecuteScalar();

                return result == null || result == DBNull.Value
                    ? string.Empty
                    : result.ToString() ?? string.Empty;
            }
        }

        private string GetConnectionString()
        {
            return _configuration.GetConnectionString("FashionAtelierDb")
                ?? throw new InvalidOperationException("Connection string 'FashionAtelierDb' not found.");
        }
    }
}