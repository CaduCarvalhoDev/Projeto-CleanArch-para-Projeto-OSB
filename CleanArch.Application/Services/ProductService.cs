using AutoMapper;
using CleanArch.Application.DTOs;
using CleanArch.Application.Interfaces;
using CleanArch.Domain.Entities;
using CleanArch.Domain.Interfaces;

namespace CleanArch.Application.Services;

public class ProductService : IProductService
{
    private readonly IProductRepository _productRepository;
    private readonly IMapper _mapper;

    public ProductService(IProductRepository productRepository, IMapper mapper)
    {
        _productRepository = productRepository;
        _mapper = mapper;
    }

    public async Task<IEnumerable<ProductDTO>> GetProducts()
    {
        var entities = await _productRepository.GetProductsAsync();
        return _mapper.Map<IEnumerable<ProductDTO>>(entities);
    }

    public async Task<ProductDTO?> GetById(int id)
    {
        var entity = await _productRepository.GetByIdAsync(id);
        return _mapper.Map<ProductDTO>(entity);
    }

    public async Task Add(ProductDTO productDto)
    {
        var entity = _mapper.Map<Product>(productDto);
        await _productRepository.CreateAsync(entity);
    }

    public async Task Update(ProductDTO productDto)
    {
        var entity = _mapper.Map<Product>(productDto);
        await _productRepository.UpdateAsync(entity);
    }

    public async Task Remove(int id)
    {
        await _productRepository.DeleteAsync(id);
    }
}