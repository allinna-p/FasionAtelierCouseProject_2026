using System.Collections.Generic;
using FashionAtelier.Data.Interfaces;
using FashionAtelier.Data.Repositories;
using FashionAtelier.Shared.DTOs;
using FashionAtelier.Shared.Responses;

namespace FashionAtelier.AdminService.Services
{
    public class StockManagementService
    {
        private readonly IStockRepository _stockRepository;

        public StockManagementService()
        {
            _stockRepository = new StockRepository();
        }

        public ApiResponse<List<FabricDto>> GetStockBalances()
        {
            List<FabricDto> balances = _stockRepository.GetStockBalances();

            return ApiResponse<List<FabricDto>>.Ok(balances);
        }

        public ApiResponse<List<StockTransactionDto>> GetTransactions()
        {
            List<StockTransactionDto> transactions = _stockRepository.GetTransactions();

            return ApiResponse<List<StockTransactionDto>>.Ok(transactions);
        }

        public ApiResponse<bool> AddIncome(int fabricId, decimal quantity, string reason)
        {
            if (fabricId <= 0)
            {
                return ApiResponse<bool>.Fail("Оберіть тканину.");
            }

            if (quantity <= 0)
            {
                return ApiResponse<bool>.Fail("Кількість метрів має бути більшою за нуль.");
            }

            _stockRepository.AddIncome(fabricId, quantity, reason);

            return ApiResponse<bool>.Ok(true, "Склад успішно поповнено.");
        }
    }
}