using System.Collections.Generic;
using FashionAtelier.Data.Interfaces;
using FashionAtelier.Data.Repositories;
using FashionAtelier.Shared.DTOs;
using FashionAtelier.Shared.Responses;

namespace FashionAtelier.AdminService.Services
{
    public class FabricManagementService
    {
        private readonly IFabricRepository _fabricRepository;

        public FabricManagementService()
        {
            _fabricRepository = new FabricRepository();
        }

        public ApiResponse<List<FabricDto>> GetAllFabrics()
        {
            List<FabricDto> fabrics = _fabricRepository.GetAll();

            return ApiResponse<List<FabricDto>>.Ok(fabrics);
        }

        public ApiResponse<FabricDto> GetFabricById(int id)
        {
            FabricDto fabric = _fabricRepository.GetById(id);

            if (fabric == null)
            {
                return ApiResponse<FabricDto>.Fail("Тканину не знайдено.");
            }

            return ApiResponse<FabricDto>.Ok(fabric);
        }

        public ApiResponse<bool> AddFabric(FabricDto fabric)
        {
            string validationMessage = ValidateFabric(fabric);

            if (!string.IsNullOrEmpty(validationMessage))
            {
                return ApiResponse<bool>.Fail(validationMessage);
            }

            _fabricRepository.Add(fabric);

            return ApiResponse<bool>.Ok(true, "Тканину успішно додано.");
        }

        public ApiResponse<bool> UpdateFabric(FabricDto fabric)
        {
            string validationMessage = ValidateFabric(fabric);

            if (!string.IsNullOrEmpty(validationMessage))
            {
                return ApiResponse<bool>.Fail(validationMessage);
            }

            _fabricRepository.Update(fabric);

            return ApiResponse<bool>.Ok(true, "Дані тканини успішно оновлено.");
        }

        public ApiResponse<bool> DeleteFabric(int id)
        {
            _fabricRepository.Delete(id);

            return ApiResponse<bool>.Ok(true, "Тканину успішно видалено.");
        }

        private string ValidateFabric(FabricDto fabric)
        {
            if (fabric == null)
            {
                return "Дані тканини не передано.";
            }

            if (string.IsNullOrWhiteSpace(fabric.FabricNumber))
            {
                return "Вкажіть номер тканини.";
            }

            if (string.IsNullOrWhiteSpace(fabric.Name))
            {
                return "Вкажіть назву тканини.";
            }

            if (fabric.ManufacturerId <= 0)
            {
                return "Вкажіть виробника тканини.";
            }

            if (fabric.Width <= 0)
            {
                return "Ширина тканини має бути більшою за нуль.";
            }

            if (fabric.PricePerMeter < 0)
            {
                return "Ціна за метр не може бути від’ємною.";
            }

            if (fabric.StockMeters < 0)
            {
                return "Залишок тканини не може бути від’ємним.";
            }

            return string.Empty;
        }
    }
}