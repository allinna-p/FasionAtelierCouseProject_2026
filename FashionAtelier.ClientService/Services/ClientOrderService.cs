using System.Collections.Generic;
using FashionAtelier.Data.Interfaces;
using FashionAtelier.Data.Repositories;
using FashionAtelier.Shared.DTOs;
using FashionAtelier.Shared.Responses;

namespace FashionAtelier.ClientService.Services
{
    public class ClientOrderService
    {
        private readonly IOrderRepository _orderRepository;

        public ClientOrderService()
        {
            _orderRepository = new OrderRepository();
        }

        public ApiResponse<List<OrderDto>> GetOrdersByClientId(int clientId)
        {
            if (clientId <= 0)
            {
                return ApiResponse<List<OrderDto>>.Fail("Некоректний ідентифікатор клієнта.");
            }

            List<OrderDto> orders = _orderRepository.GetByClientId(clientId);

            return ApiResponse<List<OrderDto>>.Ok(orders);
        }
    }
}