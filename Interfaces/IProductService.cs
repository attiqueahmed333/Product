using CSharpFunctionalExtensions;
using HIMS.Entities;
using HIMS.Models;

namespace HIMS.Interfaces
{
    public interface IProductService
    {
        Task<List<Product>> GetProductsAsync();

        Task<Result> AddProductAsync(ProductRequestServiceModel serviceModel);

        Task<Product?> GetProductById(long productId);
    }
}
