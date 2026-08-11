using GeekShopping.ProductAPI.Data.ValueObjects;

namespace GeekShopping.ProductAPI.Repository
{
    public interface IProductRepository
    {
        Task<IEnumerable<ProductResponseVO>> FindAll();
        Task<ProductResponseVO> FindById(long id);
        Task<ProductResponseVO> Create(ProductVO product);
        Task<ProductResponseVO> Update(long id, ProductVO product);
        Task<bool> Delete(long id);
    }
}
