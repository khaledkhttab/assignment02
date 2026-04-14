using assignment02.DTOs;
using assignment02.Entities;
using AutoMapper;
using WebApplication1.Entities;
using static System.Runtime.InteropServices.JavaScript.JSType;

public class ProductProfile : Profile
{
    public ProductProfile()
    {
        CreateMap<Product, ProductDto>()
            .ForMember(dest => dest.CategoryName,
                opt => opt.MapFrom(src => src.Category.Name));

        CreateMap<CreateProductDto, Product>();
        CreateMap<UpdateProductDto, Product>();
    }
}