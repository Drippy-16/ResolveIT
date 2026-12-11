using Microsoft.AspNetCore.Mvc;
using ResolveIT.API.Models;
using ResolveIT.API.Enums;
using ResolveIT.API.DTO;

namespace ResolveIT.API.Controllers;

[ApiController]
[Route("api/[controller]")]
public class TicketsController : ControllerBase
{
    private static readonly List<Ticket> tickets = new()
    {
        new Ticket
        {

            Id = 1,
            Title = "Outlook not working",
            Description = "Cannot send emails",
            CreatedBy = "John",
            Priority = TicketPriority.High,
            Status = TicketStatus.Open

        },

        new Ticket
        {
            Id = 2,
            Title = "Printer offline",
            Description = "Printer is not responding",
            CreatedBy = "Sarah",
            Priority = TicketPriority.Medium,
            Status = TicketStatus.InProgress
        },

        new Ticket
        {
            Id = 3,
            Title = "Password reset",
            Description = "Unadble to login",
            CreatedBy = "Micheal",
            Priority = TicketPriority.Low,
            Status = TicketStatus.Resolved
        }
    };


    [HttpGet]
    public IActionResult GetTickets()
    {
        return Ok(tickets);
    }

    [HttpGet("{id}")]
    public IActionResult GetTicketById(int id)
    {
        var ticket = tickets.FirstOrDefault(t => t.Id == id);
        if (ticket == null)
        {
            return NotFound();
        }
        return Ok(ticket);
    }

    [HttpGet("open")]
    public IActionResult GetOpenTickets()
    {
        var openTickets = tickets.Where(t => t.Status == TicketStatus.Open).ToList();
        return Ok(openTickets);
    }


    [HttpPost]
    public IActionResult CreateTicket(CreateTicketDto dto)
    {
        int newId = tickets.Any()
            ? tickets.Max(t => t.Id) + 1
            : 1;

        var ticket = new Ticket
        {
            Id = newId,
            Title = dto.Title,
            Description = dto.Description,
            CreatedBy = dto.CreatedBy,
            Priority = dto.Priority
        };

        tickets.Add(ticket);

        return CreatedAtAction(
            nameof(GetTicketById),
            new { id = ticket.Id },
            ticket
        );
    }
}


