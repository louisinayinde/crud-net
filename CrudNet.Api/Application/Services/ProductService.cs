using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Application.Interfaces;
using Application.DTOs;
using Domain.Interfaces;
using AutoMapper;
using Domain.Entities;
public class ProductService : IProductService
{
    private readonly IProductRepository _productRepository;
    private readonly IMapper _mapper;
    public ProductService(IProductRepository productRepository, IMapper mapper)
    {
        _productRepository = productRepository;
        _mapper = mapper;
    }
    public async Task AddAsync(CreateProductDto product) => await _productRepository.AddAsync(_mapper.Map<Product>(product));
    
    public async Task DeleteAsync(int id)=> await _productRepository.DeleteAsync(id);
    public async Task<List<ProductDto>> GetAllAsync() => _mapper.Map<List<ProductDto>>(await _productRepository.GetAllAsync());
    public async Task<ProductDto> GetAsync(int id) => _mapper.Map<ProductDto>(await _productRepository.GetAsync(id));

    public async Task UpdateAsync(UpdateProductDto product) => await _productRepository.UpdateAsync(_mapper.Map<Product>(product));
}