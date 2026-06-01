namespace FashionAtelier.Server.Models
{
    public class AddStockIncomeRequest
    {
        public int FabricId { get; set; }
        public decimal Quantity { get; set; }
        public string Reason { get; set; } = string.Empty;
    }
}