using ResolveIT.API.Enums;
using System.ComponentModel.DataAnnotations;

namespace ResolveIT.API.DTOs;

public class UpdateTicketStatusDto
{
    [Required]
    [EnumDataType(typeof(TicketStatus))]
    public TicketStatus? Status { get; set; }

}