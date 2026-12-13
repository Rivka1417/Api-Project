using AutoMapper;
using DTOs;
using Entity;

namespace hw_3
{
    public class AutoMapping:Profile
    {
        public AutoMapping()
        {
            CreateMap<User, UserDTOResponse>();
            CreateMap<UserDtoRequest,User>();
            CreateMap<UserDTOLogin, User>();
            CreateMap<User, UserDTOResponseLogin>();
            CreateMap<Product, ProductDTOResponse>();
            CreateMap<Category, CategoryDTOResponse>();
            CreateMap<OrderDTORequest, Order>();
            CreateMap<OrderItemDto, OrderItem>().ReverseMap();
            CreateMap<Order, OrderDTOResponse>();





        }
    }
}
