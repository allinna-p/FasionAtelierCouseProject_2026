using Microsoft.AspNetCore.Mvc;
using Microsoft.Data.SqlClient;
using FashionAtelier.Shared.DTOs;
using FashionAtelier.Shared.Responses;
using FashionAtelier.Server.Models;

namespace FashionAtelier.Server.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class TailorController : ControllerBase
    {
        private readonly IConfiguration _configuration;

        public TailorController(IConfiguration configuration)
        {
            _configuration = configuration;
        }

        [HttpGet("orders/{tailorId}")]
        public IActionResult GetOrdersByTailorId(int tailorId)
        {
            try
            {
                string connectionString = GetConnectionString();

                List<OrderDto> orders = new List<OrderDto>();

                string query = @"
                    SELECT
                        o.Id,
                        o.ClientId,
                        c.FullName AS ClientName,
                        o.TailorId,
                        t.FullName AS TailorName,
                        o.ModelId,
                        m.Name AS ModelName,
                        m.ModelNumber,
                        o.FabricId,
                        f.Name AS FabricName,
                        f.FabricNumber,
                        o.AcceptedAt,
                        o.CompletedAt,
                        o.Status,
                        o.TotalPrice,
                        m.FabricConsumption
                    FROM Orders o
                    INNER JOIN Clients c ON c.Id = o.ClientId
                    INNER JOIN Tailors t ON t.Id = o.TailorId
                    INNER JOIN FashionModels m ON m.Id = o.ModelId
                    INNER JOIN Fabrics f ON f.Id = o.FabricId
                    WHERE o.TailorId = @TailorId
                    ORDER BY o.Id DESC";

                using (SqlConnection connection = new SqlConnection(connectionString))
                using (SqlCommand command = new SqlCommand(query, connection))
                {
                    command.Parameters.AddWithValue("@TailorId", tailorId);

                    connection.Open();

                    using (SqlDataReader reader = command.ExecuteReader())
                    {
                        while (reader.Read())
                        {
                            orders.Add(new OrderDto
                            {
                                Id = Convert.ToInt32(reader["Id"]),
                                ClientId = Convert.ToInt32(reader["ClientId"]),
                                ClientName = reader["ClientName"].ToString() ?? "",
                                TailorId = Convert.ToInt32(reader["TailorId"]),
                                TailorName = reader["TailorName"].ToString() ?? "",
                                ModelId = Convert.ToInt32(reader["ModelId"]),
                                ModelName = reader["ModelName"].ToString() ?? "",
                                ModelNumber = reader["ModelNumber"].ToString() ?? "",
                                FabricId = Convert.ToInt32(reader["FabricId"]),
                                FabricName = reader["FabricName"].ToString() ?? "",
                                FabricNumber = reader["FabricNumber"].ToString() ?? "",
                                AcceptedAt = Convert.ToDateTime(reader["AcceptedAt"]),
                                CompletedAt = reader["CompletedAt"] == DBNull.Value
                                    ? null
                                    : Convert.ToDateTime(reader["CompletedAt"]),
                                Status = reader["Status"].ToString() ?? "",
                                TotalPrice = Convert.ToDecimal(reader["TotalPrice"]),
                                FabricConsumption = Convert.ToDecimal(reader["FabricConsumption"])
                            });
                        }
                    }
                }

                return Ok(ApiResponse<List<OrderDto>>.Ok(orders));
            }
            catch (Exception ex)
            {
                return StatusCode(500, new
                {
                    success = false,
                    message = "Помилка сервера під час завантаження замовлень закрійника.",
                    error = ex.Message,
                    innerError = ex.InnerException?.Message
                });
            }
        }

        [HttpPut("orders/{orderId}/start")]
        public IActionResult StartOrder(int orderId)
        {
            try
            {
                string connectionString = GetConnectionString();

                string query = @"
                    UPDATE Orders
                    SET Status = 'InProgress'
                    WHERE Id = @OrderId
                      AND Status = 'Created'";

                int affectedRows;

                using (SqlConnection connection = new SqlConnection(connectionString))
                using (SqlCommand command = new SqlCommand(query, connection))
                {
                    command.Parameters.AddWithValue("@OrderId", orderId);

                    connection.Open();
                    affectedRows = command.ExecuteNonQuery();
                }

                if (affectedRows == 0)
                {
                    return BadRequest(ApiResponse<string>.Fail(
                        "Замовлення не знайдено або його вже не можна взяти в роботу."));
                }

                return Ok(ApiResponse<string>.Ok(
                    "Замовлення взято в роботу.",
                    "Замовлення взято в роботу."));
            }
            catch (Exception ex)
            {
                return StatusCode(500, new
                {
                    success = false,
                    message = "Помилка сервера під час зміни статусу замовлення.",
                    error = ex.Message,
                    innerError = ex.InnerException?.Message
                });
            }
        }

        [HttpPut("orders/{orderId}/complete")]
        public IActionResult CompleteOrder(int orderId)
        {
            try
            {
                string connectionString = GetConnectionString();

                string query = @"
                    UPDATE Orders
                    SET 
                        Status = 'Completed',
                        CompletedAt = GETDATE()
                    WHERE Id = @OrderId
                      AND Status = 'InProgress'";

                int affectedRows;

                using (SqlConnection connection = new SqlConnection(connectionString))
                using (SqlCommand command = new SqlCommand(query, connection))
                {
                    command.Parameters.AddWithValue("@OrderId", orderId);

                    connection.Open();
                    affectedRows = command.ExecuteNonQuery();
                }

                if (affectedRows == 0)
                {
                    return BadRequest(ApiResponse<string>.Fail(
                        "Замовлення не знайдено або його не можна позначити виконаним."));
                }

                return Ok(ApiResponse<string>.Ok(
                    "Замовлення позначено виконаним.",
                    "Замовлення позначено виконаним."));
            }
            catch (Exception ex)
            {
                return StatusCode(500, new
                {
                    success = false,
                    message = "Помилка сервера під час завершення замовлення.",
                    error = ex.Message,
                    innerError = ex.InnerException?.Message
                });
            }
        }

        [HttpGet("fittings/{orderId}")]
        public IActionResult GetFittingsByOrderId(int orderId)
        {
            try
            {
                string connectionString = GetConnectionString();

                List<FittingDto> fittings = new List<FittingDto>();

                string query = @"
            SELECT
                fit.Id,
                fit.OrderId,
                fit.FittingNumber,
                fit.FittingDate,
                fit.Notes,
                c.FullName AS ClientName,
                m.Name AS ModelName
            FROM Fittings fit
            INNER JOIN Orders o ON o.Id = fit.OrderId
            INNER JOIN Clients c ON c.Id = o.ClientId
            INNER JOIN FashionModels m ON m.Id = o.ModelId
            WHERE fit.OrderId = @OrderId
            ORDER BY fit.FittingNumber";

                using (SqlConnection connection = new SqlConnection(connectionString))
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
                                Notes = reader["Notes"].ToString() ?? "",
                                ClientName = reader["ClientName"].ToString() ?? "",
                                ModelName = reader["ModelName"].ToString() ?? ""
                            });
                        }
                    }
                }

                return Ok(ApiResponse<List<FittingDto>>.Ok(fittings));
            }
            catch (Exception ex)
            {
                return StatusCode(500, new
                {
                    success = false,
                    message = "Помилка сервера під час завантаження примірок.",
                    error = ex.Message,
                    innerError = ex.InnerException?.Message
                });
            }
        }

        [HttpPost("fittings")]
        public IActionResult CreateFitting([FromBody] CreateFittingRequest request)
        {
            if (request == null || request.OrderId <= 0)
            {
                return BadRequest(ApiResponse<string>.Fail("Некоректні дані примірки."));
            }

            try
            {
                string connectionString = GetConnectionString();

                using (SqlConnection connection = new SqlConnection(connectionString))
                {
                    connection.Open();

                    using (SqlTransaction transaction = connection.BeginTransaction())
                    {
                        try
                        {
                            string checkOrderQuery = @"
                        SELECT COUNT(*)
                        FROM Orders
                        WHERE Id = @OrderId
                          AND Status = 'InProgress'";

                            using (SqlCommand checkOrderCommand = new SqlCommand(checkOrderQuery, connection, transaction))
                            {
                                checkOrderCommand.Parameters.AddWithValue("@OrderId", request.OrderId);

                                int orderExists = Convert.ToInt32(checkOrderCommand.ExecuteScalar());

                                if (orderExists == 0)
                                {
                                    transaction.Rollback();

                                    return BadRequest(ApiResponse<string>.Fail(
                                        "Примірку можна додати тільки для замовлення в роботі."));
                                }
                            }

                            string countQuery = @"
                        SELECT COUNT(*)
                        FROM Fittings
                        WHERE OrderId = @OrderId";

                            int fittingsCount;

                            using (SqlCommand countCommand = new SqlCommand(countQuery, connection, transaction))
                            {
                                countCommand.Parameters.AddWithValue("@OrderId", request.OrderId);
                                fittingsCount = Convert.ToInt32(countCommand.ExecuteScalar());
                            }

                            if (fittingsCount >= 3)
                            {
                                transaction.Rollback();

                                return BadRequest(ApiResponse<string>.Fail(
                                    "Для одного замовлення дозволено не більше 3 примірок."));
                            }

                            int fittingNumber = fittingsCount + 1;

                            string insertQuery = @"
                        INSERT INTO Fittings (OrderId, FittingNumber, FittingDate, Notes)
                        VALUES (@OrderId, @FittingNumber, @FittingDate, @Notes);

                        SELECT CAST(SCOPE_IDENTITY() AS int);";

                            int newFittingId;

                            using (SqlCommand insertCommand = new SqlCommand(insertQuery, connection, transaction))
                            {
                                insertCommand.Parameters.AddWithValue("@OrderId", request.OrderId);
                                insertCommand.Parameters.AddWithValue("@FittingNumber", fittingNumber);
                                insertCommand.Parameters.AddWithValue("@FittingDate", request.FittingDate);
                                insertCommand.Parameters.AddWithValue("@Notes", request.Notes ?? "");

                                newFittingId = Convert.ToInt32(insertCommand.ExecuteScalar());
                            }

                            transaction.Commit();

                            return Ok(ApiResponse<string>.Ok(
                                $"Примірку №{fittingNumber} успішно додано.",
                                $"Примірку №{fittingNumber} успішно додано."));
                        }
                        catch
                        {
                            transaction.Rollback();
                            throw;
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                return StatusCode(500, new
                {
                    success = false,
                    message = "Помилка сервера під час додавання примірки.",
                    error = ex.Message,
                    innerError = ex.InnerException?.Message
                });
            }
        }

        private string GetConnectionString()
        {
            return _configuration.GetConnectionString("FashionAtelierDb")
                ?? throw new InvalidOperationException("Connection string 'FashionAtelierDb' not found.");
        }
    }
}