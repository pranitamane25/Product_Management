using AutoMapper;
using Product_Management.Application.DTOs;
using Product_Management.Domain.Entities;
using Product_Management.Application.item;

namespace Product_Management.Application.Mapping;

public class ProductProfile : Profile
{
    public ProductProfile()
    {
        // Product
        CreateMap<Product, ProductDto>().ReverseMap();

        CreateMap<CreateProductDto, Product>();

        CreateMap<UpdateProductDto, Product>();

        // Item
        CreateMap<Item, ItemDto>().ReverseMap();
    }
}