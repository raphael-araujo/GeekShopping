using AutoMapper;
using GeekShopping.CouponAPI.Data.ValueObjects;

using GeekShopping.CouponAPI.Model;

namespace GeekShopping.CouponAPI.Config
{
    public class MappingConfig
    {
        public static MapperConfiguration RegisterMaps(ILoggerFactory loggerFactory)
        {
            var mappingConfig = new MapperConfiguration(config =>
            {
                config.CreateMap<CouponVO, Coupon>().ReverseMap();
            }, loggerFactory);
            return mappingConfig;
        }
    }
}