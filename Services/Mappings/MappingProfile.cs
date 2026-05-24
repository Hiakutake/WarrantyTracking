using AutoMapper;
using Data.Entities;
using Services.DTOs;

namespace Services.Mappings
{
    public class MappingProfile : Profile
    {
        public MappingProfile()
        {
            CreateMap<Customer, CustomerDto>()
                .ForMember(d => d.FullName,
                    o => o.MapFrom(s => $"{s.FirstName} {s.LastName}"));

            CreateMap<CreateCustomerDto, Customer>();
            CreateMap<UpdateCustomerDto, Customer>()
                .ForAllMembers(o => o.Condition((_, _, src) => src != null));

            CreateMap<Warranty, WarrantyDto>()
                .ForMember(d => d.EndDate,
                    o => o.MapFrom(s => s.StartDate.AddMonths(s.DurationMonths)));

            CreateMap<CreateWarrantyDto, Warranty>();
            CreateMap<UpdateWarrantyDto, Warranty>()
                .ForAllMembers(o => o.Condition((_, _, src) => src != null));

            CreateMap<Product, ProductDto>();
            CreateMap<CreateProductDto, Product>();

            CreateMap<Manufacturer, ManufacturerDto>();
            CreateMap<CreateManufacturerDto, Manufacturer>();

            CreateMap<Product, ProductDto>();
            CreateMap<CreateProductDto, Product>();

            CreateMap<Store, StoreDto>();
            CreateMap<CreateStoreDto, Store>();

            CreateMap<Warranty, WarrantyDto>()
                .ForMember(d => d.EndDate, o => o.MapFrom(s => s.StartDate.AddMonths(s.DurationMonths)));
            CreateMap<CreateWarrantyDto, Warranty>();
            CreateMap<UpdateWarrantyDto, Warranty>()
                .ForAllMembers(o => o.Condition((_, _, src) => src != null));

            CreateMap<Purchase, PurchaseDto>()
                .ForMember(d => d.Items, o => o.MapFrom(s => s.PurchaseItems));

            CreateMap<PurchaseItem, PurchaseItemDto>()
                .ForMember(d => d.TotalPrice, o => o.MapFrom(s => s.Quantity * s.UnitPrice));

            CreateMap<CreatePurchaseDto, Purchase>();
            CreateMap<CreatePurchaseItemDto, PurchaseItem>();
        }
    }
}