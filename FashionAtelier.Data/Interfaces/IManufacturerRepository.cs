using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using FashionAtelier.Shared.DTOs;

namespace FashionAtelier.Data.Interfaces
{
    public interface IManufacturerRepository
    {
        List<ManufacturerDto> GetAll();

        void Add(ManufacturerDto manufacturer);
    }
}