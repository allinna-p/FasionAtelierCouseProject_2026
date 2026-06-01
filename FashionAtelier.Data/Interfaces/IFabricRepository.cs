using System.Collections.Generic;
using FashionAtelier.Shared.DTOs;

namespace FashionAtelier.Data.Interfaces
{
    public interface IFabricRepository
    {
        List<FabricDto> GetAll();

        FabricDto GetById(int id);

        void Add(FabricDto fabric);

        void Update(FabricDto fabric);

        void Delete(int id);
    }
}