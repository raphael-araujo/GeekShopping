using GeekShopping.Web.Controllers;
using GeekShopping.Web.Models;
using GeekShopping.Web.Services.IServices;
using Microsoft.AspNetCore.Mvc;

namespace GeekShopping.Web.Tests;

public class WebTests
{
    [Fact]
    public async Task ProductIndex_ReturnsAllProductsInView()
    {
        var products = new[] { CreateProduct(1), CreateProduct(2) };
        var productService = new StubProductService { Products = products };
        var controller = new ProductController(productService);

        var result = await controller.ProductIndex();

        var view = Assert.IsType<ViewResult>(result);
        Assert.Same(products, view.Model);
        Assert.Equal(1, productService.FindAllCallCount);
    }

    [Fact]
    public async Task ProductCreate_ReturnsCreateView()
    {
        var controller = new ProductController(new StubProductService());

        var result = await controller.ProductCreate();

        Assert.IsType<ViewResult>(result);
    }

    [Fact]
    public async Task HomeIndex_ReturnsAllProductsInView()
    {
        var products = new[] { CreateProduct(1), CreateProduct(2) };
        var productService = new StubProductService { Products = products };
        var controller = new HomeController(productService, new StubCartService());

        var result = await controller.Index();

        var view = Assert.IsType<ViewResult>(result);
        Assert.Same(products, view.Model);
    }

    [Fact]
    public void HomePrivacy_ReturnsView()
    {
        var controller = new HomeController(new StubProductService(), new StubCartService());

        var result = controller.Privacy();

        Assert.IsType<ViewResult>(result);
    }

    [Fact]
    public void SubstringName_ReturnsOriginalNameWhenItIsShort()
    {
        var product = CreateProduct(1);
        product.Name = "Notebook";

        Assert.Equal("Notebook", product.SubstringName());
    }

    [Fact]
    public void SubstringName_TruncatesNamesWithMoreThanTwentyFourCharacters()
    {
        var product = CreateProduct(1);
        product.Name = "EsteNomeTemMaisDeVinteECincoCaracteres";

        Assert.Equal("EsteNomeTemMaisDeVint...", product.SubstringName());
        Assert.Equal(24, product.SubstringName().Length);
    }

    [Fact]
    public void SubstringDescription_TruncatesDescriptionsWithMoreThan354Characters()
    {
        var product = CreateProduct(1);
        product.Description = new string('A', 355);

        var result = product.SubstringDescription();

        Assert.Equal(355, result.Length);
        Assert.EndsWith("...", result);
    }

    [Fact]
    public void SubstringDescription_ReturnsOriginalDescriptionWhenItIsShort()
    {
        var product = CreateProduct(1);
        product.Description = "Descrição curta";

        Assert.Equal("Descrição curta", product.SubstringDescription());
    }

    private static ProductViewModel CreateProduct(long id) => new()
    {
        Id = id,
        Name = "Produto",
        Price = 25.50m,
        Description = "Descrição do produto",
        CategoryName = "Categoria",
        ImageUrl = "https://example.com/product.png"
    };

    private sealed class StubProductService : IProductService
    {
        public IEnumerable<ProductViewModel> Products { get; set; } = [];
        public int FindAllCallCount { get; private set; }

        public Task<IEnumerable<ProductViewModel>> FindAllProducts(string token)
        {
            FindAllCallCount++;
            return Task.FromResult(Products);
        }

        public Task<ProductViewModel> FindProductById(long id, string token) =>
            Task.FromResult(CreateProduct(id));

        public Task<ProductViewModel> CreateProduct(ProductViewModel product, string token) =>
            Task.FromResult(product);

        public Task<ProductViewModel> UpdateProduct(long id, ProductViewModel product, string token) =>
            Task.FromResult(product);

        public Task<bool> DeleteProductById(long id, string token) =>
            Task.FromResult(true);

        private static ProductViewModel CreateProduct(long id) => new()
        {
            Id = id,
            Name = "Produto",
            Price = 25.50m,
            Description = "Descrição do produto",
            CategoryName = "Categoria",
            ImageUrl = "https://example.com/product.png"
        };
    }

    private sealed class StubCartService : ICartService
    {
        public Task<CartViewModel> FindCartByUserId(string userId, string token) =>
            Task.FromResult(new CartViewModel());

        public Task<CartViewModel> AddItemToCart(CartViewModel cart, string token) =>
            Task.FromResult(cart);

        public Task<CartViewModel> UpdateCart(CartViewModel cart, string token) =>
            Task.FromResult(cart);

        public Task<bool> RemoveFromCart(long cartDetailsId, string token) =>
            Task.FromResult(true);

        public Task<bool> ApplyCoupon(CartViewModel cart, string token) =>
            Task.FromResult(true);

        public Task<bool> RemoveCoupon(string userId, string token) =>
            Task.FromResult(true);

        public Task<bool> ClearCart(string userId, string token) =>
            Task.FromResult(true);

        public Task<object> Checkout(CartHeaderViewModel cartHeader, string token) =>
            Task.FromResult(new object());
    }
}
