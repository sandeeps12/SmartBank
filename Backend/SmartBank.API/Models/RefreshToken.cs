
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace SmartBank.API.Models;

[Table("RefreshTokens")]
public class RefreshToken
{
    [Key]
    public int Id { get; set; }

    [Required]
    public int UserId { get; set; }

    [Required]
    [MaxLength(500)]
    public string TokenHash { get; set; } = string.Empty;

    [Required]
    public DateTime CreatedAtUtc { get; set; }

    [Required]
    public DateTime ExpiresAtUtc { get; set; }

    public DateTime? RevokedAtUtc { get; set; }

    [MaxLength(500)]
    public string ReplacedByTokenHash { get; set; }

    [MaxLength(100)]
    public string CreatedByIp { get; set; }

    [MaxLength(100)]
    public string RevokedByIp { get; set; }

    [NotMapped]
    public bool IsExpired => DateTime.Now >= ExpiresAtUtc;

    [NotMapped]
    public bool IsRevoked => RevokedAtUtc.HasValue;

    [NotMapped]
    public bool IsActive => !IsExpired && !IsRevoked;
}
