using Microsoft.AspNetCore.Mvc;
using ResolveIT.API.Models;
using ResolveIT.API.Enums;
using ResolveIT.API.DTOs;

namespace ResolveIT.API.Controllers;

[ApiController]
[Route("api/[controller]")]
public class TicketsController : ControllerBase
{
    private bool IsValidStatusTransition(TicketStatus currentStatus, TicketStatus newStatus)
    {
        if (currentStatus == newStatus)
        {
            return true;
        }

        switch (currentStatus)
        {
            case TicketStatus.Open:
                return newStatus == TicketStatus.InProgress;
            case TicketStatus.InProgress:
                return newStatus == TicketStatus.Pending || newStatus == TicketStatus.Resolved;
            case TicketStatus.Pending:
                return newStatus == TicketStatus.InProgress;
            case TicketStatus.Resolved:
                return newStatus == TicketStatus.Closed || newStatus == TicketStatus.InProgress;
            case TicketStatus.Closed:
                return false;
            default:
                return false;
        }
    }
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
            Description = "Unable to login",
            CreatedBy = "Micheal",
            Priority = TicketPriority.Low,
            Status = TicketStatus.Resolved,
            CreatedAt = DateTime.UtcNow.AddDays(-2),
            ResolvedAt = DateTime.UtcNow.AddDays(-1)
        }
    };


    [HttpGet]
    public IActionResult GetTickets([FromQuery] TicketStatus? status, [FromQuery] TicketPriority? priority, [FromQuery] string? search, [FromQuery] string? assignedTo)
    {
        IEnumerable<Ticket> result = tickets;

        if (status.HasValue)
        {
            result = result.Where(t => t.Status == status.Value);
        }

        if (priority.HasValue)
        {
            result = result.Where(t => t.Priority == priority.Value);
        }

        if (!string.IsNullOrWhiteSpace(search))
        {
            string keyword = search.Trim();
            result = result.Where(t => t.Title.Contains(keyword, StringComparison.OrdinalIgnoreCase) || t.Description.Contains(keyword, StringComparison.OrdinalIgnoreCase));
        }

        if (!string.IsNullOrWhiteSpace(assignedTo))
        {
            string AssignedTo = assignedTo.Trim();
            result = result.Where(t => string.Equals(t.AssignedTo, AssignedTo, StringComparison.OrdinalIgnoreCase));
        }

        var finalResult = result.ToList();

        return Ok(finalResult);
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

    [HttpPut("{id:int}")]
    public IActionResult UpdateTicket(int id, UpdateTicketDto dto)
    {
        var ticket = tickets.FirstOrDefault(t => t.Id == id);
        if (ticket == null)
        {
            return NotFound();
        }
        if (dto.Priority == null)
        {
            return BadRequest("Priority is required.");
        }

        ticket.Title = dto.Title;
        ticket.Description = dto.Description;
        ticket.Priority = dto.Priority.Value;

        return Ok(ticket);
    }

    [HttpPatch("{id:int}/assign")]
    public IActionResult AssignTicket(int id, AssignTicketDto dto)
    {
        var ticket = tickets.FirstOrDefault(t => t.Id == id);
        if (ticket == null)
        {
            return NotFound();
        }

        if (ticket.Status == TicketStatus.Closed || ticket.Status == TicketStatus.Resolved)
        {
            return Conflict("Cannot assign a closed or resolved ticket.");
        }

        ticket.AssignedTo = dto.AssignedTo;

        return Ok(ticket);
    }

    [HttpPatch("{id:int}/status")]
    public IActionResult UpdateTicketStatus(int id, UpdateTicketStatusDto dto)
    {
        var ticket = tickets.FirstOrDefault(t => t.Id == id);
        if (ticket == null)
        {
            return NotFound();
        }

        if (dto.Status == null)
        {
            return BadRequest("Status is required.");
        }

        if (!IsValidStatusTransition(ticket.Status, dto.Status.Value))
        {
            return Conflict($"Cannot change status from {ticket.Status} to {dto.Status.Value}.");
        }

        switch (dto.Status)
        {
            case TicketStatus.Open:
            case TicketStatus.InProgress:
            case TicketStatus.Pending:
                ticket.Status = dto.Status.Value;
                ticket.ResolvedAt = null;
                break;
            case TicketStatus.Resolved:
                ticket.Status = TicketStatus.Resolved;
                ticket.ResolvedAt ??= DateTime.UtcNow;
                break;
            case TicketStatus.Closed:
                ticket.Status = TicketStatus.Closed;
                break;
            default:
                return BadRequest("Invalid status value.");

        }
        return Ok(ticket);
    }
}


