
namespace MainProject.DTOs
{
    public class TicketListDto
    {
        public int Id { get; set; }
        public string Description { get; set; }
        public string Type { get; set; }
        public string Status { get; set; }
        public DateTime CreatedAt { get; set; }
        public string StoreName { get; set; }
    }
}