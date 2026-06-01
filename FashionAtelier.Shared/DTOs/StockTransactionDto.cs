using System;

namespace FashionAtelier.Shared.DTOs
{
    public class StockTransactionDto
    {
        public int Id { get; set; }

        public int FabricId { get; set; }

        public string FabricNumber { get; set; }

        public string FabricName { get; set; }

        public decimal Quantity { get; set; }

        public string TransactionType { get; set; }

        public string Reason { get; set; }

        public DateTime CreatedAt { get; set; }
    }
}