using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace FashionAtelier.Shared.DTOs
{
    public class FabricDto
    {
        public int Id { get; set; }

        public string FabricNumber { get; set; }

        public string Name { get; set; }

        public int ManufacturerId { get; set; }

        public string ManufacturerName { get; set; }

        public decimal Width { get; set; }

        public decimal PricePerMeter { get; set; }

        public string Color { get; set; }

        public decimal StockMeters { get; set; }
    }
}
