using System.Collections.Generic;
using FashionAtelier.Shared.DTOs;

namespace FashionAtelier.Data.Interfaces
{
    public interface IModelRepository
    {
        List<FashionModelDto> GetAll();

        FashionModelDto GetById(int id);

        void Add(FashionModelDto model);

        void Update(FashionModelDto model);

        void Delete(int id);
    }
}