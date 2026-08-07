using AutoMapper;
using GeekShopping.ProductAPI.Data.ValueObjects;
using GeekShopping.ProductAPI.Model;
using GeekShopping.ProductAPI.Model.Context;
using Microsoft.EntityFrameworkCore;

namespace GeekShopping.ProductAPI.Repository
{
    public class ProductRepository(MySQLContext context, IMapper mapper) : IProductRepository
    {
        private readonly MySQLContext _context = context;
        private readonly IMapper _mapper = mapper;

        public async Task<IEnumerable<ProductVO>> FindAll()
        {
            List<Product> products = await _context.Products.ToListAsync();
            return _mapper.Map<List<ProductVO>>(products);
        }

        public async Task<ProductVO> FindById(int id)
        {
            Product? product = await _context.Products.Where(p => p.Id == id).FirstOrDefaultAsync();
            return _mapper.Map<ProductVO>(product);
        }

        public async Task<ProductVO> Create(ProductVO product)
        {
            Product entity = _mapper.Map<Product>(product);
            _context.Products.Add(entity);
            await _context.SaveChangesAsync();
            return _mapper.Map<ProductVO>(entity);
        }

        public async Task<ProductVO> Update(ProductVO product)
        {
            Product entity = _mapper.Map<Product>(product);
            _context.Products.Update(entity);
            await _context.SaveChangesAsync();
            return _mapper.Map<ProductVO>(entity);
        }

        public async Task<bool> Delete(int id)
        {
            Product? product = await _context.Products.Where(p => p.Id == id).FirstOrDefaultAsync();
            if (product == null) return false;

            _context.Products.Remove(product);
            await _context.SaveChangesAsync();
            return true;
        }
    }
}
