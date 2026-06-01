using System.Collections.Generic;
using FashionAtelier.Data.Interfaces;
using FashionAtelier.Data.Repositories;
using FashionAtelier.Shared.DTOs;
using FashionAtelier.Shared.Responses;

namespace FashionAtelier.TailorService.Services
{
    public class TailorOrderService
    {
        private readonly IOrderRepository _orderRepository;

        public TailorOrderService()
        {
            _orderRepository = new OrderRepository();
        }

        public ApiResponse<List<OrderDto>> GetOrdersByTailorId(int tailorId)
        {
            if (tailorId <= 0)
            {
                return ApiResponse<List<OrderDto>>.Fail("Некоректний ідентифікатор закрійника.");
            }

            List<OrderDto> orders = _orderRepository.GetByTailorId(tailorId);

            return ApiResponse<List<OrderDto>>.Ok(orders);
        }

        public ApiResponse<bool> StartOrder(int orderId)
        {
            if (orderId <= 0)
            {
                return ApiResponse<bool>.Fail("Оберіть замовлення.");
            }

            _orderRepository.StartOrder(orderId);

            return ApiResponse<bool>.Ok(true, "Замовлення взято в роботу.");
        }

        public ApiResponse<bool> CompleteOrder(int orderId)
        {
            if (orderId <= 0)
            {
                return ApiResponse<bool>.Fail("Оберіть замовлення.");
            }

            _orderRepository.CompleteOrder(orderId);

            return ApiResponse<bool>.Ok(true, "Замовлення позначено як виконане.");
        }
    }
}