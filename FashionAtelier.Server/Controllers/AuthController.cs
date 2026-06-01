using Microsoft.AspNetCore.Mvc;
using Microsoft.Data.SqlClient;
using System.Security.Cryptography;
using System.Text;
using FashionAtelier.Server.Models;

namespace FashionAtelier.Server.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class AuthController : ControllerBase
    {
        private readonly IConfiguration _configuration;

        public AuthController(IConfiguration configuration)
        {
            _configuration = configuration;
        }

        [HttpPost("login")]
        public IActionResult Login([FromBody] LoginRequest request)
        {
            if (request == null ||
                string.IsNullOrWhiteSpace(request.Login) ||
                string.IsNullOrWhiteSpace(request.Password))
            {
                return BadRequest(new LoginResponse
                {
                    Success = false,
                    Message = "Введіть логін і пароль."
                });
            }

            string passwordHash = HashPassword(request.Password);
            // string connectionString = _configuration.GetConnectionString("FashionAtelierDb");
            string connectionString = _configuration.GetConnectionString("FashionAtelierDb")
     ?? throw new InvalidOperationException("Connection string 'FashionAtelierDb' not found.");

            string query = @"
                SELECT 
                    u.Id,
                    u.[Login],
                    u.PasswordHash,
                    u.Role,
                    c.Id AS ClientId,
                    t.Id AS TailorId
                FROM Users u
                LEFT JOIN Clients c ON c.UserId = u.Id
                LEFT JOIN Tailors t ON t.UserId = u.Id
                WHERE u.[Login] = @Login 
                  AND u.PasswordHash = @PasswordHash";

            using (SqlConnection connection = new SqlConnection(connectionString))
            using (SqlCommand command = new SqlCommand(query, connection))
            {
                command.Parameters.AddWithValue("@Login", request.Login);
                command.Parameters.AddWithValue("@PasswordHash", passwordHash);

                connection.Open();

                using (SqlDataReader reader = command.ExecuteReader())
                {
                    if (!reader.Read())
                    {
                        return Unauthorized(new LoginResponse
                        {
                            Success = false,
                            Message = "Невірний логін або пароль."
                        });
                    }

                    var response = new LoginResponse
                    {
                        Success = true,
                        Message = "Авторизація успішна.",
                        UserId = Convert.ToInt32(reader["Id"]),
                        Role = reader["Role"].ToString() ?? string.Empty,
                        ClientId = reader["ClientId"] == DBNull.Value
                            ? null
                            : Convert.ToInt32(reader["ClientId"]),
                        TailorId = reader["TailorId"] == DBNull.Value
                            ? null
                            : Convert.ToInt32(reader["TailorId"])
                    };

                    return Ok(response);
                }
            }
        }

        [HttpPost("register")]
        public IActionResult Register([FromBody] RegisterRequest request)
        {
            if (request == null ||
                string.IsNullOrWhiteSpace(request.FullName) ||
                string.IsNullOrWhiteSpace(request.Phone) ||
                string.IsNullOrWhiteSpace(request.Email) ||
                string.IsNullOrWhiteSpace(request.Login) ||
                string.IsNullOrWhiteSpace(request.Password))
            {
                return BadRequest(new
                {
                    success = false,
                    message = "Будь ласка, заповніть всі поля."
                });
            }

            try
            {
                string connectionString = _configuration.GetConnectionString("FashionAtelierDb")
                    ?? throw new InvalidOperationException("Connection string 'FashionAtelierDb' not found.");

                string passwordHash = HashPassword(request.Password);

                using (SqlConnection connection = new SqlConnection(connectionString))
                {
                    connection.Open();

                    using (SqlTransaction transaction = connection.BeginTransaction())
                    {
                        try
                        {
                            string checkLoginQuery = @"
                        SELECT COUNT(*)
                        FROM Users
                        WHERE [Login] = @Login";

                            using (SqlCommand checkLoginCommand = new SqlCommand(checkLoginQuery, connection, transaction))
                            {
                                checkLoginCommand.Parameters.AddWithValue("@Login", request.Login);

                                int loginCount = Convert.ToInt32(checkLoginCommand.ExecuteScalar());

                                if (loginCount > 0)
                                {
                                    transaction.Rollback();

                                    return BadRequest(new
                                    {
                                        success = false,
                                        message = "Користувач із таким логіном вже існує."
                                    });
                                }
                            }

                            string checkEmailQuery = @"
                        SELECT COUNT(*)
                        FROM Clients
                        WHERE Email = @Email";

                            using (SqlCommand checkEmailCommand = new SqlCommand(checkEmailQuery, connection, transaction))
                            {
                                checkEmailCommand.Parameters.AddWithValue("@Email", request.Email);

                                int emailCount = Convert.ToInt32(checkEmailCommand.ExecuteScalar());

                                if (emailCount > 0)
                                {
                                    transaction.Rollback();

                                    return BadRequest(new
                                    {
                                        success = false,
                                        message = "Клієнт із таким email вже існує."
                                    });
                                }
                            }

                            string insertUserQuery = @"
                        INSERT INTO Users ([Login], PasswordHash, Role)
                        VALUES (@Login, @PasswordHash, 'Client');

                        SELECT CAST(SCOPE_IDENTITY() AS int);";

                            int newUserId;

                            using (SqlCommand insertUserCommand = new SqlCommand(insertUserQuery, connection, transaction))
                            {
                                insertUserCommand.Parameters.AddWithValue("@Login", request.Login);
                                insertUserCommand.Parameters.AddWithValue("@PasswordHash", passwordHash);

                                newUserId = Convert.ToInt32(insertUserCommand.ExecuteScalar());
                            }

                            string insertClientQuery = @"
                        INSERT INTO Clients (UserId, FullName, Phone, Email)
                        VALUES (@UserId, @FullName, @Phone, @Email);

                        SELECT CAST(SCOPE_IDENTITY() AS int);";

                            int newClientId;

                            using (SqlCommand insertClientCommand = new SqlCommand(insertClientQuery, connection, transaction))
                            {
                                insertClientCommand.Parameters.AddWithValue("@UserId", newUserId);
                                insertClientCommand.Parameters.AddWithValue("@FullName", request.FullName);
                                insertClientCommand.Parameters.AddWithValue("@Phone", request.Phone);
                                insertClientCommand.Parameters.AddWithValue("@Email", request.Email);

                                newClientId = Convert.ToInt32(insertClientCommand.ExecuteScalar());
                            }

                            transaction.Commit();

                            return Ok(new
                            {
                                success = true,
                                message = "Реєстрація успішна! Ви можете увійти до системи.",
                                userId = newUserId,
                                clientId = newClientId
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
                    message = "Помилка сервера під час реєстрації.",
                    error = ex.Message,
                    innerError = ex.InnerException?.Message
                });
            }
        }

        private string HashPassword(string password)
        {
            using (var sha256 = SHA256.Create())
            {
                byte[] bytes = sha256.ComputeHash(Encoding.UTF8.GetBytes(password));
                return BitConverter.ToString(bytes).Replace("-", "").ToLower();
            }
        }
    }
}