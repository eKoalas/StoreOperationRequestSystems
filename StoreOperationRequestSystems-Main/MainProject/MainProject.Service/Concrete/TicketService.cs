using MainProject.Repository;
using MainProject.Repository.Entities;
using MainProject.Repository.Enums;
using MainProject.Service.Abstract;
using MainProject.Service.DTOs;
using Microsoft.EntityFrameworkCore;

namespace MainProject.Service.Concrete;

public class TicketService : ITicketService
{
    private readonly AppDbContext _context;

    public TicketService(AppDbContext context)
    {
        _context = context;
    }

    public int CreateTicket(CreateTicketDto dto, int userId)
    {
        var ticket = new Ticket
        {
            Description = dto.Description,
            Type = dto.Type,
            Status = TicketStatus.Draft,
            CreatedAt = DateTime.UtcNow,
            UserId = userId
        };

        _context.Tickets.Add(ticket);
        _context.SaveChanges();
        return ticket.Id;
    }

    public List<TicketListItemDto> GetTickets(int userId, string role, TicketFilterDto filter)
    {
        var query = _context.Tickets.AsQueryable();

        if (role == "StoreUser")
            query = query.Where(t => t.UserId == userId);
        else if (role == "CenterUser" && filter.StoreId.HasValue)
            query = query.Where(t => t.UserId == filter.StoreId.Value);

        if (!string.IsNullOrEmpty(filter.Type))
            query = query.Where(t => t.Type == filter.Type);

        if (!string.IsNullOrEmpty(filter.Status))
            query = query.Where(t => t.Status.ToString() == filter.Status);

        if (filter.StartDate.HasValue)
            query = query.Where(t => t.CreatedAt >= filter.StartDate.Value);

        if (filter.EndDate.HasValue)
            query = query.Where(t => t.CreatedAt <= filter.EndDate.Value);

        return query
            .OrderByDescending(t => t.CreatedAt)
            .Select(t => new TicketListItemDto
            {
                Id = t.Id,
                UserId = t.UserId,
                Description = t.Description,
                Type = t.Type,
                Status = t.Status.ToString(),
                CreatedAt = t.CreatedAt
            })
            .ToList();
    }

    public void UpdateStatus(int ticketId, string newStatus, int userId, string role)
    {
        var ticket = _context.Tickets.Find(ticketId);
        if (ticket == null)
            throw new Exception("Talep bulunamadı.");

        if (role == "StoreUser" && ticket.UserId != userId)
            throw new Exception("Sadece kendi mağazanıza ait talepleri güncelleyebilirsiniz.");

        if (!Enum.TryParse<TicketStatus>(newStatus, true, out var parsedStatus))
            throw new Exception("Geçersiz durum.");

        var oldStatus = ticket.Status;
        if (!IsValidTransition(role, oldStatus, parsedStatus))
            throw new Exception($"{role} rolü, {oldStatus} durumundan {newStatus} durumuna geçiş yapamaz.");

        ticket.Status = parsedStatus;
        _context.TicketHistories.Add(new TicketHistory
        {
            TicketId = ticket.Id,
            OldStatus = oldStatus,
            NewStatus = parsedStatus,
            ChangedByUserId = userId,
            ChangedAt = DateTime.UtcNow
        });
        _context.SaveChanges();
    }

    public int AddComment(int ticketId, int userId, string text)
    {
        var ticket = _context.Tickets.Find(ticketId);
        if (ticket == null)
            throw new Exception("Talep bulunamadı.");

        var comment = new Comment
        {
            TicketId = ticketId,
            UserId = userId,
            Text = text,
            CreatedAt = DateTime.UtcNow
        };

        _context.Comments.Add(comment);
        _context.SaveChanges();
        return comment.Id;
    }

    public TicketDetailDto GetTicketDetails(int ticketId, int userId, string role)
    {
        if (role == "StoreUser")
        {
            var isOwner = _context.Tickets.Any(t => t.Id == ticketId && t.UserId == userId);
            if (!isOwner)
                throw new Exception("Bu talebi görüntüleme yetkiniz yok.");
        }

        var details = _context.Tickets
            .Where(t => t.Id == ticketId)
            .Select(t => new TicketDetailDto
            {
                Id = t.Id,
                UserId = t.UserId,
                Description = t.Description,
                Type = t.Type,
                Status = t.Status.ToString(),
                CreatedAt = t.CreatedAt,
                Comments = t.Comments
                    .Select(c => new CommentDto
                    {
                        Id = c.Id,
                        Username = c.User.Username,
                        Text = c.Text,
                        CreatedAt = c.CreatedAt
                    })
                    .ToList(),
                Histories = t.Histories
                    .Select(h => new HistoryDto
                    {
                        OldStatus = h.OldStatus.ToString(),
                        NewStatus = h.NewStatus.ToString(),
                        ChangedBy = h.ChangedByUser.Username,
                        ChangedAt = h.ChangedAt
                    })
                    .ToList()
            })
            .FirstOrDefault();

        if (details == null)
            throw new Exception("Talep bulunamadı.");

        return details;
    }

    public DashboardSummaryDto GetDashboardSummary(int userId, string role)
    {
        var query = _context.Tickets.AsQueryable();
        if (role == "StoreUser")
            query = query.Where(t => t.UserId == userId);

        return new DashboardSummaryDto
        {
            OpenTickets = query.Count(t => t.Status == TicketStatus.Draft || t.Status == TicketStatus.Submitted),
            InReviewTickets = query.Count(t => t.Status == TicketStatus.InReview),
            ApprovedTickets = query.Count(t => t.Status == TicketStatus.Approved),
            RejectedTickets = query.Count(t => t.Status == TicketStatus.Rejected),
            CompletedTickets = query.Count(t => t.Status == TicketStatus.Completed)
        };
    }

    private static bool IsValidTransition(string role, TicketStatus oldStatus, TicketStatus newStatus)
    {
        if (role == "StoreUser")
            return oldStatus == TicketStatus.Draft && newStatus == TicketStatus.Submitted;

        if (role == "CenterUser")
        {
            if (oldStatus == TicketStatus.Submitted && newStatus == TicketStatus.InReview) return true;
            if (oldStatus == TicketStatus.InReview && (newStatus == TicketStatus.Approved || newStatus == TicketStatus.Rejected)) return true;
            if ((oldStatus == TicketStatus.Approved || oldStatus == TicketStatus.Rejected) && newStatus == TicketStatus.Completed) return true;
        }

        return false;
    }
}
