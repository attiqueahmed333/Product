using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace HIMS.Entities
{
    public class ProductDetail : BaseEntity
    {
        public long ProductId { get; set; }

        [MaxLength(500)]
        public string? Manufacturer { get; set; }

        [MaxLength(500)]
        public string? Country { get; set; }

        public Product Product { get; set; } = null!;
    }
}
