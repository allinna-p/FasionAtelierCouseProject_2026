namespace FashionAtelier.Server.Models
{
    public class CreateOrderRequest
    {
        public int ClientId { get; set; }
        public int TailorId { get; set; }
        public int ModelId { get; set; }
        public int FabricId { get; set; }
        public DateTime AcceptedAt { get; set; }
    }
}