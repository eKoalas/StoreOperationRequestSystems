using MainProject.Service.DTOs;

namespace MainProject.Service.Abstract;

public interface ITicketService
{
    int CreateTicket(CreateTicketDto dto, int userId);
    void UpdateStatus(int ticketId, string newStatus, int userId, string role);
    int AddComment(int ticketId, int userId, string text);
    TicketDetailDto GetTicketDetails(int ticketId, int userId, string role);
    DashboardSummaryDto GetDashboardSummary(int userId, string role);
    List<TicketListItemDto> GetTickets(int userId, string role, TicketFilterDto filter);
}
