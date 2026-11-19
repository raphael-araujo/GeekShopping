using GeekShopping.CartAPI.Data.ValueObjects;
using System.Net;
using System.Text.Json;

namespace GeekShopping.CartAPI.Repository
{
    public class CouponRepository(HttpClient? httpClient) : ICouponRepository
    {
        private readonly HttpClient? _httpClient = httpClient;

        public async Task<CouponVO> FindCouponByCouponCode(string couponCode, string token)
        {
            _httpClient.DefaultRequestHeaders.Authorization = new System.Net.Http.Headers.AuthenticationHeaderValue("Bearer", token);
            var response = await _httpClient.GetAsync($"api/v1/coupon/{couponCode}");
            var content = await response.Content.ReadAsStringAsync();

            if (response.StatusCode != HttpStatusCode.OK) 
                return new CouponVO();
            
            return JsonSerializer.Deserialize<CouponVO>(content, new JsonSerializerOptions
            { PropertyNameCaseInsensitive = true });

        }
    }
}
