using System.Collections.Generic;
using FashionAtelier.Shared.DTOs;

namespace FashionAtelier.Data.Interfaces
{
    public interface IOrderRepository
    {
        List<OrderDto> GetAll();

        List<OrderDto> GetByTailorId(int tailorId);

        List<OrderDto> GetByClientId(int clientId);

        List<ClientDto> GetClients();

        List<TailorDto> GetTailors();

        List<FashionModelDto> GetModels();

        List<FabricDto> GetFabrics();

        void Create(OrderDto order);

        void StartOrder(int orderId);

        void CompleteOrder(int orderId);
    }
}