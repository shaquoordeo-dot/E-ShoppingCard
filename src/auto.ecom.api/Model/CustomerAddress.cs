using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace auto.ecom.api.Model
{
    [Table("CustomerAddresses")]
    public class CustomerAddress
    {
        [Key, DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public long Id { get; set; }

        [Required]
        public long CustomerId { get; set; }

        [MaxLength(50)]
        public string? Label { get; set; }

        [Required]
        [MinLength(1)]
        [MaxLength(200)]
        public string Recipient { get; set; } = string.Empty;

        [MaxLength(30)]
        public string? Phone { get; set; }

        [Required]
        [MinLength(1)]
        [MaxLength(200)]
        public string AddressLine1 { get; set; } = string.Empty;

        [MaxLength(200)]
        public string? AddressLine2 { get; set; }

        [Required]
        [MinLength(1)]
        [MaxLength(100)]
        public string City { get; set; } = string.Empty;

        [MaxLength(100)]
        public string? StateRegion { get; set; }

        [Required]
        [MinLength(1)]
        [MaxLength(20)]
        public string PostalCode { get; set; } = string.Empty;

        [Required]
        [StringLength(2, MinimumLength = 2)]
        public string CountryCode { get; set; } = string.Empty;

        [Required]
        public bool IsDefault { get; set; }

        [Required]
        public DateTime CreatedUtc { get; set; }
    }
}
