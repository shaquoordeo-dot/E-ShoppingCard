using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace auto.ecom.api.Model
{
    [Table("Orders")]
    public class Order
    {
        [Key, DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public long Id { get; set; }

        [Required]
        [MinLength(1)]
        [MaxLength(30)]
        public string OrderNumber { get; set; } = string.Empty;

        [Required]
        public long CustomerId { get; set; }

        [Required]
        [MinLength(1)]
        [MaxLength(30)]
        public string Status { get; set; } = "Pending";

        [Required]
        [Range(typeof(decimal), "0", "9999999999999999.99")]
        [Column(TypeName = "decimal(18,2)")]
        public decimal Subtotal { get; set; }

        [Required]
        [Range(typeof(decimal), "0", "9999999999999999.99")]
        [Column(TypeName = "decimal(18,2)")]
        public decimal ShippingAmount { get; set; }

        [Required]
        [Range(typeof(decimal), "0", "9999999999999999.99")]
        [Column(TypeName = "decimal(18,2)")]
        public decimal TaxAmount { get; set; }

        [Required]
        [Range(typeof(decimal), "0", "9999999999999999.99")]
        [Column(TypeName = "decimal(18,2)")]
        public decimal Total { get; set; }

        [Required]
        [StringLength(3, MinimumLength = 3)]
        public string CurrencyCode { get; set; } = "USD";

        [Required]
        [MinLength(1)]
        [MaxLength(200)]
        public string ShippingRecipient { get; set; } = string.Empty;

        [MaxLength(30)]
        public string? ShippingPhone { get; set; }

        [Required]
        [MinLength(1)]
        [MaxLength(200)]
        public string ShippingAddressLine1 { get; set; } = string.Empty;

        [MaxLength(200)]
        public string? ShippingAddressLine2 { get; set; }

        [Required]
        [MinLength(1)]
        [MaxLength(100)]
        public string ShippingCity { get; set; } = string.Empty;

        [MaxLength(100)]
        public string? ShippingStateRegion { get; set; }

        [Required]
        [MinLength(1)]
        [MaxLength(20)]
        public string ShippingPostalCode { get; set; } = string.Empty;

        [Required]
        [StringLength(2, MinimumLength = 2)]
        public string ShippingCountryCode { get; set; } = string.Empty;

        [Required]
        public DateTime CreatedUtc { get; set; }

        public DateTime? UpdatedUtc { get; set; }

        public ICollection<OrderItem> Items { get; set; } = new List<OrderItem>();
    }
}
