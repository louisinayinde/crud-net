using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Application.DTOs;

namespace Application.Interfaces
{
    public interface IProductService
    {
        Task<List<ProductDto>> GetAllAsync();
        Task<ProductDto> GetAsync(int id);
        Task AddAsync(CreateProductDto product);
        Task DeleteAsync(int id);
        Task UpdateAsync(UpdateProductDto product);
    }
}