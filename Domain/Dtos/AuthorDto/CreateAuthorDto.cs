using System.ComponentModel.DataAnnotations;

namespace Domain.Dtos;

public class CreateAuthorDto
{
    [Required]
    [MinLength(3)]
    public string FullName { get; set; } = null!;
}