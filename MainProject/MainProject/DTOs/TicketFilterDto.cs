using System;

namespace MainProject.DTOs
{
    public class TicketFilterDto
    {
       
        public int? StoreId { get; set; }
        public string? Type { get; set; }
        public string? Status { get; set; }
        public DateTime? StartDate { get; set; }
        public DateTime? EndDate { get; set; }
    }
}