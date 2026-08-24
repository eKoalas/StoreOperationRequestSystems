using System.Security.Claims;
using MainProject.Service.Abstract;
using MainProject.Service.DTOs;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace MainProject.Controllers;

[Authorize]
[ApiController]
[Route("api/[controller]")]
public class TicketController : ControllerBase
{
    private readonly ITicketService _ticketService;

    public TicketController(ITicketService ticketService)
    {
        _ticketService = ticketService;
    }

    [HttpPost("create")]
    public IActionResult Create(CreateTicketDto dto)
    {
        var userId = GetUserId();
        var id = _ticketService.CreateTicket(dto, userId);
        return Ok(new { message = "Talep oluşturuldu.", ticketId = id });
    }

    [HttpPut("{id}/status")]
    public IActionResult UpdateStatus(int id, [FromBody] UpdateTicketStatusDto dto)
    {
        try
        {
            _ticketService.UpdateStatus(id, dto.NewStatus, GetUserId(), GetRole());
            return Ok("Durum güncellendi.");
        }
        catch (Exception ex)
        {
            return BadRequest(ex.Message);
        }
    }

    [HttpPost("{id}/comment")]
    public IActionResult AddComment(int id, [FromBody] CreateCommentDto dto)
    {
        try
        {
            var commentId = _ticketService.AddComment(id, GetUserId(), dto.Text);
            return Ok(new { message = "Yorum eklendi.", commentId });
        }
        catch (Exception ex)
        {
            return BadRequest(ex.Message);
        }
    }

    [HttpGet("{id}/details")]
    public IActionResult GetTicketDetails(int id)
    {
        try
        {
            return Ok(_ticketService.GetTicketDetails(id, GetUserId(), GetRole()));
        }
        catch (Exception ex)
        {
            return BadRequest(ex.Message);
        }
    }

    [HttpGet("dashboard")]
    public IActionResult GetDashboardSummary()
    {
        return Ok(_ticketService.GetDashboardSummary(GetUserId(), GetRole()));
    }

    [HttpGet("list")]
    public IActionResult GetTickets([FromQuery] TicketFilterDto filter)
    {
        return Ok(_ticketService.GetTickets(GetUserId(), GetRole(), filter));
    }

    private int GetUserId()
    {
        return int.Parse(User.FindFirst(ClaimTypes.NameIdentifier)!.Value);
    }

    private string GetRole()
    {
        return User.FindFirst(ClaimTypes.Role)!.Value;
    }
}
