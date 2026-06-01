using System;
using System.Collections.Generic;
using FashionAtelier.Data.Interfaces;
using FashionAtelier.Data.Repositories;
using FashionAtelier.Shared.DTOs;
using FashionAtelier.Shared.Responses;

namespace FashionAtelier.AdminService.Services
{
    public class FittingManagementService
    {
        private readonly IFittingRepository _fittingRepository;

        public FittingManagementService()
        {
            _fittingRepository = new FittingRepository();
        }

        public ApiResponse<List<FittingDto>> GetFittingsByOrderId(int orderId)
        {
            if (orderId <= 0)
            {
                return ApiResponse<List<FittingDto>>.Fail("Оберіть замовлення.");
            }

            List<FittingDto> fittings = _fittingRepository.GetByOrderId(orderId);

            return ApiResponse<List<FittingDto>>.Ok(fittings);
        }

        public ApiResponse<bool> AddFitting(int orderId, DateTime fittingDate, string notes)
        {
            if (orderId <= 0)
            {
                return ApiResponse<bool>.Fail("Оберіть замовлення.");
            }

            int count = _fittingRepository.GetFittingCountByOrderId(orderId);

            if (count >= 3)
            {
                return ApiResponse<bool>.Fail("Для одного замовлення дозволено не більше 3 примірок.");
            }

            var fitting = new FittingDto
            {
                OrderId = orderId,
                FittingNumber = count + 1,
                FittingDate = fittingDate,
                Notes = notes
            };

            _fittingRepository.Add(fitting);

            return ApiResponse<bool>.Ok(true, "Примірку успішно додано.");
        }
    }
}