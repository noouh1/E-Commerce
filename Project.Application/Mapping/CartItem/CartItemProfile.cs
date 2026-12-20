using AutoMapper;
using Project.Application.Features.CartItem.Dtos;

namespace Project.Application.Mapping.CartItem;

public class CartItemProfile : Profile
{
    public CartItemProfile()
    {
        CreateMap<Domain.Models.CartItem.CartItem, CartItemDto>()
            .ForMember(d => d.ProductName, o => o.MapFrom(s => s.Product == null ? string.Empty : s.Product.Name));
    }
}
