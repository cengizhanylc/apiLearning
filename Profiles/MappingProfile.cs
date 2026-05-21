using AutoMapper;
using webApi.Models;

namespace webApi.Profiles
{
    public class MappingProfile :Profile
    {
        public MappingProfile()
        {
            CreateMap<Product, ProductDto>().ReverseMap(); // Maps Product to ProductDto
            CreateMap<ProductSaveDto, Product>(); // Maps ProductSaveDto to Product
        }
    }
}