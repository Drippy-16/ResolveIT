using ResolveIT.API.Enums;
using System.ComponentModel.DataAnnotations;

namespace ResolveIT.API.DTOs;

public class UpdateTicketDto
{
    [Required]
    [StringLength(100, MinimumLength = 5)]
    public string Title { get; set; } = string.Empty;
    [Required]
    [StringLength(1000, MinimumLength = 10)]
    public string Description { get; set; } = string.Empty;
    [Required]
    [EnumDataType(typeof(TicketPriority))]
    public TicketPriority? Priority { get; set; }
}