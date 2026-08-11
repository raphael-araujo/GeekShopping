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

        public async Task<IEnumerable<ProductResponseVO>> FindAll()
        {
            List<Product> products = await _context.Products.ToListAsync();
            return _mapper.Map<List<ProductResponseVO>>(products);
        }

        public async Task<ProductResponseVO> FindById(long id)
        {
            Product? product = await _context.Products.Where(p => p.Id == id).FirstOrDefaultAsync();
            return _mapper.Map<ProductResponseVO>(product);
        }

        public async Task<ProductResponseVO> Create(ProductVO product)
        {
            Product entity = _mapper.Map<Product>(product);
            _context.Products.Add(entity);
            await _context.SaveChangesAsync();
            return _mapper.Map<ProductResponseVO>(entity);
        }

        public async Task<ProductResponseVO> Update(long id, ProductVO product)
        {
            Product existingProduct = await _context.Products.FindAsync(id)
                ?? throw new KeyNotFoundException($"Product with ID {id} not found.");
            existingProduct = _mapper.Map(product, existingProduct);

            await _context.SaveChangesAsync();
            return _mapper.Map<ProductResponseVO>(existingProduct);
        }

        public async Task<bool> Delete(long id)
        {
            Product? product = await _context.Products.Where(p => p.Id == id).FirstOrDefaultAsync();
            if (product == null) return false;

            _context.Products.Remove(product);
            await _context.SaveChangesAsync();
            return true;
        }
    }
}
