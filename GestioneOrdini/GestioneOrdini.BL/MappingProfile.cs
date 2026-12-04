using AutoMapper;
using GestioneOrdini.Models.Entities;
using GestioneOrdini.Models.Dto.Customer;
using GestioneOrdini.Models.Dto.Order;
using GestioneOrdini.Models.Dto.Auth;

namespace GestioneOrdini.BL
{
    public class MappingProfile : Profile
    {
        public MappingProfile()
        {
            CreateMap<RegisterDto, User>()
              .ForMember(dest => dest.PasswordHash, opt => opt.Ignore()); // password hashata gestita manualmente

            CreateMap<UserCreateDto, User>().ReverseMap();

            CreateMap<User, UserReadDto>();
            CreateMap<User, LoginDto>().ReverseMap();

            // Mappatura Customer <-> DTO
            CreateMap<Customer, CustomerCreateDto>().ReverseMap();
            CreateMap<Customer, CustomerUpdateDto>().ReverseMap();
            CreateMap<CustomerUpdateDto, CustomerCreateDto>(); // serve per la put
            CreateMap<Customer, CustomerReadDto>();

            // Mappatura Order <-> DTO
            CreateMap<Order, OrderCreateDto>().ReverseMap();
            CreateMap<Order, OrderUpdateDto>().ReverseMap();
            CreateMap<OrderUpdateDto, OrderCreateDto>(); // serve per la put
            CreateMap<Order, OrderReadDto>();
        }
    }
}
