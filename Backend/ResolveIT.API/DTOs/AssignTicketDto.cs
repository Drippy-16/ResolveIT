using System.ComponentModel.DataAnnotations;

namespace ResolveIT.API.DTOs;

public class AssignTicketDto
{
    [Required]
    [StringLength(100, MinimumLength = 2)]
    public string AssignedTo { get; set; } = string.Empty;
}