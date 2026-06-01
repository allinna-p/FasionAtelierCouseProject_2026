using System.Collections.Generic;
using FashionAtelier.Shared.DTOs;

namespace FashionAtelier.Data.Interfaces
{
    public interface IFittingRepository
    {
        List<FittingDto> GetByOrderId(int orderId);

        int GetFittingCountByOrderId(int orderId);

        void Add(FittingDto fitting);
    }
}