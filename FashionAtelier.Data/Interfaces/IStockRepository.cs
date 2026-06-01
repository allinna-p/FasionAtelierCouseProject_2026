using System.Collections.Generic;
using FashionAtelier.Shared.DTOs;

namespace FashionAtelier.Data.Interfaces
{
    public interface IStockRepository
    {
        List<FabricDto> GetStockBalances();

        List<StockTransactionDto> GetTransactions();

        void AddIncome(int fabricId, decimal quantity, string reason);
    }
}