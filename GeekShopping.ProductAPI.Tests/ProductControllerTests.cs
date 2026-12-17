using GeekShopping.ProductAPI.Controllers;
using GeekShopping.ProductAPI.Data.ValueObjects;
using GeekShopping.ProductAPI.Repository;
using Microsoft.AspNetCore.Mvc;
using System.ComponentModel.DataAnnotations;

namespace GeekShopping.ProductAPI.Tests;

public class ProductControllerTests
{
    [Fact]
    public async Task FindAll_ReturnsProductsFromRepository()
    {
        var products = new[] { CreateResponse(1), CreateResponse(2) };
        var repository = new StubProductRepository { Products = products };
        var controller = new ProductController(repository);

        var result = await controller.FindAll();

        var response = Assert.IsType<OkObjectResult>(result.Result);
        Assert.Same(products, response.Value);
        Assert.Equal(1, repository.FindAllCallCount);
    }

    [Fact]
    public async Task FindById_ReturnsNotFoundWhenProductDoesNotExist()
    {
        var controller = new ProductController(new StubProductRepository());

        var result = await controller.FindById(42);

        var response = Assert.IsType<NotFoundObjectResult>(result.Result);
        Assert.Equal("Product with ID 42 not found", response.Value);
    }

    [Fact]
    public async Task Create_ReturnsCreatedProductFromRepository()
    {
        var product = CreateProduct();
        var createdProduct = CreateResponse(7);
        var repository = new StubProductRepository { ProductToReturn = createdProduct };
        var controller = new ProductController(repository);

        var result = await controller.Create(product);

        var response = Assert.IsType<OkObjectResult>(result.Result);
        Assert.Same(createdProduct, response.Value);
        Assert.Same(product, repository.ProductToCreate);
    }

    [Fact]
    public async Task Update_ReturnsNotFoundAndDoesNotUpdateWhenProductDoesNotExist()
    {
        var repository = new StubProductRepository();
        var controller = new ProductController(repository);

        var result = await controller.Update(42, CreateProduct());

        var response = Assert.IsType<NotFoundObjectResult>(result.Result);
        Assert.Equal("Product with ID 42 not found", response.Value);
        Assert.Null(repository.ProductToUpdate);
    }

    [Fact]
    public async Task Update_ReturnsUpdatedProductWhenProductExists()
    {
        var existingProduct = CreateResponse(42);
        var updatedProduct = CreateResponse(42, "Updated product");
        var repository = new StubProductRepository
        {
            ProductToReturn = existingProduct,
            UpdatedProductToReturn = updatedProduct
        };
        var product = CreateProduct("Updated product");
        var controller = new ProductController(repository);

        var result = await controller.Update(42, product);

        var response = Assert.IsType<OkObjectResult>(result.Result);
        Assert.Same(updatedProduct, response.Value);
        Assert.Equal(42, repository.UpdatedId);
        Assert.Same(product, repository.ProductToUpdate);
    }

    [Fact]
    public async Task Delete_ReturnsBadRequestWhenRepositoryCannotDeleteProduct()
    {
        var controller = new ProductController(new StubProductRepository { DeleteResult = false });

        var result = await controller.Delete(42);

        Assert.IsType<BadRequestResult>(result);
    }

    [Fact]
    public async Task Delete_ReturnsNoContentWhenRepositoryDeletesProduct()
    {
        var repository = new StubProductRepository { DeleteResult = true };
        var controller = new ProductController(repository);

        var result = await controller.Delete(42);

        Assert.IsType<NoContentResult>(result);
        Assert.Equal(42, repository.DeletedId);
    }

    [Fact]
    public void ProductVO_RejectsPriceOutsideAllowedRange()
    {
        var product = CreateProduct();
        product.Price = 0;
        var validationResults = new List<ValidationResult>();

        var isValid = Validator.TryValidateProperty(
            product.Price,
            new ValidationContext(product) { MemberName = nameof(product.Price) },
            validationResults);

        Assert.False(isValid);
        Assert.Contains(validationResults, result => result.MemberNames.Contains(nameof(product.Price)));
    }

    private static ProductVO CreateProduct(string name = "Product") => new()
    {
        Name = name,
        Price = 25.50m,
        Description = "Product description",
        CategoryName = "Category",
        ImageUrl = "https://example.com/product.png"
    };

    private static ProductResponseVO CreateResponse(long id, string name = "Product") => new()
    {
        Id = id,
        Name = name,
        Price = 25.50m,
        Description = "Product description",
        CategoryName = "Category",
        ImageUrl = "https://example.com/product.png"
    };

    private sealed class StubProductRepository : IProductRepository
    {
        public IEnumerable<ProductResponseVO> Products { get; set; } = [];
        public ProductResponseVO? ProductToReturn { get; set; }
        public ProductResponseVO? UpdatedProductToReturn { get; set; }
        public ProductVO? ProductToCreate { get; private set; }
        public ProductVO? ProductToUpdate { get; private set; }
        public long? UpdatedId { get; private set; }
        public long? DeletedId { get; private set; }
        public bool DeleteResult { get; set; }
        public int FindAllCallCount { get; private set; }

        public Task<IEnumerable<ProductResponseVO>> FindAll()
        {
            FindAllCallCount++;
            return Task.FromResult(Products);
        }

        public Task<ProductResponseVO> FindById(long id) =>
            Task.FromResult(ProductToReturn!);

        public Task<ProductResponseVO> Create(ProductVO product)
        {
            ProductToCreate = product;
            return Task.FromResult(ProductToReturn!);
        }

        public Task<ProductResponseVO> Update(long id, ProductVO product)
        {
            UpdatedId = id;
            ProductToUpdate = product;
            return Task.FromResult(UpdatedProductToReturn!);
        }

        public Task<bool> Delete(long id)
        {
            DeletedId = id;
            return Task.FromResult(DeleteResult);
        }
    }
}
