using System.Collections.Generic;
using FashionAtelier.Data.Interfaces;
using FashionAtelier.Data.Repositories;
using FashionAtelier.Shared.DTOs;
using FashionAtelier.Shared.Responses;

namespace FashionAtelier.AdminService.Services
{
    public class ManufacturerManagementService
    {
        private readonly IManufacturerRepository _manufacturerRepository;

        public ManufacturerManagementService()
        {
            _manufacturerRepository = new ManufacturerRepository();
        }

        public ApiResponse<List<ManufacturerDto>> GetAllManufacturers()
        {
            List<ManufacturerDto> manufacturers = _manufacturerRepository.GetAll();

            return ApiResponse<List<ManufacturerDto>>.Ok(manufacturers);
        }

        public ApiResponse<bool> AddManufacturer(ManufacturerDto manufacturer)
        {
            if (manufacturer == null)
            {
                return ApiResponse<bool>.Fail("Дані виробника не передано.");
            }

            if (string.IsNullOrWhiteSpace(manufacturer.Name))
            {
                return ApiResponse<bool>.Fail("Вкажіть назву виробника.");
            }

            _manufacturerRepository.Add(manufacturer);

            return ApiResponse<bool>.Ok(true, "Виробника успішно додано.");
        }
    }
}