using AutoMapper;
using GeekShopping.CouponAPI.Data.ValueObjects;
using GeekShopping.CouponAPI.Model;

namespace GeekShopping.CouponAPI.Config
{
    public class MappingProfile : Profile
    {
        public MappingProfile()
        {
            CreateMap<CouponVO, Coupon>().ReverseMap();
            CreateMap<CouponVO, Coupon>().ReverseMap();
        }
    }
}
