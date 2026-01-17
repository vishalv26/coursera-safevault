using System.ComponentModel.DataAnnotations;

namespace SafeVault.Backend.Models
{
    public class Secret
    {
        public int Id { get; set; }

        [Required]
        [StringLength(150, MinimumLength = 3)]
        public string? Key { get; set; }

        [Required]
        [StringLength(2000, MinimumLength = 1)]
        public string? Value { get; set; }

        // Optional: Owner or metadata
        public string? Owner { get; set; }
    }
}
