using Microsoft.AspNetCore.Mvc;
using FashionAtelier.ClientService.Services;
using FashionAtelier.AdminService.Services;

namespace FashionAtelier.Server.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class ClientController : ControllerBase
    {
        private readonly ClientOrderService _clientOrderService;
        private readonly FittingManagementService _fittingManagementService;

        public ClientController()
        {
            _clientOrderService = new ClientOrderService();
            _fittingManagementService = new FittingManagementService();
        }

        [HttpGet("orders/{clientId}")]
        public IActionResult GetOrdersByClientId(int clientId)
        {
            try
            {
                var response = _clientOrderService.GetOrdersByClientId(clientId);

                if (!response.Success)
                {
                    return BadRequest(response);
                }

                return Ok(response);
            }
            catch (Exception ex)
            {
                return StatusCode(500, new
                {
                    success = false,
                    message = "Помилка сервера під час завантаження замовлень клієнта.",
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
                var response = _fittingManagementService.GetFittingsByOrderId(orderId);

                if (!response.Success)
                {
                    return BadRequest(response);
                }

                return Ok(response);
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
    }
}