using System.Collections.Generic;
using FashionAtelier.Data.Interfaces;
using FashionAtelier.Data.Repositories;
using FashionAtelier.Shared.DTOs;
using FashionAtelier.Shared.Responses;

namespace FashionAtelier.AdminService.Services
{
    public class ModelManagementService
    {
        private readonly IModelRepository _modelRepository;

        public ModelManagementService()
        {
            _modelRepository = new ModelRepository();
        }

        public ApiResponse<List<FashionModelDto>> GetAllModels()
        {
            List<FashionModelDto> models = _modelRepository.GetAll();

            return ApiResponse<List<FashionModelDto>>.Ok(models);
        }

        public ApiResponse<FashionModelDto> GetModelById(int id)
        {
            FashionModelDto model = _modelRepository.GetById(id);

            if (model == null)
            {
                return ApiResponse<FashionModelDto>.Fail("Модель не знайдено.");
            }

            return ApiResponse<FashionModelDto>.Ok(model);
        }

        public ApiResponse<bool> AddModel(FashionModelDto model)
        {
            string validationMessage = ValidateModel(model);

            if (!string.IsNullOrEmpty(validationMessage))
            {
                return ApiResponse<bool>.Fail(validationMessage);
            }

            model.TotalPrice = CalculateTotalPrice(model);

            _modelRepository.Add(model);

            return ApiResponse<bool>.Ok(true, "Модель успішно додано.");
        }

        public ApiResponse<bool> UpdateModel(FashionModelDto model)
        {
            string validationMessage = ValidateModel(model);

            if (!string.IsNullOrEmpty(validationMessage))
            {
                return ApiResponse<bool>.Fail(validationMessage);
            }

            model.TotalPrice = CalculateTotalPrice(model);

            _modelRepository.Update(model);

            return ApiResponse<bool>.Ok(true, "Модель успішно оновлено.");
        }

        public ApiResponse<bool> DeleteModel(int id)
        {
            _modelRepository.Delete(id);

            return ApiResponse<bool>.Ok(true, "Модель успішно видалено.");
        }

        private string ValidateModel(FashionModelDto model)
        {
            if (model == null)
            {
                return "Дані моделі не передано.";
            }

            if (string.IsNullOrWhiteSpace(model.ModelNumber))
            {
                return "Вкажіть номер моделі.";
            }

            if (string.IsNullOrWhiteSpace(model.Name))
            {
                return "Вкажіть назву моделі.";
            }

            if (model.RecommendedFabricId <= 0)
            {
                return "Оберіть рекомендовану тканину.";
            }

            if (model.FabricConsumption <= 0)
            {
                return "Витрата тканини має бути більшою за нуль.";
            }

            if (model.SewingPrice < 0)
            {
                return "Вартість пошиття не може бути від’ємною.";
            }

            return string.Empty;
        }

        private decimal CalculateTotalPrice(FashionModelDto model)
        {
            // Тимчасово загальна ціна рахується як ціна пошиття.
            // Після підключення вибраної тканини до розрахунку додамо:
            // TotalPrice = FabricConsumption * PricePerMeter + SewingPrice.
            return model.TotalPrice > 0
                ? model.TotalPrice
                : model.SewingPrice;
        }
    }
}