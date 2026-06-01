using System.Collections.Generic;
using FashionAtelier.Data.Interfaces;
using FashionAtelier.Data.Repositories;
using FashionAtelier.Shared.DTOs;
using FashionAtelier.Shared.Responses;

namespace FashionAtelier.AdminService.Services
{
    public class OrderManagementService
    {
        private readonly IOrderRepository _orderRepository;

        public OrderManagementService()
        {
            _orderRepository = new OrderRepository();
        }

        public ApiResponse<List<OrderDto>> GetAllOrders()
        {
            List<OrderDto> orders = _orderRepository.GetAll();

            return ApiResponse<List<OrderDto>>.Ok(orders);
        }

        public ApiResponse<List<ClientDto>> GetClients()
        {
            List<ClientDto> clients = _orderRepository.GetClients();

            return ApiResponse<List<ClientDto>>.Ok(clients);
        }

        public ApiResponse<List<TailorDto>> GetTailors()
        {
            List<TailorDto> tailors = _orderRepository.GetTailors();

            return ApiResponse<List<TailorDto>>.Ok(tailors);
        }

        public ApiResponse<List<FashionModelDto>> GetModels()
        {
            List<FashionModelDto> models = _orderRepository.GetModels();

            return ApiResponse<List<FashionModelDto>>.Ok(models);
        }

        public ApiResponse<List<FabricDto>> GetFabrics()
        {
            List<FabricDto> fabrics = _orderRepository.GetFabrics();

            return ApiResponse<List<FabricDto>>.Ok(fabrics);
        }

        public ApiResponse<bool> CreateOrder(OrderDto order)
        {
            string validationMessage = ValidateOrder(order);

            if (!string.IsNullOrEmpty(validationMessage))
            {
                return ApiResponse<bool>.Fail(validationMessage);
            }

            _orderRepository.Create(order);

            return ApiResponse<bool>.Ok(true, "Замовлення успішно створено.");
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

        public ApiResponse<bool> StartOrder(int orderId)
        {
            if (orderId <= 0)
            {
                return ApiResponse<bool>.Fail("Оберіть замовлення.");
            }

            _orderRepository.StartOrder(orderId);

            return ApiResponse<bool>.Ok(true, "Замовлення взято в роботу.");
        }
        private string ValidateOrder(OrderDto order)
        {
            if (order == null)
            {
                return "Дані замовлення не передано.";
            }

            if (order.ClientId <= 0)
            {
                return "Оберіть клієнта.";
            }

            if (order.TailorId <= 0)
            {
                return "Оберіть закрійника.";
            }

            if (order.ModelId <= 0)
            {
                return "Оберіть модель.";
            }

            if (order.FabricId <= 0)
            {
                return "Оберіть тканину.";
            }

            return string.Empty;
        }
    }
}