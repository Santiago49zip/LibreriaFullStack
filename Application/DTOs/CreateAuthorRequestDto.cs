using System.ComponentModel.DataAnnotations;

namespace Application.DTOs.Authors;

public class CreateAuthorRequestDto
{
    [Required]
    [MaxLength(100)]
    public string Name { get; set; }

    [Required]
    [MaxLength(100)]
    public string LastName { get; set; }

    public DateTime? BirthDate { get; set; }

    [MaxLength(100)]
    public string? Country { get; set; }

    [MaxLength(500)]
    public string? Biography { get; set; }
}