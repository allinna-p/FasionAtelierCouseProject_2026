using System;

namespace FashionAtelier.Shared.DTOs
{
    public class FittingDto
    {
        public int Id { get; set; }

        public int OrderId { get; set; }

        public int FittingNumber { get; set; }

        public DateTime FittingDate { get; set; }

        public string Notes { get; set; }

        public string ClientName { get; set; }

        public string ModelName { get; set; }
    }
}