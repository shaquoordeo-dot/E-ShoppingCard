using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace auto.ecom.api.Model
{
    [Table("Payments")]
    public class Payment
    {
        [Key, DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public long Id { get; set; }

        [Required]
        public long OrderId { get; set; }

        [Required]
        [MinLength(1)]
        [MaxLength(50)]
        public string Provider { get; set; } = string.Empty;

        [MaxLength(200)]
        public string? ProviderTransactionId { get; set; }

        [Required]
        [MinLength(1)]
        [MaxLength(30)]
        public string Status { get; set; } = "Pending";

        [Required]
        [Range(typeof(decimal), "0", "9999999999999999.99")]
        [Column(TypeName = "decimal(18,2)")]
        public decimal Amount { get; set; }

        [Required]
        [StringLength(3, MinimumLength = 3)]
        public string CurrencyCode { get; set; } = string.Empty;

        [Required]
        public DateTime CreatedUtc { get; set; }

        public DateTime? UpdatedUtc { get; set; }
    }
}
