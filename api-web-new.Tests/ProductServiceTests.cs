using api_web_new.Services;

namespace api_web_new.Tests
{
    public class ProductServiceTests
    {
        [Fact]
        public async Task GetAll_ReturnsDefaultProduct()
        {
            var service = new ProductService();

            var result = await service.GetAll();

            Assert.NotNull(result);
            Assert.Equal(1, result.Id);
            Assert.Equal("iPhone 16 Pro", result.Name);
        }
    }
}
