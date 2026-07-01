using CSharpFunctionalExtensions;
using HIMS.Data;
using HIMS.Entities;
using HIMS.Interfaces;
using HIMS.Models;
using Microsoft.EntityFrameworkCore;
using System.Transactions;

namespace HIMS.Services
{
    public class ProductService : IProductService
    {
        #region Fields

        private readonly AppDbContext Context;

        #endregion

        #region Constructor

        public ProductService(AppDbContext context)
        {
            Context = context;
        }

        #endregion

        #region Public Properties

        public async Task<List<Product>> GetProductsAsync()
        {
            return await Context.Products.AsNoTracking().ToListAsync();
        }

        public async Task<Result> AddProductAsync(ProductRequestServiceModel serviceModel)
        {
            using var transactions = await Context.Database.BeginTransactionAsync();
            try
            {
                var product = new Product()
                {
                    Name = serviceModel.Name,
                    Price = serviceModel.Price,
                    Description = serviceModel.Description,
                    ProductType = serviceModel.ProductType,
                    Quantity = serviceModel.Quantity,
                };

                foreach (var item in serviceModel.ProductDetails)
                {
                    product.ProductDetails.Add(new ProductDetail()
                    {
                        Country = item.Country,
                        Manufacturer = item.Manufacturer,
                    });
                }

                await Context.Products.AddAsync(product);
                var response = await Context.SaveChangesAsync();

                await transactions.CommitAsync();
                if (response > 0)
                {
                    return Result.Success();
                }
                else
                {
                    await transactions.RollbackAsync();
                    return Result.Failure("Fail to save record");
                }
            }
            catch (Exception ex)
            {
                await transactions.RollbackAsync();
                return Result.Failure("Fail to save record");
            }
        }

        public async Task<Product?> GetProductById(long productId)
        {
            return await Context.Products.AsNoTracking().FirstOrDefaultAsync(x => x.Id == productId);
        }

        public async Task RemoveProduct(long productId)
        {
            var entity = await Context.Products.FirstOrDefaultAsync(x => x.Id == productId);
            if (entity != null)
            {
                Context.Products.Remove(entity);
                var response = await Context.SaveChangesAsync();

            }
        }

        #endregion


    }
}
