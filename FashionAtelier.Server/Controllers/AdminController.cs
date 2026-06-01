using FashionAtelier.Shared.DTOs;
using FashionAtelier.Shared.Responses;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Data.SqlClient;
using FashionAtelier.Server.Models;

namespace FashionAtelier.Server.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class AdminController : ControllerBase
    {
        private readonly IConfiguration _configuration;

        public AdminController(IConfiguration configuration)
        {
            _configuration = configuration;
        }

        [HttpGet("orders")]
        public IActionResult GetAllOrders()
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
                        m.FabricConsumption AS FabricConsumption
                    FROM Orders o
                    INNER JOIN Clients c ON c.Id = o.ClientId
                    INNER JOIN Tailors t ON t.Id = o.TailorId
                    INNER JOIN FashionModels m ON m.Id = o.ModelId
                    INNER JOIN Fabrics f ON f.Id = o.FabricId
                    ORDER BY o.Id DESC";

                using (SqlConnection connection = new SqlConnection(connectionString))
                using (SqlCommand command = new SqlCommand(query, connection))
                {
                    connection.Open();

                    using (SqlDataReader reader = command.ExecuteReader())
                    {
                        while (reader.Read())
                        {
                            orders.Add(new OrderDto
                            {
                                Id = Convert.ToInt32(reader["Id"]),

                                ClientId = Convert.ToInt32(reader["ClientId"]),
                                ClientName = reader["ClientName"].ToString() ?? string.Empty,

                                TailorId = Convert.ToInt32(reader["TailorId"]),
                                TailorName = reader["TailorName"].ToString() ?? string.Empty,

                                ModelId = Convert.ToInt32(reader["ModelId"]),
                                ModelName = reader["ModelName"].ToString() ?? string.Empty,
                                ModelNumber = reader["ModelNumber"].ToString() ?? string.Empty,

                                FabricId = Convert.ToInt32(reader["FabricId"]),
                                FabricName = reader["FabricName"].ToString() ?? string.Empty,
                                FabricNumber = reader["FabricNumber"].ToString() ?? string.Empty,

                                AcceptedAt = Convert.ToDateTime(reader["AcceptedAt"]),

                                CompletedAt = reader["CompletedAt"] == DBNull.Value
                                    ? null
                                    : Convert.ToDateTime(reader["CompletedAt"]),

                                Status = reader["Status"].ToString() ?? string.Empty,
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
                    message = "Помилка сервера під час завантаження всіх замовлень.",
                    error = ex.Message,
                    innerError = ex.InnerException?.Message
                });
            }
        }


        [HttpPost("orders")]
        public IActionResult CreateOrder([FromBody] CreateOrderRequest request)
        {
            if (request == null ||
                request.ClientId <= 0 ||
                request.TailorId <= 0 ||
                request.ModelId <= 0 ||
                request.FabricId <= 0)
            {
                return BadRequest(ApiResponse<string>.Fail("Некоректні дані замовлення."));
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
                            decimal fabricConsumption;
                            decimal sewingPrice;

                            string modelQuery = @"
                        SELECT FabricConsumption, SewingPrice
                        FROM FashionModels
                        WHERE Id = @ModelId";

                            using (SqlCommand modelCommand = new SqlCommand(modelQuery, connection, transaction))
                            {
                                modelCommand.Parameters.AddWithValue("@ModelId", request.ModelId);

                                using (SqlDataReader reader = modelCommand.ExecuteReader())
                                {
                                    if (!reader.Read())
                                    {
                                        transaction.Rollback();
                                        return BadRequest(ApiResponse<string>.Fail("Обрану модель не знайдено."));
                                    }

                                    fabricConsumption = Convert.ToDecimal(reader["FabricConsumption"]);
                                    sewingPrice = Convert.ToDecimal(reader["SewingPrice"]);
                                }
                            }

                            decimal fabricPricePerMeter;

                            string fabricQuery = @"
                        SELECT PricePerMeter
                        FROM Fabrics
                        WHERE Id = @FabricId";

                            using (SqlCommand fabricCommand = new SqlCommand(fabricQuery, connection, transaction))
                            {
                                fabricCommand.Parameters.AddWithValue("@FabricId", request.FabricId);

                                using (SqlDataReader reader = fabricCommand.ExecuteReader())
                                {
                                    if (!reader.Read())
                                    {
                                        transaction.Rollback();
                                        return BadRequest(ApiResponse<string>.Fail("Обрану тканину не знайдено."));
                                    }

                                    fabricPricePerMeter = Convert.ToDecimal(reader["PricePerMeter"]);
                                }
                            }

                            string checkClientQuery = @"
                        SELECT COUNT(*)
                        FROM Clients
                        WHERE Id = @ClientId";

                            using (SqlCommand checkClientCommand = new SqlCommand(checkClientQuery, connection, transaction))
                            {
                                checkClientCommand.Parameters.AddWithValue("@ClientId", request.ClientId);

                                int clientExists = Convert.ToInt32(checkClientCommand.ExecuteScalar());

                                if (clientExists == 0)
                                {
                                    transaction.Rollback();
                                    return BadRequest(ApiResponse<string>.Fail("Клієнта не знайдено."));
                                }
                            }

                            string checkTailorQuery = @"
                        SELECT COUNT(*)
                        FROM Tailors
                        WHERE Id = @TailorId";

                            using (SqlCommand checkTailorCommand = new SqlCommand(checkTailorQuery, connection, transaction))
                            {
                                checkTailorCommand.Parameters.AddWithValue("@TailorId", request.TailorId);

                                int tailorExists = Convert.ToInt32(checkTailorCommand.ExecuteScalar());

                                if (tailorExists == 0)
                                {
                                    transaction.Rollback();
                                    return BadRequest(ApiResponse<string>.Fail("Закрійника не знайдено."));
                                }
                            }

                            decimal totalPrice = sewingPrice + fabricPricePerMeter * fabricConsumption;

                            DateTime acceptedAt = request.AcceptedAt == default
                                ? DateTime.Now
                                : request.AcceptedAt;

                            string insertOrderQuery = @"
                        INSERT INTO Orders
                            (ClientId, TailorId, ModelId, FabricId, AcceptedAt, CompletedAt, Status, TotalPrice)
                        VALUES
                            (@ClientId, @TailorId, @ModelId, @FabricId, @AcceptedAt, NULL, 'Created', @TotalPrice);

                        SELECT CAST(SCOPE_IDENTITY() AS int);";

                            int newOrderId;

                            using (SqlCommand insertOrderCommand = new SqlCommand(insertOrderQuery, connection, transaction))
                            {
                                insertOrderCommand.Parameters.AddWithValue("@ClientId", request.ClientId);
                                insertOrderCommand.Parameters.AddWithValue("@TailorId", request.TailorId);
                                insertOrderCommand.Parameters.AddWithValue("@ModelId", request.ModelId);
                                insertOrderCommand.Parameters.AddWithValue("@FabricId", request.FabricId);
                                insertOrderCommand.Parameters.AddWithValue("@AcceptedAt", acceptedAt);
                                insertOrderCommand.Parameters.AddWithValue("@TotalPrice", totalPrice);

                                newOrderId = Convert.ToInt32(insertOrderCommand.ExecuteScalar());
                            }

                            

                            transaction.Commit();

                            return Ok(new
                            {
                                success = true,
                                message = "Замовлення успішно створено.",
                                orderId = newOrderId,
                                totalPrice = totalPrice,
                                fabricConsumption = fabricConsumption
                            });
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
                    message = "Помилка сервера під час створення замовлення.",
                    error = ex.Message,
                    innerError = ex.InnerException?.Message
                });
            }
        }

        [HttpGet("clients")]
        public IActionResult GetClients()
        {
            try
            {
                string connectionString = GetConnectionString();

                List<AdminClientItem> clients = new List<AdminClientItem>();

                string query = @"
            SELECT Id, FullName, Phone, Email
            FROM Clients
            ORDER BY FullName";

                using (SqlConnection connection = new SqlConnection(connectionString))
                using (SqlCommand command = new SqlCommand(query, connection))
                {
                    connection.Open();

                    using (SqlDataReader reader = command.ExecuteReader())
                    {
                        while (reader.Read())
                        {
                            clients.Add(new AdminClientItem
                            {
                                Id = Convert.ToInt32(reader["Id"]),
                                FullName = reader["FullName"].ToString() ?? string.Empty,
                                Phone = reader["Phone"].ToString() ?? string.Empty,
                                Email = reader["Email"].ToString() ?? string.Empty
                            });
                        }
                    }
                }

                return Ok(ApiResponse<List<AdminClientItem>>.Ok(clients));
            }
            catch (Exception ex)
            {
                return StatusCode(500, new
                {
                    success = false,
                    message = "Помилка сервера під час завантаження клієнтів.",
                    error = ex.Message,
                    innerError = ex.InnerException?.Message
                });
            }
        }

        [HttpGet("tailors")]
        public IActionResult GetTailors()
        {
            try
            {
                string connectionString = GetConnectionString();

                List<AdminTailorItem> tailors = new List<AdminTailorItem>();

                string query = @"
            SELECT Id, FullName
            FROM Tailors
            ORDER BY FullName";

                using (SqlConnection connection = new SqlConnection(connectionString))
                using (SqlCommand command = new SqlCommand(query, connection))
                {
                    connection.Open();

                    using (SqlDataReader reader = command.ExecuteReader())
                    {
                        while (reader.Read())
                        {
                            tailors.Add(new AdminTailorItem
                            {
                                Id = Convert.ToInt32(reader["Id"]),
                                FullName = reader["FullName"].ToString() ?? string.Empty
                            });
                        }
                    }
                }

                return Ok(ApiResponse<List<AdminTailorItem>>.Ok(tailors));
            }
            catch (Exception ex)
            {
                return StatusCode(500, new
                {
                    success = false,
                    message = "Помилка сервера під час завантаження закрійників.",
                    error = ex.Message,
                    innerError = ex.InnerException?.Message
                });
            }
        }

        [HttpGet("models")]
        public IActionResult GetModels()
        {
            try
            {
                string connectionString = GetConnectionString();

                List<AdminModelItem> models = new List<AdminModelItem>();

                string query = @"
            SELECT Id, ModelNumber, Name, FabricConsumption, SewingPrice
            FROM FashionModels
            ORDER BY ModelNumber";

                using (SqlConnection connection = new SqlConnection(connectionString))
                using (SqlCommand command = new SqlCommand(query, connection))
                {
                    connection.Open();

                    using (SqlDataReader reader = command.ExecuteReader())
                    {
                        while (reader.Read())
                        {
                            models.Add(new AdminModelItem
                            {
                                Id = Convert.ToInt32(reader["Id"]),
                                ModelNumber = reader["ModelNumber"].ToString() ?? string.Empty,
                                Name = reader["Name"].ToString() ?? string.Empty,
                                FabricConsumption = Convert.ToDecimal(reader["FabricConsumption"]),
                                SewingPrice = Convert.ToDecimal(reader["SewingPrice"])
                            });
                        }
                    }
                }

                return Ok(ApiResponse<List<AdminModelItem>>.Ok(models));
            }
            catch (Exception ex)
            {
                return StatusCode(500, new
                {
                    success = false,
                    message = "Помилка сервера під час завантаження моделей.",
                    error = ex.Message,
                    innerError = ex.InnerException?.Message
                });
            }
        }

        [HttpGet("fabrics")]
        public IActionResult GetFabrics()
        {
            try
            {
                string connectionString = GetConnectionString();

                List<AdminFabricItem> fabrics = new List<AdminFabricItem>();

                string query = @"
            SELECT Id, FabricNumber, Name, Width, PricePerMeter, Color
            FROM Fabrics
            ORDER BY FabricNumber";

                using (SqlConnection connection = new SqlConnection(connectionString))
                using (SqlCommand command = new SqlCommand(query, connection))
                {
                    connection.Open();

                    using (SqlDataReader reader = command.ExecuteReader())
                    {
                        while (reader.Read())
                        {
                            fabrics.Add(new AdminFabricItem
                            {
                                Id = Convert.ToInt32(reader["Id"]),
                                FabricNumber = reader["FabricNumber"].ToString() ?? string.Empty,
                                Name = reader["Name"].ToString() ?? string.Empty,
                                Width = Convert.ToDecimal(reader["Width"]),
                                PricePerMeter = Convert.ToDecimal(reader["PricePerMeter"]),
                                Color = reader["Color"].ToString() ?? string.Empty
                            });
                        }
                    }
                }

                return Ok(ApiResponse<List<AdminFabricItem>>.Ok(fabrics));
            }
            catch (Exception ex)
            {
                return StatusCode(500, new
                {
                    success = false,
                    message = "Помилка сервера під час завантаження тканин.",
                    error = ex.Message,
                    innerError = ex.InnerException?.Message
                });
            }
        }

        [HttpGet("models/catalog")]
        public IActionResult GetModelCatalog()
        {
            try
            {
                string connectionString = GetConnectionString();

                List<AdminModelCatalogItem> models = new List<AdminModelCatalogItem>();

                string query = @"
            SELECT
                m.Id,
                m.ModelNumber,
                m.Name,
                m.RecommendedFabricId,
                f.Name AS RecommendedFabricName,
                m.FabricConsumption,
                m.SewingPrice,
                m.Description,
                (m.SewingPrice + f.PricePerMeter * m.FabricConsumption) AS TotalPrice
            FROM FashionModels m
            LEFT JOIN Fabrics f ON f.Id = m.RecommendedFabricId
            ORDER BY m.ModelNumber";

                using (SqlConnection connection = new SqlConnection(connectionString))
                using (SqlCommand command = new SqlCommand(query, connection))
                {
                    connection.Open();

                    using (SqlDataReader reader = command.ExecuteReader())
                    {
                        while (reader.Read())
                        {
                            models.Add(new AdminModelCatalogItem
                            {
                                Id = Convert.ToInt32(reader["Id"]),
                                ModelNumber = reader["ModelNumber"].ToString() ?? string.Empty,
                                Name = reader["Name"].ToString() ?? string.Empty,

                                RecommendedFabricId = reader["RecommendedFabricId"] == DBNull.Value
                                    ? 0
                                    : Convert.ToInt32(reader["RecommendedFabricId"]),

                                RecommendedFabricName = reader["RecommendedFabricName"].ToString() ?? string.Empty,

                                FabricConsumption = Convert.ToDecimal(reader["FabricConsumption"]),
                                SewingPrice = Convert.ToDecimal(reader["SewingPrice"]),
                                TotalPrice = Convert.ToDecimal(reader["TotalPrice"]),

                                Description = reader["Description"].ToString() ?? string.Empty
                            });
                        }
                    }
                }

                return Ok(ApiResponse<List<AdminModelCatalogItem>>.Ok(models));
            }
            catch (Exception ex)
            {
                return StatusCode(500, new
                {
                    success = false,
                    message = "Помилка сервера під час завантаження каталогу моделей.",
                    error = ex.Message,
                    innerError = ex.InnerException?.Message
                });
            }
        }

        [HttpPost("models")]
        public IActionResult CreateModel([FromBody] CreateModelRequest request)
        {
            if (request == null ||
                string.IsNullOrWhiteSpace(request.ModelNumber) ||
                string.IsNullOrWhiteSpace(request.Name) ||
                request.RecommendedFabricId <= 0 ||
                request.FabricConsumption <= 0 ||
                request.SewingPrice < 0)
            {
                return BadRequest(ApiResponse<string>.Fail("Некоректні дані моделі."));
            }

            try
            {
                string connectionString = GetConnectionString();

                using (SqlConnection connection = new SqlConnection(connectionString))
                {
                    connection.Open();

                    string checkNumberQuery = @"
                SELECT COUNT(*)
                FROM FashionModels
                WHERE ModelNumber = @ModelNumber";

                    using (SqlCommand checkCommand = new SqlCommand(checkNumberQuery, connection))
                    {
                        checkCommand.Parameters.AddWithValue("@ModelNumber", request.ModelNumber);

                        int count = Convert.ToInt32(checkCommand.ExecuteScalar());

                        if (count > 0)
                        {
                            return BadRequest(ApiResponse<string>.Fail("Модель з таким номером вже існує."));
                        }
                    }

                    string checkFabricQuery = @"
                SELECT COUNT(*)
                FROM Fabrics
                WHERE Id = @RecommendedFabricId";

                    using (SqlCommand checkFabricCommand = new SqlCommand(checkFabricQuery, connection))
                    {
                        checkFabricCommand.Parameters.AddWithValue("@RecommendedFabricId", request.RecommendedFabricId);

                        int fabricExists = Convert.ToInt32(checkFabricCommand.ExecuteScalar());

                        if (fabricExists == 0)
                        {
                            return BadRequest(ApiResponse<string>.Fail("Рекомендовану тканину не знайдено."));
                        }
                    }

                    decimal fabricPricePerMeter;

                    string fabricPriceQuery = @"
    SELECT PricePerMeter
    FROM Fabrics
    WHERE Id = @RecommendedFabricId";

                    using (SqlCommand priceCommand = new SqlCommand(fabricPriceQuery, connection))
                    {
                        priceCommand.Parameters.AddWithValue("@RecommendedFabricId", request.RecommendedFabricId);

                        object priceResult = priceCommand.ExecuteScalar();

                        if (priceResult == null)
                        {
                            return BadRequest(ApiResponse<string>.Fail("Рекомендовану тканину не знайдено."));
                        }

                        fabricPricePerMeter = Convert.ToDecimal(priceResult);
                    }

                    decimal totalPrice = request.SewingPrice + fabricPricePerMeter * request.FabricConsumption;

                    string insertQuery = @"
    INSERT INTO FashionModels
        (ModelNumber, Name, RecommendedFabricId, FabricConsumption, SewingPrice, TotalPrice, Description)
    VALUES
        (@ModelNumber, @Name, @RecommendedFabricId, @FabricConsumption, @SewingPrice, @TotalPrice, @Description);

    SELECT CAST(SCOPE_IDENTITY() AS int);";

                    int newModelId;

                    using (SqlCommand command = new SqlCommand(insertQuery, connection))
                    {
                        command.Parameters.AddWithValue("@ModelNumber", request.ModelNumber);
                        command.Parameters.AddWithValue("@Name", request.Name);
                        command.Parameters.AddWithValue("@RecommendedFabricId", request.RecommendedFabricId);
                        command.Parameters.AddWithValue("@FabricConsumption", request.FabricConsumption);
                        command.Parameters.AddWithValue("@SewingPrice", request.SewingPrice);
                        command.Parameters.AddWithValue("@TotalPrice", totalPrice);
                        command.Parameters.AddWithValue("@Description", request.Description ?? string.Empty);

                        newModelId = Convert.ToInt32(command.ExecuteScalar());
                    }

                    return Ok(new
                    {
                        success = true,
                        message = "Модель успішно додано.",
                        modelId = newModelId
                    });
                }
            }
            catch (Exception ex)
            {
                return StatusCode(500, new
                {
                    success = false,
                    message = "Помилка сервера під час додавання моделі.",
                    error = ex.Message,
                    innerError = ex.InnerException?.Message
                });
            }
        }

        [HttpDelete("models/{id}")]
        public IActionResult DeleteModel(int id)
        {
            if (id <= 0)
            {
                return BadRequest(ApiResponse<string>.Fail("Некоректний ID моделі."));
            }

            try
            {
                string connectionString = GetConnectionString();

                using (SqlConnection connection = new SqlConnection(connectionString))
                {
                    connection.Open();

                    string checkOrdersQuery = @"
                SELECT COUNT(*)
                FROM Orders
                WHERE ModelId = @ModelId";

                    using (SqlCommand checkOrdersCommand = new SqlCommand(checkOrdersQuery, connection))
                    {
                        checkOrdersCommand.Parameters.AddWithValue("@ModelId", id);

                        int orderCount = Convert.ToInt32(checkOrdersCommand.ExecuteScalar());

                        if (orderCount > 0)
                        {
                            return BadRequest(ApiResponse<string>.Fail(
                                "Неможливо видалити модель, бо вона використовується в замовленнях."));
                        }
                    }

                    string deleteQuery = @"
                DELETE FROM FashionModels
                WHERE Id = @ModelId";

                    using (SqlCommand deleteCommand = new SqlCommand(deleteQuery, connection))
                    {
                        deleteCommand.Parameters.AddWithValue("@ModelId", id);

                        int affectedRows = deleteCommand.ExecuteNonQuery();

                        if (affectedRows == 0)
                        {
                            return NotFound(ApiResponse<string>.Fail("Модель не знайдено."));
                        }
                    }

                    return Ok(ApiResponse<string>.Ok("Модель успішно видалено."));
                }
            }
            catch (Exception ex)
            {
                return StatusCode(500, new
                {
                    success = false,
                    message = "Помилка сервера під час видалення моделі.",
                    error = ex.Message,
                    innerError = ex.InnerException?.Message
                });
            }
        }

        [HttpGet("fabrics/catalog")]
        public IActionResult GetFabricCatalog()
        {
            try
            {
                string connectionString = GetConnectionString();

                List<AdminFabricCatalogItem> fabrics = new List<AdminFabricCatalogItem>();

                string query = @"
            SELECT
                f.Id,
                f.FabricNumber,
                f.Name,
                f.ManufacturerId,
                m.Name AS ManufacturerName,
                f.Width,
                f.PricePerMeter,
                f.Color
            FROM Fabrics f
            INNER JOIN Manufacturers m ON m.Id = f.ManufacturerId
            ORDER BY f.FabricNumber";

                using (SqlConnection connection = new SqlConnection(connectionString))
                using (SqlCommand command = new SqlCommand(query, connection))
                {
                    connection.Open();

                    using (SqlDataReader reader = command.ExecuteReader())
                    {
                        while (reader.Read())
                        {
                            fabrics.Add(new AdminFabricCatalogItem
                            {
                                Id = Convert.ToInt32(reader["Id"]),
                                FabricNumber = reader["FabricNumber"].ToString() ?? string.Empty,
                                Name = reader["Name"].ToString() ?? string.Empty,
                                ManufacturerId = Convert.ToInt32(reader["ManufacturerId"]),
                                ManufacturerName = reader["ManufacturerName"].ToString() ?? string.Empty,
                                Width = Convert.ToDecimal(reader["Width"]),
                                PricePerMeter = Convert.ToDecimal(reader["PricePerMeter"]),
                                Color = reader["Color"].ToString() ?? string.Empty
                            });
                        }
                    }
                }

                return Ok(ApiResponse<List<AdminFabricCatalogItem>>.Ok(fabrics));
            }
            catch (Exception ex)
            {
                return StatusCode(500, new
                {
                    success = false,
                    message = "Помилка сервера під час завантаження каталогу тканин.",
                    error = ex.Message,
                    innerError = ex.InnerException?.Message
                });
            }
        }

        [HttpGet("manufacturers")]
        public IActionResult GetManufacturers()
        {
            try
            {
                string connectionString = GetConnectionString();

                List<AdminManufacturerItem> manufacturers = new List<AdminManufacturerItem>();

                string query = @"
            SELECT Id, Name, Country
            FROM Manufacturers
            ORDER BY Name";

                using (SqlConnection connection = new SqlConnection(connectionString))
                using (SqlCommand command = new SqlCommand(query, connection))
                {
                    connection.Open();

                    using (SqlDataReader reader = command.ExecuteReader())
                    {
                        while (reader.Read())
                        {
                            manufacturers.Add(new AdminManufacturerItem
                            {
                                Id = Convert.ToInt32(reader["Id"]),
                                Name = reader["Name"].ToString() ?? string.Empty,
                                Country = reader["Country"].ToString() ?? string.Empty
                            });
                        }
                    }
                }

                return Ok(ApiResponse<List<AdminManufacturerItem>>.Ok(manufacturers));
            }
            catch (Exception ex)
            {
                return StatusCode(500, new
                {
                    success = false,
                    message = "Помилка сервера під час завантаження виробників.",
                    error = ex.Message,
                    innerError = ex.InnerException?.Message
                });
            }
        }

        [HttpDelete("fabrics/{id}")]
        public IActionResult DeleteFabric(int id)
        {
            if (id <= 0)
            {
                return BadRequest(ApiResponse<string>.Fail("Некоректний ID тканини."));
            }

            try
            {
                string connectionString = GetConnectionString();

                using (SqlConnection connection = new SqlConnection(connectionString))
                {
                    connection.Open();

                    string checkOrdersQuery = @"
                SELECT COUNT(*)
                FROM Orders
                WHERE FabricId = @FabricId";

                    using (SqlCommand checkOrdersCommand = new SqlCommand(checkOrdersQuery, connection))
                    {
                        checkOrdersCommand.Parameters.AddWithValue("@FabricId", id);

                        int orderCount = Convert.ToInt32(checkOrdersCommand.ExecuteScalar());

                        if (orderCount > 0)
                        {
                            return BadRequest(ApiResponse<string>.Fail(
                                "Неможливо видалити тканину, бо вона використовується в замовленнях."));
                        }
                    }

                    string checkModelsQuery = @"
                SELECT COUNT(*)
                FROM FashionModels
                WHERE RecommendedFabricId = @FabricId";

                    using (SqlCommand checkModelsCommand = new SqlCommand(checkModelsQuery, connection))
                    {
                        checkModelsCommand.Parameters.AddWithValue("@FabricId", id);

                        int modelCount = Convert.ToInt32(checkModelsCommand.ExecuteScalar());

                        if (modelCount > 0)
                        {
                            return BadRequest(ApiResponse<string>.Fail(
                                "Неможливо видалити тканину, бо вона використовується як рекомендована тканина для моделей."));
                        }
                    }

                    string deleteQuery = @"
                DELETE FROM Fabrics
                WHERE Id = @FabricId";

                    using (SqlCommand deleteCommand = new SqlCommand(deleteQuery, connection))
                    {
                        deleteCommand.Parameters.AddWithValue("@FabricId", id);

                        int affectedRows = deleteCommand.ExecuteNonQuery();

                        if (affectedRows == 0)
                        {
                            return NotFound(ApiResponse<string>.Fail("Тканину не знайдено."));
                        }
                    }

                    return Ok(ApiResponse<string>.Ok("Тканину успішно видалено."));
                }
            }
            catch (Exception ex)
            {
                return StatusCode(500, new
                {
                    success = false,
                    message = "Помилка сервера під час видалення тканини.",
                    error = ex.Message,
                    innerError = ex.InnerException?.Message
                });
            }
        }

        [HttpPost("fabrics")]
        public IActionResult CreateFabric([FromBody] CreateFabricRequest request)
        {
            if (request == null ||
                string.IsNullOrWhiteSpace(request.FabricNumber) ||
                string.IsNullOrWhiteSpace(request.Name) ||
                request.ManufacturerId <= 0 ||
                request.Width <= 0 ||
                request.PricePerMeter < 0 ||
                string.IsNullOrWhiteSpace(request.Color))
            {
                return BadRequest(ApiResponse<string>.Fail("Некоректні дані тканини."));
            }

            try
            {
                string connectionString = GetConnectionString();

                using (SqlConnection connection = new SqlConnection(connectionString))
                {
                    connection.Open();

                    string checkNumberQuery = @"
                SELECT COUNT(*)
                FROM Fabrics
                WHERE FabricNumber = @FabricNumber";

                    using (SqlCommand checkCommand = new SqlCommand(checkNumberQuery, connection))
                    {
                        checkCommand.Parameters.AddWithValue("@FabricNumber", request.FabricNumber);

                        int count = Convert.ToInt32(checkCommand.ExecuteScalar());

                        if (count > 0)
                        {
                            return BadRequest(ApiResponse<string>.Fail("Тканина з таким номером вже існує."));
                        }
                    }

                    string checkManufacturerQuery = @"
                SELECT COUNT(*)
                FROM Manufacturers
                WHERE Id = @ManufacturerId";

                    using (SqlCommand checkManufacturerCommand = new SqlCommand(checkManufacturerQuery, connection))
                    {
                        checkManufacturerCommand.Parameters.AddWithValue("@ManufacturerId", request.ManufacturerId);

                        int manufacturerExists = Convert.ToInt32(checkManufacturerCommand.ExecuteScalar());

                        if (manufacturerExists == 0)
                        {
                            return BadRequest(ApiResponse<string>.Fail("Виробника не знайдено."));
                        }
                    }

                    string insertQuery = @"
                INSERT INTO Fabrics
                    (FabricNumber, Name, ManufacturerId, Width, PricePerMeter, Color)
                VALUES
                    (@FabricNumber, @Name, @ManufacturerId, @Width, @PricePerMeter, @Color);

                SELECT CAST(SCOPE_IDENTITY() AS int);";

                    int newFabricId;

                    using (SqlCommand command = new SqlCommand(insertQuery, connection))
                    {
                        command.Parameters.AddWithValue("@FabricNumber", request.FabricNumber);
                        command.Parameters.AddWithValue("@Name", request.Name);
                        command.Parameters.AddWithValue("@ManufacturerId", request.ManufacturerId);
                        command.Parameters.AddWithValue("@Width", request.Width);
                        command.Parameters.AddWithValue("@PricePerMeter", request.PricePerMeter);
                        command.Parameters.AddWithValue("@Color", request.Color);

                        newFabricId = Convert.ToInt32(command.ExecuteScalar());
                    }

                    return Ok(new
                    {
                        success = true,
                        message = "Тканину успішно додано.",
                        fabricId = newFabricId
                    });
                }
            }
            catch (Exception ex)
            {
                return StatusCode(500, new
                {
                    success = false,
                    message = "Помилка сервера під час додавання тканини.",
                    error = ex.Message,
                    innerError = ex.InnerException?.Message
                });
            }
        }

        [HttpPost("manufacturers")]
        public IActionResult CreateManufacturer([FromBody] CreateManufacturerRequest request)
        {
            if (request == null ||
                string.IsNullOrWhiteSpace(request.Name) ||
                string.IsNullOrWhiteSpace(request.Country))
            {
                return BadRequest(ApiResponse<string>.Fail("Некоректні дані виробника."));
            }

            try
            {
                string connectionString = GetConnectionString();

                using (SqlConnection connection = new SqlConnection(connectionString))
                {
                    connection.Open();

                    string insertQuery = @"
                INSERT INTO Manufacturers (Name, Country)
                VALUES (@Name, @Country);

                SELECT CAST(SCOPE_IDENTITY() AS int);";

                    int newManufacturerId;

                    using (SqlCommand command = new SqlCommand(insertQuery, connection))
                    {
                        command.Parameters.AddWithValue("@Name", request.Name.Trim());
                        command.Parameters.AddWithValue("@Country", request.Country.Trim());

                        newManufacturerId = Convert.ToInt32(command.ExecuteScalar());
                    }

                    return Ok(new
                    {
                        success = true,
                        message = "Виробника успішно додано.",
                        manufacturerId = newManufacturerId
                    });
                }
            }
            catch (Exception ex)
            {
                return StatusCode(500, new
                {
                    success = false,
                    message = "Помилка сервера під час додавання виробника.",
                    error = ex.Message,
                    innerError = ex.InnerException?.Message
                });
            }
        }

        [HttpGet("stock")]
        public IActionResult GetStockBalances()
        {
            try
            {
                string connectionString = GetConnectionString();

                List<FabricDto> fabrics = new List<FabricDto>();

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

                using (SqlConnection connection = new SqlConnection(connectionString))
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
                                FabricNumber = reader["FabricNumber"].ToString() ?? string.Empty,
                                Name = reader["Name"].ToString() ?? string.Empty,
                                ManufacturerId = Convert.ToInt32(reader["ManufacturerId"]),
                                ManufacturerName = reader["ManufacturerName"].ToString() ?? string.Empty,
                                Width = Convert.ToDecimal(reader["Width"]),
                                PricePerMeter = Convert.ToDecimal(reader["PricePerMeter"]),
                                Color = reader["Color"] == DBNull.Value ? string.Empty : reader["Color"].ToString() ?? string.Empty,
                                StockMeters = Convert.ToDecimal(reader["StockMeters"])
                            });
                        }
                    }
                }

                return Ok(ApiResponse<List<FabricDto>>.Ok(fabrics));
            }
            catch (Exception ex)
            {
                return StatusCode(500, new
                {
                    success = false,
                    message = "Помилка сервера під час завантаження залишків складу.",
                    error = ex.Message,
                    innerError = ex.InnerException?.Message
                });
            }
        }

        [HttpGet("stock/transactions")]
        public IActionResult GetStockTransactions()
        {
            try
            {
                string connectionString = GetConnectionString();

                List<StockTransactionDto> transactions = new List<StockTransactionDto>();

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

                using (SqlConnection connection = new SqlConnection(connectionString))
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
                                FabricNumber = reader["FabricNumber"].ToString() ?? string.Empty,
                                FabricName = reader["FabricName"].ToString() ?? string.Empty,
                                Quantity = Convert.ToDecimal(reader["Quantity"]),
                                TransactionType = reader["TransactionType"].ToString() ?? string.Empty,
                                Reason = reader["Reason"] == DBNull.Value ? string.Empty : reader["Reason"].ToString() ?? string.Empty,
                                CreatedAt = Convert.ToDateTime(reader["CreatedAt"])
                            });
                        }
                    }
                }

                return Ok(ApiResponse<List<StockTransactionDto>>.Ok(transactions));
            }
            catch (Exception ex)
            {
                return StatusCode(500, new
                {
                    success = false,
                    message = "Помилка сервера під час завантаження руху складу.",
                    error = ex.Message,
                    innerError = ex.InnerException?.Message
                });
            }
        }

        [HttpPost("stock/income")]
        public IActionResult AddStockIncome([FromBody] AddStockIncomeRequest request)
        {
            if (request == null || request.FabricId <= 0)
            {
                return BadRequest(ApiResponse<string>.Fail("Оберіть тканину."));
            }

            if (request.Quantity <= 0)
            {
                return BadRequest(ApiResponse<string>.Fail("Кількість метрів має бути більшою за нуль."));
            }

            try
            {
                string connectionString = GetConnectionString();

                using (SqlConnection connection = new SqlConnection(connectionString))
                {
                    connection.Open();

                    string checkFabricQuery = @"
                SELECT COUNT(*)
                FROM Fabrics
                WHERE Id = @FabricId";

                    using (SqlCommand checkCommand = new SqlCommand(checkFabricQuery, connection))
                    {
                        checkCommand.Parameters.AddWithValue("@FabricId", request.FabricId);

                        int fabricExists = Convert.ToInt32(checkCommand.ExecuteScalar());

                        if (fabricExists == 0)
                        {
                            return BadRequest(ApiResponse<string>.Fail("Тканину не знайдено."));
                        }
                    }

                    string ensureStockQuery = @"
                IF NOT EXISTS (SELECT 1 FROM FabricStock WHERE FabricId = @FabricId)
                BEGIN
                    INSERT INTO FabricStock (FabricId, TotalMeters, UpdatedAt)
                    VALUES (@FabricId, 0, GETDATE())
                END";

                    using (SqlCommand ensureCommand = new SqlCommand(ensureStockQuery, connection))
                    {
                        ensureCommand.Parameters.AddWithValue("@FabricId", request.FabricId);
                        ensureCommand.ExecuteNonQuery();
                    }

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

                    using (SqlCommand command = new SqlCommand(query, connection))
                    {
                        command.Parameters.AddWithValue("@FabricId", request.FabricId);
                        command.Parameters.AddWithValue("@Quantity", request.Quantity);
                        command.Parameters.AddWithValue(
                            "@Reason",
                            string.IsNullOrWhiteSpace(request.Reason)
                                ? "Поповнення складу"
                                : request.Reason.Trim());

                        command.ExecuteNonQuery();
                    }
                }

                return Ok(ApiResponse<string>.Ok("Склад успішно поповнено."));
            }
            catch (Exception ex)
            {
                return StatusCode(500, new
                {
                    success = false,
                    message = "Помилка сервера під час поповнення складу.",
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