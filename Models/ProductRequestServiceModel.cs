using HIMS.Entities;
using HIMS.Enums;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace HIMS.Models
{
    public class ProductRequestServiceModel
    {
        public string Name { get; set; } = string.Empty;

        public string? Description { get; set; }

        public decimal Price { get; set; }

        public int Quantity { get; set; }

        public ProductType ProductType { get; set; }

        public List<ProductDetailServiceModel> ProductDetails { get; set; } = new();

        public class ProductDetailServiceModel
        {
            public string? Manufacturer { get; set; }

            public string? Country { get; set; }
        }
    }
}
