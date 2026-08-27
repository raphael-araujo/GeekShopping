using GeekShopping.ProductAPI.Data.ValueObjects;
using GeekShopping.ProductAPI.Repository;
using GeekShopping.ProductAPI.Utils;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace GeekShopping.ProductAPI.Controllers
{
    [Route("api/v1/[controller]")]
    [ApiController]
    public class ProductController(IProductRepository repository) : ControllerBase
    {
        private readonly IProductRepository _repository = repository ?? throw new ArgumentNullException(nameof(repository));

        [HttpGet]
        [Authorize]
        public async Task<ActionResult<IEnumerable<ProductResponseVO>>> FindAll()
        {
            var products = await _repository.FindAll();
            return Ok(products);
        }

        [HttpGet("{id}")]
        [Authorize]
        public async Task<ActionResult<ProductResponseVO>> FindById(long id)
        {
            var product = await _repository.FindById(id);
            if (product == null)
                return NotFound($"Product with ID {id} not found");
            return Ok(product);
        }

        [HttpPost]
        [Authorize]
        public async Task<ActionResult<ProductResponseVO>> Create([FromBody] ProductVO productVO)
        {
            if (productVO == null)
                return BadRequest();
            var createdProduct = await _repository.Create(productVO);
            return Ok(createdProduct);
        }

        [HttpPut("{id}")]
        [Authorize]
        public async Task<ActionResult<ProductResponseVO>> Update(long id, [FromBody] ProductVO productVO)
        {
            var product = await _repository.FindById(id);
            if (product == null)
                return NotFound($"Product with ID {id} not found");

            var updatedProduct = await _repository.Update(id, productVO);
            return Ok(updatedProduct);
        }

        [HttpDelete("{id}")]
        [Authorize(Roles = Role.Admin)]
        public async Task<ActionResult> Delete(long id)
        {
            var status = await _repository.Delete(id);
            if (!status)
                return BadRequest();
            return NoContent();
        }

    }
}
